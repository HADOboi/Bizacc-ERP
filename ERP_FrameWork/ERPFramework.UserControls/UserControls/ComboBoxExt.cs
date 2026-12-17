using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
   public class ComboBoxExt:ComboBox
   {
       
       Label lblLine;
       public ComboBoxExt()
       {
           this.FlatStyle = FlatStyle.Flat;           
           if (GlobalFunctions2.LanguageCulture=="ar-QA")
           {
               lblLine = new Label()
               {
                   Height = 1
                   ,
                   Dock = DockStyle.None
                   ,
                   Left = this.Left + 20
                   ,
                   Top = this.Height - 2
                   ,
                   Width = this.Width 
                   ,
                   BackColor = Color.LightGray
               };
           }
           else
           {
               lblLine = new Label()
               {
                   Height = 1
                   ,
                   Dock = DockStyle.None
                   ,
                   Left = this.Left
                   ,
                   Top = this.Height - 2
                   ,
                   Width = this.Width - 20
                   ,
                   BackColor = Color.LightGray
               };
           }
           Controls.Add(lblLine);
           this.Invalidate(true);
       }

       #region Override Methods
       protected override void OnResize(EventArgs e)
       {
           base.OnResize(e);
           lblLine.Width = this.Width - 20;
           lblLine.Top = this.Height-2;
       }
       protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Handled == false)
            {
                if (e.KeyCode == Keys.Return)
                {
                    SendKeys.Send("{TAB}");
                }
                else if (e.KeyCode == Keys.F12)
                {
                    e.Handled = ShowSearchWindow(this, "");
                }
                
            }
        }
       protected override void OnKeyPress(KeyPressEventArgs e)
       {
           if (GlobalFunctions2.blnAutoPopupComboSearchWindow && e.KeyChar != (char)Keys.Enter && e.KeyChar != (char)Keys.Tab)
           {
               this.DroppedDown = false;
               //if (this.DropDownStyle == ComboBoxStyle.DropDownList)
               if (this.DataSource != null && !string.IsNullOrEmpty(this.ValueMember))
               {
                   e.Handled = ShowSearchWindow(this, e.KeyChar.ToString());
               }
           }

           if (e.Handled == false)
           {
               base.OnKeyPress(e);
           }
       }
       protected override void OnEnter(EventArgs e)
       {
           base.OnEnter(e);
           this.BackColor = Color.FromArgb(204, 205, 249);
       }
       protected override void OnLeave(EventArgs e)
       {
           base.OnLeave(e);
           this.BackColor = Color.White;
       }
	   protected override void OnSelectedValueChanged(EventArgs e)
	   {
		   if(this.ValueMember == "")
			   return;
		   base.OnSelectedValueChanged(e);
	   }
	   protected override Control.ControlCollection CreateControlsInstance()
	   {
            this.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.DropDownHeight = 300;
           
            base.Font = new Font("Open Sans", this.Font.Size);
		   return base.CreateControlsInstance();
	   }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
        }
        public override Font Font
       {
           get
           {
               return base.Font;
           }
           set
           {
               base.Font = value;
               base.Font = new Font("Open Sans", this.Font.Size);
           }
       }

       //protected override void WndProc(ref Message m)
       //{
       //     const int WM_PAINT = 0xF;
       //     int buttonWidth = SystemInformation.HorizontalScrollBarArrowWidth;
       //     base.WndProc(ref m);
       //     if(m.Msg == WM_PAINT)
       //     {
       //         using(var g = Graphics.FromHwnd(Handle))
       //         {
       //             using(var p = new Pen(this.ForeColor))
       //             {
       //                 g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
       //                 //g.DrawLine(p, Width - buttonWidth, 0, Width - buttonWidth, Height);
       //             }	
       //         }
       //     }
       // }
	  
       #endregion
       #region Private Methods
       private static void ShowList(ComboBox cb, string text ="")
        {
            frmListComboItems frmList = new frmListComboItems((IEnumerable<Object>)cb.DataSource, cb.DisplayMember, cb.ValueMember, text);
            if (frmList.ShowDialog() == DialogResult.OK)
            {
                if (frmList.SelectedItem != null)
                    cb.SelectedValue = frmList.SelectedItem.GetPropValue(cb.ValueMember);
                else
                    cb.Text = frmList.SelectedText;
            }

        }
       public static bool ShowSearchWindow(ComboBox cb, string text)
       {
            if(cb.Name == "" && cb.Parent != null && cb.Parent.Parent != null)
            {
                cb.Name = ((atGridView)cb.Parent.Parent).CurrentCell.OwningColumn.Name;
            }
           if (cb.Name == "cmbParty" || cb.Name == "cmbLedgerName" || cb.Name == "cmbdebtors"
                || cb.Name == "cmbcreditors" || cb.Name == "cmbLedgerName" || cb.Name == "col_Account" || cb.Name == "")
           {
               string sFormName = cb.FindForm().Name;
               int iType = 0;
               if (sFormName.Contains("Purchase") || sFormName.Contains("Material"))
               {
                   iType = 1;
                   if (GlobalFunctions2.blnPartiesInPurchase) { iType = 0; }
               }
               else if (sFormName.Contains("CounterSales") || sFormName.Contains("FloorSales") || sFormName.Contains("Sales") || sFormName.Contains("DeliveryNote"))
               {
                   iType = 2;
                   if (GlobalFunctions2.blnSuppliersInSales) { iType = 0; }
               }
               else if (cb.Name == "cmbLedgerName" || cb.Name == "col_Account" || cb.Name == "")
               {
                   iType = -1;
               }
               else if (cb.Name == "cmbdebtors")
               {
                   iType = 2;
                   if (GlobalFunctions2.blnSuppliersInSales) { iType = 0; }
               }
               else if (cb.Name == "cmbcreditors")
               {
                   iType = 1;
                   if (GlobalFunctions2.blnPartiesInPurchase) { iType = 0; }
               }
               else
               {
                   iType = 0;
               }

               AccountSearchView frm = new AccountSearchView(iType, text);
               if (frm.ShowDialog() == DialogResult.OK)
               {
                   if (frm.selectedAccountID != 0)
                   {

                       cb.SelectedValue = frm.selectedAccountID;
                        SendKeys.Send("{Tab}");
                        return true;
                   }
               }
           }
           else
           {
               ShowList(cb, text);
                SendKeys.Send("{Tab}");
                return true;
           }
           return false;
       }
       #endregion

       private void InitializeComponent()
       {
            this.SuspendLayout();
            // 
            // ComboBoxExt
            // 
            this.ResumeLayout(false);

       }
   }
}
