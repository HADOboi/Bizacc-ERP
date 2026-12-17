using atACC.ANI.Transactions.SubForms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Linq.SqlClient;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace atACC.ANI.Transactions
{
    public class ANICommon
    {
        public static int SelectedBatchID { get; set; }
        public static int SelectedUnitID { get; set; }
        public static int SelectedMultiRateID { get; set; }

        public static int SelectedDepotID { get; set; }
        public static string ZConnString { get; set; }
        public static string ExRateFormat = "N5";
        public static bool IsManyNonHash = false;
        public static void SignInvoiceZATCA(SqlHelper sqlHelper, string sVoucherNo, int iId, int iRecursive = 0)
        {
            int iTryCount = 0;
            string sPIH = "";
            //string sId = sqlHelper.ExecuteScalar("select id from tb_ani_einvoicehdr where VoucherNo = '" + sVoucherNo + "'");
            //string sPID = sqlHelper.ExecuteScalar("select max(id) from tb_ani_einvoicehdr where id < " + sId);
            int sPID = iId - 1;
            do
            {
                sPIH = sqlHelper.ExecuteScalarSingle("select isnull(InvHash,'-1') from tb_ani_einvoicehdr where id = " + sPID);
                if (sPIH == "") // No record
                {
                    sPIH = "URx2IseW59l5DDemlSb9qdUf+Le50n1uWFa6XPz9fAE=";
                }
                else if (sPIH == "-1") // null
                {
                    sPIH = "";
                    Thread.Sleep(100);
                }

                iTryCount++;
                if (iRecursive == 0) IsManyNonHash = false;
                if (iRecursive > 0 || iTryCount > 100)
                {
                    iRecursive++;
                    if (iRecursive > 100)
                    {
                        atMessageBox.Show("There are many previous invoices without hash, please resubmit all", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        IsManyNonHash = true;
                        break;
                    }
                    string vno = sqlHelper.ExecuteScalarSingle("select VoucherNo from tb_ani_einvoicehdr where id = " + sPID + " order by id desc");
                    SignInvoiceZATCA(sqlHelper, vno, sPID, iRecursive);

                    if (IsManyNonHash) break;

                    if (iTryCount > 1000)
                    {
                        iTryCount = 0;
                        if (atMessageBox.Show("Hash value of previous invoice no " + vno + " is not updated. \nDo you want to check again?", MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            atMessageBox.Show("Invoice not valid, Please resubmit.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                    }
                }
            } while (sPIH == "");

            if (sPIH != "")
            {
                sqlHelper.ExecuteNonQuery("update tb_ani_einvoicehdr set PIH = '" + sPIH + "' where VoucherNo = '" + sVoucherNo + "'");

                using (Process process = new Process())
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                    startInfo.Arguments = sVoucherNo.Replace(" ", ",") + " \"" + ZConnString + "\" 1";
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }
            }
        }

        public static void SubmitInvoiceZATCAAsync(SqlHelper sqlHelper, string sVoucherNo)
        {
            
            using (Process process = new Process())
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                startInfo.Arguments = sVoucherNo.Replace(" ", ",") + " \"" + ZConnString + "\" 2";
                process.StartInfo = startInfo;
                process.Start();
            }
        }

        public static bool SubmitInvoiceZATCA(SqlHelper sqlHelper, string sVoucherNo)
        {
            do
            {
                using (Process process = new Process())
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    startInfo.FileName = Application.StartupPath + "\\ZATCA\\ZatcaEaseOnboard.exe";
                    startInfo.Arguments = sVoucherNo.Replace(" ", ",") + " \"" + ZConnString + "\" 2";
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    EInvoiceHDR invoiceHDR = db.EInvoiceHDRs.FirstOrDefault(x => x.VoucherNo == sVoucherNo);
                    if (invoiceHDR != null)
                    {
                        if (invoiceHDR.ACstate == "CLEARED" || invoiceHDR.ACstate == "REPORTED" || invoiceHDR.ACstate == "RESUBMITTED")
                        {
                            break;
                        }
                        else if (invoiceHDR.ACstate == "NOT_CLEARED" || invoiceHDR.ACstate == "NOT_REPORTED")
                        {
                            atMessageBox.Show("Invoice is rejected on submission, Please review and resubmit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ZATCAResultView view = new ZATCAResultView(sVoucherNo);
                            view.ShowDialog();
                            return false;
                        }
                        else // Not Submitted
                        {
                            //if (atMessageBox.Show("Invoice is not submitted , Do you want to try again?", MessageBoxButtons.YesNo) == DialogResult.No)
                                break;
                        } 
                    }
                }
            } while (true);
            return true;
        }
        
        public static void ShowPurchaseSalesHistory(int iProductID,int iSupplierID,string sPartyName)
        {
            try
            {
                PurchaseSalesHistoryView _frm = new PurchaseSalesHistoryView();
                _frm.ProductID = iProductID;
                _frm.PartySupplierID = iSupplierID;
                _frm.PartyName = sPartyName;
                _frm.ShowDialog();
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        public static string ShowExpression(atACCContextEntities db, int? iUnitID, List<ExpressionValueDTL> values, string sQtyFormat)
        {
            string sExpression = "";
            List<ExpressionValueDTL> oldValues = new List<ExpressionValueDTL>();
            if (values != null)
                oldValues = new List<ExpressionValueDTL>(values);
            values.Clear();
            var varDtls = (from pu in db.ProductUnits
                           join ehdr in db.ExpressionHDRs on pu.Name equals ehdr.Unit
                           join edtl in db.ExpressionDTLs on ehdr.id equals edtl.FK_ExpressionHDRID
                           where pu.id == iUnitID
                           select new { ehdr, edtl }).ToList();
            if (varDtls != null && varDtls.Count > 0)
            {
                foreach (var item in varDtls)
                {
                    ExpressionValueDTL newValue = new ExpressionValueDTL
                    {
                        FK_ExpressionDTLID = item.edtl.id,
                        SlNo = item.edtl.SlNo,
                        Value = 0
                    };
                    ExpressionValueDTL oldValue = oldValues.FirstOrDefault(x => x.FK_ExpressionDTLID == item.edtl.id);
                    if (oldValue != null)
                    {
                        newValue.Value = oldValue.Value;
                    }
                    values.Add(newValue);
                }
                
                ExpressionHDR expHdr = varDtls.FirstOrDefault().ehdr;
                ExpressionValueView view = new ExpressionValueView(expHdr.Name, values, sQtyFormat);
                view.ShowDialog();
                sExpression = expHdr.Expression;
                foreach (var item in values)
                {
                    ExpressionDTL expDtl = GlobalFunctions.entExpressionDTLs.FirstOrDefault(x => x.id == item.FK_ExpressionDTLID);
                    if (expDtl != null && item.Value != null)
                    {
                        sExpression = sExpression.Replace(expDtl.Name, item.Value.ToString(sQtyFormat));
                    }
                }

            }
            return sExpression;
        }
        public static void ApplyExpression(IInventoryDTL dTL, string sExpression)
        {
            try
            {
                if (sExpression != "")
                {
                    DataTable dt = new DataTable();
                    dTL.Qty = Convert.ToDecimal(dt.Compute(sExpression, ""));
                }
            }
            catch
            {
                atMessageBox.Show("Invalid Expression");
            }
        }
        public static List<ExpressionValueDTL> FillExpression(atACCContextEntities db, ENMVMTTransactionType transType, int dtlID)
        {
            List<ExpressionValueDTL> srcExpressionValues = new List<ExpressionValueDTL>();
            List<ExpressionValueDTL> newExpressionValues = new List<ExpressionValueDTL>();
            
            if(transType == ENMVMTTransactionType.SalesOrder)
                srcExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesOrderDTLID == dtlID).ToList();
            else if (transType == ENMVMTTransactionType.SalesEstimation)
                srcExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesEstimationDTLID == dtlID).ToList();
            else if (transType == ENMVMTTransactionType.DeliveryNote)
                srcExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_DeliveryNoteDTLID == dtlID).ToList();
            else if (transType == ENMVMTTransactionType.Sales)
                srcExpressionValues = db.ExpressionValueDTLs.Where(x => x.FK_SalesDTLID == dtlID).ToList();

            if (srcExpressionValues != null)
            {
                foreach (var item in srcExpressionValues)
                {
                    newExpressionValues.Add(new ExpressionValueDTL
                    {
                        SlNo = item.SlNo,
                        FK_ExpressionDTLID = item.FK_ExpressionDTLID,
                        Value = item.Value
                    });
                }
            }
            return newExpressionValues;
        }
        public static bool SelectBatch(int iProductID, int iDepoID, string sProductName, ENMVMTTransactionType _transtype, Form parent = null)
        {
            SelectedBatchID=0;
            if (!GlobalFunctions.blnBatch) { return true; }
            string NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals.ToString();
            atACCContextEntities db1 = atContext.CreateContext();
            DataTable dtProductBatch = new DataTable();
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("ProductID", iProductID));
            sqlHelper.SqlParameters.Add(new SqlParameter("DepoID", iDepoID));
            sqlHelper.SqlParameters.Add(new SqlParameter("DefaultName", GlobalFunctions.strDefaultCaption));
            sqlHelper.SPName = "spBatchWiseStock";
            dtProductBatch = sqlHelper.ExecuteProcedure().Tables[0];
            List<BatchClass> _entProductBatch = new List<BatchClass>();
            _entProductBatch = dtProductBatch.AsEnumerable().Select(x => new BatchClass
            {
                id=x["id"].ToString().ToInt32(),
                BatchName=x["BatchName"].ToString(),
                ManufDate = (x["ManufDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(x["ManufDate"])),
                ExpiryDate = (x["ExpiryDate"] == DBNull.Value ?  null : (DateTime?) Convert.ToDateTime(x["ExpiryDate"])),
                ManufDatePart = (x["ManufDate"] == DBNull.Value ? "" : Convert.ToDateTime(x["ManufDate"]).ToShortDateString()),
                ExpiryDatePart = (x["ExpiryDate"] == DBNull.Value ? "" : Convert.ToDateTime(x["ExpiryDate"]).ToShortDateString()),
                PurchaseRate = x["PurchaseRate"].ToString().ToDecimal().ToString(NumberFormat),
                SalesRate = x["SalesRate"].ToString().ToDecimal().ToString(NumberFormat),
                Stock = x["Stock"].ToString().ToDecimal().ToString("0.00"),
            }).ToList();
            if (dtProductBatch.Rows.Count > 0 || _transtype.ToInOrOut() == 1)
            {
                
                BatchSelectionView frm = new BatchSelectionView(_entProductBatch, iProductID, sProductName,_transtype, parent, iDepoID);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    SelectedBatchID = frm.SelectedBatchID;
                    return true;
                }
                else
                {
                    SelectedBatchID = 0;
                    return false;
                }
            }
            else
            {
                return SelectUnit(iProductID, sProductName, _transtype, parent, 0, iDepoID);
            }
            
        }
       public static string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                settings.PrinterName = printer;
                if (settings.IsDefaultPrinter)
                    return printer;
            }
            return string.Empty;
        }
        public static bool SelectUnit(int iProductID, string sProductName, ENMVMTTransactionType _transType, Form parent = null, int iDefaultMultiRateID = 0, int iDefaultDepotID = 0)
        {
            SelectedUnitID = 0;
            if (!GlobalFunctions.blnUnit) 
            {
                SelectMultiRate(iProductID,  sProductName, _transType, parent, iDefaultMultiRateID, iDefaultDepotID);
                return true;
            }
            atACCContextEntities db1 = atContext.CreateContext();
            List<ProductUnit> _entProductUnits = db1.ProductUnits.Where(x => x.FK_ProductID == iProductID).OrderBy(x => x.Name).ToList();
            if (_entProductUnits.Count > 0)
            {
                int? iDefaultUnit;
                ProductVRL _productvrl = db1.ProductVRLs.Where(x => x.FK_ProductID == iProductID).SingleOrDefault();
                if (_productvrl != null)
                {
                    int? iDefaultSalesUnit, iDefaultPurchaseUnit;
                    iDefaultPurchaseUnit = _productvrl.FK_DefaultPurchaseUnit;
                    iDefaultSalesUnit = _productvrl.FK_DefaultSalesUnit;
                    if (_transType == ENMVMTTransactionType.Purchase)
                    {
                        iDefaultUnit = iDefaultPurchaseUnit;
                    }
                    else
                    {
                        iDefaultUnit = iDefaultSalesUnit;
                    }
                }
                else
                {
                    iDefaultUnit = null;
                }
                UnitSelectionView unit = new UnitSelectionView(_entProductUnits, iDefaultUnit, iProductID, sProductName, _transType, parent, iDefaultMultiRateID, iDefaultDepotID);

                if (unit.ShowDialog(parent) == DialogResult.OK)
                {
                    SelectedUnitID = unit.SelectedUnitID;
                    return true;
                }
                else
                {
                    SelectedUnitID = 0;
                    return false;
                }
            }
            else
            {
				return SelectMultiRate(iProductID,  sProductName, _transType, parent, iDefaultMultiRateID, iDefaultDepotID);
            }
            
        }
        public static bool SelectDepot(int iProductID, string sProductName, ENMVMTTransactionType _transType, Form parent = null, int iDefaultDepotID = 0)
        {
            SelectedDepotID = 0;
            if (!GlobalFunctions.blnDepoinSalesGrid || !(_transType == ENMVMTTransactionType.Sales || 
                _transType == ENMVMTTransactionType.SalesReturn||
                _transType == ENMVMTTransactionType.DeliveryNote))
            {                
                return true;
            }
            DataTable dtDepotStock = new DataTable();
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>
            {
                new SqlParameter("ProductID", iProductID),
                new SqlParameter("LocationID", GlobalFunctions.LoginLocationID)
            };
            sqlHelper.SPName = "spDepoSelect";
            dtDepotStock = sqlHelper.ExecuteProcedure().Tables[0];
            List<DepotClass> _entDepotClass = new List<DepotClass>();
            _entDepotClass = dtDepotStock.AsEnumerable().Select(x => new DepotClass
            {
                id = x["id"].ToString().ToInt32(),
                Name = x["Name"].ToString(),
                Stock = x["Stock"].ToString(),
            }).ToList();
            if (dtDepotStock.Rows.Count > 0)
            {
                DepotSelectionView frm = new DepotSelectionView(_entDepotClass, iDefaultDepotID, iProductID, sProductName, parent);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    SelectedDepotID = frm.SelectedDepotID;
                    return true;
                }
                else
                {
                    SelectedDepotID = 0;
                    return false;
                }
            }
            return true;

        }
        public static bool ShowSerialNumbers(IInventoryDTL2 _invDtl2,int ihdrid,ENMVMTTransactionType _transType)
        {
            if (!GlobalFunctions.blnSerialNumberTracking) { return false; }            
            if (_invDtl2 == null) { return false; }
            if (_invDtl2.FK_ProductID == null) { return false; }

            atACCContextEntities db = atContext.CreateContext();
            var _product = db.Products.Where(x => x.id == _invDtl2.FK_ProductID).Select(x => new { ProductName = x.Name, Serialized = x.Serialized }).SingleOrDefault();
            if (_product == null) { return false; }
            if (!_product.Serialized.toBool()) { return false; }
            atACC.Common.SelectSerialNoView frm = new SelectSerialNoView(_product.ProductName, _invDtl2, ihdrid, _transType);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _invDtl2.SerialNumbers = frm.sResultSerialNos;
                _invDtl2.Qty = frm.dcmQty;
                _invDtl2.Amount = _invDtl2.Qty * _invDtl2.Rate;
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool SelectMultiRate(int iProductID, string sProductName, ENMVMTTransactionType _transType, Form parent = null, int iDefaultMultiRateID = 0, int iDefaultDepotID = 0)
        {
            SelectedMultiRateID = 0;
            if (!GlobalFunctions.blnMultiRate) 
            {
                SelectDepot(iProductID, sProductName, _transType, parent, iDefaultDepotID);
                return true; 
            }
            atACCContextEntities db1 = atContext.CreateContext();
            List<MultiRate> _entMultiRates = db1.MultiRates.OrderBy(x => x.RateName).ToList();
            if (_entMultiRates.Count > 0)
            {
                MultiRate defaultMultirate = new MultiRate();
                defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
                defaultMultirate.id = 0;
                _entMultiRates.Add(defaultMultirate);
                MultiRateSelectionView unit = new MultiRateSelectionView(_entMultiRates,iProductID,  sProductName, _transType, parent, iDefaultMultiRateID, iDefaultDepotID);
				if(unit.ShowDialog(parent) == DialogResult.OK)
                {
                    SelectedMultiRateID = unit.SelectedMultiRateID;
                    return true;
                }
                else
                {
                    SelectedMultiRateID = 0;
                    return false;
                }
            }
            return true;
        }
        public static void ClearProductDetails(IInventoryDTL2 invDtl)
        {
            if (invDtl != null)
            {
                invDtl.FK_ProductID = null;
                invDtl.ProductCode = string.Empty;
                invDtl.ProductName = string.Empty;
                invDtl.FK_BatchID = null;
                invDtl.FK_UnitID = null;
                invDtl.FK_RateID = null;
                invDtl.UserType1 = null;
                invDtl.UserType1 = null;
                invDtl.UserType2 = null;
                invDtl.UserType3 = null;
                invDtl.UserType4 = null;
            }
        }
        public static bool ValidateReferences(SqlHelper sqlHelper, ENMVMTTransactionType type, int id, out bool isFound)
        {
            isFound = false;
            List<SqlParameter> sqlParameters = new List<SqlParameter>
                {
                    new SqlParameter("TransID", id),
                    new SqlParameter("TransTypeID", (int)type)
                };

            DataSet ds = sqlHelper.ExecuteProcedure("Sp_GetReferenceVouchers", sqlParameters);
            StringBuilder sb = new StringBuilder();
            if (ds.Tables[0].Rows.Count > 0)
            {
                isFound = true;
                sb.Append("    " + "Voucher Type".PadRight(20) + "\t\tVoucher No\n\n");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    sb.Append("    " + dr["VoucherType"].ToString().PadRight(20) + "\t\t" + dr["VoucherNo"].ToString().PadRight(20) + "\n");
                }
                if(MessageBox.Show("Reference exist, Do you want to continue.\n\n" + sb.ToString(), "References", MessageBoxButtons.YesNo) == DialogResult.No)
                    return false;
            }
            return true;
        }
        public static decimal GetTextilesBarcodeQty(string sBarcodeID)
        {
            return sBarcodeID.Substring(7, 3).ToDecimal() + sBarcodeID.Substring(10, 2).ToDecimal() / 100;
        }
        public static decimal GetTextilesBarcodeAmount(string sBarcodeID)
        {
            return sBarcodeID.Substring(12, 5).ToDecimal() + sBarcodeID.Substring(17, 3).ToDecimal() / 1000;
        }
        
        public static Expression<Func<Product, bool>> TextilesBarcodeMatch(string barcode)
        {
            return product =>
                (product.Code + "00000").Substring(0, 7) == barcode.Substring(0, 7);
        }
    }
    

    public enum ENContraCreditDebit
    {
        CreditDebit = 0,
        Credit = -1,
        Debit = 1
    }
}
