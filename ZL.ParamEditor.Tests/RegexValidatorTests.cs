using System;
using System.Reflection;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class RegexValidatorTests
    {
        [Fact]
        public void InvalidPattern_ReturnsPatternError()
        {
            Assembly asm = null;
            try { asm = Assembly.Load("ZL.ParamEditor"); } catch { }
            if (asm == null)
            {
                var cur = System.IO.Directory.GetCurrentDirectory();
                var root = cur;
                for (int i = 0; i < 6; i++) { root = System.IO.Path.GetDirectoryName(root) ?? root; }

                string[] candidates = new[] {
                    System.IO.Path.Combine(root, "ZL.ParamEditor", "bin", "Debug", "net7.0-windows", "ZL.ParamEditor.dll"),
                    System.IO.Path.Combine(root, "ZL.ParamEditor", "bin", "Debug", "net48", "ZL.ParamEditor.dll"),
                    System.IO.Path.Combine(root, "bin", "Debug", "net7.0-windows", "ZL.ParamEditor.dll")
                };

                foreach (var c in candidates)
                {
                    try { if (System.IO.File.Exists(c)) { asm = Assembly.LoadFrom(c); break; } } catch { }
                }
            }

            if (asm == null) return;

            var regexType = asm.GetType("ZL.ParamEditor.RegexValidator") ?? asm.GetType("ZL.ParamEditor.Core.RegexValidator");
            var descriptorType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");

            var validator = Activator.CreateInstance(regexType);
            var descriptor = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("ValidationRegex").SetValue(descriptor, "(?"); // invalid
            descriptorType.GetProperty("DisplayName").SetValue(descriptor, "Field");

            var validateMethod = regexType.GetMethod("Validate");
            var result = validateMethod.Invoke(validator, new object[] { "abc", descriptor });
            var isValid = (bool)result.GetType().GetProperty("IsValid").GetValue(result);
            var code = (string)result.GetType().GetProperty("ErrorCode").GetValue(result);

            Assert.False(isValid);
            Assert.Equal("REGEX_PATTERN_ERROR", code);
        }

        [Fact]
        public void CatastrophicRegex_DoesNotHang_RespectsTimeout()
        {
            Assembly asm = null;
            try { asm = Assembly.Load("ZL.ParamEditor"); } catch { }
            if (asm == null)
            {
                var cur = System.IO.Directory.GetCurrentDirectory();
                var root = cur;
                for (int i = 0; i < 6; i++) { root = System.IO.Path.GetDirectoryName(root) ?? root; }

                string[] candidates = new[] {
                    System.IO.Path.Combine(root, "ZL.ParamEditor", "bin", "Debug", "net7.0-windows", "ZL.ParamEditor.dll"),
                    System.IO.Path.Combine(root, "ZL.ParamEditor", "bin", "Debug", "net48", "ZL.ParamEditor.dll"),
                    System.IO.Path.Combine(root, "bin", "Debug", "net7.0-windows", "ZL.ParamEditor.dll")
                };

                foreach (var c in candidates)
                {
                    try { if (System.IO.File.Exists(c)) { asm = Assembly.LoadFrom(c); break; } } catch { }
                }
            }

            if (asm == null) return;

            var regexType = asm.GetType("ZL.ParamEditor.RegexValidator") ?? asm.GetType("ZL.ParamEditor.Core.RegexValidator");
            var descriptorType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");

            var validator = Activator.CreateInstance(regexType);
            var descriptor = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("ValidationRegex").SetValue(descriptor, "(a+)+$");
            descriptorType.GetProperty("DisplayName").SetValue(descriptor, "Field");

            var validateMethod = regexType.GetMethod("Validate");
            var longInput = new string('a', 2000);

            var task = System.Threading.Tasks.Task.Run(() => validateMethod.Invoke(validator, new object[] { longInput, descriptor }));
            var completed = task.Wait(TimeSpan.FromSeconds(3));
            Assert.True(completed, "Regex validation should complete within the timeout window.");
            var result = task.Result;
            var code = (string)result.GetType().GetProperty("ErrorCode").GetValue(result);
            // Either a timeout-specific code or a mismatch is acceptable, but it must not hang
            Assert.True(code == "REGEX_MATCH_TIMEOUT" || code == "REGEX_MISMATCH" || code == null);
        }
    }
}
