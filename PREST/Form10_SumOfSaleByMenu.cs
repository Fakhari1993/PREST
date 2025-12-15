using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml;
using Stimulsoft.Report;

namespace RestaurantSystem
{
    public partial class Form10_SumOfSaleByMenu : Form
    {
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        int _DprtmntCd = -1;
        bool _BackSpace = false;
        
        bool _IsInPrinter3NameFeild = false;

        public Form10_SumOfSaleByMenu()
        {
            InitializeComponent();
        }

        public Form10_SumOfSaleByMenu(int DepartmentCode)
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

            printNoPrice_Click(sender, e);
            DataTable dtGroup = clDoc.ReturnTable(ConRest, "SELECT MenuGroupCode,MenuGroupName FROM Table130_MenuGroup union Select 0,N'همه'");
            
            mltGroup.DataSource = dtGroup;
            mltGroup.DisplayMember = "MenuGroupName";
            mltGroup.ValueMember = "MenuGroupCode";
            mltGroup.SelectedIndex = 0;
            //cmbCompName.DataBind();
            mltGroup.Enabled = true;

            DataTable dtMenu = clDoc.ReturnTable(ConRest, "SELECT ItemCode,ItemName FROM Table140_MenuItem union Select 0,N'همه'");

            mltMenu.DataSource = dtMenu;
            mltMenu.DisplayMember = "ItemName";
            mltMenu.ValueMember = "ItemCode";
            mltMenu.SelectedIndex = 0;
            //cmbCompName.DataBind();
            mltMenu.Enabled = true;
        }
        
        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            this.view140_SumSaleByMenuTableAdapter.FillByDptDate(
                this.dataSet12_RestaurantReports.View140_SumSaleByMenu,
                Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
                faDatePickerStrip2.FADatePicker.Text);

            CrystalReport14_SumSaleByMenu cryrpt14 =
                new CrystalReport14_SumSaleByMenu();
            cryrpt14.SetDataSource(
            dataSet12_RestaurantReports.Tables["View140_SumSaleByMenu"]);
            crystalReportViewer1.ReportSource = cryrpt14;
        }

        

        private void faDatePickerStrip2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;

            else if (e.KeyChar == 13)
            {
                ((FarsiLibrary.Win.Controls.FADatePickerStrip)sender).FADatePicker.HideDropDown();
                //copyToolStripButton.Select();
            }
            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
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

        private void Form10_SumOfSaleByMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                faDatePickerStrip1.Focus();
            }
        }

        private void printByPrice_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {

                CrystalReport14_SumSaleByMenu cryrpt14 =
                    new CrystalReport14_SumSaleByMenu();
                if (Convert.ToInt16(mltGroup.Value) == 0 && Convert.ToInt16(mltMenu.Value) == 0)
                {
                    this.view140_SumSaleByMenuTableAdapter.FillByLimited(
                    this.dataSet12_RestaurantReports.View140_SumSaleByMenu,
                    Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);
                    cryrpt14.SetDataSource(
                    dataSet12_RestaurantReports.Tables["View140_SumSaleByMenu"]);
                }
                else
                {
                    if (Convert.ToInt16(mltMenu.Value) == 0)
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, "SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (MenuGroupCode = " + mltGroup.Value + ") AND Archive=1");
                        cryrpt14.SetDataSource(dtPrint);
                    }
                    else
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, @"SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (ItemCode = " + mltMenu.Value + ")  AND Archive=1");
                        cryrpt14.SetDataSource(dtPrint);
                    }
                }
                crystalReportViewer1.ReportSource = cryrpt14;
            }
            else if (Class_BasicOperation.Limited == false)
            {
                CrystalReport14_SumSaleByMenu cryrpt14 =
                   new CrystalReport14_SumSaleByMenu();
                if (Convert.ToInt16(mltGroup.Value) == 0 && Convert.ToInt16(mltMenu.Value) == 0)
                {
                    this.view140_SumSaleByMenuTableAdapter.FillByDptDate(
                    this.dataSet12_RestaurantReports.View140_SumSaleByMenu,
                    Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);
                    cryrpt14.SetDataSource(
                    dataSet12_RestaurantReports.Tables["View140_SumSaleByMenu"]);
                }
                else
                {
                    if (Convert.ToInt16(mltMenu.Value) == 0)
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, "SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (MenuGroupCode = " + mltGroup.Value + ")");
                        cryrpt14.SetDataSource(dtPrint);
                    }
                    else
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, @"SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (ItemCode = " + mltMenu.Value + ")");
                        cryrpt14.SetDataSource(dtPrint);
                    }
                }
                crystalReportViewer1.ReportSource = cryrpt14;
            }
        }

        private void printNoPrice_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {
                CrystalReport17_SumSaleByMenuNoPrice cryrpt17 =
                       new CrystalReport17_SumSaleByMenuNoPrice();
                if (Convert.ToInt16(mltGroup.Value) == 0 && Convert.ToInt16(mltMenu.Value) == 0)
                {
                    this.view140_SumSaleByMenuTableAdapter.FillByLimited(
                    this.dataSet12_RestaurantReports.View140_SumSaleByMenu,
                    Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);
                    cryrpt17.SetDataSource(
                    dataSet12_RestaurantReports.Tables["View140_SumSaleByMenu"]);
                }
                else
                {
                    if (Convert.ToInt16(mltMenu.Value) == 0)
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, "SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (MenuGroupCode = " + mltGroup.Value + ")  AND Archive=1");
                        cryrpt17.SetDataSource(dtPrint);
                    }
                    else
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, @"SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (ItemCode = " + mltMenu.Value + ") AND Archive=1");
                        cryrpt17.SetDataSource(dtPrint);
                    }
                }

                crystalReportViewer1.ReportSource = cryrpt17;
            }
            else if (Class_BasicOperation.Limited == false)
            {
                CrystalReport17_SumSaleByMenuNoPrice cryrpt17 =
                   new CrystalReport17_SumSaleByMenuNoPrice();
                if (Convert.ToInt16(mltGroup.Value) == 0 && Convert.ToInt16(mltMenu.Value) == 0)
                {
                    this.view140_SumSaleByMenuTableAdapter.FillByDptDate(
                    this.dataSet12_RestaurantReports.View140_SumSaleByMenu,
                    Convert.ToInt16(_DprtmntCd), faDatePickerStrip1.FADatePicker.Text,
                    faDatePickerStrip2.FADatePicker.Text);
                    cryrpt17.SetDataSource(
                    dataSet12_RestaurantReports.Tables["View140_SumSaleByMenu"]);
                }
                else
                {
                    if (Convert.ToInt16(mltMenu.Value) == 0)
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, "SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (MenuGroupCode = " + mltGroup.Value + ")");
                        cryrpt17.SetDataSource(dtPrint);
                    }
                    else
                    {
                        DataTable dtPrint = clDoc.ReturnTable(ConRest, @"SELECT     DepartmentCode, OrderDate, ItemCode, SumQty, SumPrice, ItemName, MenuGroupCode" +
                            " FROM         dbo.View140_SumSaleByMenu" +
                            " WHERE     (DepartmentCode = " + Convert.ToInt16(_DprtmntCd) + ") AND (OrderDate BETWEEN '" + faDatePickerStrip1.FADatePicker.Text + "' AND '" + faDatePickerStrip2.FADatePicker.Text + "') AND (ItemCode = " + mltMenu.Value + ")");
                        cryrpt17.SetDataSource(dtPrint);
                    }
                }

                crystalReportViewer1.ReportSource = cryrpt17;
            }
        }

        private void mltGroup_ValueChanged(object sender, EventArgs e)
        {
            DataTable dtMenu = clDoc.ReturnTable(ConRest, "SELECT ItemCode,ItemName FROM Table140_MenuItem WHERE MenuGroupCode="+mltGroup.Value+" union Select 0,N'همه'");

            mltMenu.DataSource = dtMenu;
            mltMenu.DisplayMember = "ItemName";
            mltMenu.ValueMember = "ItemCode";
            mltMenu.SelectedIndex = 0;
            //cmbCompName.DataBind();
            mltMenu.Enabled = true;
        }

        
    }
}
