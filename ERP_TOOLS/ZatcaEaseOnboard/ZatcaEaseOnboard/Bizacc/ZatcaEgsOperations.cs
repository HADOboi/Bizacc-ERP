using Flurl;
using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ZatcaEaseOnboard
{
    public class ZatcaEgsOperations
    {
        const string API_VERSION = "V2";
        private string ReportingURL = "https://gw-fatoora.zatca.gov.sa/e-invoicing/core/invoices/reporting/single";
        private string ClearanceURL = "https://gw-fatoora.zatca.gov.sa/e-invoicing/core/invoices/clearance/single";
        public ZatcaEgsOperations() { }
        
        public async Task ReportInvoiceAsync(XmlDocument invoice, string InvoiceHash, string UUID, string VoucherNo, string Certificate, string Secret, ApiEvents evt)
        {
            try
            {
                Flurl.Url furl = new Url(ReportingURL);
                string k = Base64.Base64Encode(Certificate.Trim()) + ":" + Secret.Trim();
                string auth = "Basic " + Base64.Base64Encode(k);
                byte[] output = await furl.WithHeader("Content-Type", "application/json").WithHeader("X-ZATCA-Environment", "production").WithHeader("Accept-Version", API_VERSION).WithHeader("accept-language", "en").WithHeader("Authorization", auth).WithHeader("accept", "application/json").AllowAnyHttpStatus().PostJsonAsync(new { invoiceHash = InvoiceHash, uuid = UUID, invoice = Base64.Base64Encode(invoice.OuterXml) }).ReceiveBytes();
                string rout = System.Text.Encoding.UTF8.GetString(output);
                evt.doComplete(rout, VoucherNo, true, InvoiceHash);
            }
            catch (Exception ex)
            {
                evt.doError(ex.Message, ex, VoucherNo, true, InvoiceHash);
            }

        }
        public async Task ClearInvoiceAsync(XmlDocument invoice, string InvoiceHash, string UUID, string VoucherNo, string Certificate, string Secret, ApiEvents evt)
        {
            try
            {
                Flurl.Url furl = new Url(ClearanceURL);
                string k = Base64.Base64Encode(Certificate.Trim()) + ":" + Secret.Trim();
                string auth = "Basic " + Base64.Base64Encode(k);

                byte[] output = await furl.WithHeader("Content-Type", "application/json").WithHeader("X-ZATCA-Environment", "production").WithHeader("Accept-Version", API_VERSION).WithHeader("accept-language", "en").WithHeader("Authorization", auth).WithHeader("accept", "application/json").AllowAnyHttpStatus().PostJsonAsync(new { invoiceHash = InvoiceHash, uuid = UUID, invoice = Base64.Base64Encode(invoice.OuterXml) }).ReceiveBytes();
                string rout = System.Text.Encoding.UTF8.GetString(output);
                evt.doComplete(rout, VoucherNo, false, InvoiceHash);
            }
            catch (Exception ex)
            {
                evt.doError(ex.Message, ex, VoucherNo, false, InvoiceHash);
            }
        }
        public class ZatcaFaceOne
        {
            byte[] Seller;
            byte[] VatNo;
            byte[] dateTime;
            byte[] Total;
            byte[] Tax;

            public ZatcaFaceOne(String Seller, String TaxNo, DateTime dateTime, Double Total, Double Tax)
            {
                this.Seller = Encoding.UTF8.GetBytes(Seller);
                this.VatNo = Encoding.UTF8.GetBytes(TaxNo);

                this.dateTime = Encoding.UTF8.GetBytes(dateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"));
                this.Total = Encoding.UTF8.GetBytes(Total.ToString());
                this.Tax = Encoding.UTF8.GetBytes(Tax.ToString());
            }

            private String getasText(int Tag, byte[] Value)
            {
                return (Tag).ToString("X2") + (Value.Length).ToString("X2") + BitConverter.ToString(Value).Replace("-", string.Empty);
            }

            private byte[] getBytes(int id, byte[] Value)
            {
                byte[] val = new byte[2 + Value.Length];
                val[0] = (byte)id;
                val[1] = (byte)Value.Length;
                Value.CopyTo(val, 2);
                return val;
            }

            private String getString()
            {
                String TLV_Text = "";
                TLV_Text += this.getasText(1, this.Seller);
                TLV_Text += this.getasText(2, this.VatNo);
                TLV_Text += this.getasText(3, this.dateTime);
                TLV_Text += this.getasText(4, this.Total);
                TLV_Text += this.getasText(5, this.Tax);
                return TLV_Text;
            }

            public override string ToString()
            {
                return this.getString();
            }

            private String ToBase64()
            {
                List<byte> TLV_Bytes = new List<byte>();
                TLV_Bytes.AddRange(getBytes(1, this.Seller));
                TLV_Bytes.AddRange(getBytes(2, this.VatNo));
                TLV_Bytes.AddRange(getBytes(3, this.dateTime));
                TLV_Bytes.AddRange(getBytes(4, this.Total));
                TLV_Bytes.AddRange(getBytes(5, this.Tax));
                return Convert.ToBase64String(TLV_Bytes.ToArray());
            }

            public static string GetQrCodeText(String Seller, String TaxNo, DateTime dateTime, Double Total, Double Tax)
            {
                return new ZatcaFaceOne(Seller, TaxNo, dateTime, Total, Tax).ToBase64();
            }
        }

    }
}
