using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class ParameterEditorManagerLargeDescriptorSetTests
    {
        [Fact]
        public void SetUserRole_WithManyDescriptors_CompletesAndUpdatesVisibility()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var asm = Assembly.Load("ZL.ParamEditor");
            var paramManagerType = asm.GetType("ZL.ParamEditor.ParameterEditorManager");
            var editorKitType = asm.GetType("ZL.ParamEditor.EditorKit");
            var genericEditorType = asm.GetType("ZL.ParamEditor.GenericParameterEditor");
            var descriptorType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");

            var panelType = Type.GetType("System.Windows.Forms.Panel, System.Windows.Forms");
            var errorProviderType = Type.GetType("System.Windows.Forms.ErrorProvider, System.Windows.Forms");

            var panel = Activator.CreateInstance(panelType);
            var errorProvider = Activator.CreateInstance(errorProviderType);

            int total = 400;
            var descriptors = Activator.CreateInstance(typeof(List<>).MakeGenericType(descriptorType)) as System.Collections.IList;
            for (int i = 0; i < total; i++)
            {
                var d = Activator.CreateInstance(descriptorType);
                descriptorType.GetProperty("Key").SetValue(d, $"k{i}");
                descriptorType.GetProperty("DisplayName").SetValue(d, $"Param{i}");
                descriptorType.GetProperty("Editor").SetValue(d, Enum.Parse(asm.GetType("ZL.ParamEditor.EditorType"), "Text"));
                // make half admin-only
                var role = i % 2 == 0 ? "Guest" : "Admin";
                descriptorType.GetProperty("RequiredLevel").SetValue(d, Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), role));
                descriptors.Add(d);
            }

            // Prepare factory delegate to build EditorKit instances
            var colorType = Type.GetType("System.Drawing.Color, System.Drawing.Common");
            var fontType = Type.GetType("System.Drawing.Font, System.Drawing.Common");
            var white = colorType.GetProperty("White").GetValue(null);
            var black = colorType.GetProperty("Black").GetValue(null);
            var editorCtor = genericEditorType.GetConstructor(new[] { colorType, colorType, fontType });
            var editorInstance = editorCtor.Invoke(new object[] { white, black, Activator.CreateInstance(fontType, new object[] { "Arial", 8f }) });

            var bindMethod = genericEditorType.GetMethod("Bind", new Type[] { typeof(System.Collections.IDictionary), typeof(List<>).MakeGenericType(descriptorType), asm.GetType("ZL.ParamEditor.UserRole") });
            var dict = new Dictionary<string, object>();
            // Bind with Guest so Admin controls are hidden initially
            bindMethod.Invoke(editorInstance, new object[] { dict, descriptors, Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Guest") });

            var editorKitTypeCtor = editorKitType.GetConstructor(new Type[] { genericEditorType });
            var kitInstance = editorKitTypeCtor.Invoke(new object[] { editorInstance });

            // factory lambda
            var delegateType = typeof(Func<>).MakeGenericType(editorKitType);
            var factoryLambda = (Func<object>)(() => kitInstance);
            var manager = Activator.CreateInstance(paramManagerType, panel, errorProvider, factoryLambda);

            // Build editors to register kit
            var buildMethod = paramManagerType.GetMethod("BuildEditorsForHierarchy").MakeGenericMethod(typeof(object));
            var rootNodes = new object[] { new object() };
            Func<object, IEnumerable<object>> getChildren = (o) => null;
            Func<object, object> createKitForNode = (o) => kitInstance;
            Func<object, int, string> getNodeName = (o, i) => "root";
            buildMethod.Invoke(manager, new object[] { rootNodes, getChildren, createKitForNode, getNodeName });

            // switch to Admin role (overlay will be shown and work will be scheduled)
            var setRoleMethod = paramManagerType.GetMethod("SetUserRole");
            setRoleMethod.Invoke(manager, new object[] { Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Admin") });

            // Poll until an admin-key control is visible or timeout
            var getControlsField = genericEditorType.GetField("_controls", BindingFlags.NonPublic | BindingFlags.Instance);
            var controls = getControlsField.GetValue(editorInstance) as System.Collections.IDictionary;

            bool foundVisible = false;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.Elapsed < TimeSpan.FromSeconds(6))
            {
                // check some admin keys
                for (int i = 1; i < 10; i += 2)
                {
                    var key = $"k{i}";
                    if (!controls.Contains(key)) continue;
                    var control = controls[key];
                    var visibleProp = control.GetType().GetProperty("Visible");
                    if ((bool)visibleProp.GetValue(control)) { foundVisible = true; break; }
                }
                if (foundVisible) break;
                Thread.Sleep(50);
            }

            Assert.True(foundVisible, "Expected at least some admin controls to become visible after role switch.");
        }
    }
}
