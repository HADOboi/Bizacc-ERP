using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Globalization;
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
	public class atGroupCheckBox : System.Windows.Forms.GroupBox
	{
	    #region Private Fields
		bool _showCheckBox = false;
		atCheckBox _chk = new atCheckBox();
		public delegate void OnCheckedChangedEventHandler(object childControl);
		public event OnCheckedChangedEventHandler CheckedChanged;
	    #endregion

        #region Constructor
        public atGroupCheckBox()
        {
            if (GlobalFunctions2.LanguageCulture == null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions2.LanguageCulture);
            }
        }
        #endregion

        protected override void InitLayout()
		{
			base.InitLayout();
			this.BackColor = atColorSettings.Default.GroupBoxBackColor;
			
			_chk.CheckedChanged -= new EventHandler(chk_CheckedChanged);
			_chk.CheckedChanged += new EventHandler(chk_CheckedChanged);
			this.Controls.Add(_chk);
            if (GlobalFunctions2.LanguageCulture == "ar-QA")
            {
                _chk.Location = new System.Drawing.Point(-35, -4);
            }
            else
            {
                _chk.Location = new System.Drawing.Point(10, -5);
            }
			_chk.Width = this.Width;
			_chk.Visible = _showCheckBox;
			this.CheckedChanged += new OnCheckedChangedEventHandler(atGroupCheckBox_CheckedChanged);
			
		}
		void atGroupCheckBox_CheckedChanged(object childControl){}

	    #region Private methods
		void chk_CheckedChanged(object sender, EventArgs e)
		{
			foreach(System.Windows.Forms.Control item in this.Controls)
			{
				if(item.Name != _chk.Name)
					CheckedChanged(item);
			}
		}
	    #endregion

	    #region Public Properties
		public bool ShowCheckBox
		{
			get { return _showCheckBox; }
			set
			{
				_showCheckBox = value;
				_chk.Visible = _showCheckBox;
			}
		}
		public string CheckBoxText
		{
			get { return _chk.Text; }
			set { _chk.Text = value; }
		}
		public bool EnableCheckBox
		{
			get { return _chk.Enabled; }
			set { _chk.Enabled = value; }
		}
		public bool Checked
		{
			get { return _chk.Checked; }
			set { _chk.Checked = value;	}
		}
	    #endregion
	}
}
