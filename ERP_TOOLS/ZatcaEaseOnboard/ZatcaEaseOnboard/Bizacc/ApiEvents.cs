using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZatcaEaseOnboard
{
    public class ApiEvents
    {
        public event EventHandler Complete;
        public event EventHandler Error;
        protected virtual void OnComplete(EventArgs e)
        {
            EventHandler handler = Complete;
            handler?.Invoke(this, e);
        }
        protected virtual void OnError(EventArgs e)
        {
            EventHandler handler = Error;
            handler?.Invoke(this, e);
        }
        public void doComplete(string data, string VoucherNo, bool isSimplified, string invoiceHash)
        {
            ApiEventArgs ee = new ApiEventArgs();
            ee.Data = data;
            ee.VoucherNo = VoucherNo;
            ee.isSimplified = isSimplified;
            ee.invoiceHash = invoiceHash;
            OnComplete(ee);
        }
        public void doError(string data, Exception ex, string VoucherNo, bool isSimplified, string invoiceHash)
        {
            ApiEventArgs ee = new ApiEventArgs();
            ee.Error = data;
            ee.Ex = ex;
            ee.VoucherNo = VoucherNo;
            ee.isSimplified = isSimplified;
            ee.invoiceHash = invoiceHash;
            OnError(ee);
        }
    }
}
