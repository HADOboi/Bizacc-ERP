using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class DeliveryDetailsClass
    {
        public string sCustomerName { get; set; }
        public string sMobileNumber { get; set; }
        public string sLocation { get; set; }
        public string sAddress { get; set; }
        public int iDeliveryMan { get; set; }
        
        public string sRoad { get; set; }
        public string sBuilding { get; set; }
        public string sFlat { get; set; }
    }
    public class DriveThruDetailsClass
    {
        public string VehicleName { get; set; }
        public string VehicleNo { get; set; }
        public string MobileNo { get; set; }
    }
}
