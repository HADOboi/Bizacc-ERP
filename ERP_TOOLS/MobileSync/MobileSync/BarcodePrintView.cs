using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;
using MySql.Data.MySqlClient;

namespace MobileSync
{
    public partial class BarcodePrintView : Form
    {
        DataTable dtCustomers;
        BarcodeHelper bHelper;
        public BarcodePrintView()
        {
            InitializeComponent();
            bHelper = new BarcodeHelper();
        }
        private void PopulateCustomers()
        {
             dtCustomers = new DataTable();
            using (SqlConnection conn = new SqlConnection(FireHelper.sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = @"SELECT id,LedgerCode as Code,LedgerName as Name,'Cash Account' as ArabicName,0 as Sel FROM tb_ani_accountledger where FK_AccountGroupID=27
                    Union
                    select pa.FK_Account as id,pa.Code,pa.Name,dtl.ContactPerson as ArabicName,0 as Sel from TB_ADM_Party pa
                    left join TB_ADM_PartyDTl dtl ON PA.ID = dtl.FK_PartyID
                    order by Name asc";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = sql;
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dad.Fill(dtCustomers);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            dgCustomers.AutoGenerateColumns = false;
            dgCustomers.DataSource = dtCustomers.DefaultView;

        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Multiselect = false;
                dlg.Filter = "PRN Files|*.PRN";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtPRNFile.Text = dlg.FileName;
                }
                else
                {
                    txtPRNFile.Text = "";
                }
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            using (PrintDialog dlg = new PrintDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtPrinter.Text = dlg.PrinterSettings.PrinterName;
                }
                else
                {
                    txtPrinter.Text = "";
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
          
            Properties.Settings.Default.PRNFile = txtPRNFile.Text;
            Properties.Settings.Default.PrinterName = txtPrinter.Text;
            Properties.Settings.Default.PrinterShareName= bHelper.GetPrinterShareName(txtPrinter.Text);
            Properties.Settings.Default.Save();
            MessageBox.Show("Settings Saved...");
        }

        private void BarcodePrintView_Load(object sender, EventArgs e)
        {
            txtPRNFile.Text = Properties.Settings.Default.PRNFile;
            txtPrinter.Text = Properties.Settings.Default.PrinterName;
            PopulateCustomers();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ExternalBarcodePrint();
        }
        private void ExternalBarcodePrint()
        {
            if (Properties.Settings.Default.PrinterName.Trim() == "") { MessageBox.Show("Printer Name Must be set!");return; }
            if (Properties.Settings.Default.PRNFile.Trim() == "") { MessageBox.Show("PRN file must be set!"); return; }
            atACCContextEntities db = atContext.CreateContext();
            string sPRNFileName = Properties.Settings.Default.PRNFile;
            StreamReader Wr = new StreamReader(sPRNFileName);
            byte[] bt = ReadAllBytes(Wr.BaseStream);
            Wr.Close();
            string PRNFileData = ByteArrayToString(bt);
            StringBuilder prnReplacedData = new StringBuilder();
            prnReplacedData.Length = 0;
            string tmpData = "";
            bool boolPrintData = false;
            int j = 1;
            foreach (DataRowView dv in dtCustomers.DefaultView)
            {
                if (dv.Row[colSelect.DataPropertyName].ToString()=="1")
                {
                    // Replace Additional Field
                    tmpData = PRNFileData;
                    tmpData = tmpData.Replace("@Code@", dv.Row[colCode.DataPropertyName].ToString());
                    tmpData = tmpData.Replace("@Name@", dv.Row[colName.DataPropertyName].ToString());
                    tmpData = tmpData.Replace("@id@", dv.Row[colID.DataPropertyName].ToString());
                    prnReplacedData.Append(tmpData + "\r\n");
                    boolPrintData = true;
                }
            }
            if (boolPrintData)
            {
                string path = Path.GetTempFileName();
                StreamWriter wr = new StreamWriter(path);
                wr.Write(prnReplacedData.ToString());
                wr.Close();
                TextPrinter.SendFileToPrinter(Properties.Settings.Default.PrinterName, path);
                try
                {
                    wr = new StreamWriter(Application.StartupPath + "\\tmp.prn");
                    wr.Write(prnReplacedData.ToString());
                    wr.Close();
                }
                catch
                {

                }
            }
        }
        public byte[] ReadAllBytes(Stream stream)
        {
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
        public string ByteArrayToString(byte[] ba)
        {
            return System.Text.Encoding.Default.GetString(ba);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dtCustomers.DefaultView.RowFilter = "Name like '%" + txtSearch.Text + "%'";
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataRowView dv in dtCustomers.DefaultView)
            {
                if (chkAll.Checked)
                {
                    dv.Row[colSelect.DataPropertyName] = "1";
                }
                else
                {
                    dv.Row[colSelect.DataPropertyName] = "0";
                }
            }
        }
    }
}
