using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public enum ItemOrderStatus
    {
        NewOrder=0,
        PrintedToKitchen=1,
        Cancelled=2
    }
    public enum ENLoginUser
    {
        PowerUser=2,
        Administrator =3
    }
   
    public enum ENRateSelectionFocus
    {
        Qty=0,
        FreeQty=1,
        Rate=2,
        Discount=3
    }
    public enum ENAdditionalChargeType
    {
        ServiceCharge=0,
        PackingCharge=1,
        DeliveryCharge=2
    }
}
