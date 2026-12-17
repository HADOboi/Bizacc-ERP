using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
namespace RMS
{
    public class MailHelper:IDisposable
    {
      
        public MailHelper()
        {
           

        }
        public  string sFrom { get;set; }
        public  string sTo { get; set; }
        public  string sSubject { get; set; }
        public  string sBody { get; set; }
        public  string sLoginEmail { get; set; }
        public  string sLoginPassword { get; set; }
        public  List<Attachment> entAttachments;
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
