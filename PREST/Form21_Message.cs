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
    public partial class Form21_Message : Form
    {
        string user = null;
        int Dptcd = -1;
        SqlDataAdapter sda;
        DataTable dt;

        public Form21_Message()
        {
            InitializeComponent();
        }
        public Form21_Message(string _user, int _Dptcd)
        {
            InitializeComponent();
            Dptcd = _Dptcd;
            user = _user;
        }
        private void Form21_Message_Load(object sender, EventArgs e)
        {
          // TODO: This line of code loads data into the 'dataSet11_RestaurantSystem.Table945_Sms' table. You can move, or remove it, as needed.
            this.table945_SmsTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table945_Sms);
            if (table945_SmsBindingSource.Count == 0)
            {
                table945_SmsBindingSource.AddNew();
            }
        }

        private void table130_MenuGroupBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.table945_SmsBindingSource.EndEdit();
            this.table945_SmsTableAdapter.Update(this.dataSet11_RestaurantSystem.Table945_Sms);
            this.Close();
        }
    }
}
