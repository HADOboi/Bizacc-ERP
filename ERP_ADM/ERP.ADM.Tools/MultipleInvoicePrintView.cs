using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using LocalORM;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace atACC.ADM.Tools
{
    public partial class MultipleInvoicePrintView : BFormBase
    {
        #region Private Variables
        bool blnStop = false;
        ANIHelper _anihelper;
        SqlHelper _sqlHelper;
        List<AccountLedger> entCashorParties;
        string _ExportPath = Application.StartupPath + "\\ExportPDF\\";
        #endregion

        #region Constructor
        public MultipleInvoicePrintView()
        {
            InitializeComponent();
            _anihelper = new ANIHelper();
            _sqlHelper = new SqlHelper();
            dtFromDate.Value = DateTime.Now;
            dtToDate.Value = DateTime.Now;
            chkPrintPreview.Checked = GlobalFunctions.blnPrintPreview;
            PopulateCombo();
            CreateExportPath();
        }
        #endregion

        #region Private Methods
        private void PopulateCombo()
        {
            using(atACCContextEntities db=atContext.CreateContext())
            {
                if (radSales.Checked || radSalesEstimation.Checked || radSalesOrder.Checked || radDeliveryNote.Checked)
                {
                    entCashorParties = _anihelper.GetCashorPartyEntity(db);
                }
                else
                {
                    entCashorParties = _anihelper.GetCashorSuppierEntity(db);
                }
            }
            cmbSupplierParty.ValueMember = "id";
            cmbSupplierParty.DisplayMember = "LedgerName";
            cmbSupplierParty.DataSource = entCashorParties;
            

        }
        private void CreateExportPath()
        {
            if(!Directory.Exists(_ExportPath))
                Directory.CreateDirectory(_ExportPath);
        }
        private void SaveInvoices(ENMVMTTransactionType _transType)
        {
            btnStart.Enabled = false;
            int iPartyID = 0;
            List<MultiPrintClass> entVouchers = new List<MultiPrintClass>();
            _sqlHelper = new SqlHelper();
            string spName="";
            List<SqlParameter> _sqlParameters=new List<SqlParameter>();
            _sqlParameters.Add(new SqlParameter("FromDate", dtFromDate.Value));
            _sqlParameters.Add(new SqlParameter("ToDate", dtToDate.Value));
            if (chkAll.Checked)
            {
                _sqlParameters.Add(new SqlParameter("Party", iPartyID));
            }
            else
            {
                if (cmbSupplierParty.SelectedValue == null)
                {
                    errPrvdr.SetError(cmbSupplierParty, MessageKeys.MsgCashorPartyMustBeSelected);
                    return;
                }
                 iPartyID=cmbSupplierParty.SelectedValue.ToString().ToInt32();
                 _sqlParameters.Add(new SqlParameter("Party", iPartyID));
            }
           
            _sqlParameters.Add(new SqlParameter("VNoFrom", txtFrom.Text.ToInt32()));
            _sqlParameters.Add(new SqlParameter("VNoTo", txtTo.Text.ToInt32()));
            _sqlParameters.Add(new SqlParameter("AlphaPart", txtAlphaPart.Text));
             
            DataSet dsResult = new DataSet();
            switch(_transType)
            {
                case ENMVMTTransactionType.Sales:
                    spName = "SP_GetSalesVouchers";
                    break;
                case ENMVMTTransactionType.SalesEstimation:
                    spName = "SP_GetSalesEstimationVouchers";
                    break;
                case ENMVMTTransactionType.SalesOrder:
                    spName = "SP_GetSalesOrderVouchers";
                    break;
                case ENMVMTTransactionType.DeliveryNote:
                    spName = "SP_GetDeliveryNoteVouchers";
                    break;
                case ENMVMTTransactionType.Purchase:
                    spName = "SP_GetPurchaseVouchers";
                    break;
                case ENMVMTTransactionType.PurchaseEstimation:
                    spName = "SP_GetPurchaseEstimationVouchers";
                    break;
                case ENMVMTTransactionType.PurchaseOrder:
                    spName = "SP_GetPurchaseOrderVouchers";
                    break;
                case ENMVMTTransactionType.MaterialReceipt:
                    spName = "SP_GetMaterialReceiptVouchers";
                    break;
            }
            dsResult= _sqlHelper.ExecuteProcedure(spName, _sqlParameters);
            entVouchers = dsResult.Tables[0].AsEnumerable().Select(x => new MultiPrintClass
            {
                id=x["id"].ToString().ToInt32()
                ,VoucherNo=x["VoucherNo"].ToString()
                ,Type=x["Type"].ToString().ToInt32()
                ,PartyName = x["LedgerName"].ToString()
            }).ToList();
            if (entVouchers.Count == 0) 
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint);
                btnStart.Enabled = true;
                return; 
            }

            lblUpdateCap.Text = MessageKeys.MsgProcessingStarted;
                lblUpdateStatus.Text = "0";
                pbar.Value = 0;
                pbar.Maximum = entVouchers.Count-1;
                int i = 0;
            string sExportPath = "";
            string sExportOutputFile = "";
            if (chkExportPDF.Checked)
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Title = "Save Vouchers PDF";
                    dlg.Filter = "PDF Files (*.pdf)|*.pdf";
                    dlg.DefaultExt = "pdf";
                    dlg.AddExtension = true;
                    
                    if (dlg.ShowDialog() == DialogResult.OK)
                        sExportOutputFile = dlg.FileName;
                    else
                        return;
                }
                foreach (var fileName in Directory.GetFiles(_ExportPath))
                {
                    File.Delete(fileName);
                }
                chkPrintPreview.Checked = true;
            }
            foreach (MultiPrintClass _voucher in entVouchers)
            {
                if (chkExportPDF.Checked)
                {
                    sExportPath = _ExportPath + _voucher.id.ToString("0000000000") + ".pdf";
                }
                    PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                    switch (_transType)
                    {
                        case ENMVMTTransactionType.Sales:
                            printInvoice.PrintOut(MessageKeys.MsgSalesInvoice, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.SalesEstimation:
                            printInvoice.PrintOut(MessageKeys.MsgSalesEstimation, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.SalesOrder:
                            printInvoice.PrintOut(MessageKeys.MsgSalesOrder, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.DeliveryNote:
                            printInvoice.PrintOut(MessageKeys.MsgDeliveryNote, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.Purchase:
                            printInvoice.PrintOut(MessageKeys.MsgPurchaseInvoice, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.PurchaseEstimation:
                            printInvoice.PrintOut(MessageKeys.MsgPurchaseEstimation, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.PurchaseOrder:
                            printInvoice.PrintOut(MessageKeys.MsgPurchaseOrder, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                        case ENMVMTTransactionType.MaterialReceipt:
                            printInvoice.PrintOut(MessageKeys.MsgMaterialReceipt, _voucher.id, _voucher.Type.ToInt32(), chkPrintPreview.Checked, sExportPath, 0, _voucher.PartyName);
                            break;
                    }
                    Application.DoEvents();
                    if (blnStop)
                    {
                        lblUpdateCap.Text = MessageKeys.MsgVoucherCancelled;
                        pbar.Value = 0;
                        blnStop = false;
                        lblUpdateStatus.Text = "0";
                        return;
                    }
                    lblUpdateCap.Text =  MessageKeys.MsgSavingVoucherNo+" :" + _voucher.VoucherNo;
                    pbar.Value = i;
                    lblUpdateStatus.Text = i.ToString() + " of " + pbar.Maximum;
                    i++;
                }
            if (chkExportPDF.Checked)
            {
                lblUpdateStatus.Text = "Merging PDF documents";
                string[] inputFiles = Directory.GetFiles(_ExportPath);
                MergePDFs(sExportOutputFile, inputFiles);
            }
                btnStart.Enabled = true;
            lblUpdateCap.Text = "";
            lblUpdateStatus.Text = entVouchers.Count.ToString() + " Vouchers " + (chkExportPDF.Checked ? "Exported" : "Printed");
            gbBody.Refresh();
        }
        private void MergePDFs(string outputFile, string[] inputFiles)
        {
            PdfDocument output = new PdfDocument();

            List<PdfDocument> sources =
                new List<PdfDocument>();

            try
            {
                foreach (string file in inputFiles)
                {
                    PdfDocument input =
                        PdfReader.Open(file, PdfDocumentOpenMode.Import);

                    sources.Add(input);

                    for (int i = 0; i < input.PageCount; i++)
                    {
                        output.AddPage(input.Pages[i]);
                    }
                }

                output.Save(outputFile);
            }
            finally
            {
                output.Close();

                foreach (PdfDocument doc in sources)
                    doc.Close();
            }
        }
        #endregion

        #region Form Events
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (radSales.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.Sales);
            }
            else if (radSalesEstimation.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.SalesEstimation);
            }
            else if (radSalesOrder.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.SalesOrder);
            }
            else if (radDeliveryNote.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.DeliveryNote);
            }
            else if (radPurchase.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.Purchase);
            }
            else if (radPurchaseEstimation.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.PurchaseEstimation);
            }
            else if (radPurchaseOrder.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.PurchaseOrder);
            }
            else if (radMR.Checked)
            {
                SaveInvoices(ENMVMTTransactionType.MaterialReceipt);
            }
        }
        private void radSalesEstimation_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radSalesOrder_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radDeliveryNote_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radPurchase_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radPurchaseEstimation_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radPurchaseOrder_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void radMR_CheckedChanged(object sender, EventArgs e)
        {
            PopulateCombo();
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            blnStop = true;
            btnStart.Enabled = true;
        }
        #endregion
    }
}
