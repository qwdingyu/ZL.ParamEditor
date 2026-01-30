using System.ComponentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ZL.ParamEditor
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum UserRole
    {
        [Description("访客")] Guest = 0,
        [Description("操作者")] Operator = 1,
        [Description("工程师")] Engineer = 2,
        [Description("管理员")] Admin = 3,
        [Description("超级管理员")] SuperAdmin = 999
    }
}
