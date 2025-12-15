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
    public partial class Form19_PaymentCash : Form
    {
        int _DepartmentCode = -1;
        string _User, _CurrentDate;

        int SanadAuto = 0, SanadTemp = 0;
        int i_GroupCode, i_FeeArticle;
        string i_KolCode, i_MoeinCode, i_TafsiliCode;

        SqlCommand cmdc = new SqlCommand();
        SqlCommandBuilder cb = new SqlCommandBuilder();

        public Form19_PaymentCash()
        {
            InitializeComponent();
        }

        public Form19_PaymentCash(int DepartmentCode,string User)
        {
            InitializeComponent();

            _DepartmentCode = DepartmentCode;
            _User = User;
            _CurrentDate = FarsiLibrary.Utils.PersianDate.Now.ToString().Substring(0,10);
        }

        private void Form19_PaymentCash_Load(object sender, EventArgs e)
        {
            this.table200_FinancialRelationTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table200_FinancialRelation);
            this.table240_AshkhasAccountTableAdapter.Fill(
                this.dataSet11_RestaurantSystem.Table240_AshkhasAccount);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < 48 | e.KeyChar > 57)
                if (e.KeyChar != 8)
                    e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" & textBox1.Text != "0")
            {
                this.view220_MaxAutoNoSanadTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.View220_MaxAutoNoSanad);

                cmdc.Connection = new SqlConnection(
                    Properties.Settings.Default.FunComplexDBConnectionString);

                table200_FinancialRelationBindingSource.Position = 8;

                SanadAuto = Convert.ToInt32(maxAutoTextBox.Text) + 1;
                SanadTemp = Convert.ToInt32(maxTempTextBox.Text) + 1;

                // 1- Daryaft naghd
                //Article 1-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[8].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(textBox1.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _CurrentDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + "," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'دريافت نقد  " +
                    textBox2.Text + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "دريافت / پرداخت نقد" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 2-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[8].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[8].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(textBox1.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _CurrentDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + "," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    comboBox1.SelectedValue.ToString() + ",'پرداخت نقد " +
                    textBox2.Text + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "دريافت / پرداخت نقد" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                MessageBox.Show("فرايند دريافت طی سند شماره " + SanadAuto.ToString() +
                    " انجام شد.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox4.Text != "" & textBox4.Text != "0")
            {
                this.view220_MaxAutoNoSanadTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.View220_MaxAutoNoSanad);

                cmdc.Connection = new SqlConnection(
                    Properties.Settings.Default.FunComplexDBConnectionString);

                table200_FinancialRelationBindingSource.Position = 9;

                SanadAuto = Convert.ToInt32(maxAutoTextBox.Text) + 1;
                SanadTemp = Convert.ToInt32(maxTempTextBox.Text) + 1;

                // 1- Pardakht naghd
                //Article 1-Bedehkar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[9].Cells[2].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[3].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[4].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[5].Value.ToString();

                i_FeeArticle = Convert.ToInt32(textBox4.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _CurrentDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + "," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    "-1" + ",'پرداخت نقد  " +
                    textBox3.Text + "'," + i_FeeArticle + "," + 0 +
                    ",'" + "دريافت / پرداخت نقد" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                //Article 2-Bestankar

                i_GroupCode = Convert.ToInt32(
                    table200_FinancialRelationDataGridView.Rows[9].Cells[6].Value.ToString());
                i_KolCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[7].Value.ToString();
                i_MoeinCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[8].Value.ToString();
                i_TafsiliCode =
                    table200_FinancialRelationDataGridView.Rows[9].Cells[9].Value.ToString();

                i_FeeArticle = Convert.ToInt32(textBox4.Text);

                cmdc.CommandText = "INSERT INTO Table290_SanadAcc (" +
                    "SanadDate,SanadDateTime,SanadSysAutoNo,SanadTempNo,SanadFinalNo," +
                    "GroupCode,KolCode,MoeinCode,TafsiliCode,ShakhsCode,SanadDes,Bedehkar," +
                    "Bestankar,SanadCover,DepartmentCode,UserName)" +
                    "VALUES ('" + _CurrentDate + "','" + DateTime.Now.ToString() + "'," +
                    SanadAuto + "," + SanadTemp + "," + 0 + "," + i_GroupCode + ",'" +
                    i_KolCode + "','" + i_MoeinCode + "','" + i_TafsiliCode + "'," +
                    comboBox2.SelectedValue.ToString() + ",'دريافت نقد " +
                    textBox3.Text + "'," + 0 + "," + i_FeeArticle +
                    ",'" + "دريافت / پرداخت نقد" + "'," + _DepartmentCode + ",'" + _User + "')";

                cmdc.CommandType = CommandType.Text;
                cmdc.Connection.Open();
                cmdc.ExecuteNonQuery();
                cmdc.Connection.Close();

                MessageBox.Show("فرايند پرداخت طی سند شماره " + SanadAuto.ToString() +
                    " انجام شد.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
