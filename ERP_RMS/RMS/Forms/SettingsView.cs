using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
using RMS.SubForms;

namespace RMS.Forms
{
    public partial class SettingsView : Form
    {
        Process process;
        public SettingsView()
        {
            InitializeComponent();
            //if (GlobalFunctions.LanguageCulture == null)
            //{
            //    System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            //}
            //else
            //{
            //    System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions.LanguageCulture);
            //}
        }
        private void ReloadSettings()
        {
            Common.LoadANISettings();
            chkkottypewiseRate.Checked = Common.blnKOTTypeWiseRateSelection;
            chkqrcodeprint.Checked = Common.blnQRCodeWhilePrinting;
            txtwaiter.Tag = Properties.Settings.Default.DefaultWaiter;
            chksessionmanagement.Checked = Common.blnSessionManagement;
            chkopeningcashwhilelogin.Checked = Common.blnOpeningCashWhileLogin;
            txtwaiter.Text = Common.getWaiterFromID(Properties.Settings.Default.DefaultWaiter);

            txtdepo.Tag = Properties.Settings.Default.DefaultDepo;
            txtdepo.Text = Common.getBranchNameFromID(Properties.Settings.Default.DefaultDepo);

            txtsalesaccount.Tag = Properties.Settings.Default.DefaultSalesAccount;
            txtsalesaccount.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultSalesAccount);

            txtcashaccount.Tag = Properties.Settings.Default.DefaultCashAccount;
            txtcashaccount.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultCashAccount);

            txtbankaccount.Tag = Properties.Settings.Default.DefaultBankAccount;
            txtbankaccount.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultBankAccount);

            chkprintPreview.Checked = Properties.Settings.Default.printPreview;
            lbltablefont.Font = Properties.Settings.Default.TableFont;
            pnltableFloorColor.BackColor = Properties.Settings.Default.TableForeColor;
            txtdefaultfloor.Tag = Properties.Settings.Default.DefaultFloor;
            txtdefaultfloor.Text = Common.getfloorNameFromID(Properties.Settings.Default.DefaultFloor);
            txtcardType.Tag = Properties.Settings.Default.DefaultCardType;
            txtcardType.Text=Common.getMasterValueNameFromID(Properties.Settings.Default.DefaultCardType);

            txtcomplimentary.Tag = Properties.Settings.Default.ComplimentaryAccount;
            txtcomplimentary.Text = Common.getLedgerNameFromID(Properties.Settings.Default.ComplimentaryAccount);

            txtsalestype.Tag = Properties.Settings.Default.DefaultSalesType;
            txtsalestype.Text = Common.getMasterValueNameFromID(Properties.Settings.Default.DefaultSalesType);
            chkproductimageinPOS.Checked = Properties.Settings.Default.blnProductImageInPOS;
            txtproductsperpage.Value = Properties.Settings.Default.NoofProductsPerPage;
            chkinclusiveRate.Checked = Properties.Settings.Default.InclusiveRate;
            
            txtkottype.Tag = Properties.Settings.Default.KOTType;
            txtkottype.Text = Common.getMasterValueNameFromID(Properties.Settings.Default.KOTType);
            chkgridcolorbasedonorderstatus.Checked = Properties.Settings.Default.GridStatusColor;
            pnlcancelleditemcolor.BackColor = Properties.Settings.Default.CancelledItemColor;
            pnlPrinteditemcolor.BackColor = Properties.Settings.Default.PrintedItemColor;
            pnlNewOrderColor.BackColor = Properties.Settings.Default.Newordercolor;
            chkGroupWisePrinting.Checked = Properties.Settings.Default.GroupwisePrint;
            radproductgroupgrouping.Checked = Properties.Settings.Default.GroupingType == 0 ? true : false;
            radprinternamegrouping.Checked = Properties.Settings.Default.GroupingType == 0 ? false : true;
            txtdineinprinter.Text = Properties.Settings.Default.DineinPrinter;
            txttakeawayprinter.Text = Properties.Settings.Default.TakeAwayPrinter;
            txtdeliveryprinter.Text = Properties.Settings.Default.DeliveryPrinter;
            txtOrderPrint.Text = Properties.Settings.Default.OrderPrinter;
            txtsecondprinter.Text = Properties.Settings.Default.SecondPrinter;
            txtdrivethruprinter.Text = Properties.Settings.Default.DriveThruPrinter;
            txtquickserverPrinter.Text = Properties.Settings.Default.QuickServePrinter;
            chkenablepoledisplay.Checked = Properties.Settings.Default.EnablePoleDisplay;
            txtportname.Text = Properties.Settings.Default.PortName;
            txtbaudrate.Text = Properties.Settings.Default.BaudRate;
            txtdatabits.Text = Properties.Settings.Default.DataBits;
            txtparity.Text = Properties.Settings.Default.Parity;
            txtstopbits.Text = Properties.Settings.Default.StopBits;
            txtreadbuffersize.Text = Properties.Settings.Default.ReadBufferSize;
            txtwritebuffersize.Text = Properties.Settings.Default.WriteBufferSize;
            txtidletext1.Text = Properties.Settings.Default.IdleDisplayText1;
            txtidletext2.Text = Properties.Settings.Default.IdleDisplayText2;
            chkAdditionalDisplay.Checked = Properties.Settings.Default.SecondDisplay;
            chkresetTockenNumber.Checked = Properties.Settings.Default.ResetTockenNumberDaily;
            txtstartingTockenNumber.Text = Properties.Settings.Default.StartingTockenNumber;
            chkshowrateinProductButton.Checked = Properties.Settings.Default.ShowSalesRateInProductButton;
            lblproductgroupFont.Font = Properties.Settings.Default.ProductGroupFont;
            txtproductgroupWidth.Text = Properties.Settings.Default.ProductGroupWidth.ToString();
            txtproductgroupHeight.Text = Properties.Settings.Default.ProductGroupHeight.ToString();

            lblproductfont.Font = Properties.Settings.Default.ProductFont;
            txtproductwidth.Text = Properties.Settings.Default.ProductWidth.ToString();
            txtproductheight.Text = Properties.Settings.Default.ProductHeight.ToString();
            pnlProductBackColor.BackColor = Properties.Settings.Default.ProductBackColor;
            pnlProductForeColor.BackColor = Properties.Settings.Default.ProductForeColor;
            pnlProductGroupBackColor.BackColor = Properties.Settings.Default.ProductGroupBackColor;
            pnlProductGroupForeColor.BackColor = Properties.Settings.Default.ProductGroupForeColor;
            txtroundedRadiusProduct.Text = Properties.Settings.Default.RoundedRadiusProduct.ToString();
            txtroundedRadiusProductGroup.Text = Properties.Settings.Default.RoundedRadiusProductGroup.ToString();
            lblServerName.Text = Properties.Settings.Default.DefaultServerName;
            lbldatabasename.Text = Properties.Settings.Default.DefaultDatabaseName;
            chkkottypewiseRate.Checked = Properties.Settings.Default.hidekottypeselectioninkot;
            chkhidetableselectioninkot.Checked = Properties.Settings.Default.hidetableselectioninkot;
            chkhidekottypeselection.Checked = Properties.Settings.Default.hidekottypeselectioninkot;

            pnlwaiterbackcolor.BackColor = Properties.Settings.Default.WaiterBackColor;
            pnlwaiterforecolor.BackColor = Properties.Settings.Default.WaiterForeColor;
            txtwaiterwidth.Text = Properties.Settings.Default.WaiterWidth.ToString();
            txtwaiterheight.Text = Properties.Settings.Default.WaiterHeight.ToString();
            lblwaiterfont.Font = Properties.Settings.Default.WaiterFont;
            chkUnitAndModifierSelectionInAddingItems.Checked = Properties.Settings.Default.UnitAndModifierSelectionInAddingItems;
            
            txtserviceChargeAc.Tag = Properties.Settings.Default.ServiceChargeAccount;
            txtserviceChargeAc.Text = Common.getLedgerNameFromID(Properties.Settings.Default.ServiceChargeAccount);
            txtServiceChargePercentage.Value = Properties.Settings.Default.ServiceChargePercentage;

            txtpackingChargeAc.Tag = Properties.Settings.Default.PackingChargeAccount;
            txtpackingChargeAc.Text = Common.getLedgerNameFromID(Properties.Settings.Default.PackingChargeAccount);
            txtPackingChargePercentage.Value = Properties.Settings.Default.PackingChargePercentage;

            txtdeliveryChargeAc.Tag = Properties.Settings.Default.DeliveryChargeAccount;
            txtdeliveryChargeAc.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DeliveryChargeAccount);
            txtDeliveryChargePercentage.Value = Properties.Settings.Default.DeliveryChargePercentage;

            chkserviceprovideronmakebill.Checked = Properties.Settings.Default.ServiceProviderSelectiononMakeBill;

            txtdineinprintfile.Text = Properties.Settings.Default.DineInPrintFile;
            txttakeawayprintfile.Text = Properties.Settings.Default.TakeAwayPrintFile;
            txtdeliveryprintfile.Text = Properties.Settings.Default.DeliveryPrintFile;
            txtdrivethruprintfile.Text = Properties.Settings.Default.DriveThruPrintFile;
            txtquickserveprintfile.Text = Properties.Settings.Default.QuickServePrintFile;
            chkautoapplyservicecharge.Checked = Properties.Settings.Default.Autoapplyservicecharge;
            txtpayment.Text = Properties.Settings.Default.paymentprintformat;
            txtorderformat.Text = Properties.Settings.Default.orderprintformat;
            chktakeawaywithoutorder.Checked = Properties.Settings.Default.TakeAwayWithoutOrder;
            chkdeliverywithoutorder.Checked = Properties.Settings.Default.DeliveryWithOutOrder;
            chkdrivethroughwithoutorder.Checked = Properties.Settings.Default.DriveThroughWithOutOrder;
            chkquickservewithoutorder.Checked = Properties.Settings.Default.QuickServeWithOutOrder;
            chksendemailwhileclosingsession.Checked = Properties.Settings.Default.sendemailwhileclosingsession;
            txttoemail.Text = Properties.Settings.Default.toemailaddress;
            chkshowpaymentselectionwhilebilling.Checked = Properties.Settings.Default.showpaymentselectiononbilling;
            txtdefaultcardno.Text = Properties.Settings.Default.defaultcardno;
            chkclearaftercustomerbill.Checked = Properties.Settings.Default.ClearAftercustomerBill;
            chkremovesavingandupdatemessageinkot.Checked = Properties.Settings.Default.removesavingandupdatemessage;
            chksecondfullprinttakeaway.Checked = Properties.Settings.Default.SecondFullPrintTakeAway;
            chksecondfullprintcreditorsonly.Checked = Properties.Settings.Default.SecondFullPrintCreditorsOnly;
            chkProductionwhileselling.Checked = Properties.Settings.Default.ProductionWhileSelling;
            txtkotgridrowheight.Text = Properties.Settings.Default.KOTGridRowHeight.ToString();
            
            chkadminprevilegeremoveItem.Checked = Properties.Settings.Default.AdminPrivilegeRemoveItem;
            chkcancelfullitem.Checked = Properties.Settings.Default.AdminPrivilegeCancelFullOrder;
            chkdeletebill.Checked = Properties.Settings.Default.AdminPrivilegeDeleteBill;
            chkcancelitem.Checked = Properties.Settings.Default.AdminPrivilegeCancelItem;
            chkorderprintindirectbill.Checked = Properties.Settings.Default.OrderPrintInDirectBill;
            chksecondfullprintdinein.Checked = Properties.Settings.Default.SecondfullprintDineIn;
            chkBillprintinDirectBill.Checked = Properties.Settings.Default.BillPrintInDirectBill;
            chkgrouphirarchy.Checked = Properties.Settings.Default.GroupHirarchy;

        }
        public Size ResizeKeepAspect(Size src, int maxWidth, int maxHeight, bool enlarge = false)
        {
            maxWidth = enlarge ? maxWidth : Math.Min(maxWidth, src.Width);
            maxHeight = enlarge ? maxHeight : Math.Min(maxHeight, src.Height);

            decimal rnd = Math.Min(maxWidth / (decimal)src.Width, maxHeight / (decimal)src.Height);
            return new Size((int)Math.Round(src.Width * rnd), (int)Math.Round(src.Height * rnd));
        }
        private void SaveSettings()
        {
            
            if (txtdepo.Tag == null || txtdepo.Tag.ToString() == "")
            {
                AnimatedMsgBox.Show("Depo must be selected!");
                return;
            }
            if (txtsalesaccount.Tag == null || txtsalesaccount.Tag.ToString() == "")
            {
                AnimatedMsgBox.Show("Sales account must be selected!");
                return;
            }
            if (txtcashaccount.Tag == null || txtcashaccount.Tag.ToString() == "")
            {
                AnimatedMsgBox.Show("Cash account must be selected!");
                return;
            }

            Properties.Settings.Default.DefaultWaiter = txtwaiter.Tag.ToString().ToInt32();
            Properties.Settings.Default.DefaultDepo = txtdepo.Tag.ToString().ToInt32();
            Properties.Settings.Default.DefaultSalesAccount = txtsalesaccount.Tag.ToString().ToInt32();
            Properties.Settings.Default.DefaultCashAccount = txtcashaccount.Tag.ToString().ToInt32();
            Properties.Settings.Default.printPreview = chkprintPreview.Checked;
            Properties.Settings.Default.DefaultBankAccount = txtbankaccount.Tag.ToString().ToInt32();
            Properties.Settings.Default.printPreview = chkprintPreview.Checked;
            Properties.Settings.Default.TableFont = lbltablefont.Font;
            Properties.Settings.Default.TableForeColor = pnltableFloorColor.BackColor;
            Properties.Settings.Default.DefaultFloor = txtdefaultfloor.Tag.ToString().ToInt32();
            Properties.Settings.Default.DefaultSalesType = txtsalestype.Tag.ToString().ToInt32();
            Properties.Settings.Default.blnProductImageInPOS = chkproductimageinPOS.Checked;
            Properties.Settings.Default.NoofProductsPerPage = txtproductsperpage.Value.ToString().ToInt32();
            Properties.Settings.Default.InclusiveRate = chkinclusiveRate.Checked;
            Properties.Settings.Default.KOTType = txtkottype.Tag==null?0: txtkottype.Tag.ToString().ToInt32();
            Properties.Settings.Default.GridStatusColor = chkgridcolorbasedonorderstatus.Checked;
            Properties.Settings.Default.Newordercolor = pnlNewOrderColor.BackColor;
            Properties.Settings.Default.PrintedItemColor = pnlPrinteditemcolor.BackColor;
            Properties.Settings.Default.CancelledItemColor = pnlcancelleditemcolor.BackColor;
            Properties.Settings.Default.GroupwisePrint = chkGroupWisePrinting.Checked;
            Properties.Settings.Default.GroupingType = radproductgroupgrouping.Checked ? 0 : 1;
            Properties.Settings.Default.DineinPrinter = txtdineinprinter.Text;
            Properties.Settings.Default.TakeAwayPrinter = txttakeawayprinter.Text;
            Properties.Settings.Default.DeliveryPrinter = txtdeliveryprinter.Text;
            Properties.Settings.Default.DriveThruPrinter = txtdrivethruprinter.Text;
            Properties.Settings.Default.QuickServePrinter = txtquickserverPrinter.Text;
            Properties.Settings.Default.SecondPrinter = txtsecondprinter.Text;
            Properties.Settings.Default.PortName = txtportname.Text;
            Properties.Settings.Default.BaudRate = txtbaudrate.Text;
            Properties.Settings.Default.DataBits = txtdatabits.Text;
            Properties.Settings.Default.Parity = txtparity.Text;
            Properties.Settings.Default.StopBits = txtstopbits.Text;
            Properties.Settings.Default.ReadBufferSize = txtreadbuffersize.Text;
            Properties.Settings.Default.WriteBufferSize = txtwritebuffersize.Text;
            Properties.Settings.Default.IdleDisplayText1 = txtidletext1.Text;
            Properties.Settings.Default.IdleDisplayText2 = txtidletext2.Text;
            Properties.Settings.Default.EnablePoleDisplay = chkenablepoledisplay.Checked;
            Properties.Settings.Default.SecondDisplay = chkAdditionalDisplay.Checked;
            Properties.Settings.Default.DefaultCardType = txtcardType.Tag == null ? 0 : txtcardType.Tag.ToString().ToInt32();
            Properties.Settings.Default.ResetTockenNumberDaily = chkresetTockenNumber.Checked;
            Properties.Settings.Default.StartingTockenNumber = txtstartingTockenNumber.Text;
            Properties.Settings.Default.ShowSalesRateInProductButton = chkshowrateinProductButton.Checked;
            Properties.Settings.Default.ProductGroupFont = lblproductgroupFont.Font;
            Properties.Settings.Default.ProductGroupWidth = txtproductgroupWidth.Text.ToInt32();
            Properties.Settings.Default.ProductGroupHeight = txtproductgroupHeight.Text.ToInt32();
            Properties.Settings.Default.ProductFont = lblproductfont.Font;
            Properties.Settings.Default.ProductWidth = txtproductwidth.Text.ToInt32();
            Properties.Settings.Default.ProductHeight = txtproductheight.Text.ToInt32();
            Properties.Settings.Default.ProductBackColor = pnlProductBackColor.BackColor;
            Properties.Settings.Default.ProductGroupBackColor = pnlProductGroupBackColor.BackColor;
            Properties.Settings.Default.ProductForeColor = pnlProductForeColor.BackColor;
            Properties.Settings.Default.ProductGroupForeColor = pnlProductGroupForeColor.BackColor;
            Properties.Settings.Default.RoundedRadiusProduct = txtroundedRadiusProduct.Text.ToInt32();
            Properties.Settings.Default.RoundedRadiusProductGroup = txtroundedRadiusProductGroup.Text.ToInt32();
            Properties.Settings.Default.DefaultServerName = lblServerName.Text;
            Properties.Settings.Default.DefaultDatabaseName = lbldatabasename.Text;
            Properties.Settings.Default.hidekottypeselectioninkot = chkhidekottypeselection.Checked;
            Properties.Settings.Default.hidetableselectioninkot = chkhidetableselectioninkot.Checked;

            Properties.Settings.Default.WaiterFont = lblwaiterfont.Font;
            Properties.Settings.Default.WaiterWidth = txtwaiterwidth.Text.ToInt32();
            Properties.Settings.Default.WaiterHeight = txtwaiterheight.Text.ToInt32();
            Properties.Settings.Default.WaiterBackColor = pnlwaiterbackcolor.BackColor;
            Properties.Settings.Default.WaiterForeColor = pnlwaiterforecolor.BackColor;
            Properties.Settings.Default.UnitAndModifierSelectionInAddingItems = chkUnitAndModifierSelectionInAddingItems.Checked;
            Properties.Settings.Default.ServiceChargeAccount = txtserviceChargeAc.Tag.ToString().ToInt32();
            Properties.Settings.Default.PackingChargeAccount = txtpackingChargeAc.Tag.ToString().ToInt32();
            Properties.Settings.Default.DeliveryChargeAccount = txtdeliveryChargeAc.Tag.ToString().ToInt32();
            Properties.Settings.Default.ServiceChargePercentage = txtServiceChargePercentage.Value;
            Properties.Settings.Default.PackingChargePercentage = txtPackingChargePercentage.Value;
            Properties.Settings.Default.DeliveryChargePercentage = txtDeliveryChargePercentage.Value;
            Properties.Settings.Default.OrderPrinter = txtOrderPrint.Text;
            Properties.Settings.Default.ServiceProviderSelectiononMakeBill = chkserviceprovideronmakebill.Checked;

            Properties.Settings.Default.DineInPrintFile = txtdineinprintfile.Text;
            Properties.Settings.Default.TakeAwayPrintFile = txttakeawayprintfile.Text;
            Properties.Settings.Default.DeliveryPrintFile = txtdeliveryprintfile.Text;
            Properties.Settings.Default.DriveThruPrintFile = txtdrivethruprintfile.Text;
            Properties.Settings.Default.QuickServePrintFile = txtquickserveprintfile.Text;
            Properties.Settings.Default.Autoapplyservicecharge = chkautoapplyservicecharge.Checked;
            Properties.Settings.Default.paymentprintformat = txtpayment.Text;
            Properties.Settings.Default.orderprintformat = txtorderformat.Text;
            Properties.Settings.Default.TakeAwayWithoutOrder = chktakeawaywithoutorder.Checked;
            Properties.Settings.Default.DeliveryWithOutOrder = chkdeliverywithoutorder.Checked;
            Properties.Settings.Default.DriveThroughWithOutOrder = chkdrivethroughwithoutorder.Checked;
            Properties.Settings.Default.QuickServeWithOutOrder = chkquickservewithoutorder.Checked;
            Properties.Settings.Default.sendemailwhileclosingsession = chksendemailwhileclosingsession.Checked;
            Properties.Settings.Default.toemailaddress = txttoemail.Text;
            Properties.Settings.Default.showpaymentselectiononbilling = chkshowpaymentselectionwhilebilling.Checked;
            Properties.Settings.Default.defaultcardno = txtdefaultcardno.Text;
            Properties.Settings.Default.ClearAftercustomerBill = chkclearaftercustomerbill.Checked;
            Properties.Settings.Default.removesavingandupdatemessage = chkremovesavingandupdatemessageinkot.Checked;
            Properties.Settings.Default.SecondFullPrintTakeAway = chksecondfullprinttakeaway.Checked;
            Properties.Settings.Default.SecondFullPrintCreditorsOnly = chksecondfullprintcreditorsonly.Checked;
            Properties.Settings.Default.ProductionWhileSelling = chkProductionwhileselling.Checked;
            Properties.Settings.Default.KOTGridRowHeight = txtkotgridrowheight.Text.ToInt32();
            Properties.Settings.Default.AdminPrivilegeRemoveItem = chkadminprevilegeremoveItem.Checked;
            Properties.Settings.Default.AdminPrivilegeCancelFullOrder = chkcancelfullitem.Checked;
            Properties.Settings.Default.AdminPrivilegeCancelItem = chkcancelitem.Checked;
            Properties.Settings.Default.AdminPrivilegeDeleteBill = chkdeletebill.Checked;
            Properties.Settings.Default.OrderPrintInDirectBill = chkorderprintindirectbill.Checked;
            Properties.Settings.Default.SecondfullprintDineIn = chksecondfullprintdinein.Checked;
            Properties.Settings.Default.BillPrintInDirectBill = chkBillprintinDirectBill.Checked;
            Properties.Settings.Default.GroupHirarchy = chkgrouphirarchy.Checked;
            Properties.Settings.Default.ComplimentaryAccount = txtcomplimentary.Tag==null?0:txtcomplimentary.Tag.ToString().ToInt32();
            Properties.Settings.Default.Save();
    
            Common.SaveGlobalSettings(ENANISettings.KOTTypewiseRateSelection, chkkottypewiseRate.Checked);
            Common.SaveGlobalSettings(ENANISettings.GenerateQrCodeWhilePrinting, chkqrcodeprint.Checked);
            Common.SaveGlobalSettings(ENANISettings.SessionManagement, chksessionmanagement.Checked);
            Common.SaveGlobalSettings(ENANISettings.OpeningCashBalanceWhileLogin, chkopeningcashwhilelogin.Checked);

            string sql = @"update TB_RMS_APISettings  set DefaultDepoID=" + txtdepo.Tag.ToString()
                + ",GroupingType=" + Properties.Settings.Default.GroupingType
                + ",StartingTockenNumber='" + txtstartingTockenNumber.Text + @"'";
               sql=sql  + ", ResetTockenNumberDaily = " + (chkresetTockenNumber.Checked ? 1 : 0)
                + ",GroupwisePrint=" + (chkGroupWisePrinting.Checked ? 1 : 0)
                + ",AdminPrivilegeCancelItem=" + (chkcancelitem.Checked ? 1 : 0)
                + ",AdminPrivilegeRemovelItem=" + (chkadminprevilegeremoveItem.Checked ? 1 : 0)
                + ",OrderPrinter='" + Properties.Settings.Default.OrderPrinter + @"'"
            + ",SecondPrinter='" + Properties.Settings.Default.SecondPrinter + @"'";
            sql = sql + ",orderprintformat='" + Properties.Settings.Default.orderprintformat + @"'";
             sql=sql    + @",CurrentFinancialPeriodID=" + Common.iCurrentFinancialPeriodID
                + ",CurrentBranchID=" + Common.iCurrentBranchID;
            sql = sql + ",DineInPrintFormat='" + Properties.Settings.Default.DineInPrintFile + @"'";
            sql = sql + ",TakeAwayPrintFormat='" + Properties.Settings.Default.TakeAwayPrintFile + @"'";
            sql = sql + ",DineInPrinter='" + Properties.Settings.Default.DineinPrinter + @"'";
            sql = sql + ",SecondFullPrintTakeAway=" + (chksecondfullprinttakeaway.Checked ? 1 : 0);
            sql = sql + ",SecondFullPrintCreditorsOnly=" + (chksecondfullprintcreditorsonly.Checked ? 1 : 0);
            sql = sql + ",TakeAwayPrinter='" + Properties.Settings.Default.TakeAwayPrinter + @"'";



            DbHelper.ExecuteNonQuery(sql);


            Common.LoadANISettings();
        }
        private void btnFindDepot_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Branch where FK_BranchType=" + (int)ENMVBranchType.Depot + " order by name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtdepo.Text = frm.sSelectedName;
                txtdepo.Tag = frm.iSelectedID;
            }
            
        }

        private void btnFindWaiter_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Employee where FK_MVEmployeeTypeID=686 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtwaiter.Text = frm.sSelectedName;
                txtwaiter.Tag = frm.iSelectedID;
            }
        }

        private void btnFindSalesAccount_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.Sales + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtsalesaccount.Text = frm.sSelectedName;
                txtsalesaccount.Tag = frm.iSelectedID;
            }
        }

        private void btnFindCashAccount_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.CashinHand + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtcashaccount.Text = frm.sSelectedName;
                txtcashaccount.Tag = frm.iSelectedID;
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveSettings();
            AnimatedMsgBox.Show("Settings Saved!", "RMS");
            this.DialogResult = DialogResult.OK;
        }

        private void btnfindBankAccount_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.Banks + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtbankaccount.Text = frm.sSelectedName;
                txtbankaccount.Tag = frm.iSelectedID;
            }
        }

        private void SettingsView_Load(object sender, EventArgs e)
        {
            ReloadSettings();
        }

        private void lbltablefont_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();

            if (fnt.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lbltablefont.Font = fnt.Font;
            }
        }

        private void pnltableFloorColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        

        private void pnltableFloorColor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlfloorforecolor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void btndefaultflor_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_RMS_Floor order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtdefaultfloor.Text = frm.sSelectedName;
                txtdefaultfloor.Tag = frm.iSelectedID;
            }
        }

        private void btnSalesType_Click(object sender, EventArgs e)
        {
            string sql = " select id, Name from TB_ADM_MasterValue where FK_MasterTypeID =" + (int)ENMasterTypeT4.MTSalesType;
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtsalestype.Text = frm.sSelectedName;
                txtsalestype.Tag = frm.iSelectedID;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnkottype_Click(object sender, EventArgs e)
        {
            string sql = " select id, Name from TB_ADM_MasterValue where FK_MasterTypeID =" + (int)ENMasterTypeT4.KOTType;
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtkottype.Text = frm.sSelectedName;
                txtkottype.Tag = frm.iSelectedID;
            }
        }

        private void btnGroupPrinterMapping_Click(object sender, EventArgs e)
        {
            GroupPrinterMappingView frm = new GroupPrinterMappingView();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClearDineIn_Click(object sender, EventArgs e)
        {
            Control ctrl = (Control)sender;
            switch(ctrl.Name)
            {
                case "btnClearDineIn":
                    txtdineinprinter.Text = "";
                    break;
                case "btnClearTakeAway":
                    txttakeawayprinter.Text = "";
                    break;
                case "btnClearDelivery":
                    txtdeliveryprinter.Text = "";
                    break;
                case "btnClearDriveThru":
                    txtdrivethruprinter.Text = "";
                    break;
                case "btnClearQuickServe":
                    txtquickserverPrinter.Text = "";
                    break;
            }
            
        }

        private void btnFindDineIn_Click(object sender, EventArgs e)
        {
            DataTable Dt = new DataTable();
            DataColumn dcID = new DataColumn("Id");
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcID); Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Id"] = printer;
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            CommonSearchView frm = new CommonSearchView("", "Printer Name", Dt);
            if (frm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Control ctrl = (Control)sender;
                switch (ctrl.Name)
                {
                    case "btnFindDineIn":
                        txtdineinprinter.Text = frm.sSelectedName;
                        break;
                    case "btnFindTakeAway":
                        txttakeawayprinter.Text = frm.sSelectedName;
                        break;
                    case "btnFindDelivery":
                        txtdeliveryprinter.Text = frm.sSelectedName;
                        break;
                    case "btnFindDriveThru":
                        txtdrivethruprinter.Text = frm.sSelectedName;
                        break;
                    case "btnFindQuickServe":
                        txtquickserverPrinter.Text = frm.sSelectedName;
                        break;
                }
            }
        }

        private void pnlNewOrderColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if(dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlPrinteditemcolor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlcancelleditemcolor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void btnFindCardType_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_MasterValue where FK_MasterTypeID=" + (int)ENMasterTypeT4.CardTypes;
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtcardType.Text = frm.sSelectedName;
                txtcardType.Tag = frm.iSelectedID;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TypeMultiRateMappView frm = new TypeMultiRateMappView();
            frm.ShowDialog();
        }

        private void btnuserwisemenu_Click(object sender, EventArgs e)
        {
            UserwiseMenuView frm = new UserwiseMenuView();
            frm.ShowDialog();
        }

        private void btnclearwaiter_Click(object sender, EventArgs e)
        {
            txtwaiter.Tag = "";
            txtwaiter.Text = "";
        }

        private void btncleardepo_Click(object sender, EventArgs e)
        {
            txtdepo.Tag = "";
            txtdepo.Text = "";
        }

        private void btnclearsalesaccount_Click(object sender, EventArgs e)
        {
            txtsalesaccount.Tag = "";
            txtsalesaccount.Text = "";

        }

        private void btnclearcashaccount_Click(object sender, EventArgs e)
        {
            txtcashaccount.Text = "";
            txtcashaccount.Tag = "";

        }

        private void btnclearbankaccount_Click(object sender, EventArgs e)
        {
            txtbankaccount.Tag = "";
            txtbankaccount.Text = "";

        }

        private void btncleardefaultfloor_Click(object sender, EventArgs e)
        {
            txtdefaultfloor.Tag = "";
            txtdefaultfloor.Text = "";

        }

        private void btnclearsalestype_Click(object sender, EventArgs e)
        {
            txtsalestype.Tag = "";
            txtsalestype.Text = "";
        }

        private void btnclearkottype_Click(object sender, EventArgs e)
        {
            txtkottype.Text = "";
            txtkottype.Tag = "";
        }

        private void btnclearcardtype_Click(object sender, EventArgs e)
        {
            txtcardType.Text = "";
            txtcardType.Tag = "";
        }

        private void chkGroupWisePrinting_CheckedChanged(object sender, EventArgs e)
        {
            skyGroupBox2.Enabled = chkGroupWisePrinting.Checked;
        }

        private void btnServiceProviders_Click(object sender, EventArgs e)
        {
            ServiceProvidersView frm = new ServiceProvidersView();
            frm.ShowDialog();
        }

        private void lblproductgroupFont_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            fnt.Font = lblproductgroupFont.Font;
            if (fnt.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lblproductgroupFont.Font = fnt.Font;
            }
        }

        private void lblproductfont_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            fnt.Font = lblproductfont.Font;
            if (fnt.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lblproductfont.Font = fnt.Font;
            }
        }

        private void pnlProductGroupBackColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlProductGroupForeColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlProductBackColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlProductForeColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void btnSelectDb_Click(object sender, EventArgs e)
        {
            OpenCompanyView frm = new OpenCompanyView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblServerName.Text = frm.selectedServerName;
                lbldatabasename.Text = frm.selectedDatabaseName;
            }
        }

        private void btnClearDb_Click(object sender, EventArgs e)
        {
            lblServerName.Text = "";
            lbldatabasename.Text = "";
        }

        private void lblwaiterfont_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            fnt.Font = lblwaiterfont.Font;
            if (fnt.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lblwaiterfont.Font = fnt.Font;
            }
        }

        private void pnlProductGroupBackColor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlwaiterbackcolor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void pnlwaiterforecolor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                (sender as Panel).BackColor = dlg.Color;
            }
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void chkUnitAndModifierSelectionInAddingItems_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkAdditionalDisplay_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void chkshowrateinProductButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label43_Click(object sender, EventArgs e)
        {

        }

        private void chkhidekottypeselection_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label60_Click(object sender, EventArgs e)
        {

        }

        private void chkhidetableselectioninkot_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label59_Click(object sender, EventArgs e)
        {

        }

        private void chkinclusiveRate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void chkproductimageinPOS_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void chkprintPreview_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnFindSrvAc_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.IndirectExpenses + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtserviceChargeAc.Text = frm.sSelectedName;
                txtserviceChargeAc.Tag = frm.iSelectedID;
            }
        }

        private void btnFindPackingAc_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.IndirectExpenses + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtpackingChargeAc.Text = frm.sSelectedName;
                txtpackingChargeAc.Tag = frm.iSelectedID;
            }
        }

        private void btnDeliveryAc_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.IndirectExpenses + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtdeliveryChargeAc.Text = frm.sSelectedName;
                txtdeliveryChargeAc.Tag = frm.iSelectedID;
            }
        }

        private void btnClearSrvAc_Click(object sender, EventArgs e)
        {
            txtserviceChargeAc.Text = "";
            txtserviceChargeAc.Tag = "";
        }

        private void btnClearPackAc_Click(object sender, EventArgs e)
        {
            txtpackingChargeAc.Text = "";
            txtpackingChargeAc.Tag = "";
        }

        private void btnClearDelivAc_Click(object sender, EventArgs e)
        {
            txtdeliveryChargeAc.Text = "";
            txtdeliveryChargeAc.Tag = "";
        }

        private void btnFindOrder_Click(object sender, EventArgs e)
        {
            DataTable Dt = new DataTable();
            DataColumn dcID = new DataColumn("Id");
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcID); Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Id"] = printer;
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            CommonSearchView frm = new CommonSearchView("", "Printer Name", Dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtOrderPrint.Text = frm.sSelectedName;
                txtOrderPrint.Tag = frm.iSelectedID;
            }
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            txtOrderPrint.Tag = "";
            txtOrderPrint.Text = "";
        }

        private void btnResizeProductImages_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string sql = @"select p.id  from TB_ADM_Product p
                where p.MenuItem = 1 and p.Status = 1 ";
            DataTable dtProduct = new DataTable();
            dtProduct = DbHelper.FillData(sql);
            int iProductID = 0;
            byte[] imagedata = null;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = dtProduct.Rows.Count;
            progressBar1.Value = 0;
            int i = 1;
            object objImg=null;
            foreach (DataRow drow in dtProduct.Rows)
            {
                iProductID = drow["id"].ToString().ToInt32();
                sql = "select ProductImage from TB_ADM_ProductVRL where FK_ProductID=" + iProductID;
                objImg = DbHelper.ExecuteScalar(sql);
                if (objImg != DBNull.Value)
                {
                    imagedata = null;
                    byte[] objprdImage = (byte[])objImg;
                    Bitmap _bitmap =new Bitmap( Common.byteArrayToImage(objprdImage));
                    Size sourceSize = _bitmap.Size;
                    Size destSize = ResizeKeepAspect(sourceSize, 250, 250, false);
                    Bitmap resizedBitmap = new Bitmap(_bitmap, destSize);
                    imagedata = Common.imageToByteArray(resizedBitmap);
                    
                    using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                    {
                        conn.Open();
                        try
                        {
                            SqlCommand cmd = new SqlCommand();
                            sql = "update TB_ADM_ProductVRL set ProductImage=@img where FK_ProductID=" + iProductID;
                            cmd.Connection = conn;
                            cmd.CommandText = sql; cmd.CommandTimeout = 0; cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Add("@img", SqlDbType.Image);
                            cmd.Parameters["@img"].Value = imagedata;
                            cmd.ExecuteNonQuery();
                        }
                        catch(Exception ex)
                        {

                        }
                        finally
                        {
                            conn.Close();
                        }
                    }

                }
                
                progressBar1.Value = i;
                i++;
                GC.Collect();
                Application.DoEvents();
                

            }
            AnimatedMsgBox.Show("All Products Resized...");
            this.Cursor = Cursors.Default;
        }

        private void btnCreteNewDineIn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtdineinprintfile.Text = saveDlg.FileName;
            }
        }
        private bool OpenReportFile(string sFileName, bool blnWaitForExit)
        {
             process = new Process();
            if (blnWaitForExit)
            {
                process.Exited -= new EventHandler(process_Exited);
                process.Exited += new EventHandler(process_Exited);
            }
           string sProgramFiles;
                if (IntPtr.Size == 8)
                {
                    sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
                }
                else
                {
                    sProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                }
                if (!File.Exists(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe"))
                {
                    AnimatedMsgBox.Show("Report Builder Not Installed Please Contact Administrator");
                    return false;
                }
                ProcessStartInfo startInfo = new ProcessStartInfo(sProgramFiles + "\\Microsoft SQL Server\\Report Builder 2.0\\MSReportBuilder.exe", "\"" + sFileName + "\"");
                process.StartInfo = startInfo;
                process.Start();
                process.WaitForExit();
                
                
            
         
            return true;
        }

        void process_Exited(object sender, EventArgs e)
        {
           
        }

        private void btnCreateNewTakeAway_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txttakeawayprintfile.Text = saveDlg.FileName;
            }
        }

        private void btnCreateNewDelivery_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtdeliveryprintfile.Text = saveDlg.FileName;
            }
        }

        private void btnCreateNewDriveThru_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtdrivethruprintfile.Text = saveDlg.FileName;
            }
        }

        private void btnCreateNewQuickServe_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtquickserveprintfile.Text = saveDlg.FileName;
            }
        }

        private void btnSetFormatDineIn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title ="Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
               txtdineinprintfile.Text = openDlg.FileName;
            }
        }

        private void btnSetFormatTakeAway_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txttakeawayprintfile.Text = openDlg.FileName;
            }
        }

        private void btnSetFormatDelivery_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txtdeliveryprintfile.Text = openDlg.FileName;
            }
        }

        private void btnSetFormatDriveThru_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txtdrivethruprintfile.Text = openDlg.FileName;
            }
        }

        private void btnSetFormatQuickServe_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txtquickserveprintfile.Text = openDlg.FileName;
            }
        }

        private void btnClearDineInPrintFile_Click(object sender, EventArgs e)
        {
            txtdineinprintfile.Text = "";
        }

        private void btnClearTakeawayPrintFile_Click(object sender, EventArgs e)
        {
            txttakeawayprintfile.Text = "";
        }

        private void btnClearDeliveryPrintFile_Click(object sender, EventArgs e)
        {
            txtdeliveryprintfile.Text = "";
        }

        private void btnClearDriveThruPrintFile_Click(object sender, EventArgs e)
        {
            txtdrivethruprintfile.Text = "";
        }

        private void btnClearQuickServePrintFile_Click(object sender, EventArgs e)
        {
            txtquickserveprintfile.Text = "";
        }

        private void btnResizeFloorImage_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string sql = @"select id,floorImage  from TB_RMS_Floor ";

            DataTable dtFloor = new DataTable();
            dtFloor = DbHelper.FillData(sql);
            int ifloorID = 0;
            byte[] imagedata = null;
            progressBar2.Minimum = 0;
            progressBar2.Maximum = dtFloor.Rows.Count;
            progressBar2.Value = 0;
            int i = 1;
            object objImg = null;
            foreach (DataRow drow in dtFloor.Rows)
            {
                ifloorID = drow["id"].ToString().ToInt32();
                if (drow["floorImage"] != DBNull.Value)
                {
                    imagedata = null;
                    byte[] objfloorImage = (byte[])drow["floorImage"];
                    Bitmap _bitmap = new Bitmap(Common.byteArrayToImage(objfloorImage));
                    Size sourceSize = _bitmap.Size;
                    Size destSize = ResizeKeepAspect(sourceSize, 300, 300, false);
                    Bitmap resizedBitmap = new Bitmap(_bitmap, destSize);
                    imagedata = Common.imageToByteArray(resizedBitmap);

                    using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                    {
                        conn.Open();
                        try
                        {
                            SqlCommand cmd = new SqlCommand();
                            sql = "update TB_RMS_Floor set floorImage=@img where id=" + ifloorID;
                            cmd.Connection = conn;
                            cmd.CommandText = sql; cmd.CommandTimeout = 0; cmd.CommandType = CommandType.Text;
                            cmd.Parameters.Add("@img", SqlDbType.Image);
                            cmd.Parameters["@img"].Value = imagedata;
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {

                        }
                        finally
                        {
                            conn.Close();
                        }
                    }

                }

                progressBar2.Value = i;
                i++;
                GC.Collect();
                Application.DoEvents();


            }
            AnimatedMsgBox.Show("All Floor image Resized...");
            this.Cursor = Cursors.Default;
        }

        private void btnnewpay_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtpayment.Text = saveDlg.FileName;
            }
        }

        private void btnsetformat_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txtpayment.Text = openDlg.FileName;
            }
        }

        private void btnclearpay_Click(object sender, EventArgs e)
        {
            txtpayment.Text = "";
        }

        private void btnneworderformat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.InitialDirectory = @"D:\";
            saveDlg.Title = "Create New";
            saveDlg.DefaultExt = "rdlc";
            saveDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            saveDlg.FilterIndex = 2;
            saveDlg.RestoreDirectory = true;
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                string sMasFilePath = Application.StartupPath + "\\RMS.Reports\\BillPrint.rdlc";
                File.Copy(sMasFilePath, saveDlg.FileName);
                if (!OpenReportFile(saveDlg.FileName, true))
                {
                    return;
                }
                txtorderformat.Text = saveDlg.FileName;
            }
        }

        private void btnsetorderformat_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                txtorderformat.Text = openDlg.FileName;
            }
        }

        private void btnopenorderformat_Click(object sender, EventArgs e)
        {

        }

        private void btnopenpayment_Click(object sender, EventArgs e)
        {

        }

        private void btnopendinein_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.InitialDirectory = @"D:\";
            openDlg.Title = "Report Files";
            openDlg.CheckFileExists = true;
            openDlg.CheckPathExists = true;
            openDlg.DefaultExt = "rdlc";
            openDlg.Filter = "rdlc files (*.rdlc)|*.rdlc";
            openDlg.FilterIndex = 2;
            openDlg.RestoreDirectory = true;
            openDlg.ReadOnlyChecked = true;
            openDlg.ShowReadOnly = true;
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                if (!OpenReportFile(openDlg.FileName, true))
                {
                    return;
                }
                
            }
        }

        private void btnclearorderformat_Click(object sender, EventArgs e)
        {
            txtorderformat.Text = "";
        }

        private void btnfindsecond_Click(object sender, EventArgs e)
        {
            DataTable Dt = new DataTable();
            DataColumn dcID = new DataColumn("Id");
            DataColumn dcName = new DataColumn("Name");
            Dt.Columns.Add(dcID); Dt.Columns.Add(dcName);
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                DataRow newRow = Dt.NewRow();
                newRow["Id"] = printer;
                newRow["Name"] = printer;
                Dt.Rows.Add(newRow);
            }
            CommonSearchView frm = new CommonSearchView("", "Printer Name", Dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtsecondprinter.Text = frm.sSelectedName;
                txtsecondprinter.Tag = frm.iSelectedID;
            }
        }

        private void btnclearsecond_Click(object sender, EventArgs e)
        {
            txtsecondprinter.Tag = "";
            txtsecondprinter.Text = "";
        }

        private void btnFindComplimentary_Click(object sender, EventArgs e)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.DiscountGiven + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtcomplimentary.Text = frm.sSelectedName;
                txtcomplimentary.Tag = frm.iSelectedID;
            }
        }

        private void btnClearComplimentary_Click(object sender, EventArgs e)
        {
            txtcomplimentary.Text = "";
            txtcomplimentary.Tag = "";
        }

        private void btnWeighScaleSettings_Click(object sender, EventArgs e)
        {
            WeighScaleSettingView frm = new WeighScaleSettingView();
            frm.ShowDialog();
            
            
        }

        private void btnProductGroupModifiers_Click(object sender, EventArgs e)
        {
            ProductGroupModifierView frm = new ProductGroupModifierView();
            frm.ShowDialog();
        }
    }
}
