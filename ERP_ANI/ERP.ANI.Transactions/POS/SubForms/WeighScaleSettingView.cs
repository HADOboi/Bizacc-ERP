using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCORM;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using LocalORM;
namespace atACC.ANI.Transactions
{
    public partial class WeighScaleSettingView : BFormBase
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
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                WeighScale _weighscale;
                if (blnNewRecord)
                {
                    _weighscale = new WeighScale();
                }
                else
                {
                    _weighscale = sdb.WeighScales.SingleOrDefault();
                }
                _weighscale.POSChar = txtposchar.Text;
                _weighscale.PcodeLength = txtpcodelength.Value.ToInt32();
                _weighscale.WheightWholeLength = txtWholepart.Value.ToInt32();
                _weighscale.WeightFractionLength = txtFractionPart.Value.ToInt32();
                _weighscale.RateWholeLength = txtRateWholePart.Value.ToInt32();
                _weighscale.RateFractionLength = txtRateFractionPart.Value.ToInt32();
                _weighscale.CheckDigit = txtCheckDigit.Text;
                if (blnNewRecord)
                {
                    sdb.WeighScales.AddObject(_weighscale);
                }
                else
                {
                    sdb.ObjectStateManager.ChangeObjectState(_weighscale, EntityState.Modified);
                }
                sdb.SaveChanges();
            }
        }
        private void ReloadSetting()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                WeighScale _weighscale = sdb.WeighScales.SingleOrDefault();
                if (_weighscale != null)
                {
                    blnNewRecord = false;
                    txtposchar.Text = _weighscale.POSChar;
                    txtpcodelength.Value = _weighscale.PcodeLength.toInt32();
                    txtWholepart.Value = _weighscale.WheightWholeLength.toInt32();
                    txtFractionPart.Value = _weighscale.WeightFractionLength.toInt32();
                    txtRateWholePart.Value = _weighscale.RateWholeLength.toInt32();
                    txtRateFractionPart.Value = _weighscale.RateFractionLength.toInt32();
                    txtCheckDigit.Text = _weighscale.CheckDigit.ToString();
                }
                else
                {
                    blnNewRecord = true;
                }
            }
        }
        #endregion
        #region events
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
