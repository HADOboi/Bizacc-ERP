using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCFramework.BaseClasses;

namespace atACCFramework
{
   public interface IPOSView
    {
        void LoadVouchers();
        void ReLoadData(int id);
        void ReLoadData(string VoucherNo);
        void ClearAll();
        void GetSeqNo(string sVoucherNo);
       
    }
}
