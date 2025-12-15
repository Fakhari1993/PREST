using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace RestaurantSystem
{
    public partial class Form10_SumOfSaleByDate : Form
    {
        int _DprtmntCd = -1;

        bool _BackSpace = false;


        public Form10_SumOfSaleByDate()
        {
            InitializeComponent();
        }

        public Form10_SumOfSaleByDate(int DepartmentCode)
        {
            InitializeComponent();
            _DprtmntCd = DepartmentCode;
        }

        private void Form10_SumOfSaleByDate_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));

            //this.WindowState = FormWindowState.Maximized;

            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;

            faDatePickerStrip1.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;

            copyToolStripButton_Click(sender, e);
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {
                this.view130_SumSaleByDateTableAdapter.FillByLimited(
             this.dataSet12_RestaurantReports.View130_SumSaleByDate,
             Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
             faDatePickerStrip2.FADatePicker.Text);

                CrystalReport13_SumSaleByDate cryrpt13 =
                    new CrystalReport13_SumSaleByDate();
                cryrpt13.SetDataSource(
                dataSet12_RestaurantReports.Tables["View130_SumSaleByDate"]);
                crystalReportViewer1.ReportSource = cryrpt13;
            }
            else if (Class_BasicOperation.Limited == false)
            {
                this.view130_SumSaleByDateTableAdapter.FillByDptDate(
               this.dataSet12_RestaurantReports.View130_SumSaleByDate,
               Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
               faDatePickerStrip2.FADatePicker.Text);

                CrystalReport13_SumSaleByDate cryrpt13 =
                    new CrystalReport13_SumSaleByDate();
                cryrpt13.SetDataSource(
                dataSet12_RestaurantReports.Tables["View130_SumSaleByDate"]);
                crystalReportViewer1.ReportSource = cryrpt13;
            }
           
        }


        private void faDatePickerStrip2_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePickerStrip textBox = (FarsiLibrary.Win.Controls.FADatePickerStrip)sender;
                if (textBox.FADatePicker.Text.Length == 4)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
                else if (textBox.FADatePicker.Text.Length == 7)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
            }
        }

        private void faDatePickerStrip1_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePickerStrip textBox = (FarsiLibrary.Win.Controls.FADatePickerStrip)sender;
                if (textBox.FADatePicker.Text.Length == 4)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
                else if (textBox.FADatePicker.Text.Length == 7)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
            }
        }

        private void faDatePickerStrip1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;

            else if (e.KeyChar == 13)
            {
                ((FarsiLibrary.Win.Controls.FADatePickerStrip)sender).FADatePicker.HideDropDown();
                copyToolStripButton.Select();
            }
            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void faDatePickerStrip2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;

            else if (e.KeyChar == 13)
            {
                ((FarsiLibrary.Win.Controls.FADatePickerStrip)sender).FADatePicker.HideDropDown();
                faDatePickerStrip2.Focus();
            }
            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void Form10_SumOfSaleByDate_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.Control && e.KeyCode == Keys.F)
            {
                faDatePickerStrip1.Focus();
            }
        }

        
    }
}
