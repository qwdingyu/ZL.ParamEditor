namespace ZL.ParamEditor
{
    partial class StringArrayEditor
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lbItems = new System.Windows.Forms.ListBox();
            this.txtNewItem = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAdd.Location = new System.Drawing.Point(201, 8);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(20, 20);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRemove.Location = new System.Drawing.Point(227, 8);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(20, 20);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // lbItems
            // 
            this.lbItems.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbItems.FormattingEnabled = true;
            this.lbItems.ItemHeight = 17;
            this.lbItems.Location = new System.Drawing.Point(4, 34);
            this.lbItems.Name = "lbItems";
            this.lbItems.Size = new System.Drawing.Size(243, 55);
            this.lbItems.TabIndex = 3;
            // 
            // txtNewItem
            // 
            this.txtNewItem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewItem.Location = new System.Drawing.Point(4, 6);
            this.txtNewItem.Name = "txtNewItem";
            this.txtNewItem.Size = new System.Drawing.Size(191, 25);
            this.txtNewItem.TabIndex = 4;
            // 
            // StringArrayEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtNewItem);
            this.Controls.Add(this.lbItems);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.MaximumSize = new System.Drawing.Size(252, 93);
            this.MinimumSize = new System.Drawing.Size(252, 93);
            this.Name = "StringArrayEditor";
            this.Size = new System.Drawing.Size(252, 93);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.ListBox lbItems;
        private System.Windows.Forms.TextBox txtNewItem;
    }
}
