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
    public partial class Form22_PublicSetting : Form
    {
        public Form22_PublicSetting()
        {
            InitializeComponent();
        }

        private void Form22_PublicSetting_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet11_RestaurantSystem.Table000_CorpInfo' table. You can move, or remove it, as needed.
            this.table000_CorpInfoTableAdapter.Fill(this.dataSet11_RestaurantSystem.Table000_CorpInfo);
            if(table000_CorpInfoBindingSource.Count==0)
            {
                table000_CorpInfoBindingSource.AddNew();
            }
        }

        private void nvgMenuSave_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.table000_CorpInfoBindingSource.EndEdit();
            this.table000_CorpInfoTableAdapter.Update(this.dataSet11_RestaurantSystem.Table000_CorpInfo);
            this.Close();
        }
    }
}
