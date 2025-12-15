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
    public partial class Form27_Tax : Form
    {
        Class.Class_Documents ClDoc = new Class.Class_Documents();
        SqlConnection ConRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        public Form27_Tax()
        {
            InitializeComponent();
        }

        private void nvgMenuSave_Click(object sender, EventArgs e)
        {
            ClDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString, "UPDATE Table150_ServicingType SET ServiceRate="+txtTax.Text+" WHERE ServicingCode=-1");
            MessageBox.Show("مالیات ذخیره شد");
            this.Close();
        }

        private void Form27_Tax_Load(object sender, EventArgs e)
        {
            DataTable dt = ClDoc.ReturnTable(ConRest, "SELECT ServiceRate FROM Table150_ServicingType WHERE ServicingCode=-1");
            txtTax.Text = dt.Rows[0]["ServiceRate"].ToString();
        }
    }
}
