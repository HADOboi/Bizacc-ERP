using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using System.Data.SqlClient;

namespace atACC.CRM.Masters.Classes
{
    public class GetAccounts
    {
        public List<AccountLedger> GetAccountLedgers(int iGrpID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
            List<AccountLedger> entAccountLedgers = dbCRM.AccountLedgers.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<AccountLedger> entFilteredProducts = (from prd in entAccountLedgers
                                                       join row in drows on prd.id equals row["id"].ToString().ToInt32()
                                                       select prd).OrderBy(x => x.LedgerName).ToList();
            return entFilteredProducts;
        }
        public List<AccountGroup> GetAccountGroups(int iGrpID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetGroups", sqlParameters);
            List<AccountGroup> entAccountGroup = dbCRM.AccountGroups.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<AccountGroup> entFilteredGroup = (from grp in entAccountGroup
                                                   join row in drows on grp.id equals row["id"].ToString().ToInt32()
                                                   select grp).ToList();

            if (GlobalFunctions.blnArabicAccountNameAndGroupName)
            {
                foreach (AccountGroup al in entFilteredGroup)
                {
                    if (al.GroupName2 != null && al.GroupName2 != "")
                    {
                        al.GroupName = al.GroupName2;
                    }
                }
            }
            return entFilteredGroup;
        }
    }
}
