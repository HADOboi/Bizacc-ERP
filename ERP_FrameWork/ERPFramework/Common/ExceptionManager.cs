using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using atACC.CommonMessages;
//using atACC.Common;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using atACC.CommonExtensions;
using System.IO;

namespace atACCFramework.Common
{
    public class ExceptionManager:Exception
    {
        public ExceptionManager()
        {
        }
        public static void Publish(Exception ex, EventLogEntryType entryType)
        {
            try
            {
                StringBuilder sEventData = new StringBuilder();
                sEventData.Length = 0;

                string sSource = GlobalVariables.ApplicationName + "_Log"; 
                string sLog = GlobalVariables.ApplicationName + "_Log";
                if (!EventLog.SourceExists(sSource))
                EventLog.CreateEventSource(sSource, sLog);
                sEventData.Append("-------------------------" + Environment.NewLine);
                sEventData.Append(" Exception "  + Environment.NewLine);
                sEventData.Append("-------------------------" + Environment.NewLine);
                sEventData.Append(ex.Message + Environment.NewLine + Environment.NewLine);				
                //sEventData.Append(" Source:\n " + ex.Source + "\n\n");
				//sEventData.Append(ex.StackTrace + Environment.NewLine + Environment.NewLine);
				//sEventData.Append(" TargetSite :\n " + ex.TargetSite.Name + " || " + ex.TargetSite.Module.Name + "\n\n");
				int i = 0;
				AppendInnerExceptions(ex, sEventData, ref i);

                SaveToFile(sEventData.ToString());
				EventLog.WriteEntry(sSource.Replace("atACC", "ERP"), sEventData.ToString(), entryType);
				//SendMail(sEventData.ToString());
            }
            catch (Exception) { }
        }
		private static void SaveToFile(string sMsg)
		{
			try
			{
				string sFolder = Application.StartupPath + "\\ErrorLog";
				if (!System.IO.Directory.Exists(sFolder))
					System.IO.Directory.CreateDirectory(sFolder);

				string sFile = sFolder + "\\" + DateTime.Now.ToString("yyyy-MM-dd HH-mm") + ".txt";
				if (File.Exists(sFile))
					File.Delete(sFile);
				File.WriteAllText(sFile, sMsg);
			}
			catch { }
		}
		private static void AppendInnerExceptions(Exception ex, StringBuilder sEventData, ref int i)
		{
            if (ex.InnerException != null)
            {
				i++;
				sEventData.Append("-------------------------" + Environment.NewLine);
				sEventData.Append(" Inner Exception " + i.ToString() + Environment.NewLine);
				sEventData.Append("-------------------------" + Environment.NewLine);
				sEventData.Append(ex.InnerException.Message + Environment.NewLine + Environment.NewLine);
                //sEventData.Append(" Source:\n " + ex.InnerException.Source + "\n\n");
                //sEventData.Append(" StackTrace:\n " + ex.InnerException.StackTrace + "\n\n");
                //if (ex.InnerException.TargetSite != null)
                //    sEventData.Append(" TargetSite:\n " + ex.InnerException.TargetSite.Name + " || " + ex.InnerException.TargetSite.Module.Name + "\n\n");
                AppendInnerExceptions(ex.InnerException, sEventData, ref i);
            }
        }
		private static Exception GetInnerException(Exception ex)
		{
			if (ex.InnerException != null)
				return GetInnerException(ex.InnerException);
			else
				return ex;

        }
		public static void Publish(Exception ex)
		{
			Publish(ex, EventLogEntryType.Error);
		}
		/// <summary>
		/// Show warning message to the user if exception is identified. 
		/// Publish to event log and show error message to the user if exception is not identified.
		/// </summary>
		/// <param name="ex"></param>
		/// <param name="operation"></param>
        public static void Process(Exception ex, ENOperation operation = atACC.CommonExtensions.ENOperation.None)
		{
			MessageBoxIcon msgIcon ;
			string msg = ExceptionManager.GetIdentifiedExceptionMessage(ex);

			if(msg == string.Empty)  // Exception is not identified
			{
				Publish(ex, EventLogEntryType.Error);
				msgIcon = MessageBoxIcon.Error;
				msg = GetInnerException(ex).Message.Replace("atACC", "ERP");
				MessageBox.Show(msg, MessageKeys.MsgApplicationName, MessageBoxButtons.OK, msgIcon);
			}
			else
			{
				Publish(ex, EventLogEntryType.Warning);
				msgIcon = MessageBoxIcon.Warning;
				MessageBox.Show(msg, MessageKeys.MsgApplicationName, MessageBoxButtons.OK, msgIcon);
			}
					
		}
		public static void SendMail(string sMsg)
        {
			try
			{
				MailMessage message = new MailMessage();
				SmtpClient smtp = new SmtpClient();
				message.From = new MailAddress("cybrixg@gmail.com");
				message.To.Add(new MailAddress("cybrixg@gmail.com"));
				message.Subject = "CYBRIX ERP Exception from " + GlobalFunctions2.sCompanyName;
				message.Body = sMsg;
				smtp.Port = 587;
				smtp.Host = "smtp.gmail.com"; //for gmail host  
				smtp.EnableSsl = true;
				smtp.UseDefaultCredentials = false;
				smtp.Credentials = new NetworkCredential("cybrixg@gmail.com", "$#@adminteam#");
				smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
				smtp.Send(message);
			}
			catch{ }
		}
		/// <summary>
		/// Return message according to known exception else return null
		/// </summary>
		/// <param name="ex"></param>
		/// <returns></returns>
		public static string GetIdentifiedExceptionMessage(Exception ex)
		{
			string msg;
			string result = string.Empty;

			do
			{
				msg = ex.Message;

				if (msg.Contains("The DELETE statement conflicted with the REFERENCE constraint") ||
					msg.Contains("The DELETE statement conflicted with the SAME TABLE REFERENCE constraint"))
				{
					if (msg.Contains("column 'FK_UnitID'"))
						result = MessageKeys.MsgReferenceExistUnitCouldNotBeDeleted;
					else if (msg.Contains("column 'FK_BatchID'"))
						result = MessageKeys.MsgReferenceExistBatchCouldNotBeDeleted;
					else if (msg.Contains("column 'FK_RateID'"))
						result = MessageKeys.MsgReferenceExistMultirateCouldNotBeDeleted;
					else
						result = MessageKeys.MsgReferenceExistCouldNotBeDeleted;
				}
				else if (msg.Contains("A transport-level error has occurred when receiving results from the server"))
				{
					result = MessageKeys.MsgServerConnectionHasLostPleaseTryAgain;
				}
				else if (msg.Contains("A network-related or instance-specific error occurred while establishing a connection to SQL Server. The server was not found or was not accessible."))
				{
					result = MessageKeys.MsgServerConnectionHasLostPleaseTryAgain;
				}
				ex = ex.InnerException;
			}
			while (ex != null && result == string.Empty);
			return result;
		}
		public static string GetDefaultExceptionMessage(ENOperation operation)
		{
			switch(operation)
			{
				case ENOperation.AfterDelete:
					return MessageKeys.MsgExceptionOccurredAfterDeleting;
				case ENOperation.AfterSave:
					return MessageKeys.MsgExceptionOccurredAfterSave;
				case ENOperation.Delete:
					return MessageKeys.MsgExceptionOccurredWhileDeleting;
				case ENOperation.Save:
					return MessageKeys.MsgExceptionOccurredWhileSaving;
				case ENOperation.Validate:
					return MessageKeys.MsgExceptionOccurredWhileValidating;
				case ENOperation.New:
					return MessageKeys.MsgExceptionOccuredWhileNewButtonClicked;
				case ENOperation.BeforeSearch:
					return MessageKeys.MsgExceptionOccurredBeforeSearching;
				case ENOperation.AfterSearch:
					return MessageKeys.MsgExceptionOccurredAfterSearching;
				case ENOperation.Initialise:
					return MessageKeys.MsgExceptionOccuredWhileIntialising;
				case ENOperation.AfterInitialise:
					return MessageKeys.MsgExceptionOccuredAfterInitialisation;
				case ENOperation.AfterEdit:
					return MessageKeys.MsgExceptionOccuredAfterEdit;
				case ENOperation.OK:
					return MessageKeys.MsgExceptionOccurredWhileOkButtonClicked;
				case ENOperation.Edit:
					return MessageKeys.MsgExceptionOccuredWhileEditClick;
				case ENOperation.Preview:
					return MessageKeys.MsgExceptionOccurredWhilePreviewClick;
				case ENOperation.HyperLinkClick:
					return MessageKeys.MsgExceptionOccuredatHyperLinkClick;
				case ENOperation.DesignClick:
					return MessageKeys.MsgExceptionOccurredWhileDesignClick;
				case ENOperation.SubReportProcess:
					return MessageKeys.MsgExceptionOccuredWhileSubReportProcessing;
				default:
					return MessageKeys.MsgExceptionOccurred;
			}
		}
    }
}
