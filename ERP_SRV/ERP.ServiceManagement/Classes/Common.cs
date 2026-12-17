using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using System.Reflection;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using atACC.ANI.Transactions;
namespace atACC.ServiceManagement
{
    public class Common
    {
       public static bool isDispatched(string sJobCardNo)
        {
            atACCContextEntities db2 = atContext.CreateContext();
            int iDispatchID =(int) ENMVServiceStatus.Dispatched;
             if(db2.ServiceDispatches.Where(x => x.JobCardNo == sJobCardNo).Any())
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }
}
