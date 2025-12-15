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
    public partial class Form20_CashDailyBalance : Form
    {
        int _DepartmentCode = -1;
        string _User;
        bool _BackSpace = false;
        
        string _Printer3Name = null;
        bool _IsInPrinter3NameFeild = false;

        public Form20_CashDailyBalance()
        {
            InitializeComponent();
        }

        public Form20_CashDailyBalance(int DepartmentCode,string User)
        {
            InitializeComponent();
            _DepartmentCode = DepartmentCode;
            _User = User;
        }

        private void Form20_CashDailyBalance_Load(object sender, EventArgs e)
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

            //SelectPrinterName();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == false)
            {
                this.Cursor = Cursors.WaitCursor;
                this.view230_AllSanadGroupedTableAdapter.FillByDeprtmntDate(
                    this.dataSet12_RestaurantReports.View230_AllSanadGrouped,
                    Convert.ToInt16(_DepartmentCode),
                    faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);

                this.Cursor = Cursors.Default;
            }
            else if (Class_BasicOperation.Limited == true)
            {
                this.Cursor = Cursors.WaitCursor;
                this.view230_AllSanadGroupedTableAdapter.FillByDeprtmntDate(
                    this.dataSet12_RestaurantReports.View230_AllSanadGrouped,
                    Convert.ToInt16(_DepartmentCode),
                    faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);

                this.Cursor = Cursors.Default;
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == false)
            {
                this.Cursor = Cursors.WaitCursor;
                this.view230_DailyBalanceTotalTableAdapter.FillByDptDateTotal(
                    this.dataSet12_RestaurantReports.View230_DailyBalanceTotal,
                    faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text,
                    Convert.ToInt16(_DepartmentCode));

                this.Cursor = Cursors.Default;
            }
            else if (Class_BasicOperation.Limited == true)
            {
                this.Cursor = Cursors.WaitCursor;
                this.view230_AllSanadGroupedTableAdapter.FillByDeprtmntDate(
                    this.dataSet12_RestaurantReports.View230_AllSanadGrouped,
                    Convert.ToInt16(_DepartmentCode),
                    faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);

                this.Cursor = Cursors.Default;
            }
        }

        private void SelectPrinterName()
        {
            XmlTextReader xml_reader = new XmlTextReader("XMLFile02_PrinterInfo.xml");
            while (xml_reader.Read())
            {
                switch (xml_reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (xml_reader.Name == "Printer3Name")
                            _IsInPrinter3NameFeild = true;
                        break;
                    case XmlNodeType.Text:
                        if (_IsInPrinter3NameFeild)
                        {
                            _Printer3Name = xml_reader.Value;
                            _IsInPrinter3NameFeild = false;
                        }
                        break;
                }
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
                faDatePickerStrip2.Focus();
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
                toolStripSplitButton1.Select();
            }
            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void Form20_CashDailyBalance_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
                faDatePickerStrip1.Focus();
        }
    }
}
