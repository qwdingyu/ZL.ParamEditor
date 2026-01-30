using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class ParameterEditorManagerSetUserRoleTests
    {
        [Fact]
        public void SetUserRole_ChangesEditorVisibilityAccordingly()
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

            // Create the descriptor list with one admin-only parameter and one guest parameter
            var adminDesc = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("Key").SetValue(adminDesc, "adminKey");
            descriptorType.GetProperty("DisplayName").SetValue(adminDesc, "Admin Param");
            descriptorType.GetProperty("Editor").SetValue(adminDesc, Enum.Parse(asm.GetType("ZL.ParamEditor.EditorType"), "Text"));
            descriptorType.GetProperty("RequiredLevel").SetValue(adminDesc, Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Admin"));

            var guestDesc = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("Key").SetValue(guestDesc, "guestKey");
            descriptorType.GetProperty("DisplayName").SetValue(guestDesc, "Guest Param");
            descriptorType.GetProperty("Editor").SetValue(guestDesc, Enum.Parse(asm.GetType("ZL.ParamEditor.EditorType"), "Text"));
            descriptorType.GetProperty("RequiredLevel").SetValue(guestDesc, Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Guest"));

            var descriptors = Activator.CreateInstance(typeof(List<>).MakeGenericType(descriptorType)) as System.Collections.IList;
            descriptors.Add(adminDesc);
            descriptors.Add(guestDesc);

            // Prepare factory delegate to build EditorKit instances
            var colorType = Type.GetType("System.Drawing.Color, System.Drawing.Common");
            var fontType = Type.GetType("System.Drawing.Font, System.Drawing.Common");
            var white = colorType.GetProperty("White").GetValue(null);
            var black = colorType.GetProperty("Black").GetValue(null);
            var editorCtor = genericEditorType.GetConstructor(new[] { colorType, colorType, fontType });
            var kitCtor = editorKitType.GetConstructor(new[] { genericEditorType });

            // Build an EditorKit that binds the descriptors
            var editorInstance = editorCtor.Invoke(new object[] { white, black, Activator.CreateInstance(fontType, new object[] { "Arial", 8f }) });
            // Bind to empty data dictionary
            var bindMethod = genericEditorType.GetMethod("Bind", new Type[] { typeof(System.Collections.IDictionary), typeof(List<>).MakeGenericType(descriptorType), asm.GetType("ZL.ParamEditor.UserRole") });
            var dict = new Dictionary<string, object>();
            bindMethod.Invoke(editorInstance, new object[] { dict, descriptors, Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Guest") });

            var kitInstance = kitCtor.Invoke(new object[] { editorInstance });

            // Now create ParameterEditorManager with a factory that returns our kit
            var delegateType = typeof(Func<>).MakeGenericType(editorKitType);
            var factory = Delegate.CreateDelegate(delegateType, kitInstance, kitInstance.GetType().GetMethod("GetType"));
            // Ugly but we can use a simple lambda via expressions to return our kit by reference
            var factoryLambda = Expression.Lambda(delegateType, Expression.Convert(Expression.Constant(kitInstance), editorKitType)).Compile();

            var manager = Activator.CreateInstance(paramManagerType, panel, errorProvider, factoryLambda);

            // Call BuildEditorsForHierarchy with one dummy node so manager will add our kit to _activeKits
            var buildMethod = paramManagerType.GetMethod("BuildEditorsForHierarchy").MakeGenericMethod(typeof(object));
            // create arguments: rootNodes (IEnumerable<object>), getChildren, createEditorKitForNode, getNodeName
            var rootNodes = new object[] { new object() };
            Func<object, IEnumerable<object>> getChildren = (o) => null;
            Func<object, object> createKitForNode = (o) => kitInstance;
            Func<object, int, string> getNodeName = (o, i) => "root";

            buildMethod.Invoke(manager, new object[] { rootNodes, getChildren, createKitForNode, getNodeName });

            // Initially the editor was bound with Guest role; admin control should be hidden
            var getControlsField = genericEditorType.GetField("_controls", BindingFlags.NonPublic | BindingFlags.Instance);
            var controls = getControlsField.GetValue(editorInstance) as System.Collections.IDictionary;
            Assert.True(controls.Contains("guestKey"));
            Assert.True(controls.Contains("adminKey"));

            var adminControl = controls["adminKey"];
            var guestControl = controls["guestKey"];

            // Guest role: admin control should be hidden
            var visibleProp = adminControl.GetType().GetProperty("Visible");
            var adminVisible = (bool)visibleProp.GetValue(adminControl);
            var guestVisible = (bool)visibleProp.GetValue(guestControl);
            Assert.False(adminVisible);
            Assert.True(guestVisible);

            // Now switch to Admin role via manager.SetUserRole and verify visibility updates
            var setRoleMethod = paramManagerType.GetMethod("SetUserRole");
            setRoleMethod.Invoke(manager, new object[] { Enum.Parse(asm.GetType("ZL.ParamEditor.UserRole"), "Admin") });

            // After switching, admin control should be visible
            adminVisible = (bool)visibleProp.GetValue(adminControl);
            guestVisible = (bool)visibleProp.GetValue(guestControl);
            Assert.True(adminVisible);
            Assert.True(guestVisible);
        }
    }
}
