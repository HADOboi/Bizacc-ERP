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
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;

namespace atACC.ANI.Reports
{
    public partial class frmNonStockItemReport : atReportFormBase
    {
        #region Constructor
        public frmNonStockItemReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch mvDepot;
        Branch mvBranch;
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
        private void PopualteBranch()
        {
            try
            {
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDepo()
        {
            try
            {
                if (cmbBranch.Text.Trim() == MessageKeys.MsgAll)
                {
                    int Branchid = cmbBranch.SelectedValue.ToString2().ToInt32();
                    List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot)).ToList();
                    mvDepot = new Branch();
                    mvDepot.id = 0;
                    mvDepot.Code = "0";
                    mvDepot.Name = MessageKeys.MsgAll;
                    mvDepots.Insert(0, mvDepot);
                    objLib.fnFillCombo(ref cmbDepot, mvDepots, "Name", "id");
                }
                else
                {
                    int Branchid = cmbBranch.SelectedValue.ToString2().ToInt32();
                    List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot) && x.FK_Under == Branchid).ToList();
                    mvDepot = new Branch();
                    mvDepot.id = 0;
                    mvDepot.Code = "0";
                    mvDepot.Name = MessageKeys.MsgAll;
                    mvDepots.Insert(0, mvDepot);
                    objLib.fnFillCombo(ref cmbDepot, mvDepots, "Name", "id");
                }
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
                        
            sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : sFilterCriteria;

        }
        #endregion

        #region Form Events
        private void frmNonStockItemReport_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopualteBranch();
                grpGroupwise.Enabled = false;
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                cmbProductGroup.SelectedValue = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = true;
                txtProductName.Text = "";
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
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbBranch_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateDepo();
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
        #endregion

        #region Framework Events
        private bool frmNonStockItemReport_atValidate(object source)
        {
            try
            {
                if (rbtProductwise.Checked == true && txtProductName.Text.Trim() == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtGroupwise.Checked == true && cmbProductGroup.Text.Trim() == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmNonStockItemReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptNonStockItemReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgNonStockItem;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgNonStockItem + " "+ MessageKeys.MsgReport + " " +  MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>
                {
                    new SqlParameter("TransactionFrom", ucrDatePicker.FromDate),
                    new SqlParameter("TransactionTo", ucrDatePicker.ToDate),
                    new SqlParameter("ProductID", txtProductName.Text.Trim() != string.Empty ?  txtProductName.Tag : 0),
                    new SqlParameter("GroupID", cmbProductGroup.Text.Trim() != string.Empty ? cmbProductGroup.SelectedValue : 0),
                    new SqlParameter("BranchID", cmbBranch.SelectedValue),
                    new SqlParameter("DepotID", cmbDepot.SelectedValue)
                };
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPNonStockItemReport", sqlParameters);
                ds.Tables[0].TableName = "dsNonStockItemReport";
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
        private void frmNonStockItemReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities db = atContext.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (transtype)
                    {
                        case "Purchase":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                            }
                            break;
                        case "PurchaseReturn":
                            PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseReturnHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
                            }
                            break;
                        case "Sales":
                            SalesHDR SalesHDR = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (SalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, SalesHDR.id);
                            }
                            break;
                        case "SalesReturn":
                            SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesReturnHdr != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
                            }
                            break;
                        case "FloorSales":
                            FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (FloorSalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
                            }
                            break;
                        case "CounterSales":
                            CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CounterSalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
                            }
                            break;

                        case "OpeningStock":
                            OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (OpeningStockHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_OpeningStockView, OpeningStockHDR.id);
                            }
                            break;
                        case "Excess":
                            ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ExcessHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ExcessView, ExcessHDR.id);
                            }
                            break;
                        case "Shortage":
                            ShortageHDR ShortageHDR = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ShortageHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ShortageView, ShortageHDR.id);
                            }
                            break;
                        case "Damage":
                            DamageHDR DamageHDR = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DamageHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DamageView, DamageHDR.id);
                            }
                            break;
                        case "MaterialReceipt":
                            MaterialReceiptHDR MaterialReceiptHDR = db.MaterialReceiptHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (MaterialReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_MaterialReceipt, MaterialReceiptHDR.id);
                            }
                            break;
                        case "DeliveryNote":
                            DeliveryNoteHDR DeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DeliveryNoteHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DeliveryNote, DeliveryNoteHDR.id);
                            }
                            break;
                        case "StockReceipt":
                            StockReceiveHDR StockReceiveHDR = db.StockReceiveHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (StockReceiveHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_StockReceiveView, StockReceiveHDR.id);
                            }
                            break;
                        case "StockTransfer":
                            StockTransferHDR StockTransferHDR = db.StockTransferHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (StockTransferHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_StockTransferView, StockTransferHDR.id);
                            }
                            break;
                        case "BundleReceipt":
                            BundlingHDR BundlingReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BundlingReceipt != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, BundlingReceipt.id);
                            }
                            break;
                        case "BundleIssue":
                            BundlingHDR BundlingIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BundlingIssue != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, BundlingIssue.id);
                            }
                            break;
                        case "UnBundleReceipt":
                            BundlingHDR UnBundleReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (UnBundleReceipt != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, UnBundleReceipt.id);
                            }
                            break;
                        case "UnBundleIssue":
                            BundlingHDR UnBundleIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (UnBundleIssue != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, UnBundleIssue.id);
                            }
                            break;
                    }
                }
                else if (link.Authority == "history")
                {

                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string History = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (History)
                    {
                        case "Purchase":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", PurchaseHDR.id);
                            }
                            break;
                        case "PurchaseReturn":
                            PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseReturnHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_PurchaseReturnHDR_Log", PurchaseReturnHDR.id);
                            }
                            break;
                        case "Sales":
                            SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesHdr != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", salesHdr.id);
                            }
                            break;
                        case "SalesReturn":
                            SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesReturnHdr != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_SalesReturnHDR_Log", salesReturnHdr.id);
                            }
                            break;
                        case "FloorSales":
                            FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (FloorSalesHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_FloorSalesHDR_Log", FloorSalesHDR.id);
                            }
                            break;
                        case "CounterSales":
                            CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CounterSalesHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_CounterSalesHDR_Log", CounterSalesHDR.id);
                            }
                            break;
                        case "POS":
                            POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (POSHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_POSHDR_Log", POSHDR.id);
                            }
                            break;
                        case "OpeningStock":
                            OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (OpeningStockHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_OpeningStockHDR_Log", OpeningStockHDR.id);
                            }
                            break;
                        case "Excess":
                            ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ExcessHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_ExcessHDR_Log", ExcessHDR.id);
                            }
                            break;
                        case "Shortage":
                            ShortageHDR ShortageHDR = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ShortageHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_ShortageHDR_Log", ShortageHDR.id);
                            }
                            break;
                        case "Damage":
                            DamageHDR DamageHDR = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DamageHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_DamageHDR_Log", DamageHDR.id);
                            }
                            break;
                        case "MaterialReceipt":
                            MaterialReceiptHDR MaterialReceiptHDR = db.MaterialReceiptHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (MaterialReceiptHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_MaterialReceiptHDR_Log", MaterialReceiptHDR.id);
                            }
                            break;
                        case "DeliveryNote":
                            DeliveryNoteHDR DeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DeliveryNoteHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_DeliveryNoteHDR_Log", DeliveryNoteHDR.id);
                            }
                            break;
                        case "StockReceipt":
                            StockReceiveHDR StockReceiveHDR = db.StockReceiveHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (StockReceiveHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_StockReceiveHDR_Log", StockReceiveHDR.id);
                            }
                            break;
                        case "StockTransfer":
                            StockTransferHDR StockTransferHDR = db.StockTransferHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (StockTransferHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_StockTransferHDR_Log", StockTransferHDR.id);
                            }
                            break;
                        case "BundleReceipt":
                            BundlingHDR BundlingReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BundlingReceipt != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", BundlingReceipt.id);
                            }
                            break;
                        case "BundleIssue":
                            BundlingHDR BundlingIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BundlingIssue != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", BundlingIssue.id);
                            }
                            break;
                        case "UnBundleReceipt":
                            BundlingHDR UnBundleReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (UnBundleReceipt != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", UnBundleReceipt.id);
                            }
                            break;
                        case "UnBundleIssue":
                            BundlingHDR UnBundleIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (UnBundleIssue != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", UnBundleIssue.id);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmNonStockItemReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptNonStockItemReport.rdlc";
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
