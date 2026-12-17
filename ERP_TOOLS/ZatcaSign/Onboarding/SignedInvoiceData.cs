using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class SignedInvoiceData
    {
        private bool _IsValid;
        private string _InvoiceHash;
        private string _QrCode;
        private string _SignedInvoice;
        private string _uuid;

        public bool IsValid { get => _IsValid; set => _IsValid = value; }
        public string InvoiceHash { get => _InvoiceHash; set => _InvoiceHash = value; }
        public string QrCode { get => _QrCode; set => _QrCode = value; }
        public string SignedInvoice { get => _SignedInvoice; set => _SignedInvoice = value; }
        public string Uuid { get => _uuid; set => _uuid = value; }
        public SignedInvoiceData() { }
    }
}
