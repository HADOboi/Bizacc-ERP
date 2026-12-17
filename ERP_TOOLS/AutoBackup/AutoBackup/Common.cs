using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.AutoBackupProcess
{
public enum ENActionType
{
    Login=0,
    Logoff=1
}
   public class Common
    {
       public static ENActionType CurrentAction { get; set; }
       public static bool IsBackupAllCompanies { get; set; }
    }
}
