using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework;
using atACCORM;
using atACC.CommonExtensions;
using LocalORM;
using System.IO;
using System.Windows.Forms;

namespace atACC.Common
{
   public class LinePrint
    {
        StreamWriter rdr;
        private string Bold_On = "_G";
        private string Bold_Off = "_H";
        private string Width_On = "_W1"; 
        private string Width_Off = "_W0";
        private string ELITE_PITCH = "_M";
        private string Compress_On = "_ð";
        private string Compress_Off = "_";

        private int ColWidth = 60;
        public LinePrint()
        {
            rdr = new System.IO.StreamWriter("bill.txt");
        }
        public void Close()
        {
            rdr.Close();
        }
        public void ReversePrint(int iNoofLines)
        {
            ReverseSkip(iNoofLines);
            Close();
            PrintBuffer();
        }
        public void DotMatrixPrintSales2(String sPrinterName, int hdrid)
        {
            atACCContextEntities db = atContext.CreateContext();
            SalesHDR entSalesHDR = db.SalesHDRs.Where(x => x.id == hdrid).SingleOrDefault();
            if (entSalesHDR == null) { return; }
            List<SalesDTL> entDtl = db.SalesDTLs.Where(x => x.FK_SalesHDRID == hdrid).OrderBy(x => x.SlNo).ToList();
            decimal dcmPaid = db.SalesPayments.Where(x => x.FK_SalesHDRID == hdrid).Sum(x => x.Payment).ToDecimal();
            // ReverseSkip(2);
            SkipLine(7);
            AccountLedger party = db.AccountLedgers.Where(x => x.id == entSalesHDR.FK_CashAccountID).SingleOrDefault();
            rdr.WriteLine("        " + party.LedgerName.PadRight(24));
            SkipLine(2);
            DateTime dtvdate = entSalesHDR.VoucherDate.ToDateTime();
            string svdate = dtvdate.Day.ToString() + "/" + dtvdate.Month.ToString() + "/" + dtvdate.Year.ToString(); 
            rdr.WriteLine(entSalesHDR.VoucherNo.PadLeft(60)  + "        " + svdate);
            SkipLine(3);
            int i = 1;
            int imaxlines = 36;
            foreach (SalesDTL dtl in entDtl)
            {
                
                Product prd = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault();
                string productName = prd.Name;
                ProductUnit pu = db.ProductUnits.Where(x => x.FK_ProductID == dtl.FK_ProductID && x.id == dtl.FK_UnitID).SingleOrDefault();
                string sunit = "";
                if(pu!=null)
                {
                    sunit = pu.Name;
                }
                rdr.Write("{0,-3}", i.ToString().PadRight(4));
                rdr.Write("{0,-34}", productName.PadRight(35));
                rdr.Write("{0,-5}", dtl.Qty.ToString("0.00").PadLeft(6));
                rdr.Write("{0,-4}", sunit.PadLeft(5));
                rdr.Write("{0,-5}", dtl.Rate.ToString("0.00").PadLeft(6));
                rdr.Write("{0,-7}", dtl.Amount.ToString("0.00").PadLeft(8));
                rdr.Write("{0,-6}", dtl.VATAmount.ToString("0.00").PadLeft(7));
                rdr.Write("{0,-8}", dtl.NetAmount.ToString("0.00").PadLeft(9));
                rdr.WriteLine("");
                i++;
            }
            int ipendlines = imaxlines - i;
            SkipLine(ipendlines);
            rdr.WriteLine(entDtl.Sum(x => x.NetAmount).ToString("0.00").PadLeft(80));
            SkipLine(1);
            rdr.WriteLine(entDtl.Sum(x=>x.SpcialDiscount + x.AddnlDiscount + x.SlabDiscount).ToString("0.00").PadLeft(80));
            SkipLine(1);
            rdr.WriteLine(entDtl.Sum(x => x.Amount).ToString("0.00").PadLeft(80));
            rdr.WriteLine(entDtl.Sum(x => x.VATAmount).ToString("0.00").PadLeft(80));
            rdr.WriteLine(entDtl.Sum(x => x.NetAmount).ToString("0.00").PadLeft(80));
            SkipLine(6);
            Close();
            PrintBuffer();
            // TextPrinter.SendFileToPrinter(sPrinterName, Application.StartupPath + "\\bill.txt");
        }
        public void DotMatrixPrintSales(String sPrinterName,int hdrid)
        {
            atACCContextEntities db = atContext.CreateContext();
            SalesHDR entSalesHDR = db.SalesHDRs.Where(x => x.id == hdrid).SingleOrDefault();
            if (entSalesHDR == null) { return; }
            List<SalesDTL> entDtl = db.SalesDTLs.Where(x => x.FK_SalesHDRID == hdrid).OrderBy(x=>x.SlNo).ToList();
            decimal dcmPaid=db.SalesPayments.Where(x => x.FK_SalesHDRID == hdrid).Sum(x => x.Payment).ToDecimal();
            ReverseSkip(2);
            rdr.WriteLine("                        ORDER FORM                        ");
            rdr.WriteLine("");
            PrintLine();
            AccountLedger party = db.AccountLedgers.Where(x => x.id == entSalesHDR.FK_CashAccountID).SingleOrDefault();
            rdr.WriteLine("Party Name    : " + party.LedgerName.PadRight(24) + " Voucher No : " + entSalesHDR.VoucherNo );
            string sMobileNumber = (from par in db.Parties
                                    join dtl in db.PartyDTLs on par.id equals dtl.FK_PartyID
                                    where par.FK_Account == party.id
                                    select dtl.MobileNumber
            ).SingleOrDefault();
            if (sMobileNumber != null)
            {
                rdr.WriteLine("Mobile Number : " + sMobileNumber.PadRight(22) + " Voucher Date : " + entSalesHDR.VoucherDate.ToDateTime().ToShortDateString());
            }
            else
            {
                rdr.WriteLine("                                       Voucher Date : " + entSalesHDR.VoucherDate.ToDateTime().ToShortDateString());
            }
            PrintLine();
            rdr.WriteLine("SLNo |Product Name                     |Qty   |Rate  |Net Amount ");
            int i=1;
            PrintLine();
            
            foreach(SalesDTL dtl in entDtl)
            {
                string productName = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault().Name;
                rdr.Write("{0,-4}", i.ToString().PadRight(5));
                rdr.Write("{0,-32}", productName.PadRight(33));
                rdr.Write("{0,-5}", dtl.Qty.ToString("0.00").PadLeft(6));
                rdr.Write("{0,-9}", dtl.Rate.ToString("0.00").PadLeft(10));
                rdr.Write("{0,-9}", dtl.NetAmount.ToString("0.00").PadLeft(10));
                rdr.WriteLine("");
                i++;
            }
            PrintLine();
            rdr.WriteLine("                                       " + entDtl.Sum(x => x.Qty).ToString("0.00") + "    " + entDtl.Sum(x => x.NetAmount).ToString("0.00"));
            PrintLine();
            rdr.WriteLine("                                           Old Balance: " + (entSalesHDR.PartyBalance- (entSalesHDR.GrandTotal- dcmPaid)).ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                           Bill Amount: " + entSalesHDR.GrandTotal.ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                           Paid Amount: " + dcmPaid.ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                         Total Balance: " + entSalesHDR.PartyBalance.ToString("0.00").PadLeft(8));
            PrintLine();
            SkipLine(7);
            Close();
            PrintBuffer();
            // TextPrinter.SendFileToPrinter(sPrinterName, Application.StartupPath + "\\bill.txt");
        }
        public void DotMatrixPrintPurchase(String sPrinterName, int hdrid)
        {
            atACCContextEntities db = atContext.CreateContext();
            ANIHelper _anihelper = new ANIHelper();
            PurchaseHDR entPurchaseHDR = db.PurchaseHDRs.Where(x => x.id == hdrid).SingleOrDefault();
            if (entPurchaseHDR == null) { return; }
            decimal dcmPartyBalance =  _anihelper.getAccountBalance(entPurchaseHDR.FK_CashAccountID.ToInt32());
            List<PurchaseDTL> entDtl = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == hdrid).OrderBy(x => x.SlNo).ToList();
            decimal dcmPaid = db.PurchasePayments.Where(x => x.FK_PurchaseHDRID == hdrid).Sum(x => x.Payment).ToDecimal();
            ReverseSkip(2);
            rdr.WriteLine("                        Purchase Invoice                        ");
            rdr.WriteLine("");
            PrintLine();
            AccountLedger party = db.AccountLedgers.Where(x => x.id == entPurchaseHDR.FK_CashAccountID).SingleOrDefault();
            rdr.WriteLine("Supplier Name : " + party.LedgerName.PadRight(24) + " Voucher No : " + entPurchaseHDR.VoucherNo);
            string sMobileNumber = (from sup in db.Suppliers
                                  join dtl in db.SupplierDTLs on sup.id equals dtl.FK_SupplierID
                                  where sup.FK_Account==party.id
                                  select dtl.MobileNumber
            ).SingleOrDefault();
            if (sMobileNumber != null)
            {
                rdr.WriteLine("Mobile Number : " + sMobileNumber.PadRight(22) + " Voucher Date : " + entPurchaseHDR.VoucherDate.ToDateTime().ToShortDateString()) ;
            }
            else
            {
                rdr.WriteLine("                                       Voucher Date : " + entPurchaseHDR.VoucherDate.ToDateTime().ToShortDateString());
            }
            PrintLine();
            rdr.WriteLine("SLNo |Product Name                     |Qty   |Rate  |Net Amount ");
            int i = 1;
            PrintLine();

            foreach (PurchaseDTL dtl in entDtl)
            {
                string productName = db.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault().Name;
                rdr.Write("{0,-4}", i.ToString().PadRight(5));
                rdr.Write("{0,-32}", productName.PadRight(33));
                rdr.Write("{0,-5}", dtl.Qty.ToString("0.00").PadLeft(6));
                rdr.Write("{0,-9}", dtl.Rate.ToString("0.00").PadLeft(10));
                rdr.Write("{0,-9}", dtl.NetAmount.ToString("0.00").PadLeft(10));
                rdr.WriteLine("");
                i++;
            }
            
            rdr.WriteLine("                                       " + entDtl.Sum(x => x.Qty).ToString("0.00") + "    " + entDtl.Sum(x => x.NetAmount).ToString("0.00"));
            PrintLine();
            rdr.WriteLine("                                           Old Balance: " + (dcmPartyBalance + (entPurchaseHDR.GrandTotal- dcmPaid)).ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                           Bill Amount: " + entPurchaseHDR.GrandTotal.ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                           Paid Amount: " + dcmPaid.ToString("0.00").PadLeft(8));
            rdr.WriteLine("                                         Total Balance: " + dcmPartyBalance.ToString("0.00").PadLeft(8));
            PrintLine();
            SkipLine(7);
            Close();
            PrintBuffer();
            // TextPrinter.SendFileToPrinter(sPrinterName, Application.StartupPath + "\\bill.txt");
        }
        public void PrintBuffer()
        {
            System.Diagnostics.Process.Start("bill.bat");
        }
        public void PrintLine()
        {
            int i;
            string Lstr = "";
            for (i = 1; i <65;i++)
            {
                Lstr = Lstr + "-";
            }
            rdr.WriteLine(Lstr);
        }
        public void PrintSpaces()
        {
            int i;
            string Lstr = "";
            for (i = 1; i < 50; i++)
            {
                Lstr = Lstr + " ";
            }
            rdr.WriteLine(Lstr);
        }
        private string GetFormatedText(string Cont, int Length)
        {
            int rLoc = Length - Cont.Length;
            if (rLoc < 0)
            {
                Cont = Cont.Substring(0, Length);
            }
            else
            {
                int nos;
                for (nos = 0; nos <= Length; nos++)
                    Cont = Cont + " ";
            }
            return (Cont);
        }
        private string GetRightFormatedText(string Cont, int Length)
        {
            int rLoc = Length - Cont.Length;
            if (rLoc < 0)
            {
                Cont = Cont.Substring(0, Length);
            }
            else
            {
                int nos;
                string space = "";
                for (nos = 0; nos< Length; nos++)
                    space += " ";

                Cont = space + Cont;
            }
            return (Cont);
        }
        private string GetCenterdFormatedText(string Cont, int Length)
        {
            int rLoc = Length - Cont.Length;
            if (rLoc < 0)
            {
                Cont = Cont.Substring(0, Length);
            }
            else
            {
                int nos;
                string space = "";
                for (nos = 0; nos < Length; nos++)
                    space += " ";

                Cont = space + Cont;
            }
            return (Cont);
        }
        public void SkipLine(int LineNos)
        {
            int i;
            for (i = 1; i<=LineNos;i++)           {
                rdr.WriteLine("");
            }
        }

        public void ReverseSkip(int LineNos)
        {
            int i;
            for (i = 1; i<=LineNos;i++){
                rdr.WriteLine(Convert.ToChar(27) + "j" + Convert.ToChar(36));
           }
        }
    }
}
