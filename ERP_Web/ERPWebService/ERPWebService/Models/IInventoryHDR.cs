using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPWebAPI.Models
{
    public interface IInventoryHDR
    {
        System.Int32 id { get; set; }
        Nullable<global::System.Int32> ContextID { get; set; }
        Nullable<global::System.DateTime> VoucherDate { get; set; }
        Nullable<global::System.Int32> FK_DepoBranchID { get; set; }
        Nullable<global::System.Int32> FK_CashAccountID { get; set; }
        Nullable<global::System.Int32> LocationID { get; set; }
        Nullable<global::System.Decimal> ExRate { get; set; }
        Nullable<global::System.Int32> LoginUserID { get; set; }
        global::System.String VoucherNo { get; set; }
    }
    public partial class SalesHDR : IInventoryHDR
    {

    }
}
