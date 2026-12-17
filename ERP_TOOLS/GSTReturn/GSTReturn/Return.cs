using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Reflection;
using System.Data.SqlClient;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACCORM;
using atACC.CommonMessages;
using atACCFramework.Common;
using Excel = Microsoft.Office.Interop.Excel;

namespace GSTReturn
{
	public partial class Return : FormBase
	{
		DateTime _fromDate;
		DateTime _toDate;
		ReturnType _returnType;

		enum ReturnType
		{ 
			R1 = 1,
			R2 = 2,
			R3B = 3
		}
		public Return(DateTime fromDate, DateTime toDate, int returnType)
		{
			InitializeComponent();
			_fromDate = fromDate;
			_toDate = toDate;
			_returnType = (ReturnType) returnType;
		}
		private object[,] GetDataArray(DataTable dt)
		{
			var data = new object[dt.Rows.Count, dt.Columns.Count];
			for(var row = 0; row < dt.Rows.Count; row++)
			{
				for(var column = 0; column < dt.Columns.Count; column++)
				{
					data[row, column] = dt.Rows[row][column];
				}
			}
			return data;
		}
		private void SaveSheet(Excel._Workbook oWB,string sSheetName, DataTable dtData, int iRowStart)
		{
			Excel._Worksheet oSheet = (Excel._Worksheet)oWB.Sheets[sSheetName];
			int rows = dtData.Rows.Count;
			int columns = dtData.Columns.Count;
			var data = GetDataArray(dtData);
			var startCell = (Excel.Range)oSheet.Cells[iRowStart, 1];
			var endCell = (Excel.Range)oSheet.Cells[iRowStart + rows - 1, columns];
			Excel.Range oRg = oSheet.Range[startCell, endCell];
			oRg.set_Value(Type.Missing, data);
			//oRg.Value2 = data;
		}
		private void GenerateReturn1()
		{
			Excel.Application oXL = null;
			Excel._Workbook oWB = null;

			try
			{
				SaveFileDialog obj = new SaveFileDialog();
				obj.Filter = "Excel |*.xlsx";
				obj.AddExtension = true;
				if(obj.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{

					lblLoading.Text = "Fetching Data..."; lblLoading.Refresh();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", _fromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", _toDate));
					DataSet dsReturn = (new SqlHelper()).ExecuteProcedure("[SPGSTReturn1]", sqlParameters);
					DataTable dtB2B = dsReturn.Tables[0];
					DataTable dtB2CL = dsReturn.Tables[1];
					DataTable dtB2CS = dsReturn.Tables[2];
					DataTable dtCDNR = dsReturn.Tables[3];
					DataTable dtCDNUR = dsReturn.Tables[4];
					DataTable dtHSN = dsReturn.Tables[5];
					DataTable dtDocs = dsReturn.Tables[6];

					lblLoading.Text = "Creating File..."; lblLoading.Refresh();
					string sSourceFile = Application.StartupPath + @"\GSTR1_Excel_Workbook_Template_V1.6.xlsx";
					string sTargetFile = obj.FileName;
					File.Copy(sSourceFile, sTargetFile);

					lblLoading.Text = "Opening File..."; lblLoading.Refresh();
					//Start Excel and get Application object.
					oXL = (Excel.Application)new Excel.Application();

					//Get a target workbook.
					oWB = (Excel._Workbook)(oXL.Workbooks.Open(sTargetFile, 0, false));
					oXL.Calculation = Excel.XlCalculation.xlCalculationManual;


					//Save b2b sheet
					lblLoading.Text = "Inserting B2B Invoices..."; lblLoading.Refresh();
					SaveSheet(oWB, "b2b", dtB2B, 5);

					//Save b2cl sheet
					lblLoading.Text = "Inserting B2CL Invoices..."; lblLoading.Refresh();
					SaveSheet(oWB, "b2cl", dtB2CL, 5);

					//Save b2cs sheet
					lblLoading.Text = "Inserting B2CS Invoices..."; lblLoading.Refresh();
					SaveSheet(oWB, "b2cs", dtB2CS, 5);

					//Save cdnr sheet
					lblLoading.Text = "Inserting Credit Note Invoices..."; lblLoading.Refresh();
					SaveSheet(oWB, "cdnr", dtCDNR, 5);

					//Save cdnur sheet
					lblLoading.Text = "Inserting Credit Note Unregisterd Invoices..."; lblLoading.Refresh();
					SaveSheet(oWB, "cdnur", dtCDNUR, 5);

					//Save hsn sheet
					lblLoading.Text = "Inserting HSN Details..."; lblLoading.Refresh();
					SaveSheet(oWB, "hsn", dtHSN, 5);

					//Save docs sheet
					lblLoading.Text = "Inserting Docs Details..."; lblLoading.Refresh();
					SaveSheet(oWB, "docs", dtDocs, 5);


					lblLoading.Text = "Saving File..."; lblLoading.Refresh();
					oWB.Save();
					oWB.Close();
					oXL.Quit();
					atMessageBox.Show(MessageKeys.MsgSavedSucessfully);
				}
				this.Close();
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex);
				if(oWB != null)
					oWB.Close();
				if(oXL != null)
					oXL.Quit();
				this.Close();
			}
		}
		private void GenerateR3B()
		{
			Excel.Application oXL = null;
			Excel._Workbook oWB = null;

			try
			{
				SaveFileDialog obj = new SaveFileDialog();
				obj.Filter = "Excel |*.xlsm";
				obj.AddExtension = true;
				if(obj.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{

					lblLoading.Text = "Fetching Data..."; lblLoading.Refresh();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", _fromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", _toDate));
					DataSet dsReturn = (new SqlHelper()).ExecuteProcedure("[SPGSTReturn3B]", sqlParameters);
					DataTable dtData = dsReturn.Tables[0];
					DataTable dtPOS = dsReturn.Tables[1];

					lblLoading.Text = "Creating File..."; lblLoading.Refresh();
					string sSourceFile = Application.StartupPath + @"\GSTR3B_Excel_Utility_V4.1.xlsm";
					string sTargetFile = obj.FileName;
					File.Copy(sSourceFile, sTargetFile);

					lblLoading.Text = "Opening File..."; lblLoading.Refresh();
					//Start Excel and get Application object.
					oXL = (Excel.Application)new Excel.Application();

					//Get a target workbook.
					oWB = (Excel._Workbook)(oXL.Workbooks.Open(sTargetFile, 0, false));
					oXL.Calculation = Excel.XlCalculation.xlCalculationManual;
					Excel._Worksheet oSheet = (Excel._Worksheet)oWB.Sheets["GSTR-3B"];
					if(dtData.Rows.Count > 0)
					{
						oSheet.Cells[5, 3] = dtData.Rows[0][0].ToString();//GSTN
						oSheet.Cells[6, 3] = dtData.Rows[1][0].ToString();//CompanyName
						oSheet.Cells[5, 7] = dtData.Rows[2][0].ToString();//Year
						oSheet.Cells[6, 7] = dtData.Rows[3][0].ToString();//Month
						
						oSheet.Cells[11, 3] = dtData.Rows[4][0].ToString();//NonZero Taxable
						oSheet.Cells[11, 4] = dtData.Rows[5][0].ToString();//NonZero IGST
						oSheet.Cells[11, 5] = dtData.Rows[6][0].ToString();//NonZero CGST
						oSheet.Cells[11, 7] = dtData.Rows[7][0].ToString();//NonZero Cess

						oSheet.Cells[12, 3] = dtData.Rows[8][0].ToString();//Zero Taxable
						oSheet.Cells[12, 4] = dtData.Rows[9][0].ToString();//Zero IGST
						oSheet.Cells[12, 7] = dtData.Rows[10][0].ToString();//Zero Cess

						oSheet.Cells[14, 3] = dtData.Rows[11][0].ToString();//Revese Charge Taxable
						oSheet.Cells[14, 4] = oSheet.Cells[24, 3] = dtData.Rows[12][0].ToString();//Revese Charge IGST
						oSheet.Cells[14, 5] = oSheet.Cells[24, 4] = dtData.Rows[13][0].ToString();//Revese Charge CGST
						oSheet.Cells[14, 7] = oSheet.Cells[24, 6] = dtData.Rows[14][0].ToString();//Revese Charge Cess

						oSheet.Cells[26, 3] = dtData.Rows[15][0].ToString();//Normal Purchase IGST
						oSheet.Cells[26, 4] = dtData.Rows[16][0].ToString();//Normal Purchase CGST
						oSheet.Cells[26, 6] = dtData.Rows[17][0].ToString();//Normal Purchase Cess

					}

					for(int i = 0; i < dtPOS.Rows.Count; i++)
					{
						oSheet.Cells[79 + i, 2] = dtPOS.Rows[i][0].ToString();
						oSheet.Cells[79 + i, 3] = dtPOS.Rows[i][1].ToString();
						oSheet.Cells[79 + i, 4] = dtPOS.Rows[i][2].ToString();
					}

					lblLoading.Text = "Saving File..."; lblLoading.Refresh();
					oWB.Save();
					oWB.Close();
					oXL.Quit();
					atMessageBox.Show(MessageKeys.MsgSavedSucessfully);
				}
				this.Close();
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex);
				if(oWB != null)
					oWB.Close();
				if(oXL != null)
					oXL.Quit();
				this.Close();
			}
		}
		private void Return_Shown(object sender, EventArgs e)
		{
			if(_returnType == ReturnType.R1)
				GenerateReturn1();
			else
				GenerateR3B();
		}
	}
}
