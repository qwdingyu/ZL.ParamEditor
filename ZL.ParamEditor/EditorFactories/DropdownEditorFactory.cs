using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using ZL.ParamEditor.ConvertKit;

namespace ZL.ParamEditor.EditorFactories
{

    /// <summary>
    /// 下拉框编辑器工厂
    /// </summary>
    public class DropdownEditorFactory : BaseControlEditorFactory
    {
        public override EditorType SupportedEditorType => EditorType.Dropdown;

        public override Control CreateControl(ParameterDescriptor descriptor, object value, Core.ThemeConfiguration theme)
        {
            var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            ApplyTheme(cmb, theme);

            if (descriptor.Options != null)
            {
                cmb.DataSource = new BindingSource(descriptor.Options, null);
                cmb.DisplayMember = "Value";
                cmb.ValueMember = "Key";
            }
            else if (!string.IsNullOrEmpty(descriptor.OptionsProviderKey) &&
                AsyncOptionsProviderRegistry.HasProvider(descriptor.OptionsProviderKey))
            {
                cmb.Tag = value;
                LoadOptionsAsync(cmb, descriptor);
            }

            SetValue(cmb, value, descriptor);
            return cmb;
        }

        public override object GetValue(Control control, ParameterDescriptor descriptor)
        {
            return control is ComboBox cmb ? cmb.SelectedValue : null;
        }

        public override void SetValue(Control control, object value, ParameterDescriptor descriptor)
        {
            if (control is ComboBox cmb && value != null)
            {
                var converter = ValueConverterRegistry.Get(descriptor.ValueConverterType);
                object valueToSet = converter != null ? converter.Convert(value, null) : value;
                cmb.SelectedValue = valueToSet;
            }
        }

        public override void HookValueChanged(Control control, EventHandler handler)
        {
            if (control is ComboBox cmb)
                cmb.SelectedIndexChanged += handler;
        }

        private async void LoadOptionsAsync(ComboBox combo, ParameterDescriptor descriptor)
        {
            var provider = AsyncOptionsProviderRegistry.Get(descriptor.OptionsProviderKey);
            if (provider == null)
                return;

            Dictionary<string, string> options;
            try
            {
                options = await provider(descriptor).ConfigureAwait(false);
            }
            catch
            {
                options = new Dictionary<string, string>();
            }

            if (combo.IsDisposed)
                return;

            void ApplyOptions()
            {
                if (combo.IsDisposed)
                    return;
                combo.DataSource = new BindingSource(options ?? new Dictionary<string, string>(), null);
                combo.DisplayMember = "Value";
                combo.ValueMember = "Key";
                if (combo.Tag != null)
                    combo.SelectedValue = combo.Tag;
            }

            if (combo.IsHandleCreated)
            {
                combo.BeginInvoke((Action)ApplyOptions);
                return;
            }

            // Handle not created yet; defer to HandleCreated to avoid InvalidOperationException.
            EventHandler handler = null;
            handler = (sender, args) =>
            {
                combo.HandleCreated -= handler;
                if (!combo.IsDisposed)
                    combo.BeginInvoke((Action)ApplyOptions);
            };
            combo.HandleCreated += handler;
        }
    }

}
