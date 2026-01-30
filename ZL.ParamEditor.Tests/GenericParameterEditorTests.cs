using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class GenericParameterEditorTests
    {
        private static object CreateEditorInstance(Assembly asm)
        {
            var type = asm.GetType("ZL.ParamEditor.GenericParameterEditor");
            // Use reflection to create System.Drawing.Color.White and a Font instance
            var colorType = Type.GetType("System.Drawing.Color, System.Drawing.Common");
            var fontType = Type.GetType("System.Drawing.Font, System.Drawing.Common");
            var white = colorType.GetProperty("White").GetValue(null);
            var black = colorType.GetProperty("Black").GetValue(null);
            var fontCtor = fontType.GetConstructor(new[] { typeof(string), typeof(float) });
            var font = fontCtor.Invoke(new object[] { "Arial", 8f });
            return Activator.CreateInstance(type, new object[] { white, black, font });
        }

        [Fact]
        public void SetControlValue_NullResetsNumericUpDown_ToMinimum()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var asm = Assembly.Load("ZL.ParamEditor");
            var editor = CreateEditorInstance(asm);
            var type = editor.GetType();
            var setMethod = type.GetMethod("SetControlValue", BindingFlags.Instance | BindingFlags.NonPublic);

            var pdType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");
            var pd = Activator.CreateInstance(pdType);
            pdType.GetProperty("Key").SetValue(pd, "num1");
            pdType.GetProperty("DisplayName").SetValue(pd, "Number Test");

            // Create NumericUpDown via reflection
            var nudType = Type.GetType("System.Windows.Forms.NumericUpDown, System.Windows.Forms");
            var nud = Activator.CreateInstance(nudType);
            nudType.GetProperty("Minimum").SetValue(nud, 5m);
            nudType.GetProperty("Value").SetValue(nud, 10m);

            // invoke with null value
            setMethod.Invoke(editor, new object[] { nud, null, pd });

            var value = nudType.GetProperty("Value").GetValue(nud);
            Assert.Equal(5m, value);
        }

        [Fact]
        public void OnControlMouseWheel_DoesNotThrow_ForGenericMouseEvent()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var asm = Assembly.Load("ZL.ParamEditor");
            var editor = CreateEditorInstance(asm);
            var type = editor.GetType();
            var method = type.GetMethod("OnControlMouseWheel", BindingFlags.Instance | BindingFlags.NonPublic);

            var panelType = Type.GetType("System.Windows.Forms.Panel, System.Windows.Forms");
            var handlerControl = Activator.CreateInstance(panelType);

            var mouseArgsType = Type.GetType("System.Windows.Forms.MouseEventArgs, System.Windows.Forms");
            var mouseButtonsType = Type.GetType("System.Windows.Forms.MouseButtons, System.Windows.Forms");
            var args = Activator.CreateInstance(mouseArgsType, new object[] { mouseButtonsType.GetField("None").GetValue(null), 0, 0, 0, 120 });

            // Should not throw
            var ex = Record.Exception(() => method.Invoke(editor, new object[] { handlerControl, args }));
            Assert.Null(ex);
        }
    }
}
