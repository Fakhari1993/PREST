namespace RestaurantSystem
{
    partial class Form21_Message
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form21_Message));
            this.table945_SmsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.table945_SmsTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table945_SmsTableAdapter();
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.table130_MenuGroupBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtPass = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtDomain = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtLine = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtUser = new Janus.Windows.GridEX.EditControls.EditBox();
            ((System.ComponentModel.ISupportInitialize)(this.table945_SmsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // table945_SmsBindingSource
            // 
            this.table945_SmsBindingSource.DataMember = "Table945_Sms";
            this.table945_SmsBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table945_SmsTableAdapter
            // 
            this.table945_SmsTableAdapter.ClearBeforeFill = true;
            // 
            // bindingNavigator1
            // 
            this.bindingNavigator1.AddNewItem = null;
            this.bindingNavigator1.BackgroundImage = global::RestaurantSystem.Properties.Resources.me_bg;
            this.bindingNavigator1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bindingNavigator1.CountItem = null;
            this.bindingNavigator1.DeleteItem = null;
            this.bindingNavigator1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.bindingNavigator1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.table130_MenuGroupBindingNavigatorSaveItem});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bindingNavigator1.Size = new System.Drawing.Size(334, 25);
            this.bindingNavigator1.TabIndex = 10;
            this.bindingNavigator1.Text = "bindingNavigator1";
            // 
            // table130_MenuGroupBindingNavigatorSaveItem
            // 
            this.table130_MenuGroupBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("table130_MenuGroupBindingNavigatorSaveItem.Image")));
            this.table130_MenuGroupBindingNavigatorSaveItem.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.table130_MenuGroupBindingNavigatorSaveItem.Name = "table130_MenuGroupBindingNavigatorSaveItem";
            this.table130_MenuGroupBindingNavigatorSaveItem.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.table130_MenuGroupBindingNavigatorSaveItem.Size = new System.Drawing.Size(84, 22);
            this.table130_MenuGroupBindingNavigatorSaveItem.Text = "ثبت اطلاعات";
            this.table130_MenuGroupBindingNavigatorSaveItem.Click += new System.EventHandler(this.table130_MenuGroupBindingNavigatorSaveItem_Click);
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiGroupBox1.Controls.Add(this.txtPass);
            this.uiGroupBox1.Controls.Add(this.txtDomain);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Controls.Add(this.label5);
            this.uiGroupBox1.Controls.Add(this.txtLine);
            this.uiGroupBox1.Controls.Add(this.txtUser);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiGroupBox1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 25);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(334, 247);
            this.uiGroupBox1.TabIndex = 13;
            this.uiGroupBox1.Text = "پیامک";
            this.uiGroupBox1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // txtPass
            // 
            this.txtPass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPass.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table945_SmsBindingSource, "Pass", true));
            this.txtPass.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPass.Location = new System.Drawing.Point(87, 97);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '*';
            this.txtPass.Size = new System.Drawing.Size(143, 20);
            this.txtPass.TabIndex = 3;
            this.txtPass.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtDomain
            // 
            this.txtDomain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDomain.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table945_SmsBindingSource, "Domain", true));
            this.txtDomain.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDomain.Location = new System.Drawing.Point(87, 125);
            this.txtDomain.Name = "txtDomain";
            this.txtDomain.Size = new System.Drawing.Size(143, 20);
            this.txtDomain.TabIndex = 4;
            this.txtDomain.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(250, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "نام کاربری :";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(266, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "شماره :";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(258, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "رمز عبور :";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(272, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "دامنه :";
            // 
            // txtLine
            // 
            this.txtLine.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLine.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table945_SmsBindingSource, "Line", true));
            this.txtLine.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtLine.Location = new System.Drawing.Point(87, 39);
            this.txtLine.Name = "txtLine";
            this.txtLine.Size = new System.Drawing.Size(143, 20);
            this.txtLine.TabIndex = 1;
            this.txtLine.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtUser
            // 
            this.txtUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUser.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table945_SmsBindingSource, "Usr", true));
            this.txtUser.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtUser.Location = new System.Drawing.Point(87, 67);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(143, 20);
            this.txtUser.TabIndex = 2;
            this.txtUser.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // Form21_Message
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(334, 272);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.bindingNavigator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form21_Message";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تنظیمات پیامک";
            this.Load += new System.EventHandler(this.Form21_Message_Load);
            ((System.ComponentModel.ISupportInitialize)(this.table945_SmsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            this.bindingNavigator1.ResumeLayout(false);
            this.bindingNavigator1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataSet11_RestaurantSystem dataSet11_RestaurantSystem;
        private System.Windows.Forms.BindingSource table945_SmsBindingSource;
        private DataSet11_RestaurantSystemTableAdapters.Table945_SmsTableAdapter table945_SmsTableAdapter;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private System.Windows.Forms.ToolStripButton table130_MenuGroupBindingNavigatorSaveItem;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.GridEX.EditControls.EditBox txtPass;
        private Janus.Windows.GridEX.EditControls.EditBox txtDomain;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private Janus.Windows.GridEX.EditControls.EditBox txtLine;
        private Janus.Windows.GridEX.EditControls.EditBox txtUser;
    }
}