using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Xsl;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;



namespace ZatcaEInvoicing
{
    public class EInvoiceValidator
    {
        public Result ValidateEInvoice(string xmlFilePath, string certificateContent, string pihContent)
        {
            Result objResult = new Result();
            objResult.Operation = "Validating E-Invoice";
            objResult.IsValid = false;
            try
            {
                if (string.IsNullOrEmpty(certificateContent))
                {
                    objResult.ErrorMessage = "Invalid certificate content.";
                    return objResult;
                }
                if (string.IsNullOrEmpty(pihContent))
                {
                    objResult.ErrorMessage = "Invalid PIH file content.";
                    return objResult;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = true;
                try
                {
                    xmlDoc.Load(xmlFilePath);
                }
                catch
                {
                    objResult.ErrorMessage = "Can not load XML file";
                    return objResult;
                }
                if (string.IsNullOrEmpty(xmlDoc.InnerText))
                {
                    objResult.ErrorMessage = "Invalid invoice XML content";
                    return objResult;
                }
                objResult.lstSteps = new List<Result>();
                Result objFirstStepResult = new Result();
                objFirstStepResult.Operation = "First Step : XSD Validation";
                objFirstStepResult.IsValid = ValidateXSD(xmlFilePath);
                if (!objFirstStepResult.IsValid)
                {
                    objFirstStepResult.ErrorMessage = "Schema validation failed; XML does not comply with UBL 2.1 standards";
                    objResult.lstSteps.Add(objFirstStepResult);
                    return objResult;
                }
                objResult.lstSteps.Add(objFirstStepResult);
                string errorMessage = "";
                Result objSecondtStepResult = new Result();
                objSecondtStepResult.Operation = "Second Step : EN Schematrons";
                objSecondtStepResult.IsValid = ValidateSchematrons(xmlFilePath, SettingsParams.Embeded_EN_Schematrons_PATH, ref errorMessage);
                if (!objSecondtStepResult.IsValid)
                {
                    objSecondtStepResult.ErrorMessage = errorMessage;
                    objResult.lstSteps.Add(objSecondtStepResult);
                    return objResult;
                }
                objResult.lstSteps.Add(objSecondtStepResult);
                errorMessage = "";
                Result objThirdStepResult = new Result();
                objThirdStepResult.Operation = "Third Step : KSA Schematrons";
                objThirdStepResult.IsValid = ValidateSchematrons(xmlFilePath, SettingsParams.Embeded_KSA_Schematrons_PATH, ref errorMessage);
                if (!objThirdStepResult.IsValid)
                {
                    objThirdStepResult.ErrorMessage = errorMessage;
                    objResult.lstSteps.Add(objThirdStepResult);
                    return objResult;
                }
                objResult.lstSteps.Add(objThirdStepResult);
                if (Utility.GetInvoiceType(xmlDoc) == "Simplified")
                {
                    objResult.Operation += " : ( Simplified )";
                    Result objForthStepResult = new Result();
                    objForthStepResult = QRCodeTools.GenerateEInvoiceQRCode(xmlFilePath);
                    objForthStepResult.Operation = "Forth Step : QR Validation";
                    if (!objForthStepResult.IsValid)
                    {
                        objResult.lstSteps.Add(objForthStepResult);
                        return objResult;
                    }
                    objResult.lstSteps.Add(objForthStepResult);
                    errorMessage = "";
                    Result objFifthStepResult = new Result();
                    objFifthStepResult.IsValid = ValidateSignature(xmlDoc, ref errorMessage, xmlFilePath, certificateContent);
                    objFifthStepResult.Operation = "Fifth Step : Signature Validation";
                    if (!objFifthStepResult.IsValid)
                    {
                        objFifthStepResult.ErrorMessage = errorMessage;
                        objResult.lstSteps.Add(objFifthStepResult);
                        return objResult;
                    }
                    objResult.lstSteps.Add(objFifthStepResult);
                }
                else
                {
                    objResult.Operation += " : ( Standard )";
                }
                errorMessage = "";
                Result objSixthStepResult = new Result();
                objSixthStepResult.IsValid = ValidatePIH(xmlDoc, ref errorMessage, pihContent);
                objSixthStepResult.Operation = "Sixth Step : PIH Validation";
                if (!objSixthStepResult.IsValid)
                {
                    objSixthStepResult.ErrorMessage = errorMessage;
                    objResult.lstSteps.Add(objSixthStepResult);
                    return objResult;
                }
                objResult.lstSteps.Add(objSixthStepResult);
                objResult.IsValid = true;
                return objResult;
            }
            catch (Exception ex)
            {
                objResult.ErrorMessage = ex.Message;
                return objResult;
            }
        }

        private bool ValidateXSD(string xmlFilePath)
        {
            try
            {
                XmlReaderSettings objXmlReaderSettings = new XmlReaderSettings
                {
                    ProhibitDtd = false
                };
                XmlReader x1 = XmlReader.Create(new FileStream(SettingsParams.Embeded_UBL_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:Invoice-2", x1);
                XmlReader x7 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CommonExtensionComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2", x7);
                XmlReader x8 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CommonBasicComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2", x8);
                XmlReader x9 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CommonAggregateComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2", x9);
                XmlReader x10 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CommonSignatureComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonSignatureComponents-2", x10);
                XmlReader x11 = XmlReader.Create(new FileStream(SettingsParams.Embeded_SignatureAggregateComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:SignatureAggregateComponents-2", x11);
                XmlReader x12 = XmlReader.Create(new FileStream(SettingsParams.Embeded_SignatureBasicComponents_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:SignatureBasicComponents-2", x12);
                XmlReader x13 = XmlReader.Create(new FileStream(SettingsParams.Embeded_UBL_UnqualifiedDataTypes_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:UnqualifiedDataTypes-2", x13);
                XmlReader x14 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CoreComponentTypeSchemaModule_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:un:unece:uncefact:documentation:2", x14);
                XmlReader x2 = XmlReader.Create(new FileStream(SettingsParams.Embeded_ExtensionContentDataType_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2", x2);
                XmlReader x3 = XmlReader.Create(new FileStream(SettingsParams.Embeded_QualifiedDataTypes_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:QualifiedDataTypes-2", x3);
                XmlReader x4 = XmlReader.Create(new FileStream(SettingsParams.Embeded_CCTS_CCT_SchemaModule_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("urn:un:unece:uncefact:data:specification:CoreComponentTypeSchemaModule:2", x4);
                XmlReader x5 = XmlReader.Create(new FileStream(SettingsParams.Embeded_UBL_XAdESv_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("http://uri.etsi.org/01903/v1.4.1#", x5);
                XmlReader x6 = XmlReader.Create(new FileStream(SettingsParams.Embeded_UBL_Xmldsig_Core_XSD_PATH, FileMode.Open, FileAccess.Read), objXmlReaderSettings);
                objXmlReaderSettings.Schemas.Add("http://www.w3.org/2000/09/xmldsig#", x6);
                objXmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
                objXmlReaderSettings.ValidationType = ValidationType.DTD;
                objXmlReaderSettings.ValidationEventHandler += DocumentValidationHandler;
                XmlReader books = XmlReader.Create(xmlFilePath, objXmlReaderSettings);
                while (books.Read())
                {
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        private static void DocumentValidationHandler(object sender, ValidationEventArgs e)
        {
            if (e.Severity == XmlSeverityType.Error)
            {
                throw new Exception(e.Message);
            }
        }

        private bool ValidateSchematrons(string xmlPath, string xslPath, ref string nodeErrors)
        {
            try
            {
                new Uri(xmlPath);
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPath);
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xslPath);
                MemoryStream xmlStream = new MemoryStream();
                xmlDoc.Save(xmlStream);
                xmlStream.Flush();
                xmlStream.Position = 0L;
                XmlReader reader = XmlReader.Create(xmlStream);
                MemoryStream outputStream = new MemoryStream();
                xslt.Transform(reader, null, outputStream);
                outputStream.Position = 0L;
                XmlDocument outputDoc = new XmlDocument();
                outputDoc.Load(outputStream);
                foreach (XmlNode item in outputDoc.ChildNodes)
                {
                    foreach (XmlNode childNode in item.ChildNodes)
                    {
                        if (childNode.Name != null && "failed-assert".Equals(childNode.Name))
                        {
                            nodeErrors = nodeErrors + childNode.Attributes["id"].Value + ":" + childNode.InnerText + " - ";
                        }
                    }
                }
                if (!string.IsNullOrEmpty(nodeErrors))
                {
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                nodeErrors = nodeErrors + e.GetType().ToString() + " : " + e.Message;
                return false;
            }
        }

        private bool ValidatePIH(XmlDocument xmlDoc, ref string errorMessage, string newPIH)
        {
            try
            {
                if (string.IsNullOrEmpty(newPIH))
                {
                    errorMessage = "Empty PIH file.";
                    return false;
                }
                string existPIH = Utility.GetNodeInnerText(xmlDoc, SettingsParams.PIH_XPATH);
                if (string.IsNullOrEmpty(existPIH))
                {
                    errorMessage = "Empty PIH node value.";
                    return false;
                }
                if (newPIH != existPIH)
                {
                    errorMessage = "PIH is inValid";
                    return false;
                }
                return true;
            }
            catch (IOException)
            {
                errorMessage = "PIH file not found.";
                return false;
            }
            catch (Exception)
            {
                errorMessage = "Error Occurred in validating PIH.";
                return false;
            }
        }

        private bool ValidateSignature(XmlDocument xmlDoc, ref string errorMessage, string xmlFilePath, string certificateContent)
        {
            try
            {
                string CERTIFICATE = Utility.GetNodeInnerText(xmlDoc, SettingsParams.CERTIFICATE_XPATH).Trim();
                if (string.IsNullOrEmpty(CERTIFICATE))
                {
                    errorMessage = "Unable to get CERTIFICATE value from E-invoice XML";
                    return false;
                }
                sbyte[] arrCertificate = (from x in Utility.ToBase64DecodeAsBinary(CERTIFICATE)
                                          select (sbyte)x).ToArray();
                if (arrCertificate != null && arrCertificate.Length == 0)
                {
                    errorMessage = "Invalid CERTIFICATE";
                    return false;
                }
                HashingValidator objHashingValidator = new HashingValidator();
                Result objHashingResult = objHashingValidator.GenerateEInvoiceHashing(xmlFilePath);
                if (!objHashingResult.IsValid)
                {
                    errorMessage = "Invalid Hashing Generation";
                    return false;
                }
                Result objValidateHashingResult = objHashingValidator.ValidateEInvoiceHashing(xmlFilePath);
                if (!objValidateHashingResult.IsValid)
                {
                    errorMessage = objValidateHashingResult.ErrorMessage;
                    return false;
                }
                sbyte[] publicKeySByteArr = null;
                try
                {
                    publicKeySByteArr = (from x in SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(DotNetUtilities.FromX509Certificate(new X509Certificate2((byte[])(object)arrCertificate)).GetPublicKey()).GetEncoded()
                                         select (sbyte)x).ToArray();
                }
                catch
                {
                    errorMessage = "Invalid CERTIFICATE";
                    return false;
                }
                string existSignature = Utility.GetNodeInnerText(xmlDoc, SettingsParams.SIGNATURE_XPATH);
                if (string.IsNullOrEmpty(existSignature))
                {
                    errorMessage = "Unable to get Signature value in E-invoice XML.";
                    return false;
                }
                sbyte[] xmlHashingBytes = (from x in Utility.ToBase64DecodeAsBinary(objHashingResult.ResultedValue)
                                           select (sbyte)x).ToArray();
                AsymmetricKeyParameter publicKey = PublicKeyFactory.CreateKey((byte[])(object)publicKeySByteArr);
                ISigner signer = SignerUtilities.GetSigner("SHA-256withECDSA");
                signer.Init(forSigning: false, publicKey);
                signer.BlockUpdate((byte[])(object)xmlHashingBytes, 0, xmlHashingBytes.Length);
                sbyte[] sigBytes = (from x in Convert.FromBase64String(existSignature)
                                    select (sbyte)x).ToArray();
                bool result = signer.VerifySignature((byte[])(object)sigBytes);
                if (!result)
                {
                    errorMessage = "Wrong signature value.";
                    return false;
                }
                string text = Utility.GetNodeInnerXML(xmlDoc, SettingsParams.SIGNED_PROPERTIES_XPATH).Replace(" />", "/>").Replace("></ds:DigestMethod>", "/>");
                string signedPropertiesDigestValueExist = Utility.GetNodeInnerText(xmlDoc, SettingsParams.SIGNED_Properities_DIGEST_VALUE_XPATH);
                if (Utility.ToBase64Encode(Utility.Sha256_hashAsString(text.Replace("\r", ""))) != signedPropertiesDigestValueExist)
                {
                    errorMessage = "Wrong signing properties digest value.";
                    return false;
                }
                string text2 = Utility.ToBase64Encode(Utility.Sha256_hashAsString(CERTIFICATE));
                string signingCertificateDigestValueExist = Utility.GetNodeInnerText(xmlDoc, SettingsParams.SIGNED_Certificate_DIGEST_VALUE_XPATH);
                if (text2 != signingCertificateDigestValueExist)
                {
                    errorMessage = "Wrong signing certificate digest value.";
                    return false;
                }
                X509Certificate2 certificate = new X509Certificate2((byte[])(object)(from x in Encoding.UTF8.GetBytes(certificateContent)
                                                                                     select (sbyte)x).ToArray());
                string nodeInnerText = Utility.GetNodeInnerText(xmlDoc, SettingsParams.X509_SERIAL_NUMBER_XPATH);
                sbyte[] serialBytes = (from x in certificate.GetSerialNumber()
                                       select (sbyte)x).ToArray();
                if (nodeInnerText != new BigInteger((byte[])(object)serialBytes).ToString())
                {
                    errorMessage = "Invalid certificate serial number.";
                    return false;
                }
                if (Utility.GetNodeInnerText(xmlDoc, SettingsParams.ISSUER_NAME_XPATH) != certificate.IssuerName.Name)
                {
                    errorMessage = "Invalid certificate issuer name.";
                    return false;
                }
                return result;
            }
            catch (Exception)
            {
                errorMessage = "Error occurred in validating signature.";
                return false;
            }
        }
    }
}
