using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RestaurantSystem
{
    public partial class Form23_UserList : Form
    {
        public Form23_UserList()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {

        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void Form23_UserList_Load(object sender, EventArgs e)
        {
            this.table240_AshkhasAccountTableAdapter.Fill(
                    this.dataSet11_RestaurantSystem.Table240_AshkhasAccount);
        }

        private void fillToolStripButton_Click(object sender, EventArgs e)
        {
            

        }

        private void table130_MenuGroupBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.table240_AshkhasAccountBindingSource1.EndEdit();
            this.table240_AshkhasAccountTableAdapter.Update(this.dataSet11_RestaurantSystem.Table240_AshkhasAccount);
            this.Close();
        }

        private void bindingNavigatorDeleteItem_Click_1(object sender, EventArgs e)
        {
            if (BindingNavigator1.BindingSource == table240_AshkhasAccountBindingSource1)
                table240_AshkhasAccountBindingSource1.RemoveCurrent();
            else
                table240_AshkhasAccountBindingSource1.RemoveCurrent();
        }
    }
}
