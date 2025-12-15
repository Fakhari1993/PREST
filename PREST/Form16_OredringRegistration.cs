using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml;
using System.Runtime.InteropServices;
using System.Drawing.Printing;
using System.Management;
using DevComponents.DotNetBar;
using Stimulsoft.Report;

namespace RestaurantSystem
{
    public partial class Form16_OredringRegistration : Form
    {
        string user = null;
        int Dptcd = -1, MaxOrderNo = 0,expense;
        bool AddRecordByDoubleClick = false, Ready4Add = false;
        int CurrentItemCode = -1, CurrentQty = 0;
        bool _BackSpace = false;
        int oldSeatId=0 , newSeatId=0 ;
        int tax=0;
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
       
        DataTable dtOldOrderDetails=new DataTable();

        string PrintWithPriceType = "-1";
        string PrintNoPriceType = "-1";

        string _Printer1Name, _Printer2Name;

        Form17_SelectChangeSeat frm17;

        public Form16_OredringRegistration()
        {
            InitializeComponent();
        }

        public Form16_OredringRegistration(string _user,int _Dptcd,int _expense)
        {
            InitializeComponent();
            Dptcd = _Dptcd;
            user = _user;
            expense=_expense;
        }
        DataTable dt = new DataTable();
        string Count = "";
        bool flag = false, flagcount = false;
        string nocount = "";
        bool flagB = false;
        
        private void table160_OrderTitleBindingNavigatorSaveItem_Click( object sender, EventArgs e)
        {
            if (gridEX3.RowCount > 0)
            {
                try
                {
                    if (netSumPriceTextBox.Text == "0")
                        throw new Exception("ثبت سفارش با مبلغ 0 امکان پذیر نمی باشد.");
                    else
                    {
                       
                        SaveEvent();
                        if (sender == table160_OrderTitleBindingNavigatorSaveItem)
                        {
                            bt_Calculater_Click(sender, e);
                        }

                            ToastNotification.ToastBackColor = Color.Aquamarine;
                            ToastNotification.ToastForeColor = Color.Black;
                            ToastNotification.Show(this, "!!سفارش با موفقیت ذخیره شد!!", 3000, eToastPosition.MiddleCenter);
                } 
                }
                catch (Exception er)
                {
                    MessageBox.Show("خطا در محاسبه مجدد و ذخیره اطلاعات" + Environment.NewLine + er.Message);
                }
            }
        }

        private void SaveEvent()
        {
             
            CalPrices();
            //if (CheckInventory())
            //{


                SaveData();

                dtOldOrderDetails.Clear();
                dtOldOrderDetails = ClDoc.ReturnTable(ConRest, @"SELECT * FROM Table170_OrderDetail" +
                                                           " WHERE (IdTitle = " + (gridEX3.GetRow(0).Cells["IdTitle"].Value).ToString() + ")");
             

            //}
        }

        private void CalPrices()
        {
            gridEX3.UpdateData();

            //خالص فاکتور
            sumPriceOrderTextBox.Value = gridEX3.GetTotal(gridEX3.RootTable.Columns[12],
               Janus.Windows.GridEX.AggregateFunction.Sum).ToString();


            //تخفیف درصدی
            if (rdbPercent.Checked && Convert.ToDouble(discountPersentTextBox.Value)>0)
            discount1TextBox.Text = (Convert.ToInt32(sumPriceOrderTextBox.Value) * Convert.ToInt32(discountPersentTextBox.Value) / 100).ToString();

            //مالیات
            orderTaxTextBox.Text = (((Convert.ToInt64(sumPriceOrderTextBox.Value) * tax)) / 100).ToString();

            //حق سرویس
            if(multiColumnCombo1.Text.Trim()!="")
            serviceSumTextBox.Text = Math.Round(
                   (Convert.ToDouble(sumPriceOrderTextBox.Value) *
                   Convert.ToInt16(serviceRateLabel1.Text) / 100), 0).ToString();

            //مبلغ نهایی
            netSumPriceTextBox.Value = Convert.ToInt64(sumPriceOrderTextBox.Value) +
                 Convert.ToInt64(serviceSumTextBox.Value) -
                 Convert.ToInt64(discount1TextBox.Value) +
                 Convert.ToInt64(orderTaxTextBox.Value)+Convert.ToInt64(txt_Fi_Pey.Value);

            netSumTextTextBox.Text = FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));



        }
        private bool CheckInventory()
        {
            gridEX3.UpdateData();

            DataTable dtInventory = ClDoc.ReturnTable(ConRest, 
            @"SELECT     dbo.Table170_OrderDetail.ItemCode, SUM(dbo.Table170_OrderDetail.ItemQty) AS SaleCount, dbo.Table141_Inventory.ItemCount, 
            dbo.Table140_MenuItem.ItemName   FROM         dbo.Table170_OrderDetail INNER JOIN
            dbo.Table141_Inventory ON dbo.Table170_OrderDetail.ItemCode = dbo.Table141_Inventory.MenuItem INNER JOIN
            dbo.Table160_OrderTitle ON dbo.Table170_OrderDetail.IdTitle = dbo.Table160_OrderTitle.IdTitle INNER JOIN
            dbo.Table140_MenuItem ON dbo.Table141_Inventory.MenuItem = dbo.Table140_MenuItem.ItemCode
            WHERE     (dbo.Table170_OrderDetail.ItemCode IN
            (SELECT     MenuItem  FROM       dbo.Table141_Inventory AS Table141_Inventory_1)) AND (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.IsCancel = 0)
            AND dbo.Table170_OrderDetail.IdTitle!="+idTitleTextBox.Text+@"
            GROUP BY dbo.Table170_OrderDetail.ItemCode, dbo.Table141_Inventory.ItemCount, dbo.Table140_MenuItem.ItemName");
            Boolean isOk = true;
            string error = "";
            foreach (Janus.Windows.GridEX.GridEXRow item in gridEX3.GetRows())
            {
                for (int i = 0; i < dtInventory.Rows.Count; i++)
                {
                    if (dtInventory.Rows[i]["ItemCode"].ToString() == item.Cells["ItemCode"].Value.ToString())
                    {
                        int ItemQty = Convert.ToInt16(item.Cells["ItemQty"].Value.ToString());
                        int SaleCount = Convert.ToInt16(dtInventory.Rows[i]["SaleCount"].ToString()) + ItemQty;
                        int ItemCount = Convert.ToInt16(dtInventory.Rows[i]["ItemCount"].ToString());
                        if (SaleCount > ItemCount)
                        {
                            error += "موجودی " + dtInventory.Rows[i]["ItemName"].ToString() + " را بررسی کنید!" + Environment.NewLine;
                            isOk = false;
                            break;
                        }
                    }
                }
            }
            if(isOk==false)
                throw new Exception(error);
            return isOk;
        }

        private void Form16_OredringRegistration_Load(object sender, EventArgs e)
        {
            
            Form17_SelectChangeSeat._NewSeatId = null;
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));

            DataTable dt = ClDoc.ReturnTable(ConRest, "SELECT ServiceRate FROM Table150_ServicingType WHERE ServicingCode=-1");
            tax = Convert.ToInt16( dt.Rows[0]["ServiceRate"].ToString());
            mlt_CodeSharePerson.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01 from Table_045_PersonInfo");
            mlt_peyk.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01,COlumn02 from Table_045_PersonInfo where Column147=1");
       
            //this.WindowState = FormWindowState.Maximized;

            FarsiLibrary.Win.Controls.FAMonthView faMonthView1 =
                new FarsiLibrary.Win.Controls.FAMonthView();
            faMonthView1.DefaultCalendar = faMonthView1.PersianCalendar;
            faMonthView1.DefaultCulture = faMonthView1.PersianCulture;

            //faDatePickerStrip1.FADatePicker.SelectedDateTime =
            //    FarsiLibrary.Utils.PersianDate.Now;

            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                FarsiLibrary.Utils.PersianDate.Now;
            faDatePickerStrip2.FADatePicker.Visible = false;
            
            try
            {
                this.table130_MenuGroupTableAdapter.FillByDprtmnt(
                    this.dataSet11_RestaurantSystem.Table130_MenuGroup,
                    Convert.ToInt16(Dptcd));

                this.view110_AllMenuItemTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.View110_AllMenuItem);

                gridEX3.DropDowns[0].SetDataBinding(dataSet11_RestaurantSystem,
                    "View110_AllMenuItem");
                gridEX3.DropDowns[1].SetDataBinding(dataSet11_RestaurantSystem,
                    "View110_AllMenuItem");

                this.table150_ServicingTypeTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table150_ServicingType,
                    Convert.ToInt16(Dptcd));

                this.table240_AshkhasAccountTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table240_AshkhasAccount);

                this.table005_PrinterInfoTableAdapter.FillByDprtmnt(
                    this.dataSet11_RestaurantSystem.Table005_PrinterInfo,
                    Convert.ToByte(Dptcd));

                SelectPrinterName();

                this.table005_DepartmentConfigTableAdapter.FillByDprtmntCd(
                    this.dataSet12_RestaurantReports.Table005_DepartmentConfig,
                    Convert.ToInt16(Dptcd));

                for (int i = 0; i < table005_DepartmentConfigBindingSource.Count; i++)
                {
                    table005_DepartmentConfigBindingSource.Position = i;

                    if (processCodeTextBox.Text == "1")
                        PrintWithPriceType = valueCodeTextBox.Text;
                    if (processCodeTextBox.Text == "2")
                        PrintNoPriceType = valueCodeTextBox.Text;
                }

                this.table140_MenuItemTableAdapter.FillByActive(
                     this.dataSet11_RestaurantSystem.Table140_MenuItem);
            }
            catch (Exception er)
            {
            }
        }

        private void OrderBinding()
        {
            try
            {
                //this.table160_OrderTitleTableAdapter.FillByDateDept(
                //    this.dataSet11_RestaurantSystem.Table160_OrderTitle,
                //    faDatePickerStrip1.FADatePicker.Text, Convert.ToInt16(Dptcd));

                Ready4Add = true;
            }
            catch (Exception er)
            {
            }
        }


        private void AddNewOrder()
        {
            
            //if (faDatePickerStrip1.FADatePicker.Text.Count() != 10)
            //{
            //    MessageBox.Show("تاریخ سفارش نام معتبر است");
            //}
            //else
            //{
                //if (!Ready4Add)
                //{
                //    //binding 160,170
                //    OrderBinding();
                //}
                //dtOldOrderDetails.Clear();
                //MaxOrderNoInDate();

                table160_OrderTitleBindingSource.AddNew();
                txt_Date.Text =
                FarsiLibrary.Utils.PersianDate.Now.ToString("YYYY/MM/DD");
                txt_Time.Text = DateTime.Now.ToShortTimeString();
               chk_Peyk.Checked = false;
                //orderNoTextBox.Text = (MaxOrderNo + 1).ToString();
                //seatTypeCodeTextBox.Text = frm17.NewSeatTypeId;
                //seatIdTextBox.Text = frm17.NewSeatId;
                //seatNameTextBox.Text = frm17.NewSeatName;
                //departmentCodeTextBox.Text = Dptcd.ToString();
                //lastUserTextBox.Text = user;
                //lastTimeDoingTextBox.Text = DateTime.Now.ToString();
                ////ServiceCountTextBoxtoolStrip.Text = "1";
                //discountPersentTextBox.Text = "0";
                //gridEX3.Enabled = true;
               mlt_CodeSharePerson.Focus();
               txt_Addres.Text = "";
               txt_Mobile.Text = "";
               txt_Tell.Text = "";
               txt_NamePersone.Text = "";

                string a = ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["SeatTypeCode"].ToString();
                string av = ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["SeatId"].ToString();
                //table160_OrderTitleBindingSource.EndEdit();

            //}
    }
        
        private void SaveData()
        {
            if (Convert.ToBoolean(((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["StausPay"]) == false)
            {
                if (gridEX3.RowCount > 0)
                {
                    //if (ServiceCountTextBoxtoolStrip.Text != null)
                    //{
                        lastUser.Text = user;
                        if (((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["OrderNo"].ToString().StartsWith("-"))
                        {
                            txt_NumOrder.Text = ClDoc.MaxNumber(Properties.Settings.Default.FunComplexDBConnectionString, "Table160_OrderTitle", "OrderNo").ToString();
                        }
                        //ServiceCount.Text = ServiceCountTextBoxtoolStrip.Text;
                        this.table160_OrderTitleBindingSource.EndEdit();
                        this.table160_OrderTitleTableAdapter.Update(dataSet11_RestaurantSystem.Table160_OrderTitle);
                        
                        if (dtOldOrderDetails.Rows.Count > 0)
                        {
                           
                            foreach (Janus.Windows.GridEX.GridEXRow item in gridEX3.GetRows())
                            {
                                Boolean isHas = false, isEdit = false;
                                int IdTitle = 0, ItemCode = 0;
                                int CountEdit = 0, TypeEdit = 0;
                                for (int i = 0; i < dtOldOrderDetails.Rows.Count; i++)
                                {
                                    if (dtOldOrderDetails.Rows[i]["ItemCode"].ToString() == item.Cells["ItemCode"].Value.ToString())
                                    {
                                        if (dtOldOrderDetails.Rows[i]["LastCount"].ToString() != item.Cells["ItemQty"].Value.ToString())
                                        {
                                            isEdit = true;
                                            if ((item.Cells["ItemQty"].Value.ToString()) == "0")
                                            {
                                                TypeEdit = -1;
                                                CountEdit = Convert.ToInt16(dtOldOrderDetails.Rows[i]["LastCount"].ToString()) * -1;
                                            }
                                            else
                                            {
                                                if (Convert.ToInt16(dtOldOrderDetails.Rows[i]["TypeEdit"].ToString()) > -1)
                                                    TypeEdit = Convert.ToInt16(dtOldOrderDetails.Rows[i]["TypeEdit"].ToString()) + 1;
                                                else
                                                    TypeEdit = 1;
                                                CountEdit = Convert.ToInt16((item.Cells["ItemQty"].Value.ToString())) -
                                                    Convert.ToInt16(dtOldOrderDetails.Rows[i]["LastCount"].ToString());
                                            }
                                            IdTitle = Convert.ToInt32(item.Cells["IdTitle"].Value.ToString());
                                            ItemCode = Convert.ToInt16(item.Cells["ItemCode"].Value.ToString());

                                            item.BeginEdit();
                                            item.Cells["TypeEdit"].Value = TypeEdit;
                                            item.Cells["CountEdit"].Value = CountEdit;
                                            item.EndEdit();
                                        }
                                        
                                        isHas = true;
                                        break;
                                    }
                                }
                                if (isHas == false)
                                {
                                    item.BeginEdit();
                                    item.Cells["TypeEdit"].Value = 1;
                                    item.Cells["CountEdit"].Value = Convert.ToInt16(item.Cells["ItemQty"].Value.ToString());
                                    item.EndEdit();
                                }
                            }

                        }
                        if (Form17_SelectChangeSeat._NewSeatId != null)
                        {

                            SqlDataAdapter sda = new SqlDataAdapter(@"update Table120_SeatInfo set seatActive=1,seatPay=0 where seatno =" + Form17_SelectChangeSeat._NewSeatId, Properties.Settings.Default.FunComplexDBConnectionString);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                        }
                        if (oldSeatId != newSeatId && oldSeatId > 0)
                            ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                                "UPDATE Table120_SeatInfo SET seatActive=0,seatPay=0 WHERE seatno =" + oldSeatId);
                        //if (mlt_peyk.Text!="")
                        //{
                        //    ClDoc.RunSqlCommand(ConBase.ConnectionString, @"Update Table_045_PersonInfo set Column147=1 where Columnid="+mlt_CodeSharePerson.Value+"");
                        //}
                        this.Validate();
                        String s = idTitleTextBox.Text;
                        this.table170_OrderDetailBindingSource.EndEdit();
                        this.table170_OrderDetailTableAdapter.Update(dataSet11_RestaurantSystem.Table170_OrderDetail);

                    //}
                    //else
                    //    throw new Exception("تعداد سرویس را وارد کنید");
                }
                else
                    throw new Exception("امکان ذخیره سفارش وجود ندارد.");
            }
            else
                throw new Exception("امکان ذخیره سفارش وجود ندارد.");
        }

        private void MaxOrderNoInDate()
        {
            MaxOrderNo = 0;
            for (int i = 0; i < table160_OrderTitleBindingSource.Count; i++)
            {
                table160_OrderTitleBindingSource.Position = i;
                if (orderNoTextBox.Text != "")
                    if (MaxOrderNo < Convert.ToInt32(orderNoTextBox.Text))
                        MaxOrderNo = Convert.ToInt32(orderNoTextBox.Text);
            }
        }

        private void gridEX3_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            //if (e.Column.Key == "Column02")
            if (gridEX3.Col == 3)
            {
                gridEX3.SetValue(4, gridEX3.GetValue(3));
                gridEX3.SetValue(2, gridEX3.DropDowns[0].GetValue(0));
                gridEX3.SetValue(6, gridEX3.DropDowns[0].GetValue(4));
                //gridEX3.SetValue(7, gridEX3.DropDowns[0].GetValue(5));
                gridEX3.SetValue(5, 1);
            }

            //if (gridEX3.GetValue(5).ToString() != "")
            //{
            //    gridEX3.SetValue(8,
            //        Convert.ToInt64(gridEX3.GetValue(7)) *
            //        Convert.ToInt32(gridEX3.GetValue(5)));
            //}
        }

        private void gridEX2_RowDoubleClick( object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            if (mlt_CodeSharePerson.Text=="" )
            {
                MessageBox.Show("کد اشتراک را وارد نکرده اید");
                return;
            }

            table160_OrderTitleBindingSource.EndEdit();
            gridEX3.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
            gridEX3.MoveToNewRecord();

            AddRecordByDoubleClick = true;
            int ExistRow=-1;

            if (gridEX3.Enabled)
            {
                for(int i=0;i<gridEX3.RowCount;i++)
                {
                    gridEX3.Row = i;
                    
                    if (gridEX2.GetValue(1).Equals(
                        gridEX3.GetValue(3)))
                        ExistRow = i;
                }

                gridEX3.Row = ExistRow;

                if (ExistRow < 0)
                {
                    gridEX3.SetValue(3, gridEX2.GetValue(1).ToString());
                    gridEX3.SetValue(4, gridEX2.GetValue(1).ToString());
                    gridEX3.SetValue(2, gridEX2.GetValue(0).ToString());
                    gridEX3.SetValue(6, gridEX2.GetValue(3).ToString());
                    gridEX3.SetValue(7, gridEX2.GetValue(4).ToString());
                    gridEX3.SetValue(5, 1);
                }
                else
                {
                    gridEX3.SetValue(5,
                        (Convert.ToInt32(gridEX3.GetValue(5)) + 1).ToString());
                }
                string sobsid = ClDoc.ExScalar2(ConRest.ConnectionString, @"select StatusSobsid from Table140_MenuItem where ItemCode=" + gridEX2.GetValue("ItemCode") + "");
              
                if (sobsid=="True" || sobsid=="")
                {
                    gridEX3.SetValue("StatuseSobsid",true);
                    //gridEX3.SetValue(14, 0);
                   
                }
                gridEX3.SetValue(12,
                Convert.ToInt64(gridEX3.GetValue(7)) *
                Convert.ToInt32(gridEX3.GetValue(5)));
                gridEX3.SetValue("OrderDate",  faDatePickerStrip2.FADatePicker.Text);
                gridEX3.UpdateData();
                gridEX3.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.False;
                AddRecordByDoubleClick = false;

            }
            netSumTextTextBox.Text = FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));
            
        }

        private void gridEX3_RecordAdded(object sender, EventArgs e)
        {
            if (!AddRecordByDoubleClick)
            {
                for (int i = 0; i < gridEX3.RowCount - 1; i++)
                {
                    gridEX3.Row = i;
                    CurrentItemCode = Convert.ToInt32(gridEX3.GetValue(3));
                    CurrentQty = Convert.ToInt32(gridEX3.GetValue(5));

                    for (int j = i + 1; j < gridEX3.RowCount; j++)
                    {
                        gridEX3.Row = j;
                        if (Convert.ToInt32(gridEX3.GetValue(3)) == CurrentItemCode)
                        {
                            CurrentQty += Convert.ToInt32(gridEX3.GetValue(5));
                            table170_OrderDetailBindingSource.RemoveCurrent();
                        }
                    }

                    gridEX3.Row = i;
                    gridEX3.SetValue(5, CurrentQty);
                    gridEX3.SetValue(12,
                    Convert.ToInt64(gridEX3.GetValue(7)) *
                    Convert.ToInt32(gridEX3.GetValue(5)));
                }
            }

            table170_OrderDetailBindingSource.EndEdit();
            sumPriceOrderTextBox.Value = gridEX3.GetTotal(gridEX3.RootTable.Columns[12],
                Janus.Windows.GridEX.AggregateFunction.Sum).ToString();
           // ServiceCountTextBoxtoolStrip.Text=
            gridEX3.MoveToNewRecord();
        }

        private void gridEX3_CellUpdated( object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {

//                table170_OrderDetailBindingSource.EndEdit();
//                DataTable dt = ClDoc.ReturnTable(ConRest, @"SELECT        dbo.Table_141_HeaderInventory.date, dbo.Table141_Inventory.MenuItem, dbo.Table141_Inventory.ItemCount
//FROM            dbo.Table_141_HeaderInventory INNER JOIN
//                         dbo.Table141_Inventory ON dbo.Table_141_HeaderInventory.ColumnId = dbo.Table141_Inventory.fk
//WHERE         (dbo.Table141_Inventory.MenuItem = " + gridEX3.GetValue("ItemCode") + ")");

//                string SumQuty = ClDoc.ExScalar2(ConRest.ConnectionString, @"    select isnull((   SELECT        SUM(dbo.Table170_OrderDetail.ItemQty) AS Sum
//FROM            dbo.Table160_OrderTitle INNER JOIN
//                         dbo.Table170_OrderDetail ON dbo.Table160_OrderTitle.IdTitle = dbo.Table170_OrderDetail.IdTitle
//GROUP BY dbo.Table170_OrderDetail.MenuGroupCode, dbo.Table170_OrderDetail.ItemCode, dbo.Table160_OrderTitle.OrderDate
//HAVING     dbo.Table160_OrderTitle.OrderDate='" + txt_Date.Text + "' AND    (dbo.Table170_OrderDetail.MenuGroupCode = " + gridEX3.GetValue("MenuGroupCode") + ") AND (dbo.Table170_OrderDetail.ItemCode = " + gridEX3.GetValue("ItemCode") + ")),0)");

//                if (e.Column.Key == "ItemQty")
//                {
//                    string Item = ClDoc.ExScalar2(ConRest.ConnectionString, @"select PublicData from Table130_MenuGroup where MenuGroupCode=" + gridEX3.GetValue("MenuGroupCode") + "");
                
//                    if (Item == "True")
//                    {

//                        if (dt.Rows.Count > 0)
//                        {


//                            if (dt.Rows[0][0].ToString() == txt_Date.Text)
//                            {
//                                int sum = Convert.ToInt32(SumQuty) + Convert.ToInt32(gridEX3.GetValue("ItemQty"));

//                                if (sum <= Convert.ToInt16(dt.Rows[0][2]))
//                                {
//                                    sumPriceOrderTextBox.Value = gridEX3.GetTotal(gridEX3.RootTable.Columns[8],
//                                                       Janus.Windows.GridEX.AggregateFunction.Sum).ToString();
//                                }
//                                else
//                                {
//                                    MessageBox.Show("تعداد کالا بیش از حد مجاز است امکان سفارش را ندارید");
//                                }
//                            }
//                            else
//                            {
//                                MessageBox.Show("تاریخ منو وارد شده این سفارش با تاریخ منو روز مغایرت دارد");
//                            }
//                        }
//                        else
//                        {
//                            MessageBox.Show("این منو وارد شده در منو روز موجود نمی باشد");
//                        }
//                    }
//                }
                bt_Calculater_Click(sender, e);
                //sumPriceOrderTextBox.Value = gridEX3.GetTotal(gridEX3.RootTable.Columns[12],
                //                                   Janus.Windows.GridEX.AggregateFunction.Sum).ToString();

            }
            catch (Exception er)
            {
                if (er.TargetSite.MetadataToken == 100664592)
                    MessageBox.Show("لطفا از صحت فيلدهای ورودی مطمئن شويد");
            }
        }

        private void gridEX3_RecordUpdated(object sender, EventArgs e)
        {
            try
            {
                table170_OrderDetailBindingSource.EndEdit();

              sumPriceOrderTextBox.Value = gridEX3.GetTotal(gridEX3.RootTable.Columns[12],
             Janus.Windows.GridEX.AggregateFunction.Sum).ToString();

            }
            catch (Exception er)
            {
                if (er.TargetSite.MetadataToken == 100664592)
                    MessageBox.Show("لطفا از صحت فيلدهای ورودی مطمئن شويد");
            }
        }

        private void multiColumnCombo1_ValueChanged(object sender, EventArgs e)
        {
            servicingCodeTextBox.Text = multiColumnCombo1.Value.ToString();
        }

        
        private void serviceRateLabel1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                serviceSumTextBox.Text = Math.Round(
                    (Convert.ToDouble(sumPriceOrderTextBox.Value) *
                    Convert.ToInt16(serviceRateLabel1.Text) / 100), 0).ToString();
            }
            catch { }
        }

        private void discount1TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void sumPriceOrderTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                serviceSumTextBox.Text = Math.Round(
                    (Convert.ToDouble(sumPriceOrderTextBox.Value) *
                    Convert.ToInt16(serviceRateLabel1.Text) / 100), 0).ToString();

                orderTaxTextBox.Text = (((Convert.ToInt64(sumPriceOrderTextBox.Value) * tax)) / 100).ToString();
              

                netSumPriceTextBox.Value = (
                    Convert.ToInt64(sumPriceOrderTextBox.Value) +
                    Convert.ToInt32(serviceSumTextBox.Value) -
                    Convert.ToInt32(discount1TextBox.Value) +
                    Convert.ToInt32(orderTaxTextBox.Value)+Convert.ToInt64(txt_Fi_Pey.Value)
                    ).ToString();

                netSumTextTextBox.Text = FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));


            }
            catch { }
        }

        private void netSumPriceTextBox_TextChanged(object sender, EventArgs e)
        {
            netSumTextTextBox.Text =
                FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));
            
        }

       
        SqlConnection consql = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString.ToString());
        
        private void SearchOrderBySeat()
        {
            dataSet11_RestaurantSystem.EnforceConstraints = false;
             table160_OrderTitleTableAdapter.FillBySeatId(dataSet11_RestaurantSystem.Table160_OrderTitle
                 ,Convert.ToInt16(frm17.NewSeatId));
             if (table160_OrderTitleBindingSource.Count == 0)
             {
                 AddNewOrder();
             }
             else
             {
                 table160_OrderTitleBindingSource.Position = dataSet11_RestaurantSystem.Table160_OrderTitle.Count-1;
                 String s = idTitleTextBox.Text;
                 ///fill order title
                 this.table170_OrderDetailTableAdapter.FillByIdTitle(
                            this.dataSet11_RestaurantSystem.Table170_OrderDetail,
                            Convert.ToInt32(idTitleTextBox.Text));
                 //this.dataSet11_RestaurantSystem.EnforceConstraints = true;
                 gridEX3.Enabled = true;
                 lastTimeDoingTextBox.Text = DateTime.Now.ToString();
                 Ready4Add = true;
                 DataTable dtServiceCount = ClDoc.ReturnTable(ConRest, "SELECT ServiceCount FROM Table160_OrderTitle WHERE IdTitle=" + idTitleTextBox.Text);
                 //ServiceCountTextBoxtoolStrip.Text = dtServiceCount.Rows[0][0].ToString();
                 netSumTextTextBox.Text =FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));
             }

            
            

           
        }
        object sender; EventArgs e;
        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            //if (faDatePickerStrip1.FADatePicker.Text.Count() == 10)
            //{
                //frm17 = new Form17_SelectChangeSeat(Dptcd);
                //frm17.ShowDialog();

                //if (frm17.SeatFill) // search a order
                //{
                //    SearchOrderBySeat();
                //    dtOldOrderDetails = ClDoc.ReturnTable(ConRest, @"SELECT * FROM Table170_OrderDetail" +
                //                                                    " WHERE (IdTitle = " + idTitleTextBox.Text + ")");
                //    discountPersentTextBox.Text = "0";

                //}
                //else
                    AddNewOrder();
                try
                {
                    newSeatId = Convert.ToInt16(seatIdTextBox.Text);
                    oldSeatId = Convert.ToInt16(seatIdTextBox.Text);
                }
                catch(FormatException e2)
                {
                }
            //}
            //else
            //    MessageBox.Show("تاریخ سفارش نام معتبر است");
        }

        private void orderNoTextBox_TextChanged(object sender, EventArgs e)
        {
            ////OrderNoTextBoxToolStrip.Text =
            //    orderNoTextBox.Text;
            //SeatNameTextBoxToolStrip.Text = frm17.NewSeatName;
        }

        private void bt_PricePrint_Click(object sender, EventArgs e)
        {
            if (gridEX3.RowCount > 0)
            {
                //table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
                PrinterSettings settings = new PrinterSettings();
                
                if (idTitleTextBox.Text != "")
                {
                    table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);

                    SqlDataAdapter sda = new SqlDataAdapter(@"SELECT CorpAdd, CorpCode, CorpFax, CorpLogo,
CorpName, CorpTel, CountEdit, DepartmentCode, Discount1, Discount2, DiscountDes, 
EditPrint, Id, IdTitle, ItemCode, ItemName, ItemPrice, ItemQty, ItemUnit,
LastCount, LastTimeDoing, LastUser, MainPrint, MenuGroupCode, MenuGroupName, 
NetSumPrice, NetSumText, OrderDate, OrderDateTime, OrderDes, OrderNo, OrderTax,
SaleTypeCode, SanadAutoNo, SeatId, SeatName, SeatType, SeatTypeCode, ServiceCount,
ServiceSum, ServicingCode, ShakhsCode, SumPriceOrder, TotalItemPrice, 
TypeEdit,Count FROM View120_AllOrderInfo WHERE (IdTitle = " + idTitleTextBox.Text + ") AND ItemQty>0 ORDER BY MenuGroupCode",
                        new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString));

                    DataTable dtorder = new DataTable();
                    sda.Fill(dtorder);

                    StiReport Report = new StiReport();
                    Report.Load("CrystalReport11_OrderFishByPrice.mrt");


                    Report.RegData(dtorder);
                    Report.Print(false, 1, 99, 1, settings);
                    
                    ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                        "UPDATE Table160_OrderTitle SET MainPrint=1 WHERE IdTitle=" + idTitleTextBox.Text);
                }
            }
            else
                throw new Exception("امکان چاپ  سفارش وجود ندارد.");
        }

        private void bt_3_Click(object sender, EventArgs e)
        {
            if (idTitleTextBox.Text != "")
            {
                if (gridEX3.RowCount > 0)
                {
                    table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
                    DataTable dtDetails = ClDoc.ReturnTable(ConRest, @"SELECT     tot.IdTitle, tot.OrderDate, tot.OrderDateTime, tot.OrderNo, 
                      tot.SaleTypeCode, tot.ShakhsCode, tot.OrderDes, tot.SumPriceOrder, 
                      tot.Discount1, tot.Discount2, tot.ServiceSum, tot.DiscountDes, 
                      tot.NetSumPrice, tot.NetSumText, tot.OrderTax, tot.DepartmentCode, 
                      tot.LastUser, tot.SeatTypeCode, tot.SeatId, tot.SeatName, 
                      tot.LastTimeDoing, tot.SanadAutoNo, tot.ServicingCode, tod.MenuGroupCode,
                       tod.ItemCode, tmi.ItemName, tod.ItemQty, tod.ItemUnit, 
                      tod.ItemPrice, tod.TotalItemPrice, tci.CorpName, tci.CorpCode, 
                      tci.CorpAdd, tci.CorpTel, tci.CorpFax, tot.EditPrint, 
                      tot.MainPrint, tot.ServiceCount, tod.TypeEdit, tod.CountEdit, 
                      tod.Id, tod.LastCount,tmg.PrinterName,tmg.PrinterName2,tmg.MenuGroupName,
                      ABS(tod.LastCount-tod.ItemQty) as diff, tot.Count
FROM         dbo.Table160_OrderTitle AS tot INNER JOIN
                      dbo.Table170_OrderDetail AS tod ON tot.IdTitle = tod.IdTitle INNER JOIN
                      dbo.Table140_MenuItem AS tmi ON tod.ItemCode = tmi.ItemCode INNER JOIN
                      dbo.Table130_MenuGroup AS tmg ON tmi.MenuGroupCode = tmg.MenuGroupCode CROSS JOIN
                      dbo.Table000_CorpInfo AS tci
                      WHERE tot.IdTitle=" + idTitleTextBox.Text);
                    
                    DataTable dtPrinter = ClDoc.ReturnTable(ConRest, " Select * from (SELECT PrinterName FROM Table130_MenuGroup UNION SELECT PrinterName2 as PrinterName FROM Table130_MenuGroup) as t WHERE PrinterName is not null");
                    for (int i = 0; i < dtPrinter.Rows.Count; i++)
                    {

                        
                        StiReport Report = new StiReport();
                        Report.Load("OrderFishNoPrice.mrt");
                        
                        DataRow[] rows = dtDetails.Select("PrinterName="+dtPrinter.Rows[i][0].ToString()+" OR PrinterName2="+dtPrinter.Rows[i][0].ToString());
                        DataTable dtPrint = dtDetails.Clone();
                        foreach (DataRow row in rows) dtPrint.Rows.Add(row.ItemArray); 

                        if (dtPrint.Rows.Count > 0 )
                        {
                            int diffGroup = Convert.ToInt16(dtPrint.Compute("Sum(diff)", "").ToString());
                            if ( diffGroup > 0)
                            {
                                PrinterSettings settings1 = new PrinterSettings();
                                settings1.PrinterName = "";
                                DataTable dtPrinter2 = ClDoc.ReturnTable(ConRest, "SELECT PrinterName FROM Table005_PrinterInfo WHERE Id=" + dtPrinter.Rows[i][0]);
                                String PrinterName = dtPrinter2.Rows[0][0].ToString();
                              
                                foreach (string printer in PrinterSettings.InstalledPrinters)
                                {
                                    if (printer.ToString() == PrinterName)
                                        settings1.PrinterName = printer;
                                }
                                try
                                {

                                //    settings1.PrinterName = PrinterName;
                                    Report.RegData(dtPrint);
                                    Report.Print(false, 1, 99, 1, settings1);
                                }
                                catch (COMException e1)
                                {
                                    MessageBox.Show("پرینتر " + settings1.PrinterName + "معتبر نمی باشد");
                                }
                            }
                        }

                    }
                    ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                                "UPDATE Table170_OrderDetail SET LastCount=ItemQty WHERE IdTitle=" + idTitleTextBox.Text);
                    ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                        "UPDATE Table160_OrderTitle SET MainPrint=1 WHERE IdTitle=" + idTitleTextBox.Text);
                    SearchOrderBySeat();

                }
                else
                { throw new Exception("امکان چاپ  سفارش وجود ندارد."); }
            }

        }

        private void Form16_OredringRegistration_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            //SaveData();
        }

        private void SelectPrinterName()
        {

            table005_PrinterInfoTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table005_PrinterInfo);
            table005_PrinterInfoBindingSource.Position = 0;
            _Printer1Name = printerNameTextBox.Text;
            table005_PrinterInfoBindingSource.Position = 1;
            _Printer2Name = printerNameTextBox.Text;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                this.table160_OrderTitleTableAdapter.FillByOrderNo(dataSet11_RestaurantSystem.Table160_OrderTitle, int.Parse(txt_NumOrder.Text));
                MessageBox.Show("اطلاعات به روز شد");
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        private void bt_2_Click(object sender, EventArgs e)
        {
            PrinterSettings settings = new PrinterSettings();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (printer.ToString() == @_Printer2Name)
                    settings.PrinterName = printer;

            }
            if (idTitleTextBox.Text != "")
            {
                SaveData();
                this.view120_AllOrderInfoTableAdapter.FillByIdTitle(
                    this.dataSet11_RestaurantSystem.View120_AllOrderInfo,
                    Convert.ToInt32(idTitleTextBox.Text));
            }
        }

        private void discount1TextBox_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                
                Class_BasicOperation.isEnter(e.KeyChar);
            }
        }

        private void Form16_OredringRegistration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
            }
            if (e.Control && e.KeyCode == Keys.O)
            {
                btnOrderPay_Click(sender, e);
            }
            //if (e.Control && e.KeyCode == Keys.C)
            //{
            //    btnChangeSeat_Click(sender, e);
            //}
            if (e.Control && e.KeyCode == Keys.N)
            {
                bindingNavigatorAddNewItem_Click(sender, e);
            }
            //if (e.Control && e.KeyCode == Keys.F)
            //{
            //    faDatePickerStrip1.Focus();
            //}
            if (e.KeyCode== Keys.Delete)
            {

                if (gridEX3.CurrentRow.RowIndex != -1)
                {
                    gridEX3.SetValue("TypeEdit", -1);
                    gridEX3.SetValue("ItemQty", 0);
                    gridEX3.SetValue("CountEdit", 0);
                    gridEX3.SetValue("ItemPrice", 0);
                    
                    gridEX3.SetValue("TotalItemPrice", 0);
                }
            }
        }

        private void btnOrderPay_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridEX3.RowCount > 0)
                {
                    if (Form11_RestaurantMainForm.CheckScope(user, 17))
                    {
                        //if (Ready4Add)
                        //{
                            //SaveEvent();
                        bt_Calculater_Click(sender, e);
                            DataTable dtOrder = ClDoc.ReturnTable(ConRest, "SELECT StausPay FROM Table160_OrderTitle WHERE IdTitle=" + idTitleTextBox.Text);
                            //if (Convert.ToBoolean(dtOrder.Rows[0]["StausPay"]) == true)
                            //{
                            //    if (DialogResult.Yes == MessageBox.Show("این سفارش تسویه شده است .آیا مایل به تخلیه هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                            //    {
                            //        ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                            //            "UPDATE Table120_SeatInfo SET SeatActive=0,seatPay=0 WHERE SeatNo=" + seatIdTextBox.Text);
                            //        frm17 = new Form17_SelectChangeSeat(Dptcd);
                            //        frm17.ShowDialog();

                            //        if (!frm17.SeatFill)
                            //        {
                            //            AddNewOrder();
                            //        }
                            //        else
                            //        {
                            //            SearchOrderBySeat();
                            //        }

                            //        gridEX3.MoveToNewRecord();
                            //        gridEX3.Col = 3;
                            //    }

                            //}
                            //else
                            //{
                                table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
                                if (flagB )
                                {
                                    MessageBox.Show("به دلیل اختلال در ثبت سفارش امکان ثبت آن وجود ندارد");
                                    return;
                                }
                                Form18_PayOrder frm18 = new Form18_PayOrder(
                                    Convert.ToInt32(idTitleTextBox.Text),
                                    Convert.ToInt64(sumPriceOrderTextBox.Value),  user,
                                
                          
                                    Dptcd,
                                    Convert.ToInt32("1"),
                                    Convert.ToInt32(serviceSumTextBox.Value),
                                    Convert.ToInt32(discount1TextBox.Value),
                                    Convert.ToInt32(orderTaxTextBox.Value),
                                    0, Convert.ToInt64(netSumPriceTextBox.Value), expense, Convert.ToInt64(orderTaxTextBox.Value));
                               
                                frm18.ShowDialog();

                                //if (frm18.isOrder)
                                //{

                                //    //SaveData();

                                //    frm17 = new Form17_SelectChangeSeat(Dptcd);
                                //    frm17.ShowDialog();

                                //    if (!frm17.SeatFill)
                                //    {
                                //        AddNewOrder();
                                //    }
                                //    else
                                //    {
                                //        SearchOrderBySeat();
                                //    }

                                //    gridEX3.MoveToNewRecord();
                                //    gridEX3.Col = 3;
                                //}
                            }
                        //}
                    //}
                    else
                    {
                        MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                         MessageBoxButtons.OK,
                                         MessageBoxIcon.Error);
                    }
                }
                else
                    throw new Exception("امکان تسویه سفارش وجود ندارد.");

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnChangeSeat_Click(object sender, EventArgs e)
        {
            //if (faDatePickerStrip1.FADatePicker.Text.Count() == 10)
            //{
                if (!Ready4Add)
                {
                    frm17 = new Form17_SelectChangeSeat(Dptcd);
                    frm17.ShowDialog();

                    OrderBinding();

                    if (frm17.SeatFill) // search a order
                    {
                        SearchOrderBySeat();
                    }
                    else //Change Seat
                    {
                        AddNewOrder();
                    }
                    newSeatId = Convert.ToInt16(seatIdTextBox.Text);
                    oldSeatId = Convert.ToInt16(seatIdTextBox.Text);

                }

                else if (Ready4Add)
                {
                    frm17 =
                        new Form17_SelectChangeSeat(Dptcd, seatTypeCodeTextBox.Text,
                            seatIdTextBox.Text, seatNameTextBox.Text);
                    frm17.ShowDialog();

                    if (frm17.SeatFill) // search a order
                        SearchOrderBySeat();
                    else //Change Seat
                    {
                        newSeatId = Convert.ToInt16(frm17.NewSeatId);
                        oldSeatId = Convert.ToInt16(seatIdTextBox.Text);
                        seatTypeCodeTextBox.Text = frm17.NewSeatTypeId;
                        seatIdTextBox.Text = frm17.NewSeatId;
                        seatNameTextBox.Text = frm17.NewSeatName;
                        //SeatNameTextBoxToolStrip.Text = frm17.NewSeatName;
                    }
                }

                else if (Ready4Add)
                {
                    SaveData();

                    frm17 = new Form17_SelectChangeSeat(Dptcd);
                    frm17.ShowDialog();

                    if (frm17.SeatFill) // search a order
                        SearchOrderBySeat();
                    else //Change Seat
                    {
                        AddNewOrder();
                    }
                }

                gridEX3.MoveToNewRecord();
                gridEX3.Col = 3;
            //}
            //else
            //    MessageBox.Show("تاریخ سفارش نام معتبر است");
        }

        private void lastUser_TextChanged(object sender, EventArgs e)
        {
            //LastUserTextBoxToolStrip.Text = lastUser.Text;
        }
          
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (txt_NumOrder.Text == "")
            {
                MessageBox.Show("سفارشی انتخاب نشده است.");
            }
            else
            {
                if (Form11_RestaurantMainForm.CheckScope(user, 22))
                {
                    if (DialogResult.Yes == MessageBox.Show("آیا مایل به حذف کامل سفارش انتخاب شده هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                    {

                        SqlConnection con = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
                        //DataTable dt = ClDoc.ReturnTable(con, @"select SeatTypeCode,SeatId from Table160_OrderTitle where  IdTitle=" + idTitleTextBox.Text);
                        //if (dt.Rows.Count > 0)
                        //{


                            //table170_OrderDetailBindingSource.EndEdit();
                            //table160_OrderTitleBindingSource.EndEdit();
                        if (table170_OrderDetailBindingSource.Count>0)
                        {
                            ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                                             "delete from  Table170_OrderDetail WHERE IdTitle=" + idTitleTextBox.Text);
                        }

                           
                          


                            MessageBox.Show("اطلاعات با موفقیت حذف شد.");

                        //}


                    }
                }
                else
                {
                    MessageBox.Show("شما دسترسی به این قسمت از برنامه ندارید!!!", "اخطار",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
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
                bindingNavigatorAddNewItem.Select();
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

        private void idTitleTextBox_TextChanged(object sender, EventArgs e)
        {
            //IdTitleTextBoxtoolStrip.Text = idTitleTextBox.Text;
            //DataTable dtServiceCount = ClDoc.ReturnTable(ConRest, "SELECT ServiceCount FROM Table160_OrderTitle WHERE IdTitle="+idTitleTextBox.Text);
            //ServiceCountTextBoxtoolStrip.Text = dtServiceCount.Rows[0][0].ToString();
        }

        private void gridEX3_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            if (e.ErrorMessage.StartsWith("Column 'OrderDate' does not allow nulls."))
            {
                gridEX3.CancelCurrentEdit();
                e.DisplayErrorMessage = false;
            }
        }

        private void rdbPrice_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPercent.Checked)
            {
                discount1TextBox.ReadOnly = true;
                discountPersentTextBox.ReadOnly = false;
                discount1TextBox.Text = "0";
                discountPersentTextBox.Text = "0";
            }
            else if (rdbPrice.Checked)
            {
                discountPersentTextBox.Value = 0;
                discount1TextBox.ReadOnly = false;
                discountPersentTextBox.ReadOnly =true;
            }
        }

        private void discountPersentTextBox_TextChanged(object sender, EventArgs e)
        {
            discount1TextBox.Text = (Convert.ToInt32(sumPriceOrderTextBox.Value) * Convert.ToInt32(discountPersentTextBox.Value)/100).ToString();
            netSumTextTextBox.Text = FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));

        }

        private void bt_OfficialPrint_Click(object sender, EventArgs e)
        {
            if (gridEX3.RowCount > 0)
            {
                //table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
                bt_Calculater_Click(sender, e);

                try
                {
                    if (flagcount == true || flag == true || flagB == true)
                    {
                        MessageBox.Show("به دلیل اختلال در سفارش امکان چاپ آن را ندارید");
                        return;
                    }
                    int idTitle = Convert.ToInt32(txt_NumOrder.Text);
                    //Int64 totalPrice = Convert.ToInt64(gridEX3.GetTotalRow().Cells["ItemPrice"].Value.ToString());
                    
string Date = ClDoc.ExScalar2(ConRest.ConnectionString, @"select isnull((select top(1)  OrderDate from Table160_OrderTitle where OrderNo <> "+txt_NumOrder.Text+" and IdSharePerson = "+mlt_CodeSharePerson.Value+ " order by IdTitle desc),(select top(1)  OrderDate from Table160_OrderTitle where OrderNo = " + txt_NumOrder.Text + " ))");
                    Frm_PrintFactor frm = new Frm_PrintFactor(Convert.ToInt32(idTitle),Date);
                    frm.ShowDialog();
                    //Form10_PreviewOrder frm10 = new Form10_PreviewOrder(idTitle);
                    //frm10.Show();
                }
                catch (Exception e1)
                {
                    MessageBox.Show("کاربر گرامی قادر به چاپ این سفارش نمی باشید" + e1.Message.ToString());
                }
            }
            else
                throw new Exception("امکان چاپ  سفارش وجود ندارد.");


      
        }

        private void mlt_CodeSharePerson_ValueChanged(object sender, EventArgs e)
        {
            Class_BasicOperation.FilterMultiColumns(mlt_CodeSharePerson, "column01", null);

            if (mlt_CodeSharePerson.Text!="")
            {
                
            DataTable Persone = new DataTable();
            Persone = ClDoc.ReturnTable(ConBase, @"SELECT        ColumnId AS id, Column01 AS code, Column02 AS name, Column07 AS tell, Column19 AS mobile, Column06 AS address,Column104 As Family,Column09 as NationalCode
                            FROM            dbo.Table_045_PersonInfo where Columnid=" +mlt_CodeSharePerson.Value+"");

            if (Persone.Rows.Count>0)
            {
                
            txt_NamePersone.Text = Persone.Rows[0]["name"].ToString();
            txt_Tell.Text = Persone.Rows[0]["tell"].ToString();
            txt_Mobile.Text = Persone.Rows[0]["mobile"].ToString();
            txt_Addres.Text = Persone.Rows[0]["address"].ToString();
            txt_NumFamily.Text = Persone.Rows[0]["Family"].ToString();
            txt_Nastional.Text = Persone.Rows[0]["NationalCode"].ToString();

            }

           //string Month= FarsiLibrary.Utils.PersianDate.Now.Month.ToString().PadLeft(2, '0');

           //string Years = FarsiLibrary.Utils.PersianDate.Now.Year.ToString();

            string Month = txt_Date.Text.Substring(5, 2);
            string Years = txt_Date.Text.Substring(0,4);
            string date = ClDoc.ExScalar2(Properties.Settings.Default.FunComplexDBConnectionString, @"
select isnull((select COUNT(Numberrezerv) from Table160_OrderTitle AS tot where OrderDate between '" + Years + "/" + Month + "/01' and '" + Years + "/" + Month + "/31' AND IdSharePerson="+mlt_CodeSharePerson.Value+"),0)");
           txt_number.Text = date;

            }

        }

        private void gridEX2_Enter(object sender, EventArgs e)
        {
            try
            {

              
                ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["OrderDateTime"] = txt_Time.Text;
                ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["CreateUser"] = Class_BasicOperation._UserName;
                ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["TimeReceive"] = Class_BasicOperation.ServerDate().ToString();
                ((DataRowView)table160_OrderTitleBindingSource.CurrencyManager.Current)["UserReceive"] = Class_BasicOperation._UserName;
                gridEX3.MoveToNewRecord();
                gridEX3.Enabled = true;
                table160_OrderTitleBindingSource.EndEdit();

            

            }
            catch (Exception ex)
            {

                Class_BasicOperation.CheckExceptionType(ex, this.Name);
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form03_Persons frm = new Form03_Persons();
            frm.ShowDialog();
            if (frm.Rest)
            {

            mlt_CodeSharePerson.Text = frm.Code;
            txt_NamePersone.Text = frm.Name;
            txt_Tell.Text = frm.Tell;
            txt_Mobile.Text = frm.Mobile;
            txt_Addres.Text = frm.Address;
            mlt_CodeSharePerson.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01 from Table_045_PersonInfo");
            mlt_peyk.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01,COlumn02 from Table_045_PersonInfo where Column147=1");

            }
            mlt_CodeSharePerson.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01 from Table_045_PersonInfo");
            mlt_peyk.DataSource = ClDoc.ReturnTable(ConBase, @"select Columnid,Column01,COlumn02 from Table_045_PersonInfo where Column147=1");

        }

        private void gridEX2_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            try
            {
                e.DisplayErrorMessage = false;

            }
            catch (Exception)
            {
                Class_BasicOperation.CheckExceptionType(e.Exception, this.Name);

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chk_Peyk_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Peyk.Checked==true)
            {
                mlt_peyk.Enabled = true;
                label11.Enabled = true;
                txt_Fi_Pey.Enabled = true;

            }
            else
            {
                mlt_peyk.Enabled = false;
                label11.Enabled = false;
                txt_Fi_Pey.Enabled = false;
            }
        }

        private void txt_Fi_Pey_TextChanged(object sender, EventArgs e)
        {
            try
            {
                serviceSumTextBox.Text = Math.Round(
                    (Convert.ToDouble(sumPriceOrderTextBox.Value) *
                    Convert.ToInt16(serviceRateLabel1.Text) / 100), 0).ToString();

                orderTaxTextBox.Text = (((Convert.ToInt64(sumPriceOrderTextBox.Value) * tax)) / 100).ToString();


                netSumPriceTextBox.Value = (
                    Convert.ToInt64(sumPriceOrderTextBox.Value) +
                    Convert.ToInt32(serviceSumTextBox.Value) -
                    Convert.ToInt32(discount1TextBox.Value) +
                    Convert.ToInt32(orderTaxTextBox.Value) + Convert.ToInt64(txt_Fi_Pey.Value)
                    ).ToString();

                netSumTextTextBox.Text = FarsiLibrary.Utils.ToWords.ToString(Convert.ToInt64(netSumPriceTextBox.Value));


            }
            catch { }
        }

        private void mlt_peyk_KeyUp(object sender, KeyEventArgs e)
        {
            Class_BasicOperation.FilterMultiColumns(sender, "Column02", "Column01");

        }

        private void mlt_CodeSharePerson_KeyUp(object sender, KeyEventArgs e)
        {
            Class_BasicOperation.FilterMultiColumns(sender, "Column01", "ColumnId");

        }

        private void mlt_CodeSharePerson_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txt_NumOrder_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is Janus.Windows.GridEX.EditControls.MultiColumnCombo)
            {
               

                 if (!char.IsControl(e.KeyChar))
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
            }
            
        }

        private void mlt_peyk_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is Janus.Windows.GridEX.EditControls.MultiColumnCombo)
            {
                if (!char.IsControl(e.KeyChar) && e.KeyChar != 13)
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
                else
                    txt_Fi_Pey.Select();
            }
            else
                txt_Fi_Pey.Select();

        }

      

        private void mlt_CodeSharePerson_Leave(object sender, EventArgs e)
        {
            Class_BasicOperation.MultiColumnsRemoveFilter(sender);

        }
        int X,Persone;
        decimal Fisobsid, SumFiS;
        private void bt_Calculater_Click(object sender, EventArgs e)
        {
            try
            {
                Persone = int.Parse(txt_NumFamily.Text);

                if (sender != table160_OrderTitleBindingNavigatorSaveItem)
                {
                    table160_OrderTitleBindingNavigatorSaveItem_Click(sender, e);
                }
                if (int.Parse(txt_number.Text) <= Persone)
                {

                   X= 0;
                    foreach (Janus.Windows.GridEX.GridEXRow item in gridEX3.GetRows())
                    {

                        if (X <= Persone)
                        {
                            Fisobsid = 0;
                            Fisobsid = Convert.ToDecimal(ClDoc.ExScalar2(ConRest.ConnectionString, @"select isnull((select PriceSobsid from Table140_MenuItem  where ItemCode=" + Convert.ToInt32(item.Cells["ItemCode"].Value) + " and StatusSobsid=1),0)"));
                            if ((Convert.ToBoolean(item.Cells["StatuseSobsid"].Value) == true) && (Fisobsid != 0) && (Convert.ToBoolean(item.Cells["StatuseSobsid"].Value) != null))
                            {
                                if (Convert.ToInt32(item.Cells["ItemQty"].Value) <= (Persone - X))
                                {
                                    item.BeginEdit();
                                    SumFiS = (Convert.ToDecimal(item.Cells["ItemPrice"].Value) - Fisobsid) * Convert.ToDecimal(item.Cells["ItemQty"].Value);
                                    item.Cells["FiSobsid"].Value = SumFiS;
                                    item.Cells["TotalItemPrice"].Value = Convert.ToInt64((Convert.ToDecimal(item.Cells["ItemPrice"].Value) * Convert.ToDecimal(item.Cells["ItemQty"].Value)) - Convert.ToDecimal(SumFiS));
                                    item.EndEdit();
                                   X = X + Convert.ToInt32(item.Cells["ItemQty"].Value);

                                }


                                //if (Convert.ToInt32(item.Cells["ItemQty"].Value) > Convert.ToInt32(Persone - int.Parse(txt_Count.Text)))
                                else
                                {
                                    item.BeginEdit();
                                    SumFiS = (Convert.ToDecimal(item.Cells["ItemPrice"].Value) - Fisobsid) * (Persone - X);
                                    item.Cells["FiSobsid"].Value = SumFiS;
                                    item.Cells["TotalItemPrice"].Value = Convert.ToInt64((Convert.ToDecimal(item.Cells["ItemPrice"].Value) * Convert.ToDecimal(item.Cells["ItemQty"].Value)) - Convert.ToDecimal(SumFiS));
                                    item.EndEdit();

                                   X = X + Convert.ToInt32(item.Cells["ItemQty"].Value);
                                }
                            }
                            else
                            {
                                item.BeginEdit();
                                item.Cells["FiSobsid"].Value = 0;
                                item.Cells["TotalItemPrice"].Value = Convert.ToInt64(item.Cells["ItemPrice"].Value) * Convert.ToInt64(item.Cells["ItemQty"].Value);
                                item.EndEdit();
                            }
                        }

                        else
                        {
                            item.BeginEdit();
                            item.Cells["FiSobsid"].Value = 0;

                            item.Cells["TotalItemPrice"].Value = Convert.ToInt64(item.Cells["ItemPrice"].Value) * Convert.ToInt64(item.Cells["ItemQty"].Value);
                            item.EndEdit();
                        }
                    }



                    CalPrices();

                    dataSet11_RestaurantSystem.EnforceConstraints = false;
                    table160_OrderTitleBindingSource.EndEdit();
                    table160_OrderTitleTableAdapter.Update(dataSet11_RestaurantSystem.Table160_OrderTitle);
                    table170_OrderDetailBindingSource.EndEdit();
                    table170_OrderDetailTableAdapter.Update(dataSet11_RestaurantSystem.Table170_OrderDetail);
                    dataSet11_RestaurantSystem.EnforceConstraints = true;
                }
                else
                {

                    foreach (Janus.Windows.GridEX.GridEXRow row in gridEX3.GetRows())
                    {

                        row.BeginEdit();
                        row.Cells["TotalItemPrice"].Value = Convert.ToInt64(row.Cells["ItemPrice"].Value) * Convert.ToInt64(row.Cells["ItemQty"].Value);
                        row.EndEdit();
                    }
                    CalPrices();

                    if (sender == table160_OrderTitleBindingNavigatorSaveItem || sender == bt_PricePrint || sender == btnOrderPay)
                    {

                        ToastNotification.ToastBackColor = Color.LightGreen;
                        ToastNotification.ToastForeColor = Color.Black;
                        ToastNotification.Show(this, "!!تعداد مراجعه بیش از سه مرتبه می باشد غذا با قیمت آزاد محاسبه می شود!!", 7000, eToastPosition.MiddleCenter);
                    }
                }

            }
            catch (Exception ex)
            {

                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void table160_OrderTitleBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void txt_Count_Click(object sender, EventArgs e)
        {

        }

       
       

      
      


    }
}
