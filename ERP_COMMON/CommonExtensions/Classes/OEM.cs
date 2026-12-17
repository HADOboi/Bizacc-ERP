using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
namespace atACC.CommonExtensions
{
    public class OEM
    {
        public string ProductName { get; set; }
        public string CompanyName { get; set; }
        public string WebSite { get; set; }
        public string SupportUrl { get; set; }
        public string Title { get; set; }
        public byte[] MDIBasic { get; set; }
        public byte[] MDIDemo { get; set; }
        public byte[] MDIStandard { get; set; }
        public byte[] MDIPremium { get; set; }
        public byte[] IConData { get; set; }
        public byte[] Splash { get; set; }
        public byte[] AboutUs { get; set; }
        public byte[] Certificate1Data { get; set; }
        public byte[] Certificate2Data { get; set; }
        public string Certificate1Path { get; set; }
        public string Certificate2Path { get; set; }
        public byte[] POSLogo { get; set; }
        public byte[] RMSLogo { get; set; }
        public byte[] OEMLogo { get; set; }
        public byte[] HotelLogo { get; set; }
        public byte[] HotelIConData { get; set; }
        public byte[] HotelSplash { get; set; }
        public byte[] HotelAboutUs { get; set; }
        public byte[] HotelMDIDemo { get; set; }
        public byte[] HotelMDIPremium { get; set; }
    }
}
