using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.CRM.ORM;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Windows.Forms;
using atACCFramework;
using atACCFramework.BaseClasses;
using System.Data;
using System.Data.SqlClient;
using atACC.CommonMessages;
using System.Net.Mail;

namespace atACC.CRM.Transactions
{
    public class EmailHelper : IDisposable
    {
        CRMCompany _company; 
        public EmailHelper()
        {
            using (atACCContextEntities3 dbCRM = atContext3.CreateContext())
            {

                _company = dbCRM.CRMCompanies.SingleOrDefault();
                sFrom = _company.Email;
                sLoginEmail = _company.Email;
                sLoginPassword = _company.EmailPassword;
                entAttachments = new List<Attachment>();
            }

        }
        public  string sFrom { get;set; }
        public  string sTo { get; set; }
        public string sCC { get; set; }
        public string sBCC { get; set; }
        public  string sSubject { get; set; }
        public  string sBody { get; set; }
        public  string sLoginEmail { get; set; }
        public  string sLoginPassword { get; set; }
        public List<Attachment> entAttachments;
        public  bool SendEmail()
        {
            try
            {
                using (SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com"))
                {
                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(sFrom);
                        mail.To.Add(sTo);
                        mail.CC.Add(sCC);
                        mail.Bcc.Add(sBCC);
                        mail.Subject = sSubject;
                        mail.Body = sBody;
                        mail.IsBodyHtml = true;
                        if (entAttachments.Count > 0)
                        {
                            foreach (Attachment att in entAttachments)
                            {
                                mail.Attachments.Add(att);
                            }
                        }
                        SmtpServer.Port = 587;
                        SmtpServer.UseDefaultCredentials = true;
                        SmtpServer.Credentials = new System.Net.NetworkCredential(sLoginEmail, sLoginPassword);
                        SmtpServer.EnableSsl = true;
                        SmtpServer.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void Dispose()
        {
            sBody = "";
        }
    }
}
