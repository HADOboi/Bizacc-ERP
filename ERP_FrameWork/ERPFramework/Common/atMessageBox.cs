using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using atACC.CommonExtensions;
//using atACC.Common;

namespace atACCFramework.Common
{
    public static class atMessageBox
    {
		public static DialogResult Show(string text)
		{
			return MessageBox.Show(text, MessageKeys.MsgApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		public static DialogResult Show(string text, MessageBoxButtons buttons)
		{
			MessageBoxIcon msgIcon;
			switch(buttons)
			{
				case MessageBoxButtons.AbortRetryIgnore:
				case MessageBoxButtons.RetryCancel:
					msgIcon = MessageBoxIcon.Warning;
					break;
				case MessageBoxButtons.OK:
				case MessageBoxButtons.OKCancel:
					msgIcon = MessageBoxIcon.Information;
					break;
				case MessageBoxButtons.YesNo:
				case MessageBoxButtons.YesNoCancel:
					msgIcon = MessageBoxIcon.Question;
					break;
				default:
					msgIcon = MessageBoxIcon.Information;
					break;
			}
			return MessageBox.Show(text, MessageKeys.MsgApplicationName, buttons, msgIcon);
		}
		public static DialogResult Show(string text, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			return MessageBox.Show(text, MessageKeys.MsgApplicationName, buttons, icon);
		}
		public static DialogResult Show(Exception ex)
		{
			return Show(ex, ENOperation.None, null);
		}
		public static DialogResult Show(Exception ex, ENOperation operation)
		{
			return Show(ex, operation, null);
		}
		public static DialogResult Show(Exception ex, ENOperation operation  , FormBase form )
		{
			string msg = ExceptionManager.GetIdentifiedExceptionMessage(ex);
			MessageBoxIcon msgIcon = MessageBoxIcon.Warning;
			
			if(msg == string.Empty)
			{
				msg = ex.Message.Replace("atACC", "ERP");
				if (ex.InnerException != null)
				{
					msg = ex.InnerException.Message.Replace("atACC", "ERP");
				}
				msgIcon = MessageBoxIcon.Error;
			}
			return MessageBox.Show(msg, MessageKeys.MsgApplicationName, MessageBoxButtons.OK, msgIcon);
		}
    }
}
