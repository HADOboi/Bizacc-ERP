using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace RMS.Controls
{
    public class FocusButton:Button
    {
        private bool _Selected;
        private Color _DefaultColor;
        private Color _selectedColor;
        public bool AllowMultiSelect { get; set; }
        public FocusButton()
        {
            SetStyle(ControlStyles.Selectable, true);
            this.TabStop = true;

        }
        protected override void InitLayout()
        {
            base.InitLayout();
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.Gainsboro;
            this.ForeColor = Color.FromArgb(61, 77, 125);
            
        }
        public bool Selected
        {
            get { return _Selected; }
            set
            {
                _Selected = value;
                if(value)
                {
                    this.BackColor = Color.FromArgb(61, 77, 125);
                    this.ForeColor = Color.White;
                    if (!AllowMultiSelect)
                    {
                        if (this.Parent != null)
                        {
                            var t = this.Parent.Controls.OfType<FocusButton>().AsEnumerable<FocusButton>();
                            foreach (FocusButton item in t)
                            {
                                if (item == this) continue;
                                item.Selected = false;
                            }
                        }
                    }
                }
                else
                {
                    this.BackColor = Color.Gainsboro;
                    this.ForeColor = Color.FromArgb(61, 77, 125);
                }
                this.Invalidate();
            }
        }
        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (!this.Enabled) { return; }
            Selected = !Selected;
        }
    }
}
