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
    public partial class Form24_SettingTransactions : Form
    {
        public Form24_SettingTransactions()
        {
            InitializeComponent();
        }

        private void Form24_SettingTransactions_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet11_RestaurantSystem.Table200_FinancialRelation' table. You can move, or remove it, as needed.
            this.table200_FinancialRelationTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table200_FinancialRelation);
            SqlDataAdapter sda = new SqlDataAdapter(@"SELECT * FROM AllHeaders()", Properties.Settings.Default.PACNT);
            DataTable dtHeader1 = new DataTable();
            sda.Fill(dtHeader1);
            gridEX1.DropDowns["Header1"].DataSource = dtHeader1;
            gridEX1.DropDowns["Header2"].DataSource = dtHeader1;

        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.table200_FinancialRelationBindingSource.EndEdit();
            this.table200_FinancialRelationTableAdapter.Update(dataSet11_RestaurantSystem.Table200_FinancialRelation);
                    
        }

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {

        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

    }
}
