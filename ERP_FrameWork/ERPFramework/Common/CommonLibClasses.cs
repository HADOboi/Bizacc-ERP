using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework;
using System.Reflection;
using atACCFramework.UserControls;
using atACCFramework.BaseClasses;
using atACC.CommonExtensions;
namespace atACCFramework.Common
{
    
  public   class CommonLibClasses
    {
        public void fnFillCombo<T>(ref ComboBoxExt cboObject, List<T> _DataSource,string _DisplayMember,string _ValueMember)
        {
            cboObject.DisplayMember = _DisplayMember;
            cboObject.ValueMember = _ValueMember;
			cboObject.DataSource = _DataSource.ToList();
        }
		public void fnFillCombo<T>(ref DataGridViewComboBoxColumn cboObject, List<T> _DataSource, string _DisplayMember, string _ValueMember)
		{
			cboObject.DisplayMember = _DisplayMember;
			cboObject.ValueMember = _ValueMember;
			cboObject.DataSource = _DataSource.ToList();
		}
        public  Object GetPropertyValue(object src, string PropertyName)
        { 
            object obj=src.GetType().GetProperty(PropertyName).GetValue(src,null);
            if(obj==null)
            {
                return "";
            }
            else
            {
                return obj;
            }

        }
        


     
    }
}
