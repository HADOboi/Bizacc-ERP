using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using atACCORM;
namespace atACC.Common
{
    public class TerminalHelper
    {
        public PaymentResponse PaymentRequest(int? iTerminalID,string sTransactionID, string sRefNo,decimal PaymentAmount)
        {
            if (iTerminalID == null) { return null; }
            atACCContextEntities db = atContext.CreateContext();
            PaymentTerminal entTerminal = db.PaymentTerminals.Where(x => x.id == iTerminalID).SingleOrDefault();
            if(entTerminal!=null)
            {
                string sUrl = "";
                if (GlobalFunctions.strPaymentRequestURL.Trim() != "")
                {
                    sUrl = GlobalFunctions.strPaymentRequestURL;
                }
                else
                {
                    sUrl = @"https://securegw-stage.paytm.in/ecr/payment/request";
                }
                PaymentResponse _paymentResponse = new PaymentResponse();
                string paytmChecksum = "";
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                string dates = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                parameters.Add("paytmMid", entTerminal.PaytmMID); // put  mid
                parameters.Add("paytmTid", entTerminal.PaytmTID); //  put  tid
                parameters.Add("transactionDateTime", dates);
                parameters.Add("merchantTransactionId", sTransactionID);  //  unique  for  each
             //   parameters.Add("merchantReferenceNo", sRefNo);
                parameters.Add("transactionAmount", Convert.ToInt32((PaymentAmount * 100)).ToString()); // 
                paytmChecksum = Paytm.Checksum.generateSignature(parameters, "nEdDmS8Ie4@ycPO!");    // put  staging merchant key
                Boolean veryfy = Paytm.Checksum.verifySignature(parameters, "nEdDmS8Ie4@ycPO!", paytmChecksum); // put  staging merchant key
                String Second_jason = new JavaScriptSerializer().Serialize(parameters);
                String Final_jason = "{\"head\":{\"version\":\"3.1\",\"requestTimeStamp\":\"" + dates + "\",\"channelId\":\"EDC\",\"checksum\":\"" + paytmChecksum + "\"},\"body\":" + Second_jason + "}";
                try
                {
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(sUrl);//Makes a request to uri
                    request.ContentType = "application/json";
                    request.MediaType = "application/json";
                    request.Accept = "application/json";
                    request.Method = "POST";
                    using (StreamWriter requestWriter2 = new StreamWriter(request.GetRequestStream()))//Write request data
                    {
                        requestWriter2.Write(Final_jason);

                    }
                    string responseData = string.Empty;
                    using (StreamReader responseReader = new StreamReader(request.GetResponse().GetResponseStream()))// Send the 'WebRequest' and wait for response..and  Obtain a 'Stream' object associated with the response object.
                    {
                        responseData = responseReader.ReadToEnd();
                        Dictionary<string, Object> _resPonse = new Dictionary<string, object>();
                        _resPonse = new JavaScriptSerializer().Deserialize<Dictionary<string, Object>>(responseData);
                        if (_resPonse.Count == 2)
                        {
                            Dictionary<string, Object> _responseHead = (Dictionary<string, Object>)_resPonse["head"];
                            Dictionary<string, Object> _responseBody = (Dictionary<string, Object>)_resPonse["body"];
                            Dictionary<string, Object> resultinfo = (Dictionary<string, Object>)_responseBody["resultInfo"];

                            _paymentResponse.responseTimeStamp = _responseHead["responseTimestamp"].ToString();
                            _paymentResponse.channelId = _responseHead["channelId"].ToString();
                            _paymentResponse.version = _responseHead["version"].ToString();
                            _paymentResponse.merchantTransactionId = _responseBody["merchantTransactionId"].ToString();
                            _paymentResponse.paytmMid = _responseBody["paytmMid"].ToString();
                            _paymentResponse.paytmTid = _responseBody["paytmTid"].ToString();
                            _paymentResponse.resultStatus = resultinfo["resultStatus"].ToString();
                            _paymentResponse.resultCodeId = resultinfo["resultCodeId"].ToString();
                            _paymentResponse.resultCode = resultinfo["resultCode"].ToString();
                            _paymentResponse.resultMsg = resultinfo["resultMsg"].ToString();
                        }
                    }

                }
                catch (WebException ex)
                {
                    Stream s = ex.Response.GetResponseStream();
                    StreamReader sr = new StreamReader(s);
                    string m = sr.ReadToEnd();

                }
                return _paymentResponse;
            }
            else
            {
                return null;
            }
        }
        public PaymentResponse PaymentVerify(int? iTerminalID, string sTransactionID, string sRefNo)
        {
            if (iTerminalID == null) { return null; }
            atACCContextEntities db = atContext.CreateContext();
            PaymentTerminal entTerminal = db.PaymentTerminals.Where(x => x.id == iTerminalID).SingleOrDefault();
            if (entTerminal != null)
            {
                string sUrl = "";
                if (GlobalFunctions.strPaymentVerifyURL.Trim() != "")
                {
                    sUrl = GlobalFunctions.strPaymentVerifyURL;
                }
                else
                {
                    sUrl = @"https://securegw-stage.paytm.in/ecr/payment/status";
                }
                PaymentResponse _paymentResponse = new PaymentResponse();
                string paytmChecksum = "";
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                string dates = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                parameters.Add("paytmMid", entTerminal.PaytmMID); // put  mid
                parameters.Add("paytmTid", entTerminal.PaytmTID); //  put  tid
                parameters.Add("transactionDateTime", dates);
                parameters.Add("merchantTransactionId", sTransactionID);  //  unique  for  each
                parameters.Add("merchantReferenceNo", sRefNo);
                paytmChecksum = Paytm.Checksum.generateSignature(parameters, "nEdDmS8Ie4@ycPO!");    // put  staging merchant key
                Boolean veryfy = Paytm.Checksum.verifySignature(parameters, "nEdDmS8Ie4@ycPO!", paytmChecksum); // put  staging merchant key
                String Second_jason = new JavaScriptSerializer().Serialize(parameters);
                String Final_jason = "{\"head\":{\"version\":\"3.1\",\"requestTimeStamp\":\"" + dates + "\",\"channelId\":\"EDC\",\"checksum\":\"" + paytmChecksum + "\"},\"body\":" + Second_jason + "}";
                try
                {
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(sUrl);//Makes a request to uri
                    request.ContentType = "application/json";
                    request.MediaType = "application/json";
                    request.Accept = "application/json";
                    request.Method = "POST";
                    using (StreamWriter requestWriter2 = new StreamWriter(request.GetRequestStream()))//Write request data
                    {
                        requestWriter2.Write(Final_jason);

                    }
                    string responseData = string.Empty;
                    using (StreamReader responseReader = new StreamReader(request.GetResponse().GetResponseStream()))// Send the 'WebRequest' and wait for response..and  Obtain a 'Stream' object associated with the response object.
                    {
                        responseData = responseReader.ReadToEnd();
                        Dictionary<string, Object> _resPonse = new Dictionary<string, object>();
                        _resPonse = new JavaScriptSerializer().Deserialize<Dictionary<string, Object>>(responseData);
                        if (_resPonse.Count == 2)
                        {
                            Dictionary<string, Object> _responseHead = (Dictionary<string, Object>)_resPonse["head"];
                            Dictionary<string, Object> _responseBody = (Dictionary<string, Object>)_resPonse["body"];
                            Dictionary<string, Object> resultinfo = (Dictionary<string, Object>)_responseBody["resultInfo"];

                            _paymentResponse.responseTimeStamp = _responseHead["responseTimestamp"].ToString();
                            _paymentResponse.channelId = _responseHead["channelId"].ToString();
                            _paymentResponse.version = _responseHead["version"].ToString();
                            _paymentResponse.merchantTransactionId = _responseBody["merchantTransactionId"].ToString();
                            _paymentResponse.paytmMid = _responseBody["paytmMid"].ToString();
                            _paymentResponse.paytmTid = _responseBody["paytmTid"].ToString();
                            _paymentResponse.resultStatus = resultinfo["resultStatus"].ToString();
                            _paymentResponse.resultCodeId = resultinfo["resultCodeId"].ToString();
                            _paymentResponse.resultCode = resultinfo["resultCode"].ToString();
                            _paymentResponse.resultMsg = resultinfo["resultMsg"].ToString();

                        //    _paymentResponse.transactionDateTime = _responseBody["transactionDateTime"].ToString();
                            _paymentResponse.acquirementId = _responseBody["acquirementId"]==null?"": _responseBody["acquirementId"].ToString();
                            _paymentResponse.issuerMaskCardNo = _responseBody["issuerMaskCardNo"]==null?"": _responseBody["issuerMaskCardNo"].ToString();
                            _paymentResponse.issuingBankName = _responseBody["issuingBankName"]==null?"": _responseBody["issuingBankName"].ToString();
                            _paymentResponse.bankResponseMessage = _responseBody["bankResponseMessage"]==null?"": _responseBody["bankResponseMessage"].ToString();
                            _paymentResponse.bankMid = _responseBody["bankMid"]==null?"": _responseBody["bankMid"].ToString();
                        }
                    }

                }
                catch (WebException ex)
                {
                    Stream s = ex.Response.GetResponseStream();
                    StreamReader sr = new StreamReader(s);
                    string m = sr.ReadToEnd();

                }
                return _paymentResponse;
            }
            else
            {
                return null;
            }
        }
    }
    public class PaymentResponse
    {
        public string responseTimeStamp { get; set; }
        public string channelId { get; set; }
        public string version { get; set; }
        public string merchantTransactionId { get; set; }
        public string paytmMid { get; set; }
        public string paytmTid { get; set; }
        public string resultStatus { get; set; }
        public string resultCodeId { get; set; }
        public string resultCode { get; set; }
        public string resultMsg { get; set; }
        public string transactionDateTime { get; set; }
        public string acquirementId { get; set; }
        public string issuerMaskCardNo { get; set; }
        public string issuingBankName { get; set; }
        public string bankResponseMessage { get; set; }
        public string bankMid { get; set; }
        public string bankTid { get; set; }
        
        


    }
   
}
