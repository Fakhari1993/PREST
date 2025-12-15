namespace RestaurantSystem
{
    partial class Form17_SelectChangeSeat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form17_SelectChangeSeat));
            Janus.Windows.GridEX.GridEXLayout gridEX2_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.table110_SeatTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.table110_SeatTypeTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table110_SeatTypeTableAdapter();
            this.tableAdapterManager = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager();
            this.table120_SeatInfoTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table120_SeatInfoTableAdapter();
            this.table120_SeatInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.gridEX1 = new Janus.Windows.GridEX.GridEX();
            this.groupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.gridEX2 = new Janus.Windows.GridEX.GridEX();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table110_SeatTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table120_SeatInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox2)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table110_SeatTypeBindingSource
            // 
            this.table110_SeatTypeBindingSource.DataMember = "Table110_SeatType";
            this.table110_SeatTypeBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // table110_SeatTypeTableAdapter
            // 
            this.table110_SeatTypeTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Table_070_CountUnitInfoTableAdapter = null;
            this.tableAdapterManager.Table000_CorpInfoTableAdapter = null;
            this.tableAdapterManager.Table005_PrinterInfoTableAdapter = null;
            this.tableAdapterManager.Table015_ProcessInfoTableAdapter = null;
            this.tableAdapterManager.Table020_UsersInfoTableAdapter = null;
            this.tableAdapterManager.Table071_UnitConvertTableAdapter = null;
            this.tableAdapterManager.Table072_MaterialsAnalyzeTableAdapter = null;
            this.tableAdapterManager.Table110_SeatTypeTableAdapter = this.table110_SeatTypeTableAdapter;
            this.tableAdapterManager.Table120_SeatInfoTableAdapter = this.table120_SeatInfoTableAdapter;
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
            // table120_SeatInfoTableAdapter
            // 
            this.table120_SeatInfoTableAdapter.ClearBeforeFill = true;
            // 
            // table120_SeatInfoBindingSource
            // 
            this.table120_SeatInfoBindingSource.DataMember = "FK_Table120_SeatInfo_Table110_SeatType";
            this.table120_SeatInfoBindingSource.DataSource = this.table110_SeatTypeBindingSource;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.gridEX1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.Location = new System.Drawing.Point(454, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(252, 446);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.Text = "انتخاب گروه";
            this.groupBox1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // gridEX1
            // 
            this.gridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.gridEX1.AlternatingColors = true;
            this.gridEX1.ColumnAutoResize = true;
            this.gridEX1.DataSource = this.table110_SeatTypeBindingSource;
            gridEX1_DesignTimeLayout.LayoutString = resources.GetString("gridEX1_DesignTimeLayout.LayoutString");
            this.gridEX1.DesignTimeLayout = gridEX1_DesignTimeLayout;
            this.gridEX1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEX1.GroupByBoxVisible = false;
            this.gridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.HighlightInactive;
            this.gridEX1.Location = new System.Drawing.Point(3, 17);
            this.gridEX1.Name = "gridEX1";
            this.gridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX1.Size = new System.Drawing.Size(246, 426);
            this.gridEX1.TabIndex = 5;
            this.gridEX1.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gridEX2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(454, 446);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.Text = "انتخاب محل دقيق پذيرايي";
            this.groupBox2.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // gridEX2
            // 
            this.gridEX2.AllowCardSizing = false;
            this.gridEX2.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.gridEX2.AlternatingColors = true;
            this.gridEX2.CardWidth = 100;
            this.gridEX2.CellSelectionMode = Janus.Windows.GridEX.CellSelectionMode.SingleCell;
            this.gridEX2.ColumnAutoResize = true;
            this.gridEX2.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
            this.gridEX2.DataSource = this.table120_SeatInfoBindingSource;
            gridEX2_DesignTimeLayout.LayoutString = resources.GetString("gridEX2_DesignTimeLayout.LayoutString");
            this.gridEX2.DesignTimeLayout = gridEX2_DesignTimeLayout;
            this.gridEX2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEX2.ExpandableCards = false;
            this.gridEX2.GroupByBoxVisible = false;
            this.gridEX2.GroupRowVisualStyle = Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
            this.gridEX2.HideSelection = Janus.Windows.GridEX.HideSelection.HighlightInactive;
            this.gridEX2.Location = new System.Drawing.Point(3, 17);
            this.gridEX2.Name = "gridEX2";
            this.gridEX2.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.gridEX2.Size = new System.Drawing.Size(448, 426);
            this.gridEX2.TabIndex = 6;
            this.gridEX2.View = Janus.Windows.GridEX.View.CardView;
            this.gridEX2.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.gridEX2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.gridEX2_MouseClick);
            // 
            // Form17_SelectChangeSeat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(706, 446);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form17_SelectChangeSeat";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "انتخاب / تغيير فضای پذيرايي";
            this.Load += new System.EventHandler(this.Form17_SelectChangeSeat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table110_SeatTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table120_SeatInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupBox2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEX2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DataSet11_RestaurantSystem dataSet11_RestaurantSystem;
        private System.Windows.Forms.BindingSource table110_SeatTypeBindingSource;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table110_SeatTypeTableAdapter table110_SeatTypeTableAdapter;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager tableAdapterManager;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table120_SeatInfoTableAdapter table120_SeatInfoTableAdapter;
        private System.Windows.Forms.BindingSource table120_SeatInfoBindingSource;
        private Janus.Windows.EditControls.UIGroupBox groupBox1;
        private Janus.Windows.EditControls.UIGroupBox groupBox2;
        private Janus.Windows.GridEX.GridEX gridEX1;
        private Janus.Windows.GridEX.GridEX gridEX2;
    }
}