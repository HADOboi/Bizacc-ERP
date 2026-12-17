using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using ZatcaEaseOnboard.Contracts.Models;
using ZatcaEaseOnboard.Utilities;

namespace ZatcaEaseOnboard.CoR.Actions
{
	// Token: 0x02000020 RID: 32
	internal class GenerateQRMiddleware : BaseMiddleware
	{
        // Token: 0x06000095 RID: 149 RVA: 0x00004F00 File Offset: 0x00003100

        public override void Execute(EInvoiceData eInvoiceData)
        {
            StepResult result = new StepResult("Generate EInvoice QR");
            eInvoiceData.Steps.Add(result);
            try
            {
                SortedDictionary<int, byte[]> invoiceDetails = GetInvoiceDetails(eInvoiceData);
                SharedUtilities.TryGetPublicKeySByteArray(eInvoiceData.Certificate, out var publicKey, out var certificateSignature);
                invoiceDetails.Add(8, publicKey);
                if (SharedUtilities.IsSimplifiedInvoice(eInvoiceData.EInvoice))
                {
                    invoiceDetails.Add(9, certificateSignature);
                }
                eInvoiceData.GeneratedQR = GenerateQrCodeFromValues(invoiceDetails);
                result.IsValid = true;
            }
            catch (Exception ex)
            {
                result.ErrorMessages.Add("[Error] Generating EInvoice QR Code");
                result.Exception = ex;
            }
            base.Execute(eInvoiceData);
        }

        private SortedDictionary<int, byte[]> GetInvoiceDetails(EInvoiceData invoiceData)
        {
            return new SortedDictionary<int, byte[]>
        {
            {
                1,
                Encoding.UTF8.GetBytes(invoiceData.SellerName)
            },
            {
                2,
                Encoding.UTF8.GetBytes(invoiceData.VatRegisteration)
            },
            {
                3,
                Encoding.UTF8.GetBytes(invoiceData.GetIssueDateTimeString())
            },
            {
                4,
                Encoding.UTF8.GetBytes(invoiceData.PayableAmount)
            },
            {
                5,
                Encoding.UTF8.GetBytes(invoiceData.VatTotal)
            },
            {
                6,
                Encoding.UTF8.GetBytes(invoiceData.GeneratedHash)
            },
            {
                7,
                Encoding.UTF8.GetBytes(invoiceData.Signature)
            }
        };
        }

        private string GenerateQrCodeFromValues(SortedDictionary<int, byte[]> invoiceDetails)
        {
            List<byte> qrData = new List<byte>();
            foreach (int key in invoiceDetails.Keys)
            {
                qrData.AddRange(WriteTlv((uint)key, invoiceDetails[key]));
            }
            return Convert.ToBase64String(qrData.ToArray());
        }

        private static byte[] WriteTlv(uint tag, byte[] value)
        {
            if (value == null)
            {
                throw new Exception("[Error] Please provide a value!");
            }
            using MemoryStream stream = new MemoryStream();
            WriteTag(stream, tag);
            int length = ((value != null) ? value.Length : 0);
            WriteLength(stream, length);
            stream.Write(value, 0, length);
            return stream.ToArray();
        }

        private static void WriteTag(Stream stream, uint tag)
        {
            bool firstByte = true;
            for (int i = 3; i >= 0; i--)
            {
                byte thisByte = (byte)(tag >> 8 * i);
                if (!(thisByte == 0 && firstByte) || i <= 0)
                {
                    if (firstByte)
                    {
                        if (i == 0)
                        {
                            if ((thisByte & 0x1F) == 31)
                            {
                                throw new Exception("[Error] Invalid tag value: first octet indicates subsequent octets, but no subsequent octets found");
                            }
                        }
                        else if ((thisByte & 0x1F) != 31)
                        {
                            throw new Exception("[Error] Invalid tag value: first octet indicates no subsequent octets, but subsequent octets found");
                        }
                    }
                    else if (i == 0)
                    {
                        if ((thisByte & 0x80) == 128)
                        {
                            throw new Exception("[Error] Invalid tag value: last octet indicates subsequent octets");
                        }
                    }
                    else if ((thisByte & 0x80) != 128)
                    {
                        throw new Exception("[Error] Invalid tag value: non-last octet indicates no subsequent octets");
                    }
                    stream.WriteByte(thisByte);
                    firstByte = false;
                }
            }
        }

        private static void WriteLength(Stream stream, int? length)
        {
            if (!length.HasValue)
            {
                stream.WriteByte(128);
                return;
            }
            if (length < 0 || length > uint.MaxValue)
            {
                throw new Exception($"[Error] Invalid length value: {length}");
            }
            if (length <= 127)
            {
                stream.WriteByte(checked((byte)length.Value));
                return;
            }
            byte lengthBytes;
            if (length <= 255)
            {
                lengthBytes = 1;
            }
            else if (length <= 65535)
            {
                lengthBytes = 2;
            }
            else if (length <= 16777215)
            {
                lengthBytes = 3;
            }
            else
            {
                if (!(length <= uint.MaxValue))
                {
                    throw new Exception($"[Error] Length value too big: {length}");
                }
                lengthBytes = 4;
            }
            stream.WriteByte((byte)(lengthBytes | 0x80u));
            for (int i = lengthBytes - 1; i >= 0; i--)
            {
                byte data = (byte)(length >> 8 * i).Value;
                stream.WriteByte(data);
            }
        }
    }
}
