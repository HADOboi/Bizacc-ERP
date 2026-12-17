using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
namespace atACCFramework.BaseClasses
{
    public static class ExtenstionsClear
    {
        private static Dictionary<Type, Action<Control>> controldefaults = new Dictionary<Type, Action<Control>>() { 
            {typeof(ComboBox), c => ((ComboBox)c).SelectedIndex=-1},
            {typeof(atDateTimePicker), c => {((atDateTimePicker)c).Value=DateTime.Now; ((atDateTimePicker)c).SetShortFormat();}},
            {typeof(ComboBoxExt), c => ((ComboBoxExt)c).SelectedIndex=-1},
            {typeof(CheckBox), c => ((CheckBox)c).Checked = false},
            {typeof(TextBoxNormal), c => ((TextBoxNormal)c).Clear()},
            {typeof(ComboBoxNormal), c => ((ComboBoxNormal)c).SelectedIndex=-1},
            {typeof(ListBox), c => ((ListBox)c).Items.Clear()},
            {typeof(TextBox), c => ((TextBox)c).Clear()},
            {typeof(TextBoxExt), c => ((TextBoxExt)c).Clear()},
            {typeof(atNumericLabel), c => ((atNumericLabel)c).Value=0m},
            {typeof(atProductDetails), c => ((atProductDetails)c).initFields()},
             {typeof(TextAreaExt), c => ((TextAreaExt)c).Clear()},
             {typeof(TaxLabel), c => ((TaxLabel)c).Clear()},
            {typeof(RadioButton), c => ((RadioButton)c).Checked = false},
            {typeof(atImageFrame), c => ((atImageFrame)c).ImageData=null},
            {typeof(GroupBox), c => ((GroupBox)c).Controls.ClearControls()},
            {typeof(Panel), c => ((Panel)c).Controls.ClearControls()},
            {typeof(TabControl), c => ((TabControl)c).Controls.ClearControls()},
            {typeof(TabPage), c => ((TabPage)c).Controls.ClearControls()},
            {typeof(atTabControl), c => ((atTabControl)c).Controls.ClearControls()},
            {typeof(atRadioButton), c => ((atRadioButton)c).Checked=false},
            {typeof(atCheckBox), c => ((atCheckBox)c).Checked=false},
            {typeof(atListBox), c => ((atListBox)c).SelectedIndex=1},
            {typeof(atGroupBox), c => ((atGroupBox)c).Controls.ClearControls()},
            {typeof(atPanel), c => ((atPanel)c).Controls.ClearControls()},
            {typeof(atGradientPanel), c => ((atGradientPanel)c).Controls.ClearControls()},
            
            

    };

        private static void FindAndInvoke(Type type, Control control)
        {
            if (controldefaults.ContainsKey(type))
            {
                controldefaults[type].Invoke(control);
            }
        }
        public static void ClearControls(this Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                FindAndInvoke(control.GetType(), control);
            }
        }

        public static void ClearControls<T>(this Control.ControlCollection controls) where T : class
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
