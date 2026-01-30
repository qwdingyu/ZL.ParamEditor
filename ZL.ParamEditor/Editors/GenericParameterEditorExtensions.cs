using System;
using System.Collections.Generic;
using System.Drawing;
using ZL.ParamEditor.Core;

namespace ZL.ParamEditor
{
    /// <summary>
    /// GenericParameterEditor 的扩展方法和功能增强
    /// 保留原有功能，添加新的事件系统和主题管理
    /// </summary>
    public static class GenericParameterEditorExtensions
    {
        /// <summary>
        /// 为编辑器应用主题配置
        /// 这个扩展方法允许动态地改变编辑器的主题
        /// </summary>
        public static void ApplyTheme(this GenericParameterEditor editor, ThemeConfiguration theme)
        {
            if (editor == null || theme == null)
                return;

            editor.SetTheme(theme);
            editor.ApplyThemeToControls();

            // 重新绘制所有子控件
            editor.Refresh();
        }

        /// <summary>
        /// 应用预设主题
        /// </summary>
        public static void ApplyDefaultTheme(this GenericParameterEditor editor)
        {
            editor.ApplyTheme(ThemeConfiguration.CreateDefault());
        }

        /// <summary>
        /// 应用深色主题
        /// </summary>
        public static void ApplyDarkTheme(this GenericParameterEditor editor)
        {
            editor.ApplyTheme(ThemeConfiguration.CreateDark());
        }

        /// <summary>
        /// 应用蓝色主题
        /// </summary>
        public static void ApplyBlueTheme(this GenericParameterEditor editor)
        {
            editor.ApplyTheme(ThemeConfiguration.CreateBlue());
        }

        /// <summary>
        /// 应用绿色主题
        /// </summary>
        public static void ApplyGreenTheme(this GenericParameterEditor editor)
        {
            editor.ApplyTheme(ThemeConfiguration.CreateGreen());
        }

        /// <summary>
        /// 获取当前主题配置
        /// </summary>
        public static ThemeConfiguration GetCurrentTheme(this GenericParameterEditor editor)
        {
            return editor.CurrentTheme;
        }
    }

    /// <summary>
    /// 参数编辑器配置生成器，用于流式构建编辑器配置
    /// </summary>
    public class GenericParameterEditorBuilder
    {
        private Color _backColor;
        private Color _fontColor;
        private Font _customFont;
        private readonly List<Action<GenericParameterEditor>> _configurations = new List<Action<GenericParameterEditor>>();

        public GenericParameterEditorBuilder()
        {
            // 使用默认主题
            var theme = ThemeConfiguration.CreateDefault();
            _backColor = theme.BackgroundColor;
            _fontColor = theme.ForegroundColor;
            _customFont = theme.CustomFont;
        }

        /// <summary>
        /// 设置主题
        /// </summary>
        public GenericParameterEditorBuilder WithTheme(ThemeConfiguration theme)
        {
            if (theme != null)
            {
                _backColor = theme.BackgroundColor;
                _fontColor = theme.ForegroundColor;
                _customFont = theme.CustomFont;
            }
            return this;
        }

        /// <summary>
        /// 设置背景色
        /// </summary>
        public GenericParameterEditorBuilder WithBackgroundColor(Color color)
        {
            _backColor = color;
            return this;
        }

        /// <summary>
        /// 设置前景色
        /// </summary>
        public GenericParameterEditorBuilder WithForegroundColor(Color color)
        {
            _fontColor = color;
            return this;
        }

        /// <summary>
        /// 设置自定义字体
        /// </summary>
        public GenericParameterEditorBuilder WithFont(Font font)
        {
            _customFont = font;
            return this;
        }

        /// <summary>
        /// 添加初始化配置
        /// </summary>
        public GenericParameterEditorBuilder Configure(Action<GenericParameterEditor> configuration)
        {
            if (configuration != null)
                _configurations.Add(configuration);
            return this;
        }

        /// <summary>
        /// 构建编辑器实例
        /// </summary>
        public GenericParameterEditor Build()
        {
            var editor = new GenericParameterEditor(_backColor, _fontColor, _customFont);

            foreach (var config in _configurations)
            {
                config?.Invoke(editor);
            }

            return editor;
        }
    }

    /// <summary>
    /// 参数编辑器配置辅助类
    /// </summary>
    public static class GenericParameterEditorConfig
    {
        /// <summary>
        /// 使用流式 API 创建编辑器
        /// </summary>
        public static GenericParameterEditorBuilder CreateBuilder()
        {
            return new GenericParameterEditorBuilder();
        }

        /// <summary>
        /// 使用主题快速创建编辑器
        /// </summary>
        public static GenericParameterEditor CreateWithTheme(ThemeConfiguration theme)
        {
            return new GenericParameterEditorBuilder()
                .WithTheme(theme)
                .Build();
        }

        /// <summary>
        /// 创建默认主题的编辑器
        /// </summary>
        public static GenericParameterEditor CreateDefault()
        {
            return CreateWithTheme(ThemeConfiguration.CreateDefault());
        }

        /// <summary>
        /// 创建深色主题的编辑器
        /// </summary>
        public static GenericParameterEditor CreateDark()
        {
            return CreateWithTheme(ThemeConfiguration.CreateDark());
        }

        /// <summary>
        /// 创建蓝色主题的编辑器
        /// </summary>
        public static GenericParameterEditor CreateBlue()
        {
            return CreateWithTheme(ThemeConfiguration.CreateBlue());
        }

        /// <summary>
        /// 创建绿色主题的编辑器
        /// </summary>
        public static GenericParameterEditor CreateGreen()
        {
            return CreateWithTheme(ThemeConfiguration.CreateGreen());
        }
    }
}
