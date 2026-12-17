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
using System.Data.SqlClient;
using System.Data.SqlServerCe;
using atACC.Framework.NepaliDateConversion;
namespace atACC.ANI.Settings
{
    public partial class SMSSettingsView : FormBase
    {
        public SMSSettingsView()
        {
            InitializeComponent();
        }
        private void btnPartySMSTemplate_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            opn.Title = "Select template for Party SMS";
            if (opn.ShowDialog()==DialogResult.OK)
            {
                txtpartysmstemplate.Text = opn.FileName;
            }
        }
        private void btnAgentSMSTemplate_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            opn.Title = "Select template for Agent SMS";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                txtagentsmstemplate.Text = opn.FileName;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            SqlHelper _sqlhelper = new SqlHelper();
            string sql = "delete from TB_ADM_SMSSetting ";
            _sqlhelper.ExecuteNonQuery(sql);
            int iPriority = 0;
            if(cmbpriority.Text== "Promotional")
            {
                iPriority = 0;
            }
            else
            {
                iPriority = 1;
            }
            sql = "insert into TB_ADM_SMSSetting(SMSProvider,SMSUserName,SMSPassword,SenderID,Priority,PartySMS,AgentSMS,PartySMSTemplate,AgentSMSTemplate)";
            sql = sql + " values('" + cmbsmsprovider.Text + "','" + txtusername.Text + "','" + txtpassword.Text + "','" + txtsenderid.Text + "'";
            sql = sql + "," + iPriority + "," + (chksendsmstoparty.Checked ? 1 : 0) + "," + (chksendsmstoagent.Checked ? 1 : 0) + ",'" + txtpartysmstemplate.Text + "','" + txtagentsmstemplate.Text + "')";
            _sqlhelper.ExecuteNonQuery(sql);
            MessageBox.Show("SMS Settings Saved!");
            this.DialogResult = DialogResult.OK;
        }
        private void SMSSettingsView_Load(object sender, EventArgs e)
        {
            SqlHelper _sqlhelper = new SqlHelper();
            string sql = "select SMSProvider,SMSUserName,SMSPassword,SenderID,Priority,PartySMS,AgentSMS,PartySMSTemplate,AgentSMSTemplate from TB_ADM_SMSSetting";
            DataTable dtSMS = new DataTable();
            dtSMS = _sqlhelper.FillData(sql);
            if(dtSMS.Rows.Count>0)
            {
                 cmbsmsprovider.Text= dtSMS.Rows[0]["SMSProvider"].ToString();
                 txtusername.Text = dtSMS.Rows[0]["SMSUserName"].ToString();
                txtpassword.Text = dtSMS.Rows[0]["SMSPassword"].ToString();
                txtsenderid.Text = dtSMS.Rows[0]["SenderID"].ToString();
                cmbpriority.Text = (dtSMS.Rows[0]["Priority"].ToString().ToInt32() == 0 ? "Promotional" : "Transactional");
                chksendsmstoparty.Checked = dtSMS.Rows[0]["PartySMS"].ToString().ToBool();
                chksendsmstoagent.Checked = dtSMS.Rows[0]["AgentSMS"].ToString().ToBool();
                txtpartysmstemplate.Text=dtSMS.Rows[0]["PartySMSTemplate"].ToString();
                txtagentsmstemplate.Text = dtSMS.Rows[0]["AgentSMSTemplate"].ToString();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
    }
}
