using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using atACC.CommonExtensions;

namespace ERPWebAPI
{
    public class UserLogin
    {
        public string name { get; set; }
        public string pass { get; set; }
        public DataTable ValidateUser(string userName, string password)
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.FillData(@"select * from TB_ADM_LoginUser LU 
                                        join TB_ADM_Employee E on LU.FK_EmployeeID = E.id where UserName = '" + userName 
                + "' and [Password] = '" + password + "' and E.Status = 1 and mobileLogin = 1");
        }

        
    }
}