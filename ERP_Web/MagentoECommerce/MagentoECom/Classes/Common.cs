using Antlr.Runtime;
using DbModel;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Data;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using System.Data.SqlClient;
using System;

namespace MagentoECom
{
    public class Common
    {
        public static string ConnectionString { get; set; }
        public static int iContextID { get; set; }
        public static int LoginLocationID { get; set; }
        public static int LoginUserID { get; set; }
        public static int FiscalPeriodID { get; set; }
        public static void LoadLogInSettings(DbEntities db, int contextID)
        {
            iContextID = contextID;
            LoginLocationID = 3;//Main Branch
            LoginUserID = 3; // Admin
            FiscalPeriodID = db.FinanPeriods.Max(x => x.id);
        }
        public static Party GetParty(DbEntities db, OrderRequest req)
        {
            bool blnNewParty = false;
            Company company = db.Companies.FirstOrDefault();
            MasterValue mvCountry = db.MasterValues.Where(x => x.id == company.FK_Country.Value).FirstOrDefault();
            PartyDTL m_PartyDTL;
            AccountLedger Ledger = new AccountLedger();
            string sPartyCode = req.customerDetails.customerId.ToString();
            Party m_Party = db.Parties.Where(x => x.Code == sPartyCode).FirstOrDefault();
            if (m_Party == null)
            {
                blnNewParty = true;
                m_Party = new Party();
                m_PartyDTL = new PartyDTL();
            }
            else
            {
                m_PartyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == m_Party.id).FirstOrDefault();
            }
            
            //** Main Details ** Table = TB_ADM_Party//
            m_Party.ContextID = iContextID;
            m_Party.LocationID = LoginLocationID;
            m_Party.LoginUserID = LoginUserID;
            m_Party.Code = req.customerDetails.customerId.ToString();
            m_Party.Name = req.customerDetails.firstName + " " + req.customerDetails.lastName;
            m_Party.PartyName2 = "";
            
            m_Party.Status =  1;
            m_Party.FK_CurrencyHDRID = company.FK_Currency;
            m_Party.FK_AccountGroupID = 25; //Debtors
            m_Party.ExRate = 1;

            if (blnNewParty)
            {
                Ledger = CreateAccount(ref db, iContextID, sPartyCode, m_Party.Name, m_Party.FK_AccountGroupID.Value, m_Party.FK_CurrencyHDRID.Value);
            }
            else
            {
                Ledger = db.AccountLedgers.Where(x => x.id == m_Party.FK_Account).FirstOrDefault();
                UpdateAccount(iContextID, m_Party.Name, m_Party.FK_AccountGroupID.Value, m_Party.FK_CurrencyHDRID.Value, Ledger);
            }
            m_Party.FK_Account = Ledger.id;
            //** Contact Details ** Table = TB_ADM_PartyDTL**//
            m_PartyDTL.ContextID = iContextID;
            m_PartyDTL.LocationID = LoginLocationID;
            m_PartyDTL.LoginUserID = LoginUserID;
            m_PartyDTL.ContactPerson = "";
            m_PartyDTL.Address1 = req.billingAddress.Address1;
            m_PartyDTL.Address2 = req.billingAddress.Address2;
            m_PartyDTL.Address3 = "";
            m_PartyDTL.City = req.billingAddress.City;
            m_PartyDTL.State = req.billingAddress.State;
            m_PartyDTL.Country = mvCountry.Name;
            m_PartyDTL.PostalCode = req.billingAddress.postcode.ToString();
            m_PartyDTL.TelephoneNumber  = req.billingAddress.phoneNumber.ToString();
            m_PartyDTL.MobileNumber = req.billingAddress.phoneNumber.ToString();
            m_PartyDTL.Email = req.billingAddress.emailAddress;

            //** Shipping Details ** Table = TB_ADM_PartyDTL**//
            m_PartyDTL.ShippingContactPerson = "";
            m_PartyDTL.ShippingAddress1 = req.shippingAddress.Address1;
            m_PartyDTL.ShippingAddress2 = req.shippingAddress.Address2;
            m_PartyDTL.ShippingAddress3 = "";
            m_PartyDTL.ShippingPhoneNumber = req.shippingAddress.phoneNumber.ToString();
            m_PartyDTL.ShippingCountry = mvCountry.Name;
            
            m_PartyDTL.ShippingRemarks = "";

            m_PartyDTL.CreditLimit = 0 ;
            m_PartyDTL.DayLimit = 0;
            m_PartyDTL.DueDays = 0;
            m_PartyDTL.MinimumBalance = 0 ;
            m_PartyDTL.DiscountPercentage = 0;
            m_PartyDTL.Commission = 0;
            
            m_PartyDTL.PartyGroup = "";
            m_PartyDTL.FK_PartyID = m_Party.id;
            if (blnNewParty)
            {
                db.Parties.AddObject(m_Party);
                db.PartyDTLs.AddObject(m_PartyDTL);
            }
            return m_Party;
        }
        public static AccountLedger CreateAccount(ref DbEntities db, int contextID, string AccountCode, string AccountName, int ParentID, int CurrencyID)
        {

            AccountLedger ledger = new AccountLedger();
            //ledger.LedgerCode = AccountCode;
            ledger.LedgerCode = getSequenceNo(459, 0, 0, "", -1);
            ledger.LedgerName = AccountName;
            ledger.LedgerName2 = "";
            ledger.FK_AccountGroupID = ParentID;
            ledger.FK_CurrencyHDRID = CurrencyID;
            ledger.ContextID = contextID;
            ledger.LoginUserID = LoginUserID;
            ledger.LocationID = LoginLocationID;
            ledger.Status = 1;
            ledger.ExRate = 1;
            db.AccountLedgers.AddObject(ledger);

            return ledger;
        }

        public static void UpdateAccount(int contextID, string AccountName, int ParentID, int CurrencyID, AccountLedger ledger)
        {

            //AccountLedger ledger = db.AccountLedgers.Where(x => x.id == CurrentID).SingleOrDefault();
            ledger.LedgerName = AccountName;
            ledger.FK_AccountGroupID = ParentID;
            ledger.FK_CurrencyHDRID = CurrencyID;
            ledger.ContextID = contextID;
            ledger.LoginUserID = LoginUserID;
            ledger.LocationID = LoginLocationID;
            ledger.LedgerName2 = "";
            ledger.Status = 1;
            
            return;
        }

        public static string getSequenceNo(int iTransactionTypeID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo, int iFinancialPeriodID)
        {
            try
            {
                DataTable dtSeq = new DataTable();

                SqlHelper sqlHelper = new SqlHelper();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionTypeID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFinancialPeriodID);
                SqlParameter paramLocationID = new SqlParameter("LocationID", LoginLocationID);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramTransactionTypeID);
                sqlParameters.Add(paramSalesOrPurchaseTypeID);
                sqlParameters.Add(paramDepoID);
                sqlParameters.Add(paramInputVNo);
                sqlParameters.Add(paramFiscalPeriodID);
                sqlParameters.Add(paramLocationID);

                dtSeq = sqlHelper.ExecuteProcedure("sp_GetSequenceNumber", sqlParameters).Tables[0];
                if (dtSeq.Rows.Count > 0)
                {
                    return dtSeq.Rows[0][0].ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static bool ValidateUser(string userName, string password)
        {
            SqlHelper sqlHelper = new SqlHelper();
            return Convert.ToInt16(sqlHelper.ExecuteScalar("select count(id) from TB_ADM_LoginUser where [Status] = 1 and UserName = '" 
                    + userName + "' and Password = '" + password + "'")) > 0;
        }
    }
}
