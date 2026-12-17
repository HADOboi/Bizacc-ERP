using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using atACC.CommonExtensions;
using atACCORM;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;
namespace atACCFramework.UserControls
{
    public class TextBoxExt : TextBox
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);

        #region Private Fields
        double? _InitialValue = null;
		bool _TextChanged = false;
        private string mCue;
        decimal _values2;
        #endregion

        [Localizable(true)]
        public string WaterMark
        {
            get { return mCue; }
            set { mCue = value; updateCue(); }
        }
        private void updateCue()
        {
            if (this.IsHandleCreated && mCue != null)
            {
                SendMessage(this.Handle, 0x1501, (IntPtr)1, mCue);
            }
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            updateCue();
        }

        #region Constructor
        public TextBoxExt()
        {
            //this.SetStyle(ControlStyles.UserPaint, true);
            this.BorderStyle = BorderStyle.None;
           // this.Invalidate(true);
            BorderStyle = System.Windows.Forms.BorderStyle.None;
            //AutoSize = false; //Allows you to change height to have bottom padding            
            Controls.Add(new Label() { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.LightGray });

          
            
            this.Invalidate(true);
           
        }
        #endregion
        #region private Methods
        private Control getRootParent(Control objControl)
        {
            if (objControl.Parent is ISearchFormBase)
            {
                return objControl.Parent;
            }
            else
            {
                return getRootParent(objControl.Parent);
            }
        }
        private void PersistTabstopProperty(string sValue)
        {
            ISearchFormBase objParent;
            objParent = (ISearchFormBase)getRootParent(this);
            if (objParent.ControlProperties.Where(x => x.ControlName == this.Name && x.FK_ContextID == objParent.iContextID && x.PropertyName.ToUpper() == "TABSTOP").ToList().Count > 0)
            {
                ControlProperti objProperti = objParent.ControlProperties.Where(x => x.ControlName == this.Name && x.FK_ContextID == objParent.iContextID && x.PropertyName.ToUpper() == "TABSTOP").SingleOrDefault();
                objProperti.Value = sValue;
            }
            else
            {
                ControlProperti objProperti = new ControlProperti();
                objProperti.FK_ContextID = objParent.iContextID;
                objProperti.ControlName = this.Name;
                objProperti.PropertyName = "TabStop";
                objProperti.EditStatus = true;
                objProperti.Value = sValue;
                objParent.ControlProperties.Add(objProperti);
            }
        }
        #endregion
        #region public Methods
        public void LoadSuggest(IEnumerable<Object> dataSource, string _DisplayMember)
        {
            AutoCompleteStringCollection stringCollection = new AutoCompleteStringCollection();
            if (dataSource == null) { return; }
            if (!dataSource.Any()) { return; }
            Type sourceType = dataSource.FirstOrDefault().GetType();
            if (sourceType == null) { return; }
            PropertyInfo[] srcProps = sourceType.GetProperties();
            List<object> strCollections ;
            if (srcProps.Where(x=>x.Name=="LocationID").Any() && GlobalFunctions2.blnFilterBranchInMasters)
            {
                strCollections = dataSource
                    .Where(x=>GlobalFunctions2.entCurrentLocations.Contains(x.GetPropValue("LocationID").ToString().ToInt32()))
                    .Select(x => x.GetPropValue(_DisplayMember)).ToList();
            }
            else
            {
                strCollections = dataSource.Select(x => x.GetPropValue(_DisplayMember)).ToList();
            }
            foreach (var s in strCollections)
            {
                stringCollection.Add(s.ToString());
            }

            this.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.AutoCompleteCustomSource = stringCollection;
        }
		public bool IsTextChanged()
		{
			return _TextChanged;
		}
        #endregion
        #region Public Properties
        public bool isTouchable { get; set; }
		public bool isNumeric { get; set; }
        public bool isNumbersOnly { get; set; }
        public bool isAllowNegative { get; set; }
		public bool isAllowSpecialChar { get; set; }
        public bool isReverseSign { get; set; }
        public string Format { get; set; }
       
        public bool isValueChanged
        {
            get 
            {
                return _InitialValue != null && _InitialValue != this.Text.ToDouble();
            }
        }
        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                base.BackColor = value;
            }
        }
        public decimal Value
        {
            get
            {
                decimal ret = 0;
                if (GlobalFunctions2.NmChar=="C" && this.Text.Length>0 && (!this.Text.Substring(0,1).isNumeric()))
                {
                    decimal.TryParse(this.Text.Substring(1), out ret);
                }
                else
                {
                    decimal.TryParse(this.Text, out ret);
                }
             
                return isReverseSign ? -ret : ret;
            }
            set
            {
                if (isReverseSign)
                    value = -value;
                if (isNumeric)
                 this.Text = GlobalFunctions2.getFormattedValue(Format, value);
                if (isNumbersOnly)
                    this.Text = value.ToInt32().ToString();
            }
        }
        public decimal Value2
        {
            get
            {                
                return isReverseSign ? -_values2 : _values2;
            }
            set
            {
                _values2 = isReverseSign ? -value : value;

                if (isNumeric)
                    this.Text = GlobalFunctions2.getFormattedValue(Format, value);
                if (isNumbersOnly)
                    this.Text = value.ToInt32().ToString();
            }
        }

        #endregion
        #region Override Methods
        protected override void InitLayout()
        {
            base.InitLayout();
            this.BackColor = atColorSettings.Default.TextBoxBackColor;
			if(isNumeric && !isAllowSpecialChar && isNumbersOnly)
				this.TextAlign = HorizontalAlignment.Right;
            this.BorderStyle = System.Windows.Forms.BorderStyle.None;
            
            

            this.Invalidate(true);
           
        }
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            this.BorderStyle = System.Windows.Forms.BorderStyle.None;
        }
        //protected override void OnPaintBackground(PaintEventArgs pevent)
        //{
        //    Pen tPen;
        //    Graphics gLine;
        //    gLine = pevent.Graphics;
        //    this.Font = this.Font;
        //    this.Height = this.Height + 1;
        //    this.Width = this.Width;
        //    tPen = new Pen(Color.Black, 1.0F);
        //    int cordX1 = this.Location.X;
        //    int cordX2 = this.Location.X + this.Width;
        //    int cordY1 = this.Height - 1;
        //    int cordY2 = this.Height - 1;
        //    gLine.DrawLine(tPen, cordX1, cordY1, cordX2, cordY2);
        //    base.OnPaintBackground(pevent);
        //}
        //protected override void OnPaint(PaintEventArgs e)
        //{
        //    Pen tPen;
        //    Graphics gLine;
        //    gLine = e.Graphics;
        //    this.Font = this.Font;
        //    this.Height = this.Height + 1;
        //    this.Width = this.Width;
        //    tPen = new Pen(Color.Black, 1.0F);
        //    int cordX1 = this.Location.X;
        //    int cordX2 = this.Location.X + this.Width;
        //    int cordY1 = this.Height - 1;
        //    int cordY2 = this.Height - 1;
        //    gLine.DrawLine(tPen, cordX1, cordY1, cordX2, cordY2);
        //    //if (this.Focused == false && this.Text == string.Empty)
        //    //{
        //    //    gLine.DrawString("Enter Name", this.Font, new SolidBrush(Color.Gray), this.ClientRectangle);
        //    //}
        //    base.OnPaint(e);
        //}
        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (GlobalFunctions2.blnShowKeyboardonDoubletap)
            {
                try
                {
                    Process[] oskProcessArray = Process.GetProcessesByName("TabTip");
                    foreach (Process onscreenProcess in oskProcessArray)
                    {
                        onscreenProcess.Kill();
                    }
                    System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe");
                }
                catch
                {

                }
            }
            if (GlobalFunctions2.blnShowHandwritingonDoubletap)
            {
                try
                {
                    System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\mip.exe");
                }
                catch
                {

                }
            }
        }
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
          
            
            this.BackColor = atColorSettings.Default.TextBoxFocusColor;
            this.SelectionStart = 0;
            this.SelectionLength = this.Text.Length;
            if (isTouchable)
            {
                try
                {
                    if (GlobalFunctions2.blnShowKeyboardOnTouching)
                    {
                        System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe");
                    }
                }
                catch
                {

                }
            } 
            if (isNumeric)
            {
                _InitialValue = this.Text.ToDouble();
            }
            if (isNumbersOnly)
            {
                _InitialValue = this.Text.ToInt32();
            }
			_TextChanged = false;
        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
          

            this.BackColor = atColorSettings.Default.TextBoxBackColor;
          
        }
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            bool _isNumber = false;
            if (isNumeric == true)
            {
                // only allow one decimal point
                string Newtext;
                Newtext = this.SelectedText.Trim() == null || this.SelectedText.Trim() == "" ? this.Text.Trim() : this.Text.Replace(this.SelectedText.Trim(), "");

                if (e.KeyChar == '.'
                    && Newtext.IndexOf('.') > -1)
                {
                    e.Handled = true;
                }

                if (isAllowNegative)
                {
                    if (e.KeyChar == '-') 
                    {
                        if (Newtext.Contains('-')) { e.Handled=true; }
                        return; 
                    }
                }
				if(isAllowSpecialChar)
				{
					if(e.KeyChar == '+') { return; } 
				}
                if (e.KeyChar == 8 || e.KeyChar == 46) { return; }
                int n;
                _isNumber = int.TryParse(Char.ConvertFromUtf32(e.KeyChar), out n);
                if (_isNumber == false)
                {
                    e.Handled = true;
                }
            }
            if (isNumbersOnly)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            SelectionStart = 0;
            SelectionLength = Text.Length;
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Return && e.Handled==false)
            {
                SendKeys.Send("{TAB}");
                e.Handled = true;
                
            }
            if (e.KeyCode == Keys.T && e.Control)
            {
                if (this.TabStop)
                {
                    
                    this.TabStop = false;
                    PersistTabstopProperty("False");
                    MessageBox.Show("Field Tab Disabled!");
                }
                else
                {
                    this.TabStop = true;
                    PersistTabstopProperty("True");
                    MessageBox.Show("Field Tab Enabled!");
                }
            }

        }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Tab)
            {
                if (isNumeric || isNumbersOnly)
                {
                    _values2 = Text.ToDecimal();
                }
            }
        }
        protected override void OnTextChanged(EventArgs e)
		{
			_TextChanged = true;
            this.Invalidate();
            this.Refresh();
            base.OnTextChanged(e);
            
		}
      
        #endregion



    }
   

}
