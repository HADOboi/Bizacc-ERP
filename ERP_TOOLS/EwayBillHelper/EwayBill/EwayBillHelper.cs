using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using atACC.Common;
using Newtonsoft.Json;
using System.IO;
using System.Reflection;
using System.Data.SqlClient;
using atACCFramework.Common;

namespace EwayBill
{
    public partial class EwayBillHelper : Form
    {
        string sConnection;
        string[] sArgs;
        int iInvoiceId;
        string NumberFormat;
        public EwayBillHelper(string[] sArgs)
        {
            this.sArgs = sArgs;
            InitializeComponent();
        }

        private void EwayBillHelper_Load(object sender, EventArgs e)
        {
            sConnection = GlobalFunction.GenerateEntityConnection(sArgs[0].ToString(), sArgs[1].ToString(), sArgs[2].ToString(), sArgs[3].ToString());
            iInvoiceId = sArgs[5].ToInt32();
            NumberFormat = sArgs[4].ToString();
            LoadMethod();
        }
        private List<int> GetStateCodes()
        {
            DataTable dt = GetDataTable("select left(description,2) from TB_ADM_MasterValue where id != 485 and FK_MasterTypeID = 1033");
            List<int> res = new List<int>();
            foreach (DataRow item in dt.Rows)
            {
                res.Add(item[0].ToInt32());
            }
            return res;
        }
        private bool ValidateData(BillList entBillList)
        {
            List<int> stateCodes = GetStateCodes();
            StringBuilder sbError = new StringBuilder();
            
            if (entBillList.fromGstin == "")
            {
                sbError.Append(Environment.NewLine + "Company GSTN Number is not Valid.");
            }
            if (entBillList.fromPincode == "")
            {
                sbError.Append(Environment.NewLine + "Company Postalcode is not Valid.");              
            }
            if (!stateCodes.Any(x=> x == entBillList.fromStateCode))
            {
                sbError.Append(Environment.NewLine + "Company State Code is not Valid.");
            }
            if (!stateCodes.Any(x => x == entBillList.actualFromStateCode))
            {
                sbError.Append(Environment.NewLine + "Actual From State Code is not Valid.");
            }
            if (entBillList.toGstin == "")
            {
                sbError.Append(Environment.NewLine + "Party GSTN Number is not Valid.");
            }
            if (entBillList.toPincode== "")
            {
                sbError.Append(Environment.NewLine + "Party Postalcode is not Valid.");
            }
            if (!stateCodes.Any(x => x == entBillList.toStateCode))
            {
                sbError.Append(Environment.NewLine + "Party State Code is not Valid.");
            }
            if (!stateCodes.Any(x => x == entBillList.actualToStateCode))
            {
                sbError.Append(Environment.NewLine + "Actual To State Code is not Valid.");
            }
            foreach (ItemList item in entBillList.itemList)
            {
                if (item.hsnCode == 0)
                {
                    sbError.Append(Environment.NewLine + "Product '" + item.productName + "' HSN Code is not Valid.");
                }
            }
            if (entBillList.transDistance == 0)
            {
                sbError.Append(Environment.NewLine + "Distance of Transportation is not Valid.");
            }
            if (sbError.ToString() == "")
            {
                return true;
            }
            else
            {
                atMessageBox.Show("eWayBill is not generated due to following errors:\n" + sbError.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        private void LoadMethod()
        {
            try
            {
                //atACCContextEntities db = atContext.CreateContext();
                SalesHDR entSalesHdr = new SalesHDR();
                entSalesHdr = GetObjectDetails<SalesHDR>("Select * From TB_ANI_SalesHDR Where id ='" + iInvoiceId+"'");
                List<SalesDTL> entSalesDtls = new List<SalesDTL>();
                entSalesDtls = GetListMethod<SalesDTL>("Select * From TB_ANI_SalesDTL Where FK_SalesHDRID='"+iInvoiceId+"'");
                BillList entBillList = new BillList();
                List<ItemList> entItemLists = new List<ItemList>();
                Company entCompany = new Company();
                entCompany = GetObjectDetails<Company>("Select * From TB_ADM_Company");
                AccountLedger entAccount = new AccountLedger();
                entAccount = GetObjectDetails<AccountLedger>("Select * From TB_ANI_AccountLedger Where id= '"+entSalesHdr.FK_CashAccountID+"'");
                Party entParty = new Party();
                entParty = GetObjectDetails<Party>("Select * From TB_ADM_Party Where FK_Account = '"+entAccount.id+"'");
                PartyDTL entPartyDtl = new PartyDTL();
                entPartyDtl = GetObjectDetails<PartyDTL>("Select * From TB_ADM_PartyDTL Where FK_PartyID = '"+entParty.id+"'");
                //entCompany = db.Companies.FirstOrDefault();
                //entSalesHdr = db.SalesHDRs.Where(x => x.id == iInvoiceId).FirstOrDefault();
                //entSalesDtls = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
                //entAccount = db.AccountLedgers.Where(x => x.id == entSalesHdr.FK_CashAccountID).FirstOrDefault();
                //entParty = db.Parties.Where(x => x.FK_Account == entAccount.id).FirstOrDefault();
                //entPartyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == entParty.id).FirstOrDefault();
                int iTransMode = 1;
                switch (entSalesHdr.Mode)
                {
                    case "Road":
                        iTransMode = 1;
                        break;
                    case "Rail":
                        iTransMode = 2;
                        break;
                    case "Air":
                        iTransMode = 3;
                        break;
                    case "Ship":
                        iTransMode = 4;
                        break;
                    default:
                        iTransMode = 1;
                        break;
                }
                bool isStateCode = entCompany.GSTNumber == null ? false : entCompany.GSTNumber.Length > 2 ? true : false;
                int FromStateCode = isStateCode == false ? 0 :entCompany.GSTNumber.Substring(0, 2).ToInt32();
                entBillList.actualFromStateCode = FromStateCode;
                //entBillList.actualToStateCode = entPartyDtl.FK_StateCode == null ? (entPartyDtl.Tax1No == null ? 0 : entPartyDtl.Tax1No.Substring(0, 2).ToInt32()) : (int)entPartyDtl.FK_StateCode;
                if (entPartyDtl.FK_StateCode != null && entPartyDtl.Tax1No == null)
                {
                    entBillList.actualToStateCode = entPartyDtl.Tax1No.Substring(0, 2).ToInt32();
                }
                else if (entPartyDtl.FK_StateCode != null)
                {
                    entBillList.actualToStateCode = entPartyDtl.FK_StateCode.ToInt32();
                }
                else
                {
                    entBillList.actualToStateCode = 0;
                }
                entBillList.cessValue = 0;
                entBillList.cgstValue = entSalesDtls.Sum(x => x.CGSTAmount).ToString(NumberFormat).ToDecimal();
                entBillList.docDate = entSalesHdr.VoucherDate.Value.Date.Day.ToString("00") + "/" + entSalesHdr.VoucherDate.Value.Date.Month.ToString("00") + "/" + entSalesHdr.VoucherDate.Value.Date.Year;
                entBillList.docNo = entSalesHdr.VoucherNo;
                entBillList.docType = "INV";
                entBillList.fromAddr1 = entCompany.Address1;
                entBillList.fromAddr2 = entCompany.Address2;
                entBillList.fromGstin = entCompany.GSTNumber;
                entBillList.fromPincode = entCompany.PostalCode;
                entBillList.fromPlace = entCompany.City;
                entBillList.fromStateCode = FromStateCode;
                entBillList.fromTrdName = entCompany.CompanyName;
                entBillList.igstValue = entSalesDtls.Sum(x => x.IGSTAmount).ToString(NumberFormat).ToDecimal();
                entBillList.mainHsnCode = entSalesHdr.Note1 == null ? 0 : entSalesHdr.Note2.ToInt32();
                entBillList.OthValue = 0;
                entBillList.sgstValue = entSalesDtls.Sum(x => x.SGSTAmount).ToString(NumberFormat).ToDecimal();
                entBillList.subSupplyType = entSalesHdr.FK_SalesType == (int)ENMVMTSalesType.Export ? 3 : 1;
                entBillList.supplyType = "O";
                entBillList.toAddr1 = entSalesHdr.ShippingAddress1;
                entBillList.toAddr2 = entSalesHdr.ShippingAddress2;
                entBillList.toGstin = entPartyDtl.Tax1No;
                entBillList.toPincode = entPartyDtl.PostalCode;
                entBillList.toPlace = entPartyDtl.City;
                
                if(entPartyDtl.Tax1No != null && entPartyDtl.Tax1No.Length > 2)
                {
                    entBillList.toStateCode = entPartyDtl.Tax1No.Substring(0, 2).ToInt32();
                    entBillList.actualToStateCode = entBillList.toStateCode;
                }
                else
                {
                    entBillList.toStateCode = 0;
                    entBillList.actualToStateCode = 0;
                }
                entBillList.totalValue = entSalesDtls.Sum(x => x.TaxableAmount).ToString(NumberFormat).ToDecimal();
                entBillList.totInvValue = entSalesHdr.GrandTotal.ToString(NumberFormat).ToDecimal();
                entBillList.TotNonAdvolVal = 0;
                entBillList.toTrdName = entParty.Name;
                entBillList.transDistance = entSalesHdr.Note2.ToInt32();
                entBillList.transDocDate = entSalesHdr.VoucherDate.Value.Date.Day.ToString("00") + "/" + entSalesHdr.VoucherDate.Value.Date.Month.ToString("00") + "/" + entSalesHdr.VoucherDate.Value.Date.Year;
                entBillList.transDocNo = entSalesHdr.RRMRNO;
                entBillList.transMode = iTransMode;
                entBillList.transPorterId = "";
                entBillList.transporterName = entSalesHdr.Transport;
                entBillList.transType = 1;
                entBillList.userGstin = entCompany.GSTNumber;
                entBillList.vehicleNo = entSalesHdr.Cases;
                entBillList.vehicleType = "R";
                foreach (SalesDTL item in entSalesDtls)
                {
                    ItemList iList = new ItemList();
                    iList.cessNonAdvol = 0;
                    iList.cessRate = 0;
                    iList.cgstRate = item.CGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.hsnCode = iIdFindMethod("Select HSNCode From TB_ADM_ProductVRL where FK_ProductID='"+item.FK_ProductID+"'");
                    iList.igstRate = item.IGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.productDesc = string.Empty;
                    iList.productName = IdFindMethod("Select Name From TB_ADM_Product Where id= '"+item.FK_ProductID+"'");
                    iList.qtyUnit = IdFindMethod("Select Name From TB_ADM_ProductUnits Where id = '"+item.FK_UnitID+"'");
                    iList.quantity = item.Qty.ToString(NumberFormat).ToDecimal();
                    iList.sgstRate = item.SGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.taxableAmount = item.TaxableAmount.ToString(NumberFormat).ToDecimal();
                    entItemLists.Add(iList);
                }
                entBillList.itemList = entItemLists;

                if (!ValidateData(entBillList)) 
                {
                    this.Close();
                    return; 
                }

                string sPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "/Json/";
                if (!Directory.Exists(sPath))
                {
                    Directory.CreateDirectory(sPath);
                }
                sPath = sPath + "Invoice-" + entSalesHdr.VoucherNo + ".json";
                if (Serialize(entBillList, sPath))
                {
                    this.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public  DataTable GetDataTable(string Query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(sConnection))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(Query, con))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public List<T> GetListMethod<T>(string Query)
        {
            List<T> dsList = new List<T>();
            DataTable dt = new DataTable();
            dt = GetDataTable(Query);
            dsList = ConvertDataTable<T>(dt);
            return dsList;

        }
        public  T GetObjectDetails<T>(string Query)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();
            DataTable dt = new DataTable();
            dt = GetDataTable(Query);
            foreach (DataRow row in dt.Rows)
            {
                obj = GetItem<T>(row);
            }
            return obj;
        }
        public  List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);

                data.Add(item);
            }
            return data;
        }
        public  T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)

                        if (dr[column.ColumnName] != DBNull.Value)
                        {
                            if (pro.PropertyType.Name == "Boolean")
                            {
                                pro.SetValue(obj, Convert.ToBoolean(dr[column.ColumnName].ToString()), null);
                            }
                            else
                            {
                                pro.SetValue(obj, dr[column.ColumnName], null);
                            }
                        }
                        else
                        {
                            pro.SetValue(obj, null, null);
                        }
                    else
                        continue;
                }
            }
            return obj;
        }
        private  bool Serialize(BillList _billList , string sPath)
        {
            try
            {
                OutputJsonClass outjson = new OutputJsonClass();
                outjson.billLists = new List<BillList>();
                outjson.billLists.Add(_billList);
                outjson.version = "1.0.0421";
                if (File.Exists(sPath))
                {
                    File.Delete(sPath);
                }
                JsonSerializer serializer = new JsonSerializer();
                using (StreamWriter sw = new StreamWriter(sPath))
                using (JsonWriter writer = new JsonTextWriter(sw))
                {
                    serializer.Serialize(writer, outjson);
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //return false;                
            }
            return true;
        }

        public  string IdFindMethod(string Query)
        {
            string Result = string.Empty;
            DataTable dt = new DataTable();
            dt = GetDataTable(Query);
            foreach (DataRow dr in dt.Rows)
            {
                if (dr[0] != DBNull.Value)
                {
                    Result = dr[0].ToString();
                }
            }
            return Result;
        }
        public int iIdFindMethod(string Query)
        {
            int Result = 0;
            DataTable dt = new DataTable();
            dt = GetDataTable(Query);
            foreach (DataRow dr in dt.Rows)
            {
                if (dr[0] != DBNull.Value)
                {
                    Result = dr[0].ToString().ToInt32();
                }
            }
            return Result;
        }

    }
}
