using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace ERPWebAPI.Controllers
{
    public class CustomersController : ApiController
    {
        public DataTable Post(SearchCustomerClass searchClass)
        {
            SqlHelper sqlHelper = new SqlHelper();
            ANIHelper aniHelper = new ANIHelper();
            SqlHelper.InitEntityConnectionString();
            List<int> accountIDs = aniHelper.GetPartyAccounts(atContext.CreateContext()).Select(x => x.id).ToList();
            StringBuilder sb = new StringBuilder();            
            foreach (int item in accountIDs)
            {
                sb.Append(item.ToString() + ",");
            }
            sb.Append("0");
            return sqlHelper.FillData(@"select al.id,LedgerCode as Code, LedgerName as Name , 
                                    isnull(sum(vdtl.HomeCurrencyAmount),0) as Balance,
									pd.Tax2No TRNumber,pd.Address1,pd.Address2,pd.Address3,pd.ContactPerson, 
                                    pd.Country, pd.MobileNumber,pd.TelephoneNumber,
                                    pd.ShippingAddress1,pd.ShippingAddress2,pd.ShippingAddress3
                                    from TB_ANI_AccountLedger al
									left join TB_ANI_VoucherDTL vdtl on vdtl.FK_AccountID = al.id
									left join TB_ADM_Party p on p.FK_Account = al.id
									left join TB_ADM_PartyDTL pd on pd.FK_PartyID = p.id
                                where al.id in ("+ sb.ToString() + ")  and LedgerName like '" + searchClass.Search + @"%'
                                group by al.id,LedgerCode, LedgerName,pd.Tax2No,pd.Address1,pd.Address2,
                                pd.Address3,pd.ContactPerson, pd.Country, pd.MobileNumber,
                                pd.TelephoneNumber,pd.ShippingAddress1,pd.ShippingAddress2,
                                pd.ShippingAddress3
                                order by LedgerName");
        }
        [Route("api/Customers2")]
        public ResultCustomers PostCustomers2(SearchCustomerClass searchClass)
        {
            DataTable dt = Post(searchClass);
            ResultCustomers result = new ResultCustomers
            {
                Data = dt,
                TotalBalance = dt.Compute("Sum(Balance)", "").ToString().ToDecimal()
            };
            return result;
        }
        [Route("api/CustomersSave")]
        public HttpResponseMessage PostCustomersSave(NewCustomer _newCustomer)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                atACCContextEntities db2 = atContext.CreateContext();
                Party _party = db2.Parties.Where(x => x.Name == _newCustomer.CustomerName).FirstOrDefault();
                if (_party != null)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
                }
                Common.LoadGlobalVariables(db2, _newCustomer.UserID.ToInt32());
                int iCurrencyID = GlobalFunctions.CompanyCurrencyID;
                ANIHelper objHelper = new ANIHelper();
                string spartyCode = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
                AccountLedger Ledger = objHelper.CreateAccount(ref db2, (int)EnContextID.ANI_Party, spartyCode, _newCustomer.CustomerName, 25, iCurrencyID, 1); //**Create Account From Party** Using Common Solution From atACCCommon.sln//
                Party m_Party = new Party();
                PartyDTL m_PartyDTL = new PartyDTL();
                //** Main Details ** Table = TB_ADM_Party//
                m_Party.ContextID = (int)EnContextID.ANI_Party;
                m_Party.LocationID = GlobalFunctions.LoginLocationID;
                m_Party.LoginUserID = GlobalFunctions.LoginUserID;
                m_Party.Code = spartyCode;
                m_Party.Name = _newCustomer.CustomerName;
                m_Party.FK_Account = Ledger.id;
                m_Party.FK_AccountGroupID = 25;
                m_Party.Status = 1;
                m_Party.FK_CurrencyHDRID = iCurrencyID;
                m_Party.ExRate = 1;
                //** Contact Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ContextID = m_Party.ContextID;
                m_PartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_PartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_PartyDTL.ContactPerson = "";
                m_PartyDTL.Address1 = _newCustomer.Address;
                m_PartyDTL.Address2 = "";
                m_PartyDTL.Address3 = "";
                m_PartyDTL.City = "";
                m_PartyDTL.State = "";
                m_PartyDTL.Country = "";
                m_PartyDTL.PostalCode = "";
                m_PartyDTL.TelephoneNumber = "";
                m_PartyDTL.MobileNumber = _newCustomer.PhoneNumber;
                m_PartyDTL.OBDate = DateTime.Now;
                m_PartyDTL.Email = "";


                int iDepoID = Common.LogInEmployee.FK_DepotID ?? 0;
                int iEmployeeID = Common.LogInEmployee.id;
                if (iEmployeeID != 0)
                {
                    m_PartyDTL.FK_EmployeeSalesRep = iEmployeeID;
                }

                m_PartyDTL.OpeningBalance = 0;
                m_PartyDTL.CreditLimit = 0;
                m_PartyDTL.DueDays = 0;
                m_PartyDTL.DayLimit = 0;
                m_PartyDTL.MinimumBalance = 0;
                m_PartyDTL.DiscountPercentage = 0;

                //** Shipping Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.ShippingContactPerson = "";
                m_PartyDTL.ShippingAddress1 = "";
                m_PartyDTL.ShippingAddress2 = "";
                m_PartyDTL.ShippingAddress3 = "";
                m_PartyDTL.ShippingPhoneNumber = "";
                m_PartyDTL.ShippingRemarks = "";
                m_PartyDTL.FK_MVCustomerType = null;
                m_PartyDTL.Tax1No = "";
                m_PartyDTL.Tax2No = _newCustomer.TRNNumber;
                m_PartyDTL.Tax3No = "";


                //** Other Details ** Table = TB_ADM_PartyDTL**//
                m_PartyDTL.BankName = "";
                m_PartyDTL.BankAccountName = "";
                m_PartyDTL.BankAccountNo = "";
                m_PartyDTL.IFSCCode = "";
                m_PartyDTL.UserField1 = "";
                m_PartyDTL.UserField2 = "";
                m_PartyDTL.userField3 = "";
                m_PartyDTL.userfield4 = "";
                m_PartyDTL.PartyGroup = "";
                m_PartyDTL.FK_PartyID = m_Party.id;
                db2.Parties.AddObject(m_Party);
                db2.PartyDTLs.AddObject(m_PartyDTL);
                db2.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        public class SearchCustomerClass
        {
            public string Search { get; set; }
        }
    }

    public class ResultCustomers
    {
        public DataTable Data { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
