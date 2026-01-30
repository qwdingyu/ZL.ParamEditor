using Sunny.UI;

namespace ZL.ParamEditor.Demo
{
    public partial class Frm_Login : UIForm
    {
        public Frm_Login()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            this.AcceptButton = btnLogin;
            CancelButton = btnCancel;
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            // 创建绑定列表
            var roleItems = new List<EnumItem>();
            foreach (UserRole role in Enum.GetValues(typeof(UserRole)))
            {
                if (role != UserRole.Guest && role != UserRole.SuperAdmin)
                    roleItems.Add(new EnumItem { Value = role, Description = role.GetDescription() });
            }

            cmbRoles.DataSource = roleItems;
            cmbRoles.DisplayMember = "Description";
            cmbRoles.ValueMember = "Value";
            if (roleItems.Count > 1) cmbRoles.SelectedIndex = 0;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cmbRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoles.SelectedItem == null) return;
            UserRole selectedRole = ((EnumItem)cmbRoles.SelectedItem).Value;
            txtPassword.Text = "123";
            txtUserName.Text = selectedRole.ToString();
        }
    }
}
