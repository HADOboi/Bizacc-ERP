using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using System.Reflection;
using atACCORM;
namespace atACC.Common
{
   public  class UIHelper
   {
      
       public  Form ActivateDialog(string AssemblyName, string ClassName)
       {
           try
           {
               AssemblyName = AssemblyName.Replace("atACC", "ERP");
               Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
               Type type = assembly.GetType(ClassName);
               Form form = (Form)Activator.CreateInstance(type);
               form.StartPosition = FormStartPosition.CenterScreen;
               form.ShowDialog();
               return form;
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }
       public Form GetForm(int _ContextID)
       {
           try
           {
               atACCContextEntities db = atContext.CreateContext();
               MenuDetail menuedetail = new MenuDetail();
               if (db.MenuDetails.Any(x => x.id == _ContextID))
               {
                   menuedetail = db.MenuDetails.Where(x => x.id == _ContextID).Single();
                   menuedetail.AssemblyName = menuedetail.AssemblyName.Replace("atACC", "ERP");
                   Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\" + menuedetail.AssemblyName + ".dll");
                   Type type = assembly.GetType(menuedetail.ClassName);
                   Form form = (Form)Activator.CreateInstance(type);
                   form.StartPosition = FormStartPosition.CenterScreen;
                   return form;
               }
               else
               {
                   throw new Exception("Invalid Context ID");
               }
           }
           catch (Exception ex)
           {

               throw ex;
           }

       }
       public  Form ActivateDialog(int _ContextID)
       {
           try
           {
               atACCContextEntities db=atContext.CreateContext();
               MenuDetail menuedetail = new MenuDetail();
               if (db.MenuDetails.Any(x => x.id == _ContextID))
               {
                   menuedetail = db.MenuDetails.Where(x => x.id == _ContextID).Single();
                   menuedetail.AssemblyName = menuedetail.AssemblyName.Replace("atACC", "ERP");
                   return ActivateDialog(menuedetail.AssemblyName, menuedetail.ClassName);
               }
               else
               {
                   throw new Exception("Invalid Context ID");
               }
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }
   }
}
