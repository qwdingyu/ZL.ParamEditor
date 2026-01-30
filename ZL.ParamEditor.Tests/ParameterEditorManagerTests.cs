using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class ParameterEditorManagerTests
    {
        [Fact]
        public void Clear_CanBeCalledFromBackgroundThread_NoExceptionAndControlsDisposed()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return;

            var asm = Assembly.Load("ZL.ParamEditor");
            var paramManagerType = asm.GetType("ZL.ParamEditor.ParameterEditorManager");
            var editorKitType = asm.GetType("ZL.ParamEditor.EditorKit");
            var genericEditorType = asm.GetType("ZL.ParamEditor.GenericParameterEditor");

            // create Panel and ErrorProvider via reflection
            var panelType = Type.GetType("System.Windows.Forms.Panel, System.Windows.Forms");
            var buttonType = Type.GetType("System.Windows.Forms.Button, System.Windows.Forms");
            var errorProviderType = Type.GetType("System.Windows.Forms.ErrorProvider, System.Windows.Forms");

            var panel = Activator.CreateInstance(panelType);
            var controls = panelType.GetProperty("Controls").GetValue(panel);
            var addMethod = controls.GetType().GetMethod("Add");
            var btn = Activator.CreateInstance(buttonType);
            addMethod.Invoke(controls, new object[] { btn });

            var errorProvider = Activator.CreateInstance(errorProviderType);

            // Build a Func<EditorKit> delegate using expression trees so the delegate matches the exact runtime type
            var colorType = Type.GetType("System.Drawing.Color, System.Drawing.Common");
            var fontType = Type.GetType("System.Drawing.Font, System.Drawing.Common");
            var white = colorType.GetProperty("White").GetValue(null);
            var black = colorType.GetProperty("Black").GetValue(null);
            var editorCtor = genericEditorType.GetConstructor(new[] { colorType, colorType, fontType });
            var kitCtor = editorKitType.GetConstructor(new[] { genericEditorType });

            var editorNew = Expression.New(editorCtor, Expression.Constant(white), Expression.Constant(black), Expression.Constant(Activator.CreateInstance(fontType, new object[] { "Arial", 8f })));
            var kitNew = Expression.New(kitCtor, editorNew);
            var delegateType = typeof(Func<>).MakeGenericType(editorKitType);
            var lambda = Expression.Lambda(delegateType, kitNew);
            var factoryDelegate = lambda.Compile();

            // Create ParameterEditorManager instance via reflection
            var manager = Activator.CreateInstance(paramManagerType, panel, errorProvider, factoryDelegate);

            // Call Clear from a background thread
            var clearMethod = paramManagerType.GetMethod("Clear");
            var task = Task.Run(() => clearMethod.Invoke(manager, null));
            task.Wait();

            // After Clear completes, the panel should have no child controls
            var finalCount = (int)controls.GetType().GetProperty("Count").GetValue(controls);
            Assert.Equal(0, finalCount);
        }
    }
}
