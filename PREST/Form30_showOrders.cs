using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Printing;

namespace RestaurantSystem
{
    public partial class Form30_showOrders : Form
    {
        SqlConnection ConBank = new SqlConnection(Properties.Settings.Default.PBANK);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        String user;
        bool _BackSpace = false;
        string _Printer1Name;
        public Form30_showOrders()
        {
            InitializeComponent();
        }
        public Form30_showOrders(String _user)
        {
            InitializeComponent();
            user = _user;
        }
        private void Form30_showOrders_Load(object sender, EventArgs e)
        {
            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;
            
            faDatePickerStrip1.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
            gridEX1.DropDowns["Person"].DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,column02 from Table_045_PersonInfo");

            //gridEX1.DropDowns["drpBank"].DataSource = ClDoc.ReturnTable(ConBank, "SELECT ColumnId,Column02 FROM Table_020_BankCashAccInfo");
            //gridEX1.DropDowns["drpUser"].DataSource = ClDoc.ReturnTable(ConBase, "SELECT ColumnId,Column01,Column02 FROM Table_045_PersonInfo");
            bt_Display_Click(sender, e);
            mltTypeOrder.SelectedIndex = 0;
        }

        private void bt_Display_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {
                gridEX1.RemoveFilters();
                string typeSelected = "";
                if (mltTypeOrder.SelectedIndex == 1)
                    typeSelected = " StausPay=1 AND ";
                if (mltTypeOrder.SelectedIndex == 2)
                    typeSelected = " StausPay=0 AND ";
                if (mltTypeOrder.SelectedIndex == 3)
                    typeSelected = " IsCancel=1 AND ";
                if (mltTypeOrder.SelectedIndex == 4)
                    typeSelected = " IsClosed=1 AND ";
                if (mltTypeOrder.SelectedIndex == 5)
                    typeSelected = " IsClosed=0 AND ";

                gridEX1.DataSource = ClDoc.ReturnTable(conRest,
                @"SELECT dbo.Table160_OrderTitle.*,
                " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS creditName,
                " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo.Column02 AS bankName
                FROM   dbo.Table160_OrderTitle
                Left JOIN " + ConBase.Database + @".dbo.Table_045_PersonInfo
                ON  dbo.Table160_OrderTitle.IdSharePerson = " + ConBase.Database + @".dbo.Table_045_PersonInfo.ColumnId
                Left  JOIN " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo
                ON  Table160_OrderTitle.BankId = " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo.ColumnId 
                WHERE " + typeSelected + " (dbo.Table160_OrderTitle.OrderDate >='" + faDatePickerStrip1.FADatePicker.Text + "') AND (dbo.Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "') and (dbo.Table160_OrderTitle.Archive=1) ");

            }
            else if (Class_BasicOperation.Limited == false)
            {

                gridEX1.RemoveFilters();
                string typeSelected = "";
                if (mltTypeOrder.SelectedIndex == 1)
                    typeSelected = " StausPay=1 AND ";
                if (mltTypeOrder.SelectedIndex == 2)
                    typeSelected = " StausPay=0 AND ";
                if (mltTypeOrder.SelectedIndex == 3)
                    typeSelected = " IsCancel=1 AND ";
                if (mltTypeOrder.SelectedIndex == 4)
                    typeSelected = " IsClosed=1 AND ";
                if (mltTypeOrder.SelectedIndex == 5)
                    typeSelected = " IsClosed=0 AND ";

                gridEX1.DataSource = ClDoc.ReturnTable(conRest,
                @"SELECT dbo.Table160_OrderTitle.*,
                " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS creditName,
                " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo.Column02 AS bankName
                FROM   dbo.Table160_OrderTitle
                Left JOIN " + ConBase.Database + @".dbo.Table_045_PersonInfo
                ON  dbo.Table160_OrderTitle.IdSharePerson = " + ConBase.Database + @".dbo.Table_045_PersonInfo.ColumnId
                Left  JOIN " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo
                ON  Table160_OrderTitle.BankId = " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo.ColumnId 
                WHERE " + typeSelected + " (dbo.Table160_OrderTitle.OrderDate >='" + faDatePickerStrip1.FADatePicker.Text + "') AND (dbo.Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "')  ");
            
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
                mltTypeOrder.Focus();
            }
            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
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

        private void bt_SendToExcel_Click(object sender, EventArgs e)
        {
            if (Form11_RestaurantMainForm.CheckScope(user, 20))
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    gridEXExporter1.GridEX = gridEX1;
                    FileStream File = (FileStream)saveFileDialog1.OpenFile();
                    gridEXExporter1.Export(File);
                    Class_BasicOperation.ShowMsg("", "ارسال به اکسل با موفقیت انجام گرفت", "Information");
                }
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void mltTypeOrder_KeyPress(object sender, KeyPressEventArgs e)
        {
             if (e.KeyChar == 13)
            {
                bt_Display_Click(sender, e);
            }
        }

        private void Form30_showOrders_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                faDatePickerStrip1.Focus();
            }
        }

        private void gridEX1_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            try
            {
                //int idTitle = Convert.ToInt32(gridEX1.GetValue("IdTitle").ToString());
                //Form10_PreviewOrder frm10 = new Form10_PreviewOrder(idTitle);
                //frm10.Show();
                string Date = ClDoc.ExScalar2(conRest.ConnectionString, @"select top(1)  OrderDate from Table160_OrderTitle where  IdSharePerson = "+ Convert.ToInt32(gridEX1.GetValue("IdSharePerson")) + " order by IdTitle desc");
  
                Frm_PrintFactor frm = new Frm_PrintFactor(Convert.ToInt32(gridEX1.GetValue("OrderNo")), Date);
                frm.ShowDialog();

            }
            catch
            { MessageBox.Show("کاربر گرامی قادر به چاپ این سفارش نمی باشید"); }
        }
        private void SelectPrinterName()
        {

            DataTable dtPrint = ClDoc.ReturnTable(conRest, "SELECT PrinterName FROM Table005_PrinterInfo");
            //_Printer1Name = dtPrint.Rows[0]["PrinterName"].ToString();
            @_Printer1Name = dtPrint.Rows[0]["PrinterName"].ToString();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            //if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
            //    if (printDialog1.ShowDialog() == DialogResult.OK)
            //    {
            //        gridEXPrintDocument1.GridEX = gridEX1;
            //        printPreviewDialog1.ShowDialog();

            //    }

            string Date = ClDoc.ExScalar2(conRest.ConnectionString, @"select top(1)  OrderDate from Table160_OrderTitle where OrderNo <> " + Convert.ToInt32(gridEX1.GetValue("OrderNo"))
                     + " and IdSharePerson = " + Convert.ToInt32(gridEX1.GetValue("IdSharePerson")) + "  order by IdTitle desc");

            Frm_PrintFactor frm = new Frm_PrintFactor(Convert.ToInt32(gridEX1.GetValue("OrderNo")), Date);
            frm.ShowDialog();
        }

        private void Form30_showOrders_FormClosing(object sender, FormClosingEventArgs e)
        {
            gridEX1.RemoveFilters();
        }

       

       
       
    }
}
