using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Windows.Forms;
using atACCFramework;
using atACCFramework.BaseClasses;
using System.Data;
using System.Data.SqlClient;
using atACC.CommonMessages;
using System.Net.Mail;

namespace atACCFramework
{
    public class MailHelper:IDisposable
    {
        Company _company;
        public MailHelper()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                
                _company = db.Companies.SingleOrDefault();
                sFrom =  _company.Email;
                sLoginEmail = _company.Email;
                sLoginPassword =  _company.EmailPassword;
                sHost = _company.EmailHost;
                entAttachments = new List<Attachment>();
            }

        }
        public  string sFrom { get;set; }
        public  string sTo { get; set; }
        public  string sSubject { get; set; }
        public  string sBody { get; set; }
        public  string sLoginEmail { get; set; }
        public  string sLoginPassword { get; set; }
        public string sHost { get; set; }
        public  List<Attachment> entAttachments;
        public  bool SendEmail()
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls;
                using (SmtpClient SmtpServer = new SmtpClient(sHost))
                {
                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(sFrom);
                        mail.To.Add(sTo);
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
            entAttachments = null;
        }
       
    }
}
