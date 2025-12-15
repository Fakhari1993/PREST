namespace RestaurantSystem
{
    partial class Form10_SumOfSaleByMenu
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
            Janus.Windows.GridEX.GridEXLayout mltGroup_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form10_SumOfSaleByMenu));
            Janus.Windows.GridEX.GridEXLayout mltMenu_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.dataSet12_RestaurantReports = new RestaurantSystem.DataSet12_RestaurantReports();
            this.view140_SumSaleByMenuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view140_SumSaleByMenuTableAdapter = new RestaurantSystem.DataSet12_RestaurantReportsTableAdapters.View140_SumSaleByMenuTableAdapter();
            this.tableAdapterManager = new RestaurantSystem.DataSet12_RestaurantReportsTableAdapters.TableAdapterManager();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.faDatePickerStrip1 = new FarsiLibrary.Win.Controls.FADatePickerStrip();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.faDatePickerStrip2 = new FarsiLibrary.Win.Controls.FADatePickerStrip();
            this.toolStripSplitButton2 = new System.Windows.Forms.ToolStripSplitButton();
            this.printByPrice = new System.Windows.Forms.ToolStripMenuItem();
            this.printNoPrice = new System.Windows.Forms.ToolStripMenuItem();
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.mltGroup = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.mltMenu = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet12_RestaurantReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view140_SumSaleByMenuBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mltGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mltMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // dataSet12_RestaurantReports
            // 
            this.dataSet12_RestaurantReports.DataSetName = "DataSet12_RestaurantReports";
            this.dataSet12_RestaurantReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // view140_SumSaleByMenuBindingSource
            // 
            this.view140_SumSaleByMenuBindingSource.DataMember = "View140_SumSaleByMenu";
            this.view140_SumSaleByMenuBindingSource.DataSource = this.dataSet12_RestaurantReports;
            // 
            // view140_SumSaleByMenuTableAdapter
            // 
            this.view140_SumSaleByMenuTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.Table005_DepartmentConfigTableAdapter = null;
            this.tableAdapterManager.Table550_TransactionOfGoodsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = RestaurantSystem.DataSet12_RestaurantReportsTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripLabel1.Size = new System.Drawing.Size(45, 22);
            this.toolStripLabel1.Text = "از تاريخ :";
            // 
            // faDatePickerStrip1
            // 
            this.faDatePickerStrip1.BackColor = System.Drawing.SystemColors.Window;
            this.faDatePickerStrip1.Name = "faDatePickerStrip1";
            this.faDatePickerStrip1.Size = new System.Drawing.Size(120, 22);
            this.faDatePickerStrip1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.faDatePickerStrip1_KeyPress);
            this.faDatePickerStrip1.TextChanged += new System.EventHandler(this.faDatePickerStrip1_TextChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripLabel2.Size = new System.Drawing.Size(44, 22);
            this.toolStripLabel2.Text = "تا تاريخ :";
            // 
            // faDatePickerStrip2
            // 
            this.faDatePickerStrip2.BackColor = System.Drawing.SystemColors.Window;
            this.faDatePickerStrip2.Name = "faDatePickerStrip2";
            this.faDatePickerStrip2.Size = new System.Drawing.Size(120, 22);
            this.faDatePickerStrip2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.faDatePickerStrip2_KeyPress);
            this.faDatePickerStrip2.TextChanged += new System.EventHandler(this.faDatePickerStrip2_TextChanged);
            // 
            // toolStripSplitButton2
            // 
            this.toolStripSplitButton2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSplitButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.printByPrice,
            this.printNoPrice});
            this.toolStripSplitButton2.Image = global::RestaurantSystem.Properties.Resources.printer_2_;
            this.toolStripSplitButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton2.Name = "toolStripSplitButton2";
            this.toolStripSplitButton2.Size = new System.Drawing.Size(91, 22);
            this.toolStripSplitButton2.Text = "تهیه گزارش";
            // 
            // printByPrice
            // 
            this.printByPrice.Name = "printByPrice";
            this.printByPrice.Size = new System.Drawing.Size(152, 22);
            this.printByPrice.Text = "با قیمت";
            this.printByPrice.Click += new System.EventHandler(this.printByPrice_Click);
            // 
            // printNoPrice
            // 
            this.printNoPrice.Name = "printNoPrice";
            this.printNoPrice.Size = new System.Drawing.Size(152, 22);
            this.printNoPrice.Text = "بدون قیمت";
            this.printNoPrice.Click += new System.EventHandler(this.printNoPrice_Click);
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
            this.toolStripSeparator3,
            this.toolStripSeparator2,
            this.toolStripLabel1,
            this.faDatePickerStrip1,
            this.toolStripSeparator1,
            this.toolStripLabel2,
            this.faDatePickerStrip2,
            this.toolStripSplitButton2,
            this.toolStripLabel4,
            this.toolStripLabel3});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bindingNavigator1.Size = new System.Drawing.Size(806, 25);
            this.bindingNavigator1.TabIndex = 0;
            this.bindingNavigator1.Text = "bindingNavigator1";
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Font = new System.Drawing.Font("Tahoma", 9F);
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripLabel4.Size = new System.Drawing.Size(37, 22);
            this.toolStripLabel4.Text = "گروه :";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.Font = new System.Drawing.Font("Tahoma", 9F);
            this.toolStripLabel3.Margin = new System.Windows.Forms.Padding(0, 1, 105, 2);
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripLabel3.Size = new System.Drawing.Size(30, 22);
            this.toolStripLabel3.Text = "منو :";
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 25);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.SelectionFormula = "";
            this.crystalReportViewer1.Size = new System.Drawing.Size(806, 461);
            this.crystalReportViewer1.TabIndex = 2;
            this.crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            this.crystalReportViewer1.ViewTimeSelectionFormula = "";
            // 
            // mltGroup
            // 
            this.mltGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            mltGroup_DesignTimeLayout.LayoutString = resources.GetString("mltGroup_DesignTimeLayout.LayoutString");
            this.mltGroup.DesignTimeLayout = mltGroup_DesignTimeLayout;
            this.mltGroup.Location = new System.Drawing.Point(320, 3);
            this.mltGroup.Name = "mltGroup";
            this.mltGroup.SelectedIndex = -1;
            this.mltGroup.SelectedItem = null;
            this.mltGroup.Size = new System.Drawing.Size(100, 21);
            this.mltGroup.TabIndex = 3;
            this.mltGroup.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.mltGroup.ValueChanged += new System.EventHandler(this.mltGroup_ValueChanged);
            // 
            // mltMenu
            // 
            this.mltMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            mltMenu_DesignTimeLayout.LayoutString = resources.GetString("mltMenu_DesignTimeLayout.LayoutString");
            this.mltMenu.DesignTimeLayout = mltMenu_DesignTimeLayout;
            this.mltMenu.Location = new System.Drawing.Point(182, 3);
            this.mltMenu.Name = "mltMenu";
            this.mltMenu.SelectedIndex = -1;
            this.mltMenu.SelectedItem = null;
            this.mltMenu.Size = new System.Drawing.Size(100, 21);
            this.mltMenu.TabIndex = 4;
            this.mltMenu.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // Form10_SumOfSaleByMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 486);
            this.Controls.Add(this.mltMenu);
            this.Controls.Add(this.mltGroup);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.bindingNavigator1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "Form10_SumOfSaleByMenu";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نمودار فروش به تفکيک منو";
            this.Load += new System.EventHandler(this.Form10_SumOfSaleByDate_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form10_SumOfSaleByMenu_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet12_RestaurantReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view140_SumSaleByMenuBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            this.bindingNavigator1.ResumeLayout(false);
            this.bindingNavigator1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mltGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mltMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataSet12_RestaurantReports dataSet12_RestaurantReports;
        private System.Windows.Forms.BindingSource view140_SumSaleByMenuBindingSource;
        private RestaurantSystem.DataSet12_RestaurantReportsTableAdapters.View140_SumSaleByMenuTableAdapter view140_SumSaleByMenuTableAdapter;
        private RestaurantSystem.DataSet12_RestaurantReportsTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private FarsiLibrary.Win.Controls.FADatePickerStrip faDatePickerStrip1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private FarsiLibrary.Win.Controls.FADatePickerStrip faDatePickerStrip2;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2;
        private System.Windows.Forms.ToolStripMenuItem printByPrice;
        private System.Windows.Forms.ToolStripMenuItem printNoPrice;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo mltGroup;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo mltMenu;
    }
}