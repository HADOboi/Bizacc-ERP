using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Reflection;
using System.Data.OleDb;
using System.IO;
using System.Xml.Serialization;
namespace Import
{
    public partial class ImportView : FormBase
    {
        #region Private Variable
        DataTable dtMappings;
        DataTable dtExcelTbls;
        DataTable dtExcelColumns;
        string selectedSheet;
        DataTable dtExSupplier;
        DataTable dtExAgent;
        DataTable dtExEmployee;
        DataTable dtExParty;
        DataTable dtExProductGroup;
        DataTable dtExProduct;
        DataTable dtExOpeningBalance;
        DataTable dtExOpeningStock;
        DataTable dtExProductBatch;
        DataTable dtExProductSlab;
        DataTable dtExBillWiseOpening;
        DataTable dtExAccountGroup;
        DataTable dtExAccountLedger;
        OpeningStockHDR _openingStockHdr;
        OpeningBalanceHDR _openingBalanceHDR;
        List<OpeningStockDTL> entOpeningStockDTL;
        List<OpeningBalanceDTL> entOpeningBalanceDTL;
        ANIHelper anihelper;
        ENMVMTTransactionType transType;
        VoucherHDR entVoucherHdr;
        List<string> _BillwiseTypes;
        int PartyUnder;
        int SupplierUnder;
        bool entDuplicateProductNameCreation;
        Int64 ImportCount;
        #endregion

        #region Constructor
        public ImportView()
        {
            InitializeComponent();
            _BillwiseTypes = new List<string>() { "PI", "PR", "SI", "SR", "SVPI", "SVSI" };
            transType = ENMVMTTransactionType.OpeningStock;
            anihelper = new ANIHelper();
            GlobalFunctions.LoginSessionID = anihelper.GetSessionID(GlobalFunctions.LoginUserID);
            GlobalFunctions._oemData = ReadOEMData();
            
            if (GlobalFunctions._oemData != null)
            {
                this.Icon = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.IConData).ToIcon();
            }
        }
        #endregion

        #region Private Variable

        #endregion

        #region Framework Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ImportView_Load(object sender, EventArgs e)
        {
            pnlDelete.Visible = false;
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (radSupplier.Checked)
                {
                    fnCreateSuppliers();
                }
                if (radParty.Checked)
                {
                    fnCreateParties();
                }
                if (radProduct.Checked)
                {
                    fnCreateProducts();
                }
                if (radProductGroup.Checked)
                {
                    fnCreateProductGroups();
                }
                if (radOpeningStock.Checked)
                {
                    fnCreateOpeningStocks();
                }
                if (radProductBatch.Checked)
                {
                    fnCreateProductBatches();
                }
                if (radProductSlab.Checked)
                {
                    fnCreateProductSlabs();
                }
                if (radBillWiseOpening.Checked)
                {
                    fnCreateBillWiseOpening();
                }
                if (radAccountGroup.Checked)
                {
                    fnCreateAccountGroups();
                }
                if (radAccountLedger.Checked)
                {
                    fnCreateAccountLedgers();
                }
                if (radAgent.Checked)
                {
                    fnCreateAgents();
                }
                if (radOpeningBalance.Checked)
                {
                    fnCreateOpeningBalance();
                }
                if (radEmployee.Checked)
                {
                    fnCreateEmployees();
                }
            }
            catch (Exception ex)
            {                
                ExceptionManager.Process(ex);
                return;
            }
        }
        #endregion 

        #region Supplier Methods
        public bool ValidateSupplierMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow OpeningBalance = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "OpeningBalance").SingleOrDefault();
            DataRow BalanceType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BalanceType").SingleOrDefault();
            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgSupplierCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgSupplierName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (OpeningBalance["Source"].ToString2() != "" && BalanceType != null && BalanceType["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgOpeningBalance + " "+MessageKeys.MsgType + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadSupplierFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "GroupUnder"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountDescription"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "City"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "State"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Country"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PostalCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Telephone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Mobile"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Email"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "LicenseNumber"; dtMappings.Rows.Add(drow);
           
            drow = dtMappings.NewRow(); drow["Destination"] = "OpeningBalance"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BalanceType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "OBDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Multirate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "CreditLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DayLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DueDays"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MinimumBalance"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DiscountPercentage"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax1Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax2Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax3Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "StateCode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "BankName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountNumber"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SWIFTCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Userfield4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AgentCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "RefAgentName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SupplierGroup"; dtMappings.Rows.Add(drow);
           

            // bindMapp.DataSource = null;
            // dgMapp.DataSource = null;
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateSuppliers()
        {
            try
            {
                if (!ValidateSupplierMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExSupplier = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExSupplier);
                    double i = 0;
                    double dcCount = dtExSupplier.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    ImportCount = 0;
                    foreach (DataRow drow in dtExSupplier.Rows)
                    {
                        if(fnCreateSupplier(drow)) ImportCount++;
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(ImportCount + " " + MessageKeys.MsgSuppliersImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool ValidateSupplier(Supplier supplier, SupplierDTL supplierDTL)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                if (db.Suppliers.Where(x => x.Code == supplier.Code).Any())
                {
                    return false;
                }
            }
            return true;
        }
        private string GetSeqNoSupplier()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Supplier, 0, 0,"");
        }
        private bool fnCreateSupplier(DataRow drow)
        {
            if (drow["Name"].ToString() == "") { return false; }
            if (drow["Code"].ToString() == "") 
            {
                drow["Code"] = GetSeqNoSupplier();
            }
            
           atACCContextEntities db = atContext.CreateContext();
           string sGroup = drow["GroupUnder"].ToString();
           AccountGroup _accountgroup = db.AccountGroups.Where(x => x.GroupName == sGroup).FirstOrDefault();
           if (_accountgroup != null)
           {
               SupplierUnder = _accountgroup.id.ToInt32();
           }
           else
           {
               SupplierUnder = (int)ENAccountGroups.Debtors;
           }

            Supplier supplier = new Supplier();
            supplier.Code =dtExSupplier.Columns.Contains("Code")? drow["Code"].ToString():"";
            supplier.Name = dtExSupplier.Columns.Contains("Name") ? drow["Name"].ToString() : "";
            supplier.SupplierName2 = dtExSupplier.Columns.Contains("AccountDescription") ? drow["AccountDescription"].ToString() : "";
            
            supplier.FK_AccountGroupID = SupplierUnder;
            supplier.LocationID = GlobalFunctions.LoginLocationID;
            supplier.LoginUserID = GlobalFunctions.LoginUserID;
            supplier.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
            supplier.ExRate = 1;
            string _AccountDescription = dtExSupplier.Columns.Contains("AccountDescription") ? drow["AccountDescription"].ToString() : "";
            AccountLedger accountledger = anihelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, supplier.Code, supplier.Name, SupplierUnder, GlobalFunctions.CompanyCurrencyID, 1, _AccountDescription);
            supplier.FK_Account = accountledger.id;
            db.Suppliers.AddObject(supplier);
            SupplierDTL supplierDtl = new SupplierDTL();
            supplierDtl.LocationID = GlobalFunctions.LoginLocationID;
            supplierDtl.LoginUserID = GlobalFunctions.LoginUserID;
            supplier.Status = 1;

            supplierDtl.ContactPerson = dtExSupplier.Columns.Contains("ContactPerson") ? drow["ContactPerson"].ToString() : "";
            supplierDtl.Address1 = dtExSupplier.Columns.Contains("Address1") ? drow["Address1"].ToString() : "";
            supplierDtl.Address2 = dtExSupplier.Columns.Contains("Address2") ? drow["Address2"].ToString() : "";
            supplierDtl.Address3 = dtExSupplier.Columns.Contains("Address3") ? drow["Address3"].ToString() : "";
            supplierDtl.City = dtExSupplier.Columns.Contains("City") ? drow["City"].ToString() : "";
            supplierDtl.State = dtExSupplier.Columns.Contains("State") ? drow["State"].ToString() : "";
            supplierDtl.Country = dtExSupplier.Columns.Contains("Country") ? drow["Country"].ToString() : "";
            supplierDtl.PostalCode = dtExSupplier.Columns.Contains("PostalCode") ? drow["PostalCode"].ToString() : "";
            supplierDtl.TelephoneNumber = dtExSupplier.Columns.Contains("Telephone") ? drow["Telephone"].ToString() : "";
            supplierDtl.MobileNumber = dtExSupplier.Columns.Contains("Mobile") ? drow["Mobile"].ToString() : "";
            supplierDtl.Email = dtExSupplier.Columns.Contains("Email") ? drow["Email"].ToString() : "";
            supplierDtl.LicenseNo = dtExSupplier.Columns.Contains("LicenseNumber") ? drow["LicenseNumber"].ToString() : "";

            
            supplierDtl.OpeningBalance = dtExSupplier.Columns.Contains("OpeningBalance") ? drow["OpeningBalance"].ToString().ToDecimal() : 0;
            if (dtExSupplier.Columns.Contains("BalanceType"))
            {
                if (drow["BalanceType"].ToString() == "Debit")
                {
                    supplierDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
                }
                else
                {
                    supplierDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Credit;
                }
            }
            else
            {
                supplierDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
            }
            supplierDtl.OBDate = dtExSupplier.Columns.Contains("OBDate") ? drow["OBDate"].ToString().toDateTime() : DateTime.Now;
            string _Multirate = dtExSupplier.Columns.Contains("Multirate") ? drow["Multirate"].ToString() : "";
            if (_Multirate != "")
            {
                MultiRate mulrate = db.MultiRates.Where(x => x.RateName == _Multirate).SingleOrDefault();
                if (mulrate != null) { supplierDtl.FK_Multirate = mulrate.id; }
            }
            supplierDtl.CreditLimit = dtExSupplier.Columns.Contains("CreditLimit") ? drow["CreditLimit"].ToString().ToDecimal() : 0;
            supplierDtl.DayLimit = dtExSupplier.Columns.Contains("DayLimit") ? drow["DayLimit"].ToString().ToDecimal() : 0;
            supplierDtl.DueDays = dtExSupplier.Columns.Contains("DueDays") ? drow["DueDays"].ToString().ToInt32() : 0;
            supplierDtl.MinimumBalance = dtExSupplier.Columns.Contains("MinimumBalance") ? drow["MinimumBalance"].ToString().ToDecimal() : 0;
            supplierDtl.DiscountPercentage = dtExSupplier.Columns.Contains("DiscountPercentage") ? drow["DiscountPercentage"].ToString().ToDecimal() : 0;
            supplierDtl.Tax1No = dtExSupplier.Columns.Contains("Tax1Number") ? drow["Tax1Number"].ToString() :"";
            supplierDtl.Tax2No = dtExSupplier.Columns.Contains("Tax2Number") ? drow["Tax2Number"].ToString() : "";
            supplierDtl.Tax3No = dtExSupplier.Columns.Contains("Tax3Number") ? drow["Tax3Number"].ToString() : "";
            string _StateCode = dtExSupplier.Columns.Contains("StateCode") ? drow["StateCode"].ToString() : "";
            if (_StateCode != "")
            {
                MasterValue statecode = db.MasterValues.Where(x => x.Name == _StateCode).SingleOrDefault();
                if (statecode != null) { supplierDtl.FK_StateCode = statecode.id; }
                else { supplierDtl.FK_StateCode = null; }
            }

            supplierDtl.BankName = dtExSupplier.Columns.Contains("BankName") ? drow["BankName"].ToString() : "";
            supplierDtl.BankAccountName = dtExSupplier.Columns.Contains("AccountName") ? drow["AccountName"].ToString() : "";
            supplierDtl.BankAccountNo = dtExSupplier.Columns.Contains("AccountNumber") ? drow["AccountNumber"].ToString() : "";
            supplierDtl.IFSCCode = dtExSupplier.Columns.Contains("SWIFTCode") ? drow["SWIFTCode"].ToString() : "";

            supplierDtl.UserField1 = dtExSupplier.Columns.Contains("UserField1") ? drow["UserField1"].ToString() : "";
            supplierDtl.UserField2 = dtExSupplier.Columns.Contains("UserField2") ? drow["UserField2"].ToString() : "";
            supplierDtl.userField3 = dtExSupplier.Columns.Contains("UserField3") ? drow["UserField3"].ToString() : "";
            supplierDtl.userfield4 = dtExSupplier.Columns.Contains("UserField4") ? drow["UserField4"].ToString() : "";
            string _AgentCode = dtExSupplier.Columns.Contains("AgentCode") ? drow["AgentCode"].ToString() : "";
            if (_AgentCode != "")
            {
                Agent agentCode = db.Agents.Where(x => x.Code == _AgentCode).SingleOrDefault();
                if (agentCode != null) { supplierDtl.FK_AgentID = agentCode.id; }
                else { supplierDtl.FK_AgentID = null; }
            }
            supplierDtl.AgentName = dtExSupplier.Columns.Contains("RefAgentName") ? drow["RefAgentName"].ToString() : "";
            supplierDtl.SupplierGroup = dtExSupplier.Columns.Contains("SupplierGroup") ? drow["SupplierGroup"].ToString() : "";
            
            supplierDtl.FK_SupplierID = supplier.id;
            if (!ValidateSupplier(supplier, supplierDtl)) { return false; }
            if (supplierDtl.OpeningBalance != 0)
            {
                PostSupplierVoucher(ref db, supplier, supplierDtl);
            }
            db.SupplierDTLs.AddObject(supplierDtl);
            db.SaveChanges();
            
           return true;
            
        }
        #region AccountPosting
        private void PostSupplierVoucher(ref atACCContextEntities db, Supplier supplier,SupplierDTL supplierDtl)
        {
            VoucherHDR entVoucherHdr;
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            //Voucher Hdr Entry
            anihelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ADM_ImportView, "", supplierDtl.OBDate.ToDateTime()
                ,GlobalFunctions.CompanyCurrencyID,supplierDtl.OpeningBalance.ToDecimal(),supplier.Code, "OBP");
            if (supplierDtl.FK_MVOBType == (int)ENMVMTDebitOrCredit.Debit)
            {
                // Debit Supplier Opening Balance
                anihelper.AddVoucherDtl(entVoucherDtls, 0, supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + supplier.Name, 1, supplierDtl.OpeningBalance.ToDecimal(), supplierDtl.OpeningBalance.ToDecimal(),"","");
            }
            else
            {
                // Credit Supplier Opening Balance
                anihelper.AddVoucherDtl(entVoucherDtls, 0, supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + supplier.Name, 1, supplierDtl.OpeningBalance.ToDecimal() * (-1), supplierDtl.OpeningBalance.ToDecimal() * (-1),"","");
            }
            anihelper.PostVoucher(true, entVoucherHdr, entVoucherDtls, ref db, true,null);
            supplier.FK_VoucherHDRID = entVoucherHdr.id;
        }
        #endregion
        #endregion
        
        #region BillWise Opening
        public bool ValidateBillWiseOpening()
        {
            DataRow LedgerCode = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "LedgerCode").SingleOrDefault();
            DataRow LedgerType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "LedgerType").SingleOrDefault();
            DataRow TransactionType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "TransactionType").SingleOrDefault();
            DataRow VoucherNo = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "VoucherNo").SingleOrDefault();
            DataRow VoucherDate = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "VoucherDate").SingleOrDefault();
            DataRow BillAmount = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BillAmount").SingleOrDefault();
            DataRow BalanceAmount = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BalanceAmount").SingleOrDefault();
            
            
            //if (Account != null && Account["Source"].ToString().Trim() == "")
            //{
            //    atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgAccount + "). " + MessageKeys.MsgPleaseVerify);
            //    return false;
            //}
            if (TransactionType != null && TransactionType["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgTransactionType + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (VoucherNo != null && VoucherNo["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgVoucherNo + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (VoucherDate != null && VoucherDate["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgVoucherDate + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (BillAmount != null && BillAmount["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgBillAmount + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (BalanceAmount != null && BalanceAmount["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgBalanceAmount + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (LedgerType != null && LedgerType["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + "Ledger Type" + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (LedgerCode != null && LedgerCode["Source"].ToString().Trim() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + "Ledger Code" + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void fnCreateBillWiseOpening()
        {
            try
            {
                if (!ValidateBillWiseOpening()) { return; }

                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExBillWiseOpening = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExBillWiseOpening);
                    double i = 0;
                    double dcCount = dtExBillWiseOpening.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    pnlProgress.Text = "Importing bill wise opening";
                    pnlProgress.Refresh();
                    bool blnNewRec = false;
                    BillWiseOpening _opening;
                    string sTransactionType, sVoucherDate, sVoucherNo;
                    int iTransTypeID;
                    decimal dcmBillAmount, dcmBalanceAmount;
                    DateTime dtVoucherDate;
                    bool isParty = false;

                    List<int> _DebitTransactionTypes = new List<int>();
                    _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_PurchaseReturn);
                    _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_Sales);
                    _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_ServiceSales);

                    List<BillWiseOpening> _billWiseOpeningTemp = new List<BillWiseOpening>();
                    atACCContextEntities db = atContext.CreateContext();
                    foreach (DataRow drow in dtExBillWiseOpening.Rows)
                    {
                        int iAccountID = getAccIDFromCode(db, drow["LedgerCode"].ToString(), drow["LedgerType"].ToString());
                        
                        Party _party = db.Parties.Where(x => x.FK_Account == iAccountID).SingleOrDefault();
                        if(_party==null)
                        {
                            Supplier supplier = db.Suppliers.Where(x => x.FK_Account == iAccountID).SingleOrDefault();
                            if(supplier==null)
                            {
                                continue;
                            }
                            else
                            {
                                isParty = false;
                            }
                        }
                        else
                        {
                            isParty = true;
                        }
                        if (iAccountID == 0) { continue; }
                        sTransactionType = dtExBillWiseOpening.Columns.Contains("TransactionType") ? drow["TransactionType"].ToString() : "";
                        dcmBillAmount = dtExBillWiseOpening.Columns.Contains("BillAmount") ? drow["BillAmount"].ToString().ToDecimal() : 0;
                        dcmBalanceAmount = dtExBillWiseOpening.Columns.Contains("BalanceAmount") ? drow["BalanceAmount"].ToString().ToDecimal() : 0;
                        if (dcmBillAmount == 0) { continue; }
                        if (dcmBalanceAmount == 0) { continue; }
                        sVoucherDate  = dtExBillWiseOpening.Columns.Contains("VoucherDate") ? drow["VoucherDate"].ToString():"";
                        if (sVoucherDate.Trim() == "") { continue; }
                        dtVoucherDate = sVoucherDate.toDateTime();
                        sVoucherNo= dtExBillWiseOpening.Columns.Contains("VoucherNo") ? drow["VoucherNo"].ToString():"";
                        if (sVoucherNo == "") { continue; }
                        if (!_BillwiseTypes.Contains(sTransactionType.ToUpper())) { throw new Exception("Invalid billwise type"); }
                        iTransTypeID = 0;
                        switch (sTransactionType.ToUpper())
                        {
                            case "PI":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_Purchase;
                                break;
                            case "PR":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_PurchaseReturn;
                                break;
                            case "SI":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_Sales;
                                break;
                            case "SR":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_SalesReturn;
                                break;
                            case "SVPI":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_ServicePurchase;
                                break;
                            case "SVSI":
                                iTransTypeID = (int)ENMVMTTransactionType.OB_ServiceSales;
                                break;
                        }

                        if (db.BillWiseOpenings.Where(x => x.FK_AccountID == iAccountID && x.FK_TransactionTypeID == iTransTypeID
                             && x.VoucherNo == sVoucherNo).Any())
                        {
                            _opening = db.BillWiseOpenings.Where(x => x.FK_AccountID == iAccountID && x.FK_TransactionTypeID == iTransTypeID
                        && x.VoucherNo == sVoucherNo).FirstOrDefault();
                            blnNewRec = false;

                        }
                        else
                        {
                            blnNewRec = true;
                            _opening = new BillWiseOpening();
                        }
                        _opening.FK_AccountID = iAccountID;
                        _opening.FK_TransactionTypeID = iTransTypeID;
                        _opening.VoucherNo = sVoucherNo;
                        _opening.VoucherDate = dtVoucherDate;
                        _opening.BillAmount = dcmBillAmount;
                        _opening.BalanceAmount = dcmBalanceAmount;

                        if (blnNewRec)
                        {
                            db.BillWiseOpenings.AddObject(_opening);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(_opening, System.Data.EntityState.Modified);
                        }
                        db.SaveChanges();
                        if (!_billWiseOpeningTemp.Where(x => x.FK_AccountID == iAccountID && x.FK_TransactionTypeID == iTransTypeID
                        && x.VoucherNo == sVoucherNo).Any())
                        {
                            _billWiseOpeningTemp.Add(_opening);
                        }
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }

                    var PartyWiseSum = from bill in _billWiseOpeningTemp
                                       group bill by bill.FK_AccountID into newGroup
                                       orderby newGroup.Key
                                       select newGroup;                   
                    
                    DateTime dtfinDate = db.FinanPeriods.Where(x => x.id == GlobalFunctions.CurrentFiscalPeriodID).Select(x=>x.FromDate).SingleOrDefault().ToDateTime();

                    pbar.Value = 0;
                    i = 0;
                    pbar.Maximum = PartyWiseSum.Count();
                    pnlProgress.Text = "Creating account posting";
                    pnlProgress.Refresh();
                    foreach (var _partySup in PartyWiseSum)
                    {
                        decimal dcmOpeningBalance = _billWiseOpeningTemp.Where(x => x.FK_AccountID == _partySup.Key).Sum(x => (_DebitTransactionTypes.Contains(x.FK_TransactionTypeID.Value) ? 1 : -1) * x.BalanceAmount).ToDecimal();
                        Party _party = db.Parties.Where(x => x.FK_Account == _partySup.Key).SingleOrDefault();
                        Supplier supplier=db.Suppliers.Where(x => x.FK_Account == _partySup.Key).SingleOrDefault();
                        isParty = (_party == null ?false : true);
                        try
                        {
                            VoucherHDR entVoucherHdr;
                            bool blnNewRecord;
                            if (isParty)
                            {
                                PartyDTL _partyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).SingleOrDefault();
                                if (_partyDTL == null) { continue; }
                                #region Account Posting Party
                                if (_party.FK_VoucherHDRID != null && _party.FK_VoucherHDRID != 0)
                                {
                                    anihelper.DeleteVoucher(_party.FK_VoucherHDRID, ref db);
                                }
                                entVoucherHdr = new VoucherHDR();
                                blnNewRecord = true;
                                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                                //Voucher Hdr Entry
                                anihelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ADM_ImportView, "", dtfinDate
                                    , _party.FK_CurrencyHDRID.ToInt32(), dcmOpeningBalance, _party.Code, "OBP");
                                if (_partyDTL.FK_MVOBType==(int)ENMVMTDebitOrCredit.Debit)
                                {
                                    // Debit Party Opening Balance
                                    anihelper.AddVoucherDtl(entVoucherDtls, 0, _party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + _party.Name, _party.ExRate.ToDecimal(), (dcmOpeningBalance * _party.ExRate.ToDecimal()), dcmOpeningBalance, "", "");
                                }
                                else
                                {
                                    // Credit Party Opening Balance
                                    anihelper.AddVoucherDtl(entVoucherDtls, 0, _party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + _party.Name, _party.ExRate.ToDecimal(), (dcmOpeningBalance * _party.ExRate.ToDecimal())*-1 , dcmOpeningBalance*-1 , "", "");
                                }
                                anihelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, true, null);
                                _party.FK_VoucherHDRID = entVoucherHdr.id;
                                db.ObjectStateManager.ChangeObjectState(_party, EntityState.Modified);
                                 _partyDTL.OpeningBalance =dcmOpeningBalance;
                                 db.ObjectStateManager.ChangeObjectState(_partyDTL, EntityState.Modified);
                                #endregion
                            }
                            else
                            {
                                SupplierDTL _supplierDTL = db.SupplierDTLs.Where(x => x.FK_SupplierID == supplier.id).SingleOrDefault();
                                if (_supplierDTL == null) { continue; }
                                #region Account Posting Supplier
                                if (supplier.FK_VoucherHDRID != null && supplier.FK_VoucherHDRID != 0)
                                {
                                    anihelper.DeleteVoucher(supplier.FK_VoucherHDRID, ref db);
                                }
                                entVoucherHdr = new VoucherHDR();
                                blnNewRecord = true;
                                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                                //Voucher Hdr Entry
                                anihelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ADM_ImportView, "", dtfinDate
                                    , supplier.FK_CurrencyHDRID.ToInt32(), dcmOpeningBalance, supplier.Code, "OBS");
                                if (_supplierDTL.FK_MVOBType == (int)ENMVMTDebitOrCredit.Debit)
                                {
                                    // Debit Supplier Opening Balance
                                    anihelper.AddVoucherDtl(entVoucherDtls, 0, supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + supplier.Name, supplier.ExRate.ToDecimal(), (dcmOpeningBalance * supplier.ExRate.ToDecimal()), dcmOpeningBalance, "", "");
                                }
                                else
                                {
                                    // Credit Supplier Opening Balance
                                    anihelper.AddVoucherDtl(entVoucherDtls, 0, supplier.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + supplier.Name, supplier.ExRate.ToDecimal(), (dcmOpeningBalance * supplier.ExRate.ToDecimal())*-1, dcmOpeningBalance*-1, "", "");
                                }
                                anihelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, true, null);
                                supplier.FK_VoucherHDRID = entVoucherHdr.id;
                                db.ObjectStateManager.ChangeObjectState(supplier, EntityState.Modified);
                                _supplierDTL.OpeningBalance = dcmOpeningBalance;
                                db.ObjectStateManager.ChangeObjectState(_supplierDTL, EntityState.Modified);
                                #endregion
                            }
                            db.SaveChanges();
                            i++;
                            UpdateProgressbar(i, dcCount);
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    } 
                }
                pnlProgress.Text = "";
                atMessageBox.Show(MessageKeys.MsgBillWiseOpeningBalanceImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private int getAccountIDFromName(string sAccountName)
        {
            atACCContextEntities db = atContext.CreateContext();
            return db.AccountLedgers.Where(x => x.LedgerName == sAccountName).Select(x => x.id).FirstOrDefault();
        }
        private void DeleteAllBillWiseOpening()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllBillwiseOpening, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                ANIHelper _anihelper = new ANIHelper();
                this.Cursor = Cursors.WaitCursor;
                List<BillWiseOpening> entBillWiseopening = new List<BillWiseOpening>();
                atACCContextEntities db = atContext.CreateContext();
                   entBillWiseopening = db.BillWiseOpenings.ToList();
                var PartyWiseSum = from bill in entBillWiseopening
                                   group bill by bill.FK_AccountID into newGroup
                                   orderby newGroup.Key
                                   select newGroup;
                    foreach(var vargrp in PartyWiseSum)
                    {
                            Party _party = db.Parties.Where(x => x.FK_Account == vargrp.Key).SingleOrDefault();
                            Supplier supplier = db.Suppliers.Where(x => x.FK_Account == vargrp.Key).SingleOrDefault();
                            if (_party != null)
                            {
                                PartyDTL _partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).SingleOrDefault();
                                if (_partyDtl != null)
                                {
                                    _partyDtl.OpeningBalance = 0;
                                    db.ObjectStateManager.ChangeObjectState(_partyDtl, EntityState.Modified);
                                }
                                if (_party.FK_VoucherHDRID != null)
                                {
                                    anihelper.DeleteVoucher(_party.FK_VoucherHDRID, ref db);
                                    _party.FK_VoucherHDRID = null;
                                    db.ObjectStateManager.ChangeObjectState(_party, EntityState.Modified);
                                }
                            }
                            else if (supplier != null)
                            {
                                SupplierDTL _supplierDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == supplier.id).SingleOrDefault();
                                if (_supplierDtl != null)
                                {
                                    _supplierDtl.OpeningBalance = 0;
                                    db.ObjectStateManager.ChangeObjectState(_supplierDtl, EntityState.Modified);
                                }
                                if (supplier.FK_VoucherHDRID != null)
                                {
                                    anihelper.DeleteVoucher(supplier.FK_VoucherHDRID, ref db);
                                    supplier.FK_VoucherHDRID = null;
                                    db.ObjectStateManager.ChangeObjectState(supplier, EntityState.Modified);
                                }
                            }
                     }
                foreach (BillWiseOpening bill in entBillWiseopening)
                {
                    db.DeleteObject(bill);
                }   
                db.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgAllBillwiseOpeningDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion

        #region Agent
        public bool ValidateAgentMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadAgentFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "CommissionPercentage"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "City"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "State"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Country"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PostalCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Telephone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Mobile"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Email"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AgentGroup"; dtMappings.Rows.Add(drow);

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;

        }
        private string GetSeqNoAgent()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Agent, 0, 0, "");
        }
        private void fnCreateAgents()
        {
            try
            {
                if (!ValidateAgentMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExAgent = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExAgent);
                    double i = 0;
                    double dcCount = dtExAgent.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExAgent.Rows)
                    {
                        fnCreateAgent(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgAllAgentImportedSuccessfully);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool ValidateAgent(Agent agent, AgentDTL agentDtl)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                if (db.Agents.Where(x => x.Code == agent.Code).Any())
                {
                    return false;
                }
            }
            return true;
        }
        private bool fnCreateAgent(DataRow drow)
        {
            try
            {
                if (drow["Name"].ToString() == "") { return false; }
                if (drow["Code"].ToString() == "")
                {
                    drow["Code"] = GetSeqNoAgent();
                }

                atACCContextEntities db = atContext.CreateContext();
                Agent agent = new Agent();
                agent.LocationID = GlobalFunctions.LoginLocationID;
                agent.LoginUserID = GlobalFunctions.LoginUserID;
                agent.Code = dtExAgent.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                agent.Name = dtExAgent.Columns.Contains("Name") ? drow["Name"].ToString() : "";
                agent.CommissionPercentage = dtExAgent.Columns.Contains("CommissionPercentage") ? drow["CommissionPercentage"].ToString().ToDecimal() : 0;
                agent.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                agent.ExRate = 1;
                agent.Status = 1;
                AccountLedger accountledger = anihelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, agent.Code, agent.Name, 40, GlobalFunctions.CompanyCurrencyID, 1, "");
                agent.FK_Account = accountledger.id;
                db.Agents.AddObject(agent);

                AgentDTL agentDtl = new AgentDTL();
                agentDtl.LocationID = GlobalFunctions.LoginLocationID;
                agentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                agentDtl.ContactPerson = dtExAgent.Columns.Contains("ContactPerson") ? drow["ContactPerson"].ToString() : "";
                agentDtl.Address1 = dtExAgent.Columns.Contains("Address1") ? drow["Address1"].ToString() : "";
                agentDtl.Address2 = dtExAgent.Columns.Contains("Address2") ? drow["Address2"].ToString() : "";
                agentDtl.Address3 = dtExAgent.Columns.Contains("Address3") ? drow["Address3"].ToString() : "";
                agentDtl.City = dtExAgent.Columns.Contains("City") ? drow["City"].ToString() : "";
                agentDtl.State = dtExAgent.Columns.Contains("State") ? drow["State"].ToString() : "";
                agentDtl.Country = dtExAgent.Columns.Contains("Country") ? drow["Country"].ToString() : "";
                agentDtl.PostalCode = dtExAgent.Columns.Contains("PostalCode") ? drow["PostalCode"].ToString() : "";
                agentDtl.TelephoneNumber = dtExAgent.Columns.Contains("Telephone") ? drow["Telephone"].ToString() : "";
                agentDtl.MobileNumber = dtExAgent.Columns.Contains("Mobile") ? drow["Mobile"].ToString() : "";
                agentDtl.Email = dtExAgent.Columns.Contains("Email") ? drow["Email"].ToString() : "";
                agentDtl.AgentGroup = dtExAgent.Columns.Contains("AgentGroup") ? drow["AgentGroup"].ToString() : "";
                agentDtl.FK_AgentID = agent.id;
                if (!ValidateAgent(agent, agentDtl)) { return false; }
                db.AgentDTLs.AddObject(agentDtl);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Employee
        public bool ValidateEmployeeMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow EmployeeType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "EmployeeType").SingleOrDefault();
            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (EmployeeType != null && EmployeeType["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgEmployeeType + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadEmployeeFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountDescription"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "EmployeeType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserRole"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "Address1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "City"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "State"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Country"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PostalCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Telephone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Mobile"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Email"; dtMappings.Rows.Add(drow);

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;

        }
        private string GetSeqNoEmployee()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Employee, 0, 0, "");
        }
        private void fnCreateEmployees()
        {
            try
            {
                if (!ValidateEmployeeMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExEmployee = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExEmployee);
                    double i = 0;
                    double dcCount = dtExEmployee.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExEmployee.Rows)
                    {
                        fnCreateEmployee(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgEmployeesImportedSuccessfully);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool ValidatedEmployee(Employee employee, EmployeeDTL employeeDtl)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                if (db.Employees.Where(x => x.Code == employee.Code).Any())
                {
                    return false;
                }
            }
            return true;
        }
        private bool fnCreateEmployee(DataRow drow)
        {
            try
            {
                if (drow["Name"].ToString() == "") { return false; }
                if (drow["Code"].ToString() == "")
                {
                    drow["Code"] = GetSeqNoEmployee();
                }
                if (drow["EmployeeType"].ToString() == "") { return false; }

                atACCContextEntities db = atContext.CreateContext();
                Employee employee = new Employee();
                employee.LocationID = GlobalFunctions.LoginLocationID;
                employee.LoginUserID = GlobalFunctions.LoginUserID;
                employee.Code = dtExEmployee.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                employee.Name = dtExEmployee.Columns.Contains("Name") ? drow["Name"].ToString() : "";

                string _EmployeeType = dtExEmployee.Columns.Contains("EmployeeType") ? drow["EmployeeType"].ToString() : "";
                if (_EmployeeType != "")
                {
                    MasterValue employeetype = db.MasterValues.Where(x => x.Description == _EmployeeType).SingleOrDefault();
                    if (employeetype != null) { employee.FK_MVEmployeeTypeID = employeetype.id; }
                }
                string _UserRole = dtExEmployee.Columns.Contains("UserRole") ? drow["UserRole"].ToString() : "";
                if (_UserRole != "")
                {
                    UserRole usrrole = db.UserRoles.Where(x => x.RoleName == _UserRole).SingleOrDefault();
                    if (usrrole != null) { employee.FK_UserRoleID = usrrole.id; }
                }
                employee.Status = 1;
                employee.FK_BranchID = GlobalFunctions.LoginLocationID;


                AccountLedger accountledger = anihelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, employee.Code, employee.Name, 41, GlobalFunctions.CompanyCurrencyID, 1, "");
                employee.FK_Account = accountledger.id;
                db.Employees.AddObject(employee);

                EmployeeDTL employeedtl = new EmployeeDTL();
                employeedtl.LocationID = GlobalFunctions.LoginLocationID;
                employeedtl.LoginUserID = GlobalFunctions.LoginUserID;
                employeedtl.Address1 = dtExEmployee.Columns.Contains("Address1") ? drow["Address1"].ToString() : "";
                employeedtl.Address2 = dtExEmployee.Columns.Contains("Address2") ? drow["Address2"].ToString() : "";
                employeedtl.Address3 = dtExEmployee.Columns.Contains("Address3") ? drow["Address3"].ToString() : "";
                employeedtl.City = dtExEmployee.Columns.Contains("City") ? drow["City"].ToString() : "";
                employeedtl.State = dtExEmployee.Columns.Contains("State") ? drow["State"].ToString() : "";
                string _Country = dtExEmployee.Columns.Contains("Country") ? drow["Country"].ToString() : "";
                if (_Country != "")
                {
                    CurrencyHDR Country = db.CurrencyHDRs.Where(x => x.Description == _Country).SingleOrDefault();
                    if (Country != null) { employeedtl.FK_CountryID = Country.id; }
                }
                employeedtl.PostalCode = dtExEmployee.Columns.Contains("PostalCode") ? drow["PostalCode"].ToString() : "";
                employeedtl.Telephone = dtExEmployee.Columns.Contains("Telephone") ? drow["Telephone"].ToString() : "";
                employeedtl.Mobile = dtExEmployee.Columns.Contains("Mobile") ? drow["Mobile"].ToString() : "";
                employeedtl.Email = dtExEmployee.Columns.Contains("Email") ? drow["Email"].ToString() : "";
                employeedtl.FK_EmployeeID = employee.id;
                if (!ValidatedEmployee(employee, employeedtl)) { return false; }
                db.EmployeeDTLs.AddObject(employeedtl);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region PartyMethods
        public bool ValidatePartyMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow OpeningBalance = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "OpeningBalance").SingleOrDefault();
            DataRow BalanceType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BalanceType").SingleOrDefault();
            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgSupplierCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgSupplierName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (OpeningBalance["Source"].ToString2() != "" && BalanceType != null && BalanceType["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgOpeningBalance +" "+ MessageKeys.MsgType + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadBillWiseOpeningFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "TransactionType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "VoucherNo"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "VoucherDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BillAmount"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BalanceAmount"; dtMappings.Rows.Add(drow);
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void LoadPartyFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "GroupUnder"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountDescription"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Address3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "City"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "State"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Country"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PostalCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Telephone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Mobile"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Email"; dtMappings.Rows.Add(drow);
            
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingContactPerson"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingAddress1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingAddress2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingAddress3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingPhoneNumber"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingCountry"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ShippingRemarks"; dtMappings.Rows.Add(drow);
            
            drow = dtMappings.NewRow(); drow["Destination"] = "OpeningBalance"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BalanceType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "OBDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Multirate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "CreditLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DayLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DueDays"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MinimumBalance"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DiscountPercentage"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesmanCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax1Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax2Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Tax3Number"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "StateCode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "BankName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountNumber"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SWIFTCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AgentCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PartyGroup"; dtMappings.Rows.Add(drow);
            

             //bindMapp.DataSource = null;
             //dgMapp.DataSource = null;
            
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
            
        }
        private string GetSeqNoParty()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0,"");
        }
        private void fnCreateParties()
        {
            try
            {
                if (!ValidatePartyMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExParty = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExParty);
                    double i = 0;
                    double dcCount = dtExParty.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    ImportCount = 0;
                    foreach (DataRow drow in dtExParty.Rows)
                    {
                        if (fnCreateParty(drow)) ImportCount++;
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(ImportCount + " " + MessageKeys.MsgPartiesImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool ValidateParty(Party party, PartyDTL partyDtl)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                if (db.Parties.Where(x => x.Code == party.Code).Any())
                {
                    return false;
                }
            }
            return true;
        }
        private bool fnCreateParty(DataRow drow)
        {
            try
            {
                if (drow["Name"].ToString() == "") { return false; }
                if (drow["Code"].ToString() == "")
                {
                    drow["Code"] = GetSeqNoParty();
                }

                atACCContextEntities db = atContext.CreateContext();
                string sGroup = drow["GroupUnder"].ToString();
                AccountGroup _accountgroup = db.AccountGroups.Where(x => x.GroupName == sGroup).FirstOrDefault();
                if (_accountgroup != null)
                {
                    PartyUnder = _accountgroup.id.ToInt32();
                }
                else
                {
                    PartyUnder = (int)ENAccountGroups.Debtors;
                }

                Party party = new Party();
                party.Code = dtExParty.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                party.Name = dtExParty.Columns.Contains("Name") ? drow["Name"].ToString() : "";
                party.FK_AccountGroupID = PartyUnder;
                party.PartyName2 = dtExParty.Columns.Contains("AccountDescription") ? drow["AccountDescription"].ToString() : "";

                party.LocationID = GlobalFunctions.LoginLocationID;
                party.LoginUserID = GlobalFunctions.LoginUserID;
                party.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                party.ExRate = 1;

                string _AccountDescription = dtExParty.Columns.Contains("AccountDescription") ? drow["AccountDescription"].ToString() : "";
                AccountLedger accountledger = anihelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, party.Code, party.Name, PartyUnder, GlobalFunctions.CompanyCurrencyID, 1, _AccountDescription);
                party.FK_Account = accountledger.id;
                db.Parties.AddObject(party);
                PartyDTL partyDtl = new PartyDTL();
                partyDtl.LocationID = GlobalFunctions.LoginLocationID;
                partyDtl.LoginUserID = GlobalFunctions.LoginUserID;
                party.Status = 1;

                partyDtl.ContactPerson = dtExParty.Columns.Contains("ContactPerson") ? drow["ContactPerson"].ToString() : "";
                partyDtl.Address1 = dtExParty.Columns.Contains("Address1") ? drow["Address1"].ToString() : "";
                partyDtl.Address2 = dtExParty.Columns.Contains("Address2") ? drow["Address2"].ToString() : "";
                partyDtl.Address3 = dtExParty.Columns.Contains("Address3") ? drow["Address3"].ToString() : "";
                partyDtl.City = dtExParty.Columns.Contains("City") ? drow["City"].ToString() : "";
                partyDtl.State = dtExParty.Columns.Contains("State") ? drow["State"].ToString() : "";
                partyDtl.Country = dtExParty.Columns.Contains("Country") ? drow["Country"].ToString() : "";
                partyDtl.PostalCode = dtExParty.Columns.Contains("PostalCode") ? drow["PostalCode"].ToString() : "";
                partyDtl.TelephoneNumber = dtExParty.Columns.Contains("Telephone") ? drow["Telephone"].ToString() : "";
                partyDtl.MobileNumber = dtExParty.Columns.Contains("Mobile") ? drow["Mobile"].ToString() : "";
                partyDtl.Email = dtExParty.Columns.Contains("Email") ? drow["Email"].ToString() : "";

                partyDtl.ShippingContactPerson = dtExParty.Columns.Contains("ShippingContactPerson") ? drow["ShippingContactPerson"].ToString() : "";
                partyDtl.ShippingAddress1 = dtExParty.Columns.Contains("ShippingAddress1") ? drow["ShippingAddress1"].ToString() : "";
                partyDtl.ShippingAddress2 = dtExParty.Columns.Contains("ShippingAddress2") ? drow["ShippingAddress2"].ToString() : "";
                partyDtl.ShippingAddress3 = dtExParty.Columns.Contains("ShippingAddress3") ? drow["ShippingAddress3"].ToString() : "";
                partyDtl.ShippingPhoneNumber = dtExParty.Columns.Contains("ShippingPhoneNumber") ? drow["ShippingPhoneNumber"].ToString() : "";
                partyDtl.ShippingCountry = dtExParty.Columns.Contains("ShippingCountry") ? drow["ShippingCountry"].ToString() : "";
                partyDtl.ShippingRemarks = dtExParty.Columns.Contains("ShippingRemarks") ? drow["ShippingRemarks"].ToString() : "";

                partyDtl.OpeningBalance = dtExParty.Columns.Contains("OpeningBalance") ? drow["OpeningBalance"].ToString().ToDecimal() : 0;
                if (dtExParty.Columns.Contains("BalanceType"))
                {
                    if (drow["BalanceType"].ToString() == "Debit")
                    {
                        partyDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
                    }
                    else
                    {
                        partyDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Credit;
                    }
                }
                else
                {
                    partyDtl.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
                }
                partyDtl.OBDate = dtExParty.Columns.Contains("OBDate") ? drow["OBDate"].ToString().toDateTime() : DateTime.Now;
                string _Multirate = dtExParty.Columns.Contains("Multirate") ? drow["Multirate"].ToString() : "";
                if (_Multirate != "")
                {
                    MultiRate mulrate = db.MultiRates.Where(x => x.RateName == _Multirate).SingleOrDefault();
                    if (mulrate != null) { partyDtl.FK_Multirate = mulrate.id; }
                }
                partyDtl.CreditLimit = dtExParty.Columns.Contains("CreditLimit") ? drow["CreditLimit"].ToString().ToDecimal() : 0;
                partyDtl.DayLimit = dtExParty.Columns.Contains("DayLimit") ? drow["DayLimit"].ToString().ToDecimal() : 0;
                partyDtl.DueDays = dtExParty.Columns.Contains("DueDays") ? drow["DueDays"].ToString().ToInt32() : 0;
                partyDtl.MinimumBalance = dtExParty.Columns.Contains("MinimumBalance") ? drow["MinimumBalance"].ToString().ToDecimal() : 0;
                partyDtl.DiscountPercentage = dtExParty.Columns.Contains("DiscountPercentage") ? drow["DiscountPercentage"].ToString().ToDecimal() : 0;

                string _Salesman = dtExParty.Columns.Contains("SalesmanCode") ? drow["SalesmanCode"].ToString() : "";
                if (_Salesman != "")
                {
                    Employee salesman = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan && x.Code == _Salesman).SingleOrDefault();
                    if (salesman != null) { partyDtl.FK_EmployeeSalesRep = salesman.id; }
                }
                partyDtl.Tax1No = dtExParty.Columns.Contains("Tax1Number") ? drow["Tax1Number"].ToString() : "";
                partyDtl.Tax2No = dtExParty.Columns.Contains("Tax2Number") ? drow["Tax2Number"].ToString() : "";
                partyDtl.Tax3No = dtExParty.Columns.Contains("Tax3Number") ? drow["Tax3Number"].ToString() : "";

                string _StateCode = dtExParty.Columns.Contains("StateCode") ? drow["StateCode"].ToString() : "";
                if (_StateCode != "")
                {
                    MasterValue statecode = db.MasterValues.Where(x => x.Name == _StateCode).SingleOrDefault();
                    if (statecode != null) { partyDtl.FK_StateCode = statecode.id; }
                    else { partyDtl.FK_StateCode = null; }
                }
                partyDtl.BankName = dtExParty.Columns.Contains("BankName") ? drow["BankName"].ToString() : "";
                partyDtl.BankAccountName = dtExParty.Columns.Contains("AccountName") ? drow["AccountName"].ToString() : "";
                partyDtl.BankAccountNo = dtExParty.Columns.Contains("AccountNumber") ? drow["AccountNumber"].ToString() : "";
                partyDtl.IFSCCode = dtExParty.Columns.Contains("SWIFTCode") ? drow["SWIFTCode"].ToString() : "";
                partyDtl.UserField1 = dtExParty.Columns.Contains("UserField1") ? drow["UserField1"].ToString() : "";
                partyDtl.UserField2 = dtExParty.Columns.Contains("UserField2") ? drow["UserField2"].ToString() : "";
                partyDtl.userField3 = dtExParty.Columns.Contains("UserField3") ? drow["UserField3"].ToString() : "";
                partyDtl.userfield4 = dtExParty.Columns.Contains("UserField4") ? drow["UserField4"].ToString() : "";

                string _AgentCode = dtExParty.Columns.Contains("AgentCode") ? drow["AgentCode"].ToString() : "";
                if (_AgentCode != "")
                {
                    Agent agentCode = db.Agents.Where(x => x.Code == _AgentCode).SingleOrDefault();
                    if (agentCode != null) { partyDtl.FK_AgentID = agentCode.id; }
                    else { partyDtl.FK_AgentID = null; }
                }
                partyDtl.PartyGroup = dtExParty.Columns.Contains("PartyGroup") ? drow["PartyGroup"].ToString() : "";
                partyDtl.FK_PartyID = party.id;
                if (!ValidateParty(party, partyDtl)) { return false; }
                if (partyDtl.OpeningBalance != 0)
                {
                    PostPartyVoucher(ref db, party, partyDtl);
                }
                db.PartyDTLs.AddObject(partyDtl);
                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        #region AccountPosting
        private void PostPartyVoucher(ref atACCContextEntities db, Party party, PartyDTL partydtl)
        {
            VoucherHDR entVoucherHdr;
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            //Voucher Hdr Entry
            anihelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ADM_ImportView, "", partydtl.OBDate.ToDateTime()
                , GlobalFunctions.CompanyCurrencyID, partydtl.OpeningBalance.ToDecimal(), party.Code, "OBP");
            if (partydtl.FK_MVOBType == (int)ENMVMTDebitOrCredit.Debit)
            {
                // Debit Party Opening Balance
                anihelper.AddVoucherDtl(entVoucherDtls, 0, party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + party.Name, 1, partydtl.OpeningBalance.ToDecimal(), partydtl.OpeningBalance.ToDecimal(),"","");
            }
            else
            {
                // Credit Party Opening Balance
                anihelper.AddVoucherDtl(entVoucherDtls, 0, party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + party.Name, 1, partydtl.OpeningBalance.ToDecimal() * (-1), partydtl.OpeningBalance.ToDecimal() * (-1),"","");
            }
            anihelper.PostVoucher(true, entVoucherHdr, entVoucherDtls, ref db, true,null);
            party.FK_VoucherHDRID = entVoucherHdr.id;
        }
        #endregion
        #endregion

        #region Product Group
        public bool ValidateProductGroupMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow Parent = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Parent").SingleOrDefault();

            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgGroupName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Parent != null && Parent["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgGroupUnder + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadProductGroupFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Parent"; dtMappings.Rows.Add(drow);
            //bindMapp.DataSource = null;
            //dgMapp.DataSource = null;

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private string GetSeqNoProductGroup()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ProductGroup, 0, 0,"");
        }
        private void fnCreateProductGroups()
        {
            try
            {
                if (!ValidateProductGroupMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExProductGroup = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExProductGroup);
                    double i = 0;
                    double dcCount = dtExProductGroup.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExProductGroup.Rows)
                    {
                        fnCreateProductGroup(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgProductGroupsImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool fnCreateProductGroup(DataRow drow)
        {
            if (drow["Name"].ToString() == "") { return false; }
            if (drow["Parent"].ToString() == "") { return false; }
            if (drow["Code"].ToString() == "")
            {
                drow["Code"] = GetSeqNoProductGroup();
            }
            using (atACCContextEntities db = atContext.CreateContext())
            {
                string sGroupName=drow["Name"].ToString();
                if (db.ProductGroups.Where(x => x.Name ==sGroupName).Any())
                {
                    return false;
                }
                string sGroupUnder = drow["Parent"].ToString();
                ProductGroup group = db.ProductGroups.Where(x => x.Name == sGroupUnder).SingleOrDefault();
                if (group == null) { return false; }
                ProductGroup productGroup = new ProductGroup();
                productGroup.LocationID = GlobalFunctions.LoginLocationID;
                productGroup.LoginUserID = GlobalFunctions.LoginUserID;
                productGroup.Code = dtExProductGroup.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                productGroup.Name = dtExProductGroup.Columns.Contains("Name") ? drow["Name"].ToString() : "";
                productGroup.FK_Under = group.id;
                db.ProductGroups.AddObject(productGroup);
                db.SaveChanges();
            }
            return true;
        }
        #endregion

        #region OpeningBalance
        private void LoadOpeningBalanceFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Debit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Credit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Comments"; dtMappings.Rows.Add(drow);
            
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private string GetSeqNoOpeningBalance()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.OpeningBalance, 0, 0, "");
        }
        private int getAccIDFromCode(atACCContextEntities db, string sCode,string sType)
        {
            AccountLedger _Ledger;
            int _LedgerID = 0;
            if (sType == "Party")
            {
                Party party = db.Parties.Where(x => x.Code == sCode).FirstOrDefault();
                if (party != null)
                {
                    _LedgerID = party.FK_Account.toInt32();
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            if (sType == "Supplier")
            {
                Supplier supplier = db.Suppliers.Where(x => x.Code == sCode).FirstOrDefault();
                if (supplier != null)
                {
                    _LedgerID = supplier.FK_Account.toInt32();
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            if (sType == "Agent")
            {
                Agent agent = db.Agents.Where(x => x.Code == sCode).FirstOrDefault();
                if (agent != null)
                {
                    _LedgerID = agent.FK_Account;
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            if (sType == "Employee")
            {
                Employee employee = db.Employees.Where(x => x.Code == sCode).FirstOrDefault();
                if (employee != null)
                {
                    _LedgerID = employee.FK_Account.ToInt32();
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            if (sType == "Bank")
            {
                Bank bank = db.Banks.Where(x => x.Code == sCode).FirstOrDefault();
                if (bank != null)
                {
                    _LedgerID = bank.FK_AccountID.ToInt32();
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            if (sType == "Other")
            {
                _Ledger = db.AccountLedgers.Where(x => x.LedgerCode == sCode).FirstOrDefault();
                if (_Ledger != null)
                {
                    _LedgerID = _Ledger.id;
                }
                else
                {
                    _LedgerID = 0;
                }
            }
            return _LedgerID;
        }
        private void fnCreateOpeningBalance()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExOpeningBalance = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select  " + selectedExcelFields + " from [" + selectedSheet + "]";// Distinct removed for metro
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExOpeningBalance);
                    double i = 0;
                    double dcCount = dtExOpeningBalance.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    int iAccID;
                    if (!dtExOpeningBalance.Columns.Contains("LedgerCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgLedgerCode + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningBalance.Columns.Contains("LedgerType"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + "Ledger Type" + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningBalance.Columns.Contains("Debit"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgDebit + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningBalance.Columns.Contains("Credit"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgCredit + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    
                    atACCContextEntities db = atContext.CreateContext();
                    string sVocherNo = GetSeqNoOpeningBalance();
                    _openingBalanceHDR = new OpeningBalanceHDR();
                    _openingBalanceHDR.LocationID = GlobalFunctions.LoginLocationID;
                    _openingBalanceHDR.LoginUserID = GlobalFunctions.LoginUserID;
                    _openingBalanceHDR.VoucherNo = sVocherNo;
                    _openingBalanceHDR.VoucherDate = DateTime.Now;
                    _openingBalanceHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    _openingBalanceHDR.Sanctioned = false;
                    db.OpeningBalanceHDRs.AddObject(_openingBalanceHDR);

                    entOpeningBalanceDTL = new List<OpeningBalanceDTL>();
                    foreach (DataRow drow in dtExOpeningBalance.Rows)
                    {
                        if (drow["LedgerCode"].ToString() == "") { continue; }
                        if (drow["LedgerType"].ToString() == "") { continue; }
                        if (drow["Debit"].ToString().ToDecimal() == 0 && drow["Credit"].ToString().ToDecimal() == 0) { continue; }
                        iAccID = getAccIDFromCode(db, drow["LedgerCode"].ToString(), drow["LedgerType"].ToString());
                        if (iAccID == 0) { continue; }
                        OpeningBalanceDTL openingbalanceDtl = new OpeningBalanceDTL();
                        openingbalanceDtl.FK_OpeningBalanceHDRID = _openingBalanceHDR.id;

                        AccountLedger _Ledger = db.AccountLedgers.Where(x => x.id == iAccID).FirstOrDefault();
                        int _CurrencyID = _Ledger.FK_CurrencyHDRID.ToInt32();
                        decimal exrate = _Ledger.ExRate.ToDecimal();
                        if (iAccID != 0)
                        {
                            openingbalanceDtl.FK_AccountID = iAccID;
                            openingbalanceDtl.Debit = dtExOpeningBalance.Columns.Contains("Debit") ? drow["Debit"].ToString().ToDecimal() : 0;
                            openingbalanceDtl.Credit = dtExOpeningBalance.Columns.Contains("Credit") ? drow["Credit"].ToString().ToDecimal() : 0;
                            openingbalanceDtl.Comments = dtExOpeningBalance.Columns.Contains("Comments") ? drow["Comments"].ToString() : "";
                            openingbalanceDtl.FK_CurrencyHdrID = _CurrencyID;
                            openingbalanceDtl.ExRate = exrate;

                            entOpeningBalanceDTL.Add(openingbalanceDtl);
                            db.OpeningBalanceDTLs.AddObject(openingbalanceDtl);
                        }
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgOpeningBalanceImportedSuccessfully_PleaseEditAndSaveTheNewVoucherToUpdateAccountBalance);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        #endregion

        #region OpeningStock
        private void LoadOpeningStockFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ItemNote"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Batch"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Unit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MultiRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Rate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Qty"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Depot"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserType1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserType2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserType3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserType4"; dtMappings.Rows.Add(drow);
            //bindMapp.DataSource = null;
            //dgMapp.DataSource = null;

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private string GetSeqNoOpeningStock()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.OpeningStock, 0, 0,"");
        }
        private int getProductIDFromCode(string sCode)
        {
            atACCContextEntities db = atContext.CreateContext();
            Product _product= db.Products.Where(x => x.Code == sCode).FirstOrDefault();
            if (_product != null)
            {
                return _product.id;
            }
            else
            {
                return 0;
            }
        }
        private int? getBatchIDFromName(string sBatchName, int iProductID)
        {
            atACCContextEntities db = atContext.CreateContext();
            ProductBatch pbatch = db.ProductBatches.Where(x => x.BatchName == sBatchName && x.FK_ProductID == iProductID).FirstOrDefault();
            if (pbatch != null)
            {
                return pbatch.id;
            }
            else
            {
                return null;
            }
        }
        private int? getUnitIDFromName(string sUnit, int iProductID)
        {
            atACCContextEntities db = atContext.CreateContext();
            ProductUnit punit = db.ProductUnits.Where(x => x.Name == sUnit && x.FK_ProductID == iProductID).FirstOrDefault();
            if (punit != null)
            {
                return punit.id;
            }
            else
            {
                return null;
            }
        }
        private int? getMultiRateIDFromName(string sRateName)
        {
            atACCContextEntities db = atContext.CreateContext();
            MultiRate prate = db.MultiRates.Where(x => x.RateName == sRateName).FirstOrDefault();
            if (prate != null)
            {
                return prate.id;
            }
            else
            {
                return null;
            }
        }
        
        private void fnCreateOpeningStocks()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExOpeningStock = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select  " + selectedExcelFields + " from [" + selectedSheet + "]";// Distinct removed for metro
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExOpeningStock);
                    int iProductid;
                    int? iBatchID, iUnitID, iMultiRateID;
                    string sBatchName, sUnitName, sMultiRateName;
                    List<string> Depos = dtExOpeningStock.AsEnumerable().Select(x => x["Depot"].ToString()).Distinct().ToList();
                    foreach(string depo in Depos)
                    {
                        List<DataRow> entCurrentOpeningStocks=  dtExOpeningStock.AsEnumerable().Where(x => x["Depot"].ToString() == depo).ToList();
                        double i = 0;
                        double dcCount = entCurrentOpeningStocks.Count;
                        pbar.Minimum = 0;
                        pbar.Maximum = dcCount.ToInt32();
                        if (!dtExOpeningStock.Columns.Contains("ProductCode"))
                        {
                            atMessageBox.Show(MessageKeys.MsgProductCodeMustBeBinded);
                            return;
                        }
                        if (!dtExOpeningStock.Columns.Contains("Qty"))
                        {
                            atMessageBox.Show(MessageKeys.MsgQtyMustBeBinded);
                            return;
                        }
                        if (!dtExOpeningStock.Columns.Contains("Depot"))
                        {
                            atMessageBox.Show(MessageKeys.MsgDepoMustbeSelected);
                            return;
                        }
                        if (!dtExOpeningStock.Columns.Contains("Rate"))
                        {
                            atMessageBox.Show(MessageKeys.MsgRateMustBeBinded);
                            return;
                        }
                        if (entCurrentOpeningStocks.Where(x => x["ProductCode"].ToString() != "").ToList().Count <= 0)
                        {
                            atMessageBox.Show(MessageKeys.MsgInvalidProductCode);
                            return;
                        }
                        if (entCurrentOpeningStocks.Where(x => x["Qty"].ToString() != "").ToList().Count <= 0)
                        {
                            atMessageBox.Show(MessageKeys.MsgInvalidQty);
                            return;
                        } if(entCurrentOpeningStocks.AsEnumerable().Where(x => x["Rate"].ToString() != "").ToList().Count <= 0)
                        {
                            atMessageBox.Show(MessageKeys.MsgInvalidRate);
                            return;
                        }

                        atACCContextEntities db = atContext.CreateContext();
                        int? iDepoID = db.Branches.Where(x => x.Name == depo).Select(x=>x.id).SingleOrDefault();
                        if (iDepoID == null || iDepoID == 0) { continue; }
                        string sVocherNo = GetSeqNoOpeningStock();
                        _openingStockHdr = new OpeningStockHDR();
                        _openingStockHdr.VoucherNo = sVocherNo;
                        _openingStockHdr.FK_DepoBranchID = iDepoID;
                        _openingStockHdr.VoucherDate = DateTime.Now;
                        _openingStockHdr.Remarks = "";
                        _openingStockHdr.LocationID = GlobalFunctions.LoginLocationID;
                        _openingStockHdr.LoginUserID = GlobalFunctions.LoginUserID;
                        _openingStockHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        #region Voucher Posting
                        _openingStockHdr.Sanctioned = true;
                        PostVoucher(ref db);
                        _openingStockHdr.FK_VoucherHdrID = entVoucherHdr.id;
                        #endregion
                        db.OpeningStockHDRs.AddObject(_openingStockHdr);
                        entOpeningStockDTL = new List<OpeningStockDTL>();
                        foreach (DataRow drow in entCurrentOpeningStocks)
                        {
                            if (drow["ProductCode"].ToString() == "") { continue; }
                            if (drow["Qty"].ToString() == "") { continue; }
                            if (drow["Rate"].ToString() == "") { continue; }
                            iProductid = getProductIDFromCode(drow["ProductCode"].ToString());
                            if (iProductid == 0) { continue; }
                            sBatchName=dtExOpeningStock.Columns.Contains("Batch") ? drow["Batch"].ToString() : "";
                            sUnitName = dtExOpeningStock.Columns.Contains("Unit") ? drow["Unit"].ToString() : "";
                            sMultiRateName = dtExOpeningStock.Columns.Contains("MultiRate") ? drow["MultiRate"].ToString() : "";
                            iBatchID = getBatchIDFromName(sBatchName, iProductid);
                            iUnitID = getUnitIDFromName(sUnitName, iProductid);
                            iMultiRateID = getMultiRateIDFromName(sMultiRateName);
                            OpeningStockDTL openingDtl = new OpeningStockDTL();
                            openingDtl.FK_OpeningStockHDRID = _openingStockHdr.id;
                            openingDtl.FK_ProductID = iProductid;
                            openingDtl.FK_BatchID = iBatchID;
                            openingDtl.FK_RateID = iMultiRateID;
                            openingDtl.FK_UnitID = iUnitID;
                            openingDtl.UserType1 = dtExOpeningStock.Columns.Contains("UserType1") ? drow["UserType1"].ToString() : null;
                            openingDtl.UserType2 = dtExOpeningStock.Columns.Contains("UserType2") ? drow["UserType2"].ToString() : null;
                            openingDtl.UserType3 = dtExOpeningStock.Columns.Contains("UserType3") ? drow["UserType3"].ToString() : null;
                            openingDtl.UserType4 = dtExOpeningStock.Columns.Contains("UserType4") ? drow["UserType4"].ToString() : null;
                            openingDtl.ItemNote =dtExOpeningStock.Columns.Contains("ItemNote") ? drow["ItemNote"].ToString():"";
                            openingDtl.Qty = drow["Qty"].ToString().ToDecimal();
                            openingDtl.Rate = drow["Rate"].ToString().ToDecimal();
                            openingDtl.Amount = openingDtl.Qty * openingDtl.Rate;
                            openingDtl.GrossAmount = openingDtl.Amount;
                            entOpeningStockDTL.Add(openingDtl);
                            db.OpeningStockDTLs.AddObject(openingDtl);
                            anihelper.SaveInventory(ref db, transType, _openingStockHdr, openingDtl);
                            i++;
                            UpdateProgressbar(i, dcCount);
                        }
                       
                        db.SaveChanges();
                        #region Add To Product Rates
                        db = atContext.CreateContext();
                        pbar.Minimum = 0;
                        pbar.Maximum = entOpeningStockDTL.Count;
                        pbar.Value = 1;
                        double dblLength = entOpeningStockDTL.Count;
                       int iCounter = 0;
                       foreach (OpeningStockDTL openingStockdtl in entOpeningStockDTL)
                        {
                            if (openingStockdtl.FK_ProductID != null)
                            {
                                IInventoryDTL2 inventoryDtl = (IInventoryDTL2)openingStockdtl;
                                _openingStockHdr.ContextID = (int)EnContextID.ADM_ImportView;
                                anihelper.CreateNewBarcode(iCounter+1, ref db, _openingStockHdr, inventoryDtl, ENMVMTTransactionType.OpeningStock);
                            }
                            iCounter++;
                            UpdateProgressbar(iCounter, dblLength);
                        }
                        db.SaveChanges();
                        #endregion

                    }
                }
                atMessageBox.Show(MessageKeys.MsgOpeningStocksImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        #region AccountPosting
        private void PostVoucher(ref atACCContextEntities db)
        {
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            decimal dcmGrandTotal = dtExOpeningStock.AsEnumerable()
                .Where(x=>x["ProductCode"].ToString()!="")
                .Sum(x => x["Qty"].ToString().ToDecimal() * x["Rate"].ToString().ToDecimal());
            // VoucherHdr Entry
            anihelper.DecorateVoucherHdr(entVoucherHdr,(int)EnContextID.ADM_ImportView, "", DateTime.Now
                , GlobalFunctions.CompanyCurrencyID, dcmGrandTotal, _openingStockHdr.VoucherNo, "OS");
            anihelper.AddVoucherDtl(entVoucherDtls, 0, GlobalFunctions.accOpeningStock, "Opening Stock", 1, (dcmGrandTotal), dcmGrandTotal,"","");
            anihelper.PostVoucher(true, entVoucherHdr, entVoucherDtls, ref db, true,null);

        }
        #endregion
        #endregion

        #region Product
        private string GetSeqNoProduct()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Product, 0, 0,"");
        }
        public bool ValidateProductMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow ProductGroup = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "ProductGroup").SingleOrDefault();

            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped+"("+MessageKeys.MsgProductCode +"). "+MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgProductName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (ProductGroup != null && ProductGroup["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgProductGroup + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadProductFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            Product p;
            drow = dtMappings.NewRow(); drow["Destination"] = "Code"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "InternationalBarcode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Name"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Description"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductGroup"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "HSNCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MinLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ReorderLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MaxLimit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MRPRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MinimumSalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "WeighingScaleProduct"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "WeighingScaleReadMode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SenseWeighingScale"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PLUNo"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "BaseUnit"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit1CF"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit1PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit1SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit1Barcode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit2CF"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit2PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit2SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit2Barcode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit3CF"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit3PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit3SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit3Barcode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit4CF"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit4PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit4SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AddlUnit4Barcode"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate5"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate5"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "UserField1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField5"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField6"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField7"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField8"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField9"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField10"; dtMappings.Rows.Add(drow);

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateProducts()
        {
            double i = 0;
            try
            {
                if (!ValidateProductMapping()) { return; }
                atACCContextEntities db1 = atContext.CreateContext();
                ANISeting entANISettings = db1.ANISetings.Where(x => x.id == (int)ENANISettings.EnableDuplicateProductNameCreation).SingleOrDefault();
                bool blnDuplicateProductNameCreation = entANISettings.Value.toBool();
                if(!blnDuplicateProductNameCreation)
                {
                    if(atMessageBox.Show("Duplicate Product Name is not allowed now, Do you want to continue?",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) { return; }
                }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") 
                {
                    atMessageBox.Show(MessageKeys.MsgMappingFieldMustBeSelected);
                }
                dtExProduct = new DataTable();
                
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExProduct);
                    
                    double dcCount = dtExProduct.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();


                    int iRefInterval = dcCount > 1000 ? 100 : 10;
                    StringBuilder sbDupCodes = new StringBuilder();
                    StringBuilder sbDupName = new StringBuilder();
                    ImportCount = 0;
                    foreach (DataRow drow in dtExProduct.Rows)
                    {
                        if(fnCreateProduct(drow, blnDuplicateProductNameCreation, sbDupCodes, sbDupName))
                            ImportCount++;

                        i++;
                        if (i % iRefInterval == 0 || i == dcCount)
                        {
                            UpdateProgressbar(i, dcCount);
                        }
                    }
                    if (sbDupCodes.ToString2() != "")
                    {
                        MessageView message = new MessageView("Products already exist with the following codes:", sbDupCodes.ToString2());
                        message.ShowDialog();
                    }
                    if (sbDupName.ToString2() != "")
                    {
                        MessageView message = new MessageView("Products already exist with the following name:", sbDupName.ToString2());
                        message.ShowDialog();
                    }
                    
                }
                MessageBox.Show(ImportCount + " " + MessageKeys.MsgProductsImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                if (ex.InnerException.InnerException != null)
                {
                    MessageBox.Show(ex.InnerException.InnerException.Message);
                }
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.InnerException.Message);
                }
                throw new Exception("Error while importing record " + (i + 1).ToString() + "\n" + ex.Message + "\n" + ex.StackTrace);
                
            }
        }
        private bool fnCreateProduct(DataRow drow, bool blnDuplicateProductNameCreation, StringBuilder sbDupCodes, StringBuilder sbDupName)
        {
            bool isBaseUnitExist = false;
            if (drow["Name"].ToString() == "") 
            { 
                return false; 
            }
            if (drow["ProductGroup"].ToString() == "")
            { 
                return false;
            }
            if (drow["Code"].ToString() == "")
            {
                try
                {
                    drow["Code"] = GetSeqNoProduct();
                }
                catch
                {
                    throw new Exception("Multiple Data types found in the Code.");
                }
            }
            
            using (atACCContextEntities db = atContext.CreateContext())
            {
                string sProductName = drow["Name"].ToString();
                if (blnDuplicateProductNameCreation == false && db.Products.Where(x => x.Name == sProductName).Any())
                {
                    //atMessageBox.Show(MessageKeys.MsgAlreadyAProductExistsWithName +" "+ sProductName);
                    sbDupName.Append(sProductName + ",\n");
                    return false;
                }
                string sCode=drow["Code"].ToString();
                if(sCode.Length > 35)
                {
                    MessageBox.Show("Code length must be less than 35 :" + " " + sCode);
                    return false;
                }
                if(db.Products.Where(x=>x.Code.ToUpper()==sCode.ToUpper()).Any())
                {
                    //MessageBox.Show(MessageKeys.MsgAlreadyAProductExistsWithCode+" " + sCode);
                    sbDupCodes.Append(sCode + ",\n");
                    return false;
                }
                string sProductGroup = drow["ProductGroup"].ToString();
                ProductGroup group = db.ProductGroups.Where(x => x.Name == sProductGroup).SingleOrDefault();
                if (group == null) { return false; }
                #region Product Main
                Product product = new Product();
                product.LocationID = GlobalFunctions.LoginLocationID;
                product.LoginUserID = GlobalFunctions.LoginUserID;
                product.Code = dtExProduct.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                product.InterNationalBarcode = dtExProduct.Columns.Contains("InternationalBarcode") ? drow["InternationalBarcode"].ToString() : "";
                product.Name = dtExProduct.Columns.Contains("Name") ? drow["Name"].ToString() : "";
                product.Description = dtExProduct.Columns.Contains("Description") ? drow["Description"].ToString() : "";
                product.FK_ProductGroupID = group.id;
                product.Status = 1;
                
                db.Products.AddObject(product);
                #endregion
               
                #region DefaultRate
                ProductRates prate = new ProductRates();
                prate.FK_ProductID = product.id;
                prate.LoginUserID = GlobalFunctions.LoginUserID;
                prate.LocationID = GlobalFunctions.LoginLocationID;
                prate.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate") ? drow["PurchaseRate"].ToString() : "0").ToDecimal();
                prate.SalesRate = (dtExProduct.Columns.Contains("SalesRate") ? drow["SalesRate"].ToString() : "0").ToDecimal();
                prate.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                prate.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                prate.isDefault = true;
                db.ProductRates.AddObject(prate);
                #endregion
                #region Base Unit
                ProductUnit punitBase = new ProductUnit(); ;
                if((dtExProduct.Columns.Contains("BaseUnit") ? drow["BaseUnit"].ToString():"")!="")
                {
                    punitBase.FK_ProductID = product.id;
                    punitBase.isBaseUnit = 1;
                    punitBase.CF = 1;
                    punitBase.RevCF = 1;
                    punitBase.Name = (dtExProduct.Columns.Contains("BaseUnit") ? drow["BaseUnit"].ToString() : "");
                    punitBase.ShortName = (dtExProduct.Columns.Contains("BaseUnit") ? drow["BaseUnit"].ToString() : "");
                    db.ProductUnits.AddObject(punitBase);
                    ProductRates prateBaseUnit = new ProductRates();
                    prateBaseUnit.id = 0;
                    prateBaseUnit.FK_ProductID = product.id;
                    prateBaseUnit.FK_UnitID = punitBase.id;
                    prateBaseUnit.LoginUserID = GlobalFunctions.LoginUserID;
                    prateBaseUnit.LocationID = GlobalFunctions.LoginLocationID;
                    prateBaseUnit.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate") ? drow["PurchaseRate"].ToString() : "0").ToDecimal();
                    prateBaseUnit.SalesRate = (dtExProduct.Columns.Contains("SalesRate") ? drow["SalesRate"].ToString() : "0").ToDecimal();
                    prateBaseUnit.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                    prateBaseUnit.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                    prateBaseUnit.isDefault = true;
                    db.ProductRates.AddObject(prateBaseUnit);

                    if ((dtExProduct.Columns.Contains("PurchaseRate1") ? drow["PurchaseRate1"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate1") ? drow["SalesRate1"].ToString() : "").ToDecimal() != 0)
                    {
                        ProductRates prateBaseUnitRate1 = new ProductRates();
                        prateBaseUnitRate1.id = 0;
                        prateBaseUnitRate1.FK_ProductID = product.id;
                        prateBaseUnitRate1.FK_UnitID = punitBase.id;
                        prateBaseUnitRate1.FK_RateID = 1;
                        prateBaseUnitRate1.LoginUserID = GlobalFunctions.LoginUserID;
                        prateBaseUnitRate1.LocationID = GlobalFunctions.LoginLocationID;
                        prateBaseUnitRate1.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate1") ? drow["PurchaseRate1"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate1.SalesRate = (dtExProduct.Columns.Contains("SalesRate1") ? drow["SalesRate1"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate1.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate1.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate1.isDefault = true;
                        db.ProductRates.AddObject(prateBaseUnitRate1);
                    }
                    if ((dtExProduct.Columns.Contains("PurchaseRate2") ? drow["PurchaseRate2"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate2") ? drow["SalesRate2"].ToString() : "").ToDecimal() != 0)
                    {
                        ProductRates prateBaseUnitRate2 = new ProductRates();
                        prateBaseUnitRate2.id = 0;
                        prateBaseUnitRate2.FK_ProductID = product.id;
                        prateBaseUnitRate2.FK_UnitID = punitBase.id;
                        prateBaseUnitRate2.FK_RateID = 2;
                        prateBaseUnitRate2.LoginUserID = GlobalFunctions.LoginUserID;
                        prateBaseUnitRate2.LocationID = GlobalFunctions.LoginLocationID;
                        prateBaseUnitRate2.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate2") ? drow["PurchaseRate2"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate2.SalesRate = (dtExProduct.Columns.Contains("SalesRate2") ? drow["SalesRate2"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate2.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate2.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate2.isDefault = true;
                        db.ProductRates.AddObject(prateBaseUnitRate2);
                    }
                    if ((dtExProduct.Columns.Contains("PurchaseRate3") ? drow["PurchaseRate3"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate3") ? drow["SalesRate3"].ToString() : "").ToDecimal() != 0)
                    {
                        ProductRates prateBaseUnitRate3 = new ProductRates();
                        prateBaseUnitRate3.id = 0;
                        prateBaseUnitRate3.FK_ProductID = product.id;
                        prateBaseUnitRate3.FK_UnitID = punitBase.id;
                        prateBaseUnitRate3.FK_RateID = 3;
                        prateBaseUnitRate3.LoginUserID = GlobalFunctions.LoginUserID;
                        prateBaseUnitRate3.LocationID = GlobalFunctions.LoginLocationID;
                        prateBaseUnitRate3.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate3") ? drow["PurchaseRate3"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate3.SalesRate = (dtExProduct.Columns.Contains("SalesRate3") ? drow["SalesRate3"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate3.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate3.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate3.isDefault = true;
                        db.ProductRates.AddObject(prateBaseUnitRate3);
                    }
                    if ((dtExProduct.Columns.Contains("PurchaseRate4") ? drow["PurchaseRate4"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate4") ? drow["SalesRate4"].ToString() : "").ToDecimal() != 0)
                    {
                        ProductRates prateBaseUnitRate4 = new ProductRates();
                        prateBaseUnitRate4.id = 0;
                        prateBaseUnitRate4.FK_ProductID = product.id;
                        prateBaseUnitRate4.FK_UnitID = punitBase.id;
                        prateBaseUnitRate4.FK_RateID = 4;
                        prateBaseUnitRate4.LoginUserID = GlobalFunctions.LoginUserID;
                        prateBaseUnitRate4.LocationID = GlobalFunctions.LoginLocationID;
                        prateBaseUnitRate4.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate4") ? drow["PurchaseRate4"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate4.SalesRate = (dtExProduct.Columns.Contains("SalesRate4") ? drow["SalesRate4"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate4.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate4.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate4.isDefault = true;
                        db.ProductRates.AddObject(prateBaseUnitRate4);
                    }
                    if ((dtExProduct.Columns.Contains("PurchaseRate5") ? drow["PurchaseRate5"].ToString() : "").ToDecimal() != 0
                   || (dtExProduct.Columns.Contains("SalesRate5") ? drow["SalesRate5"].ToString() : "").ToDecimal() != 0)
                    {
                        ProductRates prateBaseUnitRate5 = new ProductRates();
                        prateBaseUnitRate5.id = 0;
                        prateBaseUnitRate5.FK_ProductID = product.id;
                        prateBaseUnitRate5.FK_UnitID = punitBase.id;
                        prateBaseUnitRate5.FK_RateID = 5;
                        prateBaseUnitRate5.LoginUserID = GlobalFunctions.LoginUserID;
                        prateBaseUnitRate5.LocationID = GlobalFunctions.LoginLocationID;
                        prateBaseUnitRate5.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate5") ? drow["PurchaseRate5"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate5.SalesRate = (dtExProduct.Columns.Contains("SalesRate5") ? drow["SalesRate5"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate5.MRPRate = (dtExProduct.Columns.Contains("MRPRate") ? drow["MRPRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate5.MinimumSalesRate = (dtExProduct.Columns.Contains("MinimumSalesRate") ? drow["MinimumSalesRate"].ToString() : "0").ToDecimal();
                        prateBaseUnitRate5.isDefault = true;
                        db.ProductRates.AddObject(prateBaseUnitRate5);
                    }
                    isBaseUnitExist = true;
                }
                #endregion
                #region Product VRL
                ProductVRL _productVRL = new ProductVRL();
                _productVRL.FK_ProductID = product.id;
                _productVRL.LoginUserID = GlobalFunctions.LoginUserID;
                _productVRL.LocationID = GlobalFunctions.LoginLocationID;
                _productVRL.HSNCode = dtExProduct.Columns.Contains("HSNCode") ? drow["HSNCode"].ToString() : "";
                _productVRL.MinLimit = (dtExProduct.Columns.Contains("MinLimit") ? drow["MinLimit"].ToString() : "").ToInt32();
                _productVRL.MaxLimit = (dtExProduct.Columns.Contains("MaxLimit") ? drow["MaxLimit"].ToString() : "").ToInt32();
                _productVRL.ReorderLimit = (dtExProduct.Columns.Contains("ReorderLimit") ? drow["ReorderLimit"].ToString() : "").ToInt32();

                _productVRL.IsWeighingScaleProduct = ((dtExProduct.Columns.Contains("WeighingScaleProduct") && drow["WeighingScaleProduct"].ToString() == "True") ? 1 : 0).ToInt32();
                string sWSRM = (dtExProduct.Columns.Contains("WeighingScaleReadMode") ? drow["WeighingScaleReadMode"].ToString() : "");
                if (sWSRM != "" && sWSRM != "NULL")
                {
                    string WeighScRead = drow["WeighingScaleReadMode"].ToString();
                    int WeReadMode = db.MasterValues.Where(x => x.Description == WeighScRead).SingleOrDefault().id;
                    _productVRL.WeighScaleReadMode = WeReadMode;
                }
                else { _productVRL.WeighScaleReadMode = null; }
                _productVRL.SenseWeighScale = (dtExProduct.Columns.Contains("SenseWeighingScale").ToString() == "True" ? true : false);
                
                _productVRL.IsNonStock = 0;
                _productVRL.PLUNO = dtExProduct.Columns.Contains("PLUNo") ? drow["PLUNo"].ToInt32() : 0;
                _productVRL.UserField1 = dtExProduct.Columns.Contains("UserField1") ? drow["UserField1"].ToString() : "";
                _productVRL.UserField2 = dtExProduct.Columns.Contains("UserField2") ? drow["UserField2"].ToString() : "";
                _productVRL.UserField3 = dtExProduct.Columns.Contains("UserField3") ? drow["UserField3"].ToString() : "";
                _productVRL.UserField4 = dtExProduct.Columns.Contains("UserField4") ? drow["UserField4"].ToString() : "";
                _productVRL.UserField5 = dtExProduct.Columns.Contains("UserField5") ? drow["UserField5"].ToString() : "";
                _productVRL.UserField6 = dtExProduct.Columns.Contains("UserField6") ? drow["UserField6"].ToString() : "";
                _productVRL.UserField7 = dtExProduct.Columns.Contains("UserField7") ? drow["UserField7"].ToString() : "";
                _productVRL.UserField8 = dtExProduct.Columns.Contains("UserField8") ? drow["UserField8"].ToString() : "";
                _productVRL.UserField9 = dtExProduct.Columns.Contains("UserField9") ? drow["UserField9"].ToString() : "";
                _productVRL.UserField10 = dtExProduct.Columns.Contains("UserField10") ? drow["UserField10"].ToString() : "";

                if (punitBase != null && isBaseUnitExist)
                {
                    _productVRL.FK_DefaultPurchaseUnit = punitBase.id;
                    _productVRL.FK_DefaultSalesUnit = punitBase.id;
                }
                db.ProductVRLs.AddObject(_productVRL);
                #endregion
               
                #region Additional Unit1
                if((dtExProduct.Columns.Contains("AddlUnit1") ? drow["AddlUnit1"].ToString() : "")!="")
                {
                    ProductUnit pAddnlUnit1 = new ProductUnit();
                    pAddnlUnit1.id = -1;
                    pAddnlUnit1.FK_ProductID = product.id;
                    pAddnlUnit1.isBaseUnit = 0;
                    pAddnlUnit1.CF = (dtExProduct.Columns.Contains("AddlUnit1CF") ? drow["AddlUnit1CF"].ToString() : "0.1").ToDecimal();
                    pAddnlUnit1.RevCF = 1 / pAddnlUnit1.CF;
                    pAddnlUnit1.Name = (dtExProduct.Columns.Contains("AddlUnit1") ? drow["AddlUnit1"].ToString() : "");
                    pAddnlUnit1.ShortName = (dtExProduct.Columns.Contains("AddlUnit1") ? drow["AddlUnit1"].ToString() : "");
                    db.ProductUnits.AddObject(pAddnlUnit1);
                    ProductRates prateAddnlUnit1 = new ProductRates();
                    prateAddnlUnit1.FK_ProductID = product.id;
                    prateAddnlUnit1.FK_UnitID = pAddnlUnit1.id;
                    prateAddnlUnit1.LoginUserID = GlobalFunctions.LoginUserID;
                    prateAddnlUnit1.LocationID = GlobalFunctions.LoginLocationID;
                    prateAddnlUnit1.PurchaseRate = (dtExProduct.Columns.Contains("AddlUnit1PurchaseRate") ? drow["AddlUnit1PurchaseRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit1.SalesRate = (dtExProduct.Columns.Contains("AddlUnit1SalesRate") ? drow["AddlUnit1SalesRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit1.UnitBarcode = (dtExProduct.Columns.Contains("AddlUnit1Barcode") ? drow["AddlUnit1Barcode"].ToString() : "");
                    prateAddnlUnit1.isDefault = true;
                    db.ProductRates.AddObject(prateAddnlUnit1);
                }
                #endregion
                #region Additional Unit2
                if((dtExProduct.Columns.Contains("AddlUnit2") ? drow["AddlUnit2"].ToString() : "")!="")
                {
                    ProductUnit pAddnlUnit2 = new ProductUnit();
                    pAddnlUnit2.id = -2;
                    pAddnlUnit2.FK_ProductID = product.id;
                    pAddnlUnit2.isBaseUnit = 0;
                    pAddnlUnit2.CF = (dtExProduct.Columns.Contains("AddlUnit2CF") ? drow["AddlUnit2CF"].ToString() : "0.1").ToDecimal();
                    pAddnlUnit2.RevCF = 1 / pAddnlUnit2.CF;
                    pAddnlUnit2.Name = (dtExProduct.Columns.Contains("AddlUnit2") ? drow["AddlUnit2"].ToString() : "");
                    pAddnlUnit2.ShortName = (dtExProduct.Columns.Contains("AddlUnit2") ? drow["AddlUnit2"].ToString() : "");
                    db.ProductUnits.AddObject(pAddnlUnit2);
                    ProductRates prateAddnlUnit2 = new ProductRates();
                    prateAddnlUnit2.FK_ProductID = product.id;
                    prateAddnlUnit2.FK_UnitID = pAddnlUnit2.id;
                    prateAddnlUnit2.LoginUserID = GlobalFunctions.LoginUserID;
                    prateAddnlUnit2.LocationID = GlobalFunctions.LoginLocationID;
                    prateAddnlUnit2.PurchaseRate = (dtExProduct.Columns.Contains("AddlUnit2PurchaseRate") ? drow["AddlUnit2PurchaseRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit2.SalesRate = (dtExProduct.Columns.Contains("AddlUnit2SalesRate") ? drow["AddlUnit2SalesRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit2.UnitBarcode = (dtExProduct.Columns.Contains("AddlUnit2Barcode") ? drow["AddlUnit2Barcode"].ToString() : "");
                    prateAddnlUnit2.isDefault = true;
                    db.ProductRates.AddObject(prateAddnlUnit2);
                 }
                #endregion
                #region Additional Unit3
                if ((dtExProduct.Columns.Contains("AddlUnit3") ? drow["AddlUnit3"].ToString() : "") != "")
                {
                    ProductUnit pAddnlUnit3 = new ProductUnit();
                    pAddnlUnit3.id = -3;
                    pAddnlUnit3.FK_ProductID = product.id;
                    pAddnlUnit3.isBaseUnit = 0;
                    pAddnlUnit3.CF = (dtExProduct.Columns.Contains("AddlUnit3CF") ? drow["AddlUnit3CF"].ToString() : "0.1").ToDecimal();
                    pAddnlUnit3.RevCF = 1 / pAddnlUnit3.CF;
                    pAddnlUnit3.Name = (dtExProduct.Columns.Contains("AddlUnit3") ? drow["AddlUnit3"].ToString() : "");
                    pAddnlUnit3.ShortName = (dtExProduct.Columns.Contains("AddlUnit3") ? drow["AddlUnit3"].ToString() : "");
                    db.ProductUnits.AddObject(pAddnlUnit3);
                    ProductRates prateAddnlUnit3 = new ProductRates();
                    prateAddnlUnit3.FK_ProductID = product.id;
                    prateAddnlUnit3.FK_UnitID = pAddnlUnit3.id;
                    prateAddnlUnit3.LoginUserID = GlobalFunctions.LoginUserID;
                    prateAddnlUnit3.LocationID = GlobalFunctions.LoginLocationID;
                    prateAddnlUnit3.PurchaseRate = (dtExProduct.Columns.Contains("AddlUnit3PurchaseRate") ? drow["AddlUnit3PurchaseRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit3.SalesRate = (dtExProduct.Columns.Contains("AddlUnit3SalesRate") ? drow["AddlUnit3SalesRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit3.UnitBarcode = (dtExProduct.Columns.Contains("AddlUnit3Barcode") ? drow["AddlUnit3Barcode"].ToString() : "");
                    prateAddnlUnit3.isDefault = true;
                    db.ProductRates.AddObject(prateAddnlUnit3);
                }
                #endregion
                #region Additional Unit4
                if ((dtExProduct.Columns.Contains("AddlUnit4") ? drow["AddlUnit4"].ToString() : "") != "")
                {
                    ProductUnit pAddnlUnit4 = new ProductUnit();
                    pAddnlUnit4.id = -4;
                    pAddnlUnit4.FK_ProductID = product.id;
                    pAddnlUnit4.isBaseUnit = 0;
                    pAddnlUnit4.CF = (dtExProduct.Columns.Contains("AddlUnit4CF") ? drow["AddlUnit4CF"].ToString() : "0.1").ToDecimal();
                    pAddnlUnit4.RevCF = 1 / pAddnlUnit4.CF;
                    pAddnlUnit4.Name = (dtExProduct.Columns.Contains("AddlUnit4") ? drow["AddlUnit4"].ToString() : "");
                    pAddnlUnit4.ShortName = (dtExProduct.Columns.Contains("AddlUnit4") ? drow["AddlUnit4"].ToString() : "");
                    db.ProductUnits.AddObject(pAddnlUnit4);
                    ProductRates prateAddnlUnit4 = new ProductRates();
                    prateAddnlUnit4.FK_ProductID = product.id;
                    prateAddnlUnit4.FK_UnitID = pAddnlUnit4.id;
                    prateAddnlUnit4.LoginUserID = GlobalFunctions.LoginUserID;
                    prateAddnlUnit4.LocationID = GlobalFunctions.LoginLocationID;
                    prateAddnlUnit4.PurchaseRate = (dtExProduct.Columns.Contains("AddlUnit4PurchaseRate") ? drow["AddlUnit4PurchaseRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit4.SalesRate = (dtExProduct.Columns.Contains("AddlUnit4SalesRate") ? drow["AddlUnit4SalesRate"].ToString() : "0").ToDecimal();
                    prateAddnlUnit4.UnitBarcode = (dtExProduct.Columns.Contains("AddlUnit4Barcode") ? drow["AddlUnit4Barcode"].ToString() : "");
                    prateAddnlUnit4.isDefault = true;
                    db.ProductRates.AddObject(prateAddnlUnit4);
                }
                #endregion
                #region MultiRate1
                if ((dtExProduct.Columns.Contains("PurchaseRate1") ? drow["PurchaseRate1"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate1") ? drow["SalesRate1"].ToString() : "").ToDecimal() != 0)
                {
                    ProductRates prateMultiRate1 = new ProductRates();
                    prateMultiRate1.FK_ProductID = product.id;
                    prateMultiRate1.FK_RateID = 1;
                    prateMultiRate1.LoginUserID = GlobalFunctions.LoginUserID;
                    prateMultiRate1.LocationID = GlobalFunctions.LoginLocationID;
                    prateMultiRate1.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate1") ? drow["PurchaseRate1"].ToString() : "0").ToDecimal();
                    prateMultiRate1.SalesRate = (dtExProduct.Columns.Contains("SalesRate1") ? drow["SalesRate1"].ToString() : "0").ToDecimal();
                    prateMultiRate1.isDefault = true;
                    db.ProductRates.AddObject(prateMultiRate1);
                }
                #endregion
                #region MultiRate2
                if ((dtExProduct.Columns.Contains("PurchaseRate2") ? drow["PurchaseRate2"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate2") ? drow["SalesRate2"].ToString() : "").ToDecimal() != 0)
                {
                    ProductRates prateMultiRate2 = new ProductRates();
                    prateMultiRate2.FK_ProductID = product.id;
                    prateMultiRate2.FK_RateID = 2;
                    prateMultiRate2.LoginUserID = GlobalFunctions.LoginUserID;
                    prateMultiRate2.LocationID = GlobalFunctions.LoginLocationID;
                    prateMultiRate2.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate2") ? drow["PurchaseRate2"].ToString() : "0").ToDecimal();
                    prateMultiRate2.SalesRate = (dtExProduct.Columns.Contains("SalesRate2") ? drow["SalesRate2"].ToString() : "0").ToDecimal();
                    prateMultiRate2.isDefault = true;
                    db.ProductRates.AddObject(prateMultiRate2);
                }
                #endregion
                #region MultiRate3
                if ((dtExProduct.Columns.Contains("PurchaseRate3") ? drow["PurchaseRate3"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate3") ? drow["SalesRate3"].ToString() : "").ToDecimal() != 0)
                {
                    ProductRates prateMultiRate3 = new ProductRates();
                    prateMultiRate3.FK_ProductID = product.id;
                    prateMultiRate3.FK_RateID = 3;
                    prateMultiRate3.LoginUserID = GlobalFunctions.LoginUserID;
                    prateMultiRate3.LocationID = GlobalFunctions.LoginLocationID;
                    prateMultiRate3.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate3") ? drow["PurchaseRate3"].ToString() : "0").ToDecimal();
                    prateMultiRate3.SalesRate = (dtExProduct.Columns.Contains("SalesRate3") ? drow["SalesRate3"].ToString() : "0").ToDecimal();
                    prateMultiRate3.isDefault = true;
                    db.ProductRates.AddObject(prateMultiRate3);
                }
                #endregion
                #region MultiRate4
                if ((dtExProduct.Columns.Contains("PurchaseRate4") ? drow["PurchaseRate4"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate4") ? drow["SalesRate4"].ToString() : "").ToDecimal() != 0)
                {
                    ProductRates prateMultiRate4 = new ProductRates();
                    prateMultiRate4.FK_ProductID = product.id;
                    prateMultiRate4.FK_RateID = 4;
                    prateMultiRate4.LoginUserID = GlobalFunctions.LoginUserID;
                    prateMultiRate4.LocationID = GlobalFunctions.LoginLocationID;
                    prateMultiRate4.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate4") ? drow["PurchaseRate4"].ToString() : "0").ToDecimal();
                    prateMultiRate4.SalesRate = (dtExProduct.Columns.Contains("SalesRate4") ? drow["SalesRate4"].ToString() : "0").ToDecimal();
                    prateMultiRate4.isDefault = true;
                    db.ProductRates.AddObject(prateMultiRate4);
                }
                #endregion
                #region MultiRate5
                if ((dtExProduct.Columns.Contains("PurchaseRate5") ? drow["PurchaseRate5"].ToString() : "").ToDecimal() != 0
                    || (dtExProduct.Columns.Contains("SalesRate5") ? drow["SalesRate5"].ToString() : "").ToDecimal() != 0)
                {
                    ProductRates prateMultiRate5 = new ProductRates();
                    prateMultiRate5.FK_ProductID = product.id;
                    prateMultiRate5.FK_RateID = 5;
                    prateMultiRate5.LoginUserID = GlobalFunctions.LoginUserID;
                    prateMultiRate5.LocationID = GlobalFunctions.LoginLocationID;
                    prateMultiRate5.PurchaseRate = (dtExProduct.Columns.Contains("PurchaseRate5") ? drow["PurchaseRate5"].ToString() : "0").ToDecimal();
                    prateMultiRate5.SalesRate = (dtExProduct.Columns.Contains("SalesRate5") ? drow["SalesRate5"].ToString() : "0").ToDecimal();
                    prateMultiRate5.isDefault = true;
                    db.ProductRates.AddObject(prateMultiRate5);
                }
                #endregion
                db.SaveChanges();
            }
            return true;
        }
        public string ToArabic(string LatinString)
        {
            if (LatinString == "") { return ""; }
            Encoding latin = Encoding.GetEncoding(1252);
            var bytes = latin.GetBytes(LatinString);

            var arabic = Encoding.GetEncoding(1256);
            return arabic.GetString(bytes);
        }
        public string ToLatin(string ArabicString)
        {
            Encoding unicode = Encoding.GetEncoding(1256);
            var bytes = unicode.GetBytes(ArabicString);

            Encoding latin = Encoding.GetEncoding(1252);
            return latin.GetString(bytes);
        }
        #endregion

        #region Product Batch
        public bool ValidateProductBatchMapping()
        {
            DataRow ProductName = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "ProductName").SingleOrDefault();
            DataRow BatchCode = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BatchCode").SingleOrDefault();
            DataRow BatchName = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BatchName").SingleOrDefault();

            if (ProductName != null && ProductName["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgProductName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (BatchCode != null && BatchCode["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgBatchCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (BatchName != null && BatchName["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgBatchName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadProductBatchFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BatchCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "BatchName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Description"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Manuf_Date"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ExpiryDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MRP"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "MinSalesRate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Barcode"; dtMappings.Rows.Add(drow);
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateProductBatches()
        {
            double i = 0;
            try
            {
                if (!ValidateProductBatchMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExProductBatch = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExProductBatch);
                    
                    double dcCount = dtExProductBatch.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExProductBatch.Rows)
                    {
                        fnCreateProductBatch(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgProductBatchImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                new Exception("Error while importing record " + (i + 1), ex);
            }
        }
        private bool fnCreateProductBatch(DataRow drow)
        {
            if (drow["BatchName"].ToString() == "") { return false; }
            if (drow["ProductName"].ToString() == "") { return false; }
           
            atACCContextEntities db = atContext.CreateContext();
            string sProductName=drow["ProductName"].ToString();
            Product _product= db.Products.Where(x => x.Name == sProductName).FirstOrDefault();
            if (_product == null) { return false; }
            
            ProductBatch _productBatch = new ProductBatch();
            _productBatch.FK_ProductID = _product.id;
            _productBatch.LocationID = GlobalFunctions.LoginLocationID;
            _productBatch.LoginUserID = GlobalFunctions.LoginUserID;
            _productBatch.BatchCode = dtExProductBatch.Columns.Contains("BatchCode") ? drow["BatchCode"].ToString() : "";
            _productBatch.BatchName = dtExProductBatch.Columns.Contains("BatchName") ? drow["BatchName"].ToString() : "";
            _productBatch.Description = dtExProductBatch.Columns.Contains("Description") ? drow["Description"].ToString() : "";
            _productBatch.ManufDate = dtExProductBatch.Columns.Contains("Manuf_Date") ? drow["Manuf_Date"].ToString().toDateTime() : DateTime.Now;
            _productBatch.ExpiryDate = dtExProductBatch.Columns.Contains("ExpiryDate") ? drow["ExpiryDate"].ToString().toDateTime() : DateTime.Now;
            
            if (db.ProductBatches.Any(x => x.FK_ProductID == _product.id && x.BatchName == _productBatch.BatchName))
                return true;

            db.ProductBatches.AddObject(_productBatch);
            ProductRates _ProductRate = new ProductRates();
            _ProductRate.ContextID = 1222;
            _ProductRate.LocationID = GlobalFunctions.LoginLocationID;
            _ProductRate.LoginUserID = GlobalFunctions.LoginUserID;
            _ProductRate.FK_ProductID = _productBatch.FK_ProductID;
            _ProductRate.FK_BatchID = _productBatch.id;
            _ProductRate.PurchaseRate = (dtExProductBatch.Columns.Contains("PurchaseRate") ? drow["PurchaseRate"].ToString() : "0").ToDecimal();
            _ProductRate.SalesRate = (dtExProductBatch.Columns.Contains("SalesRate") ? drow["SalesRate"].ToString() : "0").ToDecimal();
            _ProductRate.MRPRate = (dtExProductBatch.Columns.Contains("MRP") ? drow["MRP"].ToString() : "0").ToDecimal();
            _ProductRate.MinimumSalesRate = (dtExProductBatch.Columns.Contains("MinSalesRate") ? drow["MinSalesRate"].ToString() : "0").ToDecimal(); ;
            _ProductRate.BatchBarcode = dtExProductBatch.Columns.Contains("Barcode") ? drow["Barcode"].ToString() : "";
            _ProductRate.isDefault = true;
            db.ProductRates.AddObject(_ProductRate);
            db.SaveChanges();

            return true;

        }
        #endregion

        #region Product Slab
        public bool ValidateProductSlabMapping()
        {
            DataRow ProductName = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "ProductName").SingleOrDefault();

            if (ProductName != null && ProductName["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgProductName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadProductSlabFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseDiscount"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesDiscount"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseExciseDuty"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesExciseDuty"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseTax1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesTax1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseTax2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesTax2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseTax3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesTax3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseAdditionalTax"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesAdditionalTax"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseVAT"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesVAT"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PurchaseGST"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesGST"; dtMappings.Rows.Add(drow);
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateProductSlabs()
        {
            try
            {
                if (!ValidateProductSlabMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExProductSlab = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExProductSlab);
                    double i = 0;
                    double dcCount = dtExProductSlab.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExProductSlab.Rows)
                    {
                        fnCreateProductSlab(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgProductSlab + " "+MessageKeys.MsgImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool fnCreateProductSlab(DataRow drow)
        {
            if (drow["ProductName"].ToString() == "") { return false; }

            atACCContextEntities db = atContext.CreateContext();
            string sProductName = drow["ProductName"].ToString();
            Product _product = db.Products.Where(x => x.Name == sProductName).FirstOrDefault();
            if (_product == null) { return false; }

            if ((dtExProductSlab.Columns.Contains("PurchaseDiscount") ? drow["PurchaseDiscount"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurDiscount = new ProductSlab();
                string _PurchaseDiscount = drow["PurchaseDiscount"].ToString();
                Slab _slab = db.Slabs.Where(x=>x.Name ==_PurchaseDiscount).FirstOrDefault();

                _ProdSlabPurDiscount.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurDiscount.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurDiscount.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                _ProdSlabPurDiscount.FK_ProductID = _product.id;
                _ProdSlabPurDiscount.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurDiscount);
            }
            if ((dtExProductSlab.Columns.Contains("SalesDiscount") ? drow["SalesDiscount"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesDiscount = new ProductSlab();
                string _SalesDiscount = drow["SalesDiscount"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesDiscount).FirstOrDefault();

                _ProdSlabSalesDiscount.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesDiscount.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesDiscount.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesDiscount.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                _ProdSlabSalesDiscount.FK_ProductID = _product.id;
                _ProdSlabSalesDiscount.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesDiscount);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseExciseDuty") ? drow["PurchaseExciseDuty"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseExciseDuty = new ProductSlab();
                string _PurchaseExciseDuty = drow["PurchaseExciseDuty"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseExciseDuty).FirstOrDefault();

                _ProdSlabPurchaseExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseExciseDuty.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseExciseDuty.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                _ProdSlabPurchaseExciseDuty.FK_ProductID = _product.id;
                _ProdSlabPurchaseExciseDuty.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseExciseDuty);
            }
            if ((dtExProductSlab.Columns.Contains("SalesExciseDuty") ? drow["SalesExciseDuty"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesExciseDuty = new ProductSlab();
                string _SalesExciseDuty = drow["SalesExciseDuty"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesExciseDuty).FirstOrDefault();

                _ProdSlabSalesExciseDuty.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesExciseDuty.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesExciseDuty.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesExciseDuty.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                _ProdSlabSalesExciseDuty.FK_ProductID = _product.id;
                _ProdSlabSalesExciseDuty.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesExciseDuty);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseTax1") ? drow["PurchaseTax1"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseTax1 = new ProductSlab();
                string _PurchaseTax1 = drow["PurchaseTax1"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseTax1).FirstOrDefault();

                _ProdSlabPurchaseTax1.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseTax1.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseTax1.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseTax1.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                _ProdSlabPurchaseTax1.FK_ProductID = _product.id;
                _ProdSlabPurchaseTax1.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseTax1);
            }
            if ((dtExProductSlab.Columns.Contains("SalesTax1") ? drow["SalesTax1"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesTax1 = new ProductSlab();
                string _SalesTax1 = drow["SalesTax1"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesTax1).FirstOrDefault();

                _ProdSlabSalesTax1.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesTax1.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesTax1.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesTax1.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                _ProdSlabSalesTax1.FK_ProductID = _product.id;
                _ProdSlabSalesTax1.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesTax1);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseTax2") ? drow["PurchaseTax2"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseTax2 = new ProductSlab();
                string _PurchaseTax2 = drow["PurchaseTax2"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseTax2).FirstOrDefault();

                _ProdSlabPurchaseTax2.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseTax2.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseTax2.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseTax2.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                _ProdSlabPurchaseTax2.FK_ProductID = _product.id;
                _ProdSlabPurchaseTax2.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseTax2);
            }
            if ((dtExProductSlab.Columns.Contains("SalesTax2") ? drow["SalesTax2"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesTax2 = new ProductSlab();
                string _SalesTax2 = drow["SalesTax2"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesTax2).FirstOrDefault();

                _ProdSlabSalesTax2.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesTax2.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesTax2.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesTax2.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                _ProdSlabSalesTax2.FK_ProductID = _product.id;
                _ProdSlabSalesTax2.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesTax2);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseTax3") ? drow["PurchaseTax3"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseTax3 = new ProductSlab();
                string _PurchaseTax3 = drow["PurchaseTax3"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseTax3).FirstOrDefault();

                _ProdSlabPurchaseTax3.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseTax3.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseTax3.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseTax3.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                _ProdSlabPurchaseTax3.FK_ProductID = _product.id;
                _ProdSlabPurchaseTax3.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseTax3);
            }
            if ((dtExProductSlab.Columns.Contains("SalesTax3") ? drow["SalesTax3"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesTax3 = new ProductSlab();
                string _SalesTax3 = drow["SalesTax3"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesTax3).FirstOrDefault();

                _ProdSlabSalesTax3.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesTax3.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesTax3.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesTax3.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                _ProdSlabSalesTax3.FK_ProductID = _product.id;
                _ProdSlabSalesTax3.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesTax3);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseAdditionalTax") ? drow["PurchaseAdditionalTax"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseAdditionalTax = new ProductSlab();
                string _PurchaseAdditionalTax = drow["PurchaseAdditionalTax"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseAdditionalTax).FirstOrDefault();

                _ProdSlabPurchaseAdditionalTax.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseAdditionalTax.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseAdditionalTax.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseAdditionalTax.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                _ProdSlabPurchaseAdditionalTax.FK_ProductID = _product.id;
                _ProdSlabPurchaseAdditionalTax.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseAdditionalTax);
            }
            if ((dtExProductSlab.Columns.Contains("SalesAdditionalTax") ? drow["SalesAdditionalTax"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesAdditionalTax = new ProductSlab();
                string _SalesAdditionalTax = drow["SalesAdditionalTax"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesAdditionalTax).FirstOrDefault();

                _ProdSlabSalesAdditionalTax.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesAdditionalTax.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesAdditionalTax.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesAdditionalTax.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                _ProdSlabSalesAdditionalTax.FK_ProductID = _product.id;
                _ProdSlabSalesAdditionalTax.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesAdditionalTax);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseVAT") ? drow["PurchaseVAT"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseVAT = new ProductSlab();
                string _PurchaseVAT = drow["PurchaseVAT"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseVAT).FirstOrDefault();

                _ProdSlabPurchaseVAT.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseVAT.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                _ProdSlabPurchaseVAT.FK_ProductID = _product.id;
                _ProdSlabPurchaseVAT.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseVAT);
            }
            if ((dtExProductSlab.Columns.Contains("SalesVAT") ? drow["SalesVAT"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesVAT = new ProductSlab();
                string _SalesVAT = drow["SalesVAT"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesVAT).FirstOrDefault();

                _ProdSlabSalesVAT.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesVAT.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                _ProdSlabSalesVAT.FK_ProductID = _product.id;
                _ProdSlabSalesVAT.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesVAT);
            }
            if ((dtExProductSlab.Columns.Contains("PurchaseGST") ? drow["PurchaseGST"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabPurchaseGST = new ProductSlab();
                string _PurchaseGST = drow["PurchaseGST"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _PurchaseGST).FirstOrDefault();

                _ProdSlabPurchaseGST.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabPurchaseGST.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabPurchaseGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                _ProdSlabPurchaseGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                _ProdSlabPurchaseGST.FK_ProductID = _product.id;
                _ProdSlabPurchaseGST.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabPurchaseGST);
            }
            if ((dtExProductSlab.Columns.Contains("SalesGST") ? drow["SalesGST"].ToString() : "") != "")
            {
                ProductSlab _ProdSlabSalesGST = new ProductSlab();
                string _SalesGST = drow["SalesGST"].ToString();
                Slab _slab = db.Slabs.Where(x => x.Name == _SalesGST).FirstOrDefault();

                _ProdSlabSalesGST.LocationID = GlobalFunctions.LoginLocationID;
                _ProdSlabSalesGST.LoginUserID = GlobalFunctions.LoginUserID;
                _ProdSlabSalesGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                _ProdSlabSalesGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                _ProdSlabSalesGST.FK_ProductID = _product.id;
                _ProdSlabSalesGST.FK_SlabID = _slab.id;
                db.ProductSlabs.AddObject(_ProdSlabSalesGST);
            }
            db.SaveChanges();
            return true;

        }
        #endregion

        #region Account Group
        public bool ValidateAccountGroupMapping()
        {
            DataRow GroupCode = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "GroupCode").SingleOrDefault();
            DataRow GroupName = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "GroupName").SingleOrDefault();
            DataRow ParentGroup = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "ParentGroup").SingleOrDefault();

            if (GroupCode != null && GroupCode["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (GroupName != null && GroupName["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgGroupName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (ParentGroup != null && ParentGroup["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgGroupUnder + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadAccountGroupFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "GroupCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "GroupName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Description"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ParentGroup"; dtMappings.Rows.Add(drow);
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateAccountGroups()
        {
            try
            {
                if (!ValidateAccountGroupMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExAccountGroup = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExAccountGroup);
                    double i = 0;
                    double dcCount = dtExAccountGroup.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExAccountGroup.Rows)
                    {
                        fnCreateAccountGroup(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgAccountGroup + " " + MessageKeys.MsgImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool fnCreateAccountGroup(DataRow drow)
        {
            if (drow["GroupCode"].ToString() == "") { return false; }
            if (drow["GroupName"].ToString() == "") { return false; }
            if (drow["ParentGroup"].ToString() == "") { return false; }

            atACCContextEntities db = atContext.CreateContext();
            string sParentGroup = drow["ParentGroup"].ToString();
            AccountGroup _accountgroup = db.AccountGroups.Where(x => x.GroupName == sParentGroup).FirstOrDefault();
            if (_accountgroup == null) { return false; }

            AccountGroup _AccountGrp = new AccountGroup();
            _AccountGrp.LocationID = GlobalFunctions.LoginLocationID;
            _AccountGrp.LoginUserID = GlobalFunctions.LoginUserID;
            _AccountGrp.Code = dtExAccountGroup.Columns.Contains("GroupCode") ? drow["GroupCode"].ToString() : "";
            _AccountGrp.GroupName = dtExAccountGroup.Columns.Contains("GroupName") ? drow["GroupName"].ToString() : "";
            _AccountGrp.GroupName2 = dtExAccountGroup.Columns.Contains("Description") ? drow["Description"].ToString() : "";
            _AccountGrp.Under = _accountgroup.id;
            _AccountGrp.Status = 1;
            db.AccountGroups.AddObject(_AccountGrp);
            db.SaveChanges();

            return true;
        }
        #endregion

        #region Account Ledger
        public bool ValidateAccountLedgerMapping()
        {
            DataRow LedgerCode = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "LedgerCode").SingleOrDefault();
            DataRow LedgerName = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "LedgerName").SingleOrDefault();
            DataRow ParentGroup = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "ParentGroup").SingleOrDefault();

            if (LedgerCode != null && LedgerCode["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgLedgerCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (LedgerName != null && LedgerName["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgLedgerName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (ParentGroup != null && ParentGroup["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgGroupUnder + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private void LoadAccountLedgerFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "LedgerName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Description"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ParentGroup"; dtMappings.Rows.Add(drow);
            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void fnCreateAccountLedgers()
        {
            try
            {
                if (!ValidateAccountLedgerMapping()) { return; }
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); }
                dtExAccountLedger = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExAccountLedger);
                    double i = 0;
                    double dcCount = dtExAccountLedger.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExAccountLedger.Rows)
                    {
                        fnCreateAccountLedger(drow);
                        i++;
                        UpdateProgressbar(i, dcCount);
                    }
                }
                atMessageBox.Show(MessageKeys.MsgLedger + " " + MessageKeys.MsgImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        private bool fnCreateAccountLedger(DataRow drow)
        {
            if (drow["LedgerCode"].ToString() == "") { return false; }
            if (drow["LedgerName"].ToString() == "") { return false; }
            if (drow["ParentGroup"].ToString() == "") { return false; }

            atACCContextEntities db = atContext.CreateContext();
            string sParentGroup = drow["ParentGroup"].ToString();
            AccountGroup _accountgroup = db.AccountGroups.Where(x => x.GroupName == sParentGroup).FirstOrDefault();
            if (_accountgroup == null) { return false; }

            AccountLedger _AccountLedger = new AccountLedger();
            _AccountLedger.LocationID = GlobalFunctions.LoginLocationID;
            _AccountLedger.LoginUserID = GlobalFunctions.LoginUserID;
            _AccountLedger.LedgerCode = dtExAccountLedger.Columns.Contains("LedgerCode") ? drow["LedgerCode"].ToString() : "";
            _AccountLedger.LedgerName = dtExAccountLedger.Columns.Contains("LedgerName") ? drow["LedgerName"].ToString() : "";
            _AccountLedger.LedgerName2 = dtExAccountLedger.Columns.Contains("Description") ? drow["Description"].ToString() : "";
            _AccountLedger.FK_AccountGroupID = _accountgroup.id;
            _AccountLedger.Status = 1;
            _AccountLedger.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
            _AccountLedger.ExRate = 1;
            db.AccountLedgers.AddObject(_AccountLedger);
            db.SaveChanges();

            return true;
        }
        #endregion

        #region Private Methods
        private void UpdateProgressbar(double i, double dcCount)
        {
            lblPercentage.Text = Math.Round((i / dcCount) * 100.00, 0).ToString() + "%";
            pbar.Value = (i).ToInt32();
            Application.DoEvents();
        }
        private static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath + @"\\OEMData.dll";
            if (!File.Exists(sFileName))
            {
                atMessageBox.Show(MessageKeys.MsgSensitiveFileMissing);
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(OEM));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            OEM _oem;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _oem = (OEM)serializer.Deserialize(fs);
                fs.Close();
            }
            return _oem;
        }
        static void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {

        }

        static void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {

        }
        private string getSelectedExcelFields()
        {
            string sExcelFields = "";
            foreach (DataRow drow in dtMappings.Rows)
            {
                if (drow["Source"].ToString().Trim() != "")
                {
                    sExcelFields +="[" + drow["Source"].ToString() + "] as " + drow["Destination"].ToString() + ",";
                }
            }
            if (sExcelFields.Length > 0) { sExcelFields= sExcelFields.Remove(sExcelFields.Length - 1, 1); }
            return sExcelFields;
        }
        private void ShowExcelTables()
        {
            if (txtSource.Text == "") 
            {
                errPvdr.SetError(txtSource, "Excel Source Must be Selected!");
                return;
            }
            dtExcelTbls = new DataTable();
            string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
            using (OleDbConnection conEx = new OleDbConnection(sConstr))
            {
                conEx.Open();
                try
                {
                    DataTable dt = new DataTable();
                    dt = conEx.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    DataColumn dcTableName = new DataColumn("TableName");
                    DataColumn dcSelect = new DataColumn("Select");
                    dtExcelTbls.Columns.Add(dcTableName);
                    dtExcelTbls.Columns.Add(dcSelect);
                    dtExcelTbls.Rows.Clear();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow drow = dtExcelTbls.NewRow();
                        drow["TableName"] = dt.Rows[i]["TABLE_NAME"].ToString();
                        drow["Select"] = "";
                        dtExcelTbls.Rows.Add(drow);
                    }
                    lstTables.DataSource = dtExcelTbls;
                    lstTables.DisplayMember = "TableName";
                    lstTables.ValueMember = "TableName";
                    

                }
                catch (Exception ex)
                {
                    ExceptionManager.Process(ex);
                }
                finally
                {
                    conEx.Close();
                }
                
            }
        }
        private string getSelectedSheet()
        {
            try
            {
                DataRowView drow = (DataRowView)lstTables.SelectedItems[0];
                if (drow == null)
                {
                    throw new Exception(MessageKeys.MsgTableMustBeSelected);
                }
                else
                {
                    return drow["TableName"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fnLoadExcelFields()
        {
            try
            {
                selectedSheet = getSelectedSheet();
                if (selectedSheet == "") { return; }
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + txtSource.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    try
                    {
                        List<DataRow> dtExcelColumnsList = conEx.GetSchema("Columns").AsEnumerable().Where(x => x["TABLE_NAME"].ToString() == selectedSheet).ToList();
                        dtExcelColumns = new DataTable();
                        DataColumn dcName = new DataColumn("ColumnName");
                        dtExcelColumns.Columns.Add(dcName);
                        foreach (DataRow drow in dtExcelColumnsList)
                        {
                            DataRow NewRow = dtExcelColumns.NewRow();
                            NewRow["ColumnName"] = drow["COLUMN_NAME"].ToString();
                            dtExcelColumns.Rows.Add(NewRow);
                        }
                        colSource.DataSource = dtExcelColumns;
                        colSource.DisplayMember = "ColumnName";
                        colSource.ValueMember = "ColumnName";                  
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conEx.Close();
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void DeleteAllSupplier()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllSuppliiers, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    try
                    {
                        List<int?> SuppliersID = db.Suppliers.Select(x => x.FK_Account).ToList();
                        List<int?> VoucherHDRID = db.Suppliers.Where(x=>x.FK_VoucherHDRID != null).Select(x => x.FK_VoucherHDRID).ToList();
                        foreach (VoucherDTL vdtl in db.VoucherDTLs.Where(x => VoucherHDRID.Contains(x.FK_VoucherHDRID)).ToList())
                        {
                            db.VoucherDTLs.DeleteObject(vdtl);
                        }
                        foreach (VoucherHDR hdr in db.VoucherHDRs.Where(x => VoucherHDRID.Contains(x.id)).ToList())
                        {
                            db.VoucherHDRs.DeleteObject(hdr);
                        }
                        foreach (AccountLedger accountledger in db.AccountLedgers.Where(x => SuppliersID.Contains(x.id)).ToList())
                        {
                            db.AccountLedgers.DeleteObject(accountledger);
                        }
                        foreach (SupplierDTL supdtl in db.SupplierDTLs)
                        {
                            db.SupplierDTLs.DeleteObject(supdtl);
                        }
                        foreach (Supplier sup in db.Suppliers)
                        {
                            db.Suppliers.DeleteObject(sup);
                        }
                        
                        db.SaveChanges(); 
                    }
                    catch (Exception ex)
                    {
                        
                        throw ex;
                    }
                }
                atMessageBox.Show(MessageKeys.MsgAllSuppliersDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllEmployees()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    List<int?> EmployeesID = db.Employees.Select(x => x.FK_Account).ToList();
                    foreach (AccountLedger accountledger in db.AccountLedgers.Where(x => EmployeesID.Contains(x.id)).ToList())
                    {
                        db.AccountLedgers.DeleteObject(accountledger);
                    }
                    foreach (EmployeeDTL Employeedtl in db.EmployeeDTLs)
                    {
                        db.EmployeeDTLs.DeleteObject(Employeedtl);
                    }
                    foreach (Employee employee in db.Employees)
                    {
                        db.Employees.DeleteObject(employee);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgEmployeesDeletedSuccessfully);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllAgents()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    List<int> AgentsID = db.Agents.Select(x => x.FK_Account).ToList();
                    foreach (AccountLedger accountledger in db.AccountLedgers.Where(x => AgentsID.Contains(x.id)).ToList())
                    {
                        db.AccountLedgers.DeleteObject(accountledger);
                    }
                    foreach (AgentDTL agentdtl in db.AgentDTLs)
                    {
                        db.AgentDTLs.DeleteObject(agentdtl);
                    }
                    foreach (Agent agent in db.Agents)
                    {
                        db.Agents.DeleteObject(agent);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllAgentDeletedSuccessfully);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllParty()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllParties, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    List<int?> PartysID = db.Parties.Select(x => x.FK_Account).ToList();
                    List<int?> VoucherHDRID = db.Parties.Where(x => x.FK_VoucherHDRID != null).Select(x => x.FK_VoucherHDRID).ToList();
                    foreach (VoucherDTL vdtl in db.VoucherDTLs.Where(x => VoucherHDRID.Contains(x.FK_VoucherHDRID)).ToList())
                    {
                        db.VoucherDTLs.DeleteObject(vdtl);
                    }
                    foreach (VoucherHDR hdr in db.VoucherHDRs.Where(x => VoucherHDRID.Contains(x.id)).ToList())
                    {
                        db.VoucherHDRs.DeleteObject(hdr);
                    }
                    foreach (AccountLedger accountledger in db.AccountLedgers.Where(x => PartysID.Contains(x.id)).ToList())
                    {
                        db.AccountLedgers.DeleteObject(accountledger);
                    }
                    foreach (PartyDTL ptydtl in db.PartyDTLs)
                    {
                        db.PartyDTLs.DeleteObject(ptydtl);
                    }
                    foreach (Party pty in db.Parties)
                    {
                        db.Parties.DeleteObject(pty);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllPartiesDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllProducts()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllProducts, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductRates prate in db.ProductRates)
                    {
                        db.ProductRates.DeleteObject(prate);
                    }
                    foreach (ProductVRL pvrl in db.ProductVRLs)
                    {
                        db.ProductVRLs.DeleteObject(pvrl);
                    }
                    foreach (ProductUnit pu in db.ProductUnits)
                    {
                        db.ProductUnits.DeleteObject(pu);
                    }
                    foreach (ProductSlab ps in db.ProductSlabs)
                    {
                        db.ProductSlabs.DeleteObject(ps);
                    }
                    foreach (Product p in db.Products)
                    {
                        db.Products.DeleteObject(p);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductsDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllProductGroups()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllProductGroups, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductGroup productGroup in db.ProductGroups.Where(x => x.id != 1).ToList())
                    {
                        db.ProductGroups.DeleteObject(productGroup);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductGroupsDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllProductBatches()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllProductBatches, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductBatch productBatch in db.ProductBatches.Where(x => x.id != 1).ToList())
                    {
                        List<ProductRates> _productRates = db.ProductRates.Where(x => x.FK_BatchID == productBatch.id).ToList();
                        foreach (ProductRates prate in _productRates)
                        {
                            db.ProductRates.DeleteObject(prate);
                        }
                        db.ProductBatches.DeleteObject(productBatch);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductBatchesDeleted);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllProductSlabs()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductSlab productSlab in db.ProductSlabs.ToList())
                    {
                        db.ProductSlabs.DeleteObject(productSlab);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductSlabsDeletedSucessfully);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllAccountGroups()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (AccountGroup accountgroup in db.AccountGroups.Where(x=>x.BuiltIn == null && x.ContextID == null).ToList())
                    {
                        db.AccountGroups.DeleteObject(accountgroup);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllAccountGroupsDeletedSucessfully);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllAccountLedgers()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (AccountLedger accountledger in db.AccountLedgers.Where(x => x.BuiltIn == null && x.ContextID == null).ToList())
                    {
                        db.AccountLedgers.DeleteObject(accountledger);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllAccountLedgersDeletedSucessfully);
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion

        #region Control Events
        private void lnkUpdateArabic_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (atMessageBox.Show("Are you sure", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            using (atACCContextEntities db = atContext.CreateContext())
            {
                double i = 0;
                double dcCount = db.Products.Count();
                pbar.Minimum = 0;
                pbar.Maximum = dcCount.ToInt32();
                SqlHelper sqlHelper = new SqlHelper();
                string sql;
                foreach (Product p in db.Products)
                {
                    if((p.Description ?? "") != "")
                    {
                        sql = "Update TB_ADM_Product set Description = N'" + ToArabic(p.Description) + "' where id = " + p.id;
                        sqlHelper.ExecuteNonQuery(sql);
                    }
                    i++;
                    if (i % 100 == 0 || i == dcCount)
                    {
                        UpdateProgressbar(i, dcCount);
                    }
                }                
                MessageBox.Show(MessageKeys.MsgUpdated, this.Text);
            }
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {  
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "(*.xlsx)Excel File|*.xlsx";
            if (opn.ShowDialog() == DialogResult.OK)
            { 
                txtSource.Text = opn.FileName;
                ShowExcelTables();
            }
        }
        private void btnGetFields_Click(object sender, EventArgs e)
        {
            try
            {
                fnLoadExcelFields();
                if (radParty.Checked)
                {
                    LoadPartyFields();
                }
                else if (radSupplier.Checked)
                {
                    LoadSupplierFields();
                }
                else if (radProduct.Checked)
                {
                    LoadProductFields();
                }
                else if (radProductGroup.Checked)
                {
                    LoadProductGroupFields();
                }
                else if (radOpeningStock.Checked)
                {
                    LoadOpeningStockFields();
                }
                else if (radProductBatch.Checked)
                {
                    LoadProductBatchFields();
                }
                else if (radProductSlab.Checked)
                {
                    LoadProductSlabFields();
                }
                else if (radBillWiseOpening.Checked)
                {
                    LoadBillWiseOpeningFields();
                }
                else if (radAccountGroup.Checked)
                {
                    LoadAccountGroupFields();
                }
                else if (radAccountLedger.Checked)
                {
                    LoadAccountLedgerFields();
                }
                else if (radAgent.Checked)
                {
                    LoadAgentFields();
                }
                else if (radOpeningBalance.Checked)
                {
                    LoadOpeningBalanceFields();
                }
                else if (radEmployee.Checked)
                {
                    LoadEmployeeFields();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void btnSupplier_Click(object sender, EventArgs e)
        {
            DeleteAllSupplier();
        }
        private void btnParty_Click(object sender, EventArgs e)
        {
            DeleteAllParty();
        }
        private void btnDeleteAllProductGroup_Click(object sender, EventArgs e)
        {
            DeleteAllProductGroups();
        }
        private void btnDeleteAllProduct_Click(object sender, EventArgs e)
        {
            DeleteAllProducts();
        }
        private void btnDeleteAllProductBatch_Click(object sender, EventArgs e)
        {
            DeleteAllProductBatches();
        }
        private void atButton1_Click(object sender, EventArgs e)
        {
            DeleteAllProductSlabs();
        }
        private void btnAccountGroup_Click(object sender, EventArgs e)
        {
            DeleteAllAccountGroups();
        }
        private void btnAccountLedger_Click(object sender, EventArgs e)
        {
            DeleteAllAccountLedgers();
        }
        private void btnAgent_Click(object sender, EventArgs e)
        {
            DeleteAllAgents();
        }
        private void btnDeleteBillWise_Click(object sender, EventArgs e)
        {
            DeleteAllBillWiseOpening();
        }
        private void btnEmployee_Click(object sender, EventArgs e)
        {
            DeleteAllEmployees();
        }
        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btClose_MouseEnter(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.White;
        }
        private void btClose_MouseLeave(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.DarkGray;
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
            pnlDelete.Visible = false;
        }
        private void lblDeleteImportedDate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlDelete.Visible = true;
        }

        #endregion

        private void btnLinkName_Click(object sender, EventArgs e)
        {
            DataTable dtDest = bindMapp.DataSource as DataTable;
            DataTable dtSource = colSource.DataSource as DataTable;
            foreach (DataRow dr in dtDest.Rows)
            {
                DataRow src = dtSource.AsEnumerable().Where(x => x["ColumnName"].ToString().ToUpper() == dr["Destination"].ToString().ToUpper()).ToList().FirstOrDefault();
                if (src != null)
                    dr["Source"] = src["ColumnName"];
            }
            dtDest.AcceptChanges();
            dgMapp.Refresh();
        }

        private void radOpeningBalance_CheckedChanged(object sender, EventArgs e)
        {
            lblLedgerTypes.Visible = radOpeningBalance.Checked;
        }
    }
}
