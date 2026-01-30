using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZL.ParamEditor.ConvertKit
{

    /// <summary>
    /// 管理和提供 IValueConverter 实例的中心注册表。
    /// </summary>
    public static class ValueConverterRegistry
    {
        // 使用字典来存储标识符和转换器实例的映射
        private static readonly Dictionary<string, IValueConverter> _converters =    new Dictionary<string, IValueConverter>(System.StringComparer.OrdinalIgnoreCase);

        static ValueConverterRegistry() { Initialize(); }
        /// <summary>
        /// 在应用程序启动时调用此方法来注册所有可用的转换器。
        /// </summary>
        public static void Initialize()
        {
            // 清理，以防重复初始化
            _converters.Clear();

            // 注册我们的转换器
            Register("MillisecondsToSeconds", new MillisecondsToSecondsConverter());
            //Register("MillisecondsToNumericSeconds", new MillisecondsToNumericSecondsConverter());
            // ... 在这里注册您所有其他的转换器 ...
            // Register("AnotherConverterId", new AnotherConverter());
        }

        private static void Register(string key, IValueConverter converter)
        {
            if (!_converters.ContainsKey(key))
            {
                _converters.Add(key, converter);
            }
        }

        /// <summary>
        /// 根据在JSON中配置的标识符获取转换器实例。
        /// </summary>
        /// <param name="converterType">来自 ParameterDescriptor.ValueConverterType 的字符串</param>
        /// <returns>找到的转换器实例，如果未找到或标识符为空则返回 null</returns>
        public static IValueConverter Get(string converterType)
        {
            if (string.IsNullOrEmpty(converterType))
            {
                return null;
            }

            if (_converters.TryGetValue(converterType, out var converter))
            {
                return converter;
            }

            // 如果找不到，可以抛出异常或记录警告
            System.Diagnostics.Debug.WriteLine($"警告: 未在 ValueConverterRegistry 中找到名为 '{converterType}' 的转换器。");
            return null;
        }
    }
}
