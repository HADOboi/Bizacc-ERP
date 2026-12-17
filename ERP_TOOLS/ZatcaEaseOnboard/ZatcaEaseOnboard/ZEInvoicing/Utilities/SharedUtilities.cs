using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using X509Certificate = Org.BouncyCastle.X509.X509Certificate;

namespace ZatcaEaseOnboard.Utilities
{
	// Token: 0x0200000D RID: 13
	internal static class SharedUtilities
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002EA8 File Offset: 0x000010A8
		internal static void SetNodeValue(XmlDocument doc, string xPath, string value)
		{
			XmlNode titleNode = doc.SelectSingleNode(xPath);
			if (titleNode != null)
			{
				titleNode.InnerText = value;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002EC8 File Offset: 0x000010C8
		internal static string GetNodeAttributeValue(XmlDocument doc, string xPath, string attributeName)
		{
			XmlNode titleNode = doc.SelectSingleNode(xPath);
			if (titleNode == null)
			{
				return "";
			}
			return titleNode.Attributes[attributeName].Value;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002EF7 File Offset: 0x000010F7
		internal static string GetRequiredNodeInnerText(XmlDocument doc, string xPath, string Name)
		{
			string nodeInnerText = SharedUtilities.GetNodeInnerText(doc, xPath);
			if (string.IsNullOrEmpty(nodeInnerText))
			{
				throw new Exception("[Error] Unable to get " + Name + " value");
			}
			return nodeInnerText;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002F20 File Offset: 0x00001120
		internal static string GetNodeInnerText(XmlDocument doc, string xPath)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
			xmlNamespaceManager.AddNamespace("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
			xmlNamespaceManager.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
			xmlNamespaceManager.AddNamespace("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
			XmlNode titleNode = doc.SelectSingleNode(xPath, xmlNamespaceManager);
			if (titleNode == null)
			{
				return "";
			}
			return titleNode.InnerText;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002F84 File Offset: 0x00001184
		internal static string GetNodeInnerXML(XmlDocument doc, string xPath)
		{
			XmlNode titleNode = doc.SelectSingleNode(xPath);
			if (titleNode == null)
			{
				return "";
			}
			string canonXml = "";
			using (MemoryStream msIn = new MemoryStream(Encoding.UTF8.GetBytes(titleNode.OuterXml)))
			{
				XmlDsigC14NTransform xmlDsigC14NTransform = new XmlDsigC14NTransform(false);
				xmlDsigC14NTransform.LoadInput(msIn);
				MemoryStream o = xmlDsigC14NTransform.GetOutput() as MemoryStream;
				canonXml = Encoding.UTF8.GetString(o.ToArray());
			}
			canonXml = canonXml.Replace("></ds:DigestMethod>", "/>");
			return canonXml;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003018 File Offset: 0x00001218
		internal static string EncodeToBase64(string rawData)
		{
			return SharedUtilities.EncodeToBase64(Encoding.UTF8.GetBytes(rawData));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000302A File Offset: 0x0000122A
		internal static string EncodeToBase64(byte[] rawData)
		{
			return Convert.ToBase64String(rawData);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003032 File Offset: 0x00001232
		internal static byte[] DecodeFromBase64(string base64EncodedText)
		{
			if (!string.IsNullOrEmpty(base64EncodedText))
			{
				return Convert.FromBase64String(base64EncodedText);
			}
			return null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003044 File Offset: 0x00001244
		internal static string HashSha256AsString(string rawData)
		{
			byte[] array = SharedUtilities.HashSha256(rawData);
			StringBuilder Sb = new StringBuilder();
			foreach (byte b in array)
			{
				Sb.Append(b.ToString("x2"));
			}
			return Sb.ToString();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000308C File Offset: 0x0000128C
		internal static byte[] HashSha256(string rawData)
		{
			byte[] array;
			using (SHA256 hash = SHA256.Create())
			{
				array = hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
			}
			return array;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000030D0 File Offset: 0x000012D0
		internal static bool IsSimplifiedInvoice(XmlDocument eInvoice)
		{
			return !SharedUtilities.GetNodeAttributeValue(eInvoice, ConfigurationManager.Invoice_Type_XPATH, "name").StartsWith("01");
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000030F0 File Offset: 0x000012F0
		internal static string ApplyXSLT(string xml, string xsltFileContent, bool indent)
		{
			StringBuilder output = new StringBuilder();
			XmlWriterSettings writerSettings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true,
				Encoding = Encoding.UTF8,
				ConformanceLevel = ConformanceLevel.Auto,
				Indent = indent
			};
			using (XmlWriter transformedData = XmlWriter.Create(output, writerSettings))
			{
				XmlReader xslReader = XmlReader.Create(new StringReader(xsltFileContent));
				XmlReader xmlReader = XmlReader.Create(new StringReader(xml));
				xmlReader.Read();
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
				xslCompiledTransform.Load(xslReader);
				xslCompiledTransform.Transform(xmlReader, transformedData);
			}
			return output.ToString();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003188 File Offset: 0x00001388
		internal static void TryGetPublicKeySByteArray(string certificate, out byte[] publicKey, out byte[] certificateSignature)
		{
			try
			{
				X509Certificate newCertificate = DotNetUtilities.FromX509Certificate(new X509Certificate2(Convert.FromBase64String(certificate)));
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(newCertificate.GetPublicKey());
				publicKey = subjectPublicKeyInfo.GetEncoded();
				certificateSignature = newCertificate.GetSignature();
			}
			catch
			{
				throw new Exception("[Error] Invalid Certificate");
			}
		}
	}
}
