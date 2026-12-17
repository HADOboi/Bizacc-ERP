using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using LocalORM;
namespace atACC.ADM.Masters
{
    public partial class AboutUSView : FormBase
    {
        #region Constructor
        public AboutUSView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void lblClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void lblClose_MouseEnter(object sender, EventArgs e)
        {
            lblClose.ForeColor = Color.Crimson;
        }
        private void lblClose_MouseLeave(object sender, EventArgs e)
        {
            lblClose.ForeColor = Color.DarkGray;
        }
        private void lblLink_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                lblLink.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                lblLink.LinkColor = Color.DarkMagenta;
                lblLink.ForeColor = Color.DarkMagenta;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void lblLink_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                lblLink.Font = new Font("Century Gothic", 11, FontStyle.Bold);
                lblLink.LinkColor = Color.Black;
                lblLink.ForeColor = Color.Black;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void AboutUSView_Load(object sender, EventArgs e)
        {
            try
            {
                if (GlobalFunctions.iCurrentRegistrationMode == (int)ENRegistrationModes.Demo)
                {
                    lblEdition.Text = MessageKeys.MsgApplicationName+ " - Demo Version";
                }
                else
                {
                    if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition)
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName+ " - Basic Edition";
                    }
                    else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.StandardEdition)
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName+" - Standard Edition";
                    }
                }
                lblVersion.Text = GlobalFunctions.BuildVersion;
                lblLink.Links.Add(0, 18, "http://www.atlanta-it.com");
                if (GlobalFunctions.iCurrentRegistrationMode == (int)ENRegistrationModes.Subscription)
                {
                    SettingsDbEntities sdb = new SettingsDbEntities();
                    Registration _registration = sdb.Registrations.Where(x => x.FK_RegistrationMode
                        == (int)ENRegistrationModes.Subscription)
                        .OrderByDescending(x => x.id).FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                lblLink.LinkVisited = true;
                System.Diagnostics.Process.Start("http://www.atlanta-it.com");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnGooglePlus_Click(object sender, EventArgs e)
        {
            try
            {
                //System.Diagnostics.Process.Start("https://plus.google.com/u/0/102461612652407119103");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnFacebook_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://www.facebook.com/atlanta.atacc");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnTwitter_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://twitter.com/atlanta_it");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnYouTube_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://www.youtube.com/user/AtlantaITSolutions");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
