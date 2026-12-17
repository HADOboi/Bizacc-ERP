using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework.UserControls
{

    [DefaultEvent("ValuePassed")]
    public partial class NumKeyBoard : UserControl
    {
        private bool _CanClose;
       // private bool _PointPressed = false;
        public delegate void dlgDataPassed(object Sender, NumPadEvents e);
        //public delegate void OnValidatedRab(object Serder, NumericEvents e);
        public bool PointPressed
        {
            get;
            set;
        }
        [DefaultValue(true)]
        public bool CanClose
        {
            get
            {
                return _CanClose;
            }
            set
            {
                _CanClose = value;

                pnlClose.Visible = _CanClose;


            }
        }
        public event dlgDataPassed ValuePassed;
        public class NumPadEvents : EventArgs
        {
            public NumPadEvents(int Number, bool Enter, bool Clear, bool BackSpace,bool Point)
            {
                this.Number = Number;
                this.Enter = Enter;
                this.Clear = Clear;
                this.BackSpace = BackSpace;
                this.Point = Point;
            }
            public int Number
            {
                get;
                set;
            }
            public bool  Point
            {
                get;
                set;
            }
            public bool  Enter
            {
                get;
                set;
            }
            public bool Clear
            {
                get;
                set;
            }
            public bool BackSpace
            {
                get;
                set;
            }
        }


        private float _FontSize;
        public float FontSize
        {
            get
            {
                return _FontSize;
            }
            set
            {
                _FontSize = value;

                foreach(Control c in tableLayoutPanel1.Controls ) 
                {
                    c.Font = new Font(c.Font.FontFamily, _FontSize, c.Font.Style);
                }               
            }
        }
        public NumKeyBoard()
        {
            InitializeComponent();
            CanClose = true;
            _FontSize = 24;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.DoubleBuffered = true;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {  
                SetButtonColor();
            }
        }

        private void SetButtonColor()
        {

            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {

                if (typeof(atExButton) == ctrl.GetType())
                {
                    atExButton btn = ctrl as atExButton;
                    //btn.ForeColor = Properties.Settings.Default.ButtonFontColor;

                    //btn.Color = Properties.Settings.Default.NormalButtonColor;
                    //btn.InColor = Properties.Settings.Default.NormalButtonInColor;
                    //btn.DisabledColor = Properties.Settings.Default.NormalButtonDisabledColor;

                }
            }
            
        }


        private void NumKeyBoard_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (CanClose)
                 this.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (ValuePassed != null)
            //{
            //    ValuePassed(this, new NumPadEvents(Convert.ToInt32((sender as Button).Tag), false, false, false, false)); 
            //}

            SendKeys.Send((sender as atExButton).Tag.ToString());
                
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (ValuePassed != null)
            {
                ValuePassed(this, new NumPadEvents(-1, false, false, true, false));
            }
            SendKeys.Send("{BACKSPACE}");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            Form Frm = this.FindForm();

            if (Frm != null)
            {

                if (Frm.ActiveControl != null)
                {
                    if (Frm.ActiveControl.GetType() == typeof(TextBox) || Frm.ActiveControl.GetType().BaseType == typeof(TextBox))
                    {
                        (Frm.ActiveControl as TextBox).Text = "";
                    }

                }
            }
            if (ValuePassed != null)
            {
                ValuePassed(this, new NumPadEvents(-1, false, true, false, false));
            }
           
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{ENTER}");
            if (ValuePassed != null)
            {
                ValuePassed(this, new NumPadEvents(-1, true, false, false, false));
            }
           
        }

      
        private void btnPoint_Click(object sender, EventArgs e)
        {
            SendKeys.Send(".");
            if (ValuePassed != null)
            {
                ValuePassed(this, new NumPadEvents(-1, false, false, false, true));

            }
            
        }

        private void pnlClose_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                Point p = new Point(); //in form coordinates
                p.X = e.X + this.Left;// -(this.Width / 2);
                p.Y = e.Y + this.Top;// -(this.Height / 2);
                this.Left = p.X;
                this.Top = p.Y;
            }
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
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }



       
    }
}
