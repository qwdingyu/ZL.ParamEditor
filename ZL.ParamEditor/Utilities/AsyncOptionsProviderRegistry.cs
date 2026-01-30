using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ZL.ParamEditor
{
    /// <summary>
    /// 异步选项提供器注册表，用于 Dropdown 动态加载选项。
    /// </summary>
    public static class AsyncOptionsProviderRegistry
    {
        private static readonly Dictionary<string, Func<ParameterDescriptor, Task<Dictionary<string, string>>>> _providers =
            new Dictionary<string, Func<ParameterDescriptor, Task<Dictionary<string, string>>>>(StringComparer.OrdinalIgnoreCase);

        public static void Register(string key, Func<ParameterDescriptor, Task<Dictionary<string, string>>> provider)
        {
            if (string.IsNullOrEmpty(key) || provider == null)
                return;

            _providers[key] = provider;
        }

        public static Func<ParameterDescriptor, Task<Dictionary<string, string>>> Get(string key)
        {
            return _providers.TryGetValue(key, out var provider) ? provider : null;
        }

        public static bool HasProvider(string key)
        {
            return _providers.ContainsKey(key);
        }
    }
}
