using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class EditorKitTests
    {
        [Fact]
        public void EditorSetter_DisposesPreviousEditor()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var asm = Assembly.Load("ZL.ParamEditor");
            var editorKitType = asm.GetType("ZL.ParamEditor.EditorKit");
            var genericEditorType = asm.GetType("ZL.ParamEditor.GenericParameterEditor");

            var colorType = Type.GetType("System.Drawing.Color, System.Drawing.Common");
            var fontType = Type.GetType("System.Drawing.Font, System.Drawing.Common");
            var white = colorType.GetProperty("White").GetValue(null);
            var black = colorType.GetProperty("Black").GetValue(null);

            var editorCtor = genericEditorType.GetConstructor(new[] { colorType, colorType, fontType });

            var editor1 = editorCtor.Invoke(new object[] { white, black, Activator.CreateInstance(fontType, new object[] { "Arial", 8f }) });
            var editor2 = editorCtor.Invoke(new object[] { white, black, Activator.CreateInstance(fontType, new object[] { "Arial", 8f }) });

            // Create EditorKit with editor1
            var kit = Activator.CreateInstance(editorKitType, new object[] { editor1 });

            // Replace Editor with editor2
            var editorProp = editorKitType.GetProperty("Editor");
            editorProp.SetValue(kit, editor2);

            // previous editor should be disposed
            var isDisposed = (bool)genericEditorType.GetProperty("IsDisposed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).GetValue(editor1);
            Assert.True(isDisposed);

            // new editor should not be disposed
            var isDisposed2 = (bool)genericEditorType.GetProperty("IsDisposed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).GetValue(editor2);
            Assert.False(isDisposed2);
        }
    }
}
