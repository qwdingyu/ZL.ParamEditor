using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace ZL.ParamEditor
{
    /// <summary>
    /// 为 IDictionary<string, object> 提供 IParameterDataSource 接口的适配器。
    /// 允许 GenericParameterEditor 直接与字典类型的数据源进行交互。
    /// </summary>
    public class DictionaryDataSourceAdapter : IParameterDataSource
    {
        private readonly IDictionary<string, object> _dictionary;
        public object UnderlyingDataSource => _dictionary;
        /// <summary>
        /// 初始化 DictionaryDataSourceAdapter 的新实例。
        /// </summary>
        /// <param name="dictionary">要适配的目标字典。</param>
        public DictionaryDataSourceAdapter(IDictionary<string, object> dictionary)
        {
            _dictionary = dictionary ?? throw new System.ArgumentNullException(nameof(dictionary));
        }
        /// <summary>
        /// 尝试从字典中获取指定键的值。
        /// </summary>
        public bool TryGetValue(string key, out object value)
        {
            return _dictionary.TryGetValue(key, out value);
        }
        /// <summary>
        /// 在字典中设置指定键的值。
        /// </summary>
        public void SetValue(string key, object value)
        {
            _dictionary[key] = value;
        }
    }

    /// <summary>
    /// 为 Newtonsoft.Json.Linq.JObject 提供 IParameterDataSource 接口的适配器。
    /// 允许 GenericParameterEditor 直接与 JObject 类型的数据源进行交互。
    /// </summary>
    public class JObjectDataSourceAdapter : IParameterDataSource
    {
        private readonly JObject _jObject;
        public object UnderlyingDataSource => _jObject;
        /// <summary>
        /// 初始化 JObjectDataSourceAdapter 的新实例。
        /// </summary>
        /// <param name="jObject">要适配的目标 JObject。</param>
        public JObjectDataSourceAdapter(JObject jObject)
        {
            _jObject = jObject ?? throw new ArgumentNullException(nameof(jObject));
        }
        /// <summary>
        /// 尝试从 JObject 中获取指定键的值，并将其转换为 .NET 对象。
        /// </summary>
        public bool TryGetValue(string key, out object value)
        {
            // JObject.TryGetValue 支持不区分大小写的查找，这很有用
            if (_jObject.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out JToken token))
            {
                // 将 JToken 转换回普通的 .NET 对象
                // 如果 token 是 JValue(null)，ToObject<object>() 会返回 null
                value = token?.ToObject<object>();
                return true;
            }
            value = null;
            return false;
        }
        /// <summary>
        /// 将 .NET 对象转换为 JToken，并在 JObject 中设置指定键的值。
        /// </summary>
        public void SetValue(string key, object value)
        {
            // JToken.FromObject 可以智能地将任何 .NET 对象转换为合适的 JToken 类型
            _jObject[key] = JToken.FromObject(value);
        }
    }
}
