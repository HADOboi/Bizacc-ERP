using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public interface IKOTView
    {
        void ClearAll();
        void GetSeqNo(string sVoucherNo);
        void LoadVouchers();
        void ReLoadData(int id);
        void ReLoadData(string VoucherNo);
    }
}
