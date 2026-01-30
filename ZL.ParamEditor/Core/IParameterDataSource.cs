namespace ZL.ParamEditor
{

    /// <summary>
    /// 定义一个通用的参数数据源接口，
    /// GenericParameterEditor 将通过此接口来读取和写入参数值。
    /// </summary>
    public interface IParameterDataSource
    {
        /// <summary>
        /// 尝试获取指定键的参数值。
        /// </summary>
        /// <param name="key">参数的键。</param>
        /// <param name="value">如果找到，则为参数的值。</param>
        /// <returns>如果参数存在，则为 true；否则为 false。</returns>
        bool TryGetValue(string key, out object value);
        /// <summary>
        /// 设置指定键的参数值。
        /// </summary>
        /// <param name="key">参数的键。</param>
        /// <param name="value">要设置的值。</param>
        void SetValue(string key, object value);

        /// <summary>
        /// 获取被适配的原始数据源对象。
        /// 这对于需要使用反射直接访问对象属性（例如通过 BindingPath）的场景至关重要。
        /// </summary>
        object UnderlyingDataSource { get; }
    }
}
