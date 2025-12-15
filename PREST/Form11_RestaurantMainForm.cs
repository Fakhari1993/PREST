using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Threading;
using System.Drawing.Printing;
using Stimulsoft.Report;
using DevComponents.DotNetBar;
using System.Net;

namespace RestaurantSystem
{
    public partial class Form11_RestaurantMainForm : Form
    {
        string user, dprtmnt;
        int dptcd,  expense;
        string newpassword = null;
         Class.Class_Documents clDoc = new Class.Class_Documents();
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);

        string _Printer1Name,_Printer2Name;

        
        public Form11_RestaurantMainForm()
        {
            InitializeComponent();
        }
        public static bool CheckScope(String user, int position)
        {
            Class.Class_Documents clDoc = new Class.Class_Documents();
            SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
            bool ret = true;
            DataTable dtRet = clDoc.ReturnTable(ConRest, "SELECT UserScope FROM Table020_UsersInfo WHERE UserName='"+user+"'");
            String scope = dtRet.Rows[0]["UserScope"].ToString();
            if (scope.Substring(position-1, 1) == "0")
                ret = false;
            return ret;
        }
        public Form11_RestaurantMainForm(
            string _user, string _dprtmnt, int _dptcd,int _expense,bool Limit)
        {
            InitializeComponent();
            user = _user;
            dprtmnt = _dprtmnt;
            dptcd = _dptcd;
            expense = _expense;
            Class_BasicOperation.Limited = Limit;
            Class_BasicOperation._UserName = _user;
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("fa-IR");
            Class_BasicOperation.ChangeLanguage("fa-IR");


            this.WindowState = FormWindowState.Maximized;

            toolStripStatusLabel1.Text = "امروز : " +
                FarsiLibrary.Utils.PersianDate.Now.LocalizedWeekDayName.ToString() +
                " " + FarsiLibrary.Utils.PersianDate.Now.Day.ToString() + " " +
                FarsiLibrary.Utils.PersianDate.Now.LocalizedMonthName.ToString() + " " +
                FarsiLibrary.Utils.PersianDate.Now.Year.ToString();

            this.table000_CorpInfoTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table000_CorpInfo);

            toolStripStatusLabel2.Text =user ;
            toolStripStatusLabel8.Text = corpNameTextBox.Text;

            this.Text = dprtmnt + " - سيستم پذيرايي";
          //StartBckWorker(sender, e);

            Class.Class_Documents ClsDoc = new Class.Class_Documents();
            try
            {
                ClsDoc.RunSqlCommand(conRest.ConnectionString, @"IF COL_LENGTH('Table000_CorpInfo', 'Archiv') IS NULL
                                BEGIN
                                    ALTER TABLE Table000_CorpInfo
                                    ADD Archiv Bit NULL default 0
                                END
                              
                                ");
                ClsDoc.RunSqlCommand(conRest.ConnectionString, @" 
                                update Table000_CorpInfo set Archiv=0 where Archiv is null");
            }
            catch { }
           
        }

        private void Form11_RestaurantMainForm_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("آیا مایلید از برنامه خارج شوید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                e.Cancel = true;

           
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form12_RstrntMenuInfo");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form12_RstrntMenuInfo frm12 = new Form12_RstrntMenuInfo(dptcd,user);
                frm12.MdiParent = this;
                frm12.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form13_RstrntSeatInfo");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form13_RstrntSeatInfo frm13 = new Form13_RstrntSeatInfo(dptcd,user);
                //frm13.MdiParent = this;
                frm13.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form14_ServicingType");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form14_ServicingType frm14 = new Form14_ServicingType(dptcd,user);
                frm14.MdiParent = this;
                frm14.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form06_ChangePassword");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form06_ChangePassword frm06 = new Form06_ChangePassword(user);
                frm06.ShowDialog();

                newpassword = frm06.newpass;

                if (newpassword != null)
                {
                    SaveData();
                }
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void SaveData()
        {
            SqlCommand cmdc = new SqlCommand();
            cmdc.Connection = new SqlConnection(
                Properties.Settings.Default.FunComplexDBConnectionString);

            SqlCommandBuilder cb = new SqlCommandBuilder();

            cmdc.CommandText = "UPDATE Table020_UsersInfo SET Password = '" +
                                newpassword + "' WHERE UserName = '" + user + "'";

            cmdc.CommandType = CommandType.Text;
            cmdc.Connection.Open();
            cmdc.ExecuteNonQuery();
            cmdc.Connection.Close();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form16_OredringRegistration"))
            {
                view010_AllUserScopeTableAdapter.FillByFormName(
                   dataSet11_RestaurantSystem.View010_AllUserScope,
                   Convert.ToByte(dptcd), user, "Form16_OredringRegistration");

                if (view010_AllUserScopeBindingSource.Count > 0)
                {

                    Form16_OredringRegistration frm16 =
                        new Form16_OredringRegistration(user, dptcd,expense);
                    frm16.MdiParent = this;
                    frm16.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form19_PaymentCash");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form19_PaymentCash frm19 =
                    new Form19_PaymentCash(dptcd, user);
                frm19.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form20_CashDailyBalance");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form20_CashDailyBalance frm20 =
                    new Form20_CashDailyBalance(dptcd, user);
                frm20.MdiParent = this;
                frm20.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
                dataSet11_RestaurantSystem.View010_AllUserScope,
                Convert.ToByte(dptcd), user, "Form10_SumOfSaleByDate");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form10_SumOfSaleByMenu frm10 =
                    new Form10_SumOfSaleByMenu(dptcd);
                frm10.MdiParent = this;
                frm10.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
               dataSet11_RestaurantSystem.View010_AllUserScope,
               Convert.ToByte(dptcd), user, "Form10_SumOfSaleByMenu");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form10_SumOfSaleByMenu frm10 =
                    new Form10_SumOfSaleByMenu(dptcd);
                frm10.MdiParent = this;
                frm10.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
               dataSet11_RestaurantSystem.View010_AllUserScope,
               Convert.ToByte(dptcd), user, "Form11_Configuration");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form11_Configuration frm10 =
                    new Form11_Configuration(user, dptcd);
                frm10.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
               dataSet11_RestaurantSystem.View010_AllUserScope,
               Convert.ToByte(dptcd), user, "Form15_RefreshFactors");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {
                Form15_RefreshFactors frm15 = new Form15_RefreshFactors();

                if (MessageBox.Show("توجه!!!   " +
                    "در صورت اجرای این برنامه کليه سفارشات باز ، بدون تسويه بسته و غیر قابل دسترس خواهند شد،" +
                    " آیا برای انجام اين عمليات اطمینان داريد ؟ ", "",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                    frm15.ShowDialog();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            Form19_PrintOrderFish frm19 = new Form19_PrintOrderFish(
                Convert.ToInt16(dptcd));
            frm19.ShowDialog();
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
               dataSet11_RestaurantSystem.View010_AllUserScope,
               Convert.ToByte(dptcd), user, "Form12_BomInfo");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {
                Form12_BomInfo frm121 = new Form12_BomInfo(user, dptcd);
                frm121.MdiParent = this;
                frm121.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            view010_AllUserScopeTableAdapter.FillByFormName(
               dataSet11_RestaurantSystem.View010_AllUserScope,
               Convert.ToByte(dptcd), user, "Form15_ConcumerGoods");

            if (view010_AllUserScopeBindingSource.Count > 0)
            {
                Form15_ConcumerGoods frm151 = new Form15_ConcumerGoods(user, dptcd);
                frm151.MdiParent = this;
                frm151.Show();
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

       
        private void btnMenuService_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form14_ServicingType"))
            {
               
                if (CheckScope(user, 2))
                {

                    Form14_ServicingType frm14 = new Form14_ServicingType(dptcd,user);
                    frm14.MdiParent = this;
                    frm14.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuTable_Click(object sender, EventArgs e)
        {

            if (!CheckOpenForms("Form13_RstrntSeatInfo"))
            {
              
                if (CheckScope(user,1))
                {

                    Form13_RstrntSeatInfo frm = new Form13_RstrntSeatInfo(dptcd,user);
                    frm.MdiParent = this;
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuListMenu_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form12_RstrntMenuInfo"))
            {
              
                if (CheckScope(user, 4))
                {

                    Form12_RstrntMenuInfo frm12 = new Form12_RstrntMenuInfo(dptcd,user);
                    frm12.MdiParent = this;
                    frm12.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuAnalyze_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form12_BomInfo"))
            {
               
                if (CheckScope(user, 3))
                {
                    Form12_BomInfo frm12 = new Form12_BomInfo(user,dptcd);
                    frm12.MdiParent = this;
                    frm12.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuSetting_Click(object sender, EventArgs e)
        {

            if (!CheckOpenForms("Form11_Configuration"))
            {
               
                if (CheckScope(user, 5))
                {

                    Form11_Configuration frm10 =new Form11_Configuration(user, dptcd);
                    frm10.MdiParent = this;
                    frm10.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }
        private void btnMenuPassword_Click(object sender, EventArgs e)
        {
           
            if (view010_AllUserScopeBindingSource.Count > 0)
            {

                Form06_ChangePassword frm06 = new Form06_ChangePassword(user);
                frm06.ShowDialog();

                newpassword = frm06.newpass;

                if (newpassword != null)
                {
                    SaveData();
                }
            }
            else
            {
                MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
        }

        private bool CheckOpenForms(string FormName)
        {
            foreach (Form item in Application.OpenForms)
            {
                if (item.Name == FormName)
                {
                    item.BringToFront();
                    return true;
                }
            }
            return false;
        }

        private void btnMenuAdd_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form16_OredringRegistration"))
            {
               
                if (CheckScope(user, 6))
                {

                    Form16_OredringRegistration frm16 =
                        new Form16_OredringRegistration(user, dptcd,expense);
                    frm16.MdiParent = this;
                    frm16.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuCash_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form19_PaymentCash"))
            {
               
                if (view010_AllUserScopeBindingSource.Count > 0)
                {

                    Form19_PaymentCash frm19 =
                        new Form19_PaymentCash(dptcd, user);
                    frm19.MdiParent = this;
                    frm19.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripMenuItem16_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {

        }

        private void btnMenuTaraz_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form20_CashDailyBalance"))
            {
                
                if (CheckScope(user, 12))
                {

                    Form20_CashDailyBalance frm20 =
                        new Form20_CashDailyBalance(dptcd, user);
                    frm20.MdiParent = this;
                    frm20.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuReportDate_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form10_SumOfSaleByDate"))
            {
                
                if (CheckScope(user, 10))
                {

                    Form10_SumOfSaleByDate frm10 =
                        new Form10_SumOfSaleByDate(dptcd);
                    frm10.MdiParent = this;
                    frm10.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuReportMenu_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form10_SumOfSaleByMenu"))
            {
                
                if (CheckScope(user, 11))
                {

                    Form10_SumOfSaleByMenu frm10 =
                        new Form10_SumOfSaleByMenu(dptcd);
                    frm10.MdiParent = this;
                    frm10.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuOrders_Click(object sender, EventArgs e)
        {
            
            if (!CheckOpenForms("Form30_showOrders"))
            {
                if (CheckScope(user, 9))
                {
                    Form30_showOrders frm30= new Form30_showOrders(user);
                    frm30.MdiParent = this;
                    frm30.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuSort_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form15_RefreshFactors"))
            {
                
                if (CheckScope(user, 14))
                {
                    Form15_RefreshFactors frm15 = new Form15_RefreshFactors();

                    if (MessageBox.Show("توجه!!!   " +
                        "در صورت اجرای این برنامه کليه سفارشات باز ، بدون تسويه بسته و غیر قابل دسترس خواهند شد،" +
                        " آیا برای انجام اين عمليات اطمینان داريد ؟ ", "",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                        frm15.MdiParent = this; 
                        frm15.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuAnbar_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form15_ConcumerGoods"))
            {

                if (CheckScope(user, 15))
                {
                    Form02_Material frm02= new Form02_Material(user);
                    frm02.MdiParent = this;
                    frm02.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ribbonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMenuMessage_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form21_Message"))
            {
           

                    Form21_Message frm10 = new Form21_Message(user, dptcd);
                    frm10.MdiParent = this;
                    frm10.Show();
            
            }
        }

        private void btnMenuBase_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form22_PublicSetting"))
            {
                Form22_PublicSetting frm22 = new Form22_PublicSetting();
                frm22.MdiParent = this;
                frm22.Show();
            }
        }

        private void btnMenuUserList_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form23_UserList"))
            {
                Form23_UserList frm23 = new Form23_UserList();
                frm23.MdiParent = this;
                frm23.Show();
            }
        }

        private void Form11_RestaurantMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            
            Application.Exit();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form24_SettingTransactions"))
            {
                Form24_SettingTransactions frm23 = new Form24_SettingTransactions();
                frm23.MdiParent = this;
                frm23.Show();
            }
        }

        private void btnMenuCloseDesk_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form25_CloseCash"))
            {
                if (CheckScope(user, 7))
                {
                    Form25_CloseCash frm23 = new Form25_CloseCash(user);
                    frm23.MdiParent = this;
                    frm23.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);

                }
            }
        }

        private void btnMenuTax_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form27_Tax"))
            {
                Form27_Tax frm27 = new Form27_Tax();
                frm27.MdiParent = this;
                frm27.Show();
            }
        }

        private void btnMenuShowClose_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form28_ShowCloseCash"))
            {
                if (CheckScope(user, 13))
                {
                    Form28_ShowCloseCash frm28 = new Form28_ShowCloseCash(user);
                    frm28.MdiParent = this;
                    frm28.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuPersonal_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form29_PersonalList"))
            {
                if (CheckScope(user, 8))
                {
                    Form29_PersonalList frm28 = new Form29_PersonalList(user);
                    frm28.MdiParent = this;
                    frm28.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
          
            DataTable dtPrint = clDoc.ReturnTable(conRest,
                "SELECT * FROM Table160_OrderTitle WHERE DoPrint=0 AND IsWindows=0"+
                       " AND IsClosed=0 AND IsCancel=0 and OrderDate='" + FarsiLibrary.Utils.PersianDate.Now.ToString("YYYY/MM/DD") + "'");

            for (int i = 0; i < dtPrint.Rows.Count; i++)
            {
                PrinterSettings settings2 = new PrinterSettings();
                settings2.PrinterName = "";
                //CrystalReport11_OrderFishNoPrice cryrpt11NoPrice2= new CrystalReport11_OrderFishNoPrice();
                SelectPrinterName();

                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                     if (printer.ToString() == _Printer2Name)
                        settings2.PrinterName = printer;
                }

                if (Convert.ToBoolean(dtPrint.Rows[i]["MainPrint"]) == false)
                {
                    DataTable dtPrintMain = clDoc.ReturnTable(conRest, "SELECT * FROM Table160_OrderTitle WHERE DoPrint=0 AND IsWindows=0" +
                       " AND MainPrint=0 and OrderDate='" + FarsiLibrary.Utils.PersianDate.Now.ToString("YYYY/MM/DD") + "'");
                    DataTable dtPrinter = clDoc.ReturnTable(conRest,
                        " Select * from (SELECT PrinterName FROM Table130_MenuGroup UNION SELECT PrinterName2 as PrinterName FROM Table130_MenuGroup) as t WHERE PrinterName is not null");
                  
//                    DataTable dtDetails = clDoc.ReturnTable(conRest, @"SELECT     tot.IdTitle, tot.OrderDate, tot.OrderDateTime, tot.OrderNo, 
//                      tot.SaleTypeCode, tot.ShakhsCode, tot.OrderDes, tot.SumPriceOrder, 
//                      tot.Discount1, tot.Discount2, tot.ServiceSum, tot.DiscountDes, 
//                      tot.NetSumPrice, tot.NetSumText, tot.OrderTax, tot.DepartmentCode, 
//                      tot.LastUser, tot.SeatTypeCode, tot.SeatId, tot.SeatName, 
//                      tot.LastTimeDoing, tot.SanadAutoNo, tot.ServicingCode, tod.MenuGroupCode,
//                       tod.ItemCode, tmi.ItemName, tod.ItemQty, tod.ItemUnit, 
//                      tod.ItemPrice, tod.TotalItemPrice, tci.CorpName, tci.CorpCode, 
//                      tci.CorpAdd, tci.CorpTel, tci.CorpFax, tot.EditPrint, 
//                      tot.MainPrint, tot.ServiceCount, tod.TypeEdit, tod.CountEdit, 
//                      tod.Id, tod.LastCount,tmg.PrinterName,tmg.PrinterName2,tmg.MenuGroupName,
//                      ABS(tod.LastCount-tod.ItemQty) as diff 
//FROM         dbo.Table160_OrderTitle AS tot INNER JOIN
//                      dbo.Table170_OrderDetail AS tod ON tot.IdTitle = tod.IdTitle INNER JOIN
//                      dbo.Table140_MenuItem AS tmi ON tod.ItemCode = tmi.ItemCode INNER JOIN
//                      dbo.Table130_MenuGroup AS tmg ON tmi.MenuGroupCode = tmg.MenuGroupCode CROSS JOIN
//                      dbo.Table000_CorpInfo AS tci
//                      WHERE tot.IdTitle=" + dtPrint.Rows[i]["IdTitle"].ToString());
                    DataTable dtDetails = clDoc.ReturnTable(conRest, @"SELECT        dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderNo, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column01 AS CodeShare, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column06 AS Address, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column07 AS Tell, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column19 AS Mobile, dbo.Table140_MenuItem.ItemName, dbo.Table170_OrderDetail.ItemQty, 
                         dbo.Table140_MenuItem.ItemCount, dbo.Table170_OrderDetail.ItemPrice, dbo.Table170_OrderDetail.TotalItemPrice, dbo.Table170_OrderDetail.Description, 
                         dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.OrderTax, dbo.Table150_ServicingType.ServicingName, 
                         dbo.Table160_OrderTitle.FiPeyk, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderDes, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS Name,dbo.Table160_OrderTitle.Numberrezerv
,   tmg.PrinterName, tmg.PrinterName2,dbo.Table170_OrderDetail.FiSobsid
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle INNER JOIN
                         dbo.Table140_MenuItem ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table140_MenuItem.MenuGroupCode AND 
                         dbo.Table170_OrderDetail.ItemCode = dbo.Table140_MenuItem.ItemCode LEFT OUTER JOIN
dbo.Table130_MenuGroup  AS tmg ON   dbo.Table140_MenuItem.MenuGroupCode = tmg.MenuGroupCode LEFT OUTER JOIN
                         dbo.Table150_ServicingType ON dbo.Table160_OrderTitle.ServicingCode = dbo.Table150_ServicingType.ServicingCode LEFT OUTER JOIN
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo ON dbo.Table160_OrderTitle.IdSharePerson = " + ConBase.Database + @".dbo.Table_045_PersonInfo.ColumnId
WHERE        (dbo.Table160_OrderTitle.IdTitle = " + dtPrint.Rows[i]["IdTitle"].ToString() + ")");
                    DataTable dtPrintEdit = clDoc.ReturnTable(conRest, "SELECT * FROM Table160_OrderTitle WHERE DoPrint=0 AND IsWindows=0" +
                       " AND EditPrint=0");
                    Boolean printerError = false; 
                    for (int i2 = 0; i2 < dtPrinter.Rows.Count; i2++)
                    {
                        
                        StiReport Report = new StiReport();
                        Report.Load("Sales Invoice 80mm_NonFi.mrt");
                        DataRow[] rows = dtDetails.Select("PrinterName=" +
                            dtPrinter.Rows[i2][0].ToString() + " OR PrinterName2=" + 
                            dtPrinter.Rows[i2][0].ToString());
                        DataTable dtPrinter3 = dtDetails.Clone();
                        foreach (DataRow row in rows) dtPrinter3.Rows.Add(row.ItemArray); 
                        if (dtPrinter3.Rows.Count > 0)
                        {
                            Report.RegData(dtPrinter3);
                            PrinterSettings settings1 = new PrinterSettings();
                            settings1.PrinterName = "";
                            DataTable dtPrinter2 = clDoc.ReturnTable(conRest,
                                "SELECT PrinterName FROM Table005_PrinterInfo WHERE Id=" + 
                                dtPrinter.Rows[i2][0]);
                            String PrinterName = dtPrinter2.Rows[0][0].ToString();
                            foreach (string printer in PrinterSettings.InstalledPrinters)
                            {
                                if (printer.ToString() == PrinterName)
                                    settings1.PrinterName = printer;
                            }
                            try
                            {
                                if (settings1.IsValid)
                                {
                                    Report.Print(false, 1, 99, 1, settings1);
                                    clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                          "UPDATE Table170_OrderDetail SET LastCount=ItemQty WHERE IdTitle=" + dtPrint.Rows[i]["IdTitle"] + ";" +
                                        "UPDATE Table160_OrderTitle SET DoPrint=1,MainPrint=1,MainPrintDate='" + DateTime.Now.ToString() + "' WHERE IdTitle=" + dtPrint.Rows[i]["IdTitle"]);

                                }
                                else
                                {
                                    printerError = true;
                                    lblPrinter.Text = "!!پرینتر( " + PrinterName + 
                                        " ) معتبر نمی باشد.!!";
                                }
                            }
                            catch (Exception e1)
                            {
                                MessageBox.Show(e1.ToString());
                            }
                        }
                        
                    }
                    if (!printerError) lblPrinter.Text = "";
                     }
                else
                {
//                    DataTable dtDetails = clDoc.ReturnTable(conRest, @"SELECT     tot.IdTitle, tot.OrderDate, tot.OrderDateTime, tot.OrderNo, 
//                      tot.SaleTypeCode, tot.ShakhsCode, tot.OrderDes, tot.SumPriceOrder, 
//                      tot.Discount1, tot.Discount2, tot.ServiceSum, tot.DiscountDes, 
//                      tot.NetSumPrice, tot.NetSumText, tot.OrderTax, tot.DepartmentCode, 
//                      tot.LastUser, tot.SeatTypeCode, tot.SeatId, tot.SeatName, 
//                      tot.LastTimeDoing, tot.SanadAutoNo, tot.ServicingCode, tod.MenuGroupCode,
//                       tod.ItemCode, tmi.ItemName, tod.ItemQty, tod.ItemUnit, 
//                      tod.ItemPrice, tod.TotalItemPrice, tci.CorpName, tci.CorpCode, 
//                      tci.CorpAdd, tci.CorpTel, tci.CorpFax, tot.EditPrint, 
//                      tot.MainPrint, tot.ServiceCount, tod.TypeEdit, tod.CountEdit, 
//                      tod.Id, tod.LastCount,tmg.PrinterName,tmg.PrinterName2,tmg.MenuGroupName,
//                      ABS(tod.LastCount-tod.ItemQty) as diff 
//FROM         dbo.Table160_OrderTitle AS tot INNER JOIN
//                      dbo.Table170_OrderDetail AS tod ON tot.IdTitle = tod.IdTitle INNER JOIN
//                      dbo.Table140_MenuItem AS tmi ON tod.ItemCode = tmi.ItemCode INNER JOIN
//                      dbo.Table130_MenuGroup AS tmg ON tmi.MenuGroupCode = tmg.MenuGroupCode CROSS JOIN
//                      dbo.Table000_CorpInfo AS tci
//                      WHERE tot.IdTitle=" + dtPrint.Rows[i]["IdTitle"].ToString());

                    DataTable dtDetails = clDoc.ReturnTable(conRest, @"SELECT        dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderNo, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column01 AS CodeShare, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column06 AS Address, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column07 AS Tell, 
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column19 AS Mobile, dbo.Table140_MenuItem.ItemName, dbo.Table170_OrderDetail.ItemQty, 
                         dbo.Table140_MenuItem.ItemCount, dbo.Table170_OrderDetail.ItemPrice, dbo.Table170_OrderDetail.TotalItemPrice, dbo.Table170_OrderDetail.Description, 
                         dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.OrderTax, dbo.Table150_ServicingType.ServicingName ,dbo.Table170_OrderDetail.FiSobsid,
                         dbo.Table160_OrderTitle.FiPeyk, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderDes, " + ConBase.Database + @".dbo.Table_045_PersonInfo.Column02 AS Name,dbo.Table160_OrderTitle.Numberrezerv
,   tmg.PrinterName, tmg.PrinterName2
FROM            dbo.Table160_OrderTitle INNER JOIN
                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle INNER JOIN
                         dbo.Table140_MenuItem ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table140_MenuItem.MenuGroupCode AND 
                         dbo.Table170_OrderDetail.ItemCode = dbo.Table140_MenuItem.ItemCode LEFT OUTER JOIN
 dbo.Table130_MenuGroup  AS tmg ON   dbo.Table140_MenuItem.MenuGroupCode = tmg.MenuGroupCode LEFT OUTER JOIN
                         dbo.Table150_ServicingType ON dbo.Table160_OrderTitle.ServicingCode = dbo.Table150_ServicingType.ServicingCode LEFT OUTER JOIN
                         " + ConBase.Database + @".dbo.Table_045_PersonInfo ON dbo.Table160_OrderTitle.IdSharePerson = " + ConBase.Database + @".dbo.Table_045_PersonInfo.ColumnId
WHERE        (dbo.Table160_OrderTitle.IdTitle = " + dtPrint.Rows[i]["IdTitle"].ToString() + ")");
                    DataTable dtPrintEdit = clDoc.ReturnTable(conRest, "SELECT * FROM Table160_OrderTitle WHERE DoPrint=0 AND IsWindows=0" +
                       " AND EditPrint=0");

                    DataTable dtPrinter = clDoc.ReturnTable(conRest, "Select * from (SELECT PrinterName FROM Table130_MenuGroup UNION SELECT PrinterName2 as PrinterName FROM Table130_MenuGroup) as t WHERE PrinterName is not null");
                    Boolean printerError = false; 
                    for (int i2 = 0; i2 < dtPrinter.Rows.Count; i2++)
                    {
                        StiReport Report = new StiReport();
                        Report.Load("Sales Invoice 80mm_NonFi.mrt");

                        DataRow[] rows = dtDetails.Select("PrinterName=" + dtPrinter.Rows[i2][0].ToString() + " OR PrinterName2=" + dtPrinter.Rows[i2][0].ToString());
                        DataTable dtPrinter3 = dtDetails.Clone();
                        foreach (DataRow row in rows) dtPrinter3.Rows.Add(row.ItemArray); 
                        if (dtPrinter3.Rows.Count > 0)
                        {
                            int diffGroup = Convert.ToInt16(dtPrinter3.Compute("Sum(diff)", "").ToString());
                            if (diffGroup > 0)
                            {
                                PrinterSettings settings1 = new PrinterSettings();
                                settings1.PrinterName = "";
                                DataTable dtPrinter2 = clDoc.ReturnTable(conRest, "SELECT PrinterName FROM Table005_PrinterInfo WHERE Id=" + dtPrinter.Rows[i2][0]);
                                String PrinterName = dtPrinter2.Rows[0][0].ToString();
                                foreach (string printer in PrinterSettings.InstalledPrinters)
                                {
                                    if (printer.ToString() == PrinterName)
                                        settings1.PrinterName = printer;
                                }
                                Report.RegData(dtPrinter3);
                                try
                                {
                                    if (settings1.IsValid)
                                    {
                                        Report.Print(false, 1, 99, 1, settings1);

                                        clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                                            "UPDATE Table170_OrderDetail SET LastCount=ItemQty WHERE IdTitle=" + dtPrint.Rows[i]["IdTitle"] + "; UPDATE Table160_OrderTitle SET DoPrint=1,EditPrint=1,EditPrintDate='" + DateTime.Now.ToString() + "' WHERE IdTitle=" + dtPrint.Rows[i]["IdTitle"]);
                                    }
                                    else
                                    {
                                        printerError = true;
                                        lblPrinter.Text = "!!پرینتر(" + PrinterName + ") معتبر نمی باشد.!!";
                                    }
                                }
                                catch (Exception e1)
                                {
                                    MessageBox.Show(e1.ToString());
                                }
                            }
                        }
                      
                    }
                          }
            }
            Thread.Sleep(500);
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            StartBckWorker(sender, e);
        }
        private void StartBckWorker(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();

        }

        private void SelectPrinterName()
        {

            DataTable dtPrint = clDoc.ReturnTable(conRest, "SELECT PrinterName FROM Table005_PrinterInfo");
            _Printer1Name = dtPrint.Rows[0]["PrinterName"].ToString();
            _Printer2Name = dtPrint.Rows[0]["PrinterName"].ToString();
        }

        private void btnMenuReportUser_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form10_SumOfSaleByUser"))
            {

                if (CheckScope(user, 23))
                {

                    Form10_SumOfSaleByUser frm10 =
                        new Form10_SumOfSaleByUser(user);
                    frm10.MdiParent = this;
                    frm10.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuPerson_Click(object sender, EventArgs e)
        {
            PACNT.Class_BasicOperation._UserName="";

            PACNT.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
            PACNT.Class_BasicOperation._FinYear = Class_BasicOperation._Year;
            PACNT.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;

            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;
          
            PACNT._1_BasicMenu.Form03_Persons frm = new PACNT._1_BasicMenu.Form03_Persons(true);
            frm.ShowDialog();

        }

        private void btnMenuUnit_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form05_Unit"))
            {

                if (CheckScope(user, 23))
                {

                    Form05_Unit frm5 =
                        new Form05_Unit();
                    frm5.MdiParent = this;
                    frm5.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuManageFactors_Click(object sender, EventArgs e)
        {

        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form07_Inventory"))
            {

                if (CheckScope(user, 28))
                {

                    Form07_Inventory frm16 =
                        new Form07_Inventory(user);
                    frm16.MdiParent = this;
                    frm16.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenuCloseDesk2_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form25_CloseCash2"))
            {
                if (CheckScope(user, 7))
                {
                    Form25_CloseCash2 frm23 = new Form25_CloseCash2(user);
                    frm23.MdiParent = this;
                    frm23.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);

                }
            }
        }

        private void btnMenuOrdersServices_Click(object sender, EventArgs e)
        {

            if (!CheckOpenForms("Form30_showOrdersTypeService"))
            {
                if (CheckScope(user, 9))
                {
                    Form30_showOrdersTypeService frm30 = new Form30_showOrdersTypeService(user,dptcd);
                    frm30.MdiParent = this;
                    frm30.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form30_showOrdersTypeService"))
            {
                if (CheckScope(user, 9))
                {
                    Form33_Marjoie frm33 = new Form33_Marjoie(user);
                    frm33.MdiParent = this;
                    frm33.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            }
        }

        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form30_EditOrder"))
            {

                if (CheckScope(user, 30))
                {

                    Form30_EditOrder frm30 =
                        new Form30_EditOrder(user, dptcd, expense);
                    frm30.MdiParent = this;
                    frm30.Show();
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
                }
            } 
            
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            Form01_Backup backup = new Form01_Backup();
            backup.Show();
        }

        private void btnUnit_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form05_Unit2"))
            {
                Form05_Unit2 form = new Form05_Unit2();
                form.MdiParent = this;
                form.Show();
            }
        }

        private void buttonItem2_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form03_Persons"))
            {
                Form03_Persons form = new Form03_Persons();
                form.MdiParent = this;
                form.Show();
            }
        }

        private void ribbonBar6_ItemClick(object sender, EventArgs e)
        {

        }

        private void buttonItem2_Click_1(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Frm_Report_Customer"))
            {
                Frm_Report_Customer form = new Frm_Report_Customer();
                form.MdiParent = this;
                form.Show();
            }
        }
        

    }
}
