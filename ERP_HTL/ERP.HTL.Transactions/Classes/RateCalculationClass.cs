using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.CommonExtensions;
using atACC.HTL.ORM;
namespace atACC.HTL.Transactions
{
    public  class RateCalculationClass
    {
        public static RoomTariffs GetTariffs(atACCHotelEntities dbh, int iRoomTypeId, int iRateTypeId, int iRateGroup1Id = 0, int iRateGroup2Id = 0)
        {
            #region Room Rent Calculation With Room Type
            if (iRateTypeId == 0 && iRateGroup1Id == 0 && iRateGroup2Id == 0) // Default
            {                
                RoomTypes e_RoomTypes = dbh.RoomTypes.Where(x => x.id == iRoomTypeId).SingleOrDefault();
                if (e_RoomTypes != null)
                {
                    RoomTariffs roomTariffs = new RoomTariffs()
                    {
                        BaseRate = e_RoomTypes.BaseRate.ToDecimal(),
                        AdditionalPersonRate = e_RoomTypes.AdditionalPersonRate.ToDecimal(),
                        ExtraBedRate = e_RoomTypes.ExtraBedRate.ToDecimal()
                    };
                    return roomTariffs;
                }
            }
            #endregion
            #region Room Rent Calculation With Room Tariffs
            else
            {
                return dbh.RoomTariffs.Where(x => x.FK_RateTypeID == iRateTypeId 
                                                && x.FK_RoomTypeID == iRoomTypeId
                                                && (x.FK_RateTypeGroup1 ?? 0) == iRateGroup1Id
                                                && (x.FK_RateTypeGroup2 ?? 0) == iRateGroup2Id).SingleOrDefault();                
            }
            #endregion
            return null;
        }
        public static decimal GetInclRate(atACCHotelEntities dbh, int iRoomTypeId)
        {
            var vatSlab = (from rts in dbh.RoomTypeSlabs
                           join s in dbh.Slabs on rts.FK_SlabID equals s.id
                           where rts.FK_RoomTypeID == iRoomTypeId
                            && rts.FK_SlabTypeID == 13
                            && s.isInclusive == 1
                           select s).FirstOrDefault();
            if (vatSlab != null) return vatSlab.Value.ToDecimal();
            return 0;
        }
        public static decimal GetExtraServInclRate(atACCHotelEntities dbh, int iExtraServId)
        {
            var vatSlab = (from es in dbh.ExtraServices
                           join ess in dbh.ExtraServiceSlabs on es.id equals ess.FK_ExtraServiceID
                           join s in dbh.Slabs on ess.FK_SlabID equals s.id
                           where es.id == iExtraServId
                            && ess.FK_SlabTypeID == 13
                            && s.isInclusive == 1
                           select s).FirstOrDefault();
            if (vatSlab != null) return vatSlab.Value.ToDecimal();
            return 0;
        }
    }
}
