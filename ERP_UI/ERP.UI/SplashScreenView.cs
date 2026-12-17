using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.Common;
using System.IO;
using System.Diagnostics;
using System.Windows.Interop;

namespace atACC.UI
{
    public partial class SplashScreenView : FormBase
    {

        int i = 0;
		string _msg = "";
        string _msg2 = "";
        string _char = "҉";
        public SplashScreenView()
        {
            InitializeComponent();
            i = 0;
			this.Text = MessageKeys.MsgApplicationName;
            if (MessageKeys.MsgApplicationName == "BIZACC ERP")
            {
                if (GlobalFunctions.POSMode)
                    this.BackgroundImage = Properties.Resources.SplashScreenPOS;
            }
            else if(MessageKeys.MsgApplicationName == "DATAPOS ERP")
            {
                this.BackgroundImage = Properties.Resources.SplashScreenDATAPOS;
            }
            else if (MessageKeys.MsgApplicationName.Contains("LANOVIZ"))
            {
                this.BackgroundImage = Properties.Resources.SplashScreenLANOVIZ;
            }
            else if (MessageKeys.MsgApplicationName.Contains("DATAEX"))
            {
                this.BackgroundImage = Properties.Resources.SplashScreenDATAEX;
                lblStat.ForeColor = lblStat2.ForeColor = Color.White;
            }
            else if (MessageKeys.MsgApplicationName.Contains("MAXYRA"))
            {
                this.BackgroundImage = Properties.Resources.Splash_MAXYRA;
                lblStat.ForeColor = lblStat2.ForeColor = Color.Blue;
            }
            else if (MessageKeys.MsgApplicationName.Contains("VYAVAHAR"))
            {
                this.BackgroundImage = Properties.Resources.SplashScreen_VYAVAHAR;
                lblStat.ForeColor = lblStat2.ForeColor = Color.Blue;
            }
            lblStat.Text = lblStat2.Text = "";
            tmr.Interval = 100;
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            tmr.Interval = 500;
            //switch (i % 300)
            //{
            //    case 0:
            //        //_msg = "Preparing Initial Connection Please Wait...";
            //        _msg = "";
            //        break;
            //    case 20:
            //        //_msg = "Checking for Updates...";
            //        _msg = _char;
            //        break;
            //    case 40:
            //        //_msg = "Launching... ";// + MessageKeys.MsgApplicationName;
            //        _msg = "" + _char + "     " + _char + "";
            //        break;
            //    case 60:
            //        _msg = "" + _char + "     " + _char + "     " + _char + "";
            //        break;
            //    case 80:
            //        _msg = "" + _char + "     " + _char + "     " + _char + "     " + _char + "";
            //        break;
            //    case 100:
            //        _msg = "" + _char + "     " + _char + "     " + _char + "     " + _char + "     " + _char + "";
            //        break;
            //    //case 120:
            //    //    _msg = "҉     ҉     ҉     ҉     ҉     ҉";
            //    //    break;
            //    //case 140:
            //    //    _msg = "҉     ҉     ҉     ҉     ҉     ҉     ҉";
            //    //    break;
            //    //case 160:
            //    //    _msg = "҉     ҉     ҉     ҉     ҉     ҉     ҉";
            //    //    break;
            //    //case 180:
            //    //case 200:
            //    //case 220:
            //    //case 240:
            //    //case 260:
            //    //case 280:
            //    //    _msg = "҉     ҉     ҉     ҉     ҉     ҉     ҉";
            //    //    break;

            //        //case 3:
            //        //    _msg = "Constructing Framework Data...";
            //        //    break;
            //        //case 5:
            //        //    _msg = "Loading Menu Data...";
            //        //    break;
            //        //case 7:
            //        //    _msg = "Loading all Entities...";
            //        //    break;
            //        //case 9:
            //        //    _msg = "Fetching ORM Mapping Cache...";
            //        //    break;
            //        //case 11:
            //        //    _msg = "Synchronising Relationships...";
            //        //    break;
            //        //case 13:
            //        //    _msg = "Loading Global Settings...";
            //        //    break;
            //        //case 15:
            //        //    _msg = "Checking for Updates...";
            //        //    break;
            //        //case 17:
            //        //    _msg = "Verifications Completed!";
            //        //    break;
            //        //case 19:
            //        //     _msg = "Launching " + MessageKeys.MsgApplicationName;
            //        //    break;
            //}           
            _msg = _msg2 = "";

            for(int c = 0;c < i && c < 5;c++)
            {
                _msg += _char + "         ";
                if (c > 0)
                    _msg2 += "         " + _char;
            }
            lblStat.Text =  _msg;
            lblStat2.Text = _msg2;
            
            i++;
        }

    }
}
