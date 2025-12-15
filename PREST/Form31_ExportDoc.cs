using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Janus.Windows.GridEX;

namespace RestaurantSystem
{
    public partial class Form31_ExportDoc : Form
    {
        bool _BackSpace = false,_Tab1=false,_Tab2=false,_Tab3=false;
       
        SqlConnection ConAcnt = new SqlConnection(Properties.Settings.Default.PACNT);
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConWare = new SqlConnection(Properties.Settings.Default.WHRS);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        Class.CheckCredits clCredit = new Class.CheckCredits();

        string _Date,_user;
        int DocNum = 0, DocID = 0,CloseId=0;
       
        DataSet DS = new DataSet();
        DataTable _dtSource=new DataTable ();
        DataTable _dtOrder = new DataTable();
        DataTable SourceTable = new DataTable();
        DataTable SourceTable2 = new DataTable();
        string ArrayDraftNumber = "";
        public Form31_ExportDoc(string user, string date,DataTable dtOrder,DataTable dtSource)
        {
            InitializeComponent();
             faDatePicker1.Text=date;
             _Date = date;
             _user = user;
             _dtOrder = dtOrder;
             _dtSource = dtSource;
        }

        private void Form31_ExportDoc_Load(object sender, EventArgs e)
        {
           
            try
            {
                DataTable dtOperation = clDoc.ReturnTable(ConWare, " Select columnid,Column02 FROM table_005_PwhrsOperation WHERE column16=1");

                mlt_Function.DataSource = dtOperation;
                mlt_Function.DisplayMember = "Column02";
                mlt_Function.ValueMember = "columnid";
                mlt_Function.SelectedIndex = 0;

                SourceTable.Columns.Add("Column01", Type.GetType("System.String"));
                SourceTable.Columns.Add("Column07", Type.GetType("System.Int32"));
                SourceTable.Columns["Column07"].AllowDBNull = true;
                SourceTable.Columns.Add("Column08", Type.GetType("System.Int16"));
                SourceTable.Columns["Column08"].AllowDBNull = true;
                SourceTable.Columns.Add("Column09", Type.GetType("System.Int16"));
                SourceTable.Columns["Column09"].AllowDBNull = true;
                SourceTable.Columns.Add("Column10", Type.GetType("System.String"));
                SourceTable.Columns.Add("Column11", Type.GetType("System.Double"));
                SourceTable.Columns.Add("Column12", Type.GetType("System.Double"));

                SourceTable2.Columns.Add("Column01", Type.GetType("System.String"));
                SourceTable2.Columns.Add("Column07", Type.GetType("System.Int32"));
                SourceTable2.Columns["Column07"].AllowDBNull = true;
                SourceTable2.Columns.Add("Column08", Type.GetType("System.Int16"));
                SourceTable2.Columns["Column08"].AllowDBNull = true;
                SourceTable2.Columns.Add("Column09", Type.GetType("System.Int16"));
                SourceTable2.Columns["Column09"].AllowDBNull = true;
                SourceTable2.Columns.Add("Column10", Type.GetType("System.String"));
                SourceTable2.Columns.Add("Column11", Type.GetType("System.Double"));
                SourceTable2.Columns.Add("Column12", Type.GetType("System.Double"));
                SourceTable2.Columns.Add("Ref", Type.GetType("System.Int32"));
                gridEX1.DataSource = _dtSource;

                SqlDataAdapter Adapter = new SqlDataAdapter("SELECT * from AllHeaders()", ConAcnt);
                Adapter.Fill(DS, "Header");
                mlt_DisBed.DataSource = DS.Tables["Header"];
                mlt_DisBes.DataSource = DS.Tables["Header"];
                mlt_LinAddBed.DataSource = DS.Tables["Header"];
                mlt_LinAddBes.DataSource = DS.Tables["Header"];
                mlt_LinDisBed.DataSource = DS.Tables["Header"];
                mlt_LinDisBes.DataSource = DS.Tables["Header"];
                mlt_SaleBed.DataSource = DS.Tables["Header"];
                mlt_SaleBes.DataSource = DS.Tables["Header"];
                mlt_ValueBed.DataSource = DS.Tables["Header"];
                mlt_ValueBes.DataSource = DS.Tables["Header"];


                Adapter = new SqlDataAdapter("Select ColumnId,Column01,Column02 from Table_045_PersonInfo", ConBase);
                DataTable Person = new DataTable();
                Adapter.Fill(Person);

                gridEX1.DropDowns["Person"].SetDataBinding(Person, "");
                gridEX2.DropDowns["Person"].SetDataBinding(Person, "");

                Adapter = new SqlDataAdapter("Select Column00,Column01,Column02 from Table_030_ExpenseCenterInfo", ConBase);
                DataTable Center = new DataTable();
                Adapter.Fill(Center);
                gridEX1.DropDowns["Center"].SetDataBinding(Center, "");
                gridEX2.DropDowns["Center"].SetDataBinding(Center, "");

                Adapter = new SqlDataAdapter("Select Column00,Column01,Column02 from Table_035_ProjectInfo", ConBase);
                DataTable Project = new DataTable();
                Adapter.Fill(Project);
                gridEX1.DropDowns["Project"].SetDataBinding(Project, "");
                gridEX2.DropDowns["Project"].SetDataBinding(Project, "");

                Adapter = new SqlDataAdapter("Select * from AllHeaders()", ConAcnt);
                DataTable Headers = new DataTable();
                Adapter.Fill(Headers);
                gridEX1.DropDowns["Header_Code"].SetDataBinding(Headers, "");
                gridEX1.DropDowns["Header_Name"].SetDataBinding(Headers, "");
                gridEX2.DropDowns["Header_Code"].SetDataBinding(Headers, "");
                gridEX2.DropDowns["Header_Name"].SetDataBinding(Headers, "");



                mlt_ValueBed.Value = clDoc.Account(8, "Column07");
                mlt_ValueBes.Value = clDoc.Account(8, "Column13");

                //Adapter = new SqlDataAdapter("Select ColumnId,Column01,Column02 from Table_001_PWHRS", ConWare);
                //Adapter.Fill(DS, "Ware");
                //mlt_Ware.DataSource = DS.Tables["Ware"];

                mlt_SaleBed.Select();

                GridEXColumn dateColumn = gridEX1.RootTable.Columns["Column11"];
                GridEXFilterCondition composite = new GridEXFilterCondition();
                GridEXFilterCondition filter1 = new GridEXFilterCondition(dateColumn,
                ConditionOperator.Equal, 0);
                GridEXFilterCondition filter2 = new GridEXFilterCondition(gridEX1.RootTable.Columns["Column12"],
                ConditionOperator.Equal, 0);
                composite.AddCondition(filter1);
                composite.AddCondition(LogicalOperator.And, filter2);
                GridEXFormatCondition fc = new GridEXFormatCondition();
                fc.FilterCondition = composite;
                fc.FormatStyle.ForeColor = Color.Blue;
                gridEX1.RootTable.FormatConditions.Add(fc);
                faDatePicker1.Enabled = true;
                txt_Cover.Text = "سفارشات";
                faDatePicker1.Text = FarsiLibrary.Utils.PersianDate.Now.ToString("0000/00/00");
                PrepareDoc();
                
            }
            catch
            {
            }
        }
             
        private void multiColumnCombo1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && e.KeyChar != 13)
                ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
            else Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void rdb_New_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_New.Checked)
            {
                faDatePicker1.Enabled = true;
                txt_Cover.Text = "سفارشات";
                faDatePicker1.Text = _Date;
            }
            else
            {
                faDatePicker1.Enabled = false;
                txt_Cover.Enabled = false;
            }
        }

        private void rdb_last_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_last.Checked)
            {
                faDatePicker1.Enabled = false;
                txt_Cover.Enabled = false;
                int LastNum = clDoc.LastDocNum();
                txt_LastNum.Text = LastNum.ToString();
                faDatePicker1.Text = clDoc.DocDate( LastNum);
                txt_Cover.Text = clDoc.Cover( LastNum);

            }
            else
            {
                faDatePicker1.Enabled = true;
                txt_Cover.Enabled = true;
                faDatePicker1.Text = FarsiLibrary.Utils.PersianDate.Now.ToString("0000/00/00");
                txt_Cover.Text = null;
            }
        }

        private void txt_To_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txt_To.Text.Trim() != "")
                {
                    clDoc.IsValidNumber(int.Parse(txt_To.Text.Trim()));
                    faDatePicker1.Text = clDoc.DocDate( int.Parse(txt_To.Text.Trim()));
                    txt_Cover.Text = clDoc.Cover( int.Parse(txt_To.Text.Trim()));
                }
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void rdb_TO_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_TO.Checked)
            {
                faDatePicker1.Enabled = false;
                txt_Cover.Enabled = false;

            }
            else
            {
                txt_To.Text = null;
                faDatePicker1.Enabled = true;
                txt_Cover.Enabled = true;
            }
        }

        private void txt_To_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            Class_BasicOperation.isEnter(e.KeyChar);
        }    
        private void PrepareDoc()
        {
            SourceTable.Rows.Clear();
            SourceTable2.Rows.Clear();
            foreach (DataRow item in _dtSource.Rows)
            {

                //********Bed
                SourceTable.Rows.Add(item);
                //*********Bes
                //SourceTable.Rows.Add(item["sarfasl"].ToString());

            }
         
                gridEX1.DataSource = SourceTable;

        }
        private void bt_ExportDoc_Click(object sender, EventArgs e)
        {
            SourceTable2.Rows.Clear();
            if (mlt_ValueBed.Text.All(char.IsDigit) || mlt_ValueBes.Text.All(char.IsDigit))
            { throw new Exception("سرفصل های بهای تمام شده نامعتبر می باشد."); }
            //*********Just Accounting Document
            try
            {
                if (faDatePicker1.Text == string.Empty|| faDatePicker1.Text.Length!=10)
                {
                    throw new Exception("تاریخ را وارد کنید"); bt_ExportDoc.Enabled = true;
                }
                else
                {
                    gridEX1.UpdateData();
                    foreach (Janus.Windows.GridEX.GridEXRow r in gridEX1.GetRows())
                    {
                        if (r.Cells["Column01"].Text.All(char.IsDigit) || r.Cells["Column01"].Value == null || r.Cells["Column01"].Value.ToString().Trim() == "" )
                            throw new Exception("سرفصل بدهکار/بستانکار سطر شماره " + (r.RowIndex + 1) + " مشخص نشده است"); bt_ExportDoc.Enabled = true;
                    }
                    CheckEssentialItems(sender, e);

                    string Message = "آیا مایل به صدور سند حسابداری هستید؟";
                 

                    if (DialogResult.Yes == MessageBox.Show(Message, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                    {
                        Boolean IsDraft = true;
                        int DraftId = 0;

                        if (chkHavale.Checked == true)
                        {
                            IsDraft = false;
                            if (_dtOrder.Rows.Count > 0)
                            {
                                int ok = 1;
                                using (SqlConnection Con = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString))
                                {
                                    Con.Open();

                                    SqlCommand Comm = new SqlCommand(@"IF EXISTS (
                                        SELECT *
                                              FROM   Table170_OrderDetail k
                                              WHERE  k.IdTitle  IN (SELECT toh.IdTitle
                                          FROM   Table160_OrderTitle toh
                                          WHERE  toh.IsClosed = 0--بسته نشده
                                                 AND toh.StausPay = 1--تسويه شده
                                                 AND toh.IsCancel = 0---ابطال نشده
                                                
                                                 AND toh.OrderDate <= '" + faDatePicker1.Text + @"'
                                             AND toh.LastUser = '" + _user + @"')
                                              AND k.ItemCode NOT IN (SELECT Column00
                                                FROM   Table072_MaterialsAnalyze)
                                                           )
                                                            SELECT 0
                                                        ELSE
                                                            SELECT 1", Con);
                                    ok = int.Parse(Comm.ExecuteScalar().ToString());
                                }
                                if (ok == 1)
                                {

                                    ExportDraft();

                                    //if(DraftId>0)
                                    //    Class_BasicOperation.ShowMsg("", " حواله با شماره" + DraftId + " صادر شد", "Information");
                                    IsDraft=true;
                                }
                                else
                                {
                                    Class_BasicOperation.ShowMsg("", "غذایی وجود دارد که آنالیز مواد آن ثبت نشده است", "Information");
                                    return;
                                }
                            }
                        }
                       

                    //    if(IsDraft==true)
                        {
                        //صدور سند
                        if (rdb_New.Checked)
                        {
                            DocNum = clDoc.LastDocNum() + 1;
                            DocID = clDoc.ExportDoc_Header(DocNum,
                                faDatePicker1.Text, txt_Cover.Text, Class_BasicOperation._UserName,69);
                        }
                        else if (rdb_last.Checked)
                        {
                            DocNum = clDoc.LastDocNum();
                            DocID = clDoc.DocID(DocNum);
                        }
                        else if (rdb_TO.Checked)
                        {
                            DocNum = int.Parse(txt_To.Text.Trim());
                            DocID = clDoc.DocID(DocNum);

                        }
                        if (DocID > 0)
                        {
                            gridEX1.UpdateData();
                            using (SqlConnection Con = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString))
                            {
                                
                                Con.Open();
                                SqlCommand Insert950 = new SqlCommand("Insert into Table950_CloseCash values('"
                                    +faDatePicker1.Text
                                    + "',0,'" + _user + "',getdate()); SET @Key=SCOPE_IDENTITY()", Con);
                                SqlParameter Key = new SqlParameter("Key", SqlDbType.Int);
                                Key.Direction = ParameterDirection.Output;
                                Insert950.Parameters.Add(Key);
                                Insert950.ExecuteNonQuery();
                                CloseId = int.Parse(Key.Value.ToString());
                            
                                foreach (GridEXRow item in gridEX1.GetRows())
                                {
                                    string[] _AccInfo = clDoc.ACC_Info(item.Cells["Column01"].Value.ToString());

                                        clDoc.ExportDoc_Detail(DocID, item.Cells["Column01"].Value.ToString(), Int16.Parse(_AccInfo[0].ToString()), _AccInfo[1].ToString(),
                                            _AccInfo[2].ToString(), _AccInfo[3].ToString(), _AccInfo[4].ToString()
                                             , (item.Cells["Column07"].Text.Trim() == "" ? "NULL" : item.Cells["Column07"].Value.ToString()),"",
                                             "", item.Cells["Column10"].Text.Trim(),
                                             (item.Cells["Column12"].Text == "0" ? Convert.ToInt64(Convert.ToDouble(item.Cells["Column11"].Value.ToString())) : 0),
                                             (item.Cells["Column11"].Text == "0" ? Convert.ToInt64(Convert.ToDouble(item.Cells["Column12"].Value.ToString())) : 0), 0, 0, -1,
                                                69,CloseId, _user, 0);

                                }
                                foreach (GridEXRow item in gridEX2.GetRows())
                                {
                                    string[] _AccInfo = clDoc.ACC_Info(item.Cells["Column01"].Value.ToString());

                                    clDoc.ExportDoc_Detail(DocID, item.Cells["Column01"].Value.ToString(), Int16.Parse(_AccInfo[0].ToString()), _AccInfo[1].ToString(),
                                        _AccInfo[2].ToString(), _AccInfo[3].ToString(), _AccInfo[4].ToString()
                                         , (item.Cells["Column07"].Text.Trim() == "" ? "NULL" : item.Cells["Column07"].Value.ToString()), "",
                                         "", item.Cells["Column10"].Text.Trim(),
                                         (item.Cells["Column12"].Text == "0" ? Convert.ToInt64(Convert.ToDouble(item.Cells["Column11"].Value.ToString())) : 0),
                                         (item.Cells["Column11"].Text == "0" ? Convert.ToInt64(Convert.ToDouble(item.Cells["Column12"].Value.ToString())) : 0), 0, 0, -1,
                                            26,Convert.ToInt32( item.Cells["Ref"].Value), _user, 0);

                                }

                                //ذخیره کد هدر سند در جدول 950 رستوران
                                clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table950_CloseCash SET Column02=" + DocID + " WHERE ColumnId=" + CloseId);

                          
                                foreach (DataRow row in _dtOrder.Rows)
                                {
                            
                                //ذخیره کد جدول 950 در جدول سفارش هاو بستن 1 قرار دادن بستن صندوق  و کد حواله در رستوران
                                    clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, @"UPDATE Table160_OrderTitle SET IsClosed=1,CloseCashId=" + CloseId +
                                                                      " where IdTitle=" + row["IdTitle"]);
                                }

                                clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, @"UPDATE Table120_SeatInfo SET SeatActive=0 WHERE SeatPay=1");

                                if (chkHavale.Checked == true)
                                {
                                    if (ArrayDraftNumber != "")
                                    {
                                        if (ArrayDraftNumber.Substring(1, ArrayDraftNumber.Length - 1).ToString().Length > 0)
                                        {

                                            clDoc.RunSqlCommand(Properties.Settings.Default.WHRS, @"UPDATE Table_007_PwhrsDraft set Column07=" + DocID + " where Column01 in (" + ArrayDraftNumber.Substring(1, ArrayDraftNumber.Length - 1).ToString() + ")");

                                        }
                                        Class_BasicOperation.ShowMsg("", "سند حسابداری با شماره " + DocNum + " صادر شد" + Environment.NewLine + "و حواله های زیر برای سفارش ها نیز صادرشد." + ArrayDraftNumber, "Information");
                                    }
                                    else
                                    {
                                        Class_BasicOperation.ShowMsg("", "سند حسابداری با شماره " + DocNum + " صادر شد", "Information");
                                    }
                                }
                                else
                                {
                                    Class_BasicOperation.ShowMsg("", "سند حسابداری با شماره " + DocNum + " صادر شد", "Information");
                                }
                            }
                        }     
                        } 
                            
                            this.DialogResult = DialogResult.Yes;
                    }
                }
            }
            catch (Exception ex)
            {
                if (DocID > 0)
                {
                    clDoc.DeleteDetail_ID(DocID, 69, CloseId);
                }
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
            


        }
        private void ExportDraft()
        {
            int DraftId; string good = string.Empty; bool ok = true;

            ///انتخاب انبارها با توجه به جمع سفارشات و مرجوعی ها
            string selectwhrs = @"SELECT DISTINCT TOP (100) PERCENT dbo.Table072_MaterialsAnalyze.Column04, dbo.Table160_OrderTitle.OrderDate
FROM         dbo.Table170_OrderDetail INNER JOIN
                      dbo.Table072_MaterialsAnalyze ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table072_MaterialsAnalyze.Column09 AND 
                      dbo.Table170_OrderDetail.ItemCode = dbo.Table072_MaterialsAnalyze.Column00 INNER JOIN
                      dbo.Table160_OrderTitle ON dbo.Table170_OrderDetail.IdTitle = dbo.Table160_OrderTitle.IdTitle LEFT OUTER JOIN
                          (SELECT     dbo.Table_955_HeaderMarjoi.IdReturn, dbo.Table_955_HeaderMarjoi.Ref, dbo.Table_1000_MarjoieDetails.MenuGroupCode, 
                                                   dbo.Table_1000_MarjoieDetails.ItemCode, dbo.Table_1000_MarjoieDetails.ItemQty
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn) AS tblReturn ON 
                      dbo.Table170_OrderDetail.IdTitle = tblReturn.Ref AND dbo.Table170_OrderDetail.MenuGroupCode = tblReturn.MenuGroupCode AND 
                      dbo.Table170_OrderDetail.ItemCode = tblReturn.ItemCode where dbo.Table170_OrderDetail.IdTitle in (";
            ///انتخاب لیست سفارشات با توجه به جمع سفارشات و مرجوعی ها
            string selectordersgood = @"SELECT     TOP (100) PERCENT dbo.Table072_MaterialsAnalyze.Column01 AS Good, dbo.Table072_MaterialsAnalyze.Column02 AS Unit, 
                      SUM(dbo.Table072_MaterialsAnalyze.Column03 * dbo.Table170_OrderDetail.ItemQty - ISNULL(tblReturn.ItemQty, 0)) AS Count, 
                      dbo.Table072_MaterialsAnalyze.Column04, dbo.Table160_OrderTitle.OrderDate
FROM         dbo.Table170_OrderDetail INNER JOIN
                      dbo.Table072_MaterialsAnalyze ON dbo.Table170_OrderDetail.MenuGroupCode = dbo.Table072_MaterialsAnalyze.Column09 AND 
                      dbo.Table170_OrderDetail.ItemCode = dbo.Table072_MaterialsAnalyze.Column00 INNER JOIN
                      dbo.Table160_OrderTitle ON dbo.Table170_OrderDetail.IdTitle = dbo.Table160_OrderTitle.IdTitle LEFT OUTER JOIN
                          (SELECT     dbo.Table_955_HeaderMarjoi.IdReturn, dbo.Table_955_HeaderMarjoi.Ref, dbo.Table_1000_MarjoieDetails.MenuGroupCode, 
                                                   dbo.Table_1000_MarjoieDetails.ItemCode, dbo.Table_1000_MarjoieDetails.ItemQty
                            FROM          dbo.Table_955_HeaderMarjoi INNER JOIN
                                                   dbo.Table_1000_MarjoieDetails ON dbo.Table_955_HeaderMarjoi.IdReturn = dbo.Table_1000_MarjoieDetails.IdReturn) AS tblReturn ON 
                      dbo.Table170_OrderDetail.IdTitle = tblReturn.Ref AND dbo.Table170_OrderDetail.MenuGroupCode = tblReturn.MenuGroupCode AND 
                      dbo.Table170_OrderDetail.ItemCode = tblReturn.ItemCode  where dbo.Table170_OrderDetail.IdTitle in ( ";
            foreach (DataRow item1 in _dtOrder.Rows)
            {
                selectwhrs = selectwhrs + item1["IdTitle"].ToString() + ",";
                selectordersgood = selectordersgood + item1["IdTitle"].ToString() + ",";
            }

            selectwhrs = selectwhrs.Substring(0, selectwhrs.Length - 1) + @") GROUP BY dbo.Table072_MaterialsAnalyze.Column04, dbo.Table160_OrderTitle.OrderDate";


            selectordersgood = selectordersgood.Substring(0, selectordersgood.Length - 1) + @"   )  
GROUP BY dbo.Table072_MaterialsAnalyze.Column01, dbo.Table072_MaterialsAnalyze.Column02, dbo.Table072_MaterialsAnalyze.Column04, 
                      dbo.Table160_OrderTitle.OrderDate";

            DataTable whrs = clDoc.ReturnTable(ConRest, selectwhrs);
            DataTable OrderGoods = clDoc.ReturnTable(ConRest, selectordersgood);

            foreach (DataRow item1 in whrs.Rows)
            {


                DataRow[] resultOrderGoods = OrderGoods.Select("Column04=" + item1[0].ToString() + " and OrderDate='" + item1[1].ToString() + "'");


                foreach (DataRow row in resultOrderGoods)
                {
                    //چک باقی مانده کالا

                    if (clDoc.IsGood(row["Good"].ToString()))
                    {
                        float Remain = FirstRemain(int.Parse(row["Good"].ToString()), row["OrderDate"].ToString(), row["Column04"].ToString());

                        if (Remain < float.Parse(row["Count"].ToString()))
                        {
                            throw new Exception("موجودی کالای " + clDoc.ExScalar(ConWare.ConnectionString,
                                "table_004_CommodityAndIngredients", "Column02", "ColumnId",
                                row["Good"].ToString()) + " کمتر از تعداد مشخص شده در نظر گرفته شده برای آنالیز مواد غذایی است");
                        }
                    }

                }

            }

            foreach (DataRow item1 in whrs.Rows)
            {
                DraftId = clDoc.MaxNumber(Properties.Settings.Default.WHRS, "Table_007_PwhrsDraft", "Column01");
                //درج هدر حواله برای هر انبار
                string DraftID = InsertOutid(@"INSERT INTO Table_007_PwhrsDraft  ( column01, column02, column03, column04, column05, column06, column07, column08, column09, column10, column11, column12, column13, column14, 
                      column15, column16, column17, column18, column19, Column20, Column21, Column22, Column23, Column24, Column25, Column26) VALUES ("
                    + DraftId + ",'" + item1[1].ToString() + "'," + item1[0].ToString() + "," + mlt_Function.Value + ",NULL,'" +
                  "حواله بابت سفارش های رستوران" + "',0,'" + _user +
                    "',getdate(),'" + _user + "',getdate(),0,NULL,NULL,0,0,0,0,0,0,0,0,0,null,0,1)", ConWare.ConnectionString, out DraftID);


                DataRow[] resultOrderGoods = OrderGoods.Select("Column04=" + item1[0].ToString() + " and OrderDate='" + item1[1].ToString() + "'");
                try
                {
                    foreach (DataRow row in resultOrderGoods)
                    {


                        clDoc.RunSqlCommand(ConWare.ConnectionString, @"INSERT INTO Table_008_Child_PwhrsDraft(column01, column02, column03, column04, column05, column06, column07, column08, column09, column10, column11, column12, column13, column14, 
                                    column15, column16, column17, column18, column19, column20, column21, column22, column23, column24, column25, column26, column27, column28, column29, 
                                    Column30, Column31, Column32, Column33, Column34, Column35
                                    ) VALUES(" + DraftID + "," + row["Good"].ToString() + "," +
                        row["Unit"].ToString() + ",0,0," + float.Parse(row["Count"].ToString()) + "," +
                       float.Parse(row["Count"].ToString()) + ",0,0,0,0,NULL,NULL,NULL," + 0 + "," + 0
                        + ",'" + Class_BasicOperation._UserName + "',getdate(),'" + Class_BasicOperation._UserName +
                        "',getdate(),NULL,NULL,NULL,0,0,0,0,0,0,NULL,NULL,0,0,0,0)");
                        //درج شماره حواله به ازای هر کالا در سفارش


                    }

                    ArrayDraftNumber = ArrayDraftNumber + "," + DraftId;
                    //محاسبه ارزش مواد اولیه خروجی و ذخیره آن در حواله 
                    SqlDataAdapter goodAdapter = new SqlDataAdapter("Select * from Table_008_Child_PwhrsDraft where Column01=" + DraftID, ConWare);
                    string whrss = clDoc.ExScalar2(ConWare.ConnectionString, @" select column03 from Table_007_PwhrsDraft where columnid=" + DraftID);
                    DataTable Table = new DataTable();
                    goodAdapter.Fill(Table);
                    foreach (DataRow item in Table.Rows)
                    {
                        SqlDataAdapter Adapter = new SqlDataAdapter("EXEC	" + (Class_BasicOperation._WareType ? "[dbo].[PR_00_FIFO]" : "[dbo].[PR_05_AVG]")
                + "   @GoodParameter = " + item["Column02"].ToString() + ", @WareCode = " + whrss, ConWare);
                        DataTable TurnTable = new DataTable();
                        Adapter.Fill(TurnTable);
                        DataRow[] Rows = TurnTable.Select("Kind=2 and ID=" + DraftID + " and DetailID=" + item["Columnid"].ToString());
                        clDoc.RunSqlCommand(ConWare.ConnectionString, "UPDATE Table_008_Child_PwhrsDraft SET  Column15=" + Math.Round(double.Parse(Rows[0]["RemainFee"].ToString()), 4)
                             + " ,Column10=" + Math.Round(double.Parse(Rows[0]["RemainFee"].ToString()), 4) + ", Column16=" + Math.Round(double.Parse(Rows[0]["DTotalPrice"].ToString()), 4) + ", Column11=" + Math.Round(double.Parse(Rows[0]["DTotalPrice"].ToString()), 4) + " where ColumnId=" + item["ColumnId"].ToString());
                    }

                    double TotalValue = double.Parse(clDoc.ExScalar(ConWare.ConnectionString, "Table_008_Child_PwhrsDraft", "ISNULL(SUM(Column16),0)", "Column01", DraftID.ToString()));
               if(TotalValue>0)
               {
                   SourceTable2.Rows.Add((mlt_ValueBed.Text.Trim() != "" ? mlt_ValueBed.Value.ToString() : null), null, null, null, "بهای تمام شده حواله ش" + DraftId, TotalValue, 0, DraftID);
                   SourceTable2.Rows.Add((mlt_ValueBes.Text.Trim() != "" ? mlt_ValueBes.Value.ToString() : null), null, null, null, "بهای تمام شده حواله ش" + DraftId, 0, TotalValue, DraftID);
              
               }
               else if (TotalValue < 0)
               {
                   SourceTable2.Rows.Add((mlt_ValueBed.Text.Trim() != "" ? mlt_ValueBed.Value.ToString() : null), null, null, null, "بهای تمام شده حواله ش" + DraftId, TotalValue, 0, DraftID);
                   SourceTable2.Rows.Add((mlt_ValueBes.Text.Trim() != "" ? mlt_ValueBes.Value.ToString() : null), null, null, null, "بهای تمام شده حواله ش" + DraftId, 0, TotalValue, DraftID);
              
               
               }
                  
                   
                }
                catch (Exception ex)
                {
                    clDoc.RunSqlCommand(Properties.Settings.Default.WHRS, "delete from Table_008_Child_PwhrsDraft where column01=" + DraftID);
                    clDoc.RunSqlCommand(Properties.Settings.Default.WHRS, "delete from Table_007_PwhrsDraft where columnid=" + DraftID);

                    MessageBox.Show(ex.Message);
                }
               

            }
           
          gridEX2.DataSource = SourceTable2;
        }

              
        private void CheckEssentialItems(object sender,EventArgs e)
        {
            if (rdb_last.Checked && txt_LastNum.Text.Trim() != "")
            {
                clDoc.IsFinal(int.Parse(txt_LastNum.Text.Trim()));
            }
            else if (rdb_TO.Checked && txt_To.Text.Trim() != "")
            {
                clDoc.IsValidNumber(int.Parse(txt_To.Text.Trim()));
                clDoc.IsFinal(int.Parse(txt_To.Text.Trim()));
                txt_To_Leave(sender, e);
            }

            foreach (GridEXRow item in gridEX1.GetRows())
            {
                if (item.Cells["Column01"].Text.Trim() == "" || item.Cells["Column10"].Text.Trim() == "")
                    throw new Exception("اطلاعات مورد نیاز جهت صدور سند را کامل کنید");
            }

            if (txt_Cover.Text.Trim() == "" || faDatePicker1.Text.Length!=10)
                throw new Exception("اطلاعات مورد نیاز جهت صدور سند را کامل کنید");
            
        

            //تاریخ قبل از آخرین تاریخ قطعی سازی نباشد
            clDoc.CheckForValidationDate( faDatePicker1.Text);

            //سند اختتامیه صادر نشده باشد
            clDoc.CheckExistFinalDoc();

          

            DataTable TPerson = new DataTable();
            TPerson.Columns.Add("Person", Type.GetType("System.Int32"));
            TPerson.Columns.Add("Account", Type.GetType("System.String"));
            TPerson.Columns.Add("Price", Type.GetType("System.Double"));

            DataTable TAccounts = new DataTable();
            TAccounts.Columns.Add("Account", Type.GetType("System.String"));
            TAccounts.Columns.Add("Price", Type.GetType("System.Double"));

            //Person--Center--Project//
            int? Person = null;
            Int16? Center = null;
            Int16? Project = null;
            TPerson.Rows.Clear();
            TAccounts.Rows.Clear();

            foreach (Janus.Windows.GridEX.GridEXRow item in gridEX1.GetRows())
            {
                Person = null;
                Center = null;
                Project = null;
                if (item.Cells["Column07"].Text.Trim() != "")
                    Person = int.Parse(item.Cells["Column07"].Value.ToString());

                if (item.Cells["Column08"].Text.Trim() != "")
                    Center = Int16.Parse(item.Cells["Column08"].Value.ToString());

                if (item.Cells["Column09"].Text.Trim() != "")
                    Project = Int16.Parse(item.Cells["Column09"].Value.ToString());

                clCredit.All_Controls_Row(item.Cells["Column01"].Value.ToString(), Person, Center, Project, item);

                //**********Check Person Credit************//
                if (item.Cells["Column07"].Text.Trim() != "")
                {
                    if (item.Cells["Column07"].Text.Trim() != "")
                        TPerson.Rows.Add(Int32.Parse(item.Cells["Column07"].Value.ToString()), item.Cells["Column01"].Value.ToString()
                            , (Convert.ToDouble(item.Cells["Column11"].Value.ToString()) == 0 ? Convert.ToDouble(item.Cells["Column12"].Value.ToString()) * -1 :
                            Convert.ToDouble(item.Cells["Column11"].Value.ToString())));
                }
                //**********Check Account's nature****//
                TAccounts.Rows.Add(item.Cells["Column01"].Value.ToString(), (Convert.ToDouble(item.Cells["Column11"].Value.ToString()) == 0 ? Convert.ToDouble(item.Cells["Column12"].Value.ToString()) * -1 :
                            Convert.ToDouble(item.Cells["Column11"].Value.ToString())));
            }

            clCredit.CheckAccountCredit(TAccounts, 0);
            clCredit.CheckPersonCredit(TPerson, 0);

        }
        private void Frm_009_ExportDocInformation_KeyDown(object sender, KeyEventArgs e)
        {
            if (bt_ExportDoc.Enabled && e.Control && e.KeyCode == Keys.S)
                bt_ExportDoc_Click(sender, e);
          
        }   
        private void chk_AggDis_CheckedChanged(object sender, EventArgs e)
        {
            PrepareDoc();
        }
        private void gridEX1_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            if (Control.ModifierKeys != Keys.Control)
                gridEX1.CurrentCellDroppedDown = true;

            try
            {
                if (e.Column.Key == "Column01")
                    Class_BasicOperation.FilterGridExDropDown(sender, "Column01", "ACC_Code", "ACC_Name", gridEX1.EditTextBox.Text, Class_BasicOperation.FilterColumnType.ACCColumn);
                else if (e.Column.Key == "Column07")
                    Class_BasicOperation.FilterGridExDropDown(sender, "Column07", "Column01", "Column02", gridEX1.EditTextBox.Text, Class_BasicOperation.FilterColumnType.Others);

            }
            catch
            {
            }
        } 
        private void gridEX1_CellUpdated(object sender, ColumnActionEventArgs e)
        {
            try
            {
                Class_BasicOperation.GridExDropDownRemoveFilter(sender, "Column01");
                Class_BasicOperation.GridExDropDownRemoveFilter(sender, "Column07");
            }
            catch 
            {
            }
        }
        private void gridEX1_CellEditCanceled(object sender, ColumnActionEventArgs e)
        {
            try
            {
                Class_BasicOperation.GridExDropDownRemoveFilter(sender, "Column01");
                Class_BasicOperation.GridExDropDownRemoveFilter(sender, "Column07");
            }
            catch
            {
            }
        }
        public static string InsertOutid(string CommandText, string connectionstring, out string outid)
        {
            string commandText = CommandText;
            commandText += "; select @outid=scope_identity()";
            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                SqlCommand command = new SqlCommand(commandText, connection);
                SqlParameter sqlp = new SqlParameter();
                sqlp.Direction = ParameterDirection.Output;
                sqlp.ParameterName = "@outid";
                sqlp.SqlDbType = SqlDbType.Int;
                sqlp.Value = "";
                command.Parameters.Add(sqlp);
                try
                {
                    connection.Open();
                    int cnt = command.ExecuteNonQuery();
                    outid = command.Parameters["@outid"].Value.ToString();
                    return outid;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    connection.Close();
                }
            }
        }
        private double ComputeValue(string GoodID, string WareID)
        {
            double Result = 0;
            SqlDataAdapter Adapter = new SqlDataAdapter("EXEC	" + (Class_BasicOperation._WareType ? "[dbo].[PR_00_FIFO]" : "[dbo].[PR_05_AVG]")
                + "   @GoodParameter = " + GoodID + ", @WareCode = " + WareID, ConWare);
            DataTable TurnTable = new DataTable();
            Adapter.Fill(TurnTable);
            if (TurnTable.Rows.Count > 0)
            {
                int RowNumber = int.Parse(TurnTable.Compute("Max(RowNumber)", "").ToString());
                DataRow[] Row = TurnTable.Select("RowNumber=" + RowNumber, "");
                if (Row.Length > 0)
                    return double.Parse(Row[0]["RemainFee"].ToString());
                else
                    return Result;
            }
            else return Result;

        }
        private void chkHavale_CheckedChanged(object sender, EventArgs e)
        {
            if (mlt_ValueBed.Text.All(char.IsDigit) || mlt_ValueBes.Text.All(char.IsDigit))
            { throw new Exception("سرفصل های بهای تمام شده نامعتبر می باشد."); }
            uiPanel1Container.Enabled = true;
          
        }
        private float FirstRemain(int GoodCode,string Date,string Ware)
        {
            using (SqlConnection ConWare = new SqlConnection(Properties.Settings.Default.WHRS))
            {
                ConWare.Open();
                string CommandText = @"SELECT     ISNULL(SUM(InValue) - SUM(OutValue),0) AS Remain
                        FROM         (SELECT     dbo.Table_012_Child_PwhrsReceipt.column02 AS GoodCode, SUM(dbo.Table_012_Child_PwhrsReceipt.column07) AS InValue, 0 AS OutValue, 
                                              dbo.Table_011_PwhrsReceipt.column02 AS Date
                       FROM          dbo.Table_011_PwhrsReceipt INNER JOIN
                                              dbo.Table_012_Child_PwhrsReceipt ON dbo.Table_011_PwhrsReceipt.columnid = dbo.Table_012_Child_PwhrsReceipt.column01
                       WHERE      (dbo.Table_011_PwhrsReceipt.column03 = {0}) AND (dbo.Table_012_Child_PwhrsReceipt.column02 = {1})
                       GROUP BY dbo.Table_012_Child_PwhrsReceipt.column02, dbo.Table_011_PwhrsReceipt.column02
                       UNION ALL
                       SELECT     dbo.Table_008_Child_PwhrsDraft.column02 AS GoodCode, 0 AS InValue, SUM(dbo.Table_008_Child_PwhrsDraft.column07) AS OutValue, 
                                             dbo.Table_007_PwhrsDraft.column02 AS Date
                       FROM         dbo.Table_007_PwhrsDraft INNER JOIN
                                             dbo.Table_008_Child_PwhrsDraft ON dbo.Table_007_PwhrsDraft.columnid = dbo.Table_008_Child_PwhrsDraft.column01
                       WHERE     (dbo.Table_007_PwhrsDraft.column03 = {0}) AND (dbo.Table_008_Child_PwhrsDraft.column02 = {1})
                       GROUP BY dbo.Table_008_Child_PwhrsDraft.column02, dbo.Table_007_PwhrsDraft.column02) AS derivedtbl_1
                       WHERE     (Date <= '{2}')";
                CommandText = string.Format(CommandText, Ware, GoodCode,Date);
                SqlCommand Command = new SqlCommand(CommandText, ConWare);
                return float.Parse(Command.ExecuteScalar().ToString());
            }

        }
//        private float TotalRemain(int GoodCode)
//        {
//            using (SqlConnection Con = new SqlConnection(Properties.Settings.Default.PWHRS))
//            {
//                Con.Open();
//                string CommandText = @"SELECT     ISNULL(SUM(InValue) - SUM(OutValue),0) AS Remain
//                        FROM         (SELECT     dbo.Table_012_Child_PwhrsReceipt.column02 AS GoodCode, SUM(dbo.Table_012_Child_PwhrsReceipt.column07) AS InValue, 0 AS OutValue, 
//                                              dbo.Table_011_PwhrsReceipt.column02 AS Date
//                       FROM          dbo.Table_011_PwhrsReceipt INNER JOIN
//                                              dbo.Table_012_Child_PwhrsReceipt ON dbo.Table_011_PwhrsReceipt.columnid = dbo.Table_012_Child_PwhrsReceipt.column01
//                       WHERE      (dbo.Table_011_PwhrsReceipt.column03 = {0}) AND (dbo.Table_012_Child_PwhrsReceipt.column02 = {1})
//                       GROUP BY dbo.Table_012_Child_PwhrsReceipt.column02, dbo.Table_011_PwhrsReceipt.column02
//                       UNION ALL
//                       SELECT     dbo.Table_008_Child_PwhrsDraft.column02 AS GoodCode, 0 AS InValue, SUM(dbo.Table_008_Child_PwhrsDraft.column07) AS OutValue, 
//                                             dbo.Table_007_PwhrsDraft.column02 AS Date
//                       FROM         dbo.Table_007_PwhrsDraft INNER JOIN
//                                             dbo.Table_008_Child_PwhrsDraft ON dbo.Table_007_PwhrsDraft.columnid = dbo.Table_008_Child_PwhrsDraft.column01
//                       WHERE     (dbo.Table_007_PwhrsDraft.column03 = {0}) AND (dbo.Table_008_Child_PwhrsDraft.column02 = {1})
//                       GROUP BY dbo.Table_008_Child_PwhrsDraft.column02, dbo.Table_007_PwhrsDraft.column02) AS derivedtbl_1
//                       ";
//                CommandText = string.Format(CommandText, mlt_Ware.Value.ToString(), GoodCode);
//                SqlCommand Command = new SqlCommand(CommandText, Con);
//                return float.Parse(Command.ExecuteScalar().ToString());
//            }

//        }
    }
}
