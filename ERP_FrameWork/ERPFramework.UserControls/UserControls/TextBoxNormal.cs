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
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
    public class TextBoxNormal : TextBox
    {
        #region Private Fields
        double? _InitialValue = null;
        bool _TextChanged = false;
        #endregion
        #region Constructor
        public TextBoxNormal()
        {
            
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
            var strings = dataSource.Select(x => x.GetPropValue(_DisplayMember)).ToList();
            foreach (var s in strings)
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
        public bool isAllowNegative { get; set; }
        public bool isAllowSpecialChar { get; set; }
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
                if (GlobalFunctions2.NmChar == "C" && this.Text.Length > 0 && (!this.Text.Substring(0, 1).isNumeric()))
                {
                    decimal.TryParse(this.Text.Substring(1), out ret);
                }
                else
                {
                    decimal.TryParse(this.Text, out ret);
                }

                return ret;
            }
            set
            {
                if (isNumeric)
                    this.Text = GlobalFunctions2.getFormattedValue(Format, value);

            }
        }

        #endregion
        #region Override Methods
        protected override void InitLayout()
        {
            base.InitLayout();
            this.BackColor = atColorSettings.Default.TextBoxBackColor;
            if (isNumeric && !isAllowSpecialChar)
                this.TextAlign = HorizontalAlignment.Right;
            this.Invalidate(true);
        }
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            //this.BorderStyle = System.Windows.Forms.BorderStyle.;
        }
        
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
                if (isAllowNegative)
                {
                    if (e.KeyChar == '-')
                    {
                        if (this.Text.Contains('-')) { e.Handled = true; }
                        return;
                    }
                }
                if (isAllowSpecialChar)
                {
                    if (e.KeyChar == '+') { return; }
                }
                if (e.KeyChar == 8 || e.KeyChar == 46) { return; }
                int n;
                _isNumber = int.TryParse(Char.ConvertFromUtf32(e.KeyChar), out n);
                if (_isNumber == false)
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
            if (e.KeyCode == Keys.Return && e.Handled == false)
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
