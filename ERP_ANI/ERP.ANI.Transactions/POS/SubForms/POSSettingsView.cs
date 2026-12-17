using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCORM;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using atACC.CommonMessages;
namespace atACC.ANI.Transactions
{
    public partial class POSSettingsView : FormBase
    {
        public POSSettingsView()
        {
            InitializeComponent();
            ReloadSettings();
        }
        private void ReloadSettings()
        {
            chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingSales;
            chkUsingBarcode.Checked = GlobalFunctions.blnUsingBarcodeSales;
            chkShowKeyboardonDoubleTap.Checked = GlobalFunctions.blnShowKeyboardonDoubletap;
            chkShowhandwritingPanelondoubletap.Checked = GlobalFunctions.blnShowHandwritingonDoubletap;
            chkEnablePoleDisplay.Checked = GlobalFunctions.blnEnablePoleDisplay;
            chkPrintPreview.Checked = GlobalFunctions.blnPrintPreview;
            chkShowRateEditWindow.Checked = GlobalFunctions.blnShowRateEditWindow;
            chkPrintDialog.Checked = GlobalFunctions.blnShowPrintDialog;
            chkShowKeyboardOnTouching.Checked = GlobalFunctions.blnShowKeyboardOnTouching;
            chkprintwhileholding.Checked = Properties.Settings.Default.PrintWhileHolding;
            chkopencashdrawerwhilesave.Checked = Properties.Settings.Default.OpenCashDrawerWhileSave;
            chkSecondDisplay.Checked = atACC.Common.atLocalSettings.Default.SecondDisplay;
        }
        private void SaveSettings()
        {
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintWhileSavingSales, chkPrintWhileSaving.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.UsingBarcodeSales, chkUsingBarcode.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowKeyboardOnDoubleTap, chkShowKeyboardonDoubleTap.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.Showhandwritingondoubletap, chkShowhandwritingPanelondoubletap.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.EnablePoleDisplay, chkEnablePoleDisplay.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintPreview, chkPrintPreview.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowRateEditWindowInPOS, chkShowRateEditWindow.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowPrintDialog, chkPrintDialog.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowKeyboardOnTouching, chkShowKeyboardOnTouching.Checked);
            Properties.Settings.Default.PrintWhileHolding = chkprintwhileholding.Checked;
            Properties.Settings.Default.OpenCashDrawerWhileSave = chkopencashdrawerwhilesave.Checked;
            atACC.Common.atLocalSettings.Default.SecondDisplay = chkSecondDisplay.Checked;
            atACC.Common.atLocalSettings.Default.Save();
            Properties.Settings.Default.Save();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            SaveSettings();
            this.DialogResult = DialogResult.OK;
        }

        private void atButton1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnPoleDisplay_Click(object sender, EventArgs e)
        {
            PoleDisplaySettingsView sett = new PoleDisplaySettingsView();
            if (sett.ShowDialog() == DialogResult.OK)
            {
                
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void DeleteAllHoldedVouchers()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                progressBar.Visible = true;
                btnDeleteAllHolded.Enabled = false;
                atACCContextEntities db2 = atContext.CreateContext();
                List<int> _holdedVouchers = db2.POSHDRs.Where(x => x.HoldStatus == true).Select(x => x.id).ToList();                
                progressBar.Value = 0;
                progressBar.Maximum = _holdedVouchers.Count;
                foreach (int holdid in _holdedVouchers)
                {
                    DeleteHoldedVoucher(holdid);
                    progressBar.Value++;
                    progressBar.Refresh();
                    Application.DoEvents();
                }
                MessageBox.Show("All Holded Vouchers Deleted!");
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
                btnDeleteAllHolded.Enabled = true;
            }
            
        }
        private void DeleteHoldedVoucher(int _id)
        {
            atACCContextEntities db1 = atContext.CreateContext();
            ANIHelper _anihelper = new ANIHelper();
            POSHDR entPOSHdr = new POSHDR();
            List<POSDTL> entPOSDtls = new List<POSDTL>();
            List<POSPayment> entPOSPayments = new List<POSPayment>();
            LoyaltyTransaction entLoyaltyTransaction = new LoyaltyTransaction();
            entPOSHdr = db1.POSHDRs.Where(x => x.id == _id).SingleOrDefault();
            entPOSDtls = db1.POSDTLs.Where(x => x.FK_POSHDRID == _id).ToList();
            entPOSPayments = db1.POSPayments.Where(x => x.FK_POSHDRID == _id).ToList();
            entLoyaltyTransaction = db1.LoyaltyTransactions.Where(x => x.VNo == entPOSHdr.VoucherNo
                  && x.VType == "POS").SingleOrDefault();

            foreach (POSDTL posDTL in entPOSDtls)
            {
                if (posDTL.FK_ProductID != null)
                {
                    db1.POSDTLs.DeleteObject(posDTL);
                    _anihelper.DeleteInventory(ref db1, ENMVMTTransactionType.POS, entPOSHdr, posDTL);
                }
            }
            foreach (POSPayment posPayment in entPOSPayments)
            {
                db1.POSPayments.DeleteObject(posPayment);
            }
            if (entLoyaltyTransaction != null)
            {
                db1.LoyaltyTransactions.DeleteObject(entLoyaltyTransaction);
            }
            db1.POSHDRs.DeleteObject(entPOSHdr);
            db1.SaveChanges();
        }
        private void btnDeleteAllHolded_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure to delete all holded vouchers","",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                DeleteAllHoldedVouchers();
            }
        }

        private void btnWeighingScale_Click(object sender, EventArgs e)
        {
            WeighScaleSettingView sett = new WeighScaleSettingView();
            if (sett.ShowDialog() == DialogResult.OK)
            {
                Close();
            }
        }

        private void btnGroupwisePrinter_Click(object sender, EventArgs e)
        {
            GroupWisePrinterView view = new GroupWisePrinterView();
            if (view.ShowDialog() == DialogResult.OK)
                Close();
        }
    }
}
