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

namespace RestaurantSystem
{
    public partial class Form28_ShowCloseCash : Form
    {
        bool _BackSpace = false;
        
        SqlConnection ConAcnt = new SqlConnection(Properties.Settings.Default.PACNT);
        SqlConnection ConBank = new SqlConnection(Properties.Settings.Default.PBANK);
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        DataTable dtHeader = new DataTable();
        DataTable dtDetail = new DataTable();
        String user;
        public Form28_ShowCloseCash()
        {
            InitializeComponent();
        }
        public Form28_ShowCloseCash(String _user)
        {
            InitializeComponent();
            user=_user;
            
        }
        private void Form28_ShowCloseCash_Load(object sender, EventArgs e)
        {
            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;

            faDatePickerStrip1.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;

            faDatePickerStrip2.FADatePicker.SelectedDateTime =
              FarsiLibrary.Utils.PersianDate.Now;
        
            gridExDetails.DropDowns["drpBank"].DataSource = ClDoc.ReturnTable(ConBank, "SELECT ColumnId,Column02 FROM Table_020_BankCashAccInfo");
            gridExDetails.DropDowns["drpUser"].DataSource = ClDoc.ReturnTable(ConBase, "SELECT ColumnId,Column01,Column02 FROM Table_045_PersonInfo");
            gridExHeader.DropDowns["Doc"].DataSource = ClDoc.ReturnTable(ConAcnt, "Select ColumnId,Column00 from Table_060_SanadHead");

            bt_Display_Click(sender, e);
        }

        private void gridExHeader_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {


            int SanadId = 0;
            SanadId = Convert.ToInt32(gridExHeader.GetValue("Column02"));

            PACNT.Class_BasicOperation._UserName = "admin";
            PACNT.Class_BasicOperation._FinYear = "1395";
            PACNT.Class_BasicOperation._OrgCode =1;
            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;

            
                foreach (Form item in Application.OpenForms)
                {
                    if (item.Name == "Form01_AccDocument")
                    {
                        item.BringToFront();
                        TextBox txt_S = (TextBox)item.ActiveControl;
                        txt_S.Text = SanadId.ToString();
                        PACNT._2_DocumentMenu.Form01_AccDocument frms = (PACNT._2_DocumentMenu.Form01_AccDocument)item;
                        frms.bt_Search_Click(sender, e);
                        return;
                    }
                }
                PACNT._2_DocumentMenu.Form01_AccDocument frm = new PACNT._2_DocumentMenu.Form01_AccDocument(
                true, int.Parse(SanadId.ToString()));
                try
                {
                    frm.MdiParent = Form11_RestaurantMainForm.ActiveForm;
                }
                catch
                {
                }
                frm.Show();
                  gridExHeader.DropDowns["Doc"].DataSource = ClDoc.ReturnTable(ConAcnt, "Select ColumnId,Column00 from Table_060_SanadHead");
           
       
        }

        private void bt_Display_Click(object sender, EventArgs e)
        {
            if (Class_BasicOperation.Limited == true)
            {
                if (faDatePickerStrip1.FADatePicker.SelectedDateTime.HasValue && faDatePickerStrip2.FADatePicker.SelectedDateTime.HasValue)
                {
                    dataSet12_RestaurantReports.EnforceConstraints = false;
                    if (Form11_RestaurantMainForm.CheckScope(user, 27))
                    {
                        table950_CloseCashTableAdapter.FillByLlimited(dataSet12_RestaurantReports.Table950_CloseCash,
                             faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text);

                        table160_OrderTitleTableAdapter.FillByAllLimited(dataSet12_RestaurantReports.Table160_OrderTitle,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text);
                    }
                    else
                    {
                        table950_CloseCashTableAdapter.Fill(dataSet12_RestaurantReports.Table950_CloseCash,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text, user);
                        table160_OrderTitleTableAdapter.FillByLimited(dataSet12_RestaurantReports.Table160_OrderTitle,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text, user);
                    }
                    dataSet12_RestaurantReports.EnforceConstraints = true;
                }
            }
            else if (Class_BasicOperation.Limited == false)
            {
                if (faDatePickerStrip1.FADatePicker.SelectedDateTime.HasValue && faDatePickerStrip2.FADatePicker.SelectedDateTime.HasValue)
                {
                    dataSet12_RestaurantReports.EnforceConstraints = false;
                    if (Form11_RestaurantMainForm.CheckScope(user, 27))
                    {
                        table950_CloseCashTableAdapter.FillAllBy(dataSet12_RestaurantReports.Table950_CloseCash,
                             faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text);
                        table160_OrderTitleTableAdapter.FillByAll(dataSet12_RestaurantReports.Table160_OrderTitle,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text);
                    }
                    else
                    {
                        table950_CloseCashTableAdapter.Fill(dataSet12_RestaurantReports.Table950_CloseCash,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text, user);
                        table160_OrderTitleTableAdapter.Fill(dataSet12_RestaurantReports.Table160_OrderTitle,
                            faDatePickerStrip1.FADatePicker.Text, faDatePickerStrip2.FADatePicker.Text, user);
                    }
                    dataSet12_RestaurantReports.EnforceConstraints = true;
                }
            }
        }

        private void bt_SendToExcel_Click(object sender, EventArgs e)
        {
            if (Form11_RestaurantMainForm. CheckScope(user, 20))
            {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                gridEXExporter1.GridEX = gridExDetails;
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                int closeCashId = Convert.ToInt32(gridExHeader.GetValue("ColumnId").ToString());
                Form10_PreviewCloseCash frm10 = new Form10_PreviewCloseCash(closeCashId,gridExHeader.GetValue("Column01").ToString());
                frm10.Show();
            }
            catch
            {
                MessageBox.Show("سندی انتخاب نکرده اید.");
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
                bt_Display.Select();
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

        private void Form28_ShowCloseCash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                faDatePickerStrip1.Focus();
            }
            if (e.Control && e.KeyCode == Keys.P)
            {
               btnPrint_Click(sender, e);
            }
        }

        private void faDatePickerStrip1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void gridExDetails_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            try
            {
                int idTitle = Convert.ToInt32(gridExDetails.GetValue("IdTitle").ToString());
                Form10_PreviewOrder frm10 = new Form10_PreviewOrder(idTitle);
                frm10.Show();
            }
            catch
            {
                MessageBox.Show("سندی انتخاب نکرده اید.");
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {

                    int CloseId = Convert.ToInt32(gridExHeader.GetValue("ColumnId"));
                    int SanadID = Convert.ToInt32(gridExHeader.GetValue("Column02"));
                
                

                    if (SanadID != 0)
                    {
                        string Message = "آیا مایل به حذف سند مربوط به این فاکتور هستید؟";


                        if (DialogResult.Yes == MessageBox.Show(Message, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                        {
                            ClDoc.IsFinal_ID(SanadID);
                            //حذف سند مربوط به صندوق
                            ClDoc.DeleteDetail_ID(SanadID, 69, CloseId);
                            //درج صفر در شماره سند صندوق
                            ClDoc.RunSqlCommand(ConRest.ConnectionString, "UPDATE Table950_CloseCash SET Column02=0 where ColumnId=" + CloseId);
                            //باز کردن صندوق های بسته شده
                            ClDoc.RunSqlCommand(ConRest.ConnectionString, "UPDATE Table160_OrderTitle SET CloseCashID=NULL,IsClosed=0 where CloseCashID=" + CloseId);
                            Class_BasicOperation.ShowMsg("", "حذف سند حسابداری با موفقیت صورت گرفت", "Information");
                            bt_Display_Click(sender, e);
                        }
                    }
               
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

       
   
    }
}
