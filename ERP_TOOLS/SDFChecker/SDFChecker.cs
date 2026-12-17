using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlServerCe;
namespace SDFChecker
{
    public partial class SDFChecker : Form
    {
        #region private variables
        OpenFileDialog openFileDialog;
        string sConnection;
        string sTableName;
        DataRow row;
        DataTable datatable = new DataTable();
        DataTable oldDataTable = new DataTable();
        #endregion

        #region Constructor
        public SDFChecker()
        {
            InitializeComponent();
        }
        #endregion

        #region Methods
        public DataTable GetDataTable(string Query, string sConnection)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlCeConnection con = new SqlCeConnection(sConnection))
                {
                    using (SqlCeDataAdapter da = new SqlCeDataAdapter(Query, con))
                    {
                        da.Fill(dt);
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
        public bool UpdateToDatabase(DataTable datas,DataTable oldDatas, string table, string sConnection)
        {
            DeleteOldItem(datas, oldDatas, table);
            bool result = false;
            string sValue = string.Empty;
            List<KeyValuePair<string, string>> values = new List<KeyValuePair<string, string>>();
            SqlCeConnection con = new SqlCeConnection(sConnection);
            con.Open();
            try
            {
                foreach (DataRow data in datas.Rows)
                {
                    bool iIncluded = false;
                    string Query = string.Empty;
                    List<Common> iCommon = new List<Common>();
                    values.Clear();
                    foreach (DataColumn item in data.Table.Columns)
                    {
                        values.Add(new KeyValuePair<string, string>(item.ColumnName, data[item.ColumnName].ToString()));
                        if (item.ColumnName == "id")
                        {
                            sValue = data[item.ColumnName].ToString();
                        }
                        iCommon = GetCommon(table);
                       
                    }
                    if (sValue != null && sValue != string.Empty)
                    {
                        iIncluded = iCommon.Any(x => x.id == Convert.ToInt32(sValue));
                        if (iIncluded)
                        {
                            Query = getUpdateCommand(table, values, sValue);
                        }
                        else
                        {
                            Query = getInsertCommand(table, values);
                        }
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return result;
        }
        private static string getInsertCommand(string table, List<KeyValuePair<string, string>> values)
        {
            string query = null;
            query += "INSERT INTO " + table + " ( ";
            foreach (var item in values)
            {
                query += item.Key;
                query += ", ";
            }
            query = query.Remove(query.Length - 2, 2);
            query += ") VALUES ( ";
            foreach (var item in values)
            {
                if (item.Key.GetType().Name == "System.Int") // or any other numerics
                {
                    query += item.Value;
                }
                else
                {
                    query += "'";
                    query += item.Value;
                    query += "'";
                }
                query += ", ";
            }
            query = query.Remove(query.Length - 2, 2);
            query += ")";
            return query;
        }
        private static string getUpdateCommand(string table, List<KeyValuePair<string, string>> values, string sValue)
        {
            string query = null;
            query += "Update  " + table + " Set ";
            foreach (var item in values)
            {
                query += item.Key;
                query += "=";
                if (item.Key.GetType().Name == "System.Int") // or any other numerics
                {
                    query += item.Value;
                }
                else
                {
                    query += "'";
                    query += item.Value;
                    query += "'";
                }
                query += ", ";
            }
            query = query.Remove(query.Length - 2, 2);
            query += " Where id = '" + sValue + "'";
            return query;
        }
        public List<Common> GetCommon(string sTable)
        {
            List<Common> iCommon = new List<Common>();
            DataTable dt = new DataTable();
            dt = GetDataTable("Select id From " + sTable, sConnection);
            foreach (DataRow drw in dt.Rows)
            {
                Common cmn = new Common();
                cmn.id = Convert.ToInt32(drw[0].ToString());
                iCommon.Add(cmn);
            }
            return iCommon;
        }
        public List<Common> GetIdList(DataTable sTable)
        {
            List<Common> iCommon = new List<Common>();
            DataTable dt = new DataTable();
            dt = sTable;
            foreach (DataRow drw in dt.Rows)
            {
                Common cmn = new Common();
                cmn.id = Convert.ToInt32(drw[0].ToString());
                iCommon.Add(cmn);
            }
            return iCommon;
        }
        private void DeleteOldItem(DataTable newDt, DataTable oldDt, string sTable)
        {
            List<Common> newList = new List<Common>();
            List<Common> oldList = new List<Common>();
            newList = GetIdList(newDt);
            oldList = GetIdList(oldDt);
            foreach (Common item in oldList)
            {
                bool included = newList.Any(x => x.id == item.id);
                if (!included)
                {
                    DeleteMethod(sTable, sConnection, item.id.ToString());
                }
            }
        }
        private static void DeleteMethod(string table, string sConnection, string sValue)
        {
            string Query = "Delete From " + table + " Where id='" + sValue + "'";
            using (SqlCeConnection con = new SqlCeConnection(sConnection))
            {
                using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        #endregion

        #region Events
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Title = "Open Database File";
                    openFileDialog.Filter = "All Database Files(*.sdf;)|*.sdf;";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        txtPath.Text = openFileDialog.FileName;
                        Login frm = new Login();
                        frm.sBtnText = "Cancel";
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            sConnection = "Data Source =" + txtPath.Text + ";Password = " + Properties.Settings.Default.sPWord;
                        }
                        else
                        {
                            sConnection = "Data Source =" + txtPath.Text;
                        }
                        Properties.Settings.Default.sConnection = txtPath.Text;
                        Properties.Settings.Default.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            dgTables.DataSource = GetDataTable("SELECT * FROM INFORMATION_SCHEMA.TABLES", sConnection);
        }
        private void SDFChecker_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.sPWord != string.Empty)
            {
                sConnection = "Data Source =" + Properties.Settings.Default.sConnection + ";Password=" + Properties.Settings.Default.sPWord;
            }
            else
            {
                sConnection = "Data Source =" + Properties.Settings.Default.sConnection;
            }
            Login frm = new Login();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = Properties.Settings.Default.sConnection;
                dgTables.DataSource = GetDataTable("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES", sConnection);
            }
        }
        private void dgTables_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                sTableName = dgTables.CurrentRow.Cells[col_Name.Name].Value.ToString();
                oldDataTable = GetDataTable("SELECT * FROM " + sTableName, sConnection);
                datatable = GetDataTable("SELECT * FROM " + sTableName, sConnection);
                bdsDetails.DataSource = null;
                dgDetails.DataSource = null;
                bdsDetails.DataSource = datatable;
                dgDetails.DataSource = bdsDetails;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (UpdateToDatabase(datatable,oldDataTable, sTableName, sConnection))
            {
                MessageBox.Show("Successfull updated !");
            }
        }
        private void dgDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                row = datatable.Rows[e.RowIndex];
            }
        }
        private void SDFChecker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && e.Alt)
            {
                if (dgDetails.AllowUserToAddRows)
                {
                    dgDetails.AllowUserToAddRows = false;
                }
                else
                {
                    dgDetails.AllowUserToAddRows = true;
                }
            }
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Delete && dgDetails.Rows.Count > 0 && dgDetails.AllowUserToAddRows)
            {
                row = datatable.Rows[dgDetails.CurrentRow.Index];
                datatable.Rows.Remove(row);
                dgDetails.Refresh();
            }
        }
        #endregion

        private void btnClearData_Click(object sender, EventArgs e)
        {
            SqlCeConnection con = new SqlCeConnection(sConnection);
            con.Open();

            //tblANIDefaultSettings
            string Query = "Update tblANIDefaultSettings set [ Value] = 0 where DefaultSettingsType in (302, 304)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 10 where DefaultSettingsType in (301)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 30 where DefaultSettingsType in (303)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 8 where DefaultSettingsType in (305)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 33 where DefaultSettingsType in (314)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 302385 where DefaultSettingsType in (387)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 302386 where DefaultSettingsType in (388)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 488 where DefaultSettingsType in (404)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 489 where DefaultSettingsType in (405)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 31 where DefaultSettingsType in (483)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 34 where DefaultSettingsType in (484)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 486 where DefaultSettingsType in (490)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 487 where DefaultSettingsType in (491)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            Query = "Update tblANIDefaultSettings set [ Value] = 0 where DefaultSettingsType in (492)";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblAutoBackup
            Query = "delete from tblAutoBackup";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblBarcodeSetting
            Query = "delete from tblBarcodeSetting";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblFavourite
            Query = "delete from tblFavourite";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblInstallation
            Query = "delete from tblInstallation";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblInvoiceDesigner
            Query = "delete from tblInvoiceDesigner";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblLocalSetting
            Query = "Update tblLocalSetting set value = 0 ";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblLocalVariable
            Query = "Update tblLocalVariable set localvalue = '' where variablename = 'ExportPath' ";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblMobileRegistration
            Query = "delete from tblMobileRegistration";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblRegistration
            Query = "delete from tblRegistration";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblServerDetails
            Query = "Update tblServerDetails set DefaultServer='', DefaultDatabase = '', IsLocalDb = 0";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //tblSessionEmail
            Query = "Update tblSessionEmail set [To] = '', Body = ''";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }
            
            //WheighPLUUpdate
            Query = "delete from WheighPLUUpdate";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }

            //WheighScale
            Query = "delete from WheighScale";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }


            //Default Note
            Query = "Update tblANIDefaultSettings set [Value2] = ''";
            using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
            {
                cmd.ExecuteNonQuery();
            }





            con.Close();
            MessageBox.Show("All item Cleared");
        }
    }
}
