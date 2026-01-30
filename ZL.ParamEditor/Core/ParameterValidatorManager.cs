using System;
using System.Collections.Generic;
using System.Linq;
using ZL.ParamEditor.Core;

namespace ZL.ParamEditor
{
    /// <summary>
    /// 参数验证器管理器
    /// 集中管理和协调参数验证
    /// </summary>
    public class ParameterValidatorManager
    {
        private readonly object _lock = new object();
        // 支持每个参数注册多个同步验证器
        private readonly Dictionary<string, List<IParameterValidator>> _validators = new Dictionary<string, List<IParameterValidator>>();
        private readonly List<IParameterValidator> _globalValidators = new List<IParameterValidator>();
        // 支持每个参数注册多个异步验证器
        private readonly Dictionary<string, List<IAsyncParameterValidator>> _asyncValidators = new Dictionary<string, List<IAsyncParameterValidator>>();
        private readonly List<IAsyncParameterValidator> _globalAsyncValidators = new List<IAsyncParameterValidator>();

        public ParameterValidatorManager()
        {
            // 注册默认验证器
            RegisterDefaultValidators();
        }

        /// <summary>
        /// 注册默认验证器
        /// </summary>
        private void RegisterDefaultValidators()
        {
            RegisterGlobalValidator(new RequiredFieldValidator());
            RegisterGlobalValidator(new IpAddressParameterValidator());
            RegisterGlobalValidator(new RegexValidator());
            RegisterGlobalValidator(new RangeValidator());
        }

        /// <summary>
        /// 注册全局验证器（应用到所有参数）
        /// </summary>
        public void RegisterGlobalValidator(IParameterValidator validator)
        {
            if (validator == null) return;
            lock (_lock)
            {
                if (!_globalValidators.Contains(validator))
                    _globalValidators.Add(validator);
            }
        }

        /// <summary>
        /// 注册特定参数的验证器
        /// </summary>
        public void RegisterParameterValidator(string parameterKey, IParameterValidator validator)
        {
            if (string.IsNullOrEmpty(parameterKey) || validator == null)
                return;

            lock (_lock)
            {
                if (!_validators.TryGetValue(parameterKey, out var list))
                {
                    list = new List<IParameterValidator>();
                    _validators[parameterKey] = list;
                }

                if (!list.Contains(validator))
                    list.Add(validator);
            }
        }

        /// <summary>
        /// 移除特定参数的同步验证器
        /// </summary>
        public void RemoveParameterValidator(string parameterKey, IParameterValidator validator)
        {
            if (string.IsNullOrEmpty(parameterKey) || validator == null)
                return;

            lock (_lock)
            {
                if (_validators.TryGetValue(parameterKey, out var list))
                {
                    list.Remove(validator);
                    if (list.Count == 0)
                        _validators.Remove(parameterKey);
                }
            }
        }

        /// <summary>
        /// 注册全局异步验证器（应用到所有参数）
        /// </summary>
        public void RegisterGlobalAsyncValidator(IAsyncParameterValidator validator)
        {
            if (validator == null) return;
            lock (_lock)
            {
                if (!_globalAsyncValidators.Contains(validator))
                    _globalAsyncValidators.Add(validator);
            }
        }

        /// <summary>
        /// 注册特定参数的异步验证器
        /// </summary>
        public void RegisterParameterAsyncValidator(string parameterKey, IAsyncParameterValidator validator)
        {
            if (string.IsNullOrEmpty(parameterKey) || validator == null)
                return;

            lock (_lock)
            {
                if (!_asyncValidators.TryGetValue(parameterKey, out var list))
                {
                    list = new List<IAsyncParameterValidator>();
                    _asyncValidators[parameterKey] = list;
                }

                if (!list.Contains(validator))
                    list.Add(validator);
            }
        }

        /// <summary>
        /// 移除特定参数的异步验证器
        /// </summary>
        public void RemoveParameterAsyncValidator(string parameterKey, IAsyncParameterValidator validator)
        {
            if (string.IsNullOrEmpty(parameterKey) || validator == null)
                return;

            lock (_lock)
            {
                if (_asyncValidators.TryGetValue(parameterKey, out var list))
                {
                    list.Remove(validator);
                    if (list.Count == 0)
                        _asyncValidators.Remove(parameterKey);
                }
            }
        }

        /// <summary>
        /// 移除全局验证器
        /// </summary>
        public void RemoveGlobalValidator(IParameterValidator validator)
        {
            lock (_lock)
            {
                _globalValidators.Remove(validator);
            }
        }

        /// <summary>
        /// 清除所有验证器
        /// </summary>
        public void ClearAll()
        {
            lock (_lock)
            {
                _validators.Clear();
                _globalValidators.Clear();
                _asyncValidators.Clear();
                _globalAsyncValidators.Clear();
            }
        }

        /// <summary>
        /// 验证单个参数（同步验证器）。
        /// </summary>
        /// <param name="parameterKey">参数键名</param>
        /// <param name="value">要验证的值</param>
        /// <param name="descriptor">参数描述符（用于基于元数据的验证）</param>
        /// <returns>返回 <see cref="ValidationResult"/>，表示验证是否通过以及失败信息</returns>
        public ValidationResult ValidateParameter(string parameterKey, object value, ParameterDescriptor descriptor)
        {
            var composite = new CompositeValidator();

            // 复制当前全局验证器与特定参数验证器的快照以防止在并发修改期间抛出异常
            List<IParameterValidator> globalsSnapshot;
            List<IParameterValidator> specificValidators = null;
            lock (_lock)
            {
                globalsSnapshot = new List<IParameterValidator>(_globalValidators);
                if (_validators.TryGetValue(parameterKey, out var list))
                    specificValidators = new List<IParameterValidator>(list);
            }

            // 添加全局验证器
            foreach (var validator in globalsSnapshot)
            {
                composite.Add(validator);
            }

            // 添加特定参数的验证器（支持多个）
            if (specificValidators != null)
            {
                foreach (var v in specificValidators)
                    composite.Add(v);
            }

            return composite.Validate(value, descriptor);
        }

        /// <summary>
        /// 异步验证单个参数（逐个执行已注册的异步验证器，遇到失败或异常将返回失败结果）。
        /// </summary>
        /// <param name="parameterKey">参数键名</param>
        /// <param name="value">要验证的值</param>
        /// <param name="descriptor">参数描述符（用于基于元数据的验证）</param>
        /// <returns>返回一个包含验证结果的任务 (<see cref="ValidationResult"/>)</returns>
        public async System.Threading.Tasks.Task<ValidationResult> ValidateParameterAsync(
            string parameterKey, object value, ParameterDescriptor descriptor)
        {
            var asyncValidators = new List<IAsyncParameterValidator>();

            lock (_lock)
            {
                asyncValidators.AddRange(_globalAsyncValidators);
                if (_asyncValidators.TryGetValue(parameterKey, out var list))
                    asyncValidators.AddRange(list);
            }

            foreach (var validator in asyncValidators)
            {
                try
                {
                    var result = await validator.ValidateAsync(value, descriptor).ConfigureAwait(false);
                    if (!result.IsValid)
                        return result;
                }
                catch (Exception ex)
                {
                    // 将异步验证器抛出的异常转换为验证失败，避免未捕获异常导致上层崩溃
                    return ValidationResult.Failure($"异步验证器 {validator?.ValidatorName ?? "Unknown"} 抛出异常: {ex.Message}", "VALIDATOR_EXCEPTION");
                }
            }

            return ValidationResult.Success();
        }

        /// <summary>
        /// 验证多个参数
        /// </summary>
        public Dictionary<string, ValidationResult> ValidateParameters(
            Dictionary<string, object> values,
            List<ParameterDescriptor> descriptors)
        {
            var results = new Dictionary<string, ValidationResult>();

            foreach (var descriptor in descriptors ?? new List<ParameterDescriptor>())
            {
                if (values.TryGetValue(descriptor.Key, out var value))
                {
                    results[descriptor.Key] = ValidateParameter(descriptor.Key, value, descriptor);
                }
            }

            return results;
        }

        /// <summary>
        /// 检查所有验证结果是否都通过
        /// </summary>
        public bool AreAllValid(Dictionary<string, ValidationResult> results)
        {
            return results.Values.All(r => r.IsValid);
        }

        /// <summary>
        /// 获取所有验证失败的参数
        /// </summary>
        public List<string> GetFailedParameters(Dictionary<string, ValidationResult> results)
        {
            return results
                .Where(kvp => !kvp.Value.IsValid)
                .Select(kvp => kvp.Key)
                .ToList();
        }
    }

    /// <summary>
    /// 参数编辑器状态跟踪器
    /// 用于跟踪参数的改变和撤销/重做
    /// </summary>
    public class ParameterStateTracker
    {
        public class ParameterState
        {
            public string ParameterKey { get; set; }
            public object OldValue { get; set; }
            public object NewValue { get; set; }
            public DateTime Timestamp { get; set; }
        }

        private readonly Stack<ParameterState> _undoStack = new Stack<ParameterState>();
        private readonly Stack<ParameterState> _redoStack = new Stack<ParameterState>();
        private readonly Dictionary<string, object> _currentValues = new Dictionary<string, object>();
        // 保护历史记录与当前值的并发访问
        private readonly object _stateLock = new object();

        /// <summary>
        /// 设置当前值（不会记录为变更）。线程安全。
        /// </summary>
        public void SetCurrentValue(string parameterKey, object value)
        {
            if (parameterKey == null)
                return;

            lock (_stateLock)
            {
                _currentValues[parameterKey] = value;
            }
        }

        /// <summary>
        /// 记录参数值改变。线程安全。
        /// </summary>
        public void RecordChange(string parameterKey, object oldValue, object newValue)
        {
            if (parameterKey == null)
                return;

            lock (_stateLock)
            {
                _undoStack.Push(new ParameterState
                {
                    ParameterKey = parameterKey,
                    OldValue = oldValue,
                    NewValue = newValue,
                    Timestamp = DateTime.Now
                });

                _redoStack.Clear();
                _currentValues[parameterKey] = newValue;
            }
        }

        /// <summary>
        /// 获取当前参数值（线程安全）。
        /// </summary>
        public object GetCurrentValue(string parameterKey)
        {
            if (parameterKey == null) return null;
            lock (_stateLock)
            {
                return _currentValues.TryGetValue(parameterKey, out var value) ? value : null;
            }
        }

        /// <summary>
        /// 是否可以撤销
        /// </summary>
        public bool CanUndo { get { lock (_stateLock) { return _undoStack.Count > 0; } } }

        /// <summary>
        /// 是否可以重做
        /// </summary>
        public bool CanRedo { get { lock (_stateLock) { return _redoStack.Count > 0; } } }

        /// <summary>
        /// 撤销上一次改变（线程安全）
        /// </summary>
        public ParameterState Undo()
        {
            lock (_stateLock)
            {
                if (_undoStack.Count == 0)
                    return null;

                var state = _undoStack.Pop();
                _redoStack.Push(state);
                _currentValues[state.ParameterKey] = state.OldValue;
                return state;
            }
        }

        /// <summary>
        /// 重做上一次撤销的改变（线程安全）
        /// </summary>
        public ParameterState Redo()
        {
            lock (_stateLock)
            {
                if (_redoStack.Count == 0)
                    return null;

                var state = _redoStack.Pop();
                _undoStack.Push(state);
                _currentValues[state.ParameterKey] = state.NewValue;
                return state;
            }
        }

        /// <summary>
        /// 清除历史记录（线程安全）
        /// </summary>
        public void Clear()
        {
            lock (_stateLock)
            {
                _undoStack.Clear();
                _redoStack.Clear();
                _currentValues.Clear();
            }
        }

        /// <summary>
        /// 获取撤销栈的深度
        /// </summary>
        public int UndoStackDepth => _undoStack.Count;

        /// <summary>
        /// 获取重做栈的深度
        /// </summary>
        public int RedoStackDepth => _redoStack.Count;
    }
}
