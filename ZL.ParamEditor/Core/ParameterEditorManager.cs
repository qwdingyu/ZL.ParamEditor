using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    /// <summary>
    /// 管理 GenericParameterEditor 实例的整个生命周期，
    /// 包括在 Panel 中动态创建层级UI、验证、数据应用和资源清理。
    /// </summary>
    public class ParameterEditorManager : IDisposable
    {
        private readonly Panel _mainPanel;
        private readonly ErrorProvider _errorProvider;
        private readonly Func<EditorKit> _editorKitFactory;
        private readonly List<EditorKit> _activeKits = new List<EditorKit>();

        /// <summary>
        /// 初始化参数编辑器管理器。
        /// </summary>
        /// <param name="mainPanel">用于动态添加控件的根 Panel 控件。</param>
        /// <param name="errorProvider">用于显示验证错误的 ErrorProvider 控件。</param>
        /// <param name="editorKitFactory">
        /// 一个工厂函数，用于创建新的 EditorKit 实例。
        /// </param>
        public ParameterEditorManager(Panel mainPanel, ErrorProvider errorProvider, Func<EditorKit> editorKitFactory)
        {
            _mainPanel = mainPanel ?? throw new ArgumentNullException(nameof(mainPanel));
            _errorProvider = errorProvider ?? throw new ArgumentNullException(nameof(errorProvider));
            _editorKitFactory = editorKitFactory ?? throw new ArgumentNullException(nameof(editorKitFactory));
        }

        public EditorKit CreateEditorKit()
        {
            return _editorKitFactory();
        }

        /// <summary>
        /// 【核心方法】为任何层级数据结构递归地构建编辑器UI。
        /// </summary>
        /// <typeparam name="T">数据节点的泛型类型 (例如: StepConfig)。</typeparam>
        /// <param name="rootNodes">层级结构的顶层节点集合。</param>
        /// <param name="getChildren">一个函数，用于从父节点获取其子节点集合。</param>
        /// <param name="createEditorKitForNode">一个函数，为给定的节点创建并配置好一个 EditorKit 实例。</param>
        /// <param name="getNodeName">一个函数，用于获取节点的名称作为 GroupBox 的标题。</param>
        public void BuildEditorsForHierarchy<T>(
            IEnumerable<T> rootNodes,
            Func<T, IEnumerable<T>> getChildren,
            Func<T, EditorKit> createEditorKitForNode,
            Func<T, int, string> getNodeName // getNodeName 现在接收层级深度 level
            ) where T : class
        {
            ExecuteOnUiThread(() =>
            {
                _mainPanel.SuspendDrawing();
                // 在开始任何UI操作之前，暂停主 Panel 的布局逻辑
                _mainPanel.SuspendLayout();
                try
                {
                    Clear();
                    if (rootNodes == null) return;

                    foreach (var node in rootNodes)
                    {
                        // 从顶层开始递归，初始层级为 0
                        AddNodeRecursive(_mainPanel, node, getChildren, createEditorKitForNode, getNodeName, 0);
                    }
                }
                finally
                {
                    // 所有UI操作完成后，恢复布局逻辑，并强制执行一次布局和绘制
                    _mainPanel.ResumeLayout(true); // 参数 true 表示立即执行布局
                    _mainPanel.ResumeDrawing(true);
                }
            });
        }

        private void AddNodeRecursive<T>(
            Control parentControl,
            T currentNode,
            Func<T, IEnumerable<T>> getChildren,
            Func<T, EditorKit> createEditorKitForNode,
            Func<T, int, string> getNodeName,
            int level) where T : class
        {
            // 1. 创建 GroupBox 作为当前节点的容器
            var group = new GroupBox
            {
                Text = getNodeName(currentNode, level), // 使用委托生成标题
                Dock = DockStyle.Top, // 自动在父容器中从上到下排列
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(10, 15, 10, 10), // 顶部留多一点空间给标题
                Margin = new Padding(5)
            };

            // 2. 为当前节点创建并配置编辑器
            var kit = createEditorKitForNode(currentNode);
            _activeKits.Add(kit);
            group.BackColor = kit.Editor.CurrentTheme.BackgroundColor;
            group.ForeColor = kit.Editor.CurrentTheme.ForegroundColor;

            // 检查编辑器是否有内容，如果有，则添加到 GroupBox
            if (kit.Editor.HasContent)
            {
                kit.Editor.Dock = DockStyle.Top;
                group.Controls.Add(kit.Editor);
            }

            // 3. 将 GroupBox 添加到父容器中
            parentControl.Controls.Add(group);
            //// 将 group 置于最底层，这样后添加的 group 就会显示在它下面
            //parentControl.Controls.SetChildIndex(group, parentControl.Controls.Count - 1);
            // 将新添加的 group 放到控件列表的“前面”，这样它就会显示在顶部
            // 因为 DockStyle.Top 的停靠顺序是从下往上的
            parentControl.Controls.SetChildIndex(group, 0);

            // 4. 获取子节点并为它们递归创建UI
            var children = getChildren(currentNode)?.ToList();
            if (children != null && children.Any())
            {
                // **关键**：递归调用，将当前创建的 GroupBox 作为子节点的新父容器
                foreach (var child in children.Reverse<T>()) // 反转列表确保添加顺序正确 (Dock.Top)
                {
                    AddNodeRecursive(group, child, getChildren, createEditorKitForNode, getNodeName, level + 1);
                }
            }
        }
        #region --- Unchanged Methods ---
        public bool ValidateAll()
        {
            return ExecuteOnUiThread(() =>
            {
                _errorProvider.Clear();
                bool isAllValid = true;
                foreach (var kit in _activeKits)
                {
                    isAllValid &= kit.Editor.ValidateInput(_errorProvider);
                }
                return isAllValid;
            });
        }

        public void ApplyAllChanges()
        {
            ExecuteOnUiThread(() =>
            {
                foreach (var kit in _activeKits)
                {
                    kit.Editor.ApplyChanges();
                }
            });
        }

        public bool Save(Action postSaveAction = null, string validationFailedMessage = null)
        {
            return ExecuteOnUiThread(() =>
            {
                if (!ValidateAll())
                {
                    MessageBox.Show(validationFailedMessage ?? "部分参数输入有误，请检查红色提示！",
                                    "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                ApplyAllChanges();
                postSaveAction?.Invoke();
                return true;
            });
        }
        #endregion

        /// <summary>
        /// 清理所有动态创建的编辑器和控件，并释放资源。
        /// </summary>
        public void Clear()
        {
            ExecuteOnUiThread(() =>
            {
                foreach (var kit in _activeKits)
                {
                    try { kit.Dispose(); } catch { }
                }
                _activeKits.Clear();
                // Dispose and remove all controls from main panel to avoid leaks
                foreach (Control c in _mainPanel.Controls.Cast<Control>().ToList())
                {
                    _mainPanel.Controls.Remove(c);
                    try { c.Dispose(); } catch { }
                }
            });
        }

        // Overlay 控件，用于显示短暂的过渡提示（例如：切换用户角色）
        private Panel _overlayPanel; // 用于显示过渡提示
        private Label _overlayLabel;
        private ProgressBar _overlayProgress; // 中央的进度指示器（Marquee）

        // 渐隐动画计时器：用于控制渐入/渐出效果并保证 overlay 至少显示一定时间以避免闪烁
        private System.Windows.Forms.Timer _overlayTimer;
        private DateTime _overlayShownAt;
        private int _overlayMinVisibleMs = 300; // overlay 最少显示时间（毫秒）
        private int _overlayFadeStep = 25; // 每次定时器步进的 alpha 增量
        private int _overlayTargetAlpha = 192; // 渐入后的目标 alpha
        private bool _overlayFadingOut = false;

        /// <summary>
        /// 释放资源并清理 overlay（若存在）。
        /// </summary>
        public void Dispose()
        {
            Clear();
            // 清理 overlay
            if (_overlayPanel != null)
            {
                try { _overlayPanel.Dispose(); } catch { }
                _overlayPanel = null;
                _overlayLabel = null;
            }

            // 停止并释放 overlay 计时器
            if (_overlayTimer != null)
            {
                try { _overlayTimer.Stop(); _overlayTimer.Dispose(); } catch { }
                _overlayTimer = null;
            }
        }

        /// <summary>
        /// 在主面板上显示一个过渡遮罩，带有消息文本和进度指示器，并使用渐入动画以提升体验流畅感。
        /// </summary>
        /// <param name="message">显示的文本消息（若为 null，将显示“请稍候...”）</param>
        private void ShowOverlay(string message)
        {
            ExecuteOnUiThread(() =>
            {
                if (_overlayPanel != null) return;

                // 中心容器（用于居中显示文本与进度）
                var center = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.Transparent };

                _overlayPanel = new Panel
                {
                    BackColor = System.Drawing.Color.FromArgb(0, System.Drawing.Color.Black), // 从透明开始用于渐入
                    Dock = DockStyle.Fill
                };

                _overlayLabel = new Label
                {
                    AutoSize = false,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    ForeColor = System.Drawing.Color.White,
                    Dock = DockStyle.Top,
                    Height = 32,
                    Text = message ?? "请稍候..."
                };

                _overlayProgress = new ProgressBar
                {
                    Style = ProgressBarStyle.Marquee,
                    MarqueeAnimationSpeed = 30,
                    Height = 10,
                    Dock = DockStyle.Top
                };

                // 用一个内置面板把 Label 和 ProgressBar 居中
                var inner = new Panel { Width = 280, Height = 80, BackColor = System.Drawing.Color.Transparent };
                inner.Controls.Add(_overlayProgress);
                inner.Controls.Add(_overlayLabel);
                _overlayLabel.Top = 6;
                _overlayProgress.Top = _overlayLabel.Bottom + 6;
                inner.Left = Math.Max(0, (_mainPanel.ClientSize.Width - inner.Width) / 2);
                inner.Top = Math.Max(0, (_mainPanel.ClientSize.Height - inner.Height) / 2);

                _overlayPanel.Controls.Add(center);
                _overlayPanel.Controls.Add(inner);

                _mainPanel.Controls.Add(_overlayPanel);
                _mainPanel.Controls.SetChildIndex(_overlayPanel, 0);
                _overlayPanel.BringToFront();

                // 创建或重用计时器来做渐入动画
                if (_overlayTimer == null)
                {
                    _overlayTimer = new System.Windows.Forms.Timer { Interval = 20 };
                    _overlayTimer.Tick += (s, e) =>
                    {
                        try { OverlayTimer_Tick(); } catch { }
                    };
                }

                _overlayFadingOut = false;
                _overlayShownAt = DateTime.UtcNow;
                _overlayTimer.Start();
            });
        }

        /// <summary>
        /// 隐藏 overlay（带最短显示时长保证），使用渐出动画以获得更平滑的体验。
        /// </summary>
        private void HideOverlay()
        {
            ExecuteOnUiThread(() =>
            {
                if (_overlayPanel == null) return;

                var elapsed = (DateTime.UtcNow - _overlayShownAt).TotalMilliseconds;
                var remaining = _overlayMinVisibleMs - (int)elapsed;
                if (remaining > 0)
                {
                    // 确保至少显示最短时间，使用单次延迟后再开始渐出
                    var t = new System.Windows.Forms.Timer { Interval = remaining };
                    t.Tick += (s, e) =>
                    {
                        try { t.Stop(); t.Dispose(); } catch { }
                        StartFadeOut();
                    };
                    t.Start();
                }
                else
                {
                    StartFadeOut();
                }
            });
        }

        private void OverlayTimer_Tick()
        {
            if (_overlayPanel == null || _overlayPanel.IsDisposed) return;

            var current = _overlayPanel.BackColor.A;
            if (!_overlayFadingOut)
            {
                int next = Math.Min(_overlayTargetAlpha, current + _overlayFadeStep);
                _overlayPanel.BackColor = System.Drawing.Color.FromArgb(next, System.Drawing.Color.Black);
                if (next >= _overlayTargetAlpha)
                {
                    // 达到目标 alpha，停止定时器
                    try { _overlayTimer.Stop(); } catch { }
                }
            }
            else
            {
                int next = Math.Max(0, current - _overlayFadeStep);
                _overlayPanel.BackColor = System.Drawing.Color.FromArgb(next, System.Drawing.Color.Black);
                if (next <= 0)
                {
                    // 完成渐出：移除并释放 overlay
                    try
                    {
                        _overlayTimer.Stop();
                    }
                    catch { }

                    try
                    {
                        _mainPanel.Controls.Remove(_overlayPanel);
                        _overlayPanel.Dispose();
                    }
                    catch { }
                    _overlayPanel = null;
                    _overlayLabel = null;
                    try { _overlayProgress?.Dispose(); } catch { }
                    _overlayProgress = null;
                }
            }
        }

        private void StartFadeOut()
        {
            if (_overlayPanel == null) return;
            _overlayFadingOut = true;
            if (_overlayTimer != null && !_overlayTimer.Enabled)
            {
                try { _overlayTimer.Start(); } catch { }
            }
        }

        /// <summary>
        /// 全局切换用户角色: 遍历所有活跃的 EditorKit 并将角色应用到其中的编辑器，
        /// 以便在切换用户后界面能立即反映权限变化（例如隐藏/显示某些参数）。
        /// 显示一个简单的过渡遮罩以提示用户，并异步在 UI 线程应用更改以减轻卡顿感。
        /// </summary>
        /// <param name="role">目标用户角色</param>
        public void SetUserRole(UserRole role)
        {
            ShowOverlay("正在切换用户角色...");

            // 使用 BeginInvoke 异步在 UI 线程上进行大量更新，避免在调用线程（可能为 UI 线程）上长时间阻塞
            if (_mainPanel != null)
            {
                try
                {
                    _mainPanel.BeginInvoke(new Action(() =>
                    {
                        try
                        {
                            foreach (var kit in _activeKits)
                            {
                                try { kit.Editor.SetUserRole(role); } catch { }
                            }
                        }
                        finally
                        {
                            HideOverlay();
                        }
                    }));
                }
                catch
                {
                    // 如果 BeginInvoke 不可用或失败，回退到同步执行（并确保隐藏 overlay）
                    try
                    {
                        foreach (var kit in _activeKits)
                        {
                            try { kit.Editor.SetUserRole(role); } catch { }
                        }
                    }
                    finally { HideOverlay(); }
                }
            }
            else
            {
                // 没有主面板则立即执行并移除 overlay
                try
                {
                    foreach (var kit in _activeKits)
                    {
                        try { kit.Editor.SetUserRole(role); } catch { }
                    }
                }
                finally { HideOverlay(); }
            }
        }

        /// <summary>
        /// Helper: execute an action on the UI thread synchronously when needed.
        /// </summary>
        private void ExecuteOnUiThread(Action action)
        {
            if (action == null) return;
            if (_mainPanel.InvokeRequired)
            {
                _mainPanel.Invoke(action);
            }
            else
            {
                action();
            }
        }

        /// <summary>
        /// Helper: execute a function on the UI thread and return its result.
        /// </summary>
        private T ExecuteOnUiThread<T>(Func<T> func)
        {
            if (func == null) return default(T);
            if (_mainPanel.InvokeRequired)
            {
                return (T)_mainPanel.Invoke(func);
            }
            else
            {
                return func();
            }
        }
    }
}
