using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using atACC.CommonExtensions;
using System.Diagnostics;
using atACCFramework.Common;
using System.Data;
using atACCFramework.UserControls.Forms;

namespace atACCFramework.UserControls
{
  public  class atGridView:DataGridView,IDisposable
  {

      #region Private Variable
      DataGridViewComboBoxEditingControl cb;
        int _ColumnOrderVersion = 0;
      #endregion
      #region Constructor
      public atGridView()
      {
         DoubleBuffered = true;
         
      }
        #endregion
        private string _gridid;
      #region Public Property
        public string sGridID { get
            {
                return _gridid;
            }
            set {
                _gridid = value;
                SetColumnOrder();
            } }
      #endregion
      #region Private Methods
      private void ShowListDialog()
      {
          try
          {
              if (this.CurrentCell.OwningColumn is DataGridViewComboBoxColumn)
              {
                  DataGridViewComboBoxColumn comboColumn = (DataGridViewComboBoxColumn)this.CurrentCell.OwningColumn;
                    if (comboColumn.Name.ToUpper() == "COL_ACCOUNT")
                    {
                        string sFormName = this.FindForm().Name;
                        int iType = 0;
                        if (sFormName.Contains("Payment"))
                        {
                            iType = -1;
                            //if (GlobalFunctions2.blnPartiesInPurchase) { iType = 0; }
                        }
                        else if (sFormName.Contains("Receipt"))
                        {
                            iType = -1;
                            //if (GlobalFunctions2.blnSuppliersInSales) { iType = 0; }
                        }
                        else if(sFormName.Contains("CreditNote") || sFormName.Contains("DebitNote") || sFormName.Contains("JournalEntry") || 
                            sFormName.Contains("OpeningBalance") || sFormName.Contains("Adjustment"))
                        {
                            iType = -1;
                        }
                        else
                        {
                            return;
                        }
                        AccountSearchView frm = new AccountSearchView(iType);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            if (frm.selectedAccountID != 0)
                            {
                                var col=  this.Columns[this.CurrentCell.ColumnIndex] as DataGridViewComboBoxColumn;
                                if(col.DataSource!=null)
                                {
                                    List<atACCORM.AccountLedger> accounts =(List<atACCORM.AccountLedger>) col.DataSource;
                                    if(accounts.Where(x => x.id == frm.selectedAccountID).Any())
                                    {
                                        this.CurrentCell.Value = frm.selectedAccountID;
                                        if (this.CurrentCell.RowIndex == this.NewRowIndex)
                                        {
                                            this.NotifyCurrentCellDirty(true);
                                            this.BeginEdit(true);
                                            this.MoveForward();
                                        }

                                    }
                                }
                                
                                
                            }
                        }
                    }
                    else
                    {

                        frmListComboItems frmList = new frmListComboItems((IEnumerable<Object>)comboColumn.DataSource, comboColumn.DisplayMember, comboColumn.ValueMember);
                        if (frmList.ShowDialog() == DialogResult.OK)
                        {
                            this.CurrentCell.Value = frmList.SelectedItem.GetPropValue(comboColumn.ValueMember);
                            if (this.CurrentCell.RowIndex == this.NewRowIndex)
                            {
                                this.NotifyCurrentCellDirty(true);
                            }
                        }
                    }
              }
              if (this.CurrentCell.OwningColumn.Name == "col_ItemNote")
              {
                  string sItemNote = "";
                  if (this.CurrentCell.Value != null)
                  {
                      sItemNote = this.CurrentCell.Value.ToString();
                  }
                  ItemNoteView frm = new ItemNoteView(sItemNote);
                  if (frm.ShowDialog() == DialogResult.OK)
                  {
                      this.CurrentCell.Value = frm.sItemNote;
                  }
              }
          }
          catch (Exception ex) { MessageBox.Show(ex.Message); }
      }
      #endregion
      #region Public Property
      public Keys LastKey
      {
          get;
          set;
      }
      public bool EnterKeyNavigation { get; set; }
      protected override void InitLayout()
      {
          base.InitLayout();
          this.EnableHeadersVisualStyles = false;
          this.BackColor = atColorSettings.Default.GridViewBackColor;
          this.BackgroundColor = atColorSettings.Default.GridViewBackColor;

          this.GridColor = atColorSettings.Default.GridViewLineColor;
          this.ColumnHeadersDefaultCellStyle.BackColor = atColorSettings.Default.GridViewHeaderBackColor;
          this.ColumnHeadersDefaultCellStyle.ForeColor = atColorSettings.Default.GridViewHeaderForeColor;
          this.DefaultCellStyle.BackColor = atColorSettings.Default.GridViewCellBackColor;
          this.DefaultCellStyle.ForeColor = atColorSettings.Default.GridViewCellForeColor;
          this.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224);
      }
      #endregion
      #region Override Methods
      protected override void OnDataError(bool displayErrorDialogIfNoHandler, DataGridViewDataErrorEventArgs e)
      {
		  if(e.Exception is System.FormatException)
		  {
			  this.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = null;
			  this.Rows[e.RowIndex].ErrorText = "Invalid input for column "+ this.Columns[e.ColumnIndex].HeaderText ;
			  e.ThrowException = false;			  
		  }
		  else
		  {
			  base.OnDataError(displayErrorDialogIfNoHandler, e);
		  }
          //if (!e.Cancel)
          //{
          //    this.Rows[e.RowIndex].ErrorText = "";
          //    MessageBox.Show("Invalid Data! ");
          //    ExceptionManager.Publish(e.Exception);
          //    this.Rows[e.RowIndex].ErrorText = "Invalid Data! " + e.Exception.Message;
          //    e.ThrowException = false;
          //}
            
      }
	  protected override void OnCellValidating(DataGridViewCellValidatingEventArgs e)
	  {
		  this.Rows[e.RowIndex].ErrorText = "";
		  base.OnCellValidating(e);
	  }
      protected override void OnKeyDown(KeyEventArgs e)
      {
          try
          {
              base.OnKeyDown(e);
              if (e.KeyCode == Keys.F12)
              {
                  ShowListDialog();
              }
              else if(e.Control && e.KeyCode == Keys.F)
                {
                    GridSearchView view = new GridSearchView(this);
                    view.ShowDialog();
                }
          }
          catch (Exception) { }
      }
      protected override void OnEditingControlShowing(DataGridViewEditingControlShowingEventArgs e)
     {
		
		  base.OnEditingControlShowing(e);
         if (e.Control is DataGridViewComboBoxEditingControl)
         {
             cb = (DataGridViewComboBoxEditingControl)e.Control;
             if (cb != null)
             {
                
                 
             }

         }
     }
      protected override void OnCellEnter(DataGridViewCellEventArgs e)
      {
          base.OnCellEnter(e);
          //if (EnterKeyNavigation)
          //{
          //    if (this[e.ColumnIndex, e.RowIndex].ReadOnly)
          //        SendKeys.Send("{TAB}");
          //}
      }
      //protected override bool ProcessDialogKey(Keys keyData)
      //{
      //    LastKey = keyData;
      //    if (keyData == Keys.Enter)
      //    {
      //        base.ProcessTabKey(Keys.Tab);
      //        return true;
      //    }
      //    return base.ProcessDialogKey(keyData);
      //}

      //protected override bool ProcessDataGridViewKey(KeyEventArgs e)
      //{
      //    if (e.KeyCode == Keys.Enter)
      //    {
      //        base.ProcessTabKey(Keys.Tab);
      //        return true; 
      //    }
      //    else if (e.KeyCode == Keys.Left)
      //    {
              
      //    }

      //    return base.ProcessDataGridViewKey(e);
      //}
      protected override bool ProcessDialogKey(Keys keyData)
      {  Keys key = (keyData & Keys.KeyCode);
          if (key == Keys.Up || key == Keys.Down)
          {
              return base.ProcessDialogKey(keyData);
          }
          else
          if (key == Keys.Left)
          {
              int col = this.CurrentCell.ColumnIndex - 1;
              for (; col >=0 ; col--)
              {
                  if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                  { break; }
              }
              if (col < 0) { return true; }
              try
              {
                  this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells[col];
              }
              catch { }

               return true;
          }
         if (key == Keys.Right || key == Keys.Tab || key == Keys.Enter) //Move Forward
          {
              Trace.WriteLine("on dilog key");
              if (key == Keys.Enter)
              {
                  string sCurrentColumnName = this.CurrentCell.OwningColumn.Name;
                  if (sCurrentColumnName == "col_Code" || sCurrentColumnName == "col_ProductName") 
                  {
                      return false; //base.ProcessDialogKey(keyData);
                  }
                 
              }
              int col = this.CurrentCell.ColumnIndex + 1;
              for (; col < this.Columns.Count; col++) //Get next valid column
              {
                  if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                  { break; }
              }
              if (col < this.Columns.Count) // Next valid cell found in same row
              {
                  if (col < 0) { return true; }
                  try
                  {
                      this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells[col];
                  }
                  catch { }
              }
              else //Next valid cell is in next row
              {

                  if (this.CurrentCell.RowIndex != this.Rows.Count - 1) //Not Last Row
                  {

                      for (col = 0; col <= this.CurrentCell.ColumnIndex; col++) //Get first valid column
                      {
                          if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                          {
                              break;
                          }
                      }
                      if (col <= this.CurrentCell.ColumnIndex)
                      {
                          if (col < 0) { return true; }
                          try
                          {
                              this.CurrentCell = this.Rows[this.CurrentCell.RowIndex + 1].Cells[col];
                          }
                          catch { }
                      }
                  }
                  else //Last Row
                  {
                      return base.ProcessDialogKey(keyData);
                  }
              }
             
              return true;
         }
          return base.ProcessDialogKey(keyData);
      }
      protected override bool ProcessDataGridViewKey(KeyEventArgs e)
      {
          if (e.KeyCode ==Keys.Up || e.KeyCode == Keys.Down)
          {
              return base.ProcessDataGridViewKey(e);
          }
          else if (e.KeyCode == Keys.Left)
          {
              int col = this.CurrentCell.ColumnIndex - 1;
              for (; col >=0; col--)
              {
                  if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                  { break; }
              }
              if (col < 0) { return true; }
              try
              {
                  this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells[col];
              }
              catch { }
              return true;
              //return base.ProcessDataGridViewKey(e);
          }
          else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Enter || e.KeyData == Keys.Tab) 
          {
              Trace.WriteLine("on datagridview key");
              if (e.KeyCode == Keys.Enter)
              {
                  string sCurrentColumnName = this.CurrentCell.OwningColumn.Name;
                  if (sCurrentColumnName == "col_Code" || sCurrentColumnName== "col_ProductName")
                  {
                      return false; //base.ProcessDialogKey(keyData);
                  }
                 
              }
              int col = this.CurrentCell.ColumnIndex + 1;
              for (; col < this.Columns.Count; col++)
              {
                  if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                  { break; }
              }
              if (col < this.Columns.Count)
              {
                  if (col < 0) { return true; }
                  try
                  {
                      this.CurrentCell = this.Rows[this.CurrentCell.RowIndex].Cells[col];
                  }
                  catch { }
              }
              else
              {
                  if (this.CurrentCell.RowIndex != this.Rows.Count - 1)
                  {
                      for (col = 0; col <= this.CurrentCell.ColumnIndex; col++)
                      {
                          if (!this.Columns[col].ReadOnly && this.Columns[col].Visible)
                          {
                              break;
                          }
                      }
                      if (col <= this.CurrentCell.ColumnIndex)
                      {
                          if (col < 0) { return true; }
                          try
                          {
                              this.CurrentCell = this.Rows[this.CurrentCell.RowIndex + 1].Cells[col];
                          }
                          catch { }
                      }
                  }
                  else
                  {
                      return base.ProcessDataGridViewKey(e);
                  }
              }
              return true;
          }
          return base.ProcessDataGridViewKey(e);
      }
      int WM_LBUTTONDOWN = 0x0201;
      int WM_LBUTTONDBLCLK = 0x0203;
      int MK_LBUTTON = 0x1;
      protected override void WndProc(ref Message m)
      {
          try
          {
              if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK)
              {
                  if (m.WParam.ToInt32() == MK_LBUTTON)
                  {
                      int lparam = m.LParam.ToInt32();
                      int xpos = lparam & 0x0000FFFF;
                      int ypos = lparam >> 16;
                      //if (!IsReadonlyCell(xpos, ypos)) // Commented By Lenin for not able to resize read only columns
                      //{
                          base.WndProc(ref m);
                      //}
                  }
              }
              else
              {
                  base.WndProc(ref m);
              }
          }
          catch (Exception)
          {
              base.WndProc(ref m);
          }
      }
      private bool IsReadonlyCell(int xpos, int ypos)
      {
          try
          {
              int column = 0;
              for (; column < this.ColumnCount; column++)
              {

                  if (this.GetColumnDisplayRectangle(column, true).Contains(xpos, ypos))
                  {

                      break;

                  }

              }
              if (column < this.ColumnCount)
              {
                  if (this.Columns[column].ReadOnly)
                      return true;
                  else
                      return false;
              }
              else
              {
                  return false;
              }
          }
          catch (Exception)
          {
              return false;
          }
      }
      protected override void Dispose(bool disposing)
      {
          SaveColumnOrder();
          base.Dispose(disposing);
      }
      protected override void  OnControlAdded(ControlEventArgs e)
        {
            
        }

      protected override void OnCreateControl()
      {
          base.OnCreateControl();
            
      }
      #endregion
      #region Public Methods
      public void MoveForward()
	  {		  
		  SendKeys.Send("{Tab}");
	  }
      private void SaveColumnOrder()
      {
            if (sGridID==null || sGridID == "") { return; }
            if (this.AllowUserToResizeColumns)
            {
                List<ColumnOrderItem> columnOrder = new List<ColumnOrderItem>();
                DataGridViewColumnCollection columns = this.Columns;
                for (int i = 0; i < columns.Count; i++)
                {
                    columnOrder.Add(new ColumnOrderItem
                    {
                        ColumnIndex = i,
                        DisplayIndex = columns[i].DisplayIndex,
                        Visible = columns[i].Visible,
                        Width = columns[i].Width,
                        Version = _ColumnOrderVersion
                    });
                }
                
                gfDataGridViewSetting.Default.ColumnOrder[sGridID] = columnOrder;
                gfDataGridViewSetting.Default.Save();
            }
      }
      private void SetColumnOrder()
      {
            try
            {
                if (sGridID==null || sGridID == "" ) { return; }
                if (!gfDataGridViewSetting.Default.ColumnOrder.ContainsKey(sGridID))
                {
                    this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    return;
                }
                else
                {
                    this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                }

                List<ColumnOrderItem> columnOrder =
                    gfDataGridViewSetting.Default.ColumnOrder[sGridID];

                if (columnOrder != null)
                {
                    var sorted = columnOrder.OrderBy(i => i.DisplayIndex);
                    foreach (var item in sorted)
                    {
                     //   this.Columns[item.ColumnIndex].DisplayIndex =
                       //                     item.DisplayIndex;
                        //   this.Columns[item.ColumnIndex].Visible = item.Visible;
                        if(item.Version < _ColumnOrderVersion)
                        {
                            this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                            return;
                        }
                        this.Columns[item.ColumnIndex].Width = item.Width;
                    }
                }
            }
            catch (Exception) { }
      }
        #endregion
    }

  public class DataGridViewDateTimeCell : DataGridViewTextBoxCell
  {

      public DataGridViewDateTimeCell()
          : base()
      {
          // Use the short date format.
          this.Style.Format = "d";
      }

      public override void InitializeEditingControl(int rowIndex, object
          initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
      {
          // Set the value of the editing control to the current cell value.
          base.InitializeEditingControl(rowIndex, initialFormattedValue,
              dataGridViewCellStyle);
          CalendarEditingControl ctl =
              DataGridView.EditingControl as CalendarEditingControl;
          // Use the default row value when Value property is null.
          if (this.Value == null)
          {
              ctl.Value = (DateTime)this.DefaultNewRowValue;
          }
          else
          {
              ctl.Value = (DateTime)this.Value;
          }
      }

      public override Type EditType
      {
          get
          {
              // Return the type of the editing control that CalendarCell uses.
              return typeof(CalendarEditingControl);
          }
      }

      public override Type ValueType
      {
          get
          {
              // Return the type of the value that CalendarCell contains.

              return typeof(DateTime);
          }
      }

      public override object DefaultNewRowValue
      {
          get
          {
              // Use the current date and time as the default value.
              return DateTime.Now;
          }
      }
  }
  
  public class DataGridViewDateTimeColumn : DataGridViewColumn
  {
      public DataGridViewDateTimeColumn()
      {
          this.CellTemplate = new DataGridViewDateTimeCell();
          this.ReadOnly = false;
      }
  }
    [Serializable]
    public sealed class ColumnOrderItem
    {
        public int DisplayIndex { get; set; }
        public int Width { get; set; }
        public bool Visible { get; set; }
        public int ColumnIndex { get; set; }
        public int Version { get; set; }
    }

}
