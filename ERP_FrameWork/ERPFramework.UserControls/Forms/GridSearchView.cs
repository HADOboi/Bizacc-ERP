using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework.UserControls.Forms
{
    public partial class GridSearchView : FormBase
    {
        atGridView _grid;
        public GridSearchView(atGridView grid)
        {
            InitializeComponent();
            _grid = grid;
            lblFound.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int startRow = 0, startCol = 0;
            int iRow, iCol;
            bool blnFound;
            lblFound.Text = "";
            if (_grid.CurrentCell != null)
            {
                if (_grid.CurrentCell.RowIndex < _grid.RowCount - 1)
                    startRow = _grid.CurrentCell.RowIndex + 1;
            }
            for (iRow = startRow; iRow < _grid.Rows.Count; iRow++)
            {
                blnFound = false;
                for (iCol = startCol; iCol < _grid.ColumnCount; iCol++)
                {
                    if (!_grid.Columns[iCol].Visible) continue;
                    if (Convert.ToString(_grid.Rows[iRow].Cells[iCol].Value).ToUpper().Contains(txtSearch.Text.ToUpper()))
                    {
                        _grid.CurrentCell = _grid.Rows[iRow].Cells[0];
                        blnFound = true;
                        lblFound.Text = "Found in row " + (iRow + 1);
                        break;
                    }
                }
                startCol = 0;
                if(blnFound) break;
            }
            if (iRow == _grid.Rows.Count) _grid.CurrentCell = null;
        }
    }
}
