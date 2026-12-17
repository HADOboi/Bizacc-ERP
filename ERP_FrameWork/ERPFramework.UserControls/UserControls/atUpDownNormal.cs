using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace atACCFramework.UserControls
{
    public class atUpDownNormal : DomainUpDown
    {
        #region Events
        public event AtUpDownEventHandler UpClick;
        public event AtUpDownEventHandler DownClick;
        #endregion
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        public override void UpButton()
        {
            base.UpButton();
            if (UpClick != null)
            {
                UpClick(this);
            }
        }
        public override void DownButton()
        {
            base.DownButton();
            if (DownClick != null)
            {
                DownClick(this);
            }
        }
        #endregion
    }
}
