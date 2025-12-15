using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using RestaurantSystem.Class;

namespace RestaurantSystem
{
    public partial class Form03_Persons : Form
    {
        bool _Del = false  ;
        public bool Rest=false;
        Class.DeleteRelatedInfo CheckRelation = new Class.DeleteRelatedInfo();
        SqlConnection ConBase = new SqlConnection(Properties.Settings.Default.BASE);
        SqlConnection ConMain=new SqlConnection(Properties.Settings.Default.MAIN);
        SqlConnection ConBank = new SqlConnection(Properties.Settings.Default.BANK);
        SqlConnection ConSale= new SqlConnection(Properties.Settings.Default.SALE);
        SqlConnection ConPACNT = new SqlConnection(Properties.Settings.Default.ACNT);
        public string Code, Name, Tell, Mobile, Address;
        Class.Class_Documents clDoc = new Class.Class_Documents();
        Class_UserScope UserScope = new Class_UserScope();


        public Form03_Persons(bool Del)
        {
            InitializeComponent();
            _Del = Del;
        }
        public Form03_Persons()
        {
            InitializeComponent();
            
        }
        public Form03_Persons(bool Del,string ConnectionString)
        {
            InitializeComponent();
            _Del = Del;
            Class_ChangeConnectionString.CurrentConnection = ConnectionString;
        }
        private void Form03_Persons_Load(object sender, EventArgs e)
        {
            try
            {
                this.table_040_PersonGroupsTableAdapter.Fill(this.dataSet01_BasicInfo.Table_040_PersonGroups);
                this.table_045_PersonInfoTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonInfo);
                this.table_045_PersonScopeTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonScope);

                this.table_045_PersonInfoBindingSource.MoveLast();
                ////
                this.table_060_ProvinceInfoTableAdapter.Fill(this.dataSet01_BasicInfo.Table_060_ProvinceInfo);
                this.table_065_CityInfoTableAdapter.Fill(this.dataSet01_BasicInfo.Table_065_CityInfo);
                this.table_160_StatesTableAdapter.Fill(this.dataSet01_BasicInfo.Table_160_States);

                gridEX1.DropDowns["Province"].DataSource = table_060_ProvinceInfoBindingSource;
                gridEX1.DropDowns["City"].DataSource = table_065_CityInfoBindingSource;
                gridEX1.DropDowns["State"].DataSource = table_160_StatesBindingSource;

                SqlDataAdapter Adapter = new SqlDataAdapter("Select Column00,Column01 from Table_040_PersonGroups", ConBase);
                DataTable Group = new DataTable();
                Adapter.Fill(Group);
                gridEX1.DropDowns["Member"].SetDataBinding(Group, "");

                Adapter = new SqlDataAdapter("Select Column00 from Table_010_UserInfo where Column05=" + Class_BasicOperation._OrgCode + " and Column06='" + Class_BasicOperation._Year + "'", ConMain);
                DataTable UsersTable = new DataTable();
                Adapter.Fill(UsersTable);
                mlt_Users.DataSource = UsersTable;
                chek_Peyk.Checked = false;
                //mlt_BankName.DataSource = clDoc.ReturnTable(ConBank, "Select * from Table_010_BankNames");
                //mlt_SaleType.DataSource = clDoc.ReturnTable(ConBase, "Select ColumnId,Column01,Column02 from Table_002_SalesTypes");
                //mlt_ClubId.DataSource = clDoc.ReturnTable(ConBase, "Select ColumnId,Column03 as Column02 from Table_215_CustomerClub");
                //try
                //{
                //    mlt_Gride.DataSource = clDoc.ReturnTable(ConSale, "Select * from Table_000_Class");
                //}
                //catch { }
               
                this.table_045_PersonInfoBindingSource_PositionChanged(sender, e);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message.ToString()); }

        }

        private void bt_New_Click(object sender, EventArgs e)
        {
            try
            {
                Class_UserScope UserScope = new Class_UserScope();

                //if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column08", 180))
                //{
                   


                this.table_045_PersonInfoBindingSource.AddNew();
                txt_Code.Text = dataSet01_BasicInfo.Tables["Table_045_PersonInfo"].Compute("Max(Column01)+1", null).ToString();
                rdb_Righful.Checked = true;
                rdb_Active_CheckedChanged(sender, e);
                rdb_Inactive_CheckedChanged(sender, e);
                txt_FirstName.Focus();
                //ChkPersonel.Checked = false;
                //}
                //else
                //    Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
          
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }

        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            try
            {
                 Class_UserScope UserScope = new Class_UserScope();

                 //if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column08", 181))
                 //{

                     //if (!chk_General.Checked && cmb_Scope.Text.Trim() == "")
                     //    throw new Exception("گروه شخص را مشخص کنید");

                     //cmb_Scope.UpdateValueDataSource();
                     this.table_045_PersonInfoBindingSource.EndEdit();
                     this.table_045_PersonInfoTableAdapter.Update(dataSet01_BasicInfo.Table_045_PersonInfo);
                     this.table_045_PersonScopeBindingSource.EndEdit();
                     this.table_045_PersonScopeTableAdapter.Update(dataSet01_BasicInfo.Table_045_PersonScope);


                     DataTable Table = clDoc.ReturnTable(ConBase, "Select ColumnId,Column01,Column02,Column04,Column05,Column09,Column07,Column06,Column13,Column19 from Table_045_PersonInfo where Column135=1 and Column136 is null");
                     for (int i = 0; i < Table.Rows.Count; i++)
                     {
                         try
                         {
                             using (SqlConnection Con = new SqlConnection(Properties.Settings.Default.BASE))
                             {
                                 Con.Open();
                                 SqlParameter Key = new SqlParameter("Key", SqlDbType.Int);
                                 Key.Direction = ParameterDirection.Output;
                                 SqlCommand Insert = new SqlCommand(@"INSERT INTO Table_215_CustomerClub (Column01,Column02,Column03,Column04,Column05,Column07,Column08,Column09,Column13)
                                  VALUES (" + Table.Rows[i]["Column01"].ToString() + "," +
                                           (Table.Rows[i]["Column04"].ToString().Trim() == "" ? "'" + Table.Rows[i]["Column02"].ToString() + "'" : "'" + Table.Rows[i]["Column04"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column05"].ToString().Trim() == "" ? "'" + Table.Rows[i]["Column02"].ToString() + "'" : "'" + Table.Rows[i]["Column05"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column19"].ToString().Trim() == "" ? "'" + Table.Rows[i]["Column01"].ToString() + "'" : "'" + Table.Rows[i]["Column19"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column07"].ToString().Trim() == "" ? "NULL" : "'" + Table.Rows[i]["Column07"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column09"].ToString().Trim() == "" ? "NULL" : "'" + Table.Rows[i]["Column09"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column06"].ToString().Trim() == "" ? "NULL" : "'" + Table.Rows[i]["Column06"].ToString() + "'") + "," +
                                           (Table.Rows[i]["Column13"].ToString().Trim() == "" ? "NULL" : "'" + Table.Rows[i]["Column13"].ToString() + "'") + "," +
                                           Table.Rows[i]["ColumnId"].ToString() + "); SET @Key=SCOPE_IDENTITY()", Con);
                                 Insert.Parameters.Add(Key);
                                 Insert.ExecuteNonQuery();
                                 clDoc.RunSqlCommand(ConBase.ConnectionString, "UPDATE Table_045_PersonInfo set Column136=" +
                                            @Key.Value.ToString() + " where ColumnId=" + Table.Rows[i]["ColumnId"].ToString());
                             }
                         }
                         catch { }
                     }

                     int Pos = table_045_PersonInfoBindingSource.Position;
                  
                  //   table_045_PersonInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_045_PersonInfo);
                     //mlt_ClubId.DataSource = clDoc.ReturnTable(ConBase, "Select ColumnId,Column03 as Column02 from Table_215_CustomerClub");
               
                     table_045_PersonInfoBindingSource.Position = Pos;
                    // table_045_PersonInfoBindingSource.MoveLast();

                     Class_BasicOperation.ShowMsg("", "اطلاعات ذخیره شد", Class_BasicOperation.MessageType.Information);
                 //}
                 //else
                 //    Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
          
            }
            catch (System.Data.SqlClient.SqlException es)
            {
                if (!es.Message.StartsWith("Object reference not set to an instance of an object."))

                    Class_BasicOperation.CheckSqlExp(es, "Form03_Person");
            }
            catch (Exception ex)
            {
                if (!ex.Message.StartsWith("Object reference not set to an instance of an object."))

                    Class_BasicOperation.CheckExceptionType(ex, "Form03_Person");

            }
        }

        private void bt_Del_Click(object sender, EventArgs e)
        {
            //if (_Del)
            //{
                    if (DialogResult.Yes == MessageBox.Show("آیا مایل به حذف این شخص هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                    {
                        try
                        {
                            DataTable dtCheck = clDoc.ReturnTable(ConPACNT, @"select tbl.*,
PERP_MAIN.dbo.Table_000_OrgInfo.Column01  as  CompName,
PERP_MAIN.dbo.Table_000_OrgInfo.Column00 as Codecomp from (
 SELECT name,SUBSTRING(Name,7,(CHARINDEX('_',Name,7)-7)) as code 
  FROM sys.databases where name Like 'PACNT_%' ) as tbl left outer join PERP_MAIN.dbo.Table_000_OrgInfo
 on PERP_MAIN.dbo.Table_000_OrgInfo.ColumnId=code
 where code="+Class_BasicOperation._OrgCode+"");
                            if (dtCheck.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dtCheck.Rows)
                                {
                                    CheckRelation.PersonInSanad(int.Parse(
                                            ((DataRowView)this.table_045_PersonInfoBindingSource.CurrencyManager.Current)["ColumnId"].ToString())
                                            , dr[0].ToString());
                                }
                            }
                            SqlConnection ConSale = new SqlConnection(Properties.Settings.Default.SALE);
                            if(clDoc.ReturnTable(ConBase,"  select db_id('"+ConSale.Database+"')").Rows[0][0].ToString().Trim()!="")
                                clDoc.RunSqlCommand(Properties.Settings.Default.SALE, "Delete from Table_001_CustomerAdditionalInformation where Column01="
                                    + ((DataRowView)this.table_045_PersonInfoBindingSource.CurrencyManager.Current)["ColumnId"].ToString());


                            this.table_045_PersonInfoBindingSource.RemoveCurrent();
                            this.table_045_PersonInfoBindingSource.EndEdit();
                            this.table_045_PersonInfoTableAdapter.Update(dataSet01_BasicInfo.Table_045_PersonInfo);
                            Class_BasicOperation.ShowMsg("", "شخص مورد نظر حذف گردید", Class_BasicOperation.MessageType.Information);
                        }
                        catch (Exception ex)
                        {
                            Class_BasicOperation.CheckExceptionType(ex, this.Name);
                        }

                    }
            //}
            //else Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان حذف اطلاعات را ندارید", Class_BasicOperation.MessageType.Warning);
        }

        private void bindingNavigatorMoveLastItem1_Click(object sender, EventArgs e)
        {
            try
            {
                this.table_045_PersonInfoBindingSource.EndEdit();
                //if (!chk_General.Checked && cmb_Scope.Text.Trim() == "")
                //    throw new Exception("گروه شخص را مشخص کنید");
                this.table_045_PersonInfoBindingSource.MoveLast();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void bindingNavigatorMoveNextItem1_Click(object sender, EventArgs e)
        {
            try
            {
                this.table_045_PersonInfoBindingSource.EndEdit();
                //if (!chk_General.Checked && cmb_Scope.Text.Trim() == "")
                //    throw new Exception("گروه شخص را مشخص کنید");
                this.table_045_PersonInfoBindingSource.MoveNext();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void bindingNavigatorMovePreviousItem1_Click(object sender, EventArgs e)
        {
            try
            {
                this.table_045_PersonInfoBindingSource.EndEdit();
                //if (!chk_General.Checked && cmb_Scope.Text.Trim() == "")
                //    throw new Exception("گروه شخص را مشخص کنید");
                this.table_045_PersonInfoBindingSource.MovePrevious();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void bindingNavigatorMoveFirstItem1_Click(object sender, EventArgs e)
        {
            try
            {
                this.table_045_PersonInfoBindingSource.EndEdit();
                //if (!chk_General.Checked && cmb_Scope.Text.Trim() == "")
                //    throw new Exception("گروه شخص را مشخص کنید");
                this.table_045_PersonInfoBindingSource.MoveFirst();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void txt_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void rdb_Righful_KeyPress(object sender, KeyPressEventArgs e)
        {
            Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void rdb_Righful_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_Righful.Checked)
            {
                rdb_Legal.Checked = false;
                txt_Name.ReadOnly = true;
                txt_FirstName.ReadOnly = false;
                txt_LastName.ReadOnly = false;
            }
            else
            {
                rdb_Legal.Checked = true;
                txt_Name.ReadOnly = false;
                txt_FirstName.ReadOnly = true;
                txt_LastName.ReadOnly = true;
            }
        }

        private void rdb_Legal_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_Legal.Checked)
            {
                rdb_Righful.Checked = false;
                txt_Name.ReadOnly = false;
                txt_FirstName.ReadOnly = true;
                txt_LastName.ReadOnly = true;
            }
            else
            {
                rdb_Righful.Checked = true;
                txt_Name.ReadOnly = true;
                txt_FirstName.ReadOnly = false;
                txt_LastName.ReadOnly = false;
            }
        }

        private void rdb_Active_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_Active.Checked)
                rdb_Inactive.Checked = false;
            else
                rdb_Inactive.Checked = true;
        }

        private void rdb_Inactive_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_Inactive.Checked)
                rdb_Active.Checked = false;
            else
                rdb_Active.Checked = true;
        }

        private void gridEX1_Error(object sender, Janus.Windows.GridEX.ErrorEventArgs e)
        {
            e.DisplayErrorMessage = false;
            Class_BasicOperation.CheckExceptionType(e.Exception, this.Name);
        }

        private void Form03_Persons_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.N && e.Control)
                bt_New_Click(sender, e);
            else if (e.KeyCode == Keys.S && e.Control)
                bt_Save_Click(sender, e);
            else if (e.KeyCode == Keys.D && e.Control)
                bt_Del_Click(sender, e);
        }

        private void txt_FirstName_TextChanged(object sender, EventArgs e)
        {
            txt_Name.Text = txt_LastName.Text + " " + txt_FirstName.Text;
        }

        private void table_045_PersonInfoBindingSource_PositionChanged(object sender, EventArgs e)
        {
            if (table_045_PersonInfoBindingSource.Count > 0)
            {
                rdb_Active_CheckedChanged(sender, e);
                rdb_Inactive_CheckedChanged(sender, e);
                rdb_Legal_CheckedChanged(sender, e);
                rdb_Righful_CheckedChanged(sender, e);
            }
        }

        private void chk_General_CheckedChanged(object sender, EventArgs e)
        {
            //if (chk_General.Checked)
            //{
            //    cmb_Scope.Enabled = false;
            //    cmb_Scope.UncheckAll();
            //}
            //else
            //    if (txt_Code.Text != "" && txt_Name.Text.Trim() != "")
            //        cmb_Scope.Enabled = true;
                
        }

        private void cmb_Scope_Enter(object sender, EventArgs e)
        {
            try
            {
                this.table_045_PersonInfoBindingSource.EndEdit();
            }
            catch (Exception ex)
            {
                Class_BasicOperation.CheckExceptionType(ex, this.Name);
            }
        }

        private void txt_Code_Leave(object sender, EventArgs e)
        {
            //if (txt_Name.Text.Trim() != "" && txt_Code.Text.Trim() != "" && !chk_General.Checked)
            //    cmb_Scope.Enabled = true;
        }

        private void bt_Print_Click(object sender, EventArgs e)
        {
            PACNT.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
            PACNT.Class_BasicOperation._FinYear = Class_BasicOperation._Year;
            PACNT.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;
            PACNT._1_BasicMenu.Form14_PrintPeople frm = new PACNT._1_BasicMenu.Form14_PrintPeople();
            frm.ShowDialog();
        }

        private void bt_SendToExcel_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                gridEXExporter1.GridEX = gridEX1;
                FileStream File = (FileStream)saveFileDialog1.OpenFile();
                gridEXExporter1.Export(File);
                Class_BasicOperation.ShowMsg("", "عملیات ارسال با موفقیت انجام گرفت", Class_BasicOperation.MessageType.Information);
            }
        }

        private void gridEX1_CellValueChanged(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            gridEX1.CurrentCellDroppedDown = true;
        }

        private void cmb_Scope_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is Janus.Windows.GridEX.EditControls.CheckedComboBox)
            {
                if (e.KeyChar != 13 && !char.IsControl(e.KeyChar))
                    ((Janus.Windows.GridEX.EditControls.CheckedComboBox)sender).DroppedDown = true;
                else Class_BasicOperation.isEnter(e.KeyChar);
            }
            else if (sender is Janus.Windows.GridEX.EditControls.MultiColumnCombo)
            {
                if (e.KeyChar != 13 && !char.IsControl(e.KeyChar))
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
                else Class_BasicOperation.isEnter(e.KeyChar);
            }
            else Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void mlt_Province_ValueChanged(object sender, EventArgs e)
        {
            //if (mlt_Province.Text.Trim() != "")
            //{
            //    Janus.Windows.GridEX.GridEXColumn filterColumn=mlt_City.DropDownList.Columns["Column00"];
            //    Janus.Windows.GridEX.GridEXFilterCondition filter = new Janus.Windows.GridEX.GridEXFilterCondition(
            //        filterColumn, Janus.Windows.GridEX.ConditionOperator.Equal, mlt_Province.Value.ToString());
            //    mlt_City.DropDownList.ApplyFilter(filter);

              
            //}
        }

        private void cnx_DefineBanks_Click(object sender, EventArgs e)
        {
            if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column09", 2))
            {
                PACNT._1_Basic_Menu.Form02_BanksBranches frm = new PACNT._1_Basic_Menu.Form02_BanksBranches(
                      UserScope.CheckScope(Class_BasicOperation._UserName, "Column09", 3));
                frm.ShowDialog();
                //mlt_BankName.DataSource = clDoc.ReturnTable(ConBank, "Select * from Table_010_BankNames");
            }
            else
                Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);

        }

        private void mlt_City_ValueChanged(object sender, EventArgs e)
        {
            //if (mlt_City.Text.Trim() != "")
            //{
            //    Janus.Windows.GridEX.GridEXColumn filterColumn = mlt_States.DropDownList.Columns["Column02"];
            //    Janus.Windows.GridEX.GridEXFilterCondition filter = new Janus.Windows.GridEX.GridEXFilterCondition(
            //        filterColumn, Janus.Windows.GridEX.ConditionOperator.Equal, mlt_City.Value.ToString());
            //    mlt_States.DropDownList.ApplyFilter(filter);


            //}
        }

        private void txt_Address_Enter(object sender, EventArgs e)
        {
            txt_Address.Focus();
        }

        private void mnu_DefineProvinceCities_Click(object sender, EventArgs e)
        {

            if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 55))
            {
                foreach (Form child in Application.OpenForms)
                {
                    if (child.Name == "Form20_ProvinceAndCity")
                    {
                        child.Focus();
                        return;
                    }
                }
                PACNT._1_BasicMenu.Form20_ProvinceAndCity ob = new PACNT._1_BasicMenu.Form20_ProvinceAndCity
                    (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 56));

                ob.ShowDialog();
                dataSet01_BasicInfo.EnforceConstraints = false;
                table_060_ProvinceInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_060_ProvinceInfo);
                table_065_CityInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_065_CityInfo);
                table_160_StatesTableAdapter.Fill(dataSet01_BasicInfo.Table_160_States);
                dataSet01_BasicInfo.EnforceConstraints = true;
            }
            else
                Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
          
        }

        private void mnu_SaleTypes_Click(object sender, EventArgs e)
        {
            PSALE.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.SALE;
            PSALE.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
            PSALE.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
            PSALE.Class_BasicOperation._Year = Class_BasicOperation._Year;

            if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 3))
            {

               PSALE. _02_BasicInfo.Frm_007_SaleType frm = new PSALE._02_BasicInfo.Frm_007_SaleType
                   (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 4));
               frm.ShowDialog();
               //mlt_SaleType.DataSource = clDoc.ReturnTable(ConBase, "Select ColumnId,Column01,Column02 from Table_002_SalesTypes");
            }
            else
                Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);

        }

        private void bt_ProvicenAndCity_Group_Click(object sender, EventArgs e)
        {
            //_1_BasicMenu.Form21_ProvinceCity_Groups frm = new Form21_ProvinceCity_Groups();
            //frm.ShowDialog();
            //dataSet01_BasicInfo.EnforceConstraints = false;
            //this.table_040_PersonGroupsTableAdapter.Fill(this.dataSet01_BasicInfo.Table_040_PersonGroups);
            //this.table_045_PersonInfoTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonInfo);
            //this.table_045_PersonScopeTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonScope);
            //this.table_045_PersonInfoBindingSource.MoveLast();
            //this.table_045_PersonInfoBindingSource_PositionChanged(sender, e);
            //dataSet01_BasicInfo.EnforceConstraints = true;

        }

        private void bt_Membership_Group_Click(object sender, EventArgs e)
        {
            //_1_BasicMenu.Form22_Membership_Groups frm = new Form22_Membership_Groups();
            //frm.ShowDialog();
            //dataSet01_BasicInfo.EnforceConstraints = false;
            //this.table_040_PersonGroupsTableAdapter.Fill(this.dataSet01_BasicInfo.Table_040_PersonGroups);
            //this.table_045_PersonInfoTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonInfo);
            //this.table_045_PersonScopeTableAdapter.Fill(this.dataSet01_BasicInfo.Table_045_PersonScope);
            //this.table_045_PersonInfoBindingSource.MoveLast();
            //this.table_045_PersonInfoBindingSource_PositionChanged(sender, e);
            //dataSet01_BasicInfo.EnforceConstraints = true;
        }

        private void bt_ImportFromExcel_Click(object sender, EventArgs e)
        {
            //_1_BasicMenu.Form24_ImportPeopleFromExcel frm = new Form24_ImportPeopleFromExcel();
            //if (frm.ShowDialog() == System.Windows.Forms.DialogResult.Yes)
            //{
            //    dataSet01_BasicInfo.EnforceConstraints = false;
            //    table_040_PersonGroupsTableAdapter.Fill(dataSet01_BasicInfo.Table_040_PersonGroups);
            //    table_045_PersonInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_045_PersonInfo);
            //    dataSet01_BasicInfo.EnforceConstraints = true;
            //    table_045_PersonInfoBindingSource.MoveLast();

               
            //}
        }

        private void bt_SendSMS_Click(object sender, EventArgs e)
        {
            if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column08", 160))
            {
                PACNT.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
                PACNT.Class_BasicOperation._FinYear = Class_BasicOperation._Year;
                PACNT.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
                PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;

                PACNT._1_BasicMenu.Form28_SendSMS frm = new PACNT._1_BasicMenu.Form28_SendSMS();
                frm.ShowDialog();
            }
            else
                Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
        }

        private void Form03_Persons_FormClosing(object sender, FormClosingEventArgs e)
        {
            gridEX1.RemoveFilters();
            gridEX1.UpdateData();
            if (dataSet01_BasicInfo.Table_045_PersonInfo.GetChanges() != null)
            {
                if (DialogResult.Yes == MessageBox.Show("آیا مایل به ذخیره تغییرات هستید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
                {
                    bt_Save_Click(sender, e);
                }
            }
        }

        private void bt_Help_Click(object sender, EventArgs e)
        {
            //Class_BasicOperation.RunHelp("PACNT", "_F8");
        }

        private void txtDarsad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else Class_BasicOperation.isEnter(e.KeyChar);
        }

        private void mlt_City_Validating(object sender, CancelEventArgs e)
        {

        }

        private void mnu_Class_Click(object sender, EventArgs e)
        {
            PSALE.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.SALE;
            PSALE.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
            PSALE.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
            PSALE.Class_BasicOperation._Year = Class_BasicOperation._Year;

            if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 241))
            {

                PSALE._02_BasicInfo.Frm_031_Class frm = new PSALE._02_BasicInfo.Frm_031_Class();
                frm.ShowDialog();
                //mlt_Gride.DataSource = clDoc.ReturnTable(ConSale, "Select * from Table_000_Class");

            }
            else
                Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
        }

        private void txt_Comments_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        public void gridEX1_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            Rest = true;
            Code = txt_Code.Text;
            Name = txt_Name.Text;
            Tell = txt_Tel.Text;
            Mobile = txt_Mobile.Text;
            Address = txt_Address.Text;
            this.Close();


        }

        private void txt_Comments_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            { txt_Address.Focus();  }
        }

        private void btn_city_Click(object sender, EventArgs e)
        {
            PACNT.Class_BasicOperation._UserName = "";

            PACNT.Class_BasicOperation._UserName = Class_BasicOperation._UserName;
            PACNT.Class_BasicOperation._FinYear = Class_BasicOperation._Year;
            PACNT.Class_BasicOperation._OrgCode = Class_BasicOperation._OrgCode;
            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;

            PACNT.Class_ChangeConnectionString.CurrentConnection = Properties.Settings.Default.PACNT;
            //if (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 55))
            //{
            //    foreach (Form child in Application.OpenForms)
            //    {
            //        if (child.Name == "Form20_ProvinceAndCity")
            //        {
            //            child.Focus();
            //            return;
            //        }
            //    }
                PACNT._1_BasicMenu.Form20_ProvinceAndCity ob = new PACNT._1_BasicMenu.Form20_ProvinceAndCity
                    (UserScope.CheckScope(Class_BasicOperation._UserName, "Column11", 56));

                ob.ShowDialog();
                dataSet01_BasicInfo.EnforceConstraints = false;
                table_060_ProvinceInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_060_ProvinceInfo);
                table_065_CityInfoTableAdapter.Fill(dataSet01_BasicInfo.Table_065_CityInfo);
                table_160_StatesTableAdapter.Fill(dataSet01_BasicInfo.Table_160_States);
                dataSet01_BasicInfo.EnforceConstraints = true;
            }
            //else
            //    Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این فرم را ندارید", Class_BasicOperation.MessageType.None);
        //}

       
      
    }
}
