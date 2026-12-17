using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using System.IO;
using System.Diagnostics;
using OfficeOpenXml;
using System.Data.SqlClient;
namespace atACC.ADM.Tools
{
    public partial class ExportView : FormBase
    {
        #region private Variables
        SqlHelper _sqlHelper;
        DataTable dtViews;
        #endregion

        #region Constructor
        public ExportView()
        {
            InitializeComponent();
            _sqlHelper = new SqlHelper();
            txtPath.Text = GlobalFunctions.strExportPath;
            PopulateAllViews();
        }
        #endregion

        #region Private Methods
        private void PopulateAllViews()
        {
            string sql = @" select rtrim(substring(name,8,len(name))) as ViewList,name from sys.views
            where name like 'vwenExp%' ";
            dtViews = new DataTable();
            using (SqlConnection conn = new SqlConnection(_sqlHelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    SqlDataAdapter dad = new SqlDataAdapter(sql, conn);
                    dad.Fill(dtViews);
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    conn.Close();
                }
            }
            ((ListBox)chkListbox).DataSource = dtViews;
            ((ListBox)chkListbox).DisplayMember = "ViewList";
            ((ListBox)chkListbox).ValueMember = "name";

        }
        private static void DataSetToExcel(DataSet dataSet, string filePath)
        {
            try
            {
                using (ExcelPackage pck = new ExcelPackage())
                {
                    foreach (DataTable dataTable in dataSet.Tables)
                    {
                        ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add(dataTable.TableName);
                        workSheet.Cells["A1"].LoadFromDataTable(dataTable, true);
                    }

                    pck.SaveAs(new FileInfo(filePath));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectAll(bool blnSelect)
        {
            for(int i=0;i<chkListbox.Items.Count;i++)
            {
                chkListbox.SetItemChecked(i, blnSelect);
            }
        }
        #endregion

        #region Form Events
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (chkListbox.CheckedItems.Count <= 0) 
            {
                atMessageBox.Show(MessageKeys.MsgAtleastOneOptionMustBeSelected);
                return; 
            }
            if (chkListbox.CheckedItems[0] == null)
            {
                return;
            }
            if (txtPath.Text.Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgExportPathMustBeSelected);
                return;
            }
            this.Cursor = Cursors.WaitCursor;
            try
            {
                foreach (object obj in chkListbox.CheckedItems)
                {
                    DataRowView drowView = (DataRowView)obj;
                    string sViewName = drowView.Row["name"].ToString();
                    string sViewEntityName = drowView.Row["ViewList"].ToString();
                    DataTable dtExp = new DataTable();
                    using (SqlConnection conn = new SqlConnection(_sqlHelper.getConnectionString()))
                    {
                        conn.Open();
                        try
                        {
                            string sql = "select * From " + sViewName;
                            SqlDataAdapter dad = new SqlDataAdapter(sql, conn);
                            dad.Fill(dtExp);
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtExp);
                    string sCurrentDateTime = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                    DataSetToExcel(ds, txtPath.Text + "\\" + sViewEntityName + "_" + sCurrentDateTime + ".xlsx");
                }
                atMessageBox.Show(MessageKeys.MsgDataExportedSuccessfully);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                this.Cursor = Cursors.Arrow;
            }
        }
        

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int iSelectedIndex = chkListbox.SelectedIndex;
            //if (iSelectedIndex == -1)
            //    return;
            //for (int iIndex = 0; iIndex < chkListbox.Items.Count; iIndex++)
            //    chkListbox.SetItemCheckState(iIndex, CheckState.Unchecked);
            //chkListbox.SetItemCheckState(iSelectedIndex, CheckState.Checked);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowse.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowse.SelectedPath;
                GlobalFunctions.SetLocalVariable(ENLocalVariable.ExportPath, txtPath.Text);
                GlobalFunctions.strExportPath = txtPath.Text;
            }
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            SelectAll(true);
        }

        private void btnSelectNone_Click(object sender, EventArgs e)
        {
            SelectAll(false);
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btClose_MouseEnter(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.White;
        }

        private void btClose_MouseLeave(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
