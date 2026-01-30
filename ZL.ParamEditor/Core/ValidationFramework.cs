using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ZL.ParamEditor.Core
{
    /// <summary>
    /// 验证结果的状态枚举
    /// </summary>
    public enum ValidationStatus
    {
        /// <summary>
        /// 验证成功
        /// </summary>
        Valid,

        /// <summary>
        /// 验证失败
        /// </summary>
        Invalid,

        /// <summary>
        /// 验证警告（值有效但可能需要注意）
        /// </summary>
        Warning
    }

    /// <summary>
    /// 表示参数验证的结果
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// 验证状态
        /// </summary>
        public ValidationStatus Status { get; set; }

        /// <summary>
        /// 错误消息（如果验证失败）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 警告消息（如果存在警告）
        /// </summary>
        public string WarningMessage { get; set; }

        /// <summary>
        /// 验证失败的错误代码，便于国际化
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// 附加的验证元数据
        /// </summary>
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();

        /// <summary>
        /// 是否验证成功（不包括警告）
        /// </summary>
        public bool IsValid => Status == ValidationStatus.Valid;

        /// <summary>
        /// 是否有错误
        /// </summary>
        public bool HasError => Status == ValidationStatus.Invalid;

        /// <summary>
        /// 是否有警告
        /// </summary>
        public bool HasWarning => Status == ValidationStatus.Warning;

        /// <summary>
        /// 创建成功的验证结果
        /// </summary>
        public static ValidationResult Success(string warningMessage = null)
        {
            return new ValidationResult
            {
                Status = string.IsNullOrEmpty(warningMessage) ? ValidationStatus.Valid : ValidationStatus.Warning,
                WarningMessage = warningMessage
            };
        }

        /// <summary>
        /// 创建失败的验证结果
        /// </summary>
        public static ValidationResult Failure(string errorMessage, string errorCode = null)
        {
            return new ValidationResult
            {
                Status = ValidationStatus.Invalid,
                ErrorMessage = errorMessage,
                ErrorCode = errorCode ?? "VALIDATION_FAILED"
            };
        }

        /// <summary>
        /// 创建警告验证结果
        /// </summary>
        public static ValidationResult WithWarning(string warningMessage)
        {
            return new ValidationResult
            {
                Status = ValidationStatus.Warning,
                WarningMessage = warningMessage
            };
        }
    }

    /// <summary>
    /// 定义参数验证器的接口
    /// </summary>
    public interface IParameterValidator
    {
        /// <summary>
        /// 验证指定的参数值
        /// </summary>
        /// <param name="value">要验证的值</param>
        /// <param name="descriptor">参数描述符</param>
        /// <returns>验证结果</returns>
        ValidationResult Validate(object value, ParameterDescriptor descriptor);

        /// <summary>
        /// 获取验证器的名称或描述
        /// </summary>
        string ValidatorName { get; }
    }

    /// <summary>
    /// 定义异步参数验证器的接口
    /// </summary>
    public interface IAsyncParameterValidator
    {
        /// <summary>
        /// 异步验证指定的参数值
        /// </summary>
        Task<ValidationResult> ValidateAsync(object value, ParameterDescriptor descriptor);

        /// <summary>
        /// 获取验证器的名称或描述
        /// </summary>
        string ValidatorName { get; }
    }

    /// <summary>
    /// 必填字段验证器
    /// </summary>
    public class RequiredFieldValidator : IParameterValidator
    {
        public string ValidatorName => "Required Field Validator";

        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            if (!descriptor.IsRequired)
                return ValidationResult.Success();

            string valueStr = value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(valueStr))
            {
                return ValidationResult.Failure(
                    $"{descriptor.DisplayName} 是必填项。",
                    "REQUIRED_FIELD_EMPTY"
                );
            }

            return ValidationResult.Success();
        }
    }

    /// <summary>
    /// 正则表达式验证器
    /// </summary>
    public class RegexValidator : IParameterValidator
    {
        public string ValidatorName => "Regex Validator";

        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            if (string.IsNullOrEmpty(descriptor.ValidationRegex))
                return ValidationResult.Success();

            string valueStr = value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(valueStr))
                return ValidationResult.Success();

            System.Text.RegularExpressions.Regex regex;
            try
            {
                // 安全：为外部配置的正则设置超时，防止 ReDoS
                regex = new System.Text.RegularExpressions.Regex(
                    descriptor.ValidationRegex,
                    System.Text.RegularExpressions.RegexOptions.None,
                    TimeSpan.FromSeconds(1));
            }
            catch (System.Text.RegularExpressions.RegexMatchTimeoutException)
            {
                return ValidationResult.Failure(
                    $"正则匹配超时。",
                    "REGEX_MATCH_TIMEOUT"
                );
            }
            catch (Exception ex)
            {
                return ValidationResult.Failure(
                    $"验证规则配置错误: {ex.Message}",
                    "REGEX_PATTERN_ERROR"
                );
            }

            try
            {
                if (!regex.IsMatch(valueStr))
                {
                    return ValidationResult.Failure(
                        $"{descriptor.DisplayName} 的格式不符合要求。",
                        "REGEX_MISMATCH"
                    );
                }
            }
            catch (System.Text.RegularExpressions.RegexMatchTimeoutException)
            {
                return ValidationResult.Failure(
                    $"正则匹配超时。",
                    "REGEX_MATCH_TIMEOUT"
                );
            }

            return ValidationResult.Success();
        }
    }

    /// <summary>
    /// 范围验证器（用于数字类型）
    /// </summary>
    public class RangeValidator : IParameterValidator
    {
        public string ValidatorName => "Range Validator";

        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            if (!descriptor.MinValue.HasValue && !descriptor.MaxValue.HasValue)
                return ValidationResult.Success();

            if (value == null)
                return ValidationResult.Success();

            try
            {
                decimal numValue;
                if (!decimal.TryParse(value.ToString(), out numValue))
                    return ValidationResult.Success();

                if (descriptor.MinValue.HasValue && numValue < descriptor.MinValue.Value)
                {
                    return ValidationResult.Failure(
                        $"{descriptor.DisplayName} 不能小于 {descriptor.MinValue}。",
                        "VALUE_TOO_SMALL"
                    );
                }

                if (descriptor.MaxValue.HasValue && numValue > descriptor.MaxValue.Value)
                {
                    return ValidationResult.Failure(
                        $"{descriptor.DisplayName} 不能大于 {descriptor.MaxValue}。",
                        "VALUE_TOO_LARGE"
                    );
                }

                return ValidationResult.Success();
            }
            catch (Exception ex)
            {
                return ValidationResult.Failure(
                    $"范围验证出错: {ex.Message}",
                    "RANGE_VALIDATION_ERROR"
                );
            }
        }
    }

    /// <summary>
    /// 组合验证器（支持链式验证）
    /// </summary>
    public class CompositeValidator : IParameterValidator
    {
        private readonly List<IParameterValidator> _validators = new List<IParameterValidator>();

        public string ValidatorName => "Composite Validator";

        /// <summary>
        /// 添加一个验证器到链中
        /// </summary>
        public CompositeValidator Add(IParameterValidator validator)
        {
            if (validator != null)
                _validators.Add(validator);
            return this;
        }

        /// <summary>
        /// 执行所有验证器，第一个失败的验证会立即返回。
        /// 注意：如果某个验证器抛出异常，我们不会让异常传播到调用方，
        /// 而是将异常包装为验证失败（错误码：VALIDATOR_EXCEPTION），
        /// 以保证验证流程的鲁棒性（单个错误的验证器不致使整个流程崩溃）。
        /// </summary>
        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            foreach (var validator in _validators)
            {
                try
                {
                    var result = validator.Validate(value, descriptor);
                    if (!result.IsValid)
                        return result;
                }
                catch (Exception ex)
                {
                    // 将验证器抛出的异常转换为验证失败，避免未捕获异常导致上层崩溃
                    return ValidationResult.Failure($"验证器 {validator?.ValidatorName ?? "Unknown"} 抛出异常: {ex.Message}", "VALIDATOR_EXCEPTION");
                }
            }
            return ValidationResult.Success();
        }
    }

    /// <summary>
    /// 自定义委托验证器
    /// </summary>
    public class DelegateValidator : IParameterValidator
    {
        private readonly Func<object, ParameterDescriptor, ValidationResult> _validationFunc;
        private readonly string _name;

        public string ValidatorName => _name;

        public DelegateValidator(Func<object, ParameterDescriptor, ValidationResult> validationFunc, string name = "Delegate Validator")
        {
            _validationFunc = validationFunc ?? throw new ArgumentNullException(nameof(validationFunc));
            _name = name;
        }

        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            try
            {
                return _validationFunc(value, descriptor);
            }
            catch (Exception ex)
            {
                return ValidationResult.Failure(
                    $"验证执行出错: {ex.Message}",
                    "CUSTOM_VALIDATION_ERROR"
                );
            }
        }
    }
}
