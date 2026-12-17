using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
namespace atACC.ANI.Reports.ReportInterface
{
    public partial class FrmServicePurchase : atReportFormBase
    {
        #region Constructor
        public FrmServicePurchase()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        public int selectedServiceID;
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ServicewiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch entBranch;
        Employee entEmployee;
        AccountLedger entAccountLedger;
        #endregion

        #region Populate Events
        private void PopulateCashandSupplier()
        {
            List<Supplier> entSupplier = db.Suppliers.ToList();
            List<AccountLedger> entCashAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
            var SupplierandCashAccount = entSupplier.Select(x => new { Name = x.Name }).Union(entCashAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
            txtSupplier.LoadSuggest(SupplierandCashAccount, "Name");
        }
        private void PopulateCommonSearchingValues()
        {
            //**SupplierGroup**//
            CmbSupplierGroup.DataSource = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
            CmbSupplierGroup.DisplayMember = "SupplierGroup";
            CmbSupplierGroup.ValueMember = "id";
            CmbSupplierGroup.SelectedIndex = -1;
            
            //**Supplier**//
            List<ServicePurchaseHDR> SupplierName = db.ServicePurchaseHDRs.ToList();
            txtSupplier.LoadSuggest(SupplierName, "Supplier Name");

            //**PartysName**//
            List<ServicePurchaseHDR> PartyName = db.ServicePurchaseHDRs.ToList();
            txtPartysName.LoadSuggest(PartyName, "PartyName");

            //**Remarks**//
            List<ServicePurchaseHDR> Remarks = db.ServicePurchaseHDRs.Where(x => x.Remarks !=null).ToList();
            txtRemarks.LoadSuggest(Remarks, "Remarks");

            //**BranchName**//
            List<Branch> entBranches = db.Branches.ToList();
            entBranch = new Branch();
            entBranch.id = 0;
            entBranch.Code = "0";
            entBranch.Name = MessageKeys.MsgAll;
            entBranches.Insert(0,entBranch);
            objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");

            //**Purcahse Account**//
            List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 97).ToList();
            entAccountLedger = new AccountLedger();
            entAccountLedger.id = 0;
            entAccountLedger.LedgerCode = "0";
            entAccountLedger.LedgerName = MessageKeys.MsgAll;
            entAccountLedgers.Insert(0, entAccountLedger);
            objLib.fnFillCombo(ref CmbServicePurchaseAccount, entAccountLedgers, "LedgerName", "LedgerCode");

            List<MasterValue> mvMasterValue = db.MasterValues.ToList();
             //**ServicePurchaseType**//
            var entPurchaseTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPurchaseType).ToList();
            var entPurchaseType = new MasterValue();
            entPurchaseType.id = 0;
            entPurchaseType.Name = MessageKeys.MsgAll;
            entPurchaseTypes.Insert(0, entPurchaseType);
            objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseTypes, "Name","id");

            //**AnalysisType**//
            var entAnalysisTypes = mvMasterValue.Where(x=> x.FK_MasterTypeID == (int) ENMasterTypeT4.Projects || x.FK_MasterTypeID == (int) ENMasterTypeT4.CostCenter).ToList();
            var entAnalysisType = new MasterValue();
            entAnalysisType.id = 0;
            entAnalysisType.Name = MessageKeys.MsgAll;
            entAnalysisTypes.Insert(0, entAnalysisType);
            objLib.fnFillCombo(ref CmbAnalysisType, entAnalysisTypes, "Name", "id");

            //**ServiceGroup**//
            cmbServiceGroup.DataSource = db.ServiceGroups.ToList();
            cmbServiceGroup.DisplayMember = "Name";
            cmbServiceGroup.ValueMember= "id";
            cmbServiceGroup.SelectedIndex = -1;

            //**VoucherNo**//
            List<ServicePurchaseHDR> entVoucherNo = db.ServicePurchaseHDRs.ToList();
            txtVoucherNo.LoadSuggest(entVoucherNo, "VoucherNo");

            //**PanelSanctionedRrequired**//
            pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseInvoice);
        }
        private void ClearAllFields()
        {

            txtSupplier.Text = "";
            chkSupplierGroup.Checked = false;
            txtAmountFrom.Text = "";
            txtAmountTo.Text = "";
            foreach (Control c in pnlMain.Controls)
            {
                if (c is TextBoxExt)
                {
                    TextBoxExt textbox = c as TextBoxExt;
                    if (textbox != null)
                    {
                        textbox.Text = "";
                    }
                }
                else if (c is ComboBoxExt)
                {
                    ComboBoxExt Combobox = c as ComboBoxExt;
                    if (Combobox.SelectedValue != MessageKeys.MsgAll)
                    {
                        Combobox.SelectedIndex = 0;
                    }
                }
                else if (c is atCheckBox)
                {
                    atCheckBox CheckBox = c as atCheckBox;
                    if (CheckBox.Checked == true)
                    {
                        CheckBox.Checked = false;
                    }
                }
            }
        #endregion
        }
          
        }
}
