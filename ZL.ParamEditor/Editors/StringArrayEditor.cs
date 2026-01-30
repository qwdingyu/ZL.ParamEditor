using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ZL.ParamEditor
{
    public partial class StringArrayEditor : UserControl
    {
        public StringArrayEditor()
        {
            InitializeComponent();
            btnAdd.Click += BtnAdd_Click;
            btnRemove.Click += BtnRemove_Click;
            lbItems.SelectedIndexChanged += LbItems_SelectedIndexChanged;
        }

        public void SetValues(IEnumerable<string> values)
        {
            lbItems.Items.Clear();
            if (values != null)
            {
                foreach (var value in values)
                {
                    lbItems.Items.Add(value);
                }
            }
        }

        public List<string> GetValues()
        {
            return lbItems.Items.Cast<string>().ToList();
        }

        private void LbItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemove.Enabled = lbItems.SelectedIndex != -1;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNewItem.Text))
            {
                lbItems.Items.Add(txtNewItem.Text.Trim());
                txtNewItem.Clear();
                txtNewItem.Focus();
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lbItems.SelectedIndex != -1)
            {
                lbItems.Items.RemoveAt(lbItems.SelectedIndex);
            }
        }
    }
}
