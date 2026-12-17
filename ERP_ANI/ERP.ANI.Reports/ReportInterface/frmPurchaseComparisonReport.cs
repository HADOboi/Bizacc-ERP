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

namespace atACC.ANI.Reports
{
    public partial class frmPurchaseComparisonReport : atReportFormBase
    {
        #region Constructor
        public frmPurchaseComparisonReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        List<AccountLedger> entCashOrSupplier;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupplierGroup()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                    cmbSupplierGroup.DataSource = SupplierGroups;
                    cmbSupplierGroup.DisplayMember = "SupplierGroup";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    cmbSupplierGroup.DataSource = PartyandSupplierGroups;
                    cmbSupplierGroup.DisplayMember = "Name";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadInitialEnablesandCheckedStates()
        {
            radProductwise.Checked = true;
            radProduct.Checked = true;
            radSupplier.Checked = true;
            txtProductName.Focus();
            cmbSupplierGroup.Enabled = cmbProductGroup.Enabled = false;
            chkPeriod1.Checked = chkPeriod2.Checked = chkPeriod3.Checked = chkPeriod4.Checked = chkPeriod5.Checked
                = chkPeriod6.Checked = chkPeriod7.Checked = chkPeriod8.Checked = chkPeriod9.Checked = chkPeriod10.Checked
                = chkPeriod11.Checked = chkPeriod12.Checked = false;

            chkJanuary.Enabled = chkFebruary.Enabled = chkMarch.Enabled = chkApril.Enabled = chkMay.Enabled = chkJune.Enabled
                = chkJuly.Enabled = chkAugust.Enabled = chkSeptember.Enabled = chkOctober.Enabled = chkNovember.Enabled = chkDecember.Enabled = false;

            chkJanuary.Checked = chkFebruary.Checked = chkMarch.Checked = chkApril.Checked = chkMay.Checked = chkJune.Checked
                = chkJuly.Checked = chkAugust.Checked = chkSeptember.Checked = chkOctober.Checked = chkNovember.Checked = chkDecember.Checked = false;

            dtpPeriod1From.Enabled = dtpPeriod1To.Enabled = dtpPeriod2From.Enabled = dtpPeriod2To.Enabled = dtpPeriod3From.Enabled
                = dtpPeriod3To.Enabled = dtpPeriod4From.Enabled = dtpPeriod4To.Enabled = dtpPeriod5From.Enabled = dtpPeriod5To.Enabled
                = dtpPeriod6From.Enabled = dtpPeriod6To.Enabled = dtpPeriod7From.Enabled = dtpPeriod7To.Enabled = dtpPeriod8From.Enabled
                = dtpPeriod8To.Enabled = dtpPeriod9From.Enabled = dtpPeriod9To.Enabled = dtpPeriod10From.Enabled = dtpPeriod10To.Enabled
                = dtpPeriod11From.Enabled = dtpPeriod11To.Enabled = dtpPeriod12From.Enabled = dtpPeriod12To.Enabled = false;

            dtpPeriod1From.Value = dtpPeriod1To.Value = dtpPeriod2From.Value = dtpPeriod2To.Value = dtpPeriod3From.Value
                = dtpPeriod3To.Value = dtpPeriod4From.Value = dtpPeriod4To.Value = dtpPeriod5From.Value = dtpPeriod5To.Value
                = dtpPeriod6From.Value = dtpPeriod6To.Value = dtpPeriod7From.Value = dtpPeriod7To.Value = dtpPeriod8From.Value
                = dtpPeriod8To.Value = dtpPeriod9From.Value = dtpPeriod9To.Value = dtpPeriod10From.Value = dtpPeriod10To.Value
                = dtpPeriod11From.Value = dtpPeriod11To.Value = dtpPeriod12From.Value = dtpPeriod12To.Value = DateTime.Now;
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (radProductwise.Checked)
            {
                sFilterCriteria = (radProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (radProductGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (radAllProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            }
            else if (radSupplierwise.Checked)
            {
                sFilterCriteria = (radSupplier.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + txtSupplierName.Text) : sFilterCriteria;
                sFilterCriteria = (radSupplierGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + cmbSupplierGroup.Text) : sFilterCriteria;
                sFilterCriteria = (radAllSupplier.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            }
            if (chkPurchaseInvoice.Checked || chkPurchaseReturn.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " ";
                sFilterCriteria = (chkPurchaseInvoice.Checked) ? (MessageKeys.MsgPurchaseInvoice + " " + MessageKeys.MsgAnd + " ") : sFilterCriteria;
                sFilterCriteria = (chkPurchaseReturn.Checked) ? (MessageKeys.MsgPurchaseReturn ) : sFilterCriteria;
            }
            sFilterCriteria = (chkPeriod1.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod1 + " = " + dtpPeriod1From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod1To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod2.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod2 + " = " + dtpPeriod2From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod2To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod3.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod3 + " = " + dtpPeriod3From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod3To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod4.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod4 + " = " + dtpPeriod4From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod4To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod5.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod5 + " = " + dtpPeriod5From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod5To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod6.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod6 + " = " + dtpPeriod6From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod6To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod7.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod7 + " = " + dtpPeriod7From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod7To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod8.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod8 + " = " + dtpPeriod8From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod8To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod9.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod9 + " = " + dtpPeriod9From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod9To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod10.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod10 + " = " + dtpPeriod10From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod10To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod11.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod11 + " = " + dtpPeriod11From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod1To.Text) : sFilterCriteria;
            sFilterCriteria = (chkPeriod12.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriod12 + " = " + dtpPeriod12From.Text + " " + MessageKeys.MsgAnd + " " + dtpPeriod12To.Text) : sFilterCriteria;

        }
        private void SetMinAndMaxDate()
        {
            dtpPeriod1From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod1From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod1To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod1To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod2From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod2From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod2To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod2To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod3From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod3From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod3To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod3To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod4From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod4From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod4To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod4To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod5From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod5From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod5To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod5To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod6From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod6From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod6To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod6To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod7From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod7From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod7To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod7To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod8From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod8From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod8To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod8To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod9From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod9From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod9To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod9To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod10From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod10From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod10To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod10To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod11From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod11From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod11To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod11To.MaxDate = new DateTime(2999, 12, 31);

            dtpPeriod12From.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod12From.MaxDate = new DateTime(2999, 12, 31);
            dtpPeriod12To.MinDate = new DateTime(2000, 01, 01);
            dtpPeriod12To.MaxDate = new DateTime(2999, 12, 31);
        }
        #endregion

        #region Form Events
        private void frmPurchaseComparisonReport_Load(object sender, EventArgs e)
        {
            tabPurchaseComparison.SelectedTab = tabProductwise;
            SetMinAndMaxDate();
            PopulateProductGroup();
            PopulateSupplierGroup();
            LoadInitialEnablesandCheckedStates();
        }
        private void txtSupplierName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), 0, 0, 1);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupplierName.Text = frm.SelectedSupplierName;
                    txtSupplierName.Tag = frm.SelectedAccountID;
                    txtSupplierName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtSupplierName.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProductwise_CheckedChanged(object sender, EventArgs e)
        {
            if (radProductwise.Checked)
            {
                tabPurchaseComparison.SelectedTab = tabProductwise;
            }
            else
            {
                tabPurchaseComparison.SelectedTab = tabSupplierwise;
            }
        }
        private void radProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radProduct.Checked)
                {
                    txtProductName.Enabled = true;
                    txtProductName.Focus();
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radProductGroup.Checked)
                {
                    txtProductName.Enabled = false;
                    txtProductName.Text = "";
                    cmbProductGroup.Enabled = true;
                    cmbProductGroup.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radAllProduct.Checked)
                {
                    txtProductName.Enabled = false;
                    cmbProductGroup.Enabled = false;
                    txtProductName.Text = "";
                    cmbProductGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radSupplier_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radSupplier.Checked)
                {
                    txtSupplierName.Enabled = true;
                    txtSupplierName.Focus();
                    cmbSupplierGroup.Enabled = false;
                    cmbSupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radSupplierGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radSupplierGroup.Checked)
                {
                    txtSupplierName.Enabled = false;
                    txtSupplierName.Text = "";
                    cmbSupplierGroup.Enabled = true;
                    cmbSupplierGroup.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllSupplier_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radAllSupplier.Checked)
                {
                    txtSupplierName.Enabled = false;
                    cmbSupplierGroup.Enabled = false;
                    txtSupplierName.Text = "";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkPeriod1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod1.Checked)
            {
                chkJanuary.Enabled = dtpPeriod1From.Enabled = dtpPeriod1To.Enabled = true;
            }
            else
            {
                chkJanuary.Enabled = dtpPeriod1From.Enabled = dtpPeriod1To.Enabled = false;
                chkJanuary.Checked = false;
            }
        }
        private void chkPeriod2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod2.Checked)
            {
                chkFebruary.Enabled = dtpPeriod2From.Enabled = dtpPeriod2To.Enabled = true;
            }
            else
            {
                chkFebruary.Enabled = dtpPeriod2From.Enabled = dtpPeriod2To.Enabled = false;
                chkFebruary.Checked = false;
            }
        }
        private void chkPeriod3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod3.Checked)
            {
                chkMarch.Enabled = dtpPeriod3From.Enabled = dtpPeriod3To.Enabled = true;
            }
            else
            {
                chkMarch.Enabled = dtpPeriod3From.Enabled = dtpPeriod3To.Enabled = false;
                chkMarch.Checked = false;
            }
        }
        private void chkPeriod4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod4.Checked)
            {
                chkApril.Enabled = dtpPeriod4From.Enabled = dtpPeriod4To.Enabled = true;
            }
            else
            {
                chkApril.Enabled = dtpPeriod4From.Enabled = dtpPeriod4To.Enabled = false;
                chkApril.Checked = false;
            }
        }
        private void chkPeriod5_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod5.Checked)
            {
                chkMay.Enabled = dtpPeriod5From.Enabled = dtpPeriod5To.Enabled = true;
            }
            else
            {
                chkMay.Enabled = dtpPeriod5From.Enabled = dtpPeriod5To.Enabled = false;
                chkMay.Checked = false;
            }
        }
        private void chkPeriod6_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod6.Checked)
            {
                chkJune.Enabled = dtpPeriod6From.Enabled = dtpPeriod6To.Enabled = true;
            }
            else
            {
                chkJune.Enabled = dtpPeriod6From.Enabled = dtpPeriod6To.Enabled = false;
                chkJune.Checked = false;
            }
        }
        private void chkPeriod7_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod7.Checked)
            {
                chkJuly.Enabled = dtpPeriod7From.Enabled = dtpPeriod7To.Enabled = true;
            }
            else
            {
                chkJuly.Enabled = dtpPeriod7From.Enabled = dtpPeriod7To.Enabled = false;
                chkJuly.Checked = false;
            }
        }
        private void chkPeriod8_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod8.Checked)
            {
                chkAugust.Enabled = dtpPeriod8From.Enabled = dtpPeriod8To.Enabled = true;
            }
            else
            {
                chkAugust.Enabled = dtpPeriod8From.Enabled = dtpPeriod8To.Enabled = false;
                chkAugust.Checked = false;
            }
        }
        private void chkPeriod9_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod9.Checked)
            {
                chkSeptember.Enabled = dtpPeriod9From.Enabled = dtpPeriod9To.Enabled = true;
            }
            else
            {
                chkSeptember.Enabled = dtpPeriod9From.Enabled = dtpPeriod9To.Enabled = false;
                chkSeptember.Checked = false;
            }
        }
        private void chkPeriod10_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod10.Checked)
            {
                chkOctober.Enabled = dtpPeriod10From.Enabled = dtpPeriod10To.Enabled = true;
            }
            else
            {
                chkOctober.Enabled = dtpPeriod10From.Enabled = dtpPeriod10To.Enabled = false;
                chkOctober.Checked = false;
            }
        }
        private void chkPeriod11_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod11.Checked)
            {
                chkNovember.Enabled = dtpPeriod11From.Enabled = dtpPeriod11To.Enabled = true;
            }
            else
            {
                chkNovember.Enabled = dtpPeriod11From.Enabled = dtpPeriod11To.Enabled = false;
                chkNovember.Checked = false;
            }
        }
        private void chkPeriod12_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPeriod12.Checked)
            {
                chkDecember.Enabled = dtpPeriod12From.Enabled = dtpPeriod12To.Enabled = true;
            }
            else
            {
                chkDecember.Enabled = dtpPeriod12From.Enabled = dtpPeriod12To.Enabled = false;
                chkNovember.Checked = false;
            }
        }
        private void chkJanuary_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJanuary.Checked)
            {
                dtpPeriod1From.Value = new DateTime(DateTime.Now.Year, 1, 1);
                dtpPeriod1To.Value = dtpPeriod1From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkFebruary_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFebruary.Checked)
            {
                dtpPeriod2From.Value = new DateTime(DateTime.Now.Year, 2, 1);
                dtpPeriod2To.Value = dtpPeriod2From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkMarch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMarch.Checked)
            {
                dtpPeriod3From.Value = new DateTime(DateTime.Now.Year, 3, 1);
                dtpPeriod3To.Value = dtpPeriod3From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkApril_CheckedChanged(object sender, EventArgs e)
        {
            if (chkApril.Checked)
            {
                dtpPeriod4From.Value = new DateTime(DateTime.Now.Year, 4, 1);
                dtpPeriod4To.Value = dtpPeriod4From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkMay_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMay.Checked)
            {
                dtpPeriod5From.Value = new DateTime(DateTime.Now.Year, 5, 1);
                dtpPeriod5To.Value = dtpPeriod5From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkJune_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJune.Checked)
            {
                dtpPeriod6From.Value = new DateTime(DateTime.Now.Year, 6, 1);
                dtpPeriod6To.Value = dtpPeriod6From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkJuly_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJuly.Checked)
            {
                dtpPeriod7From.Value = new DateTime(DateTime.Now.Year, 7, 1);
                dtpPeriod7To.Value = dtpPeriod7From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkAugust_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAugust.Checked)
            {
                dtpPeriod8From.Value = new DateTime(DateTime.Now.Year, 8, 1);
                dtpPeriod8To.Value = dtpPeriod8From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkSeptember_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeptember.Checked)
            {
                dtpPeriod9From.Value = new DateTime(DateTime.Now.Year, 9, 1);
                dtpPeriod9To.Value = dtpPeriod9From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkOctober_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOctober.Checked)
            {
                dtpPeriod10From.Value = new DateTime(DateTime.Now.Year, 10, 1);
                dtpPeriod10To.Value = dtpPeriod10From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkNovember_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNovember.Checked)
            {
                dtpPeriod11From.Value = new DateTime(DateTime.Now.Year, 11, 1);
                dtpPeriod11To.Value = dtpPeriod11From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void chkDecember_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDecember.Checked)
            {
                dtpPeriod12From.Value = new DateTime(DateTime.Now.Year, 12, 1);
                dtpPeriod12To.Value = dtpPeriod12From.Value.AddMonths(1).AddDays(-1);
            }
        }
        private void dtpPeriod1From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod1From.Value != new DateTime(DateTime.Now.Year, 1, 1))
            {
                chkJanuary.Checked = false;
            }
            else
            {
                chkJanuary.Checked = true;
            }
        }
        private void dtpPeriod1To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod1To.Value != dtpPeriod1From.Value.AddMonths(1).AddDays(-1))
            {
                chkJanuary.Checked = false;
            }
            else
            {
                chkJanuary.Checked = true;
            }
        }
        private void dtpPeriod2From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod2From.Value != new DateTime(DateTime.Now.Year, 2, 1))
            {
                chkFebruary.Checked = false;
            }
            else
            {
                chkFebruary.Checked = true;
            }
        }
        private void dtpPeriod2To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod2To.Value != dtpPeriod2From.Value.AddMonths(1).AddDays(-1))
            {
                chkFebruary.Checked = false;
            }
            else
            {
                chkFebruary.Checked = true;
            }
        }
        private void dtpPeriod3From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod3From.Value != new DateTime(DateTime.Now.Year, 3, 1))
            {
                chkMarch.Checked = false;
            }
            else
            {
                chkMarch.Checked = true;
            }
        }
        private void dtpPeriod3To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod3To.Value != dtpPeriod3From.Value.AddMonths(1).AddDays(-1))
            {
                chkMarch.Checked = false;
            }
            else
            {
                chkMarch.Checked = true;
            }
        }
        private void dtpPeriod4From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod4From.Value != new DateTime(DateTime.Now.Year, 4, 1))
            {
                chkApril.Checked = false;
            }
            else
            {
                chkApril.Checked = true;
            }
        }
        private void dtpPeriod4To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod4To.Value != dtpPeriod4From.Value.AddMonths(1).AddDays(-1))
            {
                chkApril.Checked = false;
            }
            else
            {
                chkApril.Checked = true;
            }
        }
        private void dtpPeriod5From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod5From.Value != new DateTime(DateTime.Now.Year, 5, 1))
            {
                chkMay.Checked = false;
            }
            else
            {
                chkMay.Checked = true;
            }
        }
        private void dtpPeriod5To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod5To.Value != dtpPeriod5From.Value.AddMonths(1).AddDays(-1))
            {
                chkMay.Checked = false;
            }
            else
            {
                chkMay.Checked = true;
            }
        }
        private void dtpPeriod6From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod6From.Value != new DateTime(DateTime.Now.Year, 6, 1))
            {
                chkJune.Checked = false;
            }
            else
            {
                chkJune.Checked = true;
            }
        }
        private void dtpPeriod6To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod6To.Value != dtpPeriod6From.Value.AddMonths(1).AddDays(-1))
            {
                chkJune.Checked = false;
            }
            else
            {
                chkJune.Checked = true;
            }
        }
        private void dtpPeriod7From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod7From.Value != new DateTime(DateTime.Now.Year, 7, 1))
            {
                chkJuly.Checked = false;
            }
            else
            {
                chkJuly.Checked = true;
            }
        }
        private void dtpPeriod7To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod7To.Value != dtpPeriod7From.Value.AddMonths(1).AddDays(-1))
            {
                chkJuly.Checked = false;
            }
            else
            {
                chkJuly.Checked = true;
            }
        }
        private void dtpPeriod8From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod8From.Value != new DateTime(DateTime.Now.Year, 8, 1))
            {
                chkAugust.Checked = false;
            }
            else
            {
                chkAugust.Checked = true;
            }
        }
        private void dtpPeriod8To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod8To.Value != dtpPeriod8From.Value.AddMonths(1).AddDays(-1))
            {
                chkAugust.Checked = false;
            }
            else
            {
                chkAugust.Checked = true;
            }
        }
        private void dtpPeriod9From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod9From.Value != new DateTime(DateTime.Now.Year, 9, 1))
            {
                chkSeptember.Checked = false;
            }
            else
            {
                chkSeptember.Checked = true;
            }
        }
        private void dtpPeriod9To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod9To.Value != dtpPeriod9From.Value.AddMonths(1).AddDays(-1))
            {
                chkSeptember.Checked = false;
            }
            else
            {
                chkSeptember.Checked = true;
            }
        }
        private void dtpPeriod10From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod10From.Value != new DateTime(DateTime.Now.Year, 10, 1))
            {
                chkOctober.Checked = false;
            }
            else
            {
                chkOctober.Checked = true;
            }
        }
        private void dtpPeriod10To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod10To.Value != dtpPeriod10From.Value.AddMonths(1).AddDays(-1))
            {
                chkOctober.Checked = false;
            }
            else
            {
                chkOctober.Checked = true;
            }
        }
        private void dtpPeriod11From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod11From.Value != new DateTime(DateTime.Now.Year, 11, 1))
            {
                chkNovember.Checked = false;
            }
            else
            {
                chkNovember.Checked = true;
            }
        }
        private void dtpPeriod11To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod11To.Value != dtpPeriod11From.Value.AddMonths(1).AddDays(-1))
            {
                chkNovember.Checked = false;
            }
            else
            {
                chkNovember.Checked = true;
            }
        }
        private void dtpPeriod12From_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod12From.Value != new DateTime(DateTime.Now.Year, 12, 1))
            {
                chkDecember.Checked = false;
            }
            else
            {
                chkDecember.Checked = true;
            }
        }
        private void dtpPeriod12To_ValueChanged(object sender, EventArgs e)
        {
            if (dtpPeriod12To.Value != dtpPeriod12From.Value.AddMonths(1).AddDays(-1))
            {
                chkDecember.Checked = false;
            }
            else
            {
                chkDecember.Checked = true;
            }
        }
        #endregion

        #region Framework Events
        private bool frmPurchaseComparisonReport_atValidate(object source)
        {
            try
            {
                if (radProductwise.Checked && radProduct.Checked && txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                    txtProductName.Focus();
                    return false;
                }
                if (radProductwise.Checked && radProductGroup.Checked && cmbProductGroup.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected);
                    cmbProductGroup.Focus();
                    return false;
                }
                if (radSupplierwise.Checked && radSupplier.Checked && txtSupplierName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSupplierName, MessageKeys.MsgSupplier + " " + MessageKeys.MsgMustbeSelected);
                    txtSupplierName.Focus();
                    return false;
                }
                if (radSupplierwise.Checked && radSupplierGroup.Checked && cmbSupplierGroup.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbSupplierGroup, MessageKeys.MsgSupplierGroup + " " + MessageKeys.MsgMustbeSelected);
                    cmbSupplierGroup.Focus();
                    return false;
                }
                if (!chkPurchaseInvoice.Checked && !chkPurchaseReturn.Checked)
                {
                    errProvider.SetError(lblSearchBy, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified);
                    return false;
                }
                if (!chkPeriod1.Checked && !chkPeriod2.Checked && !chkPeriod3.Checked && !chkPeriod4.Checked && !chkPeriod5.Checked
                    && !chkPeriod6.Checked && !chkPeriod7.Checked && !chkPeriod8.Checked && !chkPeriod9.Checked && !chkPeriod10.Checked
                    && !chkPeriod11.Checked && !chkPeriod12.Checked)
                {
                    atMessageBox.Show(MessageKeys.MsgPeriodMustBeSelected);
                    return false;
                }
                if (chkPeriod1.Checked && dtpPeriod1From.Value > dtpPeriod1To.Value)
                {
                    errProvider.SetError(dtpPeriod1To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod2.Checked && dtpPeriod2From.Value > dtpPeriod2To.Value)
                {
                    errProvider.SetError(dtpPeriod2To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod3.Checked && dtpPeriod3From.Value > dtpPeriod3To.Value)
                {
                    errProvider.SetError(dtpPeriod3To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod4.Checked && dtpPeriod4From.Value > dtpPeriod4To.Value)
                {
                    errProvider.SetError(dtpPeriod4To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod5.Checked && dtpPeriod5From.Value > dtpPeriod5To.Value)
                {
                    errProvider.SetError(dtpPeriod5To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod6.Checked && dtpPeriod6From.Value > dtpPeriod6To.Value)
                {
                    errProvider.SetError(dtpPeriod6To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod7.Checked && dtpPeriod7From.Value > dtpPeriod7To.Value)
                {
                    errProvider.SetError(dtpPeriod7To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod8.Checked && dtpPeriod8From.Value > dtpPeriod8To.Value)
                {
                    errProvider.SetError(dtpPeriod8To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod9.Checked && dtpPeriod9From.Value > dtpPeriod9To.Value)
                {
                    errProvider.SetError(dtpPeriod9To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod10.Checked && dtpPeriod10From.Value > dtpPeriod10To.Value)
                {
                    errProvider.SetError(dtpPeriod10To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod11.Checked && dtpPeriod11From.Value > dtpPeriod11To.Value)
                {
                    errProvider.SetError(dtpPeriod11To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }
                if (chkPeriod12.Checked && dtpPeriod12From.Value > dtpPeriod12To.Value)
                {
                    errProvider.SetError(dtpPeriod12To, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void frmPurchaseComparisonReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            if (radProductwise.Checked)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProductwisePurchaseComparisonReport.rdlc";
                string sReportCaption = MessageKeys.MsgProductwisePurchaseComparisonReport;
                string sPeriod1 = dtpPeriod1From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod1To.Value.ToEnd().ToShortDateString();
                string sPeriod2 = dtpPeriod2From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod2To.Value.ToEnd().ToShortDateString();
                string sPeriod3 = dtpPeriod3From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod3To.Value.ToEnd().ToShortDateString();
                string sPeriod4 = dtpPeriod4From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod4To.Value.ToEnd().ToShortDateString();
                string sPeriod5 = dtpPeriod5From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod5To.Value.ToEnd().ToShortDateString();
                string sPeriod6 = dtpPeriod6From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod6To.Value.ToEnd().ToShortDateString();
                string sPeriod7 = dtpPeriod7From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod7To.Value.ToEnd().ToShortDateString();
                string sPeriod8 = dtpPeriod8From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod8To.Value.ToEnd().ToShortDateString();
                string sPeriod9 = dtpPeriod9From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod9To.Value.ToEnd().ToShortDateString();
                string sPeriod10 = dtpPeriod10From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod10To.Value.ToEnd().ToShortDateString();
                string sPeriod11 = dtpPeriod11From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod11To.Value.ToEnd().ToShortDateString();
                string sPeriod12 = dtpPeriod12From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod12To.Value.ToEnd().ToShortDateString();

                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("Period1", chkPeriod1.Checked ? sPeriod1 : ""));
                e.reportParameters.Add(new atReportParameter("Period2", chkPeriod2.Checked ? sPeriod2 : ""));
                e.reportParameters.Add(new atReportParameter("Period3", chkPeriod3.Checked ? sPeriod3 : ""));
                e.reportParameters.Add(new atReportParameter("Period4", chkPeriod4.Checked ? sPeriod4 : ""));
                e.reportParameters.Add(new atReportParameter("Period5", chkPeriod5.Checked ? sPeriod5 : ""));
                e.reportParameters.Add(new atReportParameter("Period6", chkPeriod6.Checked ? sPeriod6 : ""));
                e.reportParameters.Add(new atReportParameter("Period7", chkPeriod7.Checked ? sPeriod7 : ""));
                e.reportParameters.Add(new atReportParameter("Period8", chkPeriod8.Checked ? sPeriod8 : ""));
                e.reportParameters.Add(new atReportParameter("Period9", chkPeriod9.Checked ? sPeriod9 : ""));
                e.reportParameters.Add(new atReportParameter("Period10", chkPeriod10.Checked ? sPeriod10 : ""));
                e.reportParameters.Add(new atReportParameter("Period11", chkPeriod11.Checked ? sPeriod11 : ""));
                e.reportParameters.Add(new atReportParameter("Period12", chkPeriod12.Checked ? sPeriod12 : ""));

                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("All", radAllProduct.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? 0 : txtProductName.Tag.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.Text.Trim() == "" ? 0 : cmbProductGroup.SelectedValue.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("PurchaseInvoice", chkPurchaseInvoice.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PurchaseReturn", chkPurchaseReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period1", chkPeriod1.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period1From", dtpPeriod1From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period1To", dtpPeriod1To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period2", chkPeriod2.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period2From", dtpPeriod2From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period2To", dtpPeriod2To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period3", chkPeriod3.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period3From", dtpPeriod3From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period3To", dtpPeriod3To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period4", chkPeriod4.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period4From", dtpPeriod4From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period4To", dtpPeriod4To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period5", chkPeriod5.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period5From", dtpPeriod5From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period5To", dtpPeriod5To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period6", chkPeriod6.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period6From", dtpPeriod6From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period6To", dtpPeriod6To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period7", chkPeriod7.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period7From", dtpPeriod7From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period7To", dtpPeriod7To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period8", chkPeriod8.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period8From", dtpPeriod8From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period8To", dtpPeriod8To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period9", chkPeriod9.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period9From", dtpPeriod9From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period9To", dtpPeriod9To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period10", chkPeriod10.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period10From", dtpPeriod10From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period10To", dtpPeriod10To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period11", chkPeriod11.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period11From", dtpPeriod11From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period11To", dtpPeriod11To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period12", chkPeriod12.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period12From", dtpPeriod12From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period12To", dtpPeriod12To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProductwisePurchaseComparisonReport", sqlParameters);
                ds.Tables[0].TableName = "dsProductwisePurchaseComparisonReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            else if (radSupplierwise.Checked)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSupplierwisePurchaseComparisonReport.rdlc";
                string sReportCaption = MessageKeys.MsgSupplierwisePurchaseComparisonReport;
                string sPeriod1 = dtpPeriod1From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod1To.Value.ToEnd().ToShortDateString();
                string sPeriod2 = dtpPeriod2From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod2To.Value.ToEnd().ToShortDateString();
                string sPeriod3 = dtpPeriod3From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod3To.Value.ToEnd().ToShortDateString();
                string sPeriod4 = dtpPeriod4From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod4To.Value.ToEnd().ToShortDateString();
                string sPeriod5 = dtpPeriod5From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod5To.Value.ToEnd().ToShortDateString();
                string sPeriod6 = dtpPeriod6From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod6To.Value.ToEnd().ToShortDateString();
                string sPeriod7 = dtpPeriod7From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod7To.Value.ToEnd().ToShortDateString();
                string sPeriod8 = dtpPeriod8From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod8To.Value.ToEnd().ToShortDateString();
                string sPeriod9 = dtpPeriod9From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod9To.Value.ToEnd().ToShortDateString();
                string sPeriod10 = dtpPeriod10From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod10To.Value.ToEnd().ToShortDateString();
                string sPeriod11 = dtpPeriod11From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod11To.Value.ToEnd().ToShortDateString();
                string sPeriod12 = dtpPeriod12From.Value.ToBegin().ToShortDateString() + " " + MessageKeys.MsgTo + " " + dtpPeriod12To.Value.ToEnd().ToShortDateString();

                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("Period1", chkPeriod1.Checked ? sPeriod1 : ""));
                e.reportParameters.Add(new atReportParameter("Period2", chkPeriod2.Checked ? sPeriod2 : ""));
                e.reportParameters.Add(new atReportParameter("Period3", chkPeriod3.Checked ? sPeriod3 : ""));
                e.reportParameters.Add(new atReportParameter("Period4", chkPeriod4.Checked ? sPeriod4 : ""));
                e.reportParameters.Add(new atReportParameter("Period5", chkPeriod5.Checked ? sPeriod5 : ""));
                e.reportParameters.Add(new atReportParameter("Period6", chkPeriod6.Checked ? sPeriod6 : ""));
                e.reportParameters.Add(new atReportParameter("Period7", chkPeriod7.Checked ? sPeriod7 : ""));
                e.reportParameters.Add(new atReportParameter("Period8", chkPeriod8.Checked ? sPeriod8 : ""));
                e.reportParameters.Add(new atReportParameter("Period9", chkPeriod9.Checked ? sPeriod9 : ""));
                e.reportParameters.Add(new atReportParameter("Period10", chkPeriod10.Checked ? sPeriod10 : ""));
                e.reportParameters.Add(new atReportParameter("Period11", chkPeriod11.Checked ? sPeriod11 : ""));
                e.reportParameters.Add(new atReportParameter("Period12", chkPeriod12.Checked ? sPeriod12 : ""));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("All", radAllSupplier.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PartyID", txtSupplierName.Text.Trim() == "" ? "" : txtSupplierName.Tag));
                sqlParameters.Add(new SqlParameter("PartyGroup", cmbSupplierGroup.Text.Trim() == "" ? "" : cmbSupplierGroup.Text.Trim()));
                sqlParameters.Add(new SqlParameter("PurchaseInvoice", chkPurchaseInvoice.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PurchaseReturn", chkPurchaseReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period1", chkPeriod1.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period1From", dtpPeriod1From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period1To", dtpPeriod1To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period2", chkPeriod2.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period2From", dtpPeriod2From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period2To", dtpPeriod2To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period3", chkPeriod3.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period3From", dtpPeriod3From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period3To", dtpPeriod3To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period4", chkPeriod4.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period4From", dtpPeriod4From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period4To", dtpPeriod4To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period5", chkPeriod5.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period5From", dtpPeriod5From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period5To", dtpPeriod5To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period6", chkPeriod6.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period6From", dtpPeriod6From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period6To", dtpPeriod6To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period7", chkPeriod7.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period7From", dtpPeriod7From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period7To", dtpPeriod7To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period8", chkPeriod8.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period8From", dtpPeriod8From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period8To", dtpPeriod8To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period9", chkPeriod9.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period9From", dtpPeriod9From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period9To", dtpPeriod9To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period10", chkPeriod10.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period10From", dtpPeriod10From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period10To", dtpPeriod10To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period11", chkPeriod11.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period11From", dtpPeriod11From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period11To", dtpPeriod11To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("Period12", chkPeriod12.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period12From", dtpPeriod12From.Value.ToBegin()));
                sqlParameters.Add(new SqlParameter("Period12To", dtpPeriod12To.Value.ToEnd()));
                sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPSupplierwisePurchaseComparisonReport", sqlParameters);
                ds.Tables[0].TableName = "dsSupplierwisePurchaseComparisonReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
        }
        private void frmPurchaseComparisonReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            if (radProductwise.Checked)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProductwisePurchaseComparisonReport.rdlc";
            }
            else if (radSupplierwise.Checked)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartywiseSalesComparisonReport.rdlc";
            }
        }
        #endregion
    }
}
