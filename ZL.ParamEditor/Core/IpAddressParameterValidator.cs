using System;
using ZL.ParamEditor.Core;
using ZL.ParamEditor.Utilities;

namespace ZL.ParamEditor
{
    public class IpAddressParameterValidator : IParameterValidator
    {
        public string ValidatorName => "IPAddress Validator";

        public ValidationResult Validate(object value, ParameterDescriptor descriptor)
        {
            try
            {
                if (descriptor == null) return ValidationResult.Success();

                // Only validate when the descriptor explicitly requests IPAddress editor
                if (descriptor.Editor != EditorType.IPAddress)
                    return ValidationResult.Success();

                var text = value?.ToString();
                if (ZL.ParamEditor.Utilities.IpAddressValidator.Validate(text, out var error))
                    return ValidationResult.Success();

                return ValidationResult.Failure(error ?? "Invalid IP/CIDR", "IP_VALIDATION_FAILED");
            }
            catch (Exception ex)
            {
                return ValidationResult.Failure($"IP 验证异常: {ex.Message}", "IP_VALIDATOR_EXCEPTION");
            }
        }
    }
}
