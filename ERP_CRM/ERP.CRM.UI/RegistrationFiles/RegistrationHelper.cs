using System;
using System.Collections.Generic;
using System.Linq;

using System.Data;
using atACC.Common;
using System.Management;
using LocalORM;
using AtCryptoGraphy2;
using System.Data.Objects;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;

namespace atACC.CRM.UI
{
    public class RegistrationHelper
    {
        #region Public Variables
        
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
        public bool isRegistered()
        {
#if DEBUG
            //return true;
#endif
            string sProductID =GetUUID();
            AtCryptoGraphy2.AtCryptoGraphy2 _crypto=new AtCryptoGraphy2.AtCryptoGraphy2();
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
                         && x.FK_Edition == (int)ENEditions.POSStandardEdition
                         && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.atACCPOS)
                         )
                         ||
                           (
                         x.FK_RegistrationMode == (int)ENRegistrationModes.OneTime
                         && x.FK_Edition == (int)ENEditions.PremiumEdition
                         && _crypto.IsKeyOK(x.RegistrationNo, sProductID, (int)ENEditionKeys.PremiumEdition)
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
                         && _crypto.IsKeyOK(x.RegistrationNo, sProductID + x.RandomPassword, (int)ENEditionKeys.PremiumEdition)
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
                GlobalFunctions.iCurrentRegistrationMode =(int)ENRegistrationModes.Demo;
                return false;
            }
        }
        #endregion
    }
}
