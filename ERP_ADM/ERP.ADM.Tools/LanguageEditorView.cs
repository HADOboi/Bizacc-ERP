using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;
using atACCFramework.BaseClasses;
using atACCORM;
using atACCFramework.Common;
using atACC.CommonMessages;

namespace atACC.ADM.Tools
{
	public partial class LanguageEditorView : FormBase
	{
		atACCContextEntities db;
		CommonLibClasses objLib;
		List<MenuDetail> entFormMenuDetails; 

		public LanguageEditorView()
		{
			InitializeComponent();
		}

		private void LanguageEditorView_Load(object sender, EventArgs e)
		{
			InitEntities();
			InitCombos();
			Clear();
		}

		private void InitEntities()
		{
			db = new atACCContextEntities();
			objLib = new CommonLibClasses();
			entFormMenuDetails = db.MenuDetails.Where(x => x.isForm.Value == true && x.ClassName!="").ToList();

		}

		private void InitCombos()
		{
			objLib.fnFillCombo(ref cbForms, entFormMenuDetails, "ClassName", "ClassName");

			#region Fill Language Combo
			DataTable dtLanguages=new DataTable();
			dtLanguages.Columns.Add("LangKey");
			dtLanguages.Columns.Add("LangName");

			dtLanguages.Rows.Add("en","English");
			dtLanguages.Rows.Add("ar","Arabic");
			
			cbLanguage.DataSource = dtLanguages;
			cbLanguage.ValueMember = "LangKey";
			cbLanguage.DisplayMember = "LangName";
			#endregion
		}

		private void Clear()
		{
			cbForms.SelectedIndex = -1;
			cbLanguage.SelectedIndex = -1;
		}

		private void ShowGrid()
		{ 
			//MessageKeys messageKeys=new MessageKeys();
			//foreach(System.Configuration.SettingsProperty s in )
			//{
			//    atMessageBox.Show(s.Name);
			//    atMessageBox.Show(Properties.Settings.Default[s.Name].ToString());

			//}
		}

		private void UpdateControlProperty()
		{
			cbForms.Visible = rdoWindow.Checked;
		}

		private void rdoGeneral_CheckedChanged(object sender, EventArgs e)
		{
			UpdateControlProperty();
		}

		private void rdoWindow_CheckedChanged(object sender, EventArgs e)
		{
			UpdateControlProperty();
		}
	}
}
