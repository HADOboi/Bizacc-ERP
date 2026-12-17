using System;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000026 RID: 38
	internal class TransformXMLResultMiddleware : BaseMiddleware
	{
        // Token: 0x060000AA RID: 170 RVA: 0x000058F8 File Offset: 0x00003AF8
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Transform Xml Result");
            eInvoiceData.Steps.Add(result);
            try
            {
                string transformedXml = (result.ResultedValue = TransformXML(eInvoiceData.EInvoice.OuterXml));
                eInvoiceData.EInvoice.LoadXml(transformedXml);
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Transforming Xml Result");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private string TransformXML(string xmlContent)
        {
            string resultXML;
            try
            {
                resultXML = SharedUtilities.ApplyXSLT(xmlContent, ConfigurationManager.Remove_Elements, indent: true);
            }
            catch (Exception ex6)
            {
                throw new Exception("[Error] in removing elements.", ex6);
            }
            try
            {
                resultXML = SharedUtilities.ApplyXSLT(resultXML, ConfigurationManager.Add_UBL_Element, indent: true);
            }
            catch (Exception ex7)
            {
                throw new Exception("[Error] in adding UBL elements.", ex7);
            }
            try
            {
                resultXML = resultXML.Replace("UBL-TO-BE-REPLACED", ConfigurationManager.UBL_File);
            }
            catch (Exception ex5)
            {
                throw new Exception("[Error] in replacing UBL elements.", ex5);
            }
            try
            {
                resultXML = SharedUtilities.ApplyXSLT(resultXML, ConfigurationManager.Add_QR_Element, indent: true);
            }
            catch (Exception ex4)
            {
                throw new Exception("[Error] in adding QR elements.", ex4);
            }
            try
            {
                resultXML = resultXML.Replace("QR-TO-BE-REPLACED", ConfigurationManager.QR_XML_File);
            }
            catch (Exception ex3)
            {
                throw new Exception("[Error] in replacing QR elements.", ex3);
            }
            try
            {
                resultXML = SharedUtilities.ApplyXSLT(resultXML, ConfigurationManager.Add_Signature_Element, indent: true);
            }
            catch (Exception ex2)
            {
                throw new Exception("[Error] in adding signature elements.", ex2);
            }
            try
            {
                return resultXML.Replace("SIGN-TO-BE-REPLACED", ConfigurationManager.Signature_File);
            }
            catch (Exception ex)
            {
                throw new Exception("[Error] in replacing signature elements.", ex);
            }
        }
    }
}
