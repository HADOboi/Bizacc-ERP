using Flurl;
using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class Api
    {
        public Api() { }
        public async void InvoiceComplianceCheck(string inv, string uuidx, string hash, string binary_security_token, string secret,string Comment, ApiEvents evt)
        {
            try
            {
                Flurl.Url furl = new Url("https://gw-fatoora.zatca.gov.sa/e-invoicing/core/compliance/invoices");
                string k = binary_security_token + ":" + secret;
                string auth = "Basic " + Utils.Base64Encode(k);
                byte[] output = await furl.WithHeader("Content-Type", "application/json").WithHeader("Accept-Version", "V2").WithHeader("Authorization", auth).WithHeader("accept", "application/json").WithHeader("Accept-Language", "en").AllowAnyHttpStatus().PostJsonAsync(new { invoiceHash = hash, uuid = uuidx, invoice = inv }).ReceiveBytes();
                string rout = System.Text.Encoding.ASCII.GetString(output);
                evt.doComplete(rout,Comment);
            }
            catch (FlurlHttpException ex)
            {

                evt.doError(ex.Message, ex);
            }

        }
        public async void IssuePreComplianceCSID(string csr, string otp, ApiEvents evt)
        {
            try
            {
                Flurl.Url furl = new Url("https://gw-fatoora.zatca.gov.sa/e-invoicing/core/compliance");

                byte[] output = await furl.WithHeader("Content-Type", "application/json").WithHeader("Accept-Version", "V2").WithHeader("OTP", otp).WithHeader("accept", "application/json").AllowAnyHttpStatus().PostJsonAsync(new { csr = Utils.Base64Encode(csr) }).ReceiveBytes();
                string rout = System.Text.Encoding.ASCII.GetString(output);
                evt.doComplete(rout,"no");
            }
            catch (Exception ex)
            {
                evt.doError(ex.Message, ex);
            }

        }

        public async void IssueProductionCSID(string binary_security_token, string secret, string compl_request_id, ApiEvents evt)
        {
            try
            {
                Flurl.Url furl = new Url("https://gw-fatoora.zatca.gov.sa/e-invoicing/core/production/csids");
                string k = binary_security_token + ":" + secret;
                string auth = "Basic " + Utils.Base64Encode(k);
                byte[] output = await furl.WithHeader("Content-Type", "application/json").WithHeader("Accept-Version", "V2").WithHeader("Authorization", auth).WithHeader("accept", "application/json").AllowAnyHttpStatus().PostJsonAsync(new { compliance_request_id = compl_request_id }).ReceiveBytes();
                string rout = System.Text.Encoding.ASCII.GetString(output);
                evt.doComplete(rout,"no");
            }
            catch (Exception ex)
            {
                evt.doError(ex.Message, ex);
            }

        }
    }
}
