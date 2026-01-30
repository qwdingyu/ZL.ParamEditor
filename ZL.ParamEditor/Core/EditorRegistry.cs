using System.Collections.Generic;

namespace ZL.ParamEditor
{
    public class EditorRegistry
    {
        public static Dictionary<string, ParameterDescriptor> CommonPropertyRegistry = new Dictionary<string, ParameterDescriptor>
        {
            {
                "StepName", new ParameterDescriptor {Key = "_StepName", DisplayName = "步骤名称", Editor = EditorType.Text, BindingPath = "StepName", IsRequired = true }
            },
            {
                //"PromptString1", new ParameterDescriptor {Key = "_PromptString1", DisplayName = "操作前提示信息", Editor = EditorType.MultiLineText, EditorVisibleLines = 2 , BindingPath = "PromptString1" }
                "PromptString1", new ParameterDescriptor {Key = "_PromptString1", DisplayName = "操作前提示信息", Editor = EditorType.Text, BindingPath = "PromptString1" }
            },
            {
                //"PromptString2", new ParameterDescriptor {Key = "_PromptString2", DisplayName = "操作后提示信息", Editor = EditorType.MultiLineText, EditorVisibleLines = 2 , BindingPath = "PromptString2" }
                "PromptString2", new ParameterDescriptor {Key = "_PromptString2", DisplayName = "操作后提示信息", Editor = EditorType.Text, BindingPath = "PromptString2" }
            },
            {
                "PicturePath", new ParameterDescriptor {Key = "_PicturePath", DisplayName = "图片名称", Editor = EditorType.Text, BindingPath = "PicturePath", IsRequired = true }
            },
            {
                "Enable", new ParameterDescriptor {Key = "_StepEnable", DisplayName = "启用步骤", Editor = EditorType.Checkbox, BindingPath = "Enable" }
            },
            {
                "TimeoutMs", new ParameterDescriptor
                    {
                        Key = "_TimeoutMs",
                        DisplayName = "超时时间",
                        BindingPath = "TimeoutMs",
                        Editor = EditorType.Number,
                        Unit = "秒",
                        IsRequired = true,
                        ValueConverterType = "MillisecondsToSeconds"
                    }
            },

        };
    }
}
