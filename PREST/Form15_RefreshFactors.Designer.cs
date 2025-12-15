namespace RestaurantSystem
{
    partial class Form15_RefreshFactors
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
            this.button1 = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.dataSet11_RestaurantSystem = new RestaurantSystem.DataSet11_RestaurantSystem();
            this.table160_OrderTitleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.table160_OrderTitleTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table160_OrderTitleTableAdapter();
            this.tableAdapterManager = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager();
            this.table120_SeatInfoTableAdapter = new RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table120_SeatInfoTableAdapter();
            this.sumPriceOrderTextBox = new System.Windows.Forms.TextBox();
            this.table120_SeatInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.seatActiveCheckBox = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table160_OrderTitleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table120_SeatInfoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Enabled = false;
            this.button1.Location = new System.Drawing.Point(146, 66);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 25);
            this.button1.TabIndex = 0;
            this.button1.Text = "تاييد";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar1.Location = new System.Drawing.Point(12, 34);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.progressBar1.Size = new System.Drawing.Size(342, 23);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(342, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "در حال مرتب سازی فاکتورها ...";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataSet11_RestaurantSystem
            // 
            this.dataSet11_RestaurantSystem.DataSetName = "DataSet11_RestaurantSystem";
            this.dataSet11_RestaurantSystem.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table160_OrderTitleBindingSource
            // 
            this.table160_OrderTitleBindingSource.DataMember = "Table160_OrderTitle";
            this.table160_OrderTitleBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // table160_OrderTitleTableAdapter
            // 
            this.table160_OrderTitleTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Table000_CorpInfoTableAdapter = null;
            this.tableAdapterManager.Table005_PrinterInfoTableAdapter = null;
            this.tableAdapterManager.Table110_SeatTypeTableAdapter = null;
            this.tableAdapterManager.Table120_SeatInfoTableAdapter = this.table120_SeatInfoTableAdapter;
            this.tableAdapterManager.Table130_MenuGroupTableAdapter = null;
            this.tableAdapterManager.Table140_MenuItemTableAdapter = null;
            this.tableAdapterManager.Table150_ServicingTypeTableAdapter = null;
            this.tableAdapterManager.Table160_OrderTitleTableAdapter = this.table160_OrderTitleTableAdapter;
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
            // sumPriceOrderTextBox
            // 
            this.sumPriceOrderTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sumPriceOrderTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table160_OrderTitleBindingSource, "SumPriceOrder", true));
            this.sumPriceOrderTextBox.Enabled = false;
            this.sumPriceOrderTextBox.Location = new System.Drawing.Point(12, 35);
            this.sumPriceOrderTextBox.Name = "sumPriceOrderTextBox";
            this.sumPriceOrderTextBox.Size = new System.Drawing.Size(100, 21);
            this.sumPriceOrderTextBox.TabIndex = 5;
            // 
            // table120_SeatInfoBindingSource
            // 
            this.table120_SeatInfoBindingSource.DataMember = "Table120_SeatInfo";
            this.table120_SeatInfoBindingSource.DataSource = this.dataSet11_RestaurantSystem;
            // 
            // seatActiveCheckBox
            // 
            this.seatActiveCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.seatActiveCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.table120_SeatInfoBindingSource, "SeatActive", true));
            this.seatActiveCheckBox.Enabled = false;
            this.seatActiveCheckBox.Location = new System.Drawing.Point(250, 34);
            this.seatActiveCheckBox.Name = "seatActiveCheckBox";
            this.seatActiveCheckBox.Size = new System.Drawing.Size(104, 24);
            this.seatActiveCheckBox.TabIndex = 6;
            this.seatActiveCheckBox.Text = "checkBox1";
            this.seatActiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // Form15_RefreshFactors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(366, 106);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.seatActiveCheckBox);
            this.Controls.Add(this.sumPriceOrderTextBox);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form15_RefreshFactors";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مرتب سازی فاکتورها";
            this.Load += new System.EventHandler(this.Form15_RefreshFactors_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11_RestaurantSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table160_OrderTitleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table120_SeatInfoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label1;
        private DataSet11_RestaurantSystem dataSet11_RestaurantSystem;
        private System.Windows.Forms.BindingSource table160_OrderTitleBindingSource;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table160_OrderTitleTableAdapter table160_OrderTitleTableAdapter;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox sumPriceOrderTextBox;
        private RestaurantSystem.DataSet11_RestaurantSystemTableAdapters.Table120_SeatInfoTableAdapter table120_SeatInfoTableAdapter;
        private System.Windows.Forms.BindingSource table120_SeatInfoBindingSource;
        private System.Windows.Forms.CheckBox seatActiveCheckBox;
    }
}