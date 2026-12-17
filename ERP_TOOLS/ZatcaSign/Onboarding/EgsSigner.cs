
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ZatcaEInvoicing;

namespace Onboarding
{
    public class EgsSigner
    {
        public static SignedInvoiceData GetSignedInvoice(string XMLData,string certificate,string private_key)
        {
            var _IHashingValidator = new HashingValidator();
            
            var _IEInvoiceValidator = new EInvoiceValidator();
            var _IEInvoiceSigningLogic = new EInvoiceSigningLogic();
            SignedInvoiceData signedInvoiceData = new SignedInvoiceData();
            //manage temp file
            Random rnd=new Random();
            string temfname = "temp" + rnd.Next(11111, 99999).ToString() + ".xml";
            try
            {
                if (System.IO.File.Exists(temfname))
                {
                    System.IO.File.Delete(temfname);
                }
                System.IO.File.WriteAllText(temfname, XMLData);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR ON DELETEING/CREATING TEMP XML FILE");
                Console.WriteLine(ex.ToString());
                return null;
            }
            
            if (certificate.Trim().Equals("nil"))
            {
                Console.WriteLine("No Certificate Found On onboarding.json , Cert Signer");
                return null;
            }
            if (private_key.Trim().Equals("nil"))
            {
                Console.WriteLine("No Private Key Found On onboarding folder , Cert Signer");
                return null;
            }
            //end certificate management
            //generate invoice hash
            bool isValid = true;
            //sign the invoice
            Result objResult = new Result();
            objResult = _IEInvoiceSigningLogic.SignDocument(temfname, Utils.Base64Decode(certificate), private_key);
            Result[] resarray = objResult.lstSteps.ToArray();
            for (int i = 0; i < resarray.Length; i++)
            {
                Console.WriteLine(resarray[i].ResultedValue + "<-->" + resarray[i].ErrorMessage + "<-->" + resarray[i].Operation + "\n");
            }

            if (objResult.IsValid)
            {
                signedInvoiceData.SignedInvoice = objResult.ResultedValue;
                try
                {
                    System.IO.File.WriteAllText(temfname, objResult.ResultedValue);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("WRITE temp.xml failed");
                    Console.WriteLine(ex.ToString()); return null;

                }
            }
            else
            {
                Console.WriteLine("ERROR GENERATING SIGNED INVOICE " + objResult.ErrorMessage);
                isValid = false;
                return null;
            }
            //end sign the invoice

            objResult = _IHashingValidator.GenerateEInvoiceHashing(temfname);
            if (objResult.IsValid)
            {
                signedInvoiceData.InvoiceHash = objResult.ResultedValue;
            }
            else
            {
                Console.WriteLine("ERROR GENERATING INVOICE HASH " + objResult.ErrorMessage);
                isValid = false;
                return null;
            }
            //end generate invoice hash
            //generate Qr Code
            objResult = QRCodeTools.GenerateEInvoiceQRCode(temfname);

            if (objResult.IsValid)
            {
                signedInvoiceData.QrCode = objResult.ResultedValue;
            }
            else
            {
                Console.WriteLine("ERROR GENERATING QRCODE " + objResult.ErrorMessage);
                isValid = false;
                return null;
            }
            //end generate qrcode

            signedInvoiceData.IsValid = isValid;
            signedInvoiceData.Uuid = FindUUID(signedInvoiceData.SignedInvoice);
            try
            {
                if (System.IO.File.Exists(temfname))
                {
                    System.IO.File.Delete(temfname);
                }
            }
            catch (Exception eee) { }
            return signedInvoiceData;
        }
        static string FindUUID(string input)
        {
            // Define a regular expression pattern for UUID
            string pattern = @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";

            // Use Regex to find matches
            Regex regex = new Regex(pattern);
            Match match = regex.Match(input);

            // Check if a match is found
            if (match.Success)
            {
                return match.Value;
            }
            else
            {
                return null;
            }
        }
    }
}
