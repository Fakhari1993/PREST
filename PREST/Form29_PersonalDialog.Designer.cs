namespace RestaurantSystem
{
    partial class Form29_PersonalDialog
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
            Janus.Windows.GridEX.GridEXLayout mltUser_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form29_PersonalDialog));
            this.mltUser = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.table020UsersInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.table020_UsersInfoTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table020_UsersInfoTableAdapter();
            this.btnSave = new Janus.Windows.EditControls.UIButton();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mltUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table020UsersInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            this.SuspendLayout();
            // 
            // mltUser
            // 
            this.mltUser.DataSource = this.table020UsersInfoBindingSource;
            mltUser_DesignTimeLayout.LayoutString = resources.GetString("mltUser_DesignTimeLayout.LayoutString");
            this.mltUser.DesignTimeLayout = mltUser_DesignTimeLayout;
            this.mltUser.Location = new System.Drawing.Point(12, 29);
            this.mltUser.Name = "mltUser";
            this.mltUser.SelectedIndex = -1;
            this.mltUser.SelectedItem = null;
            this.mltUser.Size = new System.Drawing.Size(133, 21);
            this.mltUser.TabIndex = 0;
            this.mltUser.ValueMember = "UserName";
            this.mltUser.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // table020UsersInfoBindingSource
            // 
            this.table020UsersInfoBindingSource.DataMember = "Table020_UsersInfo";
            this.table020UsersInfoBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table020_UsersInfoTableAdapter
            // 
            this.table020_UsersInfoTableAdapter.ClearBeforeFill = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 73);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "تایید";
            this.btnSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(161, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "کپی الگوی دسترسی :";
            // 
            // Form29_PersonalDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(287, 108);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.mltUser);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form29_PersonalDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "انتخاب پرسنل";
            this.Load += new System.EventHandler(this.Form29_PersonalDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mltUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table020UsersInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.GridEX.EditControls.MultiColumnCombo mltUser;
        private DataSet11_RestaurantSystem dataSet11_RestaurantSystem;
        private System.Windows.Forms.BindingSource table020UsersInfoBindingSource;
        private DataSet11_RestaurantSystemTableAdapters.Table020_UsersInfoTableAdapter table020_UsersInfoTableAdapter;
        private Janus.Windows.EditControls.UIButton btnSave;
        private System.Windows.Forms.Label label1;
    }
}