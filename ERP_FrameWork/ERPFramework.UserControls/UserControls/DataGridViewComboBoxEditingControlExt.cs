using atACC.CommonExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework.UserControls
{
    public class DataGridViewComboBoxEditingControlExt : DataGridViewComboBoxEditingControl
    {
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (GlobalFunctions2.blnAutoPopupComboSearchWindow && e.KeyChar != (char)Keys.Enter && e.KeyChar != (char)Keys.Tab )
            {
                this.DroppedDown = false;
                this.SelectedIndex = -1;
                this.Name = "";
                //if (this.DropDownStyle == ComboBoxStyle.DropDownList)
                if (this.DataSource != null && !e.Handled)
                {
                    e.Handled = ComboBoxExt.ShowSearchWindow(this, e.KeyChar.ToString());
                    
                }
                e.Handled = true;
            }
            
            if (e.Handled == false)
            {
                base.OnKeyPress(e);
            }
        }
    }
    public class DataGridViewComboBoxCellExt : DataGridViewComboBoxCell
    {
        public override Type EditType => typeof(DataGridViewComboBoxEditingControlExt);
    }
    public class DataGridViewComboBoxColumnExt : DataGridViewComboBoxColumn
    {
        public DataGridViewComboBoxColumnExt()
        {
            this.CellTemplate = new DataGridViewComboBoxCellExt();
        }
    }


}
