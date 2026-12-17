using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using atACC.Common;
using System.Management;
using LocalORM;
using atACC.CommonExtensions;

namespace atACC.HTL.UI
{
    public class RegistrationHelper
    {
        #region Public Variables
        public static string sRegistrationConnectionString = "server=199.79.62.23;User Id=atroot;Password=12345;database=atreport;max pool size=250";
        #endregion

        #region Public Methods
        
        public string GetUUID()
        {
            try
            {
                ManagementObjectCollection instances = new ManagementClass("Win32_ComputerSystemProduct").GetInstances();
                string str = "";
                foreach (ManagementObject obj2 in instances)
                {
                    str = obj2["UUID"].ToString();
                    obj2.Dispose();
                }
                return str.Substring(1, 25);
            }
            catch (Exception)
            {
                return "";
            }
        }
        public string GetEditionName(ENEditions enEdition)
        {
            switch (enEdition)
            {
                case ENEditions.BasicEdition:
                    return "Standard Edition";
                case ENEditions.StandardEdition:
                    return "Premium Edition";
                case ENEditions.PremiumEdition:
                    return "Platinum Edition";
                default:
                    return "";
            }
        }
        public bool isRegistered()
        {
#if DEBUG
            return true;
#endif
            string sProductID = GetUUID();
            AtCryptoGraphy2.AtCryptoGraphy2 _crypto = new AtCryptoGraphy2.AtCryptoGraphy2();
            SettingsDbEntities sdb = new SettingsDbEntities();
            List<Registration> entRegistration = sdb.Registrations.ToList();

            var _registrations = entRegistration.Where(x => (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                       && x.FK_Edition == (int)ENEditions.BasicEdition
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.BasicEdition)
                       )
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                       && x.FK_Edition == (int)ENEditions.StandardEdition
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.StandardEdition)
                       )
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                       && x.FK_Edition == (int)ENEditions.PremiumEdition
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.PlatinumEdition)
                       )
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                       && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.BasicEdition)
                       )
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                       && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.StandardEdition)
                       )
                       ||
                       (
                       x.FK_RegistrationMode == (int)ENRegistrationModes.Subscription
                       && x.SubscriptionEndDate.Value.Date >= DateTime.Now.Date && x.RegistrationDate.Value.Date <= DateTime.Now.Date
                       && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.PlatinumEdition)
                       )
                       ).OrderByDescending(x => x.id).ToList();
            if (_registrations.Count > 0)
            {
                if (_registrations != null)
                {
                    GlobalFunctions.iCurrentRegistrationMode = (int)_registrations.First().FK_RegistrationMode;
                    GlobalFunctions.iCurrentEdition = (int)_registrations.First().FK_Edition;
                }
                return true;
            }
            else
            {
                GlobalFunctions.iCurrentRegistrationMode = (int)ENRegistrationModes.Demo;
                return false;
            }
        }
        #endregion
    }
}
