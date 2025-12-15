using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class Form19_PrintOrderFish : Form
    {
        Int32 _OrderNo;
        Int16 _DprtmntCd;

        public Form19_PrintOrderFish()
        {
            InitializeComponent();
        }
        public Form19_PrintOrderFish(Int16 DepartmentCode)
        {
            InitializeComponent();
            _DprtmntCd = DepartmentCode;
        }

        private void Form19_PrintOrderFish_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));

            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;

            faDatePickerStrip1.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            if (toolStripTextBox1.Text == "")
            {
                this.view120_AllOrderInfoTableAdapter.FillByDateOnly(
                this.dataSet11_RestaurantSystem.View120_AllOrderInfo,
                faDatePickerStrip1.FADatePicker.Text, _DprtmntCd);
            }
            else
            {
                _OrderNo = Convert.ToInt32(toolStripTextBox1.Text);

                this.view120_AllOrderInfoTableAdapter.FillByIdTitle(
                    this.dataSet11_RestaurantSystem.View120_AllOrderInfo,
                    _OrderNo);
            }

            //CrystalReport11_OrderFishByPrice cryrpt11 =
            //    new CrystalReport11_OrderFishByPrice();
            //cryrpt11.SetDataSource(
            //dataSet11_RestaurantSystem.Tables["View120_AllOrderInfo"]);
            //crystalReportViewer1.ReportSource = cryrpt11;

            //CrystalReport11_OrderFishNoPrice cryrpt11 =
            //    new CrystalReport11_OrderFishNoPrice();
            //cryrpt11.SetDataSource(
            //dataSet11_RestaurantSystem.Tables["View120_AllOrderInfo"]);
            //crystalReportViewer1.ReportSource = cryrpt11;
        }
    }
}
