using atACC.CommonExtensions;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.Objects;
using atACC.Common;

namespace ERPWebAPI
{
    public class Common
    {
        public static Employee LogInEmployee { get; set; }
        public static int GetLocationFromDepo(int iDepoID)
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.FillData(@" select b1.id, b1.[FK_BranchType] from [TB_ADM_Branch] b1 join [TB_ADM_Branch] b2 on b1.id = b2.FK_Under where b2.id = " + iDepoID);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["FK_BranchType"].ToInt32() != (int)ENMVBranchType.Depot)
                    return dt.Rows[0]["id"].ToInt32();
                else
                    return GetLocationFromDepo(dt.Rows[0]["id"].ToInt32());
            }
            else
            {
                return 3; //Main Branch
            }
        }
        public static int GetMaxFiscalPeriod()
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.ExecuteScalar(@" select max(id) as id from TB_ADM_FinanPeriod ").ToInt32();
        }

        public static string GetSeqNo(string svno, int iSalesType, int iDepoID, int iFiscalPeriodID, ENMVMTTransactionType transType)
        {
            try
            {
                return GlobalFunctions.getSequenceNo((int)transType, iSalesType, iDepoID, svno, iFiscalPeriodID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void LoadGlobalVariables(atACCContextEntities db, int  iUserID)
        {
            Company company = db.Companies.SingleOrDefault();
            LogInEmployee = (from e in db.Employees
                                 join lu in db.LoginUsers on e.id equals lu.FK_EmployeeID
                                 where lu.id == iUserID
                                 select e).SingleOrDefault();
            if (LogInEmployee == null)
            {
                throw new Exception("Salesman is not set for the user");
            }
            if (LogInEmployee.FK_DepotID == null)
            {
                throw new Exception("Depo is not set for the user");
            }
            ANIHelper aniHelper = new ANIHelper();
            GlobalFunctions.LoginUserID = iUserID;
            GlobalFunctions.LoginSessionID = aniHelper.GetSessionID(iUserID);
            GlobalFunctions.CurrentFiscalPeriodID = Common.GetMaxFiscalPeriod();
            GlobalFunctions.LoginLocationID = Common.GetLocationFromDepo(LogInEmployee.FK_DepotID ?? 0);
            GlobalFunctions.CompanyCurrencyID = company.FK_Currency ?? 0;
        }
        public static Slab GetGSTSlabFromProduct(int iProductID, ENMVMTTransactionType transType)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)transType
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public static Slab GetVATSlabFromProduct(int iProductID, ENMVMTTransactionType transType)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)transType
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public static Slab GetAdditionalTaxFromProduct(int iProductID, ENMVMTTransactionType transType)
        {
            Slab _slab;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                _slab = (from slab in db.Slabs
                         join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                         where (EntityFunctions.TruncateTime(DateTime.Now) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(DateTime.Now) <= EntityFunctions.TruncateTime(slab.EndDate))
                         && prdSlab.FK_ProductID == iProductID
                         && prdSlab.FK_MasterValueTransactionType == (int)transType
                         && prdSlab.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax
                         select slab).FirstOrDefault();
            }
            return _slab;
        }
        public static string GetUnitName(atACCContextEntities db, int iUnitID)
        {
            ProductUnit unit = db.ProductUnits.SingleOrDefault(x => x.id == iUnitID);
            return unit == null ? "Default" : unit.Name;
            
        }
    }
}