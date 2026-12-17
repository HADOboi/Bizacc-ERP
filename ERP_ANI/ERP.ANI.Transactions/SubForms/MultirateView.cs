using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
using atACCFramework.BaseClasses;
using atACCORM;
namespace atACC.ANI.Transactions
{
    public partial class MultirateView : FormBase
    {
        List<MultiRate> entMultiRates;
        atACCContextEntities db;
        public MultirateView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        public int iMultiRateID { get; set; }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cmbMultiRate.SelectedValue == null || cmbMultiRate.SelectedIndex == -1)
            {
                errPrvdr.SetError(cmbMultiRate, "MultiRate Must be selected!");
                return;
            }
            iMultiRateID = cmbMultiRate.SelectedValue.ToInt32();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void MultirateView_Load(object sender, EventArgs e)
        {
            entMultiRates = db.MultiRates.OrderBy(x=>x.RateName).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultiRates.Add(defaultMultirate);
            cmbMultiRate.DisplayMember = "RateName";
            cmbMultiRate.ValueMember = "id";
            cmbMultiRate.DataSource = entMultiRates;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
