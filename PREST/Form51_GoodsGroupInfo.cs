using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StoreSystem
{
    public partial class Form51_GoodsGroupInfo : Form
    {
        int _DprtmntCd = -1;
        string _User = "";

        public Form51_GoodsGroupInfo()
        {
            InitializeComponent();
        }

        public Form51_GoodsGroupInfo(int DepartmentCode,string User)
        {
            InitializeComponent();
            _DprtmntCd = DepartmentCode;
            _User = User;
        }

        private void table520_MainGroupsBindingNavigatorSaveItem_Click(
            object sender, EventArgs e)
        {
            this.Validate();
            this.table520_MainGroupsBindingSource.EndEdit();
            this.table525_SubGroupsBindingSource.EndEdit();
            this.table530_GoodsInfoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet51_StoreSystem);
        }

        private void Form51_GoodsGroupInfo_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage =
                InputLanguage.FromCulture(new System.Globalization.CultureInfo("Fa-IR"));
            try
            {
                this.table040_DepartmentInfoTableAdapter.Fill(
                    this.dataSet51_StoreSystem.Table040_DepartmentInfo);
                this.table510_CountUnitTableAdapter.Fill(
                    this.dataSet51_StoreSystem.Table510_CountUnit);

                this.table520_MainGroupsTableAdapter.Fill(
                    this.dataSet51_StoreSystem.Table520_MainGroups);
                this.table525_SubGroupsTableAdapter.Fill(
                    this.dataSet51_StoreSystem.Table525_SubGroups);
                this.table530_GoodsInfoTableAdapter.Fill(
                    this.dataSet51_StoreSystem.Table530_GoodsInfo);
            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }

            toolStripComboBox1.ComboBox.DataSource =
                this.dataSet51_StoreSystem.Tables["Table530_GoodsInfo"];
            toolStripComboBox1.ComboBox.ValueMember = "GoodsCode";
            toolStripComboBox1.ComboBox.DisplayMember = "GoodsName";
        }

        private void goodsUnitPriceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 & e.KeyChar != 8 & e.KeyChar!=46) | (e.KeyChar > 57))
                    e.Handled = true;
        }

        private void dataPublicCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (dataPublicCheckBox.Checked)
            {
                comboBox2.Enabled = false;
                departmentCodeTextBox.Text = "-1";
            }
            else if (!dataPublicCheckBox.Checked)
                comboBox2.Enabled = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                forSaleCheckBox.Checked = true;
            }
            else if (radioButton2.Checked)
            {
                forSaleCheckBox.Checked = false;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                tax3PercentCheckBox.Checked = true;
            }
            else if (radioButton4.Checked)
            {
                tax3PercentCheckBox.Checked = false;
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            table530_GoodsInfoBindingSource.AddNew();
        }

        private void gridEX1_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (gridEX1.Col == 2)
            {
                if (gridEX1.GetValue(2).ToString() == "False")
                    gridEX1.SetValue(3, _DprtmntCd);
                else if (gridEX1.GetValue(2).ToString() == "True")
                    gridEX1.SetValue(3, -1);
            }
        }

        private void gridEX2_CellValueChanged(
            object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (gridEX1.Col == 3)
            {
                if (gridEX1.GetValue(3).ToString() == "False")
                    gridEX1.SetValue(4, _DprtmntCd);
                else if (gridEX1.GetValue(3).ToString() == "True")
                    gridEX1.SetValue(4, -1);
            }
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("آیا برای حذف رکورد جاری مطمئن هستيد؟",
            "هشدار", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    table530_GoodsInfoBindingSource.RemoveCurrent();
                }
                catch (Exception er)
                {
                    MessageBox.Show(er.Message);
                }
            }
        }

        private void Form51_GoodsGroupInfo_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("آیا تغییرات ذخیره شوند؟",
            "هشدار", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.table520_MainGroupsBindingSource.EndEdit();
                    this.table525_SubGroupsBindingSource.EndEdit();
                    this.table530_GoodsInfoBindingSource.EndEdit();
                    this.tableAdapterManager.UpdateAll(this.dataSet51_StoreSystem);
                }
                catch (Exception er)
                {
                    MessageBox.Show(er.Message);
                }
            }
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            int foundMGroup = -1, foundSGroup = -1, foundGood = -1;
            for (int i = 0; i < table520_MainGroupsBindingSource.Count; i++)
            {
                table520_MainGroupsBindingSource.Position = i;

                for (int j = 0; j < table525_SubGroupsBindingSource.Count; j++)
                {
                    table525_SubGroupsBindingSource.Position = j;

                    for (int k = 0; k < table530_GoodsInfoBindingSource.Count; k++)
                    {
                        table530_GoodsInfoBindingSource.Position = k;
                        if (toolStripComboBox1.ComboBox.Text ==
                            goodsNameTextBox.Text)
                        {
                            foundMGroup = i;
                            foundSGroup = j;
                            foundGood = k;
                            return;
                        }
                    }
                }

                table520_MainGroupsBindingSource.Position = foundMGroup;
                table525_SubGroupsBindingSource.Position = foundSGroup;
                table530_GoodsInfoBindingSource.Position = foundGood;
            }
        }
    }
}
