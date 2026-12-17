using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEInvoicing
{
    public class StepResult
    {
        public string StepName { get; set; }

        public bool IsValid { get; set; }

        public List<string> ErrorMessages { get; set; }

        public List<string> WarningMessages { get; set; }

        public Exception Exception { get; set; }

        public string ResultedValue { get; set; }

        public StepResult(string stepName)
        {
            StepName = stepName;
            IsValid = false;
            ErrorMessages = new List<string>();
            WarningMessages = new List<string>();
        }
    }
}
