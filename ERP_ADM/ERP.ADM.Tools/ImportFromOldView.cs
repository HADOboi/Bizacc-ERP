using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using atACC.Common.SubForms;
using MySql.Data.MySqlClient;
using atACC.UI;
namespace atACC.ADM.Tools
{
    public partial class ImportFromOldView : FormBase
    {
        #region Private Variables
        DataTable dtProductGroup;
        DataTable dtProduct;
        DataTable dtSlabs;
        string sError="";
        string sWarnings = "";
        #endregion

        #region Constructor
        public ImportFromOldView()
        {
            InitializeComponent();
        }
        #endregion

        #region private methods
        public static DataTable ShowAllDataBases(string serverName)
        {
            try
            {
                if (serverName == "") return null;
                MySqlConnection con = new MySqlConnection("server=" + serverName + ";uid=root;pwd=root");
                MySqlCommand Cmd = new MySqlCommand("SHOW DATABASES WHERE `Database` NOT IN ('mysql','information_schema','performance_schema','ataccmas28')", con);
                MySqlDataAdapter Adp = new MySqlDataAdapter(Cmd);
                DataTable Dt = new DataTable("AllDB");
                Adp.Fill(Dt);
                return Dt;
            }
            catch
            {
                return null;
            }
        }
       
        private void LoadDataBase()
        {
            this.Cursor = Cursors.WaitCursor;
            DataTable Dt = ShowAllDataBases(txtserver.Text);
            cmbdatabase.DisplayMember = "DataBase";
            cmbdatabase.ValueMember = "DataBase";
            cmbdatabase.DataSource = Dt;
            this.Cursor = Cursors.Default;
            cmbdatabase.DroppedDown = true;
        }
        #region Product Group
        private void fnCreateProductGroups()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                fnCreateSubProductGroups("1");
                this.Cursor = Cursors.Arrow;
                atMessageBox.Show(MessageKeys.MsgProductGroupsImported);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Arrow;
                atMessageBox.Show(ex.Message);
            }
        }
        private void fnCreateSubProductGroups(string sGpUnder)
        {
            try
            {

                string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
                using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
                {
                    conn.Open();
                    try
                    {
                        string sql = " SELECT Gpcode,GpName,GpUnder FROM productgroup where Builtin=0 and GpUnder=" + sGpUnder;
                        dtProductGroup = new DataTable();
                        MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                        dad.Fill(dtProductGroup);

                        foreach (DataRow drow in dtProductGroup.Rows)
                        {
                            fnCreateProductGroup(drow);
                            fnCreateSubProductGroups(drow["Gpcode"].ToString2());                            
                        }
                        
                    }
                    catch(Exception ex)
                    {                        
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
                
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool fnCreateProductGroup(DataRow drow)
        {
            if (drow["GpUnder"].ToString() == "") { return false; }
            if (drow["GpName"].ToString() == "") { return false; }
            if (drow["Gpcode"].ToString() == "")
            {
                drow["Code"] = GetSeqNoProductGroup();
            }
            using (atACCContextEntities db = atContext.CreateContext())
            {
                string sGroupName = drow["GpName"].ToString();
                if (db.ProductGroups.Where(x => x.Name == sGroupName).Any())
                {
                    return false;
                }
                string sGroupUnder = drow["GpUnder"].ToString();
                ProductGroup group = db.ProductGroups.Where(x => x.Code == sGroupUnder).SingleOrDefault();
                if (group == null) { return false; }
                ProductGroup productGroup = new ProductGroup();
                productGroup.LocationID = GlobalFunctions.LoginLocationID;
                productGroup.LoginUserID = GlobalFunctions.LoginUserID;
                productGroup.Code =  drow["Gpcode"].ToString();
                productGroup.Name =  drow["GpName"].ToString();
                productGroup.FK_Under = group.id;
                db.ProductGroups.AddObject(productGroup);
                db.SaveChanges();
            }
            return true;
        }
        private string GetSeqNoProductGroup()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ProductGroup, 0, 0, "");
        }
        #endregion

        #region Product
        private void fnCreateProducts()
        {
            this.Cursor = Cursors.WaitCursor;
                dtProduct = new DataTable();
                string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = @"SELECT Pcode,Pname,GpCode,MinLmt,ReOrderLmt,MaxLmt,PDesc,PurRate,SaleRate,UnitInRpt,PurchaseUnit,SalesUnit,PurRate1,PurRate2,PurRate3
                        , PurRate4,0 as PurRate5, UserField1, UserField2, UserField3, UserField4, UserField5, UserField6, UserField7, UserField8, UserField9, UserField10, MRPRate
                        , NonStock, PLUNO, AddlUnitRpt, minSalesRate,PDesc10 
                        FROM product WHERE STATUS = -1";
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtProduct);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtProduct.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtProduct.Rows)
                    {
                        fnCreateProduct(drow, conn);
                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }
                    if (sWarnings != "")
                    {
                        if (sWarnings.Length > 500) sWarnings = sWarnings.Substring(0, 500) + "...";
                        atMessageBox.Show(sWarnings, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    if(sError!="")
                    {
                        if(MessageBox.Show(MessageKeys.MsgProductsImportedWithErrorsDoYouWantToShowErrors,"",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                        {
                            atMessageBox.Show(sError);
                         }
                    }
                    else
                    {
                        atMessageBox.Show(MessageKeys.MsgProductsImported);
                    }

                }
                catch (Exception ex)
                {

                }
                finally
                {
                    conn.Close();
                }
                this.Cursor = Cursors.Arrow;
            }
        }
        public string ToLatin(string ArabicString)
        {
            Encoding unicode = Encoding.GetEncoding(1252);
            var bytes = unicode.GetBytes(ArabicString);

            Encoding latin = Encoding.GetEncoding(1256);
            return latin.GetString(bytes);
        }
        private bool fnCreateProduct(DataRow drow,MySqlConnection conn)
        {
            try
            {
                bool isUnitExist = false;
                if (drow["Pname"].ToString() == "") { return false; }
                if (drow["GpCode"].ToString() == "") { return false; }
                if (drow["Pcode"].ToString() == "")
                {
                    drow["Pcode"] = GetSeqNoProduct();
                }
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    string sProductName = drow["Pname"].ToString();
                    if (db.Products.Where(x => x.Name == sProductName).Any() && !GlobalFunctions.blnEnableDuplicateProductNameCreation)
                    {
                        //atMessageBox.Show(MessageKeys.MsgAlreadyAProductExistsWithName +  " " + sProductName);
                        sWarnings += MessageKeys.MsgAlreadyAProductExistsWithName + " " + sProductName + Environment.NewLine;
                        return false;
                    }
                    string sCode = drow["Pcode"].ToString();
                    if (db.Products.Where(x => x.Code.ToUpper() == sCode.ToUpper()).Any())
                    {
                        //atMessageBox.Show(MessageKeys.MsgAlreadyAProductExistsWithCode + " " + sCode);
                        sWarnings += MessageKeys.MsgAlreadyAProductExistsWithCode + " " + sCode + Environment.NewLine;
                        return false;
                    }
                    string sgroupcode = drow["GpCode"].ToString();
                    ProductGroup group = db.ProductGroups.Where(x => x.Code == sgroupcode).SingleOrDefault();
                    if (group == null)
                    {
                        sWarnings += "Group not found for the Code " + " " + sCode + Environment.NewLine;
                        return false;
                    }
                    #region Product Main
                    Product product = new Product();
                    product.LocationID = GlobalFunctions.LoginLocationID;
                    product.LoginUserID = GlobalFunctions.LoginUserID;
                    product.Code = drow["Pcode"].ToString();
                    product.InterNationalBarcode = "";
                    product.Name = drow["Pname"].ToString();
                    product.Description = ToLatin(drow["PDesc"].ToString());
                    product.FK_ProductGroupID = group.id;
                    product.Status = 1;
                    db.Products.AddObject(product);
                    #endregion
                    #region DefaultRate
                    ProductRates prate = new ProductRates();
                    prate.FK_ProductID = product.id;
                    prate.LoginUserID = GlobalFunctions.LoginUserID;
                    prate.LocationID = GlobalFunctions.LoginLocationID;
                    prate.PurchaseRate = drow["PurRate"].ToString().ToDecimal();
                    prate.SalesRate = drow["SaleRate"].ToString().ToDecimal();
                    prate.MRPRate = drow["MRPRate"].ToString().ToDecimal();
                    prate.MinimumSalesRate = drow["minSalesRate"].ToString().ToDecimal();
                    prate.isDefault = true;
                    db.ProductRates.AddObject(prate);
                    #endregion
                    string sql = "";
                    #region Unit
                    sql = "SELECT pcode,UnitID,Unit,CF,Bcode FROM productunits where pcode='" + product.Code + "' order by UnitID asc ";
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    DataTable dtProductUnits = new DataTable();
                    dad.Fill(dtProductUnits);
                    sql = "SELECT pcode,Rateid,Rate FROM productrates where pcode='" + product.Code + "' order by Rateid asc ";
                    DataTable dtRates = new DataTable();
                    dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtRates);

                    int iUnitID = 0;
                    int iDefaultSaleUnit = 0, iDefaultPurchaseUnit = 0;
                    foreach (DataRow drowUnit in dtProductUnits.Rows)
                    {
                        ProductUnit currentUnit = new ProductUnit();
                        int isourceUnitid = drowUnit["UnitID"].ToString().ToInt32();
                        if (isourceUnitid == drow["SalesUnit"].ToString().ToInt32())
                        {
                            iDefaultSaleUnit = iUnitID;
                        }
                        if (isourceUnitid == drow["PurchaseUnit"].ToString().ToInt32())
                        {
                            iDefaultPurchaseUnit = iUnitID;
                        }

                        if (drowUnit["UnitID"].ToString().ToDecimal() == 0)//BaseUnit
                        {
                            currentUnit.FK_ProductID = product.id;
                            currentUnit.isBaseUnit = 1;
                            currentUnit.CF = 1;
                            currentUnit.RevCF = 1;
                            currentUnit.Name = drowUnit["Unit"].ToString();
                            currentUnit.ShortName = drowUnit["Unit"].ToString();
                            db.ProductUnits.AddObject(currentUnit);
                            ProductRates prateBaseUnit = new ProductRates();
                            prateBaseUnit.id = 0;
                            prateBaseUnit.FK_ProductID = product.id;
                            prateBaseUnit.FK_UnitID = currentUnit.id;
                            prateBaseUnit.LoginUserID = GlobalFunctions.LoginUserID;
                            prateBaseUnit.LocationID = GlobalFunctions.LoginLocationID;
                            prateBaseUnit.PurchaseRate = drow["PurRate"].ToString().ToDecimal();
                            prateBaseUnit.SalesRate = drow["SaleRate"].ToString().ToDecimal();
                            prateBaseUnit.MRPRate = drow["MRPRate"].ToString().ToDecimal();
                            prateBaseUnit.MinimumSalesRate = drow["minSalesRate"].ToString().ToDecimal();
                            prateBaseUnit.isDefault = true;
                            db.ProductRates.AddObject(prateBaseUnit);

                        }
                        else
                        {
                            ProductUnit pAddnlUnit = new ProductUnit();
                            pAddnlUnit.id = iUnitID;
                            pAddnlUnit.FK_ProductID = product.id;
                            pAddnlUnit.isBaseUnit = 0;
                            pAddnlUnit.CF = drowUnit["CF"].ToString().ToDecimal() == 0 ? 1 : drowUnit["CF"].ToString().ToDecimal();
                            pAddnlUnit.RevCF = 1 / pAddnlUnit.CF;
                            pAddnlUnit.Name = drowUnit["Unit"].ToString();
                            pAddnlUnit.ShortName = drowUnit["Unit"].ToString();
                            db.ProductUnits.AddObject(pAddnlUnit);
                            ProductRates prateAddnlUnit = new ProductRates();
                            prateAddnlUnit.FK_ProductID = product.id;
                            prateAddnlUnit.FK_UnitID = pAddnlUnit.id;
                            prateAddnlUnit.LoginUserID = GlobalFunctions.LoginUserID;
                            prateAddnlUnit.LocationID = GlobalFunctions.LoginLocationID;
                            prateAddnlUnit.PurchaseRate = drow["PurRate" + isourceUnitid].ToString().ToDecimal();
                            DataRow drowRate = dtRates.AsEnumerable().Where(x => x["pcode"].ToString() == product.Code && x["Rateid"].ToString().ToInt32() == isourceUnitid).SingleOrDefault();
                            if (drowRate != null)
                            {
                                prateAddnlUnit.SalesRate = drowRate["Rate"].ToString().ToDecimal();
                            }
                            prateAddnlUnit.UnitBarcode = drowUnit["Bcode"].ToString();
                            prateAddnlUnit.isDefault = true;
                            db.ProductRates.AddObject(prateAddnlUnit);
                        }
                        isUnitExist = true;
                        iUnitID--;

                    }
                    #endregion
                    #region Product VRL
                    ProductVRL _productVRL = new ProductVRL();
                    _productVRL.FK_ProductID = product.id;
                    _productVRL.LoginUserID = GlobalFunctions.LoginUserID;
                    _productVRL.LocationID = GlobalFunctions.LoginLocationID;
                    _productVRL.MinLimit = drow["MinLmt"].ToString().ToInt32();
                    _productVRL.MaxLimit = drow["MaxLmt"].ToString().ToInt32();
                    _productVRL.ReorderLimit = drow["ReOrderLmt"].ToString().ToInt32();
                    _productVRL.IsNonStock = 0;
                    _productVRL.IsWeighingScaleProduct = 0;
                    _productVRL.UserField1 = drow["UserField1"].ToString();
                    _productVRL.UserField2 = drow["UserField2"].ToString();
                    _productVRL.UserField3 = drow["UserField3"].ToString();
                    _productVRL.UserField4 = drow["UserField4"].ToString();
                    _productVRL.UserField5 = drow["UserField5"].ToString();
                    _productVRL.UserField6 = drow["UserField6"].ToString();
                    _productVRL.UserField7 = drow["UserField7"].ToString();
                    _productVRL.UserField8 = drow["UserField8"].ToString();
                    _productVRL.UserField9 = drow["UserField9"].ToString();
                    _productVRL.UserField10 = drow["UserField10"].ToString();
                    _productVRL.HSNCode = drow["PDesc10"].ToString();
                    if (isUnitExist)
                    {
                        _productVRL.FK_DefaultPurchaseUnit = iDefaultPurchaseUnit;
                        _productVRL.FK_DefaultSalesUnit = iDefaultSaleUnit;
                    }
                    db.ProductVRLs.AddObject(_productVRL);
                    #endregion
                    #region MultiRate
                    int irateid = 1;
                    foreach (DataRow drowRate in dtRates.Rows)
                    {
                        if (irateid < 6)
                        {
                            ProductRates prateMultiRate = new ProductRates();
                            prateMultiRate.FK_ProductID = product.id;
                            prateMultiRate.FK_RateID = irateid;
                            prateMultiRate.LoginUserID = GlobalFunctions.LoginUserID;
                            prateMultiRate.LocationID = GlobalFunctions.LoginLocationID;
                            if (!GlobalFunctions.blnUnitWiseRate)
                            {
                                prateMultiRate.PurchaseRate = drow["PurRate" + irateid].ToString().ToDecimal();
                                prateMultiRate.SalesRate = drowRate["Rate"].ToString().ToDecimal();
                            }
                            else
                            {
                                prateMultiRate.PurchaseRate = drow["PurRate"].ToString().ToDecimal();
                                prateMultiRate.SalesRate = drow["SaleRate"].ToString().ToDecimal();
                            }
                            prateMultiRate.isDefault = true;
                            db.ProductRates.AddObject(prateMultiRate);
                        }
                        irateid++;
                    }
                    #endregion
                    #region Product Slab
                    sql = "SELECT pcode,Excise,Discount,CST,GST,AST,VAT,Surcharge,AddnlTax,Purchase FROM productslab WHERE pcode='" + product.Code + "' and Purchase=-1";
                    DataTable dtProductSlabPurchase = new DataTable();
                    dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtProductSlabPurchase);
                    if (dtProductSlabPurchase.Rows.Count > 0)
                    {
                        if (dtProductSlabPurchase.Rows[0]["Excise"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["Excise"].ToString(), ENMVMTSlabType.ExciseDuty, ENMVMTTransactionType.Purchase);
                        }
                        if (dtProductSlabPurchase.Rows[0]["Discount"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["Discount"].ToString(), ENMVMTSlabType.Discount, ENMVMTTransactionType.Purchase);
                        }
                        if (dtProductSlabPurchase.Rows[0]["CST"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["CST"].ToString(), ENMVMTSlabType.TAX1, ENMVMTTransactionType.Purchase);
                        }
                        if (dtProductSlabPurchase.Rows[0]["GST"].ToString().ToInt32() != 0)
                        {
                            if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
                            {
                                AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["GST"].ToString(), ENMVMTSlabType.GST, ENMVMTTransactionType.Purchase);
                            }
                            else
                            {
                                AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["GST"].ToString(), ENMVMTSlabType.TAX2, ENMVMTTransactionType.Purchase);
                            }
                        }
                        if (dtProductSlabPurchase.Rows[0]["AST"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["AST"].ToString(), ENMVMTSlabType.TAX3, ENMVMTTransactionType.Purchase);
                        }
                        if (dtProductSlabPurchase.Rows[0]["VAT"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["VAT"].ToString(), ENMVMTSlabType.VAT, ENMVMTTransactionType.Purchase);
                        }
                        if (dtProductSlabPurchase.Rows[0]["AddnlTax"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabPurchase.Rows[0]["AddnlTax"].ToString(), ENMVMTSlabType.AdditionalTax, ENMVMTTransactionType.Purchase);
                        }
                    }
                    sql = "SELECT pcode,Excise,Discount,CST,GST,AST,VAT,Surcharge,AddnlTax,Purchase FROM productslab WHERE pcode='" + product.Code + "' and Purchase=0";
                    DataTable dtProductSlabSales = new DataTable();
                    dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtProductSlabSales);
                    if (dtProductSlabSales.Rows.Count > 0)
                    {
                        if (dtProductSlabSales.Rows[0]["Excise"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["Excise"].ToString(), ENMVMTSlabType.ExciseDuty, ENMVMTTransactionType.Sales);
                        }
                        if (dtProductSlabSales.Rows[0]["Discount"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["Discount"].ToString(), ENMVMTSlabType.Discount, ENMVMTTransactionType.Sales);
                        }
                        if (dtProductSlabSales.Rows[0]["CST"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["CST"].ToString(), ENMVMTSlabType.TAX1, ENMVMTTransactionType.Sales);
                        }
                        if (dtProductSlabSales.Rows[0]["GST"].ToString().ToInt32() != 0)
                        {
                            if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
                            {
                                AddSlab(db, product.id, dtProductSlabSales.Rows[0]["GST"].ToString(), ENMVMTSlabType.GST, ENMVMTTransactionType.Sales);
                            }
                            else
                            {
                                AddSlab(db, product.id, dtProductSlabSales.Rows[0]["GST"].ToString(), ENMVMTSlabType.TAX2, ENMVMTTransactionType.Sales);
                            }
                        }
                        if (dtProductSlabSales.Rows[0]["AST"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["AST"].ToString(), ENMVMTSlabType.TAX3, ENMVMTTransactionType.Sales);
                        }
                        if (dtProductSlabSales.Rows[0]["VAT"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["VAT"].ToString(), ENMVMTSlabType.VAT, ENMVMTTransactionType.Sales);
                        }
                        if (dtProductSlabSales.Rows[0]["AddnlTax"].ToString().ToInt32() != 0)
                        {
                            AddSlab(db, product.id, dtProductSlabSales.Rows[0]["AddnlTax"].ToString(), ENMVMTSlabType.AdditionalTax, ENMVMTTransactionType.Sales);
                        }
                    }
                    #endregion
                    db.SaveChanges();
                }
               
            }
            catch(Exception ex)
            {
                sError += ex.Message + " " + drow["Pcode"].ToString();
                
            }
            return true;
        }
        #endregion

        private void AddSlab(atACCContextEntities db,int iproductID,string sSCode, ENMVMTSlabType sSlabType, ENMVMTTransactionType _transType)
        {
            Slab _slab = db.Slabs.Where(x => x.Code == sSCode && x.FK_MasterValueSlabType == (int)sSlabType).FirstOrDefault();
            if (_slab != null)
            {
                int iSlabID = _slab.id;
                ProductSlab productslab = new ProductSlab();
                productslab.ContextID = 53;
                productslab.LocationID = GlobalFunctions.LoginLocationID;
                productslab.LoginUserID = GlobalFunctions.LoginUserID;
                productslab.FK_MasterValueTransactionType =(int) _transType;
                productslab.FK_MasterValueSlabTypeID =(int) sSlabType;
                productslab.FK_SlabID = iSlabID;
                productslab.FK_ProductID = iproductID;
                db.ProductSlabs.AddObject(productslab);
            }
        }
        private string GetSeqNoProduct()
        {
            return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Product, 0, 0, "");
        }
        private void btnList_Click(object sender, EventArgs e)
        {
            LoadDataBase();
        }
        private void DeleteAllSlabs()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllSlabs, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (Slab slab in db.Slabs.ToList())
                    {
                        db.Slabs.DeleteObject(slab);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllSlabsDeleted);
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAllAgents()
        {
            if (atMessageBox.Show("Are you sure to delete all agents", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (Agent agent in db.Agents.ToList())
                    {
                        AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == agent.FK_Account).SingleOrDefault();
                        if (accountLedger != null)
                        {
                            db.AccountLedgers.DeleteObject(accountLedger);
                        }
                        AgentDTL agentDTL = db.AgentDTLs.Where(x => x.FK_AgentID == agent.id).SingleOrDefault();
                        if (agentDTL != null)
                        {
                            db.AgentDTLs.DeleteObject(agentDTL);
                        }
                        db.Agents.DeleteObject(agent);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("All Agents Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAllPartys()
        {
            if (atMessageBox.Show("Are you sure to delete all Partys", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (Party party in db.Parties.ToList())
                    {
                        AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == party.FK_Account).SingleOrDefault();
                        if (accountLedger != null)
                        {
                            db.AccountLedgers.DeleteObject(accountLedger);
                        }
                        PartyDTL partyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).SingleOrDefault();
                        if (partyDTL != null)
                        {
                            db.PartyDTLs.DeleteObject(partyDTL);
                        }
                        db.Parties.DeleteObject(party);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("All Partys Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAllSuppliers()
        {
            if (atMessageBox.Show("Are you sure to delete all Suppliers", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (Supplier supplier in db.Suppliers.ToList())
                    {
                        AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == supplier.FK_Account).SingleOrDefault();
                        if (accountLedger != null)
                        {
                            db.AccountLedgers.DeleteObject(accountLedger);
                        }
                        SupplierDTL supplierDTL = db.SupplierDTLs.Where(x => x.FK_SupplierID == supplier.id).SingleOrDefault();
                        if (supplierDTL != null)
                        {
                            db.SupplierDTLs.DeleteObject(supplierDTL);
                        }
                        db.Suppliers.DeleteObject(supplier);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("All Suppliers Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAllBanks()
        {
            if (atMessageBox.Show("Are you sure to delete all banks", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (Bank bank in db.Banks.ToList())
                    {
                        AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == bank.FK_AccountID).SingleOrDefault();
                        if (accountLedger != null)
                        {
                            db.AccountLedgers.DeleteObject(accountLedger);
                        }
                        BankDTL bankDTL = db.BankDTLs.Where(x => x.FK_BankID == bank.id).SingleOrDefault();
                        if (bankDTL != null)
                        {
                            db.BankDTLs.DeleteObject(bankDTL);
                        }
                        db.Banks.DeleteObject(bank);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("All Banks Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAccountGroups()
        {
            if (atMessageBox.Show("Are you sure to delete imported account groups", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (AccountGroup group in db.AccountGroups.Where(x=> x.ContextID == (int)EnContextID.ADM_ImportView).ToList())
                    {
                        if (!IsExcludedAccountGroup(group.id))
                            db.AccountGroups.DeleteObject(group);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("Accounts Groups Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAccounts()
        {
            if (atMessageBox.Show("Are you sure to delete imported accounts", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (AccountLedger ledger in db.AccountLedgers.Where(x => x.ContextID == (int)EnContextID.ADM_ImportView).ToList())
                    {
                        if(!IsExcludedAccountGroup(ledger.FK_AccountGroupID))
                            db.AccountLedgers.DeleteObject(ledger);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show("Accounts Deleted");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;

        }
        private void DeleteAllProductGroups()
        {
          
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllProductGroups, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {

                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductGroup productGroup in db.ProductGroups.Where(x => x.id != 1).ToList())
                    {
                        db.ProductGroups.DeleteObject(productGroup);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductGroupsDeleted);
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllProducts()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToDeleteAllProducts, MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductRates prate in db.ProductRates)
                    {
                        db.ProductRates.DeleteObject(prate);
                    }
                    foreach (ProductVRL pvrl in db.ProductVRLs)
                    {
                        db.ProductVRLs.DeleteObject(pvrl);
                    }
                    foreach (ProductUnit pu in db.ProductUnits)
                    {
                        db.ProductUnits.DeleteObject(pu);
                    }
                    foreach (ProductSlab _slab in db.ProductSlabs)
                    {
                        db.ProductSlabs.DeleteObject(_slab);
                    }
                    foreach (Product p in db.Products)
                    {
                        db.Products.DeleteObject(p);
                    }
                    db.SaveChanges();
                }
                atMessageBox.Show(MessageKeys.MsgAllProductsDeleted);
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }
        private void DeleteAllBatchs()
        {
            if (atMessageBox.Show("Are you sure to delete all batchs", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    foreach (ProductBatch pbatch in db.ProductBatches.ToList())
                    {
                        ProductRates productRates = db.ProductRates.Where(x => 
                                                        x.FK_ProductID == pbatch.FK_ProductID
                                                        && x.FK_BatchID == pbatch.id 
                                                        && x.isDefault == true).SingleOrDefault();
                        if(productRates != null)
                        {
                            db.ProductRates.DeleteObject(productRates);
                        }
                        db.ProductBatches.DeleteObject(pbatch);
                    }                    
                    db.SaveChanges();
                }
                atMessageBox.Show("All Batchs deleted.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion

        #region Slab
        private void CreateSlabs()
        {
            string sql = @"SELECT slb.SType,slb.SCode,slb.SName,slb.Description,det2.StartDate,det2.EndDate,det2.Rate
            FROM slabs slb
            INNER JOIN
            (SELECT det.scode, MAX(det.StartDate) AS MaxStartDate, MAX(det.EndDate) AS MaxEndDate FROM slabdetail det
            GROUP BY det.scode
            ) AS det1 ON slb.scode = det1.scode
            INNER JOIN  slabdetail det2 ON det2.scode = slb.scode AND det2.StartDate = det1.MaxStartDate AND det2.EndDate = det1.MaxEndDate; ";
            dtSlabs = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtSlabs);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtSlabs.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtSlabs.Rows)
                    {
                        if (drow["SType"].ToString().Trim() != "U")
                        {
                            atACCContextEntities db = atContext.CreateContext();
                            Slab m_Slab = new Slab();
                            m_Slab.ContextID = (int)EnContextID.ADM_ImportView;
                            m_Slab.LocationID = GlobalFunctions.LoginLocationID;
                            m_Slab.LoginUserID = GlobalFunctions.LoginUserID;
                            m_Slab.Code = drow["SCode"].ToString();
                            m_Slab.Name = drow["SCode"].ToString() + "_" + drow["Description"].ToString();

                            switch (drow["SType"].ToString().Trim())
                            {
                                case "E":
                                    m_Slab.AddorLess = 1;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.ExciseDuty;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    break;
                                case "D":
                                    m_Slab.AddorLess = 0;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.Discount;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.Gross;
                                    break;
                                case "C":
                                    m_Slab.AddorLess = 1;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.TAX1;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    break;
                                case "S":
                                    m_Slab.AddorLess = 1;
                                    if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
                                    {
                                        m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.GST;
                                        m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    }
                                    else
                                    {
                                        m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.TAX2;
                                        m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    }
                                    break;
                                case "A":
                                    m_Slab.AddorLess = 1;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.TAX3;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    break;
                                case "Z":
                                    m_Slab.AddorLess = 1;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.AdditionalTax;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    break;
                                case "V":
                                    m_Slab.AddorLess = 1;
                                    m_Slab.FK_MasterValueSlabType = (int)ENMVMTSlabType.VAT;
                                    m_Slab.FK_MasterValueBase = (int)ENMVMTBase.TaxableAmount;
                                    break;

                            }
                            m_Slab.isRangeApplicable = 0;
                            m_Slab.RangeFrom = 0;
                            m_Slab.RangeTo = 0;
                            m_Slab.StartDate = GlobalFunctions.dtFinancialFromDate;
                            m_Slab.EndDate = GlobalFunctions.dtFinancialToDate;
                            m_Slab.FK_MasterValueValueType = (int)ENMVMTValueType.Percentage;
                            m_Slab.Value = drow["Rate"].ToString().ToDecimal();
                            m_Slab.isInclusive = 0;
                           
                            m_Slab.FK_AnotherSlab = null;
                            db.Slabs.AddObject(m_Slab);
                            db.SaveChanges();
                            Application.DoEvents();
                            dblPercentage = ((i + 1) / dcCount) * 100.00;
                            lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                            //lblPercentage.Refresh();
                            pbar.Value = (i + 1).ToInt32();
                            i++;
                        }
                    }
                    atMessageBox.Show(MessageKeys.MsgAllSlabsImportedSuccessfully);


                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.InnerException.Message);

                }
                finally
                {
                    conn.Close();
                }
              }
                
            
            
        }
        #endregion
        #region Agent
        private void CreateAgents()
        {
            string sql = @"Select Ledcode,LedName,Headcode,Address,City,Pincode,CPerson,PhoneNo,FaxNo,CellPhone,Email,GSTNo,CSTNo,Balance,Flag,VATNo,curr,crlimit,Address2,multirateid,SalesMan,Discper 
                            from accountledger Where headcode = 72";
            DataTable dtAgents = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtAgents);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtAgents.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtAgents.Rows)
                    {
                        atACCContextEntities db = atContext.CreateContext();
                        Agent m_Agent = new Agent();
                        AgentDTL m_AgentDTL = new AgentDTL();
                        AccountLedger Ledger;
                        ANIHelper objHelper = new ANIHelper();
                        int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                        string sCurrencyCode = drow["curr"].ToString2();
                        if (sCurrencyCode != "")
                        {

                            CurrencyHDR currencyHDR = db.CurrencyHDRs.Where(x => x.Code == sCurrencyCode).FirstOrDefault();
                            if (currencyHDR != null)
                            {
                                CurrencyID = currencyHDR.id;
                            }
                        }
                        Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, drow["Ledcode"].ToString2(), drow["LedName"].ToString2(), 40, CurrencyID, 1, drow["CPerson"].ToString2());


                        //** Main Details ** Table = TB_ADM_Agent//
                        m_Agent.ContextID = (int)EnContextID.ADM_ImportView;
                        m_Agent.LocationID = GlobalFunctions.LoginLocationID;
                        m_Agent.LoginUserID = GlobalFunctions.LoginUserID;
                        m_Agent.Code = drow["Ledcode"].ToString2();
                        m_Agent.Name = drow["LedName"].ToString2();
                        m_Agent.FK_Account = Ledger.id;
                        m_Agent.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                        m_Agent.ExRate = 1;
                        m_Agent.CommissionPercentage = drow["Discper"].ToString2().ToDecimal();
                        m_Agent.Status = 1;

                        //** Contact Details ** Table = TB_ADM_AgentDTL**//
                        m_AgentDTL.ContextID = (int)EnContextID.ADM_ImportView;
                        m_AgentDTL.LocationID = GlobalFunctions.LoginLocationID;
                        m_AgentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        m_AgentDTL.ContactPerson = drow["CPerson"].ToString2();
                        m_AgentDTL.Address1 = drow["Address"].ToString2();
                        m_AgentDTL.Address2 = drow["Address2"].ToString2();
                        m_AgentDTL.Address3 = "";
                        m_AgentDTL.City = drow["City"].ToString2();
                        m_AgentDTL.State = "";
                        m_AgentDTL.Country = "";
                        m_AgentDTL.PostalCode = drow["Pincode"].ToString2();
                        m_AgentDTL.TelephoneNumber = drow["PhoneNo"].ToString2();
                        m_AgentDTL.MobileNumber = drow["CellPhone"].ToString2();
                        m_AgentDTL.Email = drow["Email"].ToString2();
                        m_AgentDTL.AgentGroup = "";
                        m_AgentDTL.FK_AgentID = m_Agent.id;

                        db.Agents.AddObject(m_Agent);
                        db.AgentDTLs.AddObject(m_AgentDTL);

                        db.SaveChanges();

                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }
                    atMessageBox.Show("Agents imported successfully");


                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.InnerException.Message);

                }
                finally
                {
                    conn.Close();
                }
            }



        }
        #endregion
        #region Account
        private int CreateAccountGroup(string sGroupName, string sUnderGroupName)
        {
            try
            {
                if(pbar.Value + 1 <= pbar.Maximum)
                {
                    pbar.Value++;
                    lblPercentage.Text = ((double)pbar.Value / pbar.Maximum * 100).ToString("0") + "%";
                    lblPercentage.Refresh();
                    this.Refresh();
                }
                
                atACCContextEntities db = atContext.CreateContext();
                AccountGroup accountGroup = db.AccountGroups.Where(x => x.GroupName == sGroupName).SingleOrDefault();
                if (accountGroup != null)
                {
                    return accountGroup.id;
                }
                AccountGroup underGroup = db.AccountGroups.Where(x => x.GroupName == sUnderGroupName).SingleOrDefault();
                if (underGroup != null)
                {
                    AccountGroup m_AccountGroup = new AccountGroup();
                    m_AccountGroup.ContextID = (int)EnContextID.ADM_ImportView;
                    m_AccountGroup.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountGroup.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountGroup.Code = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AccountGroup, 0, 0, "");
                    m_AccountGroup.GroupName = sGroupName;
                    m_AccountGroup.GroupName2 = "";
                    m_AccountGroup.Under = underGroup.id;
                    m_AccountGroup.Status = 1;
                    db.AccountGroups.AddObject(m_AccountGroup);
                    db.SaveChanges();
                    return m_AccountGroup.id;
                }
                return 0;
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.InnerException.Message);
                return 0;
            }

        }
        private void CreateSubAccountGroups(string sGroupID)
        {
            string sql = @"SELECT h1.HeadCode,h1.HeadName,ifnull(h2.HeadName,'') AS UnderHead FROM accounthead h1 
                            LEFT JOIN accounthead h2 ON h1.UnderHead = h2.HeadCode WHERE h1.UnderHead = " + sGroupID;
            DataTable dtAccountGroups = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtAccountGroups);
                    foreach (DataRow drow in dtAccountGroups.Rows)
                    {
                        CreateAccountGroup(drow["HeadName"].ToString2(), drow["UnderHead"].ToString2());                        
                        CreateSubAccountGroups(drow["HeadCode"].ToString2());
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void CreateAccountGroups()
        {
            try
            {
                string sql = @"SELECT count(*) from accounthead ";
                DataTable dt = new DataTable();
                int iCount = 0;
                string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
                using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
                {
                    conn.Open();
                    try
                    {
                        MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                        dad.Fill(dt);
                        iCount = dt.Rows[0][0].ToInt32();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
                pbar.Maximum = iCount;
                pbar.Value = 0;
                CreateSubAccountGroups("0");
                atMessageBox.Show("Account Groups imported successfully");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.InnerException.Message);
            }
        }
        private void CreateAccounts()
        {
            try
            {
                string sql = @"SELECT Ledcode, LedName, ifnull(curr,'') as curr, CPerson, HeadName
                            FROM accountledger JOIN accounthead using(HeadCode) ";
                DataTable dtAccounts = new DataTable();
                string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
                using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
                {
                    conn.Open();
                    try
                    {
                        MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                        dad.Fill(dtAccounts);
                        ANIHelper objHelper = new ANIHelper();

                        double i = 0; double dblPercentage = 0;
                        double dcCount = dtAccounts.Rows.Count;
                        pbar.Minimum = 0;
                        pbar.Maximum = dcCount.ToInt32();

                        foreach (DataRow drow in dtAccounts.Rows)
                        {
                            bool IsValidLedger = drow["Ledcode"].ToString2() != "" && !IsLedgerExist(drow["Ledcode"].ToString2(), drow["LedName"].ToString2());
                            if (IsValidLedger)
                            {
                                AccountGroup accountGroup = GetAccountGroup(drow["HeadName"].ToString2());
                                if (accountGroup != null && !IsExcludedAccountGroup(accountGroup.id))
                                {
                                    atACCContextEntities db = atContext.CreateContext();
                                    int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                                    string sCurrencyCode = drow["curr"].ToString2();
                                    if (sCurrencyCode != "")
                                    {
                                        CurrencyHDR currencyHDR = db.CurrencyHDRs.Where(x => x.Code == sCurrencyCode).FirstOrDefault();
                                        if (currencyHDR != null)
                                        {
                                            CurrencyID = currencyHDR.id;
                                        }
                                    }
                                    objHelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, drow["Ledcode"].ToString2(), drow["LedName"].ToString2(), accountGroup.id, CurrencyID, 1, drow["CPerson"].ToString2());

                                    db.SaveChanges();
                                }
                            }

                            Application.DoEvents();
                            dblPercentage = ((i + 1) / dcCount) * 100.00;
                            lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                            //lblPercentage.Refresh();
                            pbar.Value = (i + 1).ToInt32();
                            i++;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }

                atMessageBox.Show("Accounts imported successfully");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.InnerException.Message);
            }
        }
                
        private bool IsLedgerExist(string sCode, string sName)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                return db.AccountLedgers.Any(x => x.LedgerCode == sCode || x.LedgerName == sName);
            }
        }
        private bool IsExcludedAccountGroup(int iGroupID)
        {
            switch (iGroupID)
            {
                case (int)ENAccountGroups.Debtors:
                case (int)ENAccountGroups.Creditors:
                case (int)ENAccountGroups.AgentCommision:
                case (int)ENAccountGroups.Banks:
                    return true;
                default:
                    return false;
            }
        }
        private AccountGroup GetAccountGroup(string sGroupName)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                return db.AccountGroups.Where(x=> x.GroupName == sGroupName).SingleOrDefault();
            }
        }
        #endregion
        #region Party
        private void CreatePartys()
        {
            try
            {
                CreateParty("9", (int)ENAccountGroups.Debtors);
                CreateSubPartys("9");
                atMessageBox.Show("Party imported successfully");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.InnerException.Message);
            }
        }
        private void CreateSubPartys(string sGroupID)
        {
            string sql = @"SELECT h1.HeadCode,h1.HeadName,h2.HeadName AS UnderHead FROM accounthead h1 
                            JOIN accounthead h2 ON h1.UnderHead = h2.HeadCode WHERE h1.UnderHead = " + sGroupID;
            DataTable dtPartyHeads = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtPartyHeads);
                    foreach (DataRow drow in dtPartyHeads.Rows)
                    {
                        int iGroupID = CreateAccountGroup(drow["HeadName"].ToString2(), drow["UnderHead"].ToString2());
                        CreateParty(drow["HeadCode"].ToString2(), (iGroupID == 0 ? (int)ENAccountGroups.Debtors : iGroupID));
                        CreateSubPartys(drow["HeadCode"].ToString2());
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        
        private void CreateParty(string sHeadcode, int HeadID)
        {
            string sql = @"Select Ledcode,LedName,Headcode,Address,City,Pincode,CPerson,PhoneNo,FaxNo,CellPhone,
                            Email,GSTNo,CSTNo,Balance,Flag,VATNo,ifnull(curr,'') as curr,ifnull(crlimit,0) as crlimit,
                            Address2,multirateid,SalesMan,Discper, ifnull(Duedayses,0) as Duedayses, ifnull(state,'') as state,
                            ifnull(GSTNo,'') as GSTNo, ifnull(VATNo,'') as VATNo,ifnull(statecode,'') as statecode
                            from accountledger Where headcode = " + sHeadcode;
            DataTable dtPartys = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtPartys);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtPartys.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtPartys.Rows)
                    {
                        atACCContextEntities db = atContext.CreateContext();
                        Party m_Party = new Party();
                        PartyDTL m_PartyDTL = new PartyDTL();
                        AccountLedger Ledger;
                        ANIHelper objHelper = new ANIHelper();
                        int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                        string sCurrencyCode = drow["curr"].ToString2();
                        if (sCurrencyCode != "")
                        {

                            CurrencyHDR currencyHDR = db.CurrencyHDRs.Where(x => x.Code == sCurrencyCode).FirstOrDefault();
                            if (currencyHDR != null)
                            {
                                CurrencyID = currencyHDR.id;
                            }
                        }
                        Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, drow["Ledcode"].ToString2(), drow["LedName"].ToString2(), HeadID, CurrencyID, 1, drow["CPerson"].ToString2());


                        //** Main Details ** Table = TB_ADM_Agent//
                        m_Party.ContextID = (int)EnContextID.ADM_ImportView;
                        m_Party.LocationID = GlobalFunctions.LoginLocationID;
                        m_Party.LoginUserID = GlobalFunctions.LoginUserID;
                        m_Party.Code = drow["Ledcode"].ToString2();
                        m_Party.Name = drow["LedName"].ToString2();
                        m_Party.FK_Account = Ledger.id;
                        m_Party.FK_CurrencyHDRID = CurrencyID;
                        m_Party.ExRate = Ledger.ExRate;
                        m_Party.Status = 1;
                        m_Party.FK_AccountGroupID = HeadID;

                        //** Contact Details ** Table = TB_ADM_AgentDTL**//
                        m_PartyDTL.ContextID = (int)EnContextID.ADM_ImportView;
                        m_PartyDTL.LocationID = GlobalFunctions.LoginLocationID;
                        m_PartyDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        m_PartyDTL.ContactPerson = drow["CPerson"].ToString2();
                        m_PartyDTL.Address1 = drow["Address"].ToString2();
                        m_PartyDTL.Address2 = drow["Address2"].ToString2();
                        m_PartyDTL.Address3 = "";
                        m_PartyDTL.City = drow["City"].ToString2();
                        m_PartyDTL.State = "";
                        m_PartyDTL.Country = "";
                        m_PartyDTL.PostalCode = drow["Pincode"].ToString2();
                        m_PartyDTL.TelephoneNumber = drow["PhoneNo"].ToString2();
                        m_PartyDTL.MobileNumber = drow["CellPhone"].ToString2();
                        m_PartyDTL.Email = drow["Email"].ToString2();
                        m_PartyDTL.DiscountPercentage = drow["Discper"].ToString2().ToDecimal();
                        m_PartyDTL.FK_PartyID = m_Party.id;
                        m_PartyDTL.ShippingPhoneNumber = "";
                        m_PartyDTL.OpeningBalance = 0;
                        m_PartyDTL.OBDate = DateTime.Now;
                        m_PartyDTL.CreditLimit = drow["crlimit"].ToString2().ToDecimal();
                        m_PartyDTL.DayLimit = 0;
                        m_PartyDTL.DueDays = drow["Duedayses"].ToInt32();
                        m_PartyDTL.MinimumBalance = 0;
                        m_PartyDTL.State = drow["state"].ToString2();
                        m_PartyDTL.Tax1No = drow["gstno"].ToString2();
                        m_PartyDTL.Tax2No = drow["vatno"].ToString2();
                        m_PartyDTL.Tax3No = "";
                        if (drow["statecode"].ToString2() != "")
                            m_PartyDTL.FK_StateCode = drow["statecode"].ToInt32();
                        db.Parties.AddObject(m_Party);
                        db.PartyDTLs.AddObject(m_PartyDTL);

                        db.SaveChanges();

                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }



                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }



        }
        #endregion
        #region Supplier
        private void CreateSuppliers()
        {
            try
            {
                CreateSupplier("24", (int)ENAccountGroups.Creditors);
                CreateSubSuppliers("24");
                atMessageBox.Show("Supplier imported successfully");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.InnerException.Message);
            }
        }
        private void CreateSubSuppliers(string sGroupID)
        {
            string sql = @"SELECT h1.HeadCode,h1.HeadName,h2.HeadName AS UnderHead FROM accounthead h1 
                            JOIN accounthead h2 ON h1.UnderHead = h2.HeadCode WHERE h1.UnderHead = " + sGroupID;
            DataTable dtSupplierHeads = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtSupplierHeads);
                    foreach (DataRow drow in dtSupplierHeads.Rows)
                    {
                        int iGroupID = CreateAccountGroup(drow["HeadName"].ToString2(), drow["UnderHead"].ToString2());
                        CreateSupplier(drow["HeadCode"].ToString2(), (iGroupID == 0 ? (int)ENAccountGroups.Creditors : iGroupID));
                        CreateSubSuppliers(drow["HeadCode"].ToString2());
                    }
                }
                catch (Exception ex)
                {
                    throw ex;

                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void CreateSupplier(string sHeadcode, int HeadID)
        {
            string sql = @"Select Ledcode,LedName,Headcode,Address,City,Pincode,CPerson,PhoneNo,FaxNo,CellPhone,
                            Email,GSTNo,CSTNo,Balance,Flag,VATNo,ifnull(curr,'') as curr,ifnull(crlimit,0) as crlimit,
                            Address2,multirateid,SalesMan,Discper, ifnull(Duedayses,0) as Duedayses, ifnull(state,'') as state,
                            ifnull(GSTNo,'') as GSTNo, ifnull(VATNo,'') as VATNo,ifnull(statecode,'') as statecode
                            from accountledger Where headcode = " + sHeadcode;
            DataTable dtSuppliers = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtSuppliers);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtSuppliers.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtSuppliers.Rows)
                    {
                        atACCContextEntities db = atContext.CreateContext();
                        Supplier m_Supplier = new Supplier();
                        SupplierDTL m_SupplierDTL = new SupplierDTL();
                        AccountLedger Ledger;
                        ANIHelper objHelper = new ANIHelper();
                        int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                        string sCurrencyCode = drow["curr"].ToString2();
                        if (sCurrencyCode != "")
                        {

                            CurrencyHDR currencyHDR = db.CurrencyHDRs.Where(x => x.Code == sCurrencyCode).FirstOrDefault();
                            if (currencyHDR != null)
                            {
                                CurrencyID = currencyHDR.id;
                            }
                        }
                        Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, drow["Ledcode"].ToString2(), drow["LedName"].ToString2(), HeadID, CurrencyID, 1, drow["CPerson"].ToString2());


                        //** Main Details ** Table = TB_ADM_Agent//
                        m_Supplier.ContextID = (int)EnContextID.ADM_ImportView;
                        m_Supplier.LocationID = GlobalFunctions.LoginLocationID;
                        m_Supplier.LoginUserID = GlobalFunctions.LoginUserID;
                        m_Supplier.Code = drow["Ledcode"].ToString2();
                        m_Supplier.Name = drow["LedName"].ToString2();
                        m_Supplier.FK_Account = Ledger.id;
                        m_Supplier.FK_CurrencyHDRID = CurrencyID;
                        m_Supplier.ExRate = Ledger.ExRate;
                        m_Supplier.Status = 1;
                        m_Supplier.FK_AccountGroupID = HeadID;

                        //** Contact Details ** Table = TB_ADM_AgentDTL**//
                        m_SupplierDTL.ContextID = (int)EnContextID.ADM_ImportView;
                        m_SupplierDTL.LocationID = GlobalFunctions.LoginLocationID;
                        m_SupplierDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        m_SupplierDTL.ContactPerson = drow["CPerson"].ToString2();
                        m_SupplierDTL.Address1 = drow["Address"].ToString2();
                        m_SupplierDTL.Address2 = drow["Address2"].ToString2();
                        m_SupplierDTL.Address3 = "";
                        m_SupplierDTL.City = drow["City"].ToString2();
                        m_SupplierDTL.State = "";
                        m_SupplierDTL.Country = "";
                        m_SupplierDTL.PostalCode = drow["Pincode"].ToString2();
                        m_SupplierDTL.TelephoneNumber = drow["PhoneNo"].ToString2();
                        m_SupplierDTL.MobileNumber = drow["CellPhone"].ToString2();
                        m_SupplierDTL.Email = drow["Email"].ToString2();
                        m_SupplierDTL.DiscountPercentage = drow["Discper"].ToString2().ToDecimal();
                        m_SupplierDTL.FK_SupplierID = m_Supplier.id;
                        m_SupplierDTL.OpeningBalance = 0;
                        m_SupplierDTL.OBDate = DateTime.Now;
                        m_SupplierDTL.CreditLimit = drow["crlimit"].ToString2().ToDecimal();
                        m_SupplierDTL.DayLimit = 0;
                        m_SupplierDTL.DueDays = drow["Duedayses"].ToInt32();
                        m_SupplierDTL.MinimumBalance = 0;
                        m_SupplierDTL.State = drow["state"].ToString2();
                        m_SupplierDTL.Tax1No = drow["gstno"].ToString2();
                        m_SupplierDTL.Tax2No = drow["vatno"].ToString2();
                        m_SupplierDTL.Tax3No = "";
                        if (drow["statecode"].ToString2() != "")
                            m_SupplierDTL.FK_StateCode = drow["statecode"].ToInt32();
                        db.Suppliers.AddObject(m_Supplier);
                        db.SupplierDTLs.AddObject(m_SupplierDTL);

                        db.SaveChanges();

                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }



                }
                catch (Exception ex)
                {
                    throw ex;

                }
                finally
                {
                    conn.Close();
                }
            }



        }
        #endregion
        #region Bank
        private void CreateBanks()
        {
            string sql = @"Select Ledcode,LedName,Headcode,Address,City,Pincode,CPerson,PhoneNo,FaxNo,CellPhone,Email,GSTNo,CSTNo,Balance,ifnull(Flag,0) as flag,VATNo,curr,crlimit,Address2,multirateid,SalesMan,Discper 
                            from accountledger Where headcode = 10";
            DataTable dtBankss = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtBankss);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtBankss.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtBankss.Rows)
                    {
                        atACCContextEntities db = atContext.CreateContext();
                        Bank m_Bank = new Bank();
                        BankDTL m_BanktDTL = new BankDTL();
                        AccountLedger Ledger;
                        ANIHelper objHelper = new ANIHelper();
                        int CurrencyID = GlobalFunctions.CompanyCurrencyID;
                        Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ADM_ImportView, drow["Ledcode"].ToString2(), drow["LedName"].ToString2(), (int) ENAccountGroups.Banks, CurrencyID, 1, drow["CPerson"].ToString2());


                        //** Main Details ** Table = TB_ADM_Agent//
                        m_Bank.ContextID = (int)EnContextID.ADM_ImportView;
                        m_Bank.LocationID = GlobalFunctions.LoginLocationID;
                        m_Bank.LoginUserID = GlobalFunctions.LoginUserID;
                        m_Bank.Code = drow["Ledcode"].ToString2();
                        m_Bank.Name = drow["LedName"].ToString2();
                        m_Bank.FK_AccountID = Ledger.id;
                        m_Bank.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                        m_Bank.ExRate = 1;
                        m_Bank.Status = 1;
                        m_Bank.IsMerchantAccount = drow["flag"].ToInt32();

                        //** Contact Details ** Table = TB_ADM_AgentDTL**//
                        m_BanktDTL.ContextID = (int)EnContextID.ADM_ImportView;
                        m_BanktDTL.LocationID = GlobalFunctions.LoginLocationID;
                        m_BanktDTL.LoginUserID = GlobalFunctions.LoginUserID;                        
                        m_BanktDTL.Address1 = drow["Address"].ToString2();
                        m_BanktDTL.Address2 = drow["Address2"].ToString2();
                        m_BanktDTL.Address3 = "";
                        m_BanktDTL.City = drow["City"].ToString2();
                        m_BanktDTL.State = "";
                        m_BanktDTL.Country = "";
                        m_BanktDTL.PostalCode = drow["Pincode"].ToString2();
                        m_BanktDTL.TelephoneNumber = drow["PhoneNo"].ToString2();
                        m_BanktDTL.MobileNumber = drow["CellPhone"].ToString2();
                        m_BanktDTL.Email = drow["Email"].ToString2();
                        m_BanktDTL.FK_BankID = m_Bank.id;

                        db.Banks.AddObject(m_Bank);
                        db.BankDTLs.AddObject(m_BanktDTL);

                        db.SaveChanges();

                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }
                    atMessageBox.Show("Banks imported successfully");


                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.InnerException.Message);

                }
                finally
                {
                    conn.Close();
                }
            }



        }
        #endregion
        #region Batch
        private void CreateBatchs()
        {
            string sql = @"SELECT pcode, batchid,batchname,description,ifnull(manfdate,'') as manfdate, ifnull(expdate,'') as expdate,prate,srate,barcode,mrprate FROM productbatch";
            DataTable dtBanks = new DataTable();
            string _ConnectionString = "server=" + txtserver.Text + ";uid=" + "root" + ";pwd=" + "root" + ";database=" + cmbdatabase.Text;
            using (MySqlConnection conn = new MySqlConnection(_ConnectionString))
            {
                conn.Open();
                try
                {
                    MySqlDataAdapter dad = new MySqlDataAdapter(sql, conn);
                    dad.Fill(dtBanks);
                    double i = 0; double dblPercentage = 0;
                    double dcCount = dtBanks.Rows.Count;
                    pbar.Minimum = 0;
                    pbar.Maximum = dcCount.ToInt32();
                    foreach (DataRow drow in dtBanks.Rows)
                    {
                        atACCContextEntities db = atContext.CreateContext();
                        string sCode = drow["pcode"].ToString2();
                        Product product = db.Products.Where(x => x.Code == sCode).SingleOrDefault();
                        if (product != null)
                        {
                            ProductBatch m_ProductBatch = new ProductBatch();
                            ProductRates m_ProductRate = new ProductRates();
                            //** Main Details ** Table = TB_ADM_ProducBatch **//
                            m_ProductBatch.ContextID = (int)EnContextID.ADM_ImportView;
                            m_ProductBatch.LocationID = GlobalFunctions.LoginLocationID;
                            m_ProductBatch.LoginUserID = GlobalFunctions.LoginUserID;
                            m_ProductBatch.BatchCode = drow["batchid"].ToString2();
                            m_ProductBatch.BatchName = drow["batchname"].ToString2();
                            m_ProductBatch.FK_ProductID = product.id;
                            m_ProductBatch.Description = drow["description"].ToString2();
                            if (drow["manfdate"].ToString2() != "")
                                m_ProductBatch.ManufDate = Convert.ToDateTime(drow["manfdate"]);
                            else
                                m_ProductBatch.ManufDate = GlobalFunctions.dtFinancialFromDate;
                            if (drow["expdate"].ToString2() != "")
                                m_ProductBatch.ExpiryDate = Convert.ToDateTime(drow["expdate"]);
                            else
                                m_ProductBatch.ExpiryDate = GlobalFunctions.dtFinancialToDate;

                            //** Rate Details ** Table = TB_ADM_ProductRates **//
                            m_ProductRate.ContextID = (int)EnContextID.ADM_ImportView;
                            m_ProductRate.LocationID = GlobalFunctions.LoginLocationID;
                            m_ProductRate.LoginUserID = GlobalFunctions.LoginUserID;
                            m_ProductRate.FK_ProductID = m_ProductBatch.FK_ProductID;
                            m_ProductRate.FK_BatchID = m_ProductBatch.id;
                            m_ProductRate.PurchaseRate = drow["prate"].ToString2().ToDecimal();
                            m_ProductRate.SalesRate = drow["srate"].ToString2().ToDecimal();
                            m_ProductRate.MRPRate = drow["mrprate"].ToString2().ToDecimal();
                            m_ProductRate.MinimumSalesRate = 0;
                            m_ProductRate.BatchBarcode = drow["barcode"].ToString2();
                            m_ProductRate.isDefault = true;

                            db.ProductBatches.AddObject(m_ProductBatch);
                            db.ProductRates.AddObject(m_ProductRate);
                        }
                        else
                        {
                            sWarnings += "Product with code " + sCode + " not found." + Environment.NewLine;
                        }
                        db.SaveChanges();

                        Application.DoEvents();
                        dblPercentage = ((i + 1) / dcCount) * 100.00;
                        lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                        //lblPercentage.Refresh();
                        pbar.Value = (i + 1).ToInt32();
                        i++;
                    }

                    if (sWarnings != "")
                    {
                        if (sWarnings.Length > 500) sWarnings = sWarnings.Substring(0, 500) + "...";
                        atMessageBox.Show(sWarnings, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    atMessageBox.Show("Batches imported successfully");


                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.InnerException.Message);

                }
                finally
                {
                    conn.Close();
                }
            }



        }
        #endregion
        #region Form Events
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtserver.Text = "";
            cmbdatabase.DataSource = null;
            chkProductGroup.Checked = false;
            chkproduct.Checked = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            sError = "";
            sWarnings = "";
            if (chkSlab.Checked)
            {
                CreateSlabs();
            }
            if(chkProductGroup.Checked)
            {
                fnCreateProductGroups();
            }
            if(chkproduct.Checked)
            {                
                fnCreateProducts();
            }
            if (chkBatch.Checked)
            {
                CreateBatchs();
            }
            if (chkAgent.Checked)
            {
                CreateAgents();
            }
            if (chkParty.Checked)
            {                
                CreatePartys();
            }
            if (chkSupplier.Checked)
            {
                CreateSuppliers();
            }
            if (chkBank.Checked)
            {
                CreateBanks();
            }
            if (chkAccountGroup.Checked)
            {
                CreateAccountGroups();
            }
            if (chkAccounts.Checked)
            {
                CreateAccounts();
            }
        }
        private void btnDeleteAllProductGroup_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllProductGroups();
            }
            
        }
        private void btnDeleteAllProduct_Click(object sender, EventArgs e)
        {

            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllProducts();
            }
        }
        private void btnDeleteAllSlab_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllSlabs();
            }
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnDeleteAgents_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllAgents();
            }
        }
        private void btnDeleteAllParty_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllPartys();
            }
        }
        private void btnDeleteAllSupplier_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllSuppliers();
            }
        }
        private void btnDeleteAllBank_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllBanks();
            }
        }
        private void btnDeleteAccountGroup_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAccountGroups();
            }
        }
        private void btnDeleteAccounts_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAccounts();
            }
        }
        private void btnDeleteAllBatchs_Click(object sender, EventArgs e)
        {
            AdminVerificationView frm = new AdminVerificationView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DeleteAllBatchs();
            }
        }

        private void ImportFromOldView_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.Default.MysqlServer = txtserver.Text;
            Settings.Default.MysqlCompany = cmbdatabase.Text;
            Settings.Default.Save();
        }

        private void ImportFromOldView_Load(object sender, EventArgs e)
        {
            txtserver.Text = (Settings.Default.MysqlServer ?? "");
            cmbdatabase.Text = (Settings.Default.MysqlCompany ?? "");
        }
        #endregion

        private void btnDBCorrectorr_Click(object sender, EventArgs e)
        {
            UpdateProductRatesView view = new UpdateProductRatesView();
            view.ShowDialog();
        }
    }
}
