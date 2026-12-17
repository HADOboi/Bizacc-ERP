using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;

namespace atACC.CRM.ORM.Classes
{
    public static class AccountLedgerExt
    {
        public static void CRMApplyAccountSecurity(this List<AccountLedger> entAccounts)
        {
            //if (!GlobalFunctions.blnLoginUserWiseAccountFiltering) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.PowerUser) { return; }
            //entAccounts.RemoveAll(x => !GlobalFunctions.entUserAccountIDs.Contains(x.id));

        }
        public static void CRMApplyAccountSecurity(this List<Party> entParties)
        {
            //if (!GlobalFunctions.blnLoginUserWiseAccountFiltering) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.PowerUser) { return; }
            //entParties.RemoveAll(x => !GlobalFunctions.entUserAccountIDs.Contains(Convert.ToInt32(x.FK_Account)));
        }
        public static void CRMApplyAccountGroupSecurity(this List<AccountGroup> entAccountGroups)
        {
            //if (!GlobalFunctions.blnLoginUserWiseAccountFiltering) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin) { return; }
            //if (GlobalFunctions.LoginUserID == (int)ENLoginUser.PowerUser) { return; }
            //entAccountGroups.RemoveAll(x => !GlobalFunctions.entUserAccountGroupIDs.Contains(x.id));

        }

    }
}
