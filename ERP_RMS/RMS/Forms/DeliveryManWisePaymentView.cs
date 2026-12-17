using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMS.Controls;

namespace RMS.Forms
{
    public partial class DeliveryManWisePaymentView : Form
    {
        DataTable dtBills;
        public DeliveryManWisePaymentView()
        {
            InitializeComponent();
            dtfrom.Value = DateTime.Now;
            dtto.Value = DateTime.Now;
        }
        private void PopulateData()
        {
            if (btnDeliveryMan.Tag == null) { return; }
            dtBills = new DataTable();
            string sql = @"select hdr.id, hdr.VoucherDate,hdr.VoucherNo,hdr.FK_CashAccountID as PartyID,al.LedgerName as Party,hdr.FK_SalesAccountID,hdr.FK_CurrencyHDRID,hdr.ExRate,hdr.GrandTotal
                ,isnull(dman.Name,'') as DeliveryMan,hdr.FK_PaymentVoucherHDRID
                ,isnull(cashpay.Payment,0) as CashPaid
                ,isnull(cardpay.Payment,0) as CardPaid
                ,(hdr.GrandTotal-(isnull(cashpay.Payment,0)+isnull(cardpay.Payment,0))) as Balance
                 from TB_RMS_KOTHDR  hdr
                inner join TB_ANI_AccountLedger al on hdr.FK_CashAccountID=al.id
                left join TB_ADM_Employee dman on dman.id=hdr.DeliveryMan
                left join TB_RMS_RMSPayment cashpay on cashpay.FK_KOTHDRID=hdr.id and cashpay.isCash=1 
                left join TB_RMS_RMSPayment cardpay on cardpay.FK_KOTHDRID=hdr.id and cardpay.isCash=0 and cardpay.FK_MVInstrumentTypeID=" + (int)ENMVInstrumentType.CreditCard;
                sql=sql + @" where convert(date,hdr.VoucherDate) between '" + dtfrom.Value.ToString("yyyyMMdd") + @"' and '" + dtto.Value.ToString("yyyyMMdd") + @"'
                and hdr.BilledStatus=1 and hdr.DeliveryMan=" + btnDeliveryMan.Tag.ToString().ToInt32() + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.Delivery;
            if(radPaid.Checked)
            {
                sql = sql + " and (isnull(cashpay.Payment,0)+isnull(cardpay.Payment,0))>0";
            }
            else if(radNotPaid.Checked)
            {
                sql = sql + " and (isnull(cashpay.Payment,0)+isnull(cardpay.Payment,0))=0";
            }

            dtBills= DbHelper.FillData(sql);

            BindGrid();
            
        }
        private void BindGrid()
        {
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = null;
            dgdetails.DataSource = dtBills.DefaultView;
        }
        private void btnDeliveryMan_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            DeliveryManListView frm = new DeliveryManListView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnDeliveryMan.Tag = frm.SelectedDeliveryManID;
                btnDeliveryMan.Text = Common.getEmployeeNameFromID(frm.SelectedDeliveryManID);
                PopulateData();
            }
            this.Cursor = Cursors.Default;
        }

        private void dtfrom_ValueChanged(object sender, EventArgs e)
        {
            PopulateData();
        }

        private void dtto_ValueChanged(object sender, EventArgs e)
        {
            PopulateData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnclose2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.DefaultCashAccount == 0) { AnimatedMsgBox.Show("Default cash account must be set!");return; }
            if (Properties.Settings.Default.DefaultBankAccount == 0) { AnimatedMsgBox.Show("Default bank account must be set!"); return; }
            if (Properties.Settings.Default.DefaultCardType == 0) { AnimatedMsgBox.Show("Default card type must be set!"); return; }
            pbar.Minimum = 0;
            pbar.Maximum = dtBills.Rows.Count;
            int i = 1;
            pbar.Value = 0;
            foreach (DataRow drow in dtBills.Rows)
            {
                using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                {
                    conn.Open();
                    SqlTransaction _trans = conn.BeginTransaction();
                    try
                    {
                        PaymentPosting(drow, _trans);
                        _trans.Commit();
                    }
                    catch(Exception ex)
                    {
                        AnimatedMsgBox.Show(ex.Message);
                        _trans.Rollback();
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
                pbar.Value = i;
                Application.DoEvents();
                i++;
            }
            MessageBox.Show("Payment Posting Updated...");
            PopulateData();
        }
        #region PostPayments
        private void PaymentPosting(DataRow drow,SqlTransaction _trans)
        {
            int ihdrid = drow["id"].ToString().ToInt32();
            if (ihdrid == 0) { return; }
            decimal dcmCashPayment = drow["CashPaid"].ToString().ToDecimal();
            decimal dcmCardPayment = drow["CardPaid"].ToString().ToDecimal();
            int iPartyID = drow["PartyID"].ToString().ToInt32();
            string sParty = drow["Party"].ToString();
            bool blnPartyUnderCashInHand = Common.isUnderCashInHand(iPartyID);
            int iPaymentVoucherHDRID=drow["FK_PaymentVoucherHDRID"] ==DBNull.Value?0:drow["FK_PaymentVoucherHDRID"].ToString().ToInt32();
                DateTime dtVoucherDate = drow["VoucherDate"].ToString().ToDateTime();
            string sBillNo = drow["VoucherNo"].ToString();
            string sVoucherNo = "GL-KOT-PAY-" + sBillNo;
            decimal dcmGrandTotal = drow["GrandTotal"].ToString().ToDecimal();
            int iCashAccountID = Properties.Settings.Default.DefaultCashAccount;
            int iSelectedBankAccount = Properties.Settings.Default.DefaultBankAccount;
            string sBankName = Common.getLedgerNameFromID(iSelectedBankAccount);
            // Delete Posting
            string sql = "update TB_RMS_KOTHDR SET FK_PaymentVoucherHDRID=null where id=" + ihdrid;
            DbHelper.ExecuteNonQuery(sql, _trans);
             sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iPaymentVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = "delete from TB_ANI_VoucherHDR where id=" + iPaymentVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = "delete from TB_RMS_RMSPayment where FK_KOTHDRID=" + ihdrid;
            DbHelper.ExecuteNonQuery(sql, _trans);
            // Voucher HDR
             sql = @"insert into TB_ANI_VoucherHDR(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
              ,VoucherNo,FK_FiscalPeriodID,VoucherDate,FK_TransactionCurrencyID,VoucherTotal,ReferenceNumber,TransactionType,FK_SessionID)
              values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + ",'" + sVoucherNo + @"'
              ," + Common.iCurrentFinancialPeriodID + ",'" + dtVoucherDate.ToString("yyyyMMdd HH: mm: ss") + "'," + Common.iCurrencyID + @"
              ," + dcmGrandTotal + ",'" + sBillNo + "','KOT'," + Common.iSessionID + ")";
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = " select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Connection = _trans.Connection;
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _trans;
            cmd.CommandTimeout = 0;
            Object objResult = cmd.ExecuteScalar();
            if (objResult != null)
            {
                iPaymentVoucherHDRID = objResult.ToString().ToInt32();
            }
                #region isCash
                if (dcmCashPayment > 0) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                       
                        string sAccountName = Common.getLedgerNameFromID(iCashAccountID);
                        // Debit to Cash Account
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + iCashAccountID + ",'" + sParty + "',1," + dcmCashPayment + "," + dcmCashPayment + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);

                        // Credit From Party Account
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + iPartyID + ",'" + sAccountName + "',1," + drow["CashPaid"].ToString().ToDecimal() * -1 + "," + drow["CashPaid"].ToString().ToDecimal() * -1 + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                    }
                }
                #endregion
                #region Non Cash
                if (dcmCardPayment > 0)
                {
                    // Debit to Credit Card Received
                    sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                    sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                    sql += "," + (int)ENAccountLedgers.CreditCardReceived_16 + ",'Sales Account',1," + dcmCardPayment + "," + dcmCardPayment + ",'',''," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    if (!blnPartyUnderCashInHand)
                    {
                        // Credit From Party Account
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + iPartyID + ",'Credit Card Received',1," + dcmCardPayment * -1 + "," + dcmCardPayment * -1 + ",'','')";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                    }
                    //Debit to Bank Account
                    sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                    sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                    sql += "," + iSelectedBankAccount + ",'Credit Card Received',1," + dcmCardPayment + "," + dcmCardPayment + ",'',''," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    //Credit From Credit Card Received
                    sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                    sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                    sql += "," + (int)ENAccountLedgers.CreditCardReceived_16 + ",'" + sBankName + "',1," + dcmCardPayment * -1 + "," + dcmCardPayment * -1 + ",'',''," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
            #endregion
                if (dcmCashPayment>0)
                {
                    sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                    FK_KOTHDRID,isCash,InstrumentNo,Payment,FK_AccountID)
                            values(" + Common.iCurrentBranchID + "," + Common.iCurrentUserID + "," + Common.iCurrentFinancialPeriodID
                    + "," + ihdrid + ",1,''," + dcmCashPayment + "," + iCashAccountID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
                if (dcmCardPayment>0)
                {
                    sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                    FK_KOTHDRID,isCash,FK_MVInstrumentTypeID,InstrumentNo,FK_MVCardType,Payment,FK_AccountID)
                            values(" + Common.iCurrentBranchID + "," + Common.iCurrentUserID + "," + Common.iCurrentFinancialPeriodID
                    + "," + ihdrid + ",0," + (int)ENMVInstrumentType.CreditCard + ",'',"
                    + Properties.Settings.Default.DefaultCardType + ","
                    + dcmCardPayment + "," + iSelectedBankAccount + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
                sql = "update TB_RMS_KOTHDR SET FK_PaymentVoucherHDRID=" + iPaymentVoucherHDRID + " where id=" + ihdrid;
                DbHelper.ExecuteNonQuery(sql, _trans);
        }
        #endregion

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            PopulateData();
        }

        private void radNotPaid_CheckedChanged(object sender, EventArgs e)
        {
            PopulateData();
        }

        private void radPaid_CheckedChanged(object sender, EventArgs e)
        {
            PopulateData();
        }
    }
}
