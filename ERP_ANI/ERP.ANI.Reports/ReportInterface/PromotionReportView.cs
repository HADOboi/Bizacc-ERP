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
    public partial class PromotionReportView : atReportFormBase
    {
        #region Constructor
        public PromotionReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        string chCurrentMobileNoKey;
        List<AccountLedger> entCashOrParty;
        List<Branch> mvBranches;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                mvBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatePrmotion()
        {
            try
            {
                List<PromotionHDR> entPromotions = db.PromotionHDRs.ToList();
                entPromotions.Add(new PromotionHDR { id = 0, Name = MessageKeys.MsgAll });

                objLib.fnFillCombo(ref cmbPromotion, entPromotions, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (txtProductName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPromotion.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobile + " = " + cmbPromotion.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            
        }
        #endregion

        #region User Defined Functions
        private void ProductEnabled()
        {
            try
            {
                grpProductWise.Enabled = true;
                cmbPromotion.SelectedValue = 0;
                grpPromotionwise.Enabled = false;
            }
            catch (Exception)
            {                
                throw;
            }
        }

        private void PromotionEnabled()
        {
            try
            {
                grpPromotionwise.Enabled = true;
                txtProductName.Clear();
                grpProductWise.Enabled = false;
            }
            catch (Exception)
            {
                
                throw;
            }

        }

        private void AllEnabled()
        {
            try
            {
                cmbPromotion.SelectedValue = 0;
                txtProductName.Clear();
                grpProductWise.Enabled = false;
                grpPromotionwise.Enabled = false;
            }
            catch (Exception)
            {
                
                throw;
            }

        }

        #endregion

        #region Form Events
        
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

                else
                {
                    txtProductName.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
      
        private void PromotionReportView_Load(object sender, EventArgs e)
        {
            txtProductName.Focus();
            grpPromotionwise.Enabled = false;
            PopulateBranch();
            PopulatePrmotion();
            ucrDatePicker.Initialise();
        }
        private void rbtPartyWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProductWise.Checked == true)
                {
                    ProductEnabled();
                }
            }
            catch (Exception)
            {                
                throw;
            }
        }
        private void rbtMobileNumberWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtPromotionWise.Checked == true)
                {
                    PromotionEnabled();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAll.Checked == true)
                {
                    AllEnabled();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool PromotionReportView_atValidate(object source)
        {
            try
            {
                if (rbtProductWise.Checked == true && txtProductName.Text.Trim() == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgNameMustBeSpecified); return false;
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

        private void PromotionReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPromotionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + "تقرير الولاء";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = "Promotion Report" + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", rbtProductWise.Checked ? txtProductName.Tag : "0"));
                sqlParameters.Add(new SqlParameter("PromotionID", rbtPromotionWise.Checked ? cmbPromotion.SelectedValue.ToInt32() : 0));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("FinancialPeriodID", GlobalFunctions.CurrentFiscalPeriodID));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SpPromotionReport", sqlParameters);
                ds.Tables[0].TableName = "dsPromotionReport";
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
        #endregion
    }
}
