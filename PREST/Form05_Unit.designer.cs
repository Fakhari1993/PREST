namespace RestaurantSystem
{
    partial class Form05_Unit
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
            Janus.Windows.GridEX.GridEXLayout gridEX1_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.GridEX.GridEXLayout gridEX2_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form05_Unit));
            this.uiPanelManager1 = new Janus.Windows.UI.Dock.UIPanelManager(this.components);
            this.uiPanel0 = new Janus.Windows.UI.Dock.UIPanel();
            this.uiPanel0Container = new Janus.Windows.UI.Dock.UIPanelInnerContainer();
            this.gridEX1 = new Janus.Windows.GridEX.GridEX();
            this.table_070_CountUnitInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.uiPanel1 = new Janus.Windows.UI.Dock.UIPanel();
            this.uiPanel1Container = new Janus.Windows.UI.Dock.UIPanelInnerContainer();
            this.gridEX2 = new Janus.Windows.GridEX.GridEX();
            this.table071_UnitConvertBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.bt_Save = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.bt_Del = new System.Windows.Forms.ToolStripButton();
            this.table_070_CountUnitInfoTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table_070_CountUnitInfoTableAdapter();
            this.tableAdapterManager = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager();
            this.table071_UnitConvertTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table071_UnitConvertTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).BeginInit();
            this.uiPanel0.SuspendLayout();
            this.uiPanel0Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table_070_CountUnitInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel1)).BeginInit();
            this.uiPanel1.SuspendLayout();
            this.uiPanel1Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table071_UnitConvertBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPanelManager1
            // 
            this.uiPanelManager1.ContainerControl = this;
            this.uiPanelManager1.DefaultPanelSettings.AutoHideButtonVisible = false;
            this.uiPanelManager1.DefaultPanelSettings.CloseButtonVisible = false;
            this.uiPanelManager1.DefaultPanelSettings.TextAlignment = Janus.Windows.UI.Dock.PanelTextAlignment.Far;
            this.uiPanelManager1.OfficeColorScheme = Janus.Windows.UI.OfficeColorScheme.Custom;
            this.uiPanelManager1.OfficeCustomColor = System.Drawing.Color.Black;
            this.uiPanelManager1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.VS2010;
            this.uiPanel0.Id = new System.Guid("1225f0bf-199f-40c7-8395-470d6bacde26");
            this.uiPanelManager1.Panels.Add(this.uiPanel0);
            this.uiPanel1.Id = new System.Guid("45c1b9a8-e4c3-406a-90b9-cb97a49e401e");
            this.uiPanelManager1.Panels.Add(this.uiPanel1);
            // 
            // Design Time Panel Info:
            // 
            this.uiPanelManager1.BeginPanelInfo();
            this.uiPanelManager1.AddDockPanelInfo(new System.Guid("1225f0bf-199f-40c7-8395-470d6bacde26"), Janus.Windows.UI.Dock.PanelDockStyle.Right, new System.Drawing.Size(200, 411), true);
            this.uiPanelManager1.AddDockPanelInfo(new System.Guid("45c1b9a8-e4c3-406a-90b9-cb97a49e401e"), Janus.Windows.UI.Dock.PanelDockStyle.Fill, new System.Drawing.Size(498, 411), true);
            this.uiPanelManager1.AddFloatingPanelInfo(new System.Guid("1225f0bf-199f-40c7-8395-470d6bacde26"), new System.Drawing.Point(-1, -1), new System.Drawing.Size(-1, -1), false);
            this.uiPanelManager1.AddFloatingPanelInfo(new System.Guid("45c1b9a8-e4c3-406a-90b9-cb97a49e401e"), new System.Drawing.Point(-1, -1), new System.Drawing.Size(-1, -1), false);
            this.uiPanelManager1.EndPanelInfo();
            // 
            // uiPanel0
            // 
            this.uiPanel0.InnerContainer = this.uiPanel0Container;
            this.uiPanel0.Location = new System.Drawing.Point(501, 28);
            this.uiPanel0.Name = "uiPanel0";
            this.uiPanel0.Size = new System.Drawing.Size(200, 411);
            this.uiPanel0.TabIndex = 4;
            this.uiPanel0.Text = "واحدهای شمارش";
            // 
            // uiPanel0Container
            // 
            this.uiPanel0Container.Controls.Add(this.gridEX1);
            this.uiPanel0Container.Location = new System.Drawing.Point(5, 21);
            this.uiPanel0Container.Name = "uiPanel0Container";
            this.uiPanel0Container.Size = new System.Drawing.Size(194, 389);
            this.uiPanel0Container.TabIndex = 0;
            // 
            // gridEX1
            // 
            this.gridEX1.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX1.AlternatingColors = true;
            this.gridEX1.ColumnAutoResize = true;
            this.gridEX1.DataSource = this.table_070_CountUnitInfoBindingSource;
            gridEX1_DesignTimeLayout.LayoutString = resources.GetString("gridEX1_DesignTimeLayout.LayoutString");
            this.gridEX1.DesignTimeLayout = gridEX1_DesignTimeLayout;
            this.gridEX1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
            this.gridEX1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.gridEX1.GroupByBoxVisible = false;
            this.gridEX1.Location = new System.Drawing.Point(0, 0);
            this.gridEX1.Name = "gridEX1";
            this.gridEX1.NewRowFormatStyle.BackColor = System.Drawing.Color.LightCyan;
            this.gridEX1.NewRowFormatStyle.BackgroundGradientMode = Janus.Windows.GridEX.BackgroundGradientMode.Vertical;
            this.gridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX1.Size = new System.Drawing.Size(194, 389);
            this.gridEX1.TabIndex = 19;
            this.gridEX1.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.gridEX1.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
            this.gridEX1.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.gridEX1.FormattingRow += new Janus.Windows.GridEX.RowLoadEventHandler(this.gridEX1_FormattingRow);
            // 
            // table_070_CountUnitInfoBindingSource
            // 
            this.table_070_CountUnitInfoBindingSource.DataMember = "Table_070_CountUnitInfo";
            this.table_070_CountUnitInfoBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // uiPanel1
            // 
            this.uiPanel1.InnerContainer = this.uiPanel1Container;
            this.uiPanel1.Location = new System.Drawing.Point(3, 28);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(498, 411);
            this.uiPanel1.TabIndex = 4;
            this.uiPanel1.Text = "تبدیل";
            // 
            // uiPanel1Container
            // 
            this.uiPanel1Container.Controls.Add(this.gridEX2);
            this.uiPanel1Container.Location = new System.Drawing.Point(1, 21);
            this.uiPanel1Container.Name = "uiPanel1Container";
            this.uiPanel1Container.Size = new System.Drawing.Size(496, 389);
            this.uiPanel1Container.TabIndex = 0;
            // 
            // gridEX2
            // 
            this.gridEX2.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX2.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX2.AlternatingColors = true;
            this.gridEX2.ColumnAutoResize = true;
            this.gridEX2.DataSource = this.table071_UnitConvertBindingSource;
            gridEX2_DesignTimeLayout.LayoutString = resources.GetString("gridEX2_DesignTimeLayout.LayoutString");
            this.gridEX2.DesignTimeLayout = gridEX2_DesignTimeLayout;
            this.gridEX2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEX2.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
            this.gridEX2.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.gridEX2.GroupByBoxVisible = false;
            this.gridEX2.Location = new System.Drawing.Point(0, 0);
            this.gridEX2.Name = "gridEX2";
            this.gridEX2.NewRowFormatStyle.BackColor = System.Drawing.Color.LightCyan;
            this.gridEX2.NewRowFormatStyle.BackgroundGradientMode = Janus.Windows.GridEX.BackgroundGradientMode.Vertical;
            this.gridEX2.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX2.Size = new System.Drawing.Size(496, 389);
            this.gridEX2.TabIndex = 20;
            this.gridEX2.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.gridEX2.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
            this.gridEX2.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.gridEX2.DeletingRecord += new Janus.Windows.GridEX.RowActionCancelEventHandler(this.gridEX2_DeletingRecord);
            this.gridEX2.Enter += new System.EventHandler(this.gridEX2_Enter);
            // 
            // table071_UnitConvertBindingSource
            // 
            this.table071_UnitConvertBindingSource.DataMember = "FK_Table_070_CountUnitInfo_Table071_UnitConvert";
            this.table071_UnitConvertBindingSource.DataSource = this.table_070_CountUnitInfoBindingSource;
            // 
            // bindingNavigator1
            // 
            this.bindingNavigator1.AddNewItem = null;
            this.bindingNavigator1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bindingNavigator1.BackgroundImage")));
            this.bindingNavigator1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bindingNavigator1.CountItem = null;
            this.bindingNavigator1.DeleteItem = null;
            this.bindingNavigator1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bt_Save,
            this.toolStripSeparator6,
            this.bt_Del});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bindingNavigator1.Size = new System.Drawing.Size(704, 25);
            this.bindingNavigator1.TabIndex = 5;
            this.bindingNavigator1.TabStop = true;
            this.bindingNavigator1.Text = "bindingNavigator2";
            // 
            // bt_Save
            // 
            this.bt_Save.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bt_Save.Image = ((System.Drawing.Image)(resources.GetObject("bt_Save.Image")));
            this.bt_Save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bt_Save.Size = new System.Drawing.Size(53, 22);
            this.bt_Save.Text = "ذخیره";
            this.bt_Save.ToolTipText = "Ctrl+S";
            this.bt_Save.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // bt_Del
            // 
            this.bt_Del.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bt_Del.Image = ((System.Drawing.Image)(resources.GetObject("bt_Del.Image")));
            this.bt_Del.Name = "bt_Del";
            this.bt_Del.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bt_Del.RightToLeftAutoMirrorImage = true;
            this.bt_Del.Size = new System.Drawing.Size(50, 22);
            this.bt_Del.Text = "حذف";
            this.bt_Del.ToolTipText = "Ctrl+D";
            this.bt_Del.Click += new System.EventHandler(this.bt_Del_Click);
            // 
            // table_070_CountUnitInfoTableAdapter
            // 
            this.table_070_CountUnitInfoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Table_070_CountUnitInfoTableAdapter = this.table_070_CountUnitInfoTableAdapter;
            this.tableAdapterManager.Table000_CorpInfoTableAdapter = null;
            this.tableAdapterManager.Table005_PrinterInfoTableAdapter = null;
            this.tableAdapterManager.Table015_ProcessInfoTableAdapter = null;
            this.tableAdapterManager.Table020_UsersInfoTableAdapter = null;
            this.tableAdapterManager.Table071_UnitConvertTableAdapter = null;
            this.tableAdapterManager.Table072_MaterialsAnalyzeTableAdapter = null;
            this.tableAdapterManager.Table110_SeatTypeTableAdapter = null;
            this.tableAdapterManager.Table120_SeatInfoTableAdapter = null;
            this.tableAdapterManager.Table130_MenuGroupTableAdapter = null;
            this.tableAdapterManager.Table140_MenuItemTableAdapter = null;
            this.tableAdapterManager.Table150_ServicingTypeTableAdapter = null;
            this.tableAdapterManager.Table160_OrderTitleTableAdapter = null;
            this.tableAdapterManager.Table170_OrderDetailTableAdapter = null;
            this.tableAdapterManager.Table180_SaleTypeTableAdapter = null;
            this.tableAdapterManager.Table190_SpecialFactorTableAdapter = null;
            this.tableAdapterManager.Table200_FinancialRelationTableAdapter = null;
            this.tableAdapterManager.Table240_AshkhasAccountTableAdapter = null;
            this.tableAdapterManager.Table250_BankNamesTableAdapter = null;
            this.tableAdapterManager.Table300_BOMInfoTableAdapter = null;
            this.tableAdapterManager.Table510_CountUnitTableAdapter = null;
            this.tableAdapterManager.Table945_SmsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // table071_UnitConvertTableAdapter
            // 
            this.table071_UnitConvertTableAdapter.ClearBeforeFill = true;
            // 
            // Form05_Unit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 442);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.uiPanel0);
            this.Controls.Add(this.bindingNavigator1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "Form05_Unit";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "معرفی واحدهای شمارش";
            this.Load += new System.EventHandler(this.Form05_Unit_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form05_Unit_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).EndInit();
            this.uiPanel0.ResumeLayout(false);
            this.uiPanel0Container.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table_070_CountUnitInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel1)).EndInit();
            this.uiPanel1.ResumeLayout(false);
            this.uiPanel1Container.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEX2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table071_UnitConvertBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            this.bindingNavigator1.ResumeLayout(false);
            this.bindingNavigator1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.UI.Dock.UIPanelManager uiPanelManager1;
        private Janus.Windows.UI.Dock.UIPanel uiPanel1;
        private Janus.Windows.UI.Dock.UIPanelInnerContainer uiPanel1Container;
        private Janus.Windows.UI.Dock.UIPanel uiPanel0;
        private Janus.Windows.UI.Dock.UIPanelInnerContainer uiPanel0Container;
        private Janus.Windows.GridEX.GridEX gridEX1;
        private Janus.Windows.GridEX.GridEX gridEX2;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        
        private System.Windows.Forms.ToolStripButton bt_Save;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton bt_Del;
        private DataSet11_RestaurantSystem dataSet11_RestaurantSystem;
        private System.Windows.Forms.BindingSource table_070_CountUnitInfoBindingSource;
        private DataSet11_RestaurantSystemTableAdapters.Table_070_CountUnitInfoTableAdapter table_070_CountUnitInfoTableAdapter;
        private DataSet11_RestaurantSystemTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingSource table071_UnitConvertBindingSource;
        private DataSet11_RestaurantSystemTableAdapters.Table071_UnitConvertTableAdapter table071_UnitConvertTableAdapter;
    }
}