namespace RestaurantSystem
{
    partial class Form22_PublicSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form22_PublicSetting));
            this.table000_CorpInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.table000_CorpInfoTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table000_CorpInfoTableAdapter();
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.nvgMenuSave = new System.Windows.Forms.ToolStripButton();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtDesc = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtAddress = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtManager = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtFax = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtPhone = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtName = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.table000_CorpInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // table000_CorpInfoBindingSource
            // 
            this.table000_CorpInfoBindingSource.DataMember = "Table000_CorpInfo";
            this.table000_CorpInfoBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table000_CorpInfoTableAdapter
            // 
            this.table000_CorpInfoTableAdapter.ClearBeforeFill = true;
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
            this.nvgMenuSave});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bindingNavigator1.Size = new System.Drawing.Size(591, 25);
            this.bindingNavigator1.TabIndex = 8;
            this.bindingNavigator1.Text = "bindingNavigator1";
            // 
            // nvgMenuSave
            // 
            this.nvgMenuSave.Image = ((System.Drawing.Image)(resources.GetObject("nvgMenuSave.Image")));
            this.nvgMenuSave.Name = "nvgMenuSave";
            this.nvgMenuSave.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.nvgMenuSave.Size = new System.Drawing.Size(84, 22);
            this.nvgMenuSave.Text = "ثبت اطلاعات";
            this.nvgMenuSave.Click += new System.EventHandler(this.nvgMenuSave_Click);
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.uiGroupBox1.Controls.Add(this.txtDesc);
            this.uiGroupBox1.Controls.Add(this.txtAddress);
            this.uiGroupBox1.Controls.Add(this.txtManager);
            this.uiGroupBox1.Controls.Add(this.txtFax);
            this.uiGroupBox1.Controls.Add(this.txtPhone);
            this.uiGroupBox1.Controls.Add(this.txtName);
            this.uiGroupBox1.Controls.Add(this.label6);
            this.uiGroupBox1.Controls.Add(this.label5);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.label2);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiGroupBox1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 25);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(591, 217);
            this.uiGroupBox1.TabIndex = 9;
            this.uiGroupBox1.Text = "مشخصات";
            this.uiGroupBox1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // txtDesc
            // 
            this.txtDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDesc.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpDes", true));
            this.txtDesc.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtDesc.Location = new System.Drawing.Point(21, 104);
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(178, 56);
            this.txtDesc.TabIndex = 6;
            this.txtDesc.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddress.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpAdd", true));
            this.txtAddress.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtAddress.Location = new System.Drawing.Point(21, 33);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(178, 57);
            this.txtAddress.TabIndex = 5;
            this.txtAddress.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtManager
            // 
            this.txtManager.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtManager.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpManager", true));
            this.txtManager.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtManager.Location = new System.Drawing.Point(371, 140);
            this.txtManager.Name = "txtManager";
            this.txtManager.Size = new System.Drawing.Size(117, 20);
            this.txtManager.TabIndex = 4;
            this.txtManager.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtFax
            // 
            this.txtFax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFax.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpFax", true));
            this.txtFax.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtFax.Location = new System.Drawing.Point(371, 104);
            this.txtFax.Name = "txtFax";
            this.txtFax.Size = new System.Drawing.Size(117, 20);
            this.txtFax.TabIndex = 3;
            this.txtFax.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtPhone
            // 
            this.txtPhone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPhone.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpTel", true));
            this.txtPhone.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtPhone.Location = new System.Drawing.Point(371, 68);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(117, 20);
            this.txtPhone.TabIndex = 2;
            this.txtPhone.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table000_CorpInfoBindingSource, "CorpName", true));
            this.txtName.Font = new System.Drawing.Font("Tahoma", 8F);
            this.txtName.Location = new System.Drawing.Point(310, 33);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(178, 20);
            this.txtName.TabIndex = 1;
            this.txtName.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label6.Location = new System.Drawing.Point(209, 116);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "توضیحات :";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label5.Location = new System.Drawing.Point(224, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "آدرس :";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label4.Location = new System.Drawing.Point(507, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "نام مدیریت :";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label3.Location = new System.Drawing.Point(496, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "شماره فکس :";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label2.Location = new System.Drawing.Point(494, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "شماره تماس :";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.label1.Location = new System.Drawing.Point(502, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام رستوران :";
            // 
            // Form22_PublicSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(591, 242);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.bindingNavigator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form22_PublicSetting";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تنظیمات عمومی";
            this.Load += new System.EventHandler(this.Form22_PublicSetting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.table000_CorpInfoBindingSource)).EndInit();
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
        private System.Windows.Forms.BindingSource table000_CorpInfoBindingSource;
        private DataSet11_RestaurantSystemTableAdapters.Table000_CorpInfoTableAdapter table000_CorpInfoTableAdapter;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private System.Windows.Forms.ToolStripButton nvgMenuSave;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.GridEX.EditControls.EditBox txtDesc;
        private Janus.Windows.GridEX.EditControls.EditBox txtAddress;
        private Janus.Windows.GridEX.EditControls.EditBox txtManager;
        private Janus.Windows.GridEX.EditControls.EditBox txtFax;
        private Janus.Windows.GridEX.EditControls.EditBox txtPhone;
        private Janus.Windows.GridEX.EditControls.EditBox txtName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}