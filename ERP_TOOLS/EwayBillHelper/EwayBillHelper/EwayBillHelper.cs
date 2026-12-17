using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using atACCORM;
using atACC.CommonExtensions;
using System.IO;
using atACC.Common;
using Newtonsoft.Json;
namespace EwayBillHelper
{
    public class EwayBillHelper
    {
        private static bool Serialize(BillList _billList, List<ItemList> _itemlists, string sPath)
        {
            try
            {
                OutputJsonClass outjson = new OutputJsonClass();
                outjson.billLists = _billList;
                outjson.itemList = _itemlists;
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
            catch (Exception)
            {
                return false;
                throw;
            }
            return true;
        }

        public static bool GenerateJson(int iInvoiceId)
        {
            string NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            string sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                SalesHDR entSalesHdr = new SalesHDR();
                List<SalesDTL> entSalesDtls = new List<SalesDTL>();
                BillList entBillList = new BillList();
                List<ItemList> entItemLists = new List<ItemList>();
                Company entCompany = new Company();
                AccountLedger entAccount = new AccountLedger();
                Party entParty = new Party();
                PartyDTL entPartyDtl = new PartyDTL();
                entCompany = db.Companies.FirstOrDefault();

                entSalesHdr = db.SalesHDRs.Where(x => x.id == iInvoiceId).FirstOrDefault();
                entSalesDtls = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();


                entAccount = db.AccountLedgers.Where(x => x.id == entSalesHdr.FK_CashAccountID).FirstOrDefault();
                entParty = db.Parties.Where(x => x.FK_Account == entAccount.id).FirstOrDefault();
                entPartyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == entParty.id).FirstOrDefault();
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
                int FromStateCode = entCompany.GSTNumber.Substring(0, 2).ToInt32();
                entBillList.actualFromStateCode = FromStateCode;
                entBillList.actualToStateCode = entPartyDtl.FK_StateCode == null ? (entPartyDtl.Tax1No == null ? 0 : entPartyDtl.Tax1No.Substring(0, 2).ToInt32()) : (int)entPartyDtl.FK_StateCode;
                entBillList.cessValue = 0;
                entBillList.cgstValue = entSalesDtls.Sum(x => x.CGSTAmount).ToString(NumberFormat).ToDecimal();
                entBillList.docDate = entSalesHdr.VoucherDate.Value.Date.Day + "/" + entSalesHdr.VoucherDate.Value.Date.Month + "/" + entSalesHdr.VoucherDate.Value.Date.Year;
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
                entBillList.subSupplyType = entSalesHdr.FK_SalesType == (int)ENMVMTSalesType.Export ? 4 : 1;
                entBillList.supplyType = "O";
                entBillList.toAddr1 = entSalesHdr.ShippingAddress1;
                entBillList.toAddr2 = entSalesHdr.ShippingAddress2;
                entBillList.toGstin = entPartyDtl.Tax1No;
                entBillList.toPincode = entPartyDtl.PostalCode;
                entBillList.toPlace = entPartyDtl.City;
                entBillList.toStateCode = entPartyDtl.FK_StateCode == null ? (entPartyDtl.Tax1No == null ? 0 : entPartyDtl.Tax1No.Substring(0, 2).ToInt32()) : (int)entPartyDtl.FK_StateCode;
                entBillList.totalValue = entSalesHdr.GrandTotal.ToString(NumberFormat).ToDecimal();
                entBillList.totInvValue = entSalesHdr.GrandTotal.ToString(NumberFormat).ToDecimal();
                entBillList.TotNonAdvolVal = 0;
                entBillList.toTrdName = entParty.Name;
                entBillList.transDistance = entSalesHdr.Note2.ToInt32();
                entBillList.transDocDate = entSalesHdr.VoucherDate.Value.Date.Day + "/" + entSalesHdr.VoucherDate.Value.Date.Month + "/" + entSalesHdr.VoucherDate.Value.Date.Year;
                entBillList.transDocNo = entSalesHdr.RRMRNO;
                entBillList.transMode = iTransMode;
                entBillList.transPorterId = entSalesHdr.Note3;
                entBillList.transporterName = entSalesHdr.Note4;
                entBillList.transType = 1;
                entBillList.userGstin = entCompany.GSTNumber;
                entBillList.vehicleNo = entSalesHdr.Transport;
                entBillList.vehicleType = entSalesHdr.Note5;
                var CurrentDtl = (from sdtl in entSalesDtls.ToList()
                                  join prd in db.Products on sdtl.FK_ProductID equals prd.id
                                  join vrl in db.ProductVRLs on prd.id equals vrl.FK_ProductID
                                  join unt in db.ProductUnits on sdtl.FK_UnitID equals unt.id into unts
                                  from unt in unts.DefaultIfEmpty()
                                  select new { sdtl, prd, vrl, unt }).ToList();

                CurrentDtl.ForEach(x =>
                {
                    ItemList iList = new ItemList();
                    iList.cessNonAdvol = 0;
                    iList.cessRate = 0;
                    iList.cgstRate = x.sdtl.CGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.hsnCode = x.vrl.HSNCode == null ? 0 : x.vrl.HSNCode.ToInt32();
                    iList.igstRate = x.sdtl.IGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.productDesc = string.Empty;
                    iList.productName = x.prd.Name;
                    iList.qtyUnit = x.unt == null ? string.Empty : x.unt.ShortName;
                    iList.quantity = x.sdtl.Qty.ToString(NumberFormat).ToDecimal();
                    iList.sgstRate = x.sdtl.SGSTPerc.ToString(NumberFormat).ToDecimal();
                    iList.taxableAmount = x.sdtl.TaxableAmount.ToString(NumberFormat).ToDecimal();
                    entItemLists.Add(iList);
                });

                string sPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "/Json/";
                if (!Directory.Exists(sPath))
                {
                    Directory.CreateDirectory(sPath);
                }
                sPath = sPath + "Invoice-" + iInvoiceId + " .txt";
                if (Serialize(entBillList, entItemLists, sPath))
                    return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
            return true;
        }
    }
}
