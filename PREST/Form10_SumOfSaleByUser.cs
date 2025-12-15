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
    public partial class Form10_SumOfSaleByUser : Form
    {
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        String user;
        bool _BackSpace = false;
        string _Printer1Name;
        public Form10_SumOfSaleByUser()
        {
            InitializeComponent();
        }
        public Form10_SumOfSaleByUser(String _user)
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
            

//            gridEX1.DataSource = ClDoc.ReturnTable(conRest,
//                @"SELECT * FROM table160_OrderTitle 
//                WHERE IsClosed=0 AND (OrderDate >=' " + faDatePickerStrip1.FADatePicker.Text + "') AND (OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "') ");
            DataTable dtUser = ClDoc.ReturnTable(conRest, " Select N'همه' AS UserName union SELECT UserName FROM Table020_UsersInfo Order by UserName desc");

            mltUser.DataSource = dtUser;
            mltUser.DisplayMember = "UserName";
            mltUser.ValueMember = "UserName";
            mltUser.SelectedIndex = 0;
            //cmbCompName.DataBind();
            mltUser.Enabled = true;
            DataTable dtTypeOrder = new DataTable();
            dtTypeOrder.Columns.Add("orderType");
            dtTypeOrder.Columns.Add("orderTypeCode");
            dtTypeOrder.Rows.Add("همه",0);
            dtTypeOrder.Rows.Add("تسویه شده",1);
            dtTypeOrder.Rows.Add("تسویه نشده",2);
            dtTypeOrder.Rows.Add("لغو شده",3);
            mltTypeOrder.DataSource = dtTypeOrder;
            mltTypeOrder.DisplayMember = "orderType";
            mltTypeOrder.ValueMember = "orderTypeCode";
            mltTypeOrder.SelectedIndex = 0;

            bt_Display_Click(sender, e);
        }

        private void bt_Display_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {
                string typeOrder = "";
                if (Convert.ToInt16(mltTypeOrder.Value) == 1)
                    typeOrder = " StausPay=1 AND ";
                else if (Convert.ToInt16(mltTypeOrder.Value) == 2)
                    typeOrder = " StausPay=0 AND ";
                else if (Convert.ToInt16(mltTypeOrder.Value) == 3)
                    typeOrder = " IsCancel=1 AND ";
                string typeUser = "";
                if (mltUser.Text != "همه")
                    typeUser = " LastUser='" + mltUser.Text + "' AND ";

                gridEX1.DataSource = ClDoc.ReturnTable(conRest,
                                @"SELECT * FROM table160_OrderTitle 
                WHERE " + typeUser + " IsClosed=0  AND " + typeOrder + " (OrderDate >='" + faDatePickerStrip1.FADatePicker.Text + "') AND (OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "')  And Archive=1");
            }
            else if (Class_BasicOperation.Limited == false)
            {

                string typeOrder = "";
                if (Convert.ToInt16(mltTypeOrder.Value) == 1)
                    typeOrder = " StausPay=1 AND ";
                else if (Convert.ToInt16(mltTypeOrder.Value) == 2)
                    typeOrder = " StausPay=0 AND ";
                else if (Convert.ToInt16(mltTypeOrder.Value) == 3)
                    typeOrder = " IsCancel=1 AND ";
                string typeUser = "";
                if (mltUser.Text != "همه")
                    typeUser = " LastUser='" + mltUser.Text + "' AND ";

                gridEX1.DataSource = ClDoc.ReturnTable(conRest,
                                @"SELECT * FROM table160_OrderTitle 
                WHERE " + typeUser + " IsClosed=0  AND " + typeOrder + " (OrderDate >='" + faDatePickerStrip1.FADatePicker.Text + "') AND (OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "') ");
           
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
                int idTitle = Convert.ToInt32(gridEX1.GetValue("IdTitle").ToString());
                Form10_PreviewOrder frm10 = new Form10_PreviewOrder(idTitle);
                frm10.Show();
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
                if (printDialog1.ShowDialog() == DialogResult.OK)
                {
                    gridEXPrintDocument1.GridEX = gridEX1;
                    printPreviewDialog1.ShowDialog();
                }
        }

       
       
    }
}
