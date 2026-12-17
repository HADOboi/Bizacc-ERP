using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACCORM;
using LocalORM;

namespace GSTReturn
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] sArgs)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			using(SettingsDbEntities sdb = new SettingsDbEntities())
			{
				ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
				GlobalFunctions.DbUserName = serverDetail.ServerUserName;
				GlobalFunctions.DbPassword = serverDetail.ServerPassword;
			}
			MessageKeys.MsgApplicationName = sArgs[0];
			GlobalFunctions.ServerName = sArgs[1];
			GlobalFunctions.DatabaseName = sArgs[2];
			GlobalFunctions.GenerateEntityConnection();

			DateTime dtFrom = Convert.ToDateTime(sArgs[3]);
			DateTime dtTo = Convert.ToDateTime(sArgs[4]);
			int iReturnType = Convert.ToInt32(sArgs[5]);
			Application.Run(new Return(dtFrom, dtTo, iReturnType));
		}
	}
}
