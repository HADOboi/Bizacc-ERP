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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACC.CRM.Masters;
using System.Reflection;
using System.Data.OleDb;
using System.IO;
using System.Xml.Serialization;

namespace atACC.CRM.Tasks
{
    public partial class frmImport : FormBase2
    {
        #region Private Variable
        DataTable dtMappings;
        DataTable dtExcelTbls;
        DataTable dtExcelColumns;
        string selectedSheet;
        DataTable dtExParty;
        DataTable dtExOpeningWarranty;
        DataTable dtExProductGroup;
        DataTable dtExProduct;
        OpeningWarrantyHDR entOpeningWarrantyHdr;
        List<OpeningWarrantyDTL> entOpeningWarrantyDTLs;
        ANIHelper3 anihelper;
        atACCContextEntities3 dbCRM;
        ENMVMTTransactionType transType;
        VoucherHDR entVoucherHdr;
        int PartyUnder;
        int SupplierUnder;
        #endregion

        #region Constructor
        public frmImport()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Methods
        private string getSelectedExcelFields()
        {
            string sExcelFields = "";
            foreach (DataRow drow in dtMappings.Rows)
            {
                if (drow["Source"].ToString().Trim() != "")
                {
                    sExcelFields += "[" + drow["Source"].ToString() + "] as " + drow["Destination"].ToString() + ",";
                }
            }
            if (sExcelFields.Length > 0) { sExcelFields = sExcelFields.Remove(sExcelFields.Length - 1, 1); }
            return sExcelFields;
        }
        private void ShowExcelTables()
        {
            if (lblSourceLocation.Text == "") 
            {
                errProvider.SetError(lblSourceLocation, "Excel Source Must be Selected!");
                return;
            }
            dtExcelTbls = new DataTable();
            string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + lblSourceLocation.Text + ";Extended Properties=Excel 12.0;";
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
                    atMessageBox.Show(ex.Message);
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
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + lblSourceLocation.Text + ";Extended Properties=Excel 12.0;";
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
        #endregion

        #region Load Fields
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
            drow = dtMappings.NewRow(); drow["Destination"] = "CompanyName"; dtMappings.Rows.Add(drow);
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
            drow = dtMappings.NewRow(); drow["Destination"] = "SocialMediaNumber"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Email"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "Website"; dtMappings.Rows.Add(drow);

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

            drow = dtMappings.NewRow(); drow["Destination"] = "DealMode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "DealSource"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "IndustryType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "CutsomerType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "RegisteredDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "IDType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "IDNumber"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson1Phone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson2Phone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson3Phone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson4Phone"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson5"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ContactPerson5Phone"; dtMappings.Rows.Add(drow);

            drow = dtMappings.NewRow(); drow["Destination"] = "BankName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountName"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AccountNumber"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SWIFTCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField3"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "UserField4"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "AgentCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SalesType"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PartyGroup"; dtMappings.Rows.Add(drow);

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        private void LoadOpeningWarrantyFields()
        {
            dtMappings = new DataTable();
            DataColumn dcDestination = new DataColumn("Destination");
            DataColumn dcSource = new DataColumn("Source");
            dtMappings.Columns.Add(dcDestination);
            dtMappings.Columns.Add(dcSource);
            DataRow drow;

            drow = dtMappings.NewRow(); drow["Destination"] = "SlNo"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "PartyCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductOrService"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ProductOrServiceCode"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "ItemNote"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SerialNo1"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "SerialNo2"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "StartDate"; dtMappings.Rows.Add(drow);
            drow = dtMappings.NewRow(); drow["Destination"] = "EndDate"; dtMappings.Rows.Add(drow);

            bindMapp.DataSource = dtMappings;
            dgMapp.DataSource = bindMapp;
        }
        #endregion

        #region Party Methods
        public bool ValidatePartyMapping()
        {
            DataRow Code = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Code").SingleOrDefault();
            DataRow Name = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "Name").SingleOrDefault();
            DataRow OpeningBalance = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "OpeningBalance").SingleOrDefault();
            DataRow BalanceType = dtMappings.AsEnumerable().Where(x => x["Destination"].ToString() == "BalanceType").SingleOrDefault();
            if (Code != null && Code["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgPartyCode + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (Name != null && Name["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgPartyName + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            if (OpeningBalance["Source"].ToString2() != "" && BalanceType != null && BalanceType["Source"].ToString() == "")
            {
                atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgOpeningBalance + " " + MessageKeys.MsgType + "). " + MessageKeys.MsgPleaseVerify);
                return false;
            }
            return true;
        }
        private string GetSeqNoParty()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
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
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + lblSourceLocation.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select distinct " + selectedExcelFields + " from [" + selectedSheet + "]";
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExParty);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtExParty.Rows.Count;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtExParty.Rows)
                    {
                        fnCreateParty(drow);
                        Application.DoEvents();
                        dblPercentage = (i / dcCount) * 100.00;
                        //pbar.Value = dblPercentage.ToInt32();
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }
                }
                atMessageBox.Show(MessageKeys.MsgPartiesImported);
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
            using (atACCContextEntities3 dbCRM = atContext3.CreateContext())
            {
                if (dbCRM.Parties.Where(x => x.Code == party.Code).Any())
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
                dbCRM= atContext3.CreateContext();
                string sGroup = drow["GroupUnder"].ToString();
                AccountGroup _accountgroup = dbCRM.AccountGroups.Where(x => x.GroupName == sGroup).FirstOrDefault();
                if (_accountgroup != null)
                {
                    PartyUnder = _accountgroup.id.ToInt32();
                }
                else
                {
                    PartyUnder = (int)ENAccountGroups.Debtors;
                }

                Party party = new Party();
                PartyDTL partyDtl = new PartyDTL();
                CRMPartyDTL cpdtl = new CRMPartyDTL();

                #region Basic Details
                party.ContextID = (int)EnContextID.CRM_frmImport;
                party.LocationID = GlobalFunctions.LoginLocationID;
                party.LoginUserID = GlobalFunctions.LoginUserID;
                partyDtl.LocationID = GlobalFunctions.LoginLocationID;
                partyDtl.LoginUserID = GlobalFunctions.LoginUserID;

                party.Code = dtExParty.Columns.Contains("Code") ? drow["Code"].ToString() : "";
                party.Name = dtExParty.Columns.Contains("Name") ? drow["Name"].ToString() : "";
                party.FK_AccountGroupID = PartyUnder;
                party.PartyName2 = dtExParty.Columns.Contains("AccountDescription") ? drow["AccountDescription"].ToString() : "";
                party.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                party.ExRate = 1;
                party.Status = 1;
                AccountLedger accountledger = anihelper.CreateAccount(ref dbCRM, (int)EnContextID.ADM_ImportView, party.Code, party.Name, PartyUnder, GlobalFunctions.CompanyCurrencyID, 1, party.PartyName2);
                party.FK_Account = accountledger.id;
                #endregion

                if (!ValidateParty(party, partyDtl)) { return false; }

                #region Contact Details
                cpdtl.CompanyName = dtExParty.Columns.Contains("CompanyName") ? drow["CompanyName"].ToString() : "";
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
                cpdtl.SocialMediaNumber = dtExParty.Columns.Contains("SocialMediaNumber") ? drow["SocialMediaNumber"].ToString() : "";
                partyDtl.Email = dtExParty.Columns.Contains("Email") ? drow["Email"].ToString() : "";
                cpdtl.WebsiteLink = dtExParty.Columns.Contains("Website") ? drow["Website"].ToString() : "";
                #endregion

                #region Shipping Details
                partyDtl.ShippingContactPerson = dtExParty.Columns.Contains("ShippingContactPerson") ? drow["ShippingContactPerson"].ToString() : "";
                partyDtl.ShippingAddress1 = dtExParty.Columns.Contains("ShippingAddress1") ? drow["ShippingAddress1"].ToString() : "";
                partyDtl.ShippingAddress2 = dtExParty.Columns.Contains("ShippingAddress2") ? drow["ShippingAddress2"].ToString() : "";
                partyDtl.ShippingAddress3 = dtExParty.Columns.Contains("ShippingAddress3") ? drow["ShippingAddress3"].ToString() : "";
                partyDtl.ShippingPhoneNumber = dtExParty.Columns.Contains("ShippingPhoneNumber") ? drow["ShippingPhoneNumber"].ToString() : "";
                partyDtl.ShippingCountry = dtExParty.Columns.Contains("ShippingCountry") ? drow["ShippingCountry"].ToString() : "";
                partyDtl.ShippingRemarks = dtExParty.Columns.Contains("ShippingRemarks") ? drow["ShippingRemarks"].ToString() : "";
                #endregion

                #region Transaction Details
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
                    MultiRate mulrate = dbCRM.MultiRates.Where(x => x.RateName == _Multirate).SingleOrDefault();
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
                    Employee salesman = dbCRM.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan && x.Code == _Salesman).SingleOrDefault();
                    if (salesman != null) { partyDtl.FK_EmployeeSalesRep = salesman.id; }
                }
                partyDtl.Tax1No = dtExParty.Columns.Contains("Tax1Number") ? drow["Tax1Number"].ToString() : "";
                partyDtl.Tax2No = dtExParty.Columns.Contains("Tax2Number") ? drow["Tax2Number"].ToString() : "";
                partyDtl.Tax3No = dtExParty.Columns.Contains("Tax3Number") ? drow["Tax3Number"].ToString() : "";
                string _StateCode = dtExParty.Columns.Contains("StateCode") ? drow["StateCode"].ToString() : "";
                if (_StateCode != "")
                {
                    MasterValue statecode = dbCRM.MasterValues.Where(x => x.Name == _StateCode).SingleOrDefault();
                    if (statecode != null) { partyDtl.FK_StateCode = statecode.id; }
                    else { partyDtl.FK_StateCode = null; }
                }
                #endregion

                #region Deal Details
                string _DealMode = dtExParty.Columns.Contains("DealMode") ? drow["DealMode"].ToString() : "";
                if (_DealMode != "")
                {
                    CRMMasterValue entDealMode = dbCRM.CRMMasterValues.Where(x => x.Name == _DealMode && x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode).SingleOrDefault();
                    if (entDealMode != null) { cpdtl.FK_LeadMode = entDealMode.id; }
                    else { cpdtl.FK_LeadMode = null; }
                }
                else { cpdtl.FK_LeadMode = null; }
                string _DealSource = dtExParty.Columns.Contains("DealSource") ? drow["DealSource"].ToString() : "";
                if (_DealSource != "")
                {
                    CRMMasterValue entDealSource = dbCRM.CRMMasterValues.Where(x => x.Name == _DealSource && x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource).SingleOrDefault();
                    if (entDealSource != null) { cpdtl.FK_LeadSource = entDealSource.id; }
                    else { cpdtl.FK_LeadMode = null; }
                }
                else { cpdtl.FK_LeadMode = null; }
                string _IndustryType = dtExParty.Columns.Contains("IndustryType") ? drow["IndustryType"].ToString() : "";
                if (_IndustryType != "")
                {
                    CRMMasterValue entIndustryType = dbCRM.CRMMasterValues.Where(x => x.Name == _IndustryType && x.FK_MasterTypeID == (int)ENCRMMasterType.IndustryType).SingleOrDefault();
                    if (entIndustryType != null) { cpdtl.FK_IndustryType = entIndustryType.id; }
                    else { cpdtl.FK_IndustryType = (int)atACC.CRM.ORM.ENMVIndustryType.None; }
                }
                else { cpdtl.FK_IndustryType = (int)atACC.CRM.ORM.ENMVIndustryType.None; }
                string _CutsomerType = dtExParty.Columns.Contains("CutsomerType") ? drow["CutsomerType"].ToString() : "";
                if (_CutsomerType != "")
                {
                    CRMMasterValue entCutsomerType = dbCRM.CRMMasterValues.Where(x => x.Name == _CutsomerType && x.FK_MasterTypeID == (int)ENCRMMasterType.CustomerType).SingleOrDefault();
                    if (entCutsomerType != null) { cpdtl.FK_CustomerType = entCutsomerType.id; }
                    else { cpdtl.FK_CustomerType = (int)atACC.CRM.ORM.ENMVCustomerType.None; }
                }
                else { cpdtl.FK_CustomerType = (int)atACC.CRM.ORM.ENMVCustomerType.None; }
                cpdtl.RegisteredDate = dtExParty.Columns.Contains("RegisteredDate") ? drow["RegisteredDate"].ToString().toDateTime() : DateTime.Now;
                string _IDType = dtExParty.Columns.Contains("IDType") ? drow["IDType"].ToString() : "";
                if (_IDType != "")
                {
                    MasterValue IDType = dbCRM.MasterValues.Where(x => x.Name == _IDType).SingleOrDefault();
                    if (IDType != null) { cpdtl.IDType = IDType.id; }
                    else { cpdtl.IDType = null; }
                }
                else { cpdtl.IDType = null; }
                cpdtl.IDNumber = dtExParty.Columns.Contains("IDNumber") ? drow["IDNumber"].ToString(): "";
                #endregion

                #region Contact Person Details
                cpdtl.ContactPerson1 = dtExParty.Columns.Contains("ContactPerson1") ? drow["ContactPerson1"].ToString() : "";
                cpdtl.ContactPerson1Phone = dtExParty.Columns.Contains("ContactPerson1Phone") ? drow["ContactPerson1Phone"].ToString() : "";
                cpdtl.ContactPerson2 = dtExParty.Columns.Contains("ContactPerson2") ? drow["ContactPerson2"].ToString() : "";
                cpdtl.ContactPerson2Phone = dtExParty.Columns.Contains("ContactPerson2Phone") ? drow["ContactPerson2Phone"].ToString() : "";
                cpdtl.ContactPerson3 = dtExParty.Columns.Contains("ContactPerson3") ? drow["ContactPerson3"].ToString() : "";
                cpdtl.ContactPerson3Phone = dtExParty.Columns.Contains("ContactPerson3Phone") ? drow["ContactPerson3Phone"].ToString() : "";
                cpdtl.ContactPerson4 = dtExParty.Columns.Contains("ContactPerson4") ? drow["ContactPerson4"].ToString() : "";
                cpdtl.ContactPerson4Phone = dtExParty.Columns.Contains("ContactPerson4Phone") ? drow["ContactPerson4Phone"].ToString() : "";
                cpdtl.ContactPerson5 = dtExParty.Columns.Contains("ContactPerson5") ? drow["ContactPerson5"].ToString() : "";
                cpdtl.ContactPerson5Phone = dtExParty.Columns.Contains("ContactPerson5Phone") ? drow["ContactPerson5Phone"].ToString() : "";
                #endregion

                #region Other Details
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
                    Agent agentCode = dbCRM.Agents.Where(x => x.Code == _AgentCode).SingleOrDefault();
                    if (agentCode != null) { partyDtl.FK_AgentID = agentCode.id; }
                    else { partyDtl.FK_AgentID = null; }
                }
                string _SalesType = dtExParty.Columns.Contains("SalesType") ? drow["SalesType"].ToString() : "";
                if (_SalesType != "")
                {
                    MasterValue salestype = dbCRM.MasterValues.Where(x => x.Name == _SalesType && x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType).SingleOrDefault();
                    if (salestype != null) { partyDtl.FK_SalesType = salestype.id; }
                    else { partyDtl.FK_SalesType = null; }
                }
                partyDtl.PartyGroup = dtExParty.Columns.Contains("PartyGroup") ? drow["PartyGroup"].ToString() : "";
                
                if (partyDtl.OpeningBalance != 0)
                {
                    PostPartyVoucher(ref dbCRM, party, partyDtl);
                }
                #endregion

                partyDtl.FK_PartyID = party.id;
                cpdtl.FK_PartyID = party.id;

                dbCRM.Parties.AddObject(party);
                dbCRM.CRMPartyDTLs.AddObject(cpdtl);
                dbCRM.PartyDTLs.AddObject(partyDtl);
                dbCRM.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                throw;
            }
        }
        #region AccountPosting
        private void PostPartyVoucher(ref atACCContextEntities3 dbCRM, Party party, PartyDTL partydtl)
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
                anihelper.AddVoucherDtl(entVoucherDtls, 0, party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + party.Name, 1, partydtl.OpeningBalance.ToDecimal(), partydtl.OpeningBalance.ToDecimal(), "", "");
            }
            else
            {
                // Credit Party Opening Balance
                anihelper.AddVoucherDtl(entVoucherDtls, 0, party.FK_Account.toInt32(), MessageKeys.MsgOpeningBalanceOf + " " + party.Name, 1, partydtl.OpeningBalance.ToDecimal() * (-1), partydtl.OpeningBalance.ToDecimal() * (-1), "", "");
            }
            anihelper.PostVoucher(true, entVoucherHdr, entVoucherDtls, ref dbCRM, true, null);
            party.FK_VoucherHDRID = entVoucherHdr.id;
        }
        #endregion
        #endregion

        #region Opening Warranty
        private string GetSeqNoOpeningWarranty()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMOpeningWarranty, 0, 0, "");
        }
        private void fnCreateOpeningWarranty()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string selectedExcelFields;
                selectedExcelFields = getSelectedExcelFields();
                if (selectedExcelFields == "") { throw new Exception(MessageKeys.MsgMappingFieldMustBeSelected); } 
                dtExOpeningWarranty = new DataTable();
                string sConstr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + lblSourceLocation.Text + ";Extended Properties=Excel 12.0;";
                using (OleDbConnection conEx = new OleDbConnection(sConstr))
                {
                    conEx.Open();
                    string sql = " select  " + selectedExcelFields + " from [" + selectedSheet + "]";// Distinct removed for metro
                    OleDbDataAdapter dadEx = new OleDbDataAdapter(sql, conEx);
                    dadEx.Fill(dtExOpeningWarranty);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtExOpeningWarranty.Rows.Count;
                    pbar.Maximum = dcCount.ToInt32();
                    int iAccID;
                    if (!dtExOpeningWarranty.Columns.Contains("PartyCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgPartyCode + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningWarranty.Columns.Contains("ProductOrService"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + "Product or Service" + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningWarranty.Columns.Contains("ProductOrServiceCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + "ProductOrServiceCode" + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningWarranty.Columns.Contains("StartDate"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgStartDate + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    if (!dtExOpeningWarranty.Columns.Contains("EndDate"))
                    {
                        atMessageBox.Show(MessageKeys.MsgMandatoryFieldsAreNotMapped + "(" + MessageKeys.MsgEndDate + "). " + MessageKeys.MsgPleaseVerify);
                        return;
                    }
                    atACCContextEntities3 dbCRM = atContext3.CreateContext();
                    string sVocherNo = GetSeqNoOpeningWarranty();
                    entOpeningWarrantyHdr = new OpeningWarrantyHDR();
                    entOpeningWarrantyHdr.ContextID = (int)EnContextID.CRM_frmImport;
                    entOpeningWarrantyHdr.LocationID = GlobalFunctions.LoginLocationID;
                    entOpeningWarrantyHdr.LoginUserID = GlobalFunctions.LoginUserID;
                    entOpeningWarrantyHdr.VoucherNo = sVocherNo;
                    entOpeningWarrantyHdr.VoucherDate = DateTime.Now;
                    entOpeningWarrantyHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entOpeningWarrantyHdr.Cancelled = false;
                    dbCRM.OpeningWarrantyHDRs.AddObject(entOpeningWarrantyHdr);

                    entOpeningWarrantyDTLs = new List<OpeningWarrantyDTL>();
                    foreach (DataRow drow in dtExOpeningWarranty.Rows)
                    {
                        if (drow["PartyCode"].ToString() == "") { continue; }
                        if (drow["ProductOrService"].ToString() == "") { continue; }
                        if (drow["ProductOrServiceCode"].ToString() == "") { continue; }
                        if (drow["EndDate"].ToString() == "") { continue; }

                        string PartyCode = drow["PartyCode"].ToString();
                        Party entParty = dbCRM.Parties.Where(x => x.Code == PartyCode).SingleOrDefault();
                        if (entParty != null)
                            iAccID = entParty.FK_Account.ToInt32();
                        else
                            iAccID = 0;
                        if (iAccID == 0) { continue; }
                        
                        if (iAccID != 0)
                        {
                            OpeningWarrantyDTL entOpeningWarrantyDTL = new OpeningWarrantyDTL();
                            entOpeningWarrantyDTL.FK_OpeningWarrantyHDRID = entOpeningWarrantyHdr.id;
                            entOpeningWarrantyDTL.SlNo = dtExOpeningWarranty.Columns.Contains("SlNo") ? drow["SlNo"].ToString().ToInt32() : 0;
                            entOpeningWarrantyDTL.FK_AccountID = iAccID;
                            if (drow["ProductOrService"].ToString() == "Product")
                            {
                                entOpeningWarrantyDTL.ProductOrService = 1;
                            }
                            if (drow["ProductOrService"].ToString() == "Service")
                            {
                                entOpeningWarrantyDTL.ProductOrService = 2;
                            }
                            string entProductOrServiceCode = drow["ProductOrServiceCode"].ToString();
                            if (entOpeningWarrantyDTL.ProductOrService == 1)
                            {
                                Product entProduct = dbCRM.Products.Where(x => x.Code == entProductOrServiceCode).SingleOrDefault();
                                if (entProduct != null)
                                {
                                    entOpeningWarrantyDTL.FK_ProductID = entProduct.id;
                                    entOpeningWarrantyDTL.FK_serviceID = null;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            if (entOpeningWarrantyDTL.ProductOrService == 2)
                            {
                                Service entService = dbCRM.Services.Where(x => x.ServiceCode == entProductOrServiceCode).SingleOrDefault();
                                if (entService != null)
                                {
                                    entOpeningWarrantyDTL.FK_ProductID = null;
                                    entOpeningWarrantyDTL.FK_serviceID = entService.id;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            entOpeningWarrantyDTL.ItemNote = dtExOpeningWarranty.Columns.Contains("ItemNote") ? drow["ItemNote"].ToString() : "";
                            entOpeningWarrantyDTL.SerialNo1 = dtExOpeningWarranty.Columns.Contains("SerialNo1") ? drow["SerialNo1"].ToString() : "";
                            entOpeningWarrantyDTL.SerialNo2 = dtExOpeningWarranty.Columns.Contains("SerialNo2") ? drow["SerialNo2"].ToString() : "";
                            entOpeningWarrantyDTL.StartDate = dtExOpeningWarranty.Columns.Contains("StartDate") ? drow["StartDate"].ToString().toDateTime() : DateTime.Now;
                            entOpeningWarrantyDTL.EndDate = dtExOpeningWarranty.Columns.Contains("EndDate") ? drow["EndDate"].ToString().toDateTime() : DateTime.Now;
                            entOpeningWarrantyDTLs.Add(entOpeningWarrantyDTL);
                            dbCRM.OpeningWarrantyDTLs.AddObject(entOpeningWarrantyDTL);
                        }
                        Application.DoEvents();
                        dblPercentage = (i / dcCount) * 100.00;
                        pbar.Value = dblPercentage.ToInt32();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }
                    dbCRM.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgOpeningWarrantyImported);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                throw ex;
            }
        }
        #endregion

        #region Form Events
        private void frmImport_Load(object sender, EventArgs e)
        {
            anihelper = new ANIHelper3();
            dbCRM = atContext3.CreateContext();
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "(*.xlsx)Excel File|*.xlsx";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                lblSourceLocation.Text = opn.FileName; 
                ShowExcelTables();
            }
        }
        private void btnGetFields_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblSourceLocation.Text == string.Empty || lblSourceLocation.Text == "--")
                {
                    atMessageBox.Show(MessageKeys.MsgSource + " " + MessageKeys.MsgMustbeSelected);
                    return;
                }
                fnLoadExcelFields();
                if (radParty.Checked)
                {
                    LoadPartyFields();
                }
                if (radOpeningWarranty.Checked)
                {
                    LoadOpeningWarrantyFields();
                }
            }
            catch (Exception ex)
            {
               atMessageBox.Show(ex.Message + " " + ex.InnerException);
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            pbar.Visible = lblNotification.Visible = true;
            if (radParty.Checked)
            {
                fnCreateParties();
            }
            if (radOpeningWarranty.Checked)
            {
                fnCreateOpeningWarranty();
            }
            pbar.Visible = lblNotification.Visible = false;
        }
        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        private void lblDeleteImportedDate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllParties, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities3 dbCRM = atContext3.CreateContext())
                {
                    List<int?> PartysID = dbCRM.Parties.Select(x => x.FK_Account).ToList();
                    List<int?> VoucherHDRID = dbCRM.Parties.Where(x => x.FK_VoucherHDRID != null).Select(x => x.FK_VoucherHDRID).ToList();
                    foreach (VoucherDTL vdtl in dbCRM.VoucherDTLs.Where(x => VoucherHDRID.Contains(x.FK_VoucherHDRID)).ToList())
                    {
                        dbCRM.VoucherDTLs.DeleteObject(vdtl);
                    }
                    foreach (VoucherHDR hdr in dbCRM.VoucherHDRs.Where(x => VoucherHDRID.Contains(x.id)).ToList())
                    {
                        dbCRM.VoucherHDRs.DeleteObject(hdr);
                    }
                    foreach (AccountLedger accountledger in dbCRM.AccountLedgers.Where(x => PartysID.Contains(x.id)).ToList())
                    {
                        dbCRM.AccountLedgers.DeleteObject(accountledger);
                    }
                    foreach (CRMPartyDTL ptyCRMdtl in dbCRM.CRMPartyDTLs)
                    {
                        dbCRM.CRMPartyDTLs.DeleteObject(ptyCRMdtl);
                    }
                    foreach (PartyDTL ptydtl in dbCRM.PartyDTLs)
                    {
                        dbCRM.PartyDTLs.DeleteObject(ptydtl);
                    }
                    foreach (Party pty in dbCRM.Parties)
                    {
                        dbCRM.Parties.DeleteObject(pty);
                    }
                    dbCRM.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllPartiesDeleted);
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }
    }
}
