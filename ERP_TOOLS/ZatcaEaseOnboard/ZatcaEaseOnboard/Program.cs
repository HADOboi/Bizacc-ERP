using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEaseOnboard
{
    public static class Program
    {
        static void Main(string[] args)
        {
            DBManager.ConnString = args[1].Replace(",", " ");
            ZatcaSigner zatcaSigner = new ZatcaSigner();
            try
            {
                if (DBManager.CheckConnection())
                {
                    if (args[2] == "1")
                        zatcaSigner.SignInvoice(args[0].Replace(",", " ")).Wait();
                    else
                        zatcaSigner.SubmitInvoice(args[0].Replace(",", " ")).Wait();
                }
            }
            catch (Exception ex)
            {

                string sError = "";

                do
                {
                    sError += ex.Message + Environment.NewLine + Environment.NewLine;
                    ex = ex.InnerException;
                } while (ex != null);
                File.WriteAllText(Environment.CurrentDirectory + "\\ZATCA\\Error"+ args[2] + ".txt", sError);
                

            }
        }
    }
}
