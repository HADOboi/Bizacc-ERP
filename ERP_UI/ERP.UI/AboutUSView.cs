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
using atACC.UI.UIClasses;

namespace atACC.UI
{
    public partial class AboutUSView : FormBase
    {
        #region Constructor
        public AboutUSView()
        {
            InitializeComponent();
            //this.BackgroundImage = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.AboutUs);
            if (GlobalFunctions._oemData.ProductName == "atACC ERP")
            {
                btnGooglePlus.Visible = btnFacebook.Visible = btnTwitter.Visible = btnYouTube.Visible = true;
            }
            else
            {
                btnGooglePlus.Visible = btnFacebook.Visible = btnTwitter.Visible = btnYouTube.Visible = false;
            }
            if (MessageKeys.MsgApplicationName == "BIZACC ERP")
            {

            }
            else if (MessageKeys.MsgApplicationName == "DATAPOS ERP")
            {
                this.BackgroundImage = Properties.Resources.AboutUsDATAPOS;
                lblLink.Visible = lblMailId.Visible = false;
            }
            else if (MessageKeys.MsgApplicationName.Contains("LANOVIZ"))
            {
                this.BackgroundImage = Properties.Resources.AboutUsLANOVIZ;
                lblLink.Visible = lblMailId.Visible = false;
            }
            else if (MessageKeys.MsgApplicationName.Contains("DATAEX"))
            {
                this.BackgroundImage = Properties.Resources.AboutsUsDATAEX;
                lblLink.Visible = lblMailId.Visible = false;
                lblEdition.Top = lblEdition.Top + 30;
                lblBuildVersion.Top = lblBuildVersion.Top + 30;
                lblVersion.Top = lblVersion.Top + 30;
            }
            else if (MessageKeys.MsgApplicationName.Contains("MAXYRA"))
            {
                this.BackgroundImage = Properties.Resources.About_Us_MAXYRA;
                lblLink.Visible = lblMailId.Visible = false;                
            }
            else if (MessageKeys.MsgApplicationName.Contains("VYAVAHAR"))
            {
                this.BackgroundImage = Properties.Resources.AboutUs_VYAVAHAR;
                lblLink.Visible = lblMailId.Visible = false;
            }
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
            lblClose.ForeColor = Color.DimGray;
        }
        private void lblLink_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                lblLink.Font = new Font("Segoe UI", 12, FontStyle.Bold);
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
                lblLink.Font = new Font("Segoe UI", 11, FontStyle.Bold);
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
                    if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition || GlobalFunctions.iCurrentEdition == (int)ENEditions.POSStandardEdition)
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName+ " - Basic Edition";
                    }
                    else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.StandardEdition)
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName+" - Standard Edition";
                    }
                    else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.PremiumEdition)
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName + " - Premium Edition";
                    }
                    else
                    {
                        lblEdition.Text = MessageKeys.MsgApplicationName;
                    }
                }
                if (GlobalFunctions._oemData.ProductName == "ZRES ERP")
                {
                    lblEdition.Top -= 100;
                    lblBuildVersion.Top -= 100;
                    lblVersion.Top -= 100;                    
                }
                if (lblEdition.Text.Contains("Basic"))
                    lblEdition.Text = lblEdition.Text.Replace("Basic", "Standard");
                else if (lblEdition.Text.Contains("Standard"))
                    lblEdition.Text = lblEdition.Text.Replace("Standard", "Premium");
                else if (lblEdition.Text.Contains("Premium"))
                    lblEdition.Text = lblEdition.Text.Replace("Premium", "Platinum");
                lblVersion.Text = UICommon.GetVersionFormat(GlobalFunctions.BuildVersion);
                //lblLink.Links.Add(0, 18, "http://www.atlanta-it.com");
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
                System.Diagnostics.Process.Start("http://www.bizaccglobal.com");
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
                //System.Diagnostics.Process.Start("https://www.facebook.com/atlanta.atacc");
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
                //System.Diagnostics.Process.Start("https://twitter.com/atlanta_it");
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
                //System.Diagnostics.Process.Start("https://www.youtube.com/user/AtlantaITSolutions");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        private void lblMailId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clipboard.SetText("sales@bizaccglobal.com");
            atMessageBox.Show("Email ID Copied to Clipboard.");
        }
    }
}
