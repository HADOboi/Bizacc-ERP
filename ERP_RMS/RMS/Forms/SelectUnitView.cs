using RMS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class SelectUnitView : Form
    {
        int iProductId;
        public int iSelectedUnitID { get; set; }
        public SelectUnitView(int _iProductID)
        {
            InitializeComponent();
            iProductId = _iProductID;
            populateUnits();

        }
        private void populateUnits()
        {
            string sql = @"select id,Name,CF from TB_ADM_ProductUnits where FK_ProductID=" + iProductId + " order by Name asc";
            DataTable dtUnits = new DataTable();
            dtUnits = DbHelper.FillData(sql);
            pnlUnits.Controls.Clear();
            foreach (DataRow drow in dtUnits.Rows)
            {
                FocusButton btnUnit = new FocusButton();
                btnUnit.Text = drow["Name"].ToString();
                btnUnit.Size = new Size(150, 90);
                btnUnit.ForeColor = Color.FromArgb(61, 77, 125);
                btnUnit.Cursor = Cursors.Hand;
                btnUnit.BackColor = Color.LightGray;
                btnUnit.Margin = new Padding(7, 3, 0, 3);
                btnUnit.AllowMultiSelect = false;
                btnUnit.Font = new System.Drawing.Font("Open Sans", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnUnit.Tag = drow;
                btnUnit.Click += (sndd, ee) =>
                {
                    DataRow _selectedUnit = (DataRow)btnUnit.Tag;
                    if (_selectedUnit != null)
                    {
                        iSelectedUnitID = _selectedUnit["id"].ToString().ToInt32();
                        this.DialogResult = DialogResult.OK;
                    }
                };
                pnlUnits.Controls.Add(btnUnit);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
