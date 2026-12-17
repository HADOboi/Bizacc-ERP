using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
namespace atACCFramework.BaseClasses
{
    public static class ExtenstionsEnable
    {
        private static Dictionary<Type, Action<Control>> controldefaults = new Dictionary<Type, Action<Control>>() { 
            {typeof(TextBox), c => ((TextBox)c).Enabled=true},
            {typeof(TextBoxExt), c => ((TextBoxExt)c).Enabled=true},
            {typeof(TextAreaExt), c => ((TextAreaExt)c).Enabled=true},
            {typeof(TaxLabel), c => ((TaxLabel)c).Enabled=true},
            {typeof(TextBoxNormal), c => ((TextBoxNormal)c).Enabled=true},
            {typeof(ComboBoxNormal), c => ((ComboBoxNormal)c).Enabled=true},
            {typeof(atButton), c => ((atButton)c).Enabled=true},
            {typeof(atNumericLabel), c => ((atNumericLabel)c).Enabled=true},
            {typeof(DataGridView), c => ((DataGridView)c).Enabled=true},
            {typeof(atGridView), c => ((atGridView)c).Enabled=true},
            {typeof(DateTimePicker), c => ((DateTimePicker)c).Enabled=true},
             {typeof(ComboBox), c => ((ComboBox)c).Enabled=true},
             {typeof(ComboBoxExt), c => ((ComboBoxExt)c).Enabled=true},
            {typeof(CheckBox), c => ((CheckBox)c).Enabled = true},
            {typeof(ListBox), c => ((ListBox)c).Enabled=true},
            {typeof(RadioButton), c => ((RadioButton)c).Enabled = true},
            {typeof(atImageFrame), c => ((atImageFrame)c).Enabled = true},
            {typeof(GroupBox), c => ((GroupBox)c).Controls.EnableControls()},
            {typeof(Panel), c => ((Panel)c).Controls.EnableControls()},
             {typeof(TabControl), c => ((TabControl)c).Controls.EnableControls()},
            {typeof(TabPage), c => ((TabPage)c).Controls.EnableControls()},
            {typeof(atTabControl), c => ((atTabControl)c).Controls.EnableControls()},
            {typeof(atRadioButton), c => ((atRadioButton)c).Enabled=true},
            {typeof(atCheckBox), c => ((atCheckBox)c).Enabled=true},
            {typeof(atListBox), c => ((atListBox)c).Controls.EnableControls()},
            {typeof(atGroupBox), c => ((atGroupBox)c).Controls.EnableControls()},
			{typeof(atGroupCheckBox), c => 
				{
					if(((atGroupCheckBox)c).ShowCheckBox == false || ((atGroupCheckBox)c).Checked)
						((atGroupCheckBox)c).Controls.EnableControls();
					else
						((atGroupCheckBox)c).EnableCheckBox = true;
				}
			},
            {typeof(atPanel), c => ((atPanel)c).Controls.EnableControls()},
			{typeof(atGradientPanel), c => ((atGradientPanel)c).Controls.EnableControls()},
            {typeof(atDateTimePicker), c => ((atDateTimePicker)c).Enabled=true}			
    };

        private static void FindAndInvoke(Type type, Control control)
        {
            if (controldefaults.ContainsKey(type))
            {
                controldefaults[type].Invoke(control);
            }
        }
        public static void EnableControls(this Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                FindAndInvoke(control.GetType(), control);
            }
        }

        public static void EnableControls<T>(this Control.ControlCollection controls) where T : class
        {
            if (!controldefaults.ContainsKey(typeof(T))) return;

            foreach (Control control in controls)
            {
                if (control.GetType().Equals(typeof(T)))
                {
                    FindAndInvoke(typeof(T), control);
                }
            }

        }

    }
}
