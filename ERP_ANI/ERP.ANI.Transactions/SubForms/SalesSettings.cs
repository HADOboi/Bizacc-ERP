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
using LocalORM;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class SalesSettings : FormBase
    {

        public WeighScale CurrentWeighScale { get; set; }
        public SalesSettings()
        {
            InitializeComponent();
            ReloadSettings();
        }
        private void ReloadSettings()
        {
            chkPrintWhileSaving.Checked = GlobalFunctions.blnPrintWhileSavingSales;
            chkSalesHistory.Checked = GlobalFunctions.blnSalesHistory;
            chkPurchaseHistory.Checked = GlobalFunctions.blnPurchaseHistory;
            chkSetFocusToGrid.Checked = GlobalFunctions.blnSetFocusToGridSales;
            chkUsingBarcode.Checked = GlobalFunctions.blnUsingBarcodeSales;
            chkEnablePoleDisplay.Checked = GlobalFunctions.blnEnablePoleDisplay;
            chksendEmailWhileSaving.Checked = GlobalFunctions.blnSendEmailWhileSavingSales;
            chkShowProfit.Checked = GlobalFunctions.blnShowProfitinSales;
            chkMergeItem.Checked = GlobalFunctions.blnMergeItemWhileUsingBarcode;
            chkPurchaseHistory.Enabled = GlobalFunctions.blnShowPurchaseRateWhileSelling && !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
        }
        private void SaveSettings()
        {            
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PrintWhileSavingSales, chkPrintWhileSaving.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SalesHistory, chkSalesHistory.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.PurchaseHistory, chkPurchaseHistory.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SetFocusToGridSales, chkSetFocusToGrid.Checked);
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.UsingBarcodeSales, chkUsingBarcode.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.EnablePoleDisplay, chkEnablePoleDisplay.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SendEmailWhileSavingSales, chksendEmailWhileSaving.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.ShowProfitInSales, chkShowProfit.Checked);
            GlobalFunctions.SetLocalSettings((int)ENLocalSettings.MergeItemWhileUsingBarcode, chkMergeItem.Checked);
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            SaveSettings();
            this.DialogResult = DialogResult.OK;
        }

        private void btnPoleDisplay_Click(object sender, EventArgs e)
        {
            PoleDisplaySettingsView sett = new PoleDisplaySettingsView();
            if (sett.ShowDialog() == DialogResult.OK)
            {

            }
        }

        private void btnWeighScale_Click(object sender, EventArgs e)
        {
            WeighScaleSettingView sett = new WeighScaleSettingView();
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
    }
}
