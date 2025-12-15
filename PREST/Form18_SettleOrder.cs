using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RestaurantSystem
{
    public partial class Form18_SettleOrder : Form
    {
        SqlDataAdapter sda, sdaPcrms;
        

        int _OrderTitleId, _SeatTypeId, _SeatId, _DepartmentCode, _ShakhsCode, _SaleType,
        _ServiceSum, _OrderDiscount, _OrderTax, _OrderCost, _SanadAutoNo = -1,expense;

        Int64 _OrderSum, _OrderNet;
        string _OrderDate, _User;

        int SanadAuto = 0, SanadTemp = 0;
        int i_GroupCode, i_FeeArticle;
        string i_KolCode, i_MoeinCode, i_TafsiliCode;

        SqlCommand cmdc = new SqlCommand();
        SqlCommandBuilder cb = new SqlCommandBuilder();

        public Form18_SettleOrder()
        {
            InitializeComponent();
        }

        public Form18_SettleOrder(
            int OrderTitleId, Int64 OrderSum, string OrderDate, string User, int SeatTypeId,
            int SeatId, int DepartmentCode, int ShakhsCode, int SaleType, int ServiceSum,
             int OrderDiscount, int OrderTax, int OrderCost, Int64 OrderNet,int _expense)
        {
            InitializeComponent();

            _OrderTitleId = OrderTitleId;
            _SeatTypeId = SeatTypeId;
            _SeatId = SeatId;
            _DepartmentCode = DepartmentCode;
            _ShakhsCode = ShakhsCode;
            _SaleType = SaleType;
            _ServiceSum = ServiceSum;
            _OrderDiscount = OrderDiscount;
            _OrderTax = OrderTax;
            _OrderCost = OrderCost;
            _OrderSum = OrderSum;
            _OrderNet = OrderNet;
            _OrderDate = OrderDate;
            _User = User;
            expense = _expense;
        }

        
        private void Form18_SettleOrder_Load(object sender, EventArgs e)
        {
            this.table250_BankNamesTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table250_BankNames);
            this.view220_MaxAutoNoSanadTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.View220_MaxAutoNoSanad);
            this.table200_FinancialRelationTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table200_FinancialRelation);

            

            if (_SaleType == 1)
            {
                chkCash.Checked = false;
                chkCard.Checked = false;
                chkCheque.Checked = false;
                //checkBox3.Enabled = true;
                chkUser.Checked = false;
                txtUser.Text = _OrderNet.ToString();
                txtUser.Focus();
                txtUser.Select();
            }
            else
            {
                txtCash.Text = _OrderNet.ToString();
                txtCash.Focus();
                txtCash.Select();
            }
            lblTotalPrice.Text = _OrderNet.ToString("n0");
            CalcFields();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar < 48 | e.KeyChar > 57)
                if (e.KeyChar != 8)
                    e.Handled = true;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCard.Checked)
            {
                txtCard.ReadOnly = false;
                txtCard.Focus();
                txtCard.SelectAll();
            }
            else
            {
                txtCard.Text = "0";
                txtCard.ReadOnly = true;
            }
        }


        public int SanadAutoNumber
        {
            get
            {
                return (_SanadAutoNo);
            }
        }

        public void InsertIntoSanad()
        {
            if (maxAutoTextBox.Text == "")
                maxAutoTextBox.Text = "0";
            if (maxTempTextBox.Text == "")
                maxTempTextBox.Text = "0";

            SanadAuto = Convert.ToInt32(maxAutoTextBox.Text) + 1;
            SanadTemp = Convert.ToInt32(maxTempTextBox.Text) + 1;

            _SanadAutoNo = SanadAuto;

            // 1- Foroshe naghd
            if (chkCash.Checked & txtCash.Text!="0")
            {
                //Article 1-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[0].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCash.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,"+
                    "SanadDes,Bedehkar,Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش نقد از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 2-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[0].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[0].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCash.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش نقد از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }


            // 2- Foroshe Card
            if (chkCard.Checked & txtCard.Text != "0")
            {
                //Article 3-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[2].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCard.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش با کارت از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 4-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[2].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[2].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCard.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش باکارت از محل فاکتورهای واحد " + _OrderTitleId.ToString() +
                    " واحد" + _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }

            //3-Forosh Etebari
            if (chkUser.Checked & txtUser.Text != "0")
            {
                //Article 5-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[3].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtUser.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    _ShakhsCode + ",'بابت فروش اعتباری از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 6-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[3].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[3].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtUser.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش اعتباری از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }

            //4-Forosh cheki
            if (chkCheque.Checked & txtCheque.Text != "0")
            {
                //Article 7-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[1].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCheque.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش به صورت چک از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 8-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[1].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[1].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCheque.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش به صورت چک از محل فاکتورهای " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }

            //5-Takhfifat Forosh
            if (_OrderDiscount>0)
            {
                //Article 9-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[4].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[5].Value.ToString();

                i_FeeArticle = _OrderDiscount;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت تخفيفات فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 10-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[4].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[4].Cells[9].Value.ToString();

                i_FeeArticle = _OrderDiscount;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت تخفيفات فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }


            //6-Service Forosh
            if (_ServiceSum>0)
            {
                //Article 11-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[5].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[5].Value.ToString();

                i_FeeArticle = _ServiceSum;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت سرويس فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 12-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[5].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[5].Cells[9].Value.ToString();

                i_FeeArticle = _ServiceSum;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت سرويس فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }


            //7-Cost Of Forosh
            if (_OrderCost > 0)
            {
                //Article 13-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[6].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[5].Value.ToString();

                i_FeeArticle = _OrderCost;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت قيمت تمام شده فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 14-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[6].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[6].Cells[9].Value.ToString();

                i_FeeArticle = _OrderCost;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت قيمت تمام شده فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }

            //8-Tax Forosh
            if (_OrderTax > 0)
            {
                //Article 15-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[7].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[5].Value.ToString();

                i_FeeArticle = _OrderTax;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت ماليات فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 16-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[7].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[7].Cells[9].Value.ToString();

                i_FeeArticle = _OrderTax;

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت ماليات فروش از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
            }
            //9-Forosh Carte Etebari
            if (chkCreditCard.Checked & txtCreditCard.Text != "0" & txtCreditCode.Text != "")
            {
                //Article 17-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[11].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtCreditCard.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    _ShakhsCode + ",'بابت فروش کارت اعتباری از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

               
                //Article 18-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[11].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[11].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(txtUser.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "SanadAccAcount,GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _OrderDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + ",null," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'بابت فروش کارت اعتباری از محل فاکتورهای واحد " +
                    _DepartmentCode.ToString() + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "فروش روزانه" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();
                //Insert row to Pcrms
                SqlCommand cmdcPcrms = new SqlCommand();
                cmdcPcrms.Connection = new SqlConnection(Properties.Settings.Default.PCRMS);
                String s = @"INSERT INTO Table_10_CardTransaction (" +
                    "Column00,Column01,Column02,Column03,Column04,Column05," +
                    "Column06,Column08)" +
                    "VALUES ('" + txtCreditCode.Text + "','" + _OrderDate + "',5,'خرید از رستوران'," + (expense + "," + txtCreditCard.Text) + 
                    ",0,'" + _User + "')";
                cmdcPcrms.CommandText = s;
                
                cmdcPcrms.CommandType = CommandType.Text;
                cmdcPcrms.Connection.Open();
                cmdcPcrms.ExecuteNonQuery();
                cmdcPcrms.Connection.Close();
            }
        }

        public void InsertIntoReciveBills()
        {
            //17-Asnad Daryaftani

            i_FeeArticle = Convert.ToInt32(txtCheque.Text);

            cmdc.CommandText = "INSERT INTO Table285_ImpExpBills (" +
                "BillStatusCode,BillReciveDate,BankId,BankBranchCode,AccountNo," +
                "ChequeNumber,ChequeAmount,FinalDate,AccBed,GroupCodeBed,KolCodeBed,MoeinCodeBed," +
            "TafsiliCodeBed,ShakhsCodeBed,AccBes,GroupCodeBes,KolCodeBes,MoeinCodeBes," +
            "TafsiliCodeBes,ShakhsCodeBes,ChequeStatusCode,SanadAutoNo,RegDateTime,UserName)" +
                " VALUES (1,'" + _OrderDate + "'," + cmbBank.SelectedValue.ToString() + ",'" +
                txtBankCode.Text + "','" + txtBankNum.Text + "'," + txtChequeNum.Text + "," +
                i_FeeArticle + ",'" + maskDate.Text + "','" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[10].Value.ToString() + "',"+
                table200_FinancialRelationDataGridView.Rows[1].Cells[2].Value.ToString() + ",'" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[3].Value.ToString() + "','" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[4].Value.ToString() + "','" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[5].Value.ToString() + "',-1,'" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[11].Value.ToString() + "'," +
                table200_FinancialRelationDataGridView.Rows[1].Cells[6].Value.ToString() + ",'" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[7].Value.ToString() + "','" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[8].Value.ToString() + "','" +
                table200_FinancialRelationDataGridView.Rows[1].Cells[9].Value.ToString() + "',-1," +
                "1," + _SanadAutoNo + ",'" + DateTime.Now.ToString() + "','" + _User + "')";

            cmdc.CommandType = CommandType.Text;
            cmdc.Connection.Open();
            cmdc.ExecuteNonQuery();
            cmdc.Connection.Close();
        }

        public void InsertIntoSeatInfo()
        {
            cmdc.CommandText = "UPDATE Table120_SeatInfo SET SeatActive = " +
                                0 + " WHERE (SeatTypeId = " + _SeatTypeId +
                                ") and (SeatNo = " + _SeatId + ")";

            cmdc.CommandType = CommandType.Text;
            cmdc.Connection.Open();
            cmdc.ExecuteNonQuery();
            cmdc.Connection.Close();
        }

       
        private void CalcFields()
        {
            if (txtCash.Text == "")
                txtCash.Text = "0";
            if (txtCard.Text == "")
                txtCard.Text = "0";
            if (txtUser.Text == "")
                txtUser.Text = "0";
            if (txtCheque.Text == "")
                txtCheque.Text = "0";
            if (txtCreditCard.Text == "")
                txtCreditCard.Text = "0";
            label9.Text = (
                Convert.ToInt64(lblTotalPrice.Text) - (
                Convert.ToInt64(txtCash.Text) +
                Convert.ToInt64(txtCreditCard.Text) +
                Convert.ToInt64(txtCard.Text) +
                Convert.ToInt64(txtUser.Text) +
                Convert.ToInt64(txtCheque.Text))).ToString();
        }

        private bool FinalCheckData()
        {
            if (label9.Text == "0")
            {
                if (chkCheque.Checked)
                {
                    if (maskDate.Text != null &
                        txtChequeNum.Text != "" & txtBankNum.Text != "" & txtBankCode.Text != "")
                        return true;
                    else
                        return false;
                }
                else
                    return true;
            }
            else
                return false;
        }

        private void MoeinTafsiliNull()
        {
            if (i_MoeinCode == null)
                i_MoeinCode = "";
            if (i_TafsiliCode == null)
                i_TafsiliCode = "";
        }

        private void nvgPay_Click(object sender, EventArgs e)
        {
            if (FinalCheckData())
            {
                cmdc.Connection = new SqlConnection(
                Properties.Settings.Default.FunComplexDBConnectionString);

                InsertIntoSanad();

                if (chkCheque.Checked)
                {
                    InsertIntoReciveBills();
                }

                InsertIntoSeatInfo();

                MessageBox.Show("فرايند تسويه طی سند حسابداری اتوماتيک به شماره " +
                    _SanadAutoNo.ToString() + " انجام شد");

                this.Close();
            }
            else
                MessageBox.Show("مقادير وارد شده صحيح نيست");
        }

        private void chkCreditCard_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCreditCard.Checked)
            {
                txtCreditCard.ReadOnly = false;
                txtCreditCode.ReadOnly = false;
                picCreditCard.Enabled = true;
                txtCreditCard.Focus();
                txtCreditCard.SelectAll();
            }
            else
            {
                txtCard.Text = "0";
                txtCard.ReadOnly = true;
                txtCreditCode.ReadOnly = true;
                picCreditCard.Enabled = false;
            }
        }

        private void chkCheque_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCheque.Checked)
            {
                txtCheque.ReadOnly = false;
                cmbBank.ReadOnly = false;
                txtChequeNum.ReadOnly = false;
                txtBankCode.ReadOnly = false;
                txtBankNum.ReadOnly = false;
                maskDate.ReadOnly = false;
                txtCheque.Focus();
                txtCheque.SelectAll();
            }
            else
            {
                txtCheque.Text = "0";
                txtCheque.ReadOnly = true;
                cmbBank.ReadOnly = true;
                txtChequeNum.ReadOnly = true;
                txtBankCode.ReadOnly = true;
                txtBankNum.ReadOnly = true;
                maskDate.ReadOnly = true;

            }
        }

        private void chkCash_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCash.Checked)
            {
                txtCash.ReadOnly = false;
                txtCash.Focus();
                txtCash.SelectAll();
            }
            else
            {
                txtCash.Text = "0";
                txtCash.ReadOnly = true;
            }
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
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

        private void txtCheque_TextChanged(object sender, EventArgs e)
        {
            CalcFields();
        }

        private void chkUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUser.Checked)
            {
                txtUser.ReadOnly = false;
                txtUser.Focus();
                txtUser.SelectAll();
            }
            else
            {
                txtUser.Text = "0";
                txtUser.ReadOnly = true;
            }
        }

        private void picCreditCard_Click(object sender, EventArgs e)
        {
            
                if (txtCreditCode.Text != "")
                {
                    sda = new SqlDataAdapter(@"SELECT * FROM Table_05_Card WHERE Column00='" + txtCreditCode.Text + "'", Properties.Settings.Default.PCRMS);
                    DataTable dtCard = new DataTable();
                    sda.Fill(dtCard);
                    if (dtCard.Rows.Count > 0)
                    {
                        int lowCredit = Convert.ToInt32(dtCard.Rows[0]["Column08"].ToString());
                        sdaPcrms = new SqlDataAdapter(@"Select SUM(column05)-ISNULL(SUM(column06), 0 ) as supply from Table_10_CardTransaction where Column00='" + txtCreditCode.Text + "'", Properties.Settings.Default.PCRMS);
                        DataTable dtSupply = new DataTable();
                        sdaPcrms.Fill(dtSupply);
                        int supply = Convert.ToInt32(dtSupply.Rows[0]["supply"].ToString());
                        int price=supply - lowCredit;
                        if (price <= 0)
                            lblCreditAllow.Text = "اعتبار کافی نیست.";
                        else
                            lblCreditAllow.Text =""+price ;
                    }
                    else
                        MessageBox.Show("مشتری برای این کارت ثبت نشده است.");
                }
                else
                    MessageBox.Show("کد دریافت نشد.");
           
        }

        private void lblTotalPrice_TextChanged(object sender, EventArgs e)
        {
            //String s = lblTotalPrice.Text;
            //lblTotalPrice.Text = Class_BasicOperation.Rial(Convert.ToInt64(s));
        }


    }
}