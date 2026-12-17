using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
namespace atACCFramework.BaseClasses
{
    public static class OtherExtentions
    {
        public static Object GetPropValue(this Object obj, String name)
        {
            foreach (String part in name.Split('.'))
            {
                if (obj == null) { return null; }

                Type type = obj.GetType();
                PropertyInfo info = type.GetProperty(part);
                if (info == null) { return null; }

                obj = info.GetValue(obj, null);
            }
            return obj;
        }
        public static string GetCharInsertText(this System.Windows.Forms.TextBox textBox, char newChar)
        {
            string res = textBox.Text;
            if (textBox.SelectedText.Length > 0)
            {
                res = res.Replace(textBox.SelectedText, newChar.ToString());
            }
            else
            {
                res = res.Insert(textBox.SelectionStart, newChar.ToString());
            }
            if(res.Contains("\b"))
            {
                int iBackSpacePos = res.IndexOf("\b");
                res = (iBackSpacePos > 0 
                                ? res.Substring(0, iBackSpacePos - 1) 
                                : "") 
                                + res.Substring(iBackSpacePos + 1);
            }
            return res;
        }
    }
}
