using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class PurchaseSettings : FormBase
    {
        public PurchaseSettings()
        {
            InitializeComponent();
            ReloadSettings();
        }
        private void ReloadSettings()
        {
            chkPrintBarcodeLabel.Checked = GlobalFunctions.blnPrintBarcodeLabelsPurchase;
            chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingPurchase;
            chkPurchaseHistory.Checked = GlobalFunctions.blnPurchaseHistory;
            chkSetFocusToGrid.Checked = GlobalFunctions.blnSetFocusToGridPurchase;
            chkShowWacAfterSaving.Checked = GlobalFunctions.blnShowWacAfterPurchase;
            chkUsingBarcode.Checked = GlobalFunctions.blnUsingBarcodePurchase;
            chksendEmailWhileSaving.Checked = GlobalFunctions.blnSendEmailWhileSavingPurchase;
            chkupdatepurchaserate.Checked = GlobalFunctions.blnUpdatePurchaseRatefromPurchaseInvoice;
        }
        private void SaveSettings()
        {            
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintBarcodeLabelsPurchase, chkPrintBarcodeLabel.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintWhileSavingPurchase, chkPrintWhileSaving.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PurchaseHistory, chkPurchaseHistory.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SetFocusToGridPurchase, chkSetFocusToGrid.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowWacAfterPurchase, chkShowWacAfterSaving.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.UsingBarcodePurchase, chkUsingBarcode.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SendEmailWhileSavingPurchase, chksendEmailWhileSaving.Checked);
            GlobalFunctions.SetGlobalSettings(ENANISettings.UpdatePurchaseRatefromPurchaseInvoice, chkupdatepurchaserate.Checked);
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            SaveSettings();
            this.DialogResult = DialogResult.OK;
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
    }
}
