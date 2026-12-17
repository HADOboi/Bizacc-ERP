using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;



namespace RMS.SubForms
{
    public partial class WeighScaleSettingView : FormBase
    {
        #region Private Variable
        bool blnNewRecord = false;
        
        #endregion

        #region Constructor
        public WeighScaleSettingView()
        {
            InitializeComponent();
           
            ReloadSetting();
        }
        #endregion

        #region Private Methods
        private void SaveSetting()
        {
            try
            {

                string sql = "delete from TB_ADM_WeighingScaleSettings";
                DbHelper.ExecuteNonQuery(sql);
                sql = @"insert into TB_ADM_WeighingScaleSettings(POSChar,PCodeLength,WeightWholeLength,WeightFractionLength,RateWholeLength
                ,RateFractionLength,CheckDigit) VALUES('" + txtposchar.Text + @"'," + txtpcodelength.Value.ToInt32()
                + @"," + txtWholepart.Value.ToInt32() + "," + txtFractionPart.Value.ToInt32() 
                + @"," + txtRateWholePart.Value.ToInt32() + "," + txtRateFractionPart.Value.ToInt32() + ",'" + txtCheckDigit.Text + "')";
                DbHelper.ExecuteNonQuery(sql);

                MessageBox.Show("Settings Saved!");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ReloadSetting()
        {
            string sql = "select POSChar,PCodeLength,WeightWholeLength,WeightFractionLength,RateWholeLength,RateFractionLength,CheckDigit from TB_ADM_WeighingScaleSettings";
            DataTable dtSettings = new DataTable();
            dtSettings = DbHelper.FillData(sql);
            if (dtSettings.Rows.Count >0)
            {
                txtposchar.Text = dtSettings.Rows[0]["POSChar"].ToString();
                txtpcodelength.Value = dtSettings.Rows[0]["PCodeLength"].ToString().ToInt32();
                txtWholepart.Value = dtSettings.Rows[0]["WeightWholeLength"].ToString().ToInt32();
                txtFractionPart.Value = dtSettings.Rows[0]["WeightFractionLength"].ToString().ToInt32();
                txtRateWholePart.Value = dtSettings.Rows[0]["RateWholeLength"].ToString().ToInt32();
                txtRateFractionPart.Value = dtSettings.Rows[0]["RateFractionLength"].ToString().ToInt32();
                txtCheckDigit.Text = dtSettings.Rows[0]["CheckDigit"].ToString();
            }
           
        }
        #endregion

        #region Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveSetting();
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void txtCheckDigit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
        #endregion
    }
}
