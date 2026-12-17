using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.CoR.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Validators
{
	// Token: 0x02000018 RID: 24
	internal class ValidateQRCodeMiddleware : BaseMiddleware
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00003CD4 File Offset: 0x00001ED4
		public override void Execute(EInvoiceData eInvoiceData)
		{
			StepResult result = new StepResult("Validate QR Code");
			eInvoiceData.Steps.Add(result);
			try
			{
				
				if (eInvoiceData.QR != eInvoiceData.GeneratedQR)
				{
					byte[] qrData = Convert.FromBase64String(eInvoiceData.QR);
					int currentPosition = 0;
					SortedDictionary<int, string> extractedValues = new SortedDictionary<int, string>();
					while (currentPosition < qrData.Length)
					{
						uint tag = ValidateQRCodeMiddleware.ReadTag(qrData, ref currentPosition);
						int length = ValidateQRCodeMiddleware.ReadLength(qrData, ref currentPosition);
						byte[] value = new byte[length];
						Array.Copy(qrData, currentPosition, value, 0, length);
						currentPosition += length;
						extractedValues[(int)tag] = Encoding.UTF8.GetString(value);
					}
					byte[] publicKey;
					byte[] certificateSignature;
					SharedUtilities.TryGetPublicKeySByteArray(eInvoiceData.Certificate, out publicKey, out certificateSignature);
					ErrorWarningResult errorWarningResult = this.ValidateQRCodeAndInvoiceTagsConsistency(extractedValues, eInvoiceData, Encoding.UTF8.GetString(publicKey), Encoding.UTF8.GetString(certificateSignature));
					if (errorWarningResult.ValidationErrors.Count > 0)
					{
						result.ErrorMessages.AddRange(errorWarningResult.ValidationErrors);
					}
					if (errorWarningResult.ValidationWarnings.Count > 0)
					{
						result.WarningMessages.AddRange(errorWarningResult.ValidationWarnings);
					}
				}
			}
			catch (Exception ex)
			{
				result.ErrorMessages.Add("[Error] CODE: QR-Code, MESSAGE: Invalid QR code format, Please follow the ZATCA QR code specifications");
				result.Exception = ex;
			}
			result.IsValid = result.ErrorMessages.Count == 0;
			base.Execute(eInvoiceData);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003E28 File Offset: 0x00002028
		private void EnsuresQRDoesntEndWithZ(string value)
		{
			value = value.Trim();
			if (value.EndsWith("Z"))
			{
				throw new Exception();
			}
		}

        // Token: 0x06000072 RID: 114 RVA: 0x00003E48 File Offset: 0x00002048
        private bool AreEinvoiceAndQrTimestampsEqual(XmlDocument EInvoice, string extractedValue)
        {
            string date = SharedUtilities.GetRequiredNodeInnerText(EInvoice, ConfigurationManager.ISSUE_DATE_XPATH, "ISSUE_DATE");
            string time = SharedUtilities.GetRequiredNodeInnerText(EInvoice, ConfigurationManager.ISSUE_TIME_XPATH, "ISSUE_TIME");
            string dateFormat = "yyyy-MM-ddTHH:mm:ss";
            DateTime qrDatetime = DateTime.ParseExact(extractedValue, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
            if (time.Trim().EndsWith("Z"))
            {
                dateFormat = "yyyy-MM-ddTHH:mm:ssZ";
                DateTime dateTime = DateTime.ParseExact(date + "T" + time, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
                TimeZoneInfo saudiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(dateTime, saudiTimeZone) == qrDatetime;
            }
            return DateTime.ParseExact(date + "T" + time, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal) == qrDatetime;
        }

        // Token: 0x06000073 RID: 115 RVA: 0x00003EFC File Offset: 0x000020FC
        private ErrorWarningResult ValidateQRCodeAndInvoiceTagsConsistency(SortedDictionary<int, string> extractedValues, EInvoiceData eInvoiceData, string publicKey, string certificateSignature)
		{
			if (extractedValues == null)
			{
				extractedValues = new SortedDictionary<int, string>();
			}
			ErrorWarningResult errorWarningResult = new ErrorWarningResult();
			if (!extractedValues.ContainsKey(1) || !eInvoiceData.SellerName.Equals(extractedValues[1]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: sellerName, MESSAGE: seller name does not match with qr code seller name or seller name missing in invoice");
			}
			if (!extractedValues.ContainsKey(2) || !eInvoiceData.VatRegisteration.Equals(extractedValues[2]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: vatRegistrationNumber, MESSAGE: vat Registration Number does not match with qr code vat Registration Number or seller name missing in invoice or vatRegistrationNumber missing in invoice");
			}
			try
			{
				this.EnsuresQRDoesntEndWithZ(extractedValues[3]);
				bool IsEinvoiceAndQrTimestampsEqual = this.AreEinvoiceAndQrTimestampsEqual(eInvoiceData.EInvoice, extractedValues[3]);
				if (!extractedValues.ContainsKey(3) || !IsEinvoiceAndQrTimestampsEqual)
				{
					errorWarningResult.ValidationWarnings.Add("[Warning] CODE: timeStamp, MESSAGE: timeStamp does not match with qr code timeStamp or timeStamp missing in invoice");
				}
			}
			catch
			{
				errorWarningResult.ValidationWarnings.Add("[Warning] CODE: timeStamp, MESSAGE: timeStamp does not match with qr code timeStamp or timeStamp missing in invoice");
			}
			if (!extractedValues.ContainsKey(4) || (!eInvoiceData.PayableAmount.Equals(extractedValues[4]) && !eInvoiceData.InvoiceTotal.Equals(extractedValues[4])))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: invoice Total , MESSAGE: Amount due for payment (BT-115) in the Invoice does not match with QR code invoice total or Amount due for payment (BT-115) missing in the Invoice.");
			}
			else if (eInvoiceData.InvoiceTotal.Equals(extractedValues[4]) && !eInvoiceData.PayableAmount.Equals(extractedValues[4]))
			{
				errorWarningResult.ValidationWarnings.Add("[Warning] CODE: invoice Total, MESSAGE: Please provide the value in tag 4 as per Amount due payment (BT-115) in the QR code.");
			}
			if (!extractedValues.ContainsKey(5))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: QR-Code, MESSAGE: The QR code format is invalid. The required 'Tag-5 VatTotal' is missing. Please ensure adherence to the ZATCA QR code specifications.");
			}
			if (!extractedValues.ContainsKey(6) || !eInvoiceData.GeneratedHash.Equals(extractedValues[6]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: hashedXml, MESSAGE: hashedXml does not match with qr code hashedXml or the hashedXml is missing");
			}
			if (!extractedValues.ContainsKey(7) || !eInvoiceData.Signature.Equals(extractedValues[7]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: digital signature, MESSAGE: invoice signature value in the invoice doesn't match the invoice signature value in tag 7 of the QR code or invoice signature value missing in invoice");
			}
			if (!extractedValues.ContainsKey(8) || !publicKey.Equals(extractedValues[8]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: publicKey, MESSAGE: public key of the certificate does not match with qr code certificate or the public key is missing");
			}
			if ((eInvoiceData.IsSimplified && !extractedValues.ContainsKey(9)) || !certificateSignature.Equals(extractedValues[9]))
			{
				errorWarningResult.ValidationErrors.Add("[Error] CODE: certificate signature, MESSAGE: certificate signature value in tag 9 of the QR code undefined or the certificate signature value is missing");
			}
			
			return errorWarningResult;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004120 File Offset: 0x00002320
		private static uint ReadTag(byte[] data, ref int currentPosition)
		{
			uint tag = 0U;
			int bytesRead = 0;
			while (currentPosition < data.Length)
			{
				int num = currentPosition;
				currentPosition = num + 1;
				byte currentByte = data[num];
				tag = (uint)((ulong)((ulong)tag << 7) | (ulong)((long)(currentByte & 127)));
				bytesRead++;
				if ((currentByte & 128) == 0)
				{
					if (bytesRead > 4)
					{
						throw new Exception("[Error] Invalid TLV tag.");
					}
					return tag;
				}
			}
			throw new Exception("[Error] Premature end of data while reading TLV tag.");
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004178 File Offset: 0x00002378
		private static int ReadLength(byte[] data, ref int currentPosition)
		{
			if (currentPosition >= data.Length)
			{
				throw new Exception("[Error] Premature end of data while reading TLV length.");
			}
			int num = currentPosition;
			currentPosition = num + 1;
			int length = (int)data[num];
			if ((length & 128) == 128)
			{
				int lengthBytes = length & 127;
				if (lengthBytes == 0)
				{
					throw new Exception("[Error] Indefinite length not supported.");
				}
				if (currentPosition + lengthBytes > data.Length)
				{
					throw new Exception("[Error] Premature end of data while reading TLV length.");
				}
				length = 0;
				for (int i = 0; i < lengthBytes; i++)
				{
					int num2 = length << 8;
					num = currentPosition;
					currentPosition = num + 1;
					length = num2 | (int)data[num];
				}
			}
			return length;
		}
	}
}
