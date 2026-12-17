using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x0200001F RID: 31
	internal class GenerateHashMiddleware : BaseMiddleware
	{
        // Token: 0x06000091 RID: 145 RVA: 0x00004DC8 File Offset: 0x00002FC8
        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Generate EInvoice Hash");
            eInvoiceData.Steps.Add(result);
            try
            {
                string transformedInvoice = TransformByApplyingXSLT(eInvoiceData);
                string hash = (result.ResultedValue = CreateHash(transformedInvoice));
                eInvoiceData.GeneratedHash = hash;
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Generating EInvoice Hash");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private string TransformByApplyingXSLT(EInvoiceData eInvoiceData)
        {
            //mts
            File.WriteAllText("invxstltransformed.xml", SharedUtilities.ApplyXSLT(eInvoiceData.EInvoice.OuterXml, ConfigurationManager.Invoice_XSL_File_For_Hashing, indent: false));
            return SharedUtilities.ApplyXSLT(eInvoiceData.EInvoice.OuterXml, ConfigurationManager.Invoice_XSL_File_For_Hashing, indent: false);
        }

        private string CreateHash(string value)
        {
            using MemoryStream msIn = new MemoryStream(Encoding.UTF8.GetBytes(value));
            XmlDsigC14NTransform xmlDsigC14NTransform = new XmlDsigC14NTransform(includeComments: false);
            xmlDsigC14NTransform.LoadInput(msIn);
            MemoryStream o = xmlDsigC14NTransform.GetOutput() as MemoryStream;
            return SharedUtilities.EncodeToBase64((byte[])(object)(from x in SharedUtilities.HashSha256(Encoding.UTF8.GetString(o.ToArray()))
                                                                   select (sbyte)x).ToArray());
        }
    }
}
