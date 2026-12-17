using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x0200001C RID: 28
	internal class ValidateXSDMiddleware : BaseMiddleware
	{
		// Token: 0x06000084 RID: 132 RVA: 0x0000480C File Offset: 0x00002A0C
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate XSD");
			eInvoiceData.Steps.Add(result);
			try
			{
				XmlReaderSettings xmlReaderSettings = this.CreateXmlReaderSettings();
				TextReader textReader = new StringReader(eInvoiceData.EInvoice.OuterXml);
				xmlReaderSettings.ValidationEventHandler += delegate(object s, ValidationEventArgs e)
				{
					if (e.Severity == XmlSeverityType.Error)
					{
						XmlSchemaValidationException ex3 = e.Exception as XmlSchemaValidationException;
						Exception innerException = ex3.InnerException;
						string error = ((innerException != null) ? innerException.Message : null) ?? "";
						string.Format("[{0}] @[{1}:{2}], {3}Details: {4}", new object[]
						{
							error,
							ex3.LineNumber,
							ex3.LinePosition,
							Environment.NewLine,
							e.Message
						});
						result.ErrorMessages.Add("[Error] CODE: SAXParseException, MESSAGE: Schema validation failed; XML does not comply with UBL 2.1 standards in line with ZATCA specifications");
					}
				};
				using (XmlReader xmlReader = XmlReader.Create(textReader, xmlReaderSettings))
				{
					while (xmlReader.Read())
					{
					}
				}
			}
			catch (InvalidOperationException ex2)
			{
				throw ex2;
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] CODE: SAXParseException, MESSAGE: Schema validation failed; XML does not comply with UBL 2.1 standards in line with ZATCA specifications");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000048F8 File Offset: 0x00002AF8
		private XmlReaderSettings CreateXmlReaderSettings()
		{
			XmlReaderSettings xsdReaderSettings = new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Parse,
				XmlResolver = new CustomUrlResovler()
			};
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.XmlResolver = null;
			XmlReader ublReader = XmlReader.Create(new StringReader(ConfigurationManager.UBL_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:Invoice-2", ublReader);
			XmlReader commonExtensionsReader = XmlReader.Create(new StringReader(ConfigurationManager.CommonExtensionComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2", commonExtensionsReader);
			XmlReader commonBasicsReader = XmlReader.Create(new StringReader(ConfigurationManager.CommonBasicComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2", commonBasicsReader);
			XmlReader commonAggregateReader = XmlReader.Create(new StringReader(ConfigurationManager.CommonAggregateComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2", commonAggregateReader);
			XmlReader commonSignatureReader = XmlReader.Create(new StringReader(ConfigurationManager.CommonSignatureComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonSignatureComponents-2", commonSignatureReader);
			XmlReader signatureAggregateReader = XmlReader.Create(new StringReader(ConfigurationManager.SignatureAggregateComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:SignatureAggregateComponents-2", signatureAggregateReader);
			XmlReader signatureBasicReader = XmlReader.Create(new StringReader(ConfigurationManager.SignatureBasicComponents_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:SignatureBasicComponents-2", signatureBasicReader);
			XmlReader unqualifiedDataTypesReader = XmlReader.Create(new StringReader(ConfigurationManager.UBL_UnqualifiedDataTypes_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:UnqualifiedDataTypes-2", unqualifiedDataTypesReader);
			XmlReader coreComponentTypeReader = XmlReader.Create(new StringReader(ConfigurationManager.CoreComponentTypeSchemaModule_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:un:unece:uncefact:documentation:2", coreComponentTypeReader);
			XmlReader extensionContentReader = XmlReader.Create(new StringReader(ConfigurationManager.ExtensionContentDataType_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2", extensionContentReader);
			XmlReader qualifiedDataTypesReader = XmlReader.Create(new StringReader(ConfigurationManager.QualifiedDataTypes_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:oasis:names:specification:ubl:schema:xsd:QualifiedDataTypes-2", qualifiedDataTypesReader);
			XmlReader cctsReader = XmlReader.Create(new StringReader(ConfigurationManager.CCTS_CCT_SchemaModule_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("urn:un:unece:uncefact:data:specification:CoreComponentTypeSchemaModule:2", cctsReader);
			XmlReader xAdESV141Reader = XmlReader.Create(new StringReader(ConfigurationManager.UBL_XAdESv_141_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("http://uri.etsi.org/01903/v1.4.1#", xAdESV141Reader);
			XmlReader xAdESV132Reader = XmlReader.Create(new StringReader(ConfigurationManager.UBL_XAdESv_132_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("http://uri.etsi.org/01903/v1.3.2#", xAdESV132Reader);
			XmlReader xmlDisgReader = XmlReader.Create(new StringReader(ConfigurationManager.UBL_Xmldsig_Core_XSD), xsdReaderSettings);
			xmlReaderSettings.Schemas.Add("http://www.w3.org/2000/09/xmldsig#", xmlDisgReader);
			return xmlReaderSettings;
		}
	}
}
