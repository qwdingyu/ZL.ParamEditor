using System;
using System.Drawing;

namespace ZL.ParamEditor.Core
{
    /// <summary>
    /// 集中管理参数编辑器的所有主题配置。
    /// 保留并增强原有的主题颜色系统（核心特色）。
    /// </summary>
    public class ThemeConfiguration : IDisposable
    {
        /// <summary>
        /// 编辑器背景色
        /// </summary>
        public Color BackgroundColor { get; set; }

        /// <summary>
        /// 编辑器前景色（文字颜色）
        /// </summary>
        public Color ForegroundColor { get; set; }

        /// <summary>
        /// 自定义字体
        /// </summary>
        public Font CustomFont { get; set; }

        private bool disposed = false;
        /// <summary>
        /// 错误消息的背景色
        /// </summary>
        public Color ErrorBackgroundColor { get; set; }

        /// <summary>
        /// 错误消息的文字颜色
        /// </summary>
        public Color ErrorForegroundColor { get; set; }

        /// <summary>
        /// 警告消息的背景色
        /// </summary>
        public Color WarningBackgroundColor { get; set; }

        /// <summary>
        /// 警告消息的文字颜色
        /// </summary>
        public Color WarningForegroundColor { get; set; }

        /// <summary>
        /// 必填字段标记的颜色
        /// </summary>
        public Color RequiredFieldMarkerColor { get; set; }

        /// <summary>
        /// GroupBox边框颜色
        /// </summary>
        public Color BorderColor { get; set; }

        /// <summary>
        /// 禁用状态的背景色
        /// </summary>
        public Color DisabledBackgroundColor { get; set; }

        /// <summary>
        /// 禁用状态的文字颜色
        /// </summary>
        public Color DisabledForegroundColor { get; set; }

        /// <summary>
        /// 主题名称
        /// </summary>
        public string ThemeName { get; private set; }

        /// <summary>
        /// 创建默认（浅色）主题
        /// </summary>
        public static ThemeConfiguration CreateDefault()
        {
            return new ThemeConfiguration
            {
                ThemeName = "Default (Light)",
                BackgroundColor = Color.White,
                ForegroundColor = Color.Black,
                CustomFont = new Font("Segoe UI", 9f),
                ErrorBackgroundColor = Color.FromArgb(255, 200, 200),
                ErrorForegroundColor = Color.DarkRed,
                WarningBackgroundColor = Color.FromArgb(255, 255, 200),
                WarningForegroundColor = Color.DarkGoldenrod,
                RequiredFieldMarkerColor = Color.Red,
                BorderColor = Color.Silver,
                DisabledBackgroundColor = Color.FromArgb(240, 240, 240),
                DisabledForegroundColor = Color.DarkGray
            };
        }

        /// <summary>
        /// 创建深色主题
        /// </summary>
        public static ThemeConfiguration CreateDark()
        {
            return new ThemeConfiguration
            {
                ThemeName = "Dark",
                BackgroundColor = Color.FromArgb(45, 45, 48),
                ForegroundColor = Color.FromArgb(220, 220, 220),
                CustomFont = new Font("Segoe UI", 9f),
                ErrorBackgroundColor = Color.FromArgb(80, 20, 20),
                ErrorForegroundColor = Color.FromArgb(255, 100, 100),
                WarningBackgroundColor = Color.FromArgb(80, 80, 20),
                WarningForegroundColor = Color.FromArgb(255, 255, 100),
                RequiredFieldMarkerColor = Color.FromArgb(255, 100, 100),
                BorderColor = Color.FromArgb(80, 80, 80),
                DisabledBackgroundColor = Color.FromArgb(60, 60, 63),
                DisabledForegroundColor = Color.FromArgb(120, 120, 120)
            };
        }

        /// <summary>
        /// 创建蓝色主题
        /// </summary>
        public static ThemeConfiguration CreateBlue()
        {
            return new ThemeConfiguration
            {
                ThemeName = "Blue",
                BackgroundColor = Color.FromArgb(230, 240, 250),
                ForegroundColor = Color.FromArgb(20, 60, 120),
                CustomFont = new Font("Segoe UI", 9f),
                ErrorBackgroundColor = Color.FromArgb(255, 200, 200),
                ErrorForegroundColor = Color.DarkRed,
                WarningBackgroundColor = Color.FromArgb(255, 255, 200),
                WarningForegroundColor = Color.DarkGoldenrod,
                RequiredFieldMarkerColor = Color.FromArgb(200, 50, 50),
                BorderColor = Color.FromArgb(100, 150, 200),
                DisabledBackgroundColor = Color.FromArgb(200, 220, 240),
                DisabledForegroundColor = Color.FromArgb(120, 150, 180)
            };
        }

        /// <summary>
        /// 创建绿色主题
        /// </summary>
        public static ThemeConfiguration CreateGreen()
        {
            return new ThemeConfiguration
            {
                ThemeName = "Green",
                BackgroundColor = Color.FromArgb(240, 250, 240),
                ForegroundColor = Color.FromArgb(30, 100, 50),
                CustomFont = new Font("Segoe UI", 9f),
                ErrorBackgroundColor = Color.FromArgb(255, 200, 200),
                ErrorForegroundColor = Color.DarkRed,
                WarningBackgroundColor = Color.FromArgb(255, 255, 200),
                WarningForegroundColor = Color.DarkGoldenrod,
                RequiredFieldMarkerColor = Color.FromArgb(200, 50, 50),
                BorderColor = Color.FromArgb(100, 180, 100),
                DisabledBackgroundColor = Color.FromArgb(200, 230, 200),
                DisabledForegroundColor = Color.FromArgb(120, 160, 120)
            };
        }

        /// <summary>
        /// 创建自定义主题
        /// </summary>
        public static ThemeConfiguration CreateCustom(
            string themeName,
            Color backgroundColor,
            Color foregroundColor,
            Font customFont = null)
        {
            return new ThemeConfiguration
            {
                ThemeName = themeName,
                BackgroundColor = backgroundColor,
                ForegroundColor = foregroundColor,
                CustomFont = customFont != null ? (Font)customFont.Clone() : new Font("Segoe UI", 9f), // 如果传入字体，克隆一份，否则创建新字体
                ErrorBackgroundColor = Color.FromArgb(255, 200, 200),
                ErrorForegroundColor = Color.DarkRed,
                WarningBackgroundColor = Color.FromArgb(255, 255, 200),
                WarningForegroundColor = Color.DarkGoldenrod,
                RequiredFieldMarkerColor = Color.Red,
                BorderColor = Color.Silver,
                DisabledBackgroundColor = Color.FromArgb(240, 240, 240),
                DisabledForegroundColor = Color.DarkGray
            };
        }

        /// <summary>
        /// 克隆当前主题配置
        /// </summary>
        public ThemeConfiguration Clone()
        {
            return new ThemeConfiguration
            {
                ThemeName = this.ThemeName,
                BackgroundColor = this.BackgroundColor,
                ForegroundColor = this.ForegroundColor,
                CustomFont = this.CustomFont != null ? (Font)this.CustomFont.Clone() : null, // 克隆字体，返回新实例
                ErrorBackgroundColor = this.ErrorBackgroundColor,
                ErrorForegroundColor = this.ErrorForegroundColor,
                WarningBackgroundColor = this.WarningBackgroundColor,
                WarningForegroundColor = this.WarningForegroundColor,
                RequiredFieldMarkerColor = this.RequiredFieldMarkerColor,
                BorderColor = this.BorderColor,
                DisabledBackgroundColor = this.DisabledBackgroundColor,
                DisabledForegroundColor = this.DisabledForegroundColor
            };
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    CustomFont?.Dispose(); // 释放字体资源
                    CustomFont = null;
                }
                disposed = true;
            }
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
