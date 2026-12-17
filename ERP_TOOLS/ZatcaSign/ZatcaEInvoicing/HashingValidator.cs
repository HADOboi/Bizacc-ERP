using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace ZatcaEInvoicing
{
    public class HashingValidator
    {
        public Result GenerateEInvoiceHashing(string xmlFilePath)
        {
            Result einvoiceHashing = new Result();
            einvoiceHashing.Operation = "Generate Invoice Hashing";
            einvoiceHashing.IsValid = false;
            try
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.PreserveWhitespace = true;
                try
                {
                    xmlDocument.Load(xmlFilePath);
                }
                catch
                {
                    einvoiceHashing.ErrorMessage = "Can not load XML file";
                    return einvoiceHashing;
                }
                if (string.IsNullOrEmpty(xmlDocument.OuterXml))
                {
                    einvoiceHashing.ErrorMessage = "Invalid invoice XML content";
                    return einvoiceHashing;
                }
                string[] strArray = Regex.Split(xmlDocument.OuterXml, "\n");
                string str1 = "<ext:UBLExtensions>";
                string str2 = "<cac:AdditionalDocumentReference>";
                string str3 = "<ds:Signature";
                for (int index = 0; index < strArray.Length; ++index)
                {
                    if (!strArray[index].Trim().StartsWith(str1) && !(strArray[index].Trim().ToLower() == str1.ToLower()) && !strArray[index].Trim().StartsWith(str2) && !(strArray[index].Trim().ToLower() == str2.ToLower()) && !strArray[index].Trim().StartsWith(str3))
                    {
                        int num = strArray[index].Trim().ToLower() == str3.ToLower() ? 1 : 0;
                    }
                }
                string s;
                try
                {
                    s = Utility.ApplyXSLT(xmlFilePath, SettingsParams.Embeded_InvoiceXSLFileForHashing);
                }
                catch
                {
                    einvoiceHashing.ErrorMessage = "Can not apply XSL file";
                    return einvoiceHashing;
                }
                if (string.IsNullOrEmpty(s))
                {
                    einvoiceHashing.ErrorMessage = "Error In applying XSL file";
                    return einvoiceHashing;
                }
                using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(s)))
                {
                    XmlDsigC14NTransform dsigC14Ntransform = new XmlDsigC14NTransform(false);
                    dsigC14Ntransform.LoadInput((object)memoryStream);
                    sbyte[] array = ((IEnumerable<byte>)Utility.Sha256_hashAsBytes(Encoding.UTF8.GetString((dsigC14Ntransform.GetOutput() as MemoryStream).ToArray()))).Select<byte, sbyte>((Func<byte, sbyte>)(x => (sbyte)x)).ToArray<sbyte>();
                    einvoiceHashing.ResultedValue = Utility.ToBase64Encode(Array.ConvertAll(array,(a)=>(byte)a));
                    einvoiceHashing.IsValid = true;
                }
                return einvoiceHashing;
            }
            catch (Exception ex)
            {
                einvoiceHashing.ErrorMessage = ex.Message;
                return einvoiceHashing;
            }
        }
        public Result ValidateEInvoiceHashing(string xmlFilePath)
        {
            Result result = new Result();
            result.Operation = "Validating Invoice Hashing";
            result.IsValid = false;
            XmlDocument doc = new XmlDocument();
            try
            {
                doc.Load(xmlFilePath);
            }
            catch
            {
                result.ErrorMessage = "Can not load XML file";
                return result;
            }
            string nodeInnerText = Utility.GetNodeInnerText(doc, SettingsParams.Hash_XPATH);
            if (string.IsNullOrEmpty(nodeInnerText))
            {
                result.ErrorMessage = "There is no Hashing node value in this XML file";
                return result;
            }
            Result einvoiceHashing = this.GenerateEInvoiceHashing(xmlFilePath);
            if (!einvoiceHashing.IsValid)
            {
                result.ErrorMessage = einvoiceHashing.ErrorMessage;
                return result;
            }
            if (nodeInnerText != einvoiceHashing.ResultedValue)
            {
                result.ErrorMessage = "The generated Hashing is different of the one exists in the XML file.";
                return result;
            }
            result.IsValid = true;
            return result;
        }
    }
}
