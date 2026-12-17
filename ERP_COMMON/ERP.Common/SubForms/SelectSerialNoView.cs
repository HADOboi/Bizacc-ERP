using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
//using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACC.Common.Classes;
using System.Data.SqlClient;
using System.IO;
using atACC.CommonMessages;
using System.Data.OleDb;

namespace atACC.Common
{
    public partial class SelectSerialNoView : FormBase
    {
        #region Private Variables
        private string serialnoString;
        private DataTable dtSerials;
        DataColumn colser1;
        DataColumn colser2;
        IInventoryDTL2 invDTL;
        int iTransactionID;
        List<SerialNumberClass> serialnos;
        #endregion
        #region Public Properties
        public string sResultSerialNos { get; set; }
        public decimal dcmQty { get; set; }
        ENMVMTTransactionType transType;
        #endregion
        #region Constructor
        public SelectSerialNoView(string _ItemName,IInventoryDTL2 _inventorydtl2,int ihdrid, ENMVMTTransactionType _transType)
        {
            InitializeComponent();
            transType = _transType;
            serialnoString = _inventorydtl2.SerialNumbers;
            invDTL = _inventorydtl2;
            iTransactionID = ihdrid;
            lblserialCap2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            txtserialno2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            colSerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            lblproductName.Text = _ItemName;
            lblproductName.Tag = invDTL.FK_ProductID;
            PopulateData();
            errPrvdr.Clear();
            if (GlobalFunctions.blnSuggestSerialNo)
            {
                PopulateSuggetions(_transType, ihdrid, _inventorydtl2.id);
            }
          
        }
        #endregion
        #region private methods
        private void PopulateData()
        {
            dtSerials = new DataTable();
            colser1 = new DataColumn("serialno1", Type.GetType("System.String"));
            colser2 = new DataColumn("serialno2", Type.GetType("System.String"));
            dtSerials.Columns.Add(colser1);
            dtSerials.Columns.Add(colser2);
            if (serialnoString != null && serialnoString.Trim()!="")
            {
                var srows = serialnoString.Split('|');
                foreach (string row in srows)
                {
                    var scolumns = row.Split(',');
                    if (scolumns.Length > 0)
                    {
                        DataRow drow = dtSerials.NewRow();
                        drow[colser1.ColumnName] = scolumns[0];
                        drow[colser2.ColumnName] = scolumns[1];
                        dtSerials.Rows.Add(drow); 
                    }
                }
            }
            fnBindGrid();
        }
        private void fnBindGrid()
        {
            colserialNo1.ReadOnly = !GlobalFunctions.blnEditSerialNumberAfterReading;
            colSerialNo2.ReadOnly = !GlobalFunctions.blnEditSerialNumberAfterReading;
            dgdetails.DataSource = null;
            bindgrid.DataSource = null;
            bindgrid.DataSource = dtSerials.DefaultView;
            dgdetails.DataSource = bindgrid;
            lblqty.Text = dtSerials.Rows.Count.ToString();
        }
        private void PopulateSuggetions(ENMVMTTransactionType transType,int iTransactionID,int iTransactionDTLID)
        {
            if (transType == ENMVMTTransactionType.Sales || transType == ENMVMTTransactionType.POS || transType == ENMVMTTransactionType.DeliveryNote
                || transType == ENMVMTTransactionType.SalesEstimation || transType == ENMVMTTransactionType.SalesOrder
                || transType == ENMVMTTransactionType.FloorSales || transType == ENMVMTTransactionType.CounterSales
                || transType == ENMVMTTransactionType.DebitNote || transType == ENMVMTTransactionType.PurchaseReturn
                || transType == ENMVMTTransactionType.Damage || transType == ENMVMTTransactionType.Shortage)
            {


                SqlHelper _sqlhelper = new SqlHelper();
                string sexclude = ((int)transType).ToString() + iTransactionID.ToString() + iTransactionDTLID;
                string sql = @"select sum(isnull(Input,0)),SerialNo1,SerialNo2 from TB_ANI_SerialTracking where 
            CONCAT(FK_TransactionTypeID,FK_TransactionID,FK_TransactionDTLID)!='" + sexclude + "' and FK_ProductID=" + invDTL.FK_ProductID + " group by  SerialNo1,SerialNo2 having sum(isnull(Input,0))=1";
                DataTable dt = new DataTable();
                dt = _sqlhelper.FillData(sql);
                serialnos = dt.AsEnumerable()
                .OrderBy(x => x["SerialNo1"].ToString())
                .Where(x=>x["SerialNo1"].ToString().Trim()!="")
                .Select(x =>
                new SerialNumberClass
                {
                    SerialNumber1 = x["SerialNo1"].ToString(),
                    SerialNumber2 = x["SerialNo2"].ToString(),
                }
                ).ToList();
                

                // txtserialno1.LoadSuggest(serialnos, "SerialNumber1");
                // txtserialno2.LoadSuggest(serialnos, "SerialNumber2");
            }
        }
        private void SearchSerialNo1()
        {
            if (serialnos == null) { return; }
            lstimenos1.Visible = true;
            lstimenos1.Top = txtserialno1.Top + txtserialno1.Height;
            lstimenos1.Left = txtserialno1.Left;
            var filetredSerialNo = serialnos.Where(x => x.SerialNumber1.ToUpper().Contains(txtserialno1.Text.ToUpper()))
                .ToList();
            lstimenos1.Items.Clear();
            foreach (SerialNumberClass _serno in filetredSerialNo)
            {
                lstimenos1.Items.Add(_serno.SerialNumber1);
            }
            if (lstimenos1.Items.Count > 0)
            {
                lstimenos1.SelectedIndex = 0;
            }
            else
            {
                lstimenos1.SelectedIndex = -1;
            }
            
        }
        private void SearchSerialNo2()
        {
            if (serialnos == null) { return; }
            lstimenos2.Visible = true;
            lstimenos2.Top = txtserialno2.Top + txtserialno2.Height;
            lstimenos2.Left = txtserialno2.Left;
            var filetredSerialNo = serialnos.Where(x => x.SerialNumber2.ToUpper().Contains(txtserialno2.Text.ToUpper()))
                .ToList();
            lstimenos2.Items.Clear();
            foreach (SerialNumberClass _serno in filetredSerialNo)
            {
                lstimenos2.Items.Add(_serno.SerialNumber2);
            }
            if (lstimenos2.Items.Count > 0)
            {
                lstimenos2.SelectedIndex = 0;
            }
            else
            {
                lstimenos2.SelectedIndex = -1;
            }
        }
        #endregion
        #region Events
        private void btnadd_Click(object sender, EventArgs e)
        {
            errPrvdr.Clear();
            if (txtserialno1.Text.Trim() == "") { errPrvdr.SetError(txtserialno1, MessageKeys.MsgSerialNumberMustBeEntered);txtserialno1.Focus();return; }
            try
            {
                SerialHelper.fnValidateSerialNumberSingle(txtserialno1.Text, txtserialno2.Text, transType, iTransactionID, invDTL.id,invDTL.FK_ProductID);
                DataRow drow = dtSerials.NewRow();
                drow[colser1.ColumnName] = txtserialno1.Text;
                drow[colser2.ColumnName] = txtserialno2.Text;
                dtSerials.Rows.Add(drow);
                lblqty.Text = dtSerials.Rows.Count.ToString();
                txtserialno1.Text = "";
                txtserialno2.Text = "";
                txtserialno1.Focus();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtserialno1.Text = "";
                txtserialno2.Text = "";
                txtserialno1.Focus();
            }
        }
      
        private void txtserialno1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if(lstimenos1.Visible && lstimenos1.SelectedItem!=null)
                {
                    txtserialno1.Text = lstimenos1.SelectedItem.ToString();
                }
                if (txtserialno2.Visible)
                {
                    if (txtserialno2.Text.Trim() == "")
                    {
                        txtserialno2.Text =SerialHelper.getSecondSerialNumberFromFirst(txtserialno1.Text);
                    }
                    txtserialno2.Focus();
                }
                else
                {
                    if (txtserialno1.Text.Trim() == "")
                    {
                        btnOK_Click(sender, e);
                    }
                    else
                    {
                        btnadd_Click(sender, e);
                    }
                }
                e.Handled = true;
            }
            if(e.KeyCode==Keys.Escape)
            {
                if (lstimenos1.Visible)
                {
                    lstimenos1.Visible = false;
                    e.Handled = true;
                    return;
                }
                else
                {
                    this.DialogResult = DialogResult.Cancel;
                }
            }
            else if(e.KeyCode==Keys.Down)
            {
                if (lstimenos1.SelectedIndex < lstimenos1.Items.Count-1 )
                {
                    lstimenos1.SelectedIndex = lstimenos1.SelectedIndex + 1;
                }
                e.Handled = true;

            }
            else if(e.KeyCode==Keys.Up)
            {
                if (lstimenos1.SelectedIndex  >0)
                {
                    lstimenos1.SelectedIndex = lstimenos1.SelectedIndex - 1;
                }
                e.Handled = true;
            }
        }
        private void dgdetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex ==  0) { return; }
            lblqty.Text = dgdetails.RowCount.ToString();
            //lblqty.Text = dtSerials.Rows.Count.ToString();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            sResultSerialNos = "";
            foreach(DataRow drow in dtSerials.Rows)
            {
                sResultSerialNos += drow[colser1.ColumnName].ToString() + "," + drow[colser2.ColumnName].ToString() + "|";
            }
            if(sResultSerialNos.Length>0)
            {
                sResultSerialNos = sResultSerialNos.Substring(0, sResultSerialNos.Length - 1);
            }
            dcmQty = lblqty.Text.ToDecimal();
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void SelectSerialNoView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.F10)
            {
                btnOK_Click(sender, e);
            }
        }

        private void txtserialno2_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                if (lstimenos2.Visible && lstimenos2.SelectedItem!=null)
                {
                    txtserialno2.Text = lstimenos2.SelectedItem.ToString();
                }
                if (txtserialno1.Text.Trim() == "" && txtserialno2.Text.Trim() == "")
                {
                    btnOK_Click(sender, e);
                }
                else if (txtserialno2.Visible && txtserialno1.Text == "")
                {
                    txtserialno1.Text =SerialHelper.getFirstSerialNumberFromSecond(txtserialno2.Text);
                    errPrvdr.SetError(txtserialno1, MessageKeys.MsgSerialNumber1CannotBeBlank);
                }
                else
                { 
                    btnadd_Click(sender, e);
                }
                e.Handled = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                if (lstimenos2.Visible)
                {
                    lstimenos2.Visible = false;
                    e.Handled = true;
                    return;
                }
                else
                {
                    this.DialogResult = DialogResult.Cancel;
                }
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (lstimenos2.SelectedIndex < lstimenos2.Items.Count - 1)
                {
                    lstimenos2.SelectedIndex = lstimenos2.SelectedIndex + 1;
                }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (lstimenos2.SelectedIndex > 0)
                {
                    lstimenos2.SelectedIndex = lstimenos2.SelectedIndex - 1;
                }
                e.Handled = true;
            }
        }

        private void txtserialno1_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void txtserialno2_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void btnimport_Click(object sender, EventArgs e)
        {
          
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = " Text Files (.txt) |*.txt| Excel Files (.xls)|*.xls| Excel Files (.xlsx) |*.xlsx";
            dlg.FilterIndex = 2;
            dlg.RestoreDirectory = true;
            if (dlg.ShowDialog()==DialogResult.OK)
            {
             
                string filePath = dlg.FileName;
                string extention = Path.GetExtension(filePath);
                if (extention == ".txt")
                {
                    ReadTextFile(dlg);
                }
                else
                {
                    try
                    {
                        DataTable dtExcel = new DataTable();
                        this.Cursor = Cursors.WaitCursor;
                        dtExcel = ReadExcel(filePath, extention);
                        string slno1="", slno2="";
                        pbar.Minimum = 0;
                        pbar.Maximum = dtExcel.Rows.Count;
                        int i = 1;
                        foreach (DataRow drowEx in dtExcel.Rows)
                        {
                            if (i == 1) { i++; continue; } // Skip heading
                            slno1= drowEx[0].ToString();
                            if (GlobalFunctions.blnAlternateSerialNumber && dtExcel.Columns.Count == 2)
                            {
                              slno2 = drowEx[1].ToString();
                            }
                            pbar.Value = i;
                            Application.DoEvents();
                            i++;
                            try
                            {
                                SerialHelper.fnValidateSerialNumberSingle(slno1, slno2, transType, iTransactionID, invDTL.id, invDTL.FK_ProductID);
                            }
                            catch
                            {
                                continue;
                            }
                            
                            DataRow drow = dtSerials.NewRow();
                            drow[colser1.ColumnName] = slno1;
                            drow[colser2.ColumnName] = slno2;
                            dtSerials.Rows.Add(drow);
                            
                        }
                        lblqty.Text = dtSerials.Rows.Count.ToString();
                        MessageBox.Show(MessageKeys.MsgImported);
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        this.Cursor = Cursors.Arrow;
                    }
                }
            }
        }
        public void ReadTextFile(OpenFileDialog dlg)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string  fileContent;
                var fileStream = dlg.OpenFile();
                using (StreamReader reader = new StreamReader(fileStream))
                {
                    fileContent = reader.ReadToEnd();
                }
                if (fileContent != "")
                {
                    string[] sarray = fileContent.Split(new[] { Environment.NewLine },
                                     StringSplitOptions.RemoveEmptyEntries);
                    int i = 1;
                    pbar.Minimum = 0;
                    pbar.Maximum = sarray.Length;
                    foreach (string slno in sarray)
                    {
                        pbar.Value = i;
                        Application.DoEvents();
                        i++;
                        try
                        {
                            SerialHelper.fnValidateSerialNumberSingle(slno, "", transType, iTransactionID, invDTL.id,invDTL.FK_ProductID);
                        }
                        catch
                        {
                            continue;
                        }
                        DataRow drow = dtSerials.NewRow();
                        drow[colser1.ColumnName] = slno;
                        drow[colser2.ColumnName] = "";
                        dtSerials.Rows.Add(drow);
                        
                    }
                        lblqty.Text = dtSerials.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        public DataTable ReadExcel(string fileName, string fileExt)
        {
            string conn = string.Empty;
            DataTable dtexcel = new DataTable();
            if (fileExt.CompareTo(".xls") == 0)
                conn = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
            else
                conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties='Excel 12.0;HDR=NO';"; //for above excel 2007  
            using (OleDbConnection con = new OleDbConnection(conn))
            {
                try
                {
                    OleDbDataAdapter oleAdpt = new OleDbDataAdapter("select * from [Sheet1$]", con); //here we read data from sheet1  
                    oleAdpt.Fill(dtexcel); //fill excel data into dataTable  
                }
                catch (Exception ex)
                {
                    throw ex;                
                }
            }
            return dtexcel;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void txtserialno1_Enter(object sender, EventArgs e)
        {
           

        }

        private void txtserialno1_Leave(object sender, EventArgs e)
        {
            lstimenos1.Visible = false;
        }

        private void txtserialno2_Enter(object sender, EventArgs e)
        {
           
        }

        private void txtserialno2_Leave(object sender, EventArgs e)
        {
            lstimenos2.Visible = false;
        }

        private void txtserialno1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtserialno2_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void txtserialno1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.Down) { return; }
            if (e.KeyCode == Keys.Up) { return; }
            SearchSerialNo1();
        }

        private void txtserialno2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.Down) { return; }
            if (e.KeyCode == Keys.Up) { return; }
            SearchSerialNo2();
        }
    }
}
