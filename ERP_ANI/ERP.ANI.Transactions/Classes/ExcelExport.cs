using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework;
using System.Windows.Forms;
using System.Reflection;
using atACCORM;
using System.Data.Entity;
using System.Data.OleDb;

namespace atACC.ANI.Transactions
{
    public class ExcelExport
    {

        #region Purchase Order
        public static DataSet ImportFromExcelPO()
        {
            try
            {
                DataSet ds = new DataSet();
                OpenFileDialog _openExcel = new OpenFileDialog();
                _openExcel.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (_openExcel.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = _openExcel.FileName;
                    ds = ImportExceltoDatatablePO(sFileName);
                }
                return ds;
            }
            catch
            {
                throw;
            }

        }
        private static DataSet ImportExceltoDatatablePO(string filepath)
        {
            try
            {
                DataSet dsNew = new DataSet();
                string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filepath + ";Extended Properties=\"Excel 12.0;HDR=YES;\"";
                OleDbConnection con = new OleDbConnection(constring + "");
                DataTable dtHdr = new DataTable();
                string sqlquery = "Select * From [PurchaseOrderHDR$] ";
                OleDbDataAdapter da = new OleDbDataAdapter(sqlquery, con);
                da.Fill(dtHdr);
                dsNew.Tables.Add(dtHdr);
                DataTable dtDTL = new DataTable();
                sqlquery = "Select * From [PurchaseOrderDTL$] ";
                da = new OleDbDataAdapter(sqlquery, con);
                da.Fill(dtDTL);
                dsNew.Tables.Add(dtDTL);

                return dsNew;
            }
            catch
            {
                throw;
            }
        }
        public static void ExportToExcelPO(PurchaseOrderHDR entPurchaseOrderHDR,List<PurchaseOrderDTL> entPurchaseOrderDTLs)
        {
            try
            {
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = saveFile.FileName;
                    DataSet dsOrder = new DataSet();
                    DataTable dtHdr = new DataTable();
                    DataTable dtDTL = new DataTable();
                    List<PurchaseOrderHDR> entOrderHdrs = new List<PurchaseOrderHDR>();
                    entOrderHdrs.Add(entPurchaseOrderHDR);
                    dtHdr = ConvertToDataTable(entOrderHdrs);
                    dtDTL = ConvertToDataTable(entPurchaseOrderDTLs);
                    dsOrder.Tables.Add(dtHdr);
                    dsOrder.Tables.Add(dtDTL);
                    GenerateExcel(dsOrder, sFileName);
                    MessageBox.Show("Excel File Generated!");
                }
            }
            catch
            {
                throw;
            }
        }
        #endregion
        #region Opening Stock
        public static DataTable ImportFromExcelOS()
        {
            try
            {
                DataTable dt = new DataTable();
                OpenFileDialog _openExcel = new OpenFileDialog();
                _openExcel.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (_openExcel.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = _openExcel.FileName;
                    
                    dt = ImportExceltoDatatableOS(sFileName);
                }
                return dt;
            }
            catch
            {
                throw;
            }
        }
        private static DataTable ImportExceltoDatatableOS(string filepath)
        {
            try
            {
                string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filepath + ";Extended Properties=\"Excel 12.0;HDR=YES;\"";
                using (OleDbConnection con = new OleDbConnection(constring + ""))
                {
                    con.Open();
                    try
                    {
                        DataTable dtsheets = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        SheetView sh = new SheetView(dtsheets);
                        if (sh.ShowDialog() == DialogResult.OK)
                        {
                            if (sh.SelectedSheetName.Trim() == "") { return null; }
                            DataTable dtDTL = new DataTable();
                            string sqlquery = "Select * From [" + sh.SelectedSheetName + "]";
                            OleDbDataAdapter da = new OleDbDataAdapter(sqlquery, con);
                            da.Fill(dtDTL);
                            return dtDTL;
                        }
                        else
                        {
                            return null;
                        }
                    }
                    catch
                    {
                        throw;

                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
            catch
            {
                throw;
            }
        }
        #endregion
        #region Purchase Invoice
        public static DataSet ImportFromExcelPI()
        {
            try
            {
                DataSet ds = new DataSet();
                OpenFileDialog _openExcel = new OpenFileDialog();
                _openExcel.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (_openExcel.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = _openExcel.FileName;
                    ds = ImportExceltoDatatablePI(sFileName);
                }
                return ds;
            }
            catch
            {
                throw;
            }

        }
        private static DataSet ImportExceltoDatatablePI(string filepath)
        {
            try
            {
                DataSet dsNew = new DataSet();
                string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filepath + ";Extended Properties=\"Excel 12.0;HDR=YES;\"";
                OleDbConnection con = new OleDbConnection(constring + "");
                DataTable dtHdr = new DataTable();
                string sqlquery = "Select * From [PurchaseHDR$] ";
                OleDbDataAdapter da = new OleDbDataAdapter(sqlquery, con);
                da.Fill(dtHdr);
                dsNew.Tables.Add(dtHdr);
                DataTable dtDTL = new DataTable();
                sqlquery = "Select * From [PurchaseDTL$] ";
                da = new OleDbDataAdapter(sqlquery, con);
                da.Fill(dtDTL);
                dsNew.Tables.Add(dtDTL);
                return dsNew;
            }
            catch
            {
                throw;
            }
        }
        public static void ExportToExcelPI(PurchaseHDR entPurchaseHDR, List<PurchaseDTL> entPurchaseDTLs)
        {
            try
            {
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = saveFile.FileName;
                    DataSet dsOrder = new DataSet();
                    DataTable dtHdr = new DataTable();
                    DataTable dtDTL = new DataTable();
                    List<PurchaseHDR> entHdrs = new List<PurchaseHDR>();
                    entHdrs.Add(entPurchaseHDR);
                    dtHdr = ConvertToDataTable(entHdrs);
                    dtDTL = ConvertToDataTable(entPurchaseDTLs);
                    dsOrder.Tables.Add(dtHdr);
                    dsOrder.Tables.Add(dtDTL);
                    GenerateExcel(dsOrder, sFileName);
                    MessageBox.Show("Excel File Generated!");
                }
            }
            catch
            {
                throw;
            }
        }
        public static void ExportToExcelPIForBarcode(PurchaseHDR entPurchaseHDR, List<PurchaseDTL> entPurchaseDTLs)
        {
            try
            {
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = saveFile.FileName;
                    DataSet dsOrder = new DataSet();
                    DataTable dtDTL = new DataTable();
                    dtDTL = ConvertToDataTable(entPurchaseDTLs.Select(x=> new
                    {
                        x.ProductCode,
                        x.ProductName,
                        Qty = x.Qty + (x.FreeQty ?? 0),
                        x.SalesRate
                    }).ToList());
                    dsOrder.Tables.Add(dtDTL);
                    GenerateExcel(dsOrder, sFileName);
                    MessageBox.Show("Excel File Generated!");
                }
            }
            catch
            {
                throw;
            }
        }
        #endregion

        static DataTable ConvertToDataTable<T>(List<T> models)
        {
            // creating a data table instance and typed it as our incoming model   
            // as I make it generic, if you want, you can make it the model typed you want.  
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties of that model  
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Loop through all the properties              
            // Adding Column name to our datatable  
            List<PropertyInfo> _properties = new List<PropertyInfo>();
            foreach (PropertyInfo prop in Props)
            {
                if (!isValidDataType(prop.PropertyType.ToString()))
                {
                    continue;
                }
                if (prop.Name == "id")
                {
                    continue;
                }
                if (prop.Name == "iVersion")
                {
                    continue;
                }
                if (prop.Name == "cAction")
                {
                    continue;
                }
                if (prop.Name == "CreatedDate")
                {
                    continue;
                }
                if (prop.Name == "ModifiedDate")
                {
                    continue;
                }
                if (prop.Name == "ContextID")
                {
                    continue;
                }
               
                //Setting column names as Property names    
                dataTable.Columns.Add(prop.Name);
                _properties.Add(prop);

            }
            // Adding Row and its value to our dataTable  
            foreach (T item in models)
            {
                var values = new object[_properties.Count];
                for (int i = 0; i < _properties.Count; i++)
                {
                    //inserting property values to datatable rows    
                    values[i] = _properties[i].GetValue(item, null);
                }
                // Finally add value to datatable    
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
        private static bool isValidDataType(string dataType)
        {
            bool isValid = false;
            switch (dataType)
            {
                case "System.Nullable`1[System.Double]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Decimal]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int16]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int32]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Int64]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.Boolean]":
                    isValid = true;
                    break;
                case "System.Nullable`1[System.DateTime]":
                    isValid = true;
                    break;
                case "System.Boolean":
                    isValid = true;
                    break;
                case "System.Int16":
                    isValid = true;
                    break;
                case "System.Int32":
                    isValid = true;
                    break;
                case "System.Int64":
                    isValid = true;
                    break;
                case "System.String":
                    isValid = true;
                    break;
                case "System.Decimal":
                    isValid = true;
                    break;
                case "System.Double":
                    isValid = true;
                    break;
            }
            return isValid;
        }
        public static void GenerateExcel(System.Data.DataSet dataSet, string path)
        {
            try
            {

                // create a excel app along side with workbook and worksheet and give a name to it  
                Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbook excelWorkBook = excelApp.Workbooks.Add();
                Microsoft.Office.Interop.Excel._Worksheet xlWorksheet = excelWorkBook.Sheets[1];
                Microsoft.Office.Interop.Excel.Range xlRange = xlWorksheet.UsedRange;
                foreach (DataTable table in dataSet.Tables)
                {
                    //Add a new worksheet to workbook with the Datatable name  
                    Microsoft.Office.Interop.Excel.Worksheet excelWorkSheet = excelWorkBook.Sheets.Add();
                    excelWorkSheet.Name = table.TableName;

                    // add all the columns  
                    for (int i = 1; i < table.Columns.Count + 1; i++)
                    {
                        excelWorkSheet.Cells[1, i] = table.Columns[i - 1].ColumnName;
                    }

                    // add all the rows  
                    for (int j = 0; j < table.Rows.Count; j++)
                    {
                        for (int k = 0; k < table.Columns.Count; k++)
                        {
                            excelWorkSheet.Cells[j + 2, k + 1] = table.Rows[j].ItemArray[k].ToString();
                        }
                    }
                }
                excelWorkBook.SaveAs(path); // -> this will do the custom  
                excelWorkBook.Close();
                excelApp.Quit();
            }
            catch
            {
                throw;
            }
        }
      
        private static void CopyData(Object Pdtl, Object PreturnDtl)
        {
            Type sourceType = Pdtl.GetType();
            Type targetType = PreturnDtl.GetType();
            PropertyInfo[] srcProps = sourceType.GetProperties();
            foreach (PropertyInfo srcProp in srcProps)
            {
                PropertyInfo targetProperty = targetType.GetProperty(srcProp.Name);
                if (!isValidDataType(srcProp.PropertyType.ToString()))
                {
                    continue;
                }
                if (srcProp.Name == "id")
                {
                    continue;
                }
                if (!srcProp.CanRead)
                {
                    continue;
                }

                if (targetProperty == null)
                {
                    continue;
                }
                if (!targetProperty.CanWrite)
                {
                    continue;
                }
                if (targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
                {
                    continue;
                }
                if ((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
                {
                    continue;
                }
                if (!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                {
                    continue;
                }
                // Passed all tests, lets set the value
                try
                {

                    targetProperty.SetValue(PreturnDtl, srcProp.GetValue(Pdtl, null), null);
                }
                catch (Exception) { }
            }
        }

    }
}
