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
    public partial class CommonSearchButtonView : Form
    {
        public int iSelectedID { get; set; }
        public string sSelectedName { get; set; }
        DataTable dtItems;
        public CommonSearchButtonView(string scaption,DataTable dt)
        {
            InitializeComponent();
            this.Text = scaption;
            lblCap.Text = scaption;
            dtItems = dt;
            populateButtons();
        }
        private void populateButtons()
        {
            flwItems.Controls.Clear();
            foreach (DataRow drow in dtItems.DefaultView.ToTable().Rows)
            {
                Button btn = new Button();
                btn.BackColor = Color.FromArgb(61, 77, 125);
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.Font = new System.Drawing.Font("Open Sans", 13F);
                btn.ForeColor = Color.FromArgb(254, 245, 188);
                btn.Image = Properties.Resources.Company;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.ImeMode = System.Windows.Forms.ImeMode.NoControl;
                btn.Name = "btn_" + drow[0].ToString();
                btn.Size = new System.Drawing.Size(400, 54);
                btn.TabIndex = 3;
                btn.Tag = drow[0].ToString();
                btn.Text = drow[1].ToString();
                btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                btn.UseVisualStyleBackColor = false;
                btn.Click += (snd, ee) =>
                {
                    iSelectedID = btn.Tag.ToString().ToInt32();
                    sSelectedName = btn.Text;
                    this.DialogResult = DialogResult.OK;
                };
                flwItems.Controls.Add(btn);
            }
        }

       
        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            dtItems.DefaultView.RowFilter = " Name like '%" + txtsearch.Text.Trim().Replace(",", ",,").Replace("'", "''") + "%'";
            populateButtons();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void CommonSearchView_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }
    }
}
