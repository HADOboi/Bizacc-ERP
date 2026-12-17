using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEaseOnboard
{
    public class ApiEventArgs : EventArgs
    {
        public string Data { get; set; }
        public string Error { get; set; }
        public string VoucherNo { get; set; }

        public bool isSimplified { get; set; }
        public string invoiceHash { get; set; }
        public Exception Ex { get; set; }
    }
}
