namespace ZL.ParamEditor.Demo
{
    partial class Frm_Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Login));
            label2 = new Label();
            pictureBox1 = new PictureBox();
            txtPassword = new TextBox();
            label4 = new Label();
            txtUserName = new TextBox();
            label1 = new Label();
            cmbRoles = new ComboBox();
            label3 = new Label();
            label5 = new Label();
            btnCancel = new Sunny.UI.UISymbolButton();
            btnLogin = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(53, 250);
            label2.Name = "label2";
            label2.Size = new Size(242, 41);
            label2.TabIndex = 4;
            label2.Text = "参数编辑器测试";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(74, 137);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.WhiteSmoke;
            txtPassword.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.ForeColor = Color.Black;
            txtPassword.Location = new Point(508, 274);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(273, 39);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(401, 277);
            label4.Name = "label4";
            label4.Size = new Size(103, 32);
            label4.TabIndex = 6;
            label4.Text = "密  码：";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.WhiteSmoke;
            txtUserName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            txtUserName.ForeColor = Color.Black;
            txtUserName.Location = new Point(508, 212);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(273, 39);
            txtUserName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(390, 215);
            label1.Name = "label1";
            label1.Size = new Size(114, 32);
            label1.TabIndex = 0;
            label1.Text = "用户名：";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbRoles
            // 
            cmbRoles.BackColor = Color.WhiteSmoke;
            cmbRoles.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            cmbRoles.ForeColor = Color.Black;
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(507, 149);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(273, 40);
            cmbRoles.TabIndex = 1;
            cmbRoles.SelectedIndexChanged += cmbRoles_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(398, 153);
            label3.Name = "label3";
            label3.Size = new Size(103, 32);
            label3.TabIndex = 5;
            label3.Text = "角  色：";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(317, 45);
            label5.Name = "label5";
            label5.Size = new Size(268, 51);
            label5.TabIndex = 5;
            label5.Text = "用   户   登   录";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCancel
            // 
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FillColor = Color.FromArgb(230, 80, 80);
            btnCancel.FillColor2 = Color.FromArgb(230, 80, 80);
            btnCancel.FillHoverColor = Color.FromArgb(235, 115, 115);
            btnCancel.FillPressColor = Color.FromArgb(184, 64, 64);
            btnCancel.FillSelectedColor = Color.FromArgb(184, 64, 64);
            btnCancel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            btnCancel.Location = new Point(660, 336);
            btnCancel.MinimumSize = new Size(1, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.RectColor = Color.FromArgb(230, 80, 80);
            btnCancel.RectHoverColor = Color.FromArgb(235, 115, 115);
            btnCancel.RectPressColor = Color.FromArgb(184, 64, 64);
            btnCancel.RectSelectedColor = Color.FromArgb(184, 64, 64);
            btnCancel.Size = new Size(120, 40);
            btnCancel.Style = Sunny.UI.UIStyle.Custom;
            btnCancel.StyleCustomMode = true;
            btnCancel.Symbol = 361453;
            btnCancel.TabIndex = 82;
            btnCancel.Text = "取消";
            btnCancel.Click += btnCancel_Click;
            // 
            // btnLogin
            // 
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.DialogResult = DialogResult.OK;
            btnLogin.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.Location = new Point(507, 336);
            btnLogin.MinimumSize = new Size(1, 1);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(120, 40);
            btnLogin.Style = Sunny.UI.UIStyle.Custom;
            btnLogin.StyleCustomMode = true;
            btnLogin.TabIndex = 81;
            btnLogin.Text = "登录";
            // 
            // Frm_Login
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(867, 433);
            Controls.Add(btnCancel);
            Controls.Add(btnLogin);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(txtPassword);
            Controls.Add(cmbRoles);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(txtUserName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Frm_Login";
            Padding = new Padding(0);
            ShowTitle = false;
            Text = "用户登录";
            ZoomScaleRect = new Rectangle(15, 15, 867, 390);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtPassword;
        public System.Windows.Forms.ComboBox cmbRoles;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private Sunny.UI.UISymbolButton btnCancel;
        private Sunny.UI.UISymbolButton btnLogin;
    }
}