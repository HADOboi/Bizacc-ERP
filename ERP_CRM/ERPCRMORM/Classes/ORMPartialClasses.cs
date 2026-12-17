using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Data.SqlClient;
using atACC.Common;
using System.ComponentModel;

namespace atACC.CRM.ORM
{
    public class ORMPartialClasses
    {

    }
    public partial class SalesTransactionDTL
    {
        public string Name { get; set; }
    }
    public partial class OpeningWarrantyDTL
    {
        public string Party { get; set; }
        public int ProductOrServiceType { get; set; }
        public string Name { get; set; }
    }
    public partial class WarrantyRenewalDTL
    {
        public int ProductOrServiceType { get; set; }
        public string Name { get; set; }
    }
}
