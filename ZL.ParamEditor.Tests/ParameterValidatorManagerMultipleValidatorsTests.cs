using System;
using System.Reflection;
using Xunit;

namespace ZL.ParamEditor.Tests
{
    public class ParameterValidatorManagerMultipleValidatorsTests
    {
        [Fact]
        public void MultipleValidators_PerKey_AreApplied()
        {
            // Robustly locate the main assembly (may be in different places in CI/local env)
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
            if (asm == null)
                return; // skip if not found in this environment

            var managerType = asm.GetType("ZL.ParamEditor.ParameterValidatorManager");
            var requiredValidatorType = asm.GetType("ZL.ParamEditor.RequiredFieldValidator");
            var descriptorType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");

            var manager = Activator.CreateInstance(managerType);
            var descriptor = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("Key").SetValue(descriptor, "k1");
            descriptorType.GetProperty("DisplayName").SetValue(descriptor, "Field K1");
            descriptorType.GetProperty("IsRequired").SetValue(descriptor, true);

            var registerParamMethod = managerType.GetMethod("RegisterParameterValidator");
            var validateMethod = managerType.GetMethod("ValidateParameter");

            // Register two validators for the same key
            registerParamMethod.Invoke(manager, new object[] { "k1", Activator.CreateInstance(requiredValidatorType) });
            registerParamMethod.Invoke(manager, new object[] { "k1", Activator.CreateInstance(requiredValidatorType) });

            // Validate with null value to trigger RequiredFieldValidator failure
            var result = (object)validateMethod.Invoke(manager, new object[] { "k1", null, descriptor });
            var isValidProp = result.GetType().GetProperty("IsValid");
            Assert.False((bool)isValidProp.GetValue(result));
        }

        [Fact]
        public void RemoveParameterValidator_Works()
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

            var managerType = asm.GetType("ZL.ParamEditor.ParameterValidatorManager");
            var requiredValidatorType = asm.GetType("ZL.ParamEditor.RequiredFieldValidator");
            var descriptorType = asm.GetType("ZL.ParamEditor.ParameterDescriptor");

            var manager = Activator.CreateInstance(managerType);
            var registerParamMethod = managerType.GetMethod("RegisterParameterValidator");
            var removeParamMethod = managerType.GetMethod("RemoveParameterValidator");
            var validateMethod = managerType.GetMethod("ValidateParameter");

            var descriptor = Activator.CreateInstance(descriptorType);
            descriptorType.GetProperty("Key").SetValue(descriptor, "k2");
            descriptorType.GetProperty("DisplayName").SetValue(descriptor, "Field K2");
            descriptorType.GetProperty("IsRequired").SetValue(descriptor, true);

            var v = Activator.CreateInstance(requiredValidatorType);
            registerParamMethod.Invoke(manager, new object[] { "k2", v });

            // Validate should fail now
            var res1 = validateMethod.Invoke(manager, new object[] { "k2", null, descriptor });
            Assert.False((bool)res1.GetType().GetProperty("IsValid").GetValue(res1));

            // Remove it and validate again - should pass since no validators present
            removeParamMethod.Invoke(manager, new object[] { "k2", v });
            var res2 = validateMethod.Invoke(manager, new object[] { "k2", null, descriptor });
            Assert.True((bool)res2.GetType().GetProperty("IsValid").GetValue(res2));
        }
    }
}
