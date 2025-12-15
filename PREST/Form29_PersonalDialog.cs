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
    public partial class Form29_PersonalDialog : Form
    {
        public Form29_PersonalDialog()
        {
            InitializeComponent();
        }
        SqlConnection conRest = new SqlConnection(Properties.Settings.Default.FunComplexDBConnectionString);
        Class.Class_Documents clDoc = new Class.Class_Documents();
        String username;
        public Form29_PersonalDialog(string _username)
        {
            InitializeComponent();
            username = _username;
        }
        private void Form29_PersonalDialog_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet11_RestaurantSystem.Table020_UsersInfo' table. You can move, or remove it, as needed.
            this.table020_UsersInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table020_UsersInfo);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (mltUser.SelectedText != "")
            {
              //  DataTable dt = clDoc.ReturnTable(conRest, "SELECT UserScope FROM Table020_UsersInfo WHERE UserName='"+username+"'");

                DataRowView dr = (DataRowView)mltUser.DropDownList.FindItem(mltUser.Value.ToString());
                String scope = dr["UserScope"].ToString();
                clDoc.RunSqlCommand(Properties.Settings.Default.FunComplexDBConnectionString,
                    "UPDATE Table020_UsersInfo SET UserScope='" + scope + "' WHERE UserName='" + username + "'");
                this.Close();
            }
            else
                Class_BasicOperation.ShowMsg("", " کاربری انتخاب نشده است", "Information");
        }

       
    }
}
