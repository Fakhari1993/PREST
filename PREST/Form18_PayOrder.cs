using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;

namespace RestaurantSystem
{
    public partial class Form18_PayOrder : Form
    {
        bool isOrderOk = false;
        SqlDataAdapter sda, sdaPcrms;
        SqlCommand cmdc = new SqlCommand();
        SqlCommandBuilder cb = new SqlCommandBuilder();
        Class.Class_Documents clDoc = new Class.Class_Documents();
        int _OrderTitleId, _SeatTypeId, _SeatId, _DepartmentCode, _ShakhsCode, _SaleType,
        _ServiceSum, _OrderDiscount, _OrderTax, _OrderCost, expense;
        string CardNumber2;
        SqlConnection ConBank=new SqlConnection(Properties.Settings.Default.PBANK);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConPCRM= new SqlConnection(Properties.Settings.Default.PCRMS);
  
        Int64 _OrderSum, _OrderNet, _tax;
        string _OrderDate, _User;

        int idwErrorCode = 0;
        
        public Form18_PayOrder()
        {
            InitializeComponent();
        }

        public Form18_PayOrder(
            int OrderTitleId, Int64 OrderSum, string User, 
            int DepartmentCode, int SaleType, int ServiceSum,
             int OrderDiscount, int OrderTax, int OrderCost, Int64 OrderNet, int _expense,Int64 tax)
        {
            InitializeComponent();

            _OrderTitleId = OrderTitleId;
            //_SeatTypeId = SeatTypeId;
           
            _DepartmentCode = DepartmentCode;
    
            _SaleType = SaleType;
            _ServiceSum = ServiceSum;
            _OrderDiscount = OrderDiscount;
            _OrderTax = OrderTax;
            _OrderCost = OrderCost;
            _OrderSum = OrderSum;
            _OrderNet = OrderNet;
            //_OrderDate = OrderDate;
            _User = User;
            expense = _expense;
            _tax = tax;
        }
        private void Form18_PayOrder_Load(object sender, EventArgs e)
        {
            mlt_Bank.DataSource = clDoc.ReturnTable(ConBank, "SELECT ColumnId,Column02 FROM Table_020_BankCashAccInfo WHERE Column01=0");
            mlt_Person.DataSource = clDoc.ReturnTable(ConBase, "SELECT ColumnId,Column01,Column02 FROM Table_045_PersonInfo");
            chkCash.Focus();
            lblTotalPrice.Text = _OrderNet.ToString("n0");
            CalcFields();
        }
        public bool isOrder
        {
            get
            {
                return (isOrderOk);
            }
        }

        private void CalcFields()
        {
            if (txtCash_Price.Text == "")
                txtCash_Price.Text = "0";
            if (txtCard_PosPrice.Text == "")
                txtCard_PosPrice.Text = "0";
            if (txt_Person_Price.Text == "")
                txt_Person_Price.Text = "0";
            if (txt_ParkCardPrice.Text == "")
                txt_ParkCardPrice.Text = "0";
            Int64 total = Convert.ToInt32(lblTotalPrice.Text.Replace(",", ""));
             
             
            Int64 cash=0,card=0,credit=0,user=0;
            try
            {
                card = Convert.ToInt32(txtCard_PosPrice.Text.Replace(",", ""));
            }
            catch { }
            try
            {
                credit = Convert.ToInt32(txt_ParkCardPrice.Text.Replace(",", ""));
            }
            catch { } 
            try
            {
                cash = Convert.ToInt32(txtCash_Price.Text.Replace(",", ""));
            }
            catch { } 
            try
            {
                user = Convert.ToInt32(txt_Person_Price.Text.Replace(",", ""));
            }
            catch { }
            

            lblRemain.Text = (total - (cash + credit + card + user)).ToString("n0");
        }

        private void chkCash_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCash.Checked)
            {
                txtCash_Price.Enabled = true;

                txtCash_Price.Text = lblRemain.Text;
                txtCash_Price.Focus();
                txtCash_Price.SelectAll();
            }
            else
            {
                txtCash_Price.Text = "0";
                txtCash_Price.Enabled = false;
            }
        }

        private void chkCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCard.Checked)
            {
                mlt_Bank.Enabled = true;
                txtCard_PosPrice.Enabled = true;

                txtCard_PosPrice.Text = lblRemain.Text;
                txtCard_PosPrice.Focus();
                txtCard_PosPrice.SelectAll();
            }
            else
            {
                txtCard_PosPrice.Text = "0";
                txtCard_PosPrice.Enabled = false;
                mlt_Bank.Enabled = false;
            }
        }

        private void chkUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUser.Checked)
            {
                mlt_Person.Enabled = true;
                txt_Person_Price.Enabled = true;

                txt_Person_Price.Text = lblRemain.Text;
                mlt_Person.Focus();
                txt_Person_Price.SelectAll();
            }
            else
            {
                txt_Person_Price.Text = "0";
                txt_Person_Price.Enabled = false;
                mlt_Person.Enabled = false;
            }
        }

        private void chkCreditCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCreditCard.Checked)
            {
            }
        }

        private void txtCard_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
        }

        private void txtCreditCard_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
        }

       

        private void nvgPay_Click(object sender, EventArgs e)
        {
            try
            {

                if (lblTotalPrice.Text == "0")
                    throw new Exception("ثبت سفارش با مبلغ 0 امکان پذیر نمی باشد.");
               
                if (FinalCheckData())
                {
                    if (DialogResult.Yes == MessageBox.Show("آیا مایل به تسویه سفارش جاری می باشید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                    {
                        int? Person = null;

                        if (chkUser.Checked)
                            Person = Convert.ToInt16(mlt_Person.Value.ToString());

                        int transactionId = 0;
                        //try
                        //{
                        //    //بررسی معتبر بودن کارت پارک
//                            if (chkCreditCard.Checked)
//                            {
//                                DataTable dtCard = clDoc.ReturnTable(ConPCRM, "SELECT Column00 FROM Table_05_Card WHERE Column00 = '" + txt_ParkCard.Text + "'");
//                                if (dtCard.Rows.Count < 1)
//                                    throw new Exception("دستبند معرفی نشده است");
//                                DataTable dtCard1 = clDoc.ReturnTable(ConPCRM,
//                                    @"SELECT TOP 1 tdw.*,tdwc.ID as ChildID,SUBSTRING( cast(CAST(tdwc.Column03 AS TIME) AS NVARCHAR),0,6) AS [exit],
//                                ISNULL ( tdwc.Column02 ,'') AS enteruser, 
//                                ISNULL (tdwc.Column05,'')AS exituser 
//                                FROM   Table_15_DelivaryWristlet tdw 
//                                JOIN Table_40_DelivaryWristletChild tdwc 
//                                ON  tdwc.Column00 = tdw.ID
//                                WHERE  tdwc.Column04 = 1 
//                                AND tdwc.Column01 = '" + txt_ParkCard.Text + @"' 
//                                ORDER BY tdw.Column05 DESC");
//                                if (dtCard.Rows.Count < 1)
//                                    throw new Exception("دستبند آزاد است");
//                                using (SqlConnection Con = new SqlConnection(Properties.Settings.Default.PCRMS))
//                                {
//                                    Con.Open();

//                                    SqlCommand Comm = new SqlCommand(@"SELECT ISNULL(
//                                                                            SUM(ISNULL(tct.Column05, 0)) -SUM(ISNULL(tct.Column06, 0)),
//                                                                            0
//                                                                        )
//                                                                FROM   Table_10_CardTransaction tct
//                                                                WHERE  tct.column00 = '" + txt_ParkCard.Text + "'", Con);
//                                    Int64 remain = Math.Abs(Convert.ToInt64(Comm.ExecuteScalar().ToString()));
//                                    SqlCommand Comm2 = new SqlCommand(@"SELECT Column08
//                                                                FROM   Table_05_Card
//                                                                WHERE  Column00 = '" + txt_ParkCard.Text + "'", Con);
//                                    Int64 lowCredit = Convert.ToInt64(Comm2.ExecuteScalar().ToString());

//                                    Con.Close();
//                                    if (remain - lowCredit < Convert.ToInt64(txt_ParkCardPrice.Value))
//                                        throw new Exception("اعتبار کافی نیست");

//                                }

//                            }

                            //درج در جدول پارک و سفارش

                          

//                            if (chkCreditCard.Checked)
//                            {
//                                using (SqlConnection ConPcrm = new SqlConnection(Properties.Settings.Default.PCRMS))
//                                {

//                                    ConPcrm.Open();
//                                    SqlParameter Key = new SqlParameter("Key", System.Data.SqlDbType.Int);
//                                    Key.Direction = System.Data.ParameterDirection.Output;
//                                    String localIP = GetLocalIPAddress();
//                                    String nowDate = FarsiLibrary.Utils.PersianDate.Now.ToString("0000/00/00");

//                                    SqlCommand Insert = new SqlCommand(@"INSERT INTO  [Table_10_CardTransaction]
//                                                    ([Column00],[Column01],[Column02],[Column03],[Column04],[Column05]
//                                                   ,[Column06],[Column09],[Column08],[Column13]
//                                                   ,[Column15],[Column17])VALUES
//                                                   ('" + txt_ParkCard.Text + @"','" + nowDate +
//                                                       @"',5,N'خرید از رستوران-" + txt_ParkCard.Text + "', NULL, " +
//                                                       (Convert.ToInt64(txt_ParkCardPrice.Value)) + ",0,0,N'" + _User + @"',getdate(),'" + localIP + @"','" + CardNumber2 + @"'); SET @Key=SCOPE_IDENTITY()", ConPcrm);
//                                    Insert.Parameters.Add(Key);
//                                    Insert.ExecuteNonQuery();
//                                    transactionId = int.Parse(Key.Value.ToString());
//                                }

////                            }
//                        }
//                        catch { }
                            clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table160_OrderTitle SET  UserReceive='" + _User + "' ,TimeReceive=getdate(), PayCash=" + txtCash_Price.Value.ToString() + ", PayCredit=" + txt_Person_Price.Value.ToString() +
                                ",PayCard=" + txtCard_PosPrice.Value.ToString() + ", CreditUser=" + (chkUser.Checked && mlt_Person.Text.Trim() != "" ? mlt_Person.Value.ToString() : "NULL") +
                                ",StausPay=1, BankId=" + (mlt_Bank.Text.Trim() == "" ? "NULL" : mlt_Bank.Value.ToString()) +
                                                ",PayCreditCard=" + txt_ParkCardPrice.Value.ToString() +
                                                ", CardNumber=" + (txt_ParkCard.Text.Trim() == "" ? "NULL" : "'" + txt_ParkCard.Text.Trim() + "'") +
                                                ",PayCreditCardId=" + transactionId +
                                                " WHERE IdTitle=" + _OrderTitleId);

                            //InsertIntoSeatInfo();
                            MessageBox.Show("تسویه سفارش با موفقیت انجام شد");
                            this.Close();
                            isOrderOk = true;
                        }
                }
                else
                {
                    if (lblRemain.Text != "0")
                        MessageBox.Show("مبالغ را کامل وارد کنید");
                    else Class_BasicOperation.ShowMsg("", "اطلاعات مورد نیاز را تکمیل کنید", "Warning");
                }
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }
        private bool FinalCheckData()
        {
            bool ret = false;
            if (lblRemain.Text == "0")
            {
                ret = true;
            }
            if (chkCard.Checked && mlt_Bank.SelectedItem == null)
                ret = false;
            if (chkUser.Checked && mlt_Person.SelectedItem == null)
                ret = false;

            return ret;
        }
        public void InsertIntoSeatInfo()
        {
           clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table120_SeatInfo SET SeatActive = " +
                                0 + " WHERE (SeatTypeId = " + _SeatTypeId +
                                ") and (SeatNo = " + _SeatId + ")");

        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
        }

        private void chkCash_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (e.KeyChar == 13)
            {
                
                Class_BasicOperation.isEnter(e.KeyChar);
            }
        }

        private void Form18_PayOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                nvgPay_Click(sender, e);
        }
        public string GetLocalIPAddress()
        {
            string IP = string.Empty;
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        IP = ip.ToString();
                        break;
                    }
                }
            }
            catch
            {
            }
            return IP;
        }

        
        
    }
}
