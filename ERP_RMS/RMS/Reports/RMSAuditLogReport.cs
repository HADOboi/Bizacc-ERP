using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using RMS.Controls;
using RMS.Forms;

namespace RMS.Reports
{
    public partial class RMSAuditLogReport : Form
    {
        public RMSAuditLogReport()
        {
            InitializeComponent();
        }
        #region Populate Events
        
        private void SelectButtonMasters()
        {
            try
            {
                TabAuditLog.SelectedTab = tabMasters;
                chkSelectAll.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonTransaction()
        {
            try
            {
                TabAuditLog.SelectedTab = tabTransaction;
                chkSelectAll.Checked = false;
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
        private void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {

                if (TabAuditLog.SelectedTab == tabMasters)
                {
                  
                    using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                    {
                        conn.Open();

                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SPRMS_AuditLogMasters";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        //List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        SqlParameter paramDateFrom = new SqlParameter("TransactionFrom", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("TransactionTo", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;
                        SqlParameter paramProduct = new SqlParameter("pdt", SqlDbType.Int);
                        paramProduct.Value = chkProduct.Checked ? 1 : 0;

                        SqlParameter paramParty = new SqlParameter("pty", SqlDbType.Int);
                        paramParty.Value = chkParty.Checked ? 1 : 0;
                        SqlParameter paramSlab = new SqlParameter("slab", SqlDbType.Int);
                        paramSlab.Value = chkSlab.Checked ? 1 : 0;
                        SqlParameter paramGroup = new SqlParameter("pg", SqlDbType.Int);
                        paramGroup.Value = chkGroup.Checked ? 1 : 0;

                        SqlParameter paramwaiter = new SqlParameter("wat", SqlDbType.Int);
                        paramwaiter.Value = chkWaiter.Checked ? 1 : 0;
                        SqlParameter paramBranch = new SqlParameter("br", SqlDbType.Int);
                        paramBranch.Value = chkBranch.Checked ? 1 : 0;
                       
                        SqlParameter paramDeliveryMan = new SqlParameter("der", SqlDbType.Int);
                        paramDeliveryMan.Value = chkDeliveyMan.Checked ? 1 : 0;
                        SqlParameter paramAdd = new SqlParameter("Add", SqlDbType.Int);
                        paramAdd.Value = chkAdd.Checked ? 1 : 0;
                        SqlParameter paramUpdate = new SqlParameter("Update", SqlDbType.Int);
                        paramUpdate.Value = chkUpdate.Checked ? 1 : 0;
                        SqlParameter paramDelete = new SqlParameter("Delete", SqlDbType.Int);
                        paramDelete.Value = chkDelete.Checked ? 1 : 0;


                        
                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramProduct);
                        cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramParty);
                        cmd.Parameters.Add(paramSlab);
                        cmd.Parameters.Add(paramGroup);
                        cmd.Parameters.Add(paramwaiter);
                     
                        cmd.Parameters.Add(paramDeliveryMan);
                        cmd.Parameters.Add(paramAdd);
                        cmd.Parameters.Add(paramUpdate);
                        cmd.Parameters.Add(paramDelete);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtAuditLogMasters = new DataTable();
                        dad.Fill(dtAuditLogMasters);
                        dtAuditLogMasters.TableName = "dtRMSAuditLogMasters";
                        if (dtAuditLogMasters.Rows.Count > 0)
                        {
                            string sReportPath = Application.StartupPath + "\\RMS.Reports\\RMSAuditLogMasters.rdlc";
                            frmreportRdl frm = new frmreportRdl();
                            frm.Show();
                            frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                            frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                            frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                            frm.reportViewer1.LocalReport.DataSources.Clear();
                            ReportDataSource rds = new ReportDataSource(dtAuditLogMasters.TableName, dtAuditLogMasters);
                            frm.reportViewer1.LocalReport.DataSources.Add(rds);
                            ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                            frm.reportViewer1.LocalReport.SetParameters(parCompany);
                            ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                            frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                            ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Audit Log Masters");
                            frm.reportViewer1.LocalReport.SetParameters(parReportCaption);
                            ReportParameter parAmountFormat = new ReportParameter("AmountFormat", Common.ReportAmountFormat);
                            frm.reportViewer1.LocalReport.SetParameters(parAmountFormat);
                            ReportParameter parFromDate = new ReportParameter("DateFrom", dtfrom.Value.ToShortDateString());
                            frm.reportViewer1.LocalReport.SetParameters(parFromDate);
                            ReportParameter parToDate = new ReportParameter("DateTo", dtto.Value.ToShortDateString());
                            frm.reportViewer1.LocalReport.SetParameters(parToDate);
                            ReportParameter parQtyFormat = new ReportParameter("QtyFormat", Common.ReportQtyFormat);
                            frm.reportViewer1.LocalReport.SetParameters(parQtyFormat);
                            frm.reportViewer1.RefreshReport();
                        }
                        else { MessageBox.Show("Record not found"); }

                    }
                }
                else if (TabAuditLog.SelectedTab == tabTransaction)
                {
                    using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                    {
                        conn.Open();

                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SPRMS_AuditLogTransactions";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        //List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        SqlParameter paramDateFrom = new SqlParameter("TransactionFrom", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("TransactionTo", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;

                        SqlParameter paramVoucherDate = new SqlParameter("VoucherDate", SqlDbType.Int);
                        paramVoucherDate.Value = rbtVoucherDate.Checked ? 1 : 0;
//                        @` datetime, @` datetime,
//@Add int, @Update int, @Delete int, @` tinyint,@` int, @` int, @CA int, @CH int, @ON int, @CRD int, @EW int )

                  
                        SqlParameter paramKot = new SqlParameter("SI", SqlDbType.Int);
                        paramKot.Value = chkKOT.Checked ? 1 : 0;
                        SqlParameter paramKotOrder = new SqlParameter("KO", SqlDbType.Int);
                        paramKotOrder.Value = chkKotOrder.Checked ? 1 : 0;
                        SqlParameter paramTakeaway = new SqlParameter("ta", SqlDbType.Int);
                        paramTakeaway.Value = chkTakeaway.Checked ? 1 : 0;
                        SqlParameter paramDelivey = new SqlParameter("de", SqlDbType.Int);
                        paramDelivey.Value = chkDelivey.Checked ? 1 : 0;
                        SqlParameter paramDriveThru = new SqlParameter("dt", SqlDbType.Int);
                        paramDriveThru.Value = chkDriveThru.Checked ? 1 : 0;
                        SqlParameter paramQuickServe = new SqlParameter("qs", SqlDbType.Int);
                        paramQuickServe.Value = chkQuickServe.Checked ? 1 : 0;
                        SqlParameter paramDinein = new SqlParameter("di", SqlDbType.Int);
                        paramDinein.Value = chkDinein.Checked ? 1 : 0;

                        SqlParameter paramCash = new SqlParameter("CA", SqlDbType.Int);
                        paramCash.Value = chkCash.Checked ? 1 : 0;

                        SqlParameter paramCheque = new SqlParameter("CH", SqlDbType.Int);
                        paramCheque.Value = chkCheque.Checked ? 1 : 0;

                        SqlParameter paramOnlinePayment = new SqlParameter("ON", SqlDbType.Int);
                        paramOnlinePayment.Value = chkOnlinePayment.Checked ? 1 : 0;
                        SqlParameter paramCard = new SqlParameter("CRD", SqlDbType.Int);
                        paramCard.Value = chkCard.Checked ? 1 : 0;
                        SqlParameter paramEWallet = new SqlParameter("EW", SqlDbType.Int);
                        paramEWallet.Value = chkEWallet.Checked ? 1 : 0;
                        SqlParameter paramAdd = new SqlParameter("Add", SqlDbType.Int);
                        paramAdd.Value = chkAdd.Checked ? 1 : 0;
                        SqlParameter paramUpdate = new SqlParameter("Update", SqlDbType.Int);
                        paramUpdate.Value = chkUpdate.Checked ? 1 : 0;
                        SqlParameter paramDelete = new SqlParameter("Delete", SqlDbType.Int);
                        paramDelete.Value = chkDelete.Checked ? 1 : 0;

                       // SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramVoucherDate);
                        //  cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramCard);
                        cmd.Parameters.Add(paramCash);
                        cmd.Parameters.Add(paramOnlinePayment);
                        cmd.Parameters.Add(paramCheque);
                        cmd.Parameters.Add(paramEWallet);
                        cmd.Parameters.Add(paramKot);
                        cmd.Parameters.Add(paramKotOrder);
                        cmd.Parameters.Add(paramTakeaway);
                        cmd.Parameters.Add(paramDelivey);
                        cmd.Parameters.Add(paramDriveThru);
                        cmd.Parameters.Add(paramDinein);
                        cmd.Parameters.Add(paramQuickServe);
                        cmd.Parameters.Add(paramAdd);
                        cmd.Parameters.Add(paramUpdate);
                        cmd.Parameters.Add(paramDelete);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtAuditLogTransaction = new DataTable();
                        dad.Fill(dtAuditLogTransaction);
                        if (dtAuditLogTransaction.Rows.Count > 0)
                        {
                            dtAuditLogTransaction.TableName = "dtRMSAuditLogTransactions";
                            string sReportPath = Application.StartupPath + "\\RMS.Reports\\RMSAuditLogTransaction.rdlc";
                            frmreportRdl frm = new frmreportRdl();
                            frm.Show();
                            frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                            frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                            frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                            frm.reportViewer1.LocalReport.DataSources.Clear();
                            ReportDataSource rds = new ReportDataSource(dtAuditLogTransaction.TableName, dtAuditLogTransaction);
                            frm.reportViewer1.LocalReport.DataSources.Add(rds);
                            ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                            frm.reportViewer1.LocalReport.SetParameters(parCompany);
                            ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                            frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                            ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Audit Log Transaction");
                            frm.reportViewer1.LocalReport.SetParameters(parReportCaption);
                            ReportParameter parAmountFormat = new ReportParameter("AmountFormat", Common.ReportAmountFormat);
                            frm.reportViewer1.LocalReport.SetParameters(parAmountFormat);
                            ReportParameter parFromDate = new ReportParameter("DateFrom", dtfrom.Value.ToShortDateString());
                            frm.reportViewer1.LocalReport.SetParameters(parFromDate);
                            ReportParameter parToDate = new ReportParameter("DateTo", dtto.Value.ToShortDateString());
                            frm.reportViewer1.LocalReport.SetParameters(parToDate);
                            ReportParameter parQtyFormat = new ReportParameter("QtyFormat", Common.ReportQtyFormat);
                            frm.reportViewer1.LocalReport.SetParameters(parQtyFormat);
                            frm.reportViewer1.RefreshReport();
                        }
                        else {
                            MessageBox.Show("Record not found");
                        }

                    }
                    
                    
                }
            }
            catch (Exception ex)
            {
                //trans.Rollback();
                AnimatedMsgBox.Show(ex.Message, "RMS");
                return;
            }
        }
        private void skyPanel2_Paint(object sender, PaintEventArgs e)
        {

        }



        private void rbtMasters_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                
                SelectButtonMasters();
            }
            catch (Exception)
            {
                throw;
            }
        }
       
        private void rbtTransaction_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtTransaction.Checked)
                {
                    pnlPeriod.Enabled = true;
                }
                else
                {
                    pnlPeriod.Enabled = false;
                    rbtModifiedDate.Checked = true;
                }
                chkKOT.Checked = false;
                chkKotOrder.Checked = false;
                SelectButtonTransaction();
            }
            catch (Exception)
            {
                throw;
            }
        }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cgrpVouchers_CheckedChanged(object childControl)
        {
            try
            {
                if (cgrpVouchers.Checked == true)
                {
                    chkCard.Checked = true;
                    chkCash.Checked = true;
                    chkCheque.Checked = true;
                    chkOnlinePayment.Checked = true;
                    chkEWallet.Checked = true;
                }
                else
                    if (cgrpVouchers.Checked == false)
                    {
                        chkCard.Checked = false;
                        chkCash.Checked = false;
                        chkCheque.Checked = false;
                        chkOnlinePayment.Checked = false;
                        chkEWallet.Checked = false;
                    }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void chkSelectAll_CheckedChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (TabAuditLog.SelectedTab == tabMasters)
                {
                    if (chkSelectAll.Checked == true)
                    {
                        chkProduct.Checked = true;
                        chkGroup.Checked = true;
                        chkWaiter.Checked = true;
                        chkBranch.Checked = true;
                        chkSlab.Checked = true;
                        chkDeliveyMan.Checked = true;

                        chkParty.Checked = true;
                        grpMasters.Enabled = false;
                    }
                    else if (chkSelectAll.Checked == false)
                    {
                      
                            chkProduct.Checked = false;
                            chkGroup.Checked = false;
                            chkWaiter.Checked = false;
                            chkBranch.Checked = false;
                            chkSlab.Checked = false;
                            chkDeliveyMan.Checked = false;
                            chkParty.Checked = false;
                            grpMasters.Enabled = false;
                      
                        grpMasters.Enabled = true;
                   }
                }
                else if (TabAuditLog.SelectedTab == tabTransaction)
                {
                    if (chkSelectAll.Checked==true)
                    {
                        cgrpVouchers.Checked = true;
                        cgrpInvoice.Checked = true;
                        chkKOT.Checked = true;
                        chkKotOrder.Checked = true;
                        chkTakeaway.Checked = true;
                        chkDelivey.Checked = true;

                        chkQuickServe.Checked = true;
                        chkDriveThru.Checked = true;
                        chkDinein.Checked = true;
                        cgrpVouchers.Enabled = false;
                        cgrpInvoice.Enabled = false;
                    }
                    else if (chkSelectAll.Checked == false)
                    {
                        cgrpVouchers.Checked = false;
                        cgrpInvoice.Checked = false;
                        chkKOT.Checked = false;
                        chkDelivey.Checked = false;

                        chkTakeaway.Checked = false;
                        chkQuickServe.Checked = false;
                        chkDriveThru.Checked = false;
                        chkDinein.Checked = false;

                        chkKotOrder.Checked = false;
                        cgrpInvoice.Enabled = true;
                        cgrpVouchers.Enabled = true;

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void chktime_CheckedChanged(object sender, EventArgs e)
        {
            if (chktime.Checked)
            {
                dtfrom.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
                dtto.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
            }
            else
            {
                dtfrom.CustomFormat = "dd/MMM/yyyy";
                dtto.CustomFormat = "dd/MMM/yyyy";
            }
        }

        private void RMSAuditLogReport_Load(object sender, EventArgs e)
        {

            try
            {
                dtfrom.Value = DateTime.Today;
                dtto.Value = DateTime.Today.AddDays(1);
                dtto.Value = dtto.Value.AddMilliseconds(-001);
                //dtfrom.CustomFormat = "MM/dd/yyyy";
                //dtto.CustomFormat = "MM/dd/yyyy";
                SelectButtonMasters();
                cgrpVouchers.Checked = false;
                pnlPeriod.Enabled = false;
                cgrpInvoice.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void cgrpInvoice_CheckedChanged(object childControl)
        {
            try
            {
                if (cgrpInvoice.Checked == true)
                {
                    chkKotOrder.Checked = true;
                    chkKOT.Checked = true;
                    chkDelivey.Checked = true;
                    chkTakeaway.Checked = true;
                    chkQuickServe.Checked = true;
                    chkDriveThru.Checked = true;
                    chkDinein.Checked = true;
                }
                else
                    if (cgrpInvoice.Checked == false)
                    {
                        chkKotOrder.Checked = false;
                        chkKOT.Checked = false;
                    chkDelivey.Checked = false;
                    chkTakeaway.Checked = false;
                    chkQuickServe.Checked = false;
                    chkDriveThru.Checked = false;
                    chkDinein.Checked = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void tabMasters_Click(object sender, EventArgs e)
        {

        }
    }
}

