using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.EntityClient;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data;
using atACCFramework.Common;
using System.IO;
using System.Net;

namespace atACC.Common
{
    public class SMSHelper
    {
        public static string SMSProvider { get; set; }
        public static string SMSusername { get; set; }
        public static string SMSpassword { get; set; }
        public static string SMSSenderID { get; set; }
        public static int SMSpriority { get; set; }
        public static bool SMSblnSendSMSToParty { get; set; }
        public static bool SMSblnSendSMSToAgent { get; set; }
        public static string SMSPartyTemplateFileName { get; set; }
        public static string SMSAgentTemplateFileName { get; set; }
        public static void LoadSMSSettings()
        {
            SMSProvider = ""; SMSusername = ""; SMSpassword = "";
            SMSSenderID = ""; SMSpriority = 0;
            SMSblnSendSMSToParty = false;
            SMSblnSendSMSToAgent = false;
            SMSPartyTemplateFileName = "";
            SMSAgentTemplateFileName = "";

            SqlHelper _sqlHelper = new SqlHelper();
            DataTable dtSMS = new DataTable();
            string sql = "select SMSProvider,SMSUserName,SMSPassword,SenderID,Priority,PartySMS,AgentSMS,PartySMSTemplate,AgentSMSTemplate from TB_ADM_SMSSetting ";
            dtSMS = _sqlHelper.FillData(sql);
            if (dtSMS.Rows.Count > 0)
            {
                SMSProvider = dtSMS.Rows[0]["SMSProvider"].ToString();
                SMSusername = dtSMS.Rows[0]["SMSUserName"].ToString();
                SMSpassword = dtSMS.Rows[0]["SMSPassword"].ToString();
                SMSSenderID = dtSMS.Rows[0]["SenderID"].ToString();
                SMSpriority = dtSMS.Rows[0]["Priority"].ToString().ToInt32();
                SMSblnSendSMSToParty = dtSMS.Rows[0]["PartySMS"].ToString().ToBool();
                SMSblnSendSMSToAgent = dtSMS.Rows[0]["AgentSMS"].ToString().ToBool();
                SMSPartyTemplateFileName = dtSMS.Rows[0]["PartySMSTemplate"].ToString();
                SMSAgentTemplateFileName = dtSMS.Rows[0]["AgentSMSTemplate"].ToString();
            }
        }
        public static string SendSMSBash(string sphoneNos, string sMessage)
        {
            try
            {
                string sActualPriority, strUrl = "";
                if (SMSpriority == 0)
                {
                    sActualPriority = "dnd";
                }
                else
                {
                    sActualPriority = "ndnd";
                }
                if (SMSProvider == "QatarSMS")
                {
                    strUrl = @"http://www.qatarsms.net/api/?username=" + SMSusername;
                    strUrl += " &password=" + SMSpassword;
                    strUrl += " &sms =" + sMessage;
                    strUrl += " &mobile=" + sphoneNos;
                    strUrl += " &binary= 0";
                }
                else if (SMSProvider == "MobishastraUAE")
                {
                    strUrl = "http://mshastra.com/sendurlcomma.aspx?user=" + SMSusername;
                    strUrl += " &pwd=" + SMSpassword;
                    strUrl += " &senderid=" + SMSSenderID;
                    strUrl += " &mobileno=" + sphoneNos;
                    strUrl += " &msgtext=" + sMessage;
                    strUrl += " &priority=High&CountryCode=ALL";
                }
                else if (SMSProvider == "Magnus")
                {
                    strUrl = @"http://itsmagnus.w2wts.com/API_SendSMS.aspx?User=" + SMSusername;
                    strUrl += " &passwd=" + SMSpassword;
                    strUrl += " &mobilenumber=" + sphoneNos;
                    strUrl += " &message=" + sMessage;
                    strUrl += " &sid=" + SMSSenderID;
                    strUrl += " &mtype=N&DR=N ";
                }
                else if (SMSProvider == "BhashSMS")
                {
                    strUrl = @"http://bhashsms.com/api/sendmsg.php?user=" + SMSusername;
                    strUrl += " &pass=" + SMSpassword;
                    strUrl += " &sender=" + SMSSenderID;
                    strUrl += " &phone=" + sphoneNos;
                    strUrl += " &text=" + sMessage;
                    strUrl += " &priority=" + sActualPriority;
                    strUrl += " &stype=normal";
                }
                else if (SMSProvider == "Infobip")
                {
                    strUrl = "https://4wv18.api.infobip.com/?from=" + SMSusername;
                    strUrl += "&to=" + sphoneNos;
                    strUrl += "&text=" + sMessage;
                }
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strUrl);
                string sRespose = "";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    sRespose = reader.ReadToEnd();
                }
                return sRespose;
            }
            catch(Exception ex)
            {
                throw ex;
            }
       }
       
    }
}
