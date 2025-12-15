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
using Janus.Windows.GridEX;

namespace RestaurantSystem
{
    public partial class Form25_CloseCash : Form
    {

        Class.Class_Documents ClDoc = new Class.Class_Documents();
        SqlConnection ConBank = new SqlConnection(Properties.Settings.Default.PBANK);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConCRMS = new SqlConnection(Properties.Settings.Default.PCRMS);
        SqlConnection ConACNT = new SqlConnection(Properties.Settings.Default.PACNT);
        SqlConnection ConWHRS = new SqlConnection(Properties.Settings.Default.WHRS);
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        DataTable CloseTable = new DataTable();
        bool _BackSpace = false,isAllOrder=false;
        String user;
        String date = FarsiLibrary.Utils.PersianDate.Now.ToString("0000/00/00");
        int DocID, DocNum;
        Int64 bedSumPrice, besSumPrice,  bedPrice,besPrice=0;
        public Form25_CloseCash()
        {
        InitializeComponent();
        }
        public Form25_CloseCash(string _user)
        {
            InitializeComponent();
            
            user = _user;
           
        }
        private void Form25_CloseDesk_Load(object sender, EventArgs e)
        {
            faDatePickerStrip2.FADatePicker.SelectedDateTime =
                 FarsiLibrary.Utils.PersianDate.Now;
            gridEX1.DropDowns["drpBank"].DataSource = ClDoc.ReturnTable(ConBank, "SELECT ColumnId,Column02 FROM Table_020_BankCashAccInfo");
            gridEX1.DropDowns["drpUser"].DataSource =ClDoc.ReturnTable(ConBase, "SELECT ColumnId,Column01,Column02 FROM Table_045_PersonInfo");
            gridEX1.DropDowns["draft"].DataSource = ClDoc.ReturnTable(ConWHRS, "SELECT columnid,column01 FROM Table_007_PwhrsDraft");
            
            bt_Display_Click(sender, e);      
        }

        private void Form25_CloseCash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
                nvgMenuSave_Click(sender, e);
        }

        private void nvgMenuSave_Click(object sender, EventArgs e)
        {
            if (gridEX1.RowCount > 0)
            {
                DataTable dtOrder = new DataTable();
                dtOrder.Columns.Add("IdTitle");
                dtOrder.Columns.Add("DraftId");

                DataTable dtSource = new DataTable();
                dtSource.Columns.Add("Column01", Type.GetType("System.String"));
                dtSource.Columns.Add("Column07", Type.GetType("System.Int32"));
                dtSource.Columns["Column07"].AllowDBNull = true;
                dtSource.Columns.Add("Column08", Type.GetType("System.Int16"));
                dtSource.Columns["Column08"].AllowDBNull = true;
                dtSource.Columns.Add("Column09", Type.GetType("System.Int16"));
                dtSource.Columns["Column09"].AllowDBNull = true;
                dtSource.Columns.Add("Column10", Type.GetType("System.String"));
                dtSource.Columns.Add("Column11", Type.GetType("System.Double"));
                dtSource.Columns.Add("Column12", Type.GetType("System.Double"));
                dtOrder.Rows.Clear();
                dtSource.Rows.Clear();
                foreach (GridEXRow item in gridEX1.GetRows())
                {
                    Int64 orderId = Convert.ToInt64(item.Cells["IdTitle"].Value.ToString());
                    Int64 DraftId = Convert.ToInt32(item.Cells["DraftId"].Value.ToString());
                    dtOrder.Rows.Add(orderId, DraftId);
                }
                //سرفصل نقدی

                DataTable CashTransTable;
                if (isAllOrder)
                    CashTransTable = ClDoc.ReturnTable(ConRest, @"SELECT SUM(PayCash) AS Price, OrderDate
                                                        FROM dbo.Table160_OrderTitle
                                                        WHERE (IsClosed = 0) AND 
                                                        StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(PayCash) > 0)");
                else
                    CashTransTable = ClDoc.ReturnTable(ConRest, @"SELECT SUM(PayCash) AS Price, OrderDate
                                                        FROM dbo.Table160_OrderTitle
                                                        WHERE (IsClosed = 0) AND 
                                                        (LastUser = N'" + user + "') and StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(PayCash) > 0)");

                //int? project = null;
                //int? center = null;
                //int? person = null;
                DataTable CashAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                           where ProcessCode=1");

                string details;
                if (CashTransTable.Rows.Count > 0)
                {
                    string _CashBedInfo = CashAcc.Rows[0][0].ToString();
                    string _CashBesInfo = CashAcc.Rows[0][1].ToString();
                    for (int i = 0; i < CashTransTable.Rows.Count; i++)
                    {
                        details = "خرید از رستوران در تاریخ " + CashTransTable.Rows[i][1].ToString() + "-تراکنش های نقدی";
                        Int64 bedPrice = Convert.ToInt64(CashTransTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_CashBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_CashBesInfo, null, null, null, details, 0, bedPrice);

                    }
                }
                //*******واریز به حساب بانکی***************//

                DataTable BankTransTable = new DataTable();
                DataTable BankBedTable = new DataTable();
                if (isAllOrder)
                {
                    BankTransTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(dbo.Table160_OrderTitle.PayCard) AS Price, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.BankId, derivedtbl_1.Column02, derivedtbl_1.Column12
            FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
            (SELECT     ColumnId, Column02, Column12
            FROM          " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo) AS derivedtbl_1 ON dbo.Table160_OrderTitle.BankId = derivedtbl_1.ColumnId
            WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1)
            AND (OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"')
            GROUP BY dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.BankId, derivedtbl_1.Column02, derivedtbl_1.Column12
            HAVING      (SUM(dbo.Table160_OrderTitle.PayCard) > 0)");
                    BankBedTable = ClDoc.ReturnTable(ConBank, @" Select Column12,Column02 from Table_020_BankCashAccInfo where
                                            ColumnId in (Select BankId from " + ConRest.Database + @".dbo.Table160_OrderTitle 
                                            WHERE     (" + ConRest.Database + ".dbo.Table160_OrderTitle.IsClosed = 0) AND ("
                                             + ConRest.Database + ".dbo.Table160_OrderTitle.StausPay = 1))");
                }
                else
                {
                    BankTransTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(dbo.Table160_OrderTitle.PayCard) AS Price, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.BankId, derivedtbl_1.Column02, derivedtbl_1.Column12
            FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
            (SELECT     ColumnId, Column02, Column12
            FROM          " + ConBank.Database + @".dbo.Table_020_BankCashAccInfo) AS derivedtbl_1 ON dbo.Table160_OrderTitle.BankId = derivedtbl_1.ColumnId
            WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.LastUser = N'" + user + @"') AND (dbo.Table160_OrderTitle.StausPay = 1)
            AND (OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"')
            GROUP BY dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.BankId, derivedtbl_1.Column02, derivedtbl_1.Column12
            HAVING      (SUM(dbo.Table160_OrderTitle.PayCard) > 0)");
                    BankBedTable = ClDoc.ReturnTable(ConBank, @" Select Column12,Column02 from Table_020_BankCashAccInfo where
                                            ColumnId in (Select BankId from " + ConRest.Database + @".dbo.Table160_OrderTitle 
                                            WHERE     (" + ConRest.Database + ".dbo.Table160_OrderTitle.IsClosed = 0) AND ("
                                             + ConRest.Database + ".dbo.Table160_OrderTitle.LastUser = N'" + user + "') AND ("
                                             + ConRest.Database + ".dbo.Table160_OrderTitle.StausPay = 1))");
                }


                DataTable BesBankACC2 = ClDoc.ReturnTable(ConRest, @"SELECT BestankarAcc FROM Table200_FinancialRelation 
                                                                        where ProcessCode=3");

                //person = null;
                if (BankTransTable.Rows.Count > 0)
                {

                    string _BankBesInfo = BesBankACC2.Rows[0][0].ToString();
                    for (int i = 0; i < BankTransTable.Rows.Count; i++)
                    {
                        string _BankBedInfo = BankTransTable.Rows[i]["Column12"].ToString();
                        details = "خرید از رستوران در تاریخ " + BankTransTable.Rows[i][1].ToString() + "-واریز به حساب بانکی-" + BankTransTable.Rows[i]["Column02"].ToString();
                        Int64 bedPrice = Convert.ToInt64(BankTransTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_BankBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_BankBesInfo, null, null, null, details, 0, bedPrice);
                    }
                }

                //*******فروش اعتباری***************//
                DataTable CreditTransTable = new DataTable();
                if (isAllOrder)
                    CreditTransTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCredit) AS Price, OrderDate, CreditUser
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                    GROUP BY OrderDate, CreditUser
                                                    HAVING      (SUM(PayCredit) > 0)");
                else
                    CreditTransTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCredit) AS Price, OrderDate, CreditUser
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND StausPay=1 AND (LastUser = N'" + user + @"') AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                    GROUP BY OrderDate, CreditUser
                                                    HAVING      (SUM(PayCredit) > 0)");
                DataTable CreditAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=4");

                if (CreditTransTable.Rows.Count > 0)
                {
                    string _CreditBedInfo = CreditAcc.Rows[0][0].ToString();
                    string _CreditBesInfo = CreditAcc.Rows[0][1].ToString();

                    for (int i = 0; i < CreditTransTable.Rows.Count; i++)
                    {
                        int person = Convert.ToInt32(CreditTransTable.Rows[i]["CreditUser"].ToString());
                        details = "خرید از رستوران در تاریخ " + CreditTransTable.Rows[i][1].ToString() + "-کارت اعتباری";
                        Int64 bedPrice = Convert.ToInt64(CreditTransTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_CreditBedInfo, person, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_CreditBesInfo, null, null, null, details, 0, bedPrice);

                    }
                }
                //*******فروش کارت اعتباری پارک***************//
                DataTable CardPark = new DataTable();
                if (isAllOrder)
                    CardPark = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCreditCard) AS Price, OrderDate,PayCreditCardId
                                                                            FROM         dbo.Table160_OrderTitle
                                                                            WHERE     (IsClosed = 0) and StausPay=1 
                                                                             AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                                            GROUP BY OrderDate,PayCreditCardId HAVING (SUM(PayCreditCard) > 0)");
                else
                    CardPark = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCreditCard) AS Price, OrderDate,PayCreditCardId
                                                                            FROM         dbo.Table160_OrderTitle
                                                                            WHERE     (IsClosed = 0) AND (LastUser = N'" + user + @"') and StausPay=1 
                                                                             AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                                            GROUP BY OrderDate,PayCreditCardId HAVING (SUM(PayCreditCard) > 0)");

                //person = null;
                DataTable CreditCardAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=12");
                if (CardPark.Rows.Count > 0)
                {
                    string _CreditCardBedInfo = CreditCardAcc.Rows[0][0].ToString();
                    string _CreditCardBesInfo = CreditCardAcc.Rows[0][1].ToString();

                    for (int i = 0; i < CardPark.Rows.Count; i++)
                    {
                        details = "خرید از رستوران در تاریخ " + CardPark.Rows[i][1].ToString() + "-پرداخت های اعتباری ";
                        Int64 bedPrice = Convert.ToInt64(CardPark.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_CreditCardBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_CreditCardBesInfo, null, null, null, details, 0, bedPrice);
                    }
                }


                //*******مالیات***************//
                DataTable TaxTable = new DataTable();
                if (isAllOrder)
                    TaxTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(OrderTax) AS Price, OrderDate
                                                                            FROM         dbo.Table160_OrderTitle
                                                                            WHERE     (IsClosed = 0) AND StausPay=1  AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(OrderTax) > 0)");
                else
                    TaxTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(OrderTax) AS Price, OrderDate
                                                                            FROM         dbo.Table160_OrderTitle
                                                                            WHERE     (IsClosed = 0) AND (LastUser = N'" + user + "') AND StausPay=1  AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(OrderTax) > 0)");

                DataTable TaxAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                                            where ProcessCode=8");

                //person = null;
                if (TaxTable.Rows.Count > 0)
                {
                    string _TaxBedInfo = TaxAcc.Rows[0][0].ToString();
                    string _TaxBesInfo = TaxAcc.Rows[0][1].ToString();

                    for (int i = 0; i < TaxTable.Rows.Count; i++)
                    {
                        details = "مالیات بر ارزش افزوده- تاریخ " + TaxTable.Rows[i][1].ToString();
                        Int64 bedPrice = Convert.ToInt64(TaxTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_TaxBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_TaxBesInfo, null, null, null, details, 0, bedPrice);

                    }
                }
                //*******تخفیف***************//
                DataTable disscountTable = new DataTable();
                if (isAllOrder)
                    disscountTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(Discount1) AS Price, OrderDate
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) and StausPay=1  AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(Discount1) > 0)");
                else
                    disscountTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(Discount1) AS Price, OrderDate
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND (LastUser = N'" + user + "') and StausPay=1  AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(Discount1) > 0)");

                DataTable DisscountAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=5");
                if (disscountTable.Rows.Count > 0)
                {
                    string _DisscountBedInfo = DisscountAcc.Rows[0][0].ToString();
                    string _DisscountBesInfo = DisscountAcc.Rows[0][1].ToString();

                    //person = null;
                    for (int i = 0; i < disscountTable.Rows.Count; i++)
                    {
                        details = "تخفیفات- تاریخ " + disscountTable.Rows[i][1].ToString();
                        Int64 bedPrice = Convert.ToInt64(disscountTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_DisscountBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_DisscountBesInfo, null, null, null, details, 0, bedPrice);

                    }
                }
                //*******خدمات***************//
                DataTable serviceTable = new DataTable();
                if (isAllOrder)
                    serviceTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(ServiceSum) AS Price, OrderDate
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) and StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(ServiceSum) > 0)");
                else
                    serviceTable = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(ServiceSum) AS Price, OrderDate
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND (LastUser = N'" + user + "') and StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + "' GROUP BY OrderDate HAVING (SUM(ServiceSum) > 0)");

                DataTable ServiceAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=6");

                //person = null;
                if (serviceTable.Rows.Count > 0)
                {
                    string _ServiceBedInfo = ServiceAcc.Rows[0][0].ToString();
                    string _ServiceBesInfo = ServiceAcc.Rows[0][1].ToString();
                    for (int i = 0; i < serviceTable.Rows.Count; i++)
                    {
                        details = "سرویس و خدمات- تاریخ " + serviceTable.Rows[i][1].ToString();
                        Int64 bedPrice = Convert.ToInt64(serviceTable.Rows[i]["Price"].ToString());
                        dtSource.Rows.Add(_ServiceBedInfo, null, null, null, details, bedPrice, 0);
                        dtSource.Rows.Add(_ServiceBesInfo, null, null, null, details, 0, bedPrice);

                    }
                }
                try
                {
                    Form31_ExportDoc frm31 = new Form31_ExportDoc(user, faDatePickerStrip2.FADatePicker.Text, dtOrder, dtSource);
                    frm31.ShowDialog();
                    bt_Display_Click(sender, e);
                }
                catch
                {

                }
            }
        }
        private void txt_LastNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            Class_BasicOperation.isEnter(e.KeyChar);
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

        private void bt_Display_Click(object sender, EventArgs e)
        {

            if (faDatePickerStrip2.FADatePicker.SelectedDateTime.HasValue)
            {
                if (Class_BasicOperation.Limited == true)
                {
                    if (Form11_RestaurantMainForm.CheckScope(user, 29))
                    {
                        isAllOrder = true;
                        gridEX1.DataSource = ClDoc.ReturnTable(ConRest, @"SELECT     dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, dbo.Table160_OrderTitle.OrderNo, 
                      dbo.Table160_OrderTitle.ServicingCode, dbo.Table160_OrderTitle.SaleTypeCode, dbo.Table160_OrderTitle.ShakhsCode, dbo.Table160_OrderTitle.OrderDes, 
                      dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.Discount2, dbo.Table160_OrderTitle.DiscountDes, 
                      dbo.Table160_OrderTitle.ServiceSum, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderTax, 
                      dbo.Table160_OrderTitle.DepartmentCode, dbo.Table160_OrderTitle.LastUser, dbo.Table160_OrderTitle.SeatTypeCode, dbo.Table160_OrderTitle.SeatId, 
                      dbo.Table160_OrderTitle.SeatName, dbo.Table160_OrderTitle.LastTimeDoing, dbo.Table160_OrderTitle.SanadAutoNo, dbo.Table160_OrderTitle.Status, 
                      dbo.Table160_OrderTitle.PayCash, dbo.Table160_OrderTitle.PayCredit, dbo.Table160_OrderTitle.PayCard, dbo.Table160_OrderTitle.CreditUser, 
                      dbo.Table160_OrderTitle.StausPay, dbo.Table160_OrderTitle.BankId, dbo.Table160_OrderTitle.PayCreditCard, dbo.Table160_OrderTitle.CardNumber, 
                      dbo.Table160_OrderTitle.IsClosed, dbo.Table160_OrderTitle.CloseCashID, dbo.Table160_OrderTitle.PayCreditCardId, dbo.Table160_OrderTitle.UserReceive, 
                      dbo.Table160_OrderTitle.IsCancel, dbo.Table160_OrderTitle.MainPrint, dbo.Table160_OrderTitle.MainPrintDate, dbo.Table160_OrderTitle.EditPrint, 
                      dbo.Table160_OrderTitle.EditPrintDate, dbo.Table160_OrderTitle.IsWindows, dbo.Table160_OrderTitle.DoPrint, dbo.Table160_OrderTitle.ServiceCount, 
                     isnull(( dbo.Table160_OrderTitle.DraftId),0) as DraftId, dbo.Table160_OrderTitle.CreateUser, dbo.Table160_OrderTitle.TimeReceive, ISNULL((payReturn.SumPrice ),0) AS PayReturn
FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
                          (SELECT     SUM(dbo.Table_1000_MarjoieDetails.TotalItemPrice) AS SumPrice, dbo.Table_955_HeaderMarjoi.Ref
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn
                            GROUP BY dbo.Table_955_HeaderMarjoi.Ref) AS payReturn ON dbo.Table160_OrderTitle.IdTitle = payReturn.Ref
WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1) AND Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "' and dbo.Table160_OrderTitle.Archive=1 ");
                    }
                    else
                    {
                        isAllOrder = false;
                        gridEX1.DataSource = ClDoc.ReturnTable(ConRest, @"SELECT     dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, dbo.Table160_OrderTitle.OrderNo, 
                      dbo.Table160_OrderTitle.ServicingCode, dbo.Table160_OrderTitle.SaleTypeCode, dbo.Table160_OrderTitle.ShakhsCode, dbo.Table160_OrderTitle.OrderDes, 
                      dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.Discount2, dbo.Table160_OrderTitle.DiscountDes, 
                      dbo.Table160_OrderTitle.ServiceSum, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderTax, 
                      dbo.Table160_OrderTitle.DepartmentCode, dbo.Table160_OrderTitle.LastUser, dbo.Table160_OrderTitle.SeatTypeCode, dbo.Table160_OrderTitle.SeatId, 
                      dbo.Table160_OrderTitle.SeatName, dbo.Table160_OrderTitle.LastTimeDoing, dbo.Table160_OrderTitle.SanadAutoNo, dbo.Table160_OrderTitle.Status, 
                      dbo.Table160_OrderTitle.PayCash, dbo.Table160_OrderTitle.PayCredit, dbo.Table160_OrderTitle.PayCard, dbo.Table160_OrderTitle.CreditUser, 
                      dbo.Table160_OrderTitle.StausPay, dbo.Table160_OrderTitle.BankId, dbo.Table160_OrderTitle.PayCreditCard, dbo.Table160_OrderTitle.CardNumber, 
                      dbo.Table160_OrderTitle.IsClosed, dbo.Table160_OrderTitle.CloseCashID, dbo.Table160_OrderTitle.PayCreditCardId, dbo.Table160_OrderTitle.UserReceive, 
                      dbo.Table160_OrderTitle.IsCancel, dbo.Table160_OrderTitle.MainPrint, dbo.Table160_OrderTitle.MainPrintDate, dbo.Table160_OrderTitle.EditPrint, 
                      dbo.Table160_OrderTitle.EditPrintDate, dbo.Table160_OrderTitle.IsWindows, dbo.Table160_OrderTitle.DoPrint, dbo.Table160_OrderTitle.ServiceCount, 
                       isnull(( dbo.Table160_OrderTitle.DraftId),0) as DraftId, dbo.Table160_OrderTitle.CreateUser, dbo.Table160_OrderTitle.TimeReceive, ISNULL((payReturn.SumPrice ),0) AS PayReturn
FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
                          (SELECT     SUM(dbo.Table_1000_MarjoieDetails.TotalItemPrice) AS SumPrice, dbo.Table_955_HeaderMarjoi.Ref
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn
                            GROUP BY dbo.Table_955_HeaderMarjoi.Ref) AS payReturn ON dbo.Table160_OrderTitle.IdTitle = payReturn.Ref
WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1) AND (Table160_OrderTitle.LastUser = N'" + user + @"') AND Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "' and dbo.Table160_OrderTitle.Archive=1");
                    }
                }

                else if (Class_BasicOperation.Limited == false)
                {
                    if (Form11_RestaurantMainForm.CheckScope(user, 29))
                    {
                        isAllOrder = true;
                        gridEX1.DataSource = ClDoc.ReturnTable(ConRest, @"SELECT     dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, dbo.Table160_OrderTitle.OrderNo, 
                      dbo.Table160_OrderTitle.ServicingCode, dbo.Table160_OrderTitle.SaleTypeCode, dbo.Table160_OrderTitle.ShakhsCode, dbo.Table160_OrderTitle.OrderDes, 
                      dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.Discount2, dbo.Table160_OrderTitle.DiscountDes, 
                      dbo.Table160_OrderTitle.ServiceSum, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderTax, 
                      dbo.Table160_OrderTitle.DepartmentCode, dbo.Table160_OrderTitle.LastUser, dbo.Table160_OrderTitle.SeatTypeCode, dbo.Table160_OrderTitle.SeatId, 
                      dbo.Table160_OrderTitle.SeatName, dbo.Table160_OrderTitle.LastTimeDoing, dbo.Table160_OrderTitle.SanadAutoNo, dbo.Table160_OrderTitle.Status, 
                      dbo.Table160_OrderTitle.PayCash, dbo.Table160_OrderTitle.PayCredit, dbo.Table160_OrderTitle.PayCard, dbo.Table160_OrderTitle.CreditUser, 
                      dbo.Table160_OrderTitle.StausPay, dbo.Table160_OrderTitle.BankId, dbo.Table160_OrderTitle.PayCreditCard, dbo.Table160_OrderTitle.CardNumber, 
                      dbo.Table160_OrderTitle.IsClosed, dbo.Table160_OrderTitle.CloseCashID, dbo.Table160_OrderTitle.PayCreditCardId, dbo.Table160_OrderTitle.UserReceive, 
                      dbo.Table160_OrderTitle.IsCancel, dbo.Table160_OrderTitle.MainPrint, dbo.Table160_OrderTitle.MainPrintDate, dbo.Table160_OrderTitle.EditPrint, 
                      dbo.Table160_OrderTitle.EditPrintDate, dbo.Table160_OrderTitle.IsWindows, dbo.Table160_OrderTitle.DoPrint, dbo.Table160_OrderTitle.ServiceCount, 
                     isnull(( dbo.Table160_OrderTitle.DraftId),0) as DraftId, dbo.Table160_OrderTitle.CreateUser, dbo.Table160_OrderTitle.TimeReceive, ISNULL((payReturn.SumPrice ),0) AS PayReturn
FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
                          (SELECT     SUM(dbo.Table_1000_MarjoieDetails.TotalItemPrice) AS SumPrice, dbo.Table_955_HeaderMarjoi.Ref
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn
                            GROUP BY dbo.Table_955_HeaderMarjoi.Ref) AS payReturn ON dbo.Table160_OrderTitle.IdTitle = payReturn.Ref
WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1) AND Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "'");
                    }
                    else
                    {
                        isAllOrder = false;
                        gridEX1.DataSource = ClDoc.ReturnTable(ConRest, @"SELECT     dbo.Table160_OrderTitle.IdTitle, dbo.Table160_OrderTitle.OrderDate, dbo.Table160_OrderTitle.OrderDateTime, dbo.Table160_OrderTitle.OrderNo, 
                      dbo.Table160_OrderTitle.ServicingCode, dbo.Table160_OrderTitle.SaleTypeCode, dbo.Table160_OrderTitle.ShakhsCode, dbo.Table160_OrderTitle.OrderDes, 
                      dbo.Table160_OrderTitle.SumPriceOrder, dbo.Table160_OrderTitle.Discount1, dbo.Table160_OrderTitle.Discount2, dbo.Table160_OrderTitle.DiscountDes, 
                      dbo.Table160_OrderTitle.ServiceSum, dbo.Table160_OrderTitle.NetSumPrice, dbo.Table160_OrderTitle.NetSumText, dbo.Table160_OrderTitle.OrderTax, 
                      dbo.Table160_OrderTitle.DepartmentCode, dbo.Table160_OrderTitle.LastUser, dbo.Table160_OrderTitle.SeatTypeCode, dbo.Table160_OrderTitle.SeatId, 
                      dbo.Table160_OrderTitle.SeatName, dbo.Table160_OrderTitle.LastTimeDoing, dbo.Table160_OrderTitle.SanadAutoNo, dbo.Table160_OrderTitle.Status, 
                      dbo.Table160_OrderTitle.PayCash, dbo.Table160_OrderTitle.PayCredit, dbo.Table160_OrderTitle.PayCard, dbo.Table160_OrderTitle.CreditUser, 
                      dbo.Table160_OrderTitle.StausPay, dbo.Table160_OrderTitle.BankId, dbo.Table160_OrderTitle.PayCreditCard, dbo.Table160_OrderTitle.CardNumber, 
                      dbo.Table160_OrderTitle.IsClosed, dbo.Table160_OrderTitle.CloseCashID, dbo.Table160_OrderTitle.PayCreditCardId, dbo.Table160_OrderTitle.UserReceive, 
                      dbo.Table160_OrderTitle.IsCancel, dbo.Table160_OrderTitle.MainPrint, dbo.Table160_OrderTitle.MainPrintDate, dbo.Table160_OrderTitle.EditPrint, 
                      dbo.Table160_OrderTitle.EditPrintDate, dbo.Table160_OrderTitle.IsWindows, dbo.Table160_OrderTitle.DoPrint, dbo.Table160_OrderTitle.ServiceCount, 
                       isnull(( dbo.Table160_OrderTitle.DraftId),0) as DraftId, dbo.Table160_OrderTitle.CreateUser, dbo.Table160_OrderTitle.TimeReceive, ISNULL((payReturn.SumPrice ),0) AS PayReturn
FROM         dbo.Table160_OrderTitle LEFT OUTER JOIN
                          (SELECT     SUM(dbo.Table_1000_MarjoieDetails.TotalItemPrice) AS SumPrice, dbo.Table_955_HeaderMarjoi.Ref
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn
                            GROUP BY dbo.Table_955_HeaderMarjoi.Ref) AS payReturn ON dbo.Table160_OrderTitle.IdTitle = payReturn.Ref
WHERE     (dbo.Table160_OrderTitle.IsClosed = 0) AND (dbo.Table160_OrderTitle.StausPay = 1) AND (Table160_OrderTitle.LastUser = N'" + user + @"') AND Table160_OrderTitle.OrderDate<='" + faDatePickerStrip2.FADatePicker.Text + "'");
                    }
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

        private void btnSanadTajmiyi_Click(object sender, EventArgs e)
        {
            if (gridEX1.RowCount > 0)
            {
                bedSumPrice = besSumPrice = bedPrice = besPrice = 0;

                DataTable dtOrder = new DataTable();
                dtOrder.Columns.Add("IdTitle");
                dtOrder.Columns.Add("DraftId");

                DataTable dtSource = new DataTable();
                dtSource.Columns.Add("Column01", Type.GetType("System.String"));
                dtSource.Columns.Add("Column07", Type.GetType("System.Int32"));
                dtSource.Columns["Column07"].AllowDBNull = true;
                dtSource.Columns.Add("Column08", Type.GetType("System.Int16"));
                dtSource.Columns["Column08"].AllowDBNull = true;
                dtSource.Columns.Add("Column09", Type.GetType("System.Int16"));
                dtSource.Columns["Column09"].AllowDBNull = true;
                dtSource.Columns.Add("Column10", Type.GetType("System.String"));
                dtSource.Columns.Add("Column11", Type.GetType("System.Double"));
                dtSource.Columns.Add("Column12", Type.GetType("System.Double"));
                dtOrder.Rows.Clear();
                dtSource.Rows.Clear();
                foreach (GridEXRow item in gridEX1.GetRows())
                {
                    Int64 orderId = Convert.ToInt64(item.Cells["IdTitle"].Value.ToString());
                    Int64 DraftId = Convert.ToInt32(item.Cells["DraftId"].Value.ToString());
                    dtOrder.Rows.Add(orderId, DraftId);
                }
                //سرفصل نقدی******************************************************


                DataTable CashAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc FROM Table200_FinancialRelation 
                                                           where ProcessCode=1");

                string details;

                string _CashBedInfo = CashAcc.Rows[0][0].ToString();


                details = "جمع تراکنش های دریافت های نقد";
                bedPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["PayCash"], AggregateFunction.Sum).ToString());
                if (bedPrice != 0)
                { dtSource.Rows.Add(_CashBedInfo, null, null, null, details, bedPrice, 0); }

                bedSumPrice = bedSumPrice + bedPrice;
                //*******واریز به حساب بانکی**************************************************************



                DataTable BedBankACC = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc FROM Table200_FinancialRelation 
                                                                        where ProcessCode=3");



                string _BankBesInfo = BedBankACC.Rows[0][0].ToString();


                details = "جمع تراکنش های حساب های بانکی (کارتی)";
                bedPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["PayCard"], AggregateFunction.Sum).ToString());
                if (bedPrice != 0)
                {
                    dtSource.Rows.Add(_BankBesInfo, null, null, null, details, bedPrice, 0);
                }


                bedSumPrice = bedSumPrice + bedPrice;
                //*******فروش اعتباری***************//
                DataTable dt = new DataTable();
                if (isAllOrder)
                    dt = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCredit) AS Price, OrderDate, CreditUser
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND StausPay=1 AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                    GROUP BY OrderDate, CreditUser
                                                    HAVING      (SUM(PayCredit) > 0)");
                else
                    dt = ClDoc.ReturnTable(ConRest, @"SELECT     SUM(PayCredit) AS Price, OrderDate, CreditUser
                                                    FROM         dbo.Table160_OrderTitle
                                                    WHERE     (IsClosed = 0) AND StausPay=1 AND (LastUser = N'" + user + @"') AND OrderDate <='" + faDatePickerStrip2.FADatePicker.Text + @"'
                                                    GROUP BY OrderDate, CreditUser
                                                    HAVING      (SUM(PayCredit) > 0)");
                DataTable CreditAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc,BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=4");
                Int64 bedp = 0; bedPrice = 0;
                if (dt.Rows.Count > 0)
                {
                    string _CreditBedInfo = CreditAcc.Rows[0][0].ToString();
                    string _CreditBesInfo = CreditAcc.Rows[0][1].ToString();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int person = Convert.ToInt32(dt.Rows[i]["CreditUser"].ToString());
                        details = "جمع تراکنش های فروش اعتباری)";
                         bedp = Convert.ToInt64(dt.Rows[i]["Price"].ToString());
                         bedPrice = bedPrice + bedp;
                         if (bedp != 0)
                         {
                             dtSource.Rows.Add(_CreditBedInfo, person, null, null, details, bedp, 0);
                         }
                       

                    }
                }

           
               
           

                bedSumPrice = bedSumPrice + bedPrice;
                //*******فروش کارت اعتباری پارک***************//

                DataTable CreditCardAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=12");

                string _CreditCardBedInfo = CreditCardAcc.Rows[0][0].ToString();

                details = "جمع تراکنش های کارت اعتباری";
                bedPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["PayCreditCard"], AggregateFunction.Sum).ToString());
                if (bedPrice != 0)
                { dtSource.Rows.Add(_CreditCardBedInfo, null, null, null, details, bedPrice, 0); }

                bedSumPrice = bedSumPrice + bedPrice;
                //*******مالیات***************//

                DataTable TaxAcc = ClDoc.ReturnTable(ConRest, @"SELECT BestankarAcc FROM Table200_FinancialRelation 
                                                                            where ProcessCode=8");


                string _TaxBesInfo = TaxAcc.Rows[0][0].ToString();


                details = "جمع مالیات سفارشات";
                besPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["OrderTax"], AggregateFunction.Sum).ToString());
                if (besPrice != 0)
                {
                    dtSource.Rows.Add(_TaxBesInfo, null, null, null, details, 0, besPrice);
                }


                besSumPrice = besSumPrice + besPrice;
                //*******تخفیف***************//

                DataTable DisscountAcc = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=5");

                string _DisscountBedInfo = DisscountAcc.Rows[0][0].ToString();

                details = "جمع تخفیفات ";
                bedPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["Discount1"], AggregateFunction.Sum).ToString());

                if (bedPrice != 0)
                { dtSource.Rows.Add(_DisscountBedInfo, null, null, null, details, bedPrice, 0); }

                bedSumPrice = bedSumPrice + bedPrice;
                //*******خدمات***************//

                DataTable ServiceAcc = ClDoc.ReturnTable(ConRest, @"SELECT BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=6");



                string _ServiceBesInfo = ServiceAcc.Rows[0][0].ToString();

                details = "جمع خدمات و سرویس ";
                besPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["ServiceSum"], AggregateFunction.Sum).ToString());

                if (besPrice != 0)
                {
                    dtSource.Rows.Add(_ServiceBesInfo, null, null, null, details, 0, besPrice);
                }

                besSumPrice = besSumPrice + besPrice;
                //*******مرجوعی***************//
                DataTable ReturnACC = ClDoc.ReturnTable(ConRest, @"SELECT BedehKarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=13");



                string ReturnBedInfo = ServiceAcc.Rows[0][0].ToString();

                details = "جمع مرجوعی سفارشات ";
                bedPrice = Convert.ToInt64(gridEX1.GetTotal(gridEX1.RootTable.Columns["PayReturn"], AggregateFunction.Sum).ToString());

                if (bedPrice != 0)
                {
                    dtSource.Rows.Add(ReturnBedInfo, null, null, null, details, bedPrice, 0);
                }

                bedSumPrice = bedSumPrice + bedPrice;

                //*******فروش مابتفاوت********************************************//
                DataTable NACC = ClDoc.ReturnTable(ConRest, @"SELECT BestankarAcc FROM Table200_FinancialRelation 
                                                            where ProcessCode=1");



                string ForoshBesInfo = ServiceAcc.Rows[0][0].ToString();

                details = "مبلغ فروش  ";
                if (besSumPrice-bedSumPrice != 0)
                {

                    dtSource.Rows.Add(ForoshBesInfo, null, null, null, details, 0, bedSumPrice - besSumPrice);
                }




                try
                {
                    Form31_ExportDoc frm31 = new Form31_ExportDoc(user, faDatePickerStrip2.FADatePicker.Text, dtOrder, dtSource);
                    frm31.ShowDialog();
                    bt_Display_Click(sender, e);
                }
                catch
                {

                }
            }
        }
        Class_UserScope UserScope = new Class_UserScope();
        private void btndraft_Click(object sender, EventArgs e)
        {
            if (gridEX1.RowCount > 0)
            {
                try
                {

                    int DraftId = int.Parse(gridEX1.GetValue("DraftId").ToString());

                    if (DraftId != 0)
                    {
                        if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column10", 24))
                        {

                            PWHRS.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.WHRS;
                            PWHRS.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
                            PWHRS.Class_BasicOperation._FinType = Class_BasicOperation._FinType;
                            PWHRS.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
                            PWHRS.Class_BasicOperation._WareType = Class_BasicOperation._WareType;
                            PWHRS.Class_BasicOperation._FinYear = Class_BasicOperation._Year;

                            PWHRS._03_AmaliyatAnbar.Form06_RegisterDrafts frm = new PWHRS._03_AmaliyatAnbar.Form06_RegisterDrafts
                            (UserScope.CheckScope(Class_BasicOperation._UserName, "Column10", 25), -1);
                            frm.txt_Search.Text = ClDoc.ExScalar(ConWHRS.ConnectionString, "Table_007_PwhrsDraft", "Column01", "ColumnId", DraftId.ToString());
                            frm.bt_Search_Click(sender, e);
                            frm.bt_Del_Click(sender, e);

                        }
                        else
                            Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", "None");
                    }
                    //DS.Tables["Draft"].Clear();
                    //DraftAdapter.Fill(DS, "Draft");

                }
                catch (Exception ex)
                {
                    Class_BasicOperation.CheckExceptionType(ex, this.Name);
                }
            }
        }

        private void btnnotok_Click(object sender, EventArgs e)
        {
            if (gridEX1.RowCount > 0)
            {
                int DraftId = int.Parse(gridEX1.GetValue("DraftId").ToString());
                if (DraftId == 0)
                    return;
                if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column10", 69))
                {
                    string Message = null;

                    if (ClDoc.ExScalar(ConWHRS.ConnectionString, "Table_007_PwhrsDraft", "Column26", "ColumnId", DraftId.ToString()) == "True")
                    {
                        Message = "آیا مایل به غیر قطعی کردن حواله انبار هستید؟";
                        if (DialogResult.Yes == MessageBox.Show(Message, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                        {
                            ClDoc.RunSqlCommand(ConWHRS.ConnectionString, "UPDATE Table_007_PwhrsDraft SET Column26=0 where ColumnId=" +
                              DraftId);
                            Class_BasicOperation.ShowMsg("", "غیرقطعی کردن حواله انبار با موفقیت انجام گرفت", "Information");
                        }

                    }
                }
            }
        }
    }

}
