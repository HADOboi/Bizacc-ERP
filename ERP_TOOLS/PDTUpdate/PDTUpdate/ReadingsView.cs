using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCORM;

namespace PDTUpdate
{
    public partial class ReadingsView : Form
    {
        bool _Loaded;
        public ReadingsView()
        {
            InitializeComponent();
            btnSaveOS.Text = Properties.Settings.Default.AsOpeningStock ? btnSaveOS.Text : "Create Stock Adjustment";
            dgReadings.AutoGenerateColumns = false;
            chkSetRemainingZero.Visible = !Properties.Settings.Default.AsOpeningStock;
            populateCombos();
            ShowReadings();
            ShowSummary();
            _Loaded = true;
        }
        private void ShowReadings()
        {
            SqlHelper sqlHelper = new SqlHelper();
            timer.Enabled = false;
            int iDepotID = cmbLoginBranch.SelectedValue.ToInt32();
            if (Properties.Settings.Default.AsOpeningStock)
            {
                dgReadings.DataSource = sqlHelper.FillData
                    (@"select pdt.id,pdt.PDTVoucherNo, pdt.CreatedDate [Date],b.Name Depot,p.Name Product,pu.Name Unit,pdt.Qty, pdt.OpeningStockVoucherNo VNo from TB_ANI_PDTOpeningStock pdt 
                join TB_ADM_Product p on pdt.FK_ProductID = p.id
                join TB_ADM_Branch b on pdt.FK_DepoID = b.id
                left join  TB_ADM_ProductUnits pu on pdt.FK_UnitID = pu.id
                where (" + iDepotID + " = 0 or " + iDepotID + @" = pdt.FK_DepoID)
                order by id desc");
            }
            else
            {
                dgReadings.DataSource = sqlHelper.FillData
                        (@"select pdt.id,pdt.PDTVoucherNo, pdt.CreatedDate [Date],b.Name Depot,p.Name Product,pu.Name Unit,pdt.Qty, pdt.StockUpdationVoucherNo VNo from TB_ANI_PDTStockUpdation pdt 
                join TB_ADM_Product p on pdt.FK_ProductID = p.id
                join TB_ADM_Branch b on pdt.FK_DepoID = b.id
                left join  TB_ADM_ProductUnits pu on pdt.FK_UnitID = pu.id
                where (" + iDepotID + " = 0 or " + iDepotID + @" = pdt.FK_DepoID)
                order by id desc");
            }
            lblTime.Text = "Updated @ " + DateTime.Now.ToLongTimeString();
            timer.Enabled = chkAutoRefresh.Checked;
        }
        private void populateCombos()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                List<Branch> entBranches = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                entBranches.Add(new Branch() { id = 0, Name = "All" });
                cmbLoginBranch.DataSource = entBranches;
                cmbLoginBranch.SelectedIndex = -1;
                cmbLoginBranch.DisplayMember = "Name";
                cmbLoginBranch.ValueMember = "id";
                cmbLoginBranch.SelectedValue = Properties.Settings.Default.DepotID;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ShowReadings();
        }

        private void btnSaveOS_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.AsOpeningStock)
                FireHelper.fnCreatePDTOpeningStocks(this, dtpAsOn.Value, cmbLoginBranch.SelectedValue.ToInt32());
            else
                FireHelper.fnCreatePDTStockUpdation(this, dtpAsOn.Value, cmbLoginBranch.SelectedValue.ToInt32(), chkSetRemainingZero.Checked);
            ShowReadings();
        }

        private void lblDelete_Click(object sender, EventArgs e)
        {
            if (atMessageBox.Show(atACC.CommonMessages.MessageKeys.MsgAreYouSureToDelete, MessageBoxButtons.YesNo) == DialogResult.No) return;
            if (atMessageBox.Show("Confirm ", MessageBoxButtons.YesNo) == DialogResult.No) return;

            SqlHelper sqlHelper = new SqlHelper();
            int iDepotID = cmbLoginBranch.SelectedValue.ToInt32();
            if (Properties.Settings.Default.AsOpeningStock)
                sqlHelper.ExecuteNonQuery("delete from TB_ANI_PDTOpeningStock where ("+ iDepotID + " = 0 or " + iDepotID + @" = FK_DepoID)");
            else
                sqlHelper.ExecuteNonQuery("delete from TB_ANI_PDTStockUpdation where ("+ iDepotID + " = 0 or " + iDepotID + @" = FK_DepoID)");
            ShowReadings();
        }

        private void cmbLoginBranch_Click(object sender, EventArgs e)
        {
            
        }

        private void cmbLoginBranch_Leave(object sender, EventArgs e)
        {
            Properties.Settings.Default.DepotID = cmbLoginBranch.SelectedValue.ToInt32();
            Properties.Settings.Default.Save();
        }

        private void cmbLoginBranch_MouseUp(object sender, MouseEventArgs e)
        {
            
        }

        private void cmbLoginBranch_SelectedValueChanged(object sender, EventArgs e)
        {
            if(_Loaded)
                ShowReadings();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (_Loaded)
                ShowReadings();
        }

        private void lblDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgReadings.SelectedCells.Count > 0)
            {
                int id = dgReadings.Rows[dgReadings.SelectedCells[0].RowIndex].Cells[colId.Index].Value.ToInt32();
                if (atMessageBox.Show(atACC.CommonMessages.MessageKeys.MsgAreYouSureToDelete + " Selected ID " + id, MessageBoxButtons.YesNo) == DialogResult.No) return;
                if (atMessageBox.Show("Confirm ", MessageBoxButtons.YesNo) == DialogResult.No) return;

                SqlHelper sqlHelper = new SqlHelper();
                int iDepotID = cmbLoginBranch.SelectedValue.ToInt32();
                if (Properties.Settings.Default.AsOpeningStock)
                    sqlHelper.ExecuteNonQuery("delete from TB_ANI_PDTOpeningStock where id = "+ id );
                else
                    sqlHelper.ExecuteNonQuery("delete from TB_ANI_PDTStockUpdation where id = " + id );
                ShowReadings();
            }
        }

        private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            timer.Enabled = chkAutoRefresh.Checked;
        }

        private void btnUpdateSelected_Click(object sender, EventArgs e)
        {
            if(chkAutoRefresh.Checked)
            {
                atMessageBox.Show("Please disable Auto Refresh");
                return;
            }
            if (atMessageBox.Show("Are you sure to update data ", MessageBoxButtons.YesNo) == DialogResult.No) return;
            if (atMessageBox.Show("Confirm ", MessageBoxButtons.YesNo) == DialogResult.No) return;

            DataTable dt = dgReadings.DataSource as DataTable;
            foreach (DataRow item in dt.Rows)
            {
                if (item.RowState == DataRowState.Modified)
                {
                    int id = item[colId.DataPropertyName].ToInt32();
                    decimal qty = item[colQty.DataPropertyName].ToString2().ToDecimal();
                    SqlHelper sqlHelper = new SqlHelper();
                    if (Properties.Settings.Default.AsOpeningStock)
                        sqlHelper.ExecuteNonQuery("Update TB_ANI_PDTOpeningStock set Qty = " + qty + " where id = " + id);
                    else
                        sqlHelper.ExecuteNonQuery("Update TB_ANI_PDTStockUpdation set Qty = " + qty + " where id = " + id);
                }
            }

            ShowReadings();
        }

        private void ShowSummary()
        {
            int iDepoID = cmbLoginBranch.SelectedValue.ToInt32();
            string sql = @"select Name,Code, Sum(pdt.qty) Qty 
                from TB_ADM_Product p join TB_ANI_PDTStockUpdation pdt on pdt.FK_ProductID = p.id
                where StockUpdationVoucherNo = '' and ( pdt.FK_DepoID = " + iDepoID + " or " + iDepoID + @" = 0) and (Code like '%" + txtSearch.Text + "%' or Name like '%" + txtSearch.Text + @"%')
                group by Name,Code order by Name";
            SqlHelper sqlHelper = new SqlHelper();
            dgSummaryReading.DataSource = sqlHelper.FillData(sql);
            lblTimeSummary.Text = "Updated @ " + DateTime.Now.ToLongTimeString();
            dgSummaryReading.CurrentCell = null;
            
        }
        private void btnRefreshSummary_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            ShowSummary();
        }

        private void ReadingsView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                ShowSummary();
                txtSearch.Focus();
            }
        }
    }
}
