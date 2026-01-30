using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZL.ParamEditor.ConvertKit
{
    /// <summary>
    /// 定义一个通用的值转换器接口。
    /// </summary>
    public interface IValueConverter
    {
        /// <summary>
        /// 将值从数据源转换为UI显示格式。
        /// </summary>
        /// <param name="value">来自数据源的原始值。</param>
        /// <param name="parameter">可选的转换参数。</param>
        /// <returns>转换后用于UI显示的值。</returns>
        object Convert(object value, object parameter);

        /// <summary>
        /// 将值从UI显示格式转换回数据源格式。
        /// </summary>
        /// <param name="value">来自UI控件的值。</param>
        /// <param name="parameter">可选的转换参数。</param>
        /// <returns>转换后用于存储到数据源的值。</returns>
        object ConvertBack(object value, object parameter);
    }

    /// <summary>
    /// 一个健壮的、类型安全的转换器抽象基类，用于简化具体转换器的实现。
    /// </summary>
    /// <typeparam name="TSource">数据源的类型 (例如: int for Milliseconds)</typeparam>
    /// <typeparam name="TTarget">UI绑定的目标类型 (例如: string for display in TextBox)</typeparam>
    public abstract class ValueConverterBase<TSource, TTarget> : IValueConverter
    {
        /// <summary>
        /// 【模板方法】从数据源类型转换为UI目标类型，由子类实现具体逻辑。
        /// </summary>
        protected abstract TTarget ConvertCore(TSource value, object parameter);
        /// <summary>
        /// 【模板方法】从UI类型转换回数据源类型，由子类实现具体逻辑。
        /// </summary>
        protected abstract TSource ConvertBackCore(TTarget value, object parameter);
   

        public object Convert(object value, object parameter)
        {
            // 1. 如果类型已经完全匹配，直接转换 (最高效)
            if (value is TSource sourceValue)
            {
                return ConvertCore(sourceValue, parameter);
            }

            // 2. 如果类型不匹配，尝试使用 System.Convert 进行通用类型转换
            if (value != null)
            {
                try
                {
                    // 这是关键！它能将 long, double, decimal 等转换为 TSource (例如 int)
                    TSource adaptedValue = (TSource)System.Convert.ChangeType(value, typeof(TSource), CultureInfo.InvariantCulture);
                    return ConvertCore(adaptedValue, parameter);
                }
                catch (Exception)
                {
                    // 如果转换失败 (例如，将字符串 "abc" 转为 int)，则返回原始值
                    return value;
                }
            }

            // 3. 如果值为 null，直接返回
            return value;
        }
        /// <summary>
        /// 【公共入口】负责处理多种输入类型，并安全地进行反向转换。
        /// </summary>
        public object ConvertBack(object value, object parameter)
        {
            // 1. 尝试直接转换 (例如，如果UI控件返回的就是 TTarget 类型)
            if (value is TTarget targetValue)
            {
                try
                {
                    return ConvertBackCore(targetValue, parameter);
                }
                catch (Exception ex)
                {
                    // 如果核心转换逻辑抛出异常 (例如验证失败)，则重新抛出
                    throw;
                }
            }
            // 2. 如果直接转换失败，尝试从其他常见UI类型进行通用转换

            if (value != null)
            {
                try
                {
                    TTarget adaptedValue = (TTarget)System.Convert.ChangeType(value, typeof(TTarget), CultureInfo.InvariantCulture);
                    return ConvertBackCore(adaptedValue, parameter);
                }
                catch (Exception ex)
                {
                    throw new FormatException($"无法将值 '{value}' (类型: {value.GetType().Name}) 转换回所需的源类型 '{typeof(TSource).Name}'。", ex);
                }
            }
            return default(TSource);
        }
    }

    /// <summary>
    /// 【已修正】实现毫秒(long)与秒(decimal)之间转换的转换器。
    /// 这是专门为 NumericUpDown 控件设计的。
    /// </summary>
    public class MillisecondsToSecondsConverter : ValueConverterBase<long, decimal>
    {
        /// <summary>
        /// 核心转换逻辑：从 long (毫秒) 到 decimal (秒)。
        /// </summary>
        protected override decimal ConvertCore(long milliseconds, object parameter)
        {
            // 使用 decimal 进行除法以保证精度
            return milliseconds / 1000.0m;
        }

        /// <summary>
        /// 核心反向转换逻辑：从 decimal (秒) 到 long (毫秒)。
        /// </summary>
        protected override long ConvertBackCore(decimal seconds, object parameter)
        {
            if (seconds < 0)
            {
                // 可以在这里抛出异常或进行钳制，取决于业务需求
                throw new ArgumentOutOfRangeException(nameof(seconds), "时间值不能为负数。");
            }
            return (long)Math.Round(seconds * 1000);
        }
    }

    ///// <summary>
    ///// 实现毫秒(int)与秒(string for UI)之间转换的转换器。
    ///// 它现在继承自健壮的基类，只关注核心转换逻辑。
    ///// </summary>
    //public class MillisecondsToSecondsConverter : ValueConverterBase<int, string>
    //{
    //    /// <summary>
    //    /// 核心转换逻辑：从 int (毫秒) 到 string (秒)。
    //    /// </summary>
    //    protected override string ConvertCore(int milliseconds, object parameter)
    //    {
    //        double seconds = milliseconds / 1000.0;
    //        return seconds.ToString("0.###");
    //    }

    //    /// <summary>
    //    /// 核心反向转换逻辑：从 string (秒) 到 int (毫秒)。
    //    /// </summary>
    //    protected override int ConvertBackCore(string value, object parameter)
    //    {
    //        // 基类已经确保了这里的 'value' 是一个 string，
    //        // 并且 System.Convert.ChangeType 已经尝试处理了其他输入。
    //        // 但我们仍然需要解析和验证。

    //        if (string.IsNullOrWhiteSpace(value))
    //        {
    //            throw new FormatException("输入值不能为空。");
    //        }

    //        if (double.TryParse(value, out double seconds))
    //        {
    //            if (seconds < 0)
    //            {
    //                throw new ArgumentOutOfRangeException(nameof(seconds), "超时时间不能为负数。");
    //            }
    //            return (int)Math.Round(seconds * 1000);
    //        }

    //        throw new FormatException("输入的值不是有效的秒数格式。");
    //    }
    //}

}
