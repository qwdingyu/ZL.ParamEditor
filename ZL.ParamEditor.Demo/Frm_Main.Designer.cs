namespace ZL.ParamEditor.Demo
{
    partial class Frm_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Main));
            splitContainer1 = new SplitContainer();
            btnIpExamples = new Button();
            label1 = new Label();
            lblUser = new Label();
            btnLogout = new Button();
            btnLogin = new Button();
            cmbScenarios = new ComboBox();
            btnLoadScenario = new Button();
            btnViewData = new Button();
            btnTheme = new Button();
            btnApply = new Button();
            btnValidate = new Button();
            splitContainer2 = new SplitContainer();
            ipSamplesPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 35);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1213, 602);
            splitContainer1.SplitterDistance = 87;
            splitContainer1.TabIndex = 1;
            // 
            // btnIpExamples
            // 
            btnIpExamples.Location = new Point(639, 7);
            btnIpExamples.Name = "btnIpExamples";
            btnIpExamples.Size = new Size(88, 24);
            btnIpExamples.TabIndex = 13;
            btnIpExamples.Text = "检查IP";
            btnIpExamples.UseVisualStyleBackColor = true;
            btnIpExamples.Click += btnIpExamples_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 11);
            label1.Name = "label1";
            label1.Size = new Size(71, 16);
            label1.TabIndex = 9;
            label1.Text = "IP示例：";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(923, 11);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(103, 16);
            lblUser.TabIndex = 8;
            lblUser.Text = "用户登录信息";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(817, 7);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 24);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "登出";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(723, 7);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(88, 24);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // cmbScenarios
            // 
            cmbScenarios.FormattingEnabled = true;
            cmbScenarios.Location = new Point(380, 7);
            cmbScenarios.Name = "cmbScenarios";
            cmbScenarios.Size = new Size(233, 24);
            cmbScenarios.TabIndex = 5;
            // 
            // btnLoadScenario
            // 
            btnLoadScenario.Location = new Point(619, 7);
            btnLoadScenario.Name = "btnLoadScenario";
            btnLoadScenario.Size = new Size(88, 24);
            btnLoadScenario.TabIndex = 4;
            btnLoadScenario.Text = "加载场景";
            btnLoadScenario.UseVisualStyleBackColor = true;
            btnLoadScenario.Click += btnLoadScenario_Click;
            // 
            // btnViewData
            // 
            btnViewData.Location = new Point(286, 7);
            btnViewData.Name = "btnViewData";
            btnViewData.Size = new Size(88, 24);
            btnViewData.TabIndex = 3;
            btnViewData.Text = "查看数据";
            btnViewData.UseVisualStyleBackColor = true;
            btnViewData.Click += btnViewData_Click;
            // 
            // btnTheme
            // 
            btnTheme.Location = new Point(192, 7);
            btnTheme.Name = "btnTheme";
            btnTheme.Size = new Size(88, 24);
            btnTheme.TabIndex = 2;
            btnTheme.Text = "切换主题";
            btnTheme.UseVisualStyleBackColor = true;
            btnTheme.Click += btnTheme_Click;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(98, 7);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(88, 24);
            btnApply.TabIndex = 1;
            btnApply.Text = "应用";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(4, 7);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(88, 24);
            btnValidate.TabIndex = 0;
            btnValidate.Text = "验证";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.FixedPanel = FixedPanel.Panel1;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(btnValidate);
            splitContainer2.Panel1.Controls.Add(btnApply);
            splitContainer2.Panel1.Controls.Add(btnTheme);
            splitContainer2.Panel1.Controls.Add(btnViewData);
            splitContainer2.Panel1.Controls.Add(btnLoadScenario);
            splitContainer2.Panel1.Controls.Add(cmbScenarios);
            splitContainer2.Panel1.Controls.Add(lblUser);
            splitContainer2.Panel1.Controls.Add(btnLogin);
            splitContainer2.Panel1.Controls.Add(btnLogout);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(ipSamplesPanel);
            splitContainer2.Panel2.Controls.Add(btnIpExamples);
            splitContainer2.Panel2.Controls.Add(label1);
            splitContainer2.Size = new Size(1213, 87);
            splitContainer2.SplitterDistance = 42;
            splitContainer2.TabIndex = 14;
            // 
            // ipSamplesPanel
            // 
            ipSamplesPanel.Location = new Point(114, 7);
            ipSamplesPanel.Name = "ipSamplesPanel";
            ipSamplesPanel.Size = new Size(519, 25);
            ipSamplesPanel.TabIndex = 10;
            // 
            // Frm_Main
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1213, 637);
            Controls.Add(splitContainer1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Frm_Main";
            Text = "编辑器例子";
            ZoomScaleRect = new Rectangle(15, 15, 1042, 637);
            splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button btnIpExamples;
        private Label label1;
        private Label lblUser;
        private Button btnLogout;
        private Button btnLogin;
        private ComboBox cmbScenarios;
        private Button btnLoadScenario;
        private Button btnViewData;
        private Button btnTheme;
        private Button btnApply;
        private Button btnValidate;
        private SplitContainer splitContainer2;
        private Panel ipSamplesPanel;
    }
}