using System;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x0200001E RID: 30
	internal class FinalizeSignDocumentMiddleware : BaseMiddleware
	{
        // Token: 0x0600008C RID: 140 RVA: 0x00004BA4 File Offset: 0x00002DA4
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Finalize Sign Document");
            eInvoiceData.Steps.Add(result);
            try
            {
                SharedUtilities.SetNodeValue(eInvoiceData.EInvoice, ConfigurationManager.QR_CODE_XPATH, eInvoiceData.GeneratedQR);
                FinalizeSignDocument(eInvoiceData.EInvoice);
                eInvoiceData.EInvoice.InnerXml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + eInvoiceData.EInvoice.InnerXml;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Finalizing Sign Document");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private void FinalizeSignDocument(XmlDocument xmlDocument)
        {
            RemoveWhiteSpacesFromUBLTag(xmlDocument, uBLExtensionsNewRow: false);
            RemoveWhiteSpacesFromSignatureTag(xmlDocument, SignatureNewRow: false);
        }

        private void RemoveWhiteSpacesFromUBLTag(XmlDocument xmlDocument, bool uBLExtensionsNewRow)
        {
            if (uBLExtensionsNewRow)
            {
                xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions>\r\n", "</ext:UBLExtensions>");
            }
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions>            ", "</ext:UBLExtensions>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions>    ", "</ext:UBLExtensions>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions>   ", "</ext:UBLExtensions>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions>  ", "</ext:UBLExtensions>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ext:UBLExtensions> ", "</ext:UBLExtensions>");
        }

        private void RemoveWhiteSpacesFromSignatureTag(XmlDocument xmlDocument, bool SignatureNewRow)
        {
            if (SignatureNewRow)
            {
                xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature>\r\n", "</ds:Signature>");
            }
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature>            ", "</ds:Signature>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature>    ", "</ds:Signature>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature>   ", "</ds:Signature>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature>  ", "</ds:Signature>");
            xmlDocument.InnerXml = xmlDocument.InnerXml.Replace("</ds:Signature> ", "</ds:Signature>");
        }
    }
}
