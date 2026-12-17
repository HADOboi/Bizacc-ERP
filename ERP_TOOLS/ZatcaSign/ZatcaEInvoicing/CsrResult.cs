using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEInvoicing
{
    public class CsrResult
    {
        public bool IsValid { get; set; }

        public List<string> ErrorMessages { get; set; } = new List<string>();

        public string PublicKey { get; set; }
        public string Csr { get; set; }

        public string PrivateKey { get; set; }

        public List<StepResult> Steps { get; set; } = new List<StepResult>();


        public void SaveCsrToFile(string filePath)
        {
            File.WriteAllText(filePath, Csr);
        }

        public void SavePrivateKeyToFile(string filePath)
        {
            File.WriteAllText(filePath, PrivateKey);
        }
    }
}
