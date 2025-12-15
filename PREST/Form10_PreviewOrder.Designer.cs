namespace RestaurantSystem
{
    partial class Form10_PreviewOrder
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
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.rdbPrice = new Janus.Windows.EditControls.UIRadioButton();
            this.rdbNoPrice = new Janus.Windows.EditControls.UIRadioButton();
            this.rdbOfficial = new Janus.Windows.EditControls.UIRadioButton();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.BackgroundImage = global::RestaurantSystem.Properties.Resources.me_bg;
            this.uiGroupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.uiGroupBox1.Controls.Add(this.rdbPrice);
            this.uiGroupBox1.Controls.Add(this.rdbNoPrice);
            this.uiGroupBox1.Controls.Add(this.rdbOfficial);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiGroupBox1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.uiGroupBox1.Size = new System.Drawing.Size(692, 43);
            this.uiGroupBox1.TabIndex = 8;
            this.uiGroupBox1.Text = "نوع گزارش";
            this.uiGroupBox1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.UseDefault;
            // 
            // rdbPrice
            // 
            this.rdbPrice.BackColor = System.Drawing.Color.Transparent;
            this.rdbPrice.Dock = System.Windows.Forms.DockStyle.Right;
            this.rdbPrice.Location = new System.Drawing.Point(377, 16);
            this.rdbPrice.Name = "rdbPrice";
            this.rdbPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdbPrice.Size = new System.Drawing.Size(104, 24);
            this.rdbPrice.TabIndex = 2;
            this.rdbPrice.Text = "پرینت قیمت دار";
            this.rdbPrice.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.rdbPrice.CheckedChanged += new System.EventHandler(this.rdbOfficial_CheckedChanged);
            // 
            // rdbNoPrice
            // 
            this.rdbNoPrice.BackColor = System.Drawing.Color.Transparent;
            this.rdbNoPrice.Dock = System.Windows.Forms.DockStyle.Right;
            this.rdbNoPrice.Location = new System.Drawing.Point(481, 16);
            this.rdbNoPrice.Name = "rdbNoPrice";
            this.rdbNoPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdbNoPrice.Size = new System.Drawing.Size(104, 24);
            this.rdbNoPrice.TabIndex = 3;
            this.rdbNoPrice.Text = "بدون قیمت";
            this.rdbNoPrice.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.rdbNoPrice.CheckedChanged += new System.EventHandler(this.rdbOfficial_CheckedChanged);
            // 
            // rdbOfficial
            // 
            this.rdbOfficial.BackColor = System.Drawing.Color.Transparent;
            this.rdbOfficial.Checked = true;
            this.rdbOfficial.Dock = System.Windows.Forms.DockStyle.Right;
            this.rdbOfficial.Location = new System.Drawing.Point(585, 16);
            this.rdbOfficial.Name = "rdbOfficial";
            this.rdbOfficial.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdbOfficial.Size = new System.Drawing.Size(104, 24);
            this.rdbOfficial.TabIndex = 1;
            this.rdbOfficial.TabStop = true;
            this.rdbOfficial.Text = "پرینت رسمی";
            this.rdbOfficial.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.rdbOfficial.CheckedChanged += new System.EventHandler(this.rdbOfficial_CheckedChanged);
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 43);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.SelectionFormula = "";
            this.crystalReportViewer1.Size = new System.Drawing.Size(692, 383);
            this.crystalReportViewer1.TabIndex = 9;
            this.crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            this.crystalReportViewer1.ViewTimeSelectionFormula = "";
            // 
            // Form10_PreviewOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 426);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.uiGroupBox1);
            this.Name = "Form10_PreviewOrder";
            this.Text = "Form10_PreviewOrder";
            this.Load += new System.EventHandler(this.Form10_PreviewOrder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.EditControls.UIRadioButton rdbPrice;
        private Janus.Windows.EditControls.UIRadioButton rdbNoPrice;
        private Janus.Windows.EditControls.UIRadioButton rdbOfficial;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;

    }
}