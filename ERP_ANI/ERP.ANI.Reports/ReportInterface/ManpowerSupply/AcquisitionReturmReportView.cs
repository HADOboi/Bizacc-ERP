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
    public partial class AcquisitionReturnReportView : atReportFormBase
    {
        #region Constructor
        public AcquisitionReturnReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entDepot;
        AccountLedger entAccountLedger;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;
        #endregion

        #region Populate Events

        private void PopulateCommonSearchingValues()
        {
            try
            {
                var entPurchaseHDR = db.PurchaseHDRs.Select(x => new { VoucherNo = x.VoucherNo, PartysVno = x.PartysVno, Remarks = x.Remarks }).ToList();

                

                #region Remarks
                var Remarks = entPurchaseHDR.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
                #endregion

                

                #region ProductGroup
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
                #endregion

    
            }
            catch (Exception)
            {
                throw;
            }
        }
        
     
        

        private void FilterCriteria()
        {
            sFilterCriteria = "";


            //if (ucrDatePicker.isTime)
            //{
            //    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            //}
            //else
            //{
            //    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            //}

            sFilterCriteria = (txtSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + txtSupplier.Text) : sFilterCriteria;
            

            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;

            sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text.Replace("All","") != "") ? (sFilterCriteria + "\n" + "Status = " + cmbStatus.Text) : sFilterCriteria;

        }
        
        #endregion

        #region Form Events
        private void AcquisitionReturnReportView_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;

                cmbStatus.Text = "All";
                PopulateCommonSearchingValues();                
                //ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), CashList, PartyList, SupplierList);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupplier.Text = frm.SelectedSupplierName;
                    txtSupplier.Tag = frm.SelectedAccountID;
                    txtSupplier.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtSupplier.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        
        private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkProductGroup.Checked == true)
                {
                    cmbProductGroup.Enabled = true;
                    pnlProduct.Enabled = false;
                 
                    txtProductName.Text = "";
              
                }
                else
                {
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                    pnlProduct.Enabled = true;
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
        private void AcquisitionReturnReportView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F10)
            {
                if (!GlobalFunctions.blnSerialNumberTracking) { return; }
                SearchSerialNumberView frm = new SearchSerialNumberView("");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    txtProductName.Text = frm.selectedProductName;
                }
            }
        }
        #endregion

        #region Framework Events
        private bool AcquisitionReturnReportView_atValidate(object source)
        {
            try
            {
                
                if (chkProductGroup.Checked == true && cmbProductGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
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
        private void AcquisitionReturnReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAcquisitionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    //string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseReportSummary;
                    //e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgPurchaseReportSummary.Replace("Purchase", "AcquisitionReturn"); //+ " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("SupplierID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag),
                    new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? -1 : txtProductName.Tag.ToString2().ToInt32()),
                    new SqlParameter("Remarks", txtRemarks.Text),
                        new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0),                        
                        new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID),
                        new SqlParameter("Status", cmbStatus.Text.Replace("All", ""))
                    };
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPAcquisitionReturnReport", sqlParameters);
                ds.Tables[0].TableName = "dsAcquisitionReturnReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }        
        private void AcquisitionReturnReportView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void AcquisitionReturnReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAcquisitionReturnReport.rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion
    }
}
