using System;
using System.Windows.Forms;

namespace ZL.ParamEditor.EditorFactories
{
    public class RangeEditorControl : UserControl
    {
        private readonly NumericUpDown _min;
        private readonly NumericUpDown _max;
        public event EventHandler ValueChanged;

        public RangeEditorControl()
        {
            _min = new NumericUpDown { Width = 80, DecimalPlaces = 2, Minimum = decimal.MinValue, Maximum = decimal.MaxValue }; 
            _max = new NumericUpDown { Width = 80, DecimalPlaces = 2, Minimum = decimal.MinValue, Maximum = decimal.MaxValue };

            var lblMin = new Label { Text = "Min", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            var lblMax = new Label { Text = "Max", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            panel.Controls.Add(lblMin);
            panel.Controls.Add(_min);
            panel.Controls.Add(lblMax);
            panel.Controls.Add(_max);

            Controls.Add(panel);

            _min.ValueChanged += (s, e) => { EnsureOrder(); OnValueChanged(); };
            _max.ValueChanged += (s, e) => { EnsureOrder(); OnValueChanged(); };
        }

        private void EnsureOrder()
        {
            if (_min.Value > _max.Value)
            {
                // keep them ordered: if min > max, set max = min
                _max.Value = _min.Value;
            }
        }

        private void OnValueChanged()
        {
            try { ValueChanged?.Invoke(this, EventArgs.Empty); } catch { }
        }

        public (decimal Min, decimal Max) GetRange()
        {
            return (_min.Value, _max.Value);
        }

        public void SetRange(decimal min, decimal max, decimal? increment = null)
        {
            if (increment.HasValue)
            {
                _min.Increment = increment.Value;
                _max.Increment = increment.Value;
                // adjust decimal places
                var places = GetDecimalPlaces(increment.Value);
                _min.DecimalPlaces = places;
                _max.DecimalPlaces = places;
            }

            if (min < _min.Minimum) _min.Minimum = min;
            if (max > _min.Maximum) _min.Maximum = max;
            if (min < _max.Minimum) _max.Minimum = min;
            if (max > _max.Maximum) _max.Maximum = max;

            _min.Value = Math.Max(_min.Minimum, Math.Min(_min.Maximum, min));
            _max.Value = Math.Max(_max.Minimum, Math.Min(_max.Maximum, max));
        }

        private int GetDecimalPlaces(decimal increment)
        {
            return BitConverter.GetBytes(decimal.GetBits(increment)[3])[2];
        }
    }
}
