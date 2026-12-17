using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
namespace atACCFramework.BaseClasses
{
    public static class ExtenstionsDisable
    {
        private static Dictionary<Type, Action<Control>> controldefaults = new Dictionary<Type, Action<Control>>() { 
            {typeof(TextBox), c => ((TextBox)c).Enabled=false},
            {typeof(TextBoxExt), c => ((TextBoxExt)c).Enabled=false},
            {typeof(TextBoxNormal), c => ((TextBoxNormal)c).Enabled=false},
            {typeof(ComboBoxNormal), c => ((ComboBoxNormal)c).Enabled=false},
            {typeof(TextAreaExt), c => ((TextAreaExt)c).Enabled=false},
            {typeof(TaxLabel), c => ((TaxLabel)c).Enabled=false},
			{typeof(atButton), c => ((atButton)c).Enabled=false},
            {typeof(DataGridView), c => ((DataGridView)c).Enabled=false},
            {typeof(atNumericLabel), c => ((atNumericLabel)c).Enabled=false},
            {typeof(atGridView), c => ((atGridView)c).Enabled=false},
            {typeof(DateTimePicker), c => ((DateTimePicker)c).Enabled=false},
            {typeof(ComboBox), c => ((ComboBox)c).Enabled=false},
            {typeof(ComboBoxExt), c => ((ComboBoxExt)c).Enabled=false},
            {typeof(CheckBox), c => ((CheckBox)c).Enabled = false},
            {typeof(ListBox), c => ((ListBox)c).Enabled=false},
            {typeof(RadioButton), c => ((RadioButton)c).Enabled = false},
            {typeof(atImageFrame), c => ((atImageFrame)c).Enabled = false},
            {typeof(GroupBox), c => ((GroupBox)c).Controls.DisableControls()},
            {typeof(Panel), c => ((Panel)c).Controls.DisableControls()},
             {typeof(TabControl), c => ((TabControl)c).Controls.DisableControls()},
            {typeof(TabPage), c => ((TabPage)c).Controls.DisableControls()},
            {typeof(atTabControl), c => ((atTabControl)c).Controls.DisableControls()},
            {typeof(atRadioButton), c => ((atRadioButton)c).Enabled=false},
            {typeof(atCheckBox), c => ((atCheckBox)c).Enabled=false},
            {typeof(atListBox), c => ((atListBox)c).Enabled=false},
            {typeof(atGroupBox), c => ((atGroupBox)c).Controls.DisableControls()},
            {typeof(atPanel), c => ((atPanel)c).Controls.DisableControls()},
			{typeof(atGradientPanel), c => ((atGradientPanel)c).Controls.DisableControls()},
            {typeof(atDateTimePicker), c => {((atDateTimePicker)c).Enabled=false;((atDateTimePicker)c).SetCustomFormat();}}
            
    };

        private static void FindAndInvoke(Type type, Control control)
        {
            if (controldefaults.ContainsKey(type))
            {
                controldefaults[type].Invoke(control);
            }
        }
        public static void DisableControls(this Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                FindAndInvoke(control.GetType(), control);
            }
        }

        public static void DisableControls<T>(this Control.ControlCollection controls) where T : class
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
