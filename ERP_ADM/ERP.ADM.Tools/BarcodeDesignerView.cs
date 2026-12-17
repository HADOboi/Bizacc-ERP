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
using LocalORM;
using BarcodePrint;
using System.Reflection;
namespace atACC.ADM.Tools
{
    public partial class BarcodeDesignerView : FormBase
    {
        #region Constructor
        public BarcodeDesignerView()
        {
            InitializeComponent();
            bHelper = new BarcodeHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        SettingsDbEntities sdb;
        List<MasterValue> entBarcodeTransactions;
        BarcodeSetting entBarcodeSetting;
        BarcodeHelper bHelper;
        #endregion

        #region Private Methods
        private void ReloadSettings()
        {
            try
            {
                if (cmbTransaction.SelectedValue == null) { return; }
                int iTransactionID = cmbTransaction.SelectedValue.ToString2().ToInt32();
                if (sdb.BarcodeSettings.Where(x => x.TransactionID == iTransactionID).Any())
                {
                    entBarcodeSetting = sdb.BarcodeSettings.Where(x => x.TransactionID == iTransactionID).SingleOrDefault();
                    lblPrnFile.Text = entBarcodeSetting.PRNFileName;
                    lblPrinter.Text = entBarcodeSetting.PrinterName;
                    radInternal.Checked = entBarcodeSetting.isInternal.toBool();
                    radExternal.Checked = !entBarcodeSetting.isInternal.toBool();
                }
                else
                {
                    lblPrnFile.Text = "";
                    lblPrinter.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose1_MouseEnter(object sender, EventArgs e)
        {
            btnClose1.ForeColor = Color.White;
        }
        private void btnClose1_MouseLeave(object sender, EventArgs e)
        {
            btnClose1.ForeColor = Color.DarkGray;
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Multiselect = false;
                if (radInternal.Checked)
                {
                    dlg.Filter = "XML Files|*.xml";
                }
                else
                {
                    dlg.Filter = "PRN Files|*.PRN";
                }
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    lblPrnFile.Text = dlg.FileName;
                }
                else
                {
                    lblPrnFile.Text = "";
                }
            }
        }
        private void BarcodeDesignerView_Load(object sender, EventArgs e)
        {
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            entBarcodeTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BarcodeTransactions).ToList();
            cmbTransaction.DisplayMember = "Name";
            cmbTransaction.ValueMember = "id";
            cmbTransaction.DataSource = entBarcodeTransactions;
            cmbTransaction.SelectedValue = (int)ENMVBarcodeTransactions.PurchaseInvoice;
            btnPrinter.Visible = lblPrinterCap.Visible = lblPrinter.Visible = radExternal.Checked;
        }
        private void btnPrinter_Click(object sender, EventArgs e)
        {
            using (PrintDialog dlg = new PrintDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    lblPrinter.Text = dlg.PrinterSettings.PrinterName;
                }
                else
                {
                    lblPrinter.Text = "";
                }
            }
        }
        private int getMax()
        {
            int iMax = 0;
            if (sdb.BarcodeSettings.ToList().Count > 0)
            {
                iMax = sdb.BarcodeSettings.Max(x => x.id);
            }
            return iMax + 1;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
             errPvdr.Clear();
             if (cmbTransaction.SelectedValue == null)
             {
                 errPvdr.SetError(cmbTransaction, MessageKeys.MsgTransactionMustBeSelected);
                 return; 
             }
             if (lblPrnFile.Text.Trim() == "" && radExternal.Checked)
             {
                 errPvdr.SetError(lblPrnFile, MessageKeys.MsgPRNFileMustBeSelected);
                 return;
             }
             if (lblPrinter.Text.Trim() == "" && radExternal.Checked)
             {
                 errPvdr.SetError(lblPrinter, MessageKeys.MsgPrinterMustBeSelected);
                 return;
             }
             if (lblPrnFile.Text.Trim() == "" && radInternal.Checked)
             {
                 errPvdr.SetError(lblPrnFile, MessageKeys.MsgFileMustBeChosen);
             }

            int iTransactionID=cmbTransaction.SelectedValue.ToString2().ToInt32();
            if (sdb.BarcodeSettings.Where(x => x.TransactionID == iTransactionID).Any())
            {
                sdb.DeleteObject(entBarcodeSetting);
            }
            entBarcodeSetting = new BarcodeSetting();
            entBarcodeSetting.id = getMax();
            entBarcodeSetting.TransactionID = iTransactionID;
            entBarcodeSetting.PrinterName = lblPrinter.Text;
            entBarcodeSetting.PrinterShareName = bHelper.GetPrinterShareName(lblPrinter.Text);
            entBarcodeSetting.PRNFileName = lblPrnFile.Text;
            entBarcodeSetting.isInternal = radInternal.Checked;
            sdb.BarcodeSettings.AddObject(entBarcodeSetting);
            sdb.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgSettingSaved);
            this.DialogResult = DialogResult.OK;
        }
        private void cmbTransaction_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void cmbTransaction_SelectedValueChanged(object sender, EventArgs e)
        {
            ReloadSettings();
            if (cmbTransaction.SelectedValue.ToInt32() == 725)
            {
                radExternal.Checked = true;
            }
        }
        private void btnBarcodeFieldList_Click(object sender, EventArgs e)
        {
            BarcodeFieldsView frm = new BarcodeFieldsView();
            frm.ShowDialog();
        }       
        private void radExternal_CheckedChanged(object sender, EventArgs e)
        {
            btnPrinter.Visible = lblPrinterCap.Visible = lblPrinter.Visible = radExternal.Checked;
            lblPrnfilecap.Text = MessageKeys.MsgPRNFile;
            btnBarcodeFieldList.Visible = radExternal.Checked;
            btnInternalDesigner.Visible = radInternal.Checked;
        }
        private void radInternal_CheckedChanged(object sender, EventArgs e)
        {
            btnPrinter.Visible = lblPrinterCap.Visible=lblPrinter.Visible = radExternal.Checked;
            lblPrnfilecap.Text = MessageKeys.MsgFile;
            btnBarcodeFieldList.Visible = radExternal.Checked;
            btnInternalDesigner.Visible = radInternal.Checked;
            if (cmbTransaction.SelectedValue.ToInt32() == 725 && radInternal.Checked)
            {
                cmbTransaction.SelectedIndex = 0;
            }
        }
        private void btnInternalDesigner_Click(object sender, EventArgs e)
        {
            //Assembly assembly;
            //assembly = Assembly.LoadFile(Application.StartupPath + "\\BarcodePrint.dll");
            //Type type = assembly.GetType("BarcodeDesign");
            //Form form = (Form)Activator.CreateInstance(type);
            BarcodeDesign frm = new BarcodeDesign();
            frm.Show();
        }
        #endregion
    }
}
