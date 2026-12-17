using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using System.Data.SqlClient;
using atACC.Common;
using atACCFramework.Common;
using atACC.CommonMessages;
using atACC.UI.UIClasses;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using System.IO;
using System.Reflection;
using atACCORM;
using System.Globalization;
using atACC.CommonExtensions;

namespace atACC.UI
{
    public partial class frmNewCompany : FormBase
    {
        #region private Variables
        string sDatabaseName, sDataBasePath;
        Restore dbRestore;
        Server DbServer;
        bool _onLoad = true;
        #endregion

        #region Constructor
        public frmNewCompany()
        {
            InitializeComponent();
            populateAllDatabases();
            PopulateCountry();
            PopulateCurrency();
            cmbcurrency.Enabled = false;
            txtFractionalUnit.Enabled = false;
            _onLoad = false;
            SetSystemCountry();
        }

        private void SetSystemCountry()
        {
            RegionInfo regionInfo = RegionInfo.CurrentRegion;
            DataTable dt = CmbCountry.DataSource as DataTable;
            DataRow dr = dt.AsEnumerable().ToList().Where(x => x["Name"].ToString().ToUpper().Contains(regionInfo.EnglishName.ToUpper())).FirstOrDefault();
            if (dr != null)
            {
                CmbCountry.SelectedValue = dr["id"].ToString2().ToInt32();
            }
        }
        #endregion
        #region Old Method
        private void MakeDbToSingleUserMode(string ServerName, string DatabaseName)
        {
            string connectionString1 = (@"Data Source=" + ServerName + ";Initial Catalog=master;Persist Security Info=True;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword);
            using (SqlConnection Con = new SqlConnection(connectionString1))
            {
                try
                {
                    Con.Open();

                    string sqlStmt2 = string.Format("ALTER DATABASE [" + DatabaseName + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    SqlCommand bu2 = new SqlCommand(sqlStmt2, Con);
                    bu2.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }
        private void CreateNewCompany(string filePath, string ServerName, string DatabaseName)
        {
            string connectionString1 = (@"Data Source=" + ServerName + ";Initial Catalog=master;Persist Security Info=True;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword);
            using (SqlConnection Con = new SqlConnection(connectionString1))
            {
                try
                {
                    Con.Open();

                    string sqlStmt2 = string.Format("ALTER DATABASE [" + DatabaseName + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    SqlCommand bu2 = new SqlCommand(sqlStmt2, Con);
                    bu2.ExecuteNonQuery();

                    string sqlStmt3 = "RESTORE DATABASE [" + DatabaseName + "] FROM  DISK = N'D:\\atACCMas.bak' WITH  FILE = 13,  MOVE N'atACCNetProject' TO N'" + filePath + @"\\" + DatabaseName + "Data.mdf',  MOVE N'atACCNetProject_log' TO N'" + filePath + @"\\" + DatabaseName + "Log.ldf',  NOUNLOAD,  REPLACE,  STATS = 5";
                    SqlCommand bu3 = new SqlCommand(sqlStmt3, Con);
                    bu3.ExecuteNonQuery();

                    string sqlStmt4 = string.Format("ALTER DATABASE [" + DatabaseName + "] SET MULTI_USER");
                    SqlCommand bu4 = new SqlCommand(sqlStmt4, Con);
                    bu4.ExecuteNonQuery();

                    Con.Close();

                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }

        }
        #endregion
        #region private methods
        private void PopulateCountry()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(Int32));
            dt.Columns.Add("Name");
            #region Add
            dt.Rows.Add(227, "Afghanistan");
            dt.Rows.Add(228, "Albania");
            dt.Rows.Add(229, "Algeria");
            dt.Rows.Add(230, "American Samoa");
            dt.Rows.Add(231, "Andorra");
            dt.Rows.Add(232, "Angola");
            dt.Rows.Add(233, "Anguilla");
            dt.Rows.Add(234, "Antigua and Barbuda");
            dt.Rows.Add(235, "Argentina");
            dt.Rows.Add(236, "Armenia");
            dt.Rows.Add(237, "Aruba");
            dt.Rows.Add(238, "Australia");
            dt.Rows.Add(239, "Austria");
            dt.Rows.Add(240, "Azerbaijan");
            dt.Rows.Add(241, "Bahamas");
            dt.Rows.Add(242, "Bahrain");
            dt.Rows.Add(243, "Bangladesh");
            dt.Rows.Add(244, "Barbados");
            dt.Rows.Add(245, "Belarus");
            dt.Rows.Add(246, "Belgium");
            dt.Rows.Add(247, "Belize");
            dt.Rows.Add(248, "Benin");
            dt.Rows.Add(249, "Bermuda");
            dt.Rows.Add(250, "Bhutan");
            dt.Rows.Add(251, "Bolivia");
            dt.Rows.Add(252, "Bosnia-Herzegovina");
            dt.Rows.Add(253, "Botswana");
            dt.Rows.Add(254, "Brazil");
            dt.Rows.Add(255, "British Indian Ocean Territory");
            dt.Rows.Add(256, "British Virgin Islands");
            dt.Rows.Add(257, "Brunei");
            dt.Rows.Add(258, "Bulgaria");
            dt.Rows.Add(259, "Burkina Faso");
            dt.Rows.Add(260, "Burundi");
            dt.Rows.Add(29, "CÃ´te d Ivoire");
            dt.Rows.Add(261, "Cambodia");
            dt.Rows.Add(262, "Cameroon");
            dt.Rows.Add(263, "Canada");
            dt.Rows.Add(264, "Canton and Enderbury Islands");
            dt.Rows.Add(265, "Cape Verde Island");
            dt.Rows.Add(266, "Cayman Islands");
            dt.Rows.Add(267, "Central African Republic");
            dt.Rows.Add(268, "Chad");
            dt.Rows.Add(269, "Chile");
            dt.Rows.Add(270, "China");
            dt.Rows.Add(271, "Christmas Island");
            dt.Rows.Add(272, "Cocos Islands");
            dt.Rows.Add(23, "Colombia");
            dt.Rows.Add(24, "Comoros");
            dt.Rows.Add(25, "Congo");
            dt.Rows.Add(26, "Congo, Dem. Rep");
            dt.Rows.Add(27, "Cook Islands");
            dt.Rows.Add(28, "Costa Rica");
            dt.Rows.Add(30, "Croatia");
            dt.Rows.Add(31, "Cuba");
            dt.Rows.Add(32, "Cyprus");
            dt.Rows.Add(33, "Cyprus (Northern)");
            dt.Rows.Add(34, "Czech Republic");
            dt.Rows.Add(35, "Denmark");
            dt.Rows.Add(36, "Djibouti");
            dt.Rows.Add(37, "Dominica");
            dt.Rows.Add(38, "Dominican Rep.");
            dt.Rows.Add(39, "Dronning Maud Land");
            dt.Rows.Add(40, "East Timor");
            dt.Rows.Add(41, "Ecuador");
            dt.Rows.Add(42, "Egypt");
            dt.Rows.Add(43, "El Salvador");
            dt.Rows.Add(44, "Equatorial Guinea");
            dt.Rows.Add(45, "Eritrea");
            dt.Rows.Add(46, "Estonia");
            dt.Rows.Add(47, "Ethiopia");
            dt.Rows.Add(48, "European Union");
            dt.Rows.Add(49, "Faeroe Islands");
            dt.Rows.Add(50, "Falkland Islands");
            dt.Rows.Add(51, "Fiji");
            dt.Rows.Add(52, "Finland");
            dt.Rows.Add(53, "France");
            dt.Rows.Add(54, "French Guiana");
            dt.Rows.Add(55, "French Polynesia");
            dt.Rows.Add(56, "Gabon");
            dt.Rows.Add(57, "Gambia");
            dt.Rows.Add(58, "Gaza");
            dt.Rows.Add(59, "Georgia");
            dt.Rows.Add(60, "Germany");
            dt.Rows.Add(61, "Ghana");
            dt.Rows.Add(62, "Gibraltar");
            dt.Rows.Add(63, "Great Britain");
            dt.Rows.Add(64, "Greece");
            dt.Rows.Add(65, "Greenland");
            dt.Rows.Add(66, "Grenada");
            dt.Rows.Add(67, "Guadeloupe");
            dt.Rows.Add(68, "Guam");
            dt.Rows.Add(69, "Guatemala");
            dt.Rows.Add(70, "Guernsey");
            dt.Rows.Add(71, "Guinea");
            dt.Rows.Add(72, "Guinea-Bissau");
            dt.Rows.Add(73, "Guyana");
            dt.Rows.Add(74, "Haiti");
            dt.Rows.Add(75, "Heard and McDonald Islands");
            dt.Rows.Add(76, "Honduras");
            dt.Rows.Add(77, "Hong Kong");
            dt.Rows.Add(78, "Hungary");
            dt.Rows.Add(79, "Iceland");
            dt.Rows.Add(80, "India");
            dt.Rows.Add(81, "Indonesia");
            dt.Rows.Add(82, "Iran");
            dt.Rows.Add(83, "Iraq");
            dt.Rows.Add(84, "Ireland");
            dt.Rows.Add(85, "Isle of Man");
            dt.Rows.Add(86, "Israel");
            dt.Rows.Add(87, "Italy");
            dt.Rows.Add(88, "Ivory Coast");
            dt.Rows.Add(89, "Jamaica");
            dt.Rows.Add(90, "Japan");
            dt.Rows.Add(91, "Jersey");
            dt.Rows.Add(92, "Johnston Island");
            dt.Rows.Add(93, "Jordan");
            dt.Rows.Add(94, "Kampuchea");
            dt.Rows.Add(95, "Kazakhstan");
            dt.Rows.Add(96, "Kenya");
            dt.Rows.Add(97, "Kiribati");
            dt.Rows.Add(98, "Korea, North");
            dt.Rows.Add(99, "Korea, South");
            dt.Rows.Add(100, "Kuwait");
            dt.Rows.Add(101, "Kyrgyzstan");
            dt.Rows.Add(102, "Laos");
            dt.Rows.Add(103, "Latvia");
            dt.Rows.Add(104, "Lebanon");
            dt.Rows.Add(105, "Lesotho");
            dt.Rows.Add(106, "Liberia");
            dt.Rows.Add(107, "Libya");
            dt.Rows.Add(108, "Liechtenstein");
            dt.Rows.Add(109, "Lithuania");
            dt.Rows.Add(110, "Luxembourg");
            dt.Rows.Add(111, "Macao");
            dt.Rows.Add(112, "Macedonia");
            dt.Rows.Add(113, "Madagascar");
            dt.Rows.Add(114, "Malawi");
            dt.Rows.Add(115, "Malaysia");
            dt.Rows.Add(116, "Maldives");
            dt.Rows.Add(117, "Mali");
            dt.Rows.Add(118, "Malta");
            dt.Rows.Add(119, "Martinique");
            dt.Rows.Add(120, "Mauritania");
            dt.Rows.Add(121, "Mauritius");
            dt.Rows.Add(122, "Mexico");
            dt.Rows.Add(123, "Micronesia");
            dt.Rows.Add(124, "Midway Islands");
            dt.Rows.Add(125, "Moldova");
            dt.Rows.Add(126, "Monaco");
            dt.Rows.Add(127, "Mongolia");
            dt.Rows.Add(128, "Montserrat");
            dt.Rows.Add(129, "Morocco");
            dt.Rows.Add(130, "Mozambique");
            dt.Rows.Add(131, "Myanmar");
            dt.Rows.Add(132, "Namibia");
            dt.Rows.Add(133, "Nauru");
            dt.Rows.Add(134, "Nepal");
            dt.Rows.Add(135, "Netherlands");
            dt.Rows.Add(136, "Netherlands Antilles");
            dt.Rows.Add(137, "New Caledonia");
            dt.Rows.Add(138, "New Zealand");
            dt.Rows.Add(139, "Nicaragua");
            dt.Rows.Add(140, "Niger");
            dt.Rows.Add(141, "Nigeria");
            dt.Rows.Add(142, "Niue");
            dt.Rows.Add(143, "Norfolk Island");
            dt.Rows.Add(144, "Norway");
            dt.Rows.Add(145, "Oman");
            dt.Rows.Add(146, "Pakistan");
            dt.Rows.Add(147, "Palau");
            dt.Rows.Add(148, "Panama");
            dt.Rows.Add(149, "Panama Canal Zone");
            dt.Rows.Add(150, "Papua New Guinea");
            dt.Rows.Add(151, "Paraguay");
            dt.Rows.Add(152, "Peru");
            dt.Rows.Add(153, "Peru");
            dt.Rows.Add(154, "Philippines");
            dt.Rows.Add(155, "Pitcairn Island");
            dt.Rows.Add(156, "Poland");
            dt.Rows.Add(157, "Portugal (-1998)");
            dt.Rows.Add(158, "Portugal (1999-)");
            dt.Rows.Add(159, "Puerto Rico");
            dt.Rows.Add(160, "Qatar");
            dt.Rows.Add(161, "Reunion");
            dt.Rows.Add(162, "Romania");
            dt.Rows.Add(163, "Russia (1998-)");
            dt.Rows.Add(164, "Rwanda");
            dt.Rows.Add(165, "Samoa (America)");
            dt.Rows.Add(166, "San Marino");
            dt.Rows.Add(167, "Sao Tome & Principe");
            dt.Rows.Add(168, "Saudi Arabia");
            dt.Rows.Add(169, "Senegal");
            dt.Rows.Add(170, "Serbia");
            dt.Rows.Add(171, "Seychelles");
            dt.Rows.Add(172, "Sierra Leone");
            dt.Rows.Add(173, "Singapore");
            dt.Rows.Add(174, "Slovakia");
            dt.Rows.Add(175, "Slovenia");
            dt.Rows.Add(176, "Solomon Island");
            dt.Rows.Add(177, "Somalia");
            dt.Rows.Add(178, "South Africa");
            dt.Rows.Add(179, "Spain");
            dt.Rows.Add(180, "Sri Lanka");
            dt.Rows.Add(181, "St. Helena");
            dt.Rows.Add(182, "St. Kitts and Nevis");
            dt.Rows.Add(183, "St. Lucia");
            dt.Rows.Add(184, "St. Vincent and the Grenadines");
            dt.Rows.Add(185, "Sudan");
            dt.Rows.Add(186, "Suriname");
            dt.Rows.Add(187, "Svalbard and Jan Mayen Islands");
            dt.Rows.Add(188, "Swaziland");
            dt.Rows.Add(189, "Sweden");
            dt.Rows.Add(190, "Switzerland");
            dt.Rows.Add(191, "Syria");
            dt.Rows.Add(192, "Tahiti");
            dt.Rows.Add(193, "Taiwan");
            dt.Rows.Add(194, "Tajikistan");
            dt.Rows.Add(195, "Tanzania");
            dt.Rows.Add(196, "Thailand");
            dt.Rows.Add(197, "Timor-Leste");
            dt.Rows.Add(198, "Togo");
            dt.Rows.Add(199, "Tokelau");
            dt.Rows.Add(200, "Tonga");
            dt.Rows.Add(201, "Trinidad and Tobago");
            dt.Rows.Add(202, "Tunisia");
            dt.Rows.Add(203, "Turkey");
            dt.Rows.Add(204, "Turkmenistan");
            dt.Rows.Add(205, "Turks and Caicos Islands");
            dt.Rows.Add(206, "Tuvalu");
            dt.Rows.Add(207, "Uganda");
            dt.Rows.Add(208, "Ukraine");
            dt.Rows.Add(209, "United Arab Emirates");
            dt.Rows.Add(210, "United Kingdom");
            dt.Rows.Add(211, "United States of America");
            dt.Rows.Add(212, "Uruguay");
            dt.Rows.Add(213, "Uzbekistan");
            dt.Rows.Add(214, "Vanuatu");
            dt.Rows.Add(215, "Vatican");
            dt.Rows.Add(216, "Venezuela");
            dt.Rows.Add(217, "Vietnam");
            dt.Rows.Add(218, "Virgin Islands");
            dt.Rows.Add(219, "Wake Island");
            dt.Rows.Add(220, "Wallis and Futuna Islands");
            dt.Rows.Add(221, "Western Sahara");
            dt.Rows.Add(222, "Western Samoa");
            dt.Rows.Add(223, "Yemen");
            dt.Rows.Add(224, "Yugoslavia");
            dt.Rows.Add(225, "Zambia");
            dt.Rows.Add(226, "Zimbabwe");
            #endregion
            CmbCountry.DataSource = dt;
            CmbCountry.DisplayMember = "Name";
            CmbCountry.ValueMember = "id";
            CmbCountry.SelectedIndex = -1;
        }
        private void PopulateCurrency()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(Int32));
            dt.Columns.Add("Name");
            dt.Columns.Add("CountryID");
            dt.Columns.Add("Change");
            #region Add
            dt.Rows.Add(62966, "Afghani", 227, "Puls");
            dt.Rows.Add(62850, "Ariayry", 113, "Francs");
            dt.Rows.Add(62935, "Baht", 196, "Stang");
            dt.Rows.Add(62885, "Balboa", 148, "Centesimos");
            dt.Rows.Add(62784, "Birr", 47, "Cents");
            dt.Rows.Add(62955, "Bolivar", 216, "Centimos");
            dt.Rows.Add(62990, "Boliviano", 251, "Centavos");
            dt.Rows.Add(62780, "Colon", 43, "Centavos");
            dt.Rows.Add(62765, "Colon", 28, "Centimos");
            dt.Rows.Add(62991, "Convertible Mark", 252, "Fennig");
            dt.Rows.Add(62794, "Dalasi", 57, "Butut");
            dt.Rows.Add(62849, "Denar", 112, "Deni");
            dt.Rows.Add(62844, "Dinar", 107, "Dirhams");
            dt.Rows.Add(62837, "Dinar", 100, "Fils");
            dt.Rows.Add(62820, "Dinar", 83, "Fils");
            dt.Rows.Add(62830, "Dinar", 93, "Fils");
            dt.Rows.Add(62981, "Dinar", 242, "Fils");
            dt.Rows.Add(62963, "Dinar", 224, "Paras");
            dt.Rows.Add(62968, "Dinar", 229, "Centimes");
            dt.Rows.Add(62941, "Dinar", 202, "Millimes");
            dt.Rows.Add(62909, "Dinar", 170, "Paras");
            dt.Rows.Add(62924, "Dinar", 185, "Piastres");
            dt.Rows.Add(62948, "Dirham", 209, "Fils");
            dt.Rows.Add(62866, "Dirham", 129, "Centimes");
            dt.Rows.Add(62906, "Dobra", 167, "Centimos");
            dt.Rows.Add(62904, "Dollar", 165, "Cents");
            dt.Rows.Add(62898, "Dollar", 159, "Cents");
            dt.Rows.Add(62894, "Dollar", 155, "Cents");
            dt.Rows.Add(62886, "Dollar", 149, "Cents");
            dt.Rows.Add(62884, "Dollar", 147, "Cents");
            dt.Rows.Add(62879, "Dollar", 142, "Cents");
            dt.Rows.Add(62880, "Dollar", 143, "Cents");
            dt.Rows.Add(62869, "Dollar", 132, "Cents");
            dt.Rows.Add(62870, "Dollar", 133, "Cents");
            dt.Rows.Add(62875, "Dollar", 138, "Cents");
            dt.Rows.Add(62865, "Dollar", 128, "Cents");
            dt.Rows.Add(62860, "Dollar", 123, "Cents");
            dt.Rows.Add(62861, "Dollar", 124, "Cents");
            dt.Rows.Add(62829, "Dollar", 92, "Cents");
            dt.Rows.Add(62834, "Dollar", 97, "Cents");
            dt.Rows.Add(62843, "Dollar", 106, "Cents");
            dt.Rows.Add(62826, "Dollar", 89, "Cents");
            dt.Rows.Add(62814, "Dollar", 77, "Cents");
            dt.Rows.Add(62803, "Dollar", 66, "Cents");
            dt.Rows.Add(62805, "Dollar", 68, "Cents");
            dt.Rows.Add(62810, "Dollar", 73, "Cents");
            dt.Rows.Add(62812, "Dollar", 75, "Cents");
            dt.Rows.Add(62788, "Dollar", 51, "Cents");
            dt.Rows.Add(62778, "Dollar", 41, "Cents");
            dt.Rows.Add(62764, "Dollar", 27, "Cents");
            dt.Rows.Add(62774, "Dollar", 37, "Cents");
            dt.Rows.Add(62957, "Dollar", 218, "Cents");
            dt.Rows.Add(62958, "Dollar", 219, "Cents");
            dt.Rows.Add(62944, "Dollar", 205, "Cents");
            dt.Rows.Add(62945, "Dollar", 206, "Cents");
            dt.Rows.Add(62950, "Dollar", 211, "Cents");
            dt.Rows.Add(62969, "Dollar", 230, "Cents");
            dt.Rows.Add(62972, "Dollar", 233, "Cents");
            dt.Rows.Add(62973, "Dollar", 234, "Cents");
            dt.Rows.Add(62977, "Dollar", 238, "Cents");
            dt.Rows.Add(62925, "Dollar", 186, "Cents");
            dt.Rows.Add(62912, "Dollar", 173, "Cents");
            dt.Rows.Add(62915, "Dollar", 176, "Cents");
            dt.Rows.Add(62940, "Dollar", 201, "Cents");
            dt.Rows.Add(62936, "Dollar", 197, "Cents");
            dt.Rows.Add(62938, "Dollar", 199, "Cents");
            dt.Rows.Add(62921, "Dollar", 182, "Cents");
            dt.Rows.Add(62922, "Dollar", 183, "Cents");
            dt.Rows.Add(62923, "Dollar", 184, "Cents");
            dt.Rows.Add(62965, "Dollar", 226, "Cents");
            dt.Rows.Add(62980, "Dollar", 241, "Cents");
            dt.Rows.Add(62983, "Dollar", 244, "Cents");
            dt.Rows.Add(62986, "Dollar", 247, "Cents");
            dt.Rows.Add(62988, "Dollar", 249, "Cents");
            dt.Rows.Add(62994, "Dollar", 255, "Cents");
            dt.Rows.Add(62995, "Dollar", 256, "Cents");
            dt.Rows.Add(63005, "Dollar", 266, "Cents");
            dt.Rows.Add(63002, "Dollar", 263, "Cents");
            dt.Rows.Add(63003, "Dollar", 264, "Cents");
            dt.Rows.Add(63010, "Dollar", 271, "Cents");
            dt.Rows.Add(63011, "Dollar", 272, "Cents");
            dt.Rows.Add(62956, "Dong", 217, "");
            dt.Rows.Add(62975, "Dram", 236, "Luma");
            dt.Rows.Add(63004, "Escudo", 265, "Centavos");
            dt.Rows.Add(62896, "Escudo", 157, "Centavos");
            dt.Rows.Add(62897, "Euro", 158, "Cents");
            dt.Rows.Add(62900, "Euro", 161, "Cents");
            dt.Rows.Add(62905, "Euro", 166, "Cents");
            dt.Rows.Add(62872, "Euro", 135, "Cents");
            dt.Rows.Add(62863, "Euro", 126, "Cents");
            dt.Rows.Add(62856, "Euro", 119, "Cents");
            dt.Rows.Add(62847, "Euro", 110, "Cents");
            dt.Rows.Add(62785, "Euro", 48, "Cents");
            dt.Rows.Add(62789, "Euro", 52, "Cents");
            dt.Rows.Add(62790, "Euro", 53, "Cents");
            dt.Rows.Add(62791, "Euro", 54, "Cents");
            dt.Rows.Add(62804, "Euro", 67, "Cents");
            dt.Rows.Add(62801, "Euro", 64, "Cents");
            dt.Rows.Add(62797, "Euro", 60, "Cents");
            dt.Rows.Add(62821, "Euro", 84, "Cents");
            dt.Rows.Add(62824, "Euro", 87, "Cents");
            dt.Rows.Add(62985, "Euro", 246, "Cents");
            dt.Rows.Add(62978, "Euro", 239, "Cents");
            dt.Rows.Add(62970, "Euro", 231, "Cents");
            dt.Rows.Add(62954, "Euro", 215, "Cents");
            dt.Rows.Add(62960, "Euro", 221, "Cents");
            dt.Rows.Add(62918, "Euro", 179, "Cents");
            dt.Rows.Add(62815, "Forint", 78, "");
            dt.Rows.Add(62809, "Franc", 72, "Centimes");
            dt.Rows.Add(62825, "Franc", 88, "Centimes");
            dt.Rows.Add(62792, "Franc", 55, "Centimes");
            dt.Rows.Add(62793, "Franc", 56, "Centimes");
            dt.Rows.Add(62781, "Franc", 44, "Centimos");
            dt.Rows.Add(62773, "Franc", 36, "Centimes");
            dt.Rows.Add(62761, "Franc", 24, "");
            dt.Rows.Add(62762, "Franc", 25, "Centimes");
            dt.Rows.Add(62763, "Franc", 26, "Centimes");
            dt.Rows.Add(62766, "Franc", 29, "Centimes");
            dt.Rows.Add(62854, "Franc", 117, "Centimes");
            dt.Rows.Add(62845, "Franc", 108, "Rappen/Centimes");
            dt.Rows.Add(62877, "Franc", 140, "Centimes");
            dt.Rows.Add(62874, "Franc", 137, "Centimes");
            dt.Rows.Add(62903, "Franc", 164, "Centimes");
            dt.Rows.Add(62908, "Franc", 169, "Centimes");
            dt.Rows.Add(62929, "Franc", 190, "Rappen");
            dt.Rows.Add(62931, "Franc", 192, "Centimes");
            dt.Rows.Add(62937, "Franc", 198, "Centimes");
            dt.Rows.Add(62959, "Franc", 220, "Centimes");
            dt.Rows.Add(62998, "Franc", 259, "Centimes");
            dt.Rows.Add(62999, "Franc", 260, "Centimes");
            dt.Rows.Add(63006, "Franc", 267, "Centimes");
            dt.Rows.Add(63007, "Franc", 268, "Centimes");
            dt.Rows.Add(63001, "Franc", 262, "Centimes");
            dt.Rows.Add(62987, "Franc", 248, "Centimes");
            dt.Rows.Add(62876, "Gold Cordoba", 139, "Centavos");
            dt.Rows.Add(62811, "Gourde", 74, "Centimes");
            dt.Rows.Add(62888, "Guarani", 151, "Centimos");
            dt.Rows.Add(62873, "Guilder", 136, "Cents");
            dt.Rows.Add(62976, "Guilder", 237, "Cents");
            dt.Rows.Add(62947, "Hryvnia", 208, "Kopiykas");
            dt.Rows.Add(62889, "Inti", 152, "Centimos");
            dt.Rows.Add(62890, "Inti", 153, "Centimos");
            dt.Rows.Add(62887, "Kina", 150, "Toeas");
            dt.Rows.Add(62771, "Koruna", 34, "Haleru");
            dt.Rows.Add(62913, "Koruna", 174, "Halierov");
            dt.Rows.Add(62816, "KrÃ³na", 79, "Aurar");
            dt.Rows.Add(62928, "Krona", 189, "Ã–ren");
            dt.Rows.Add(62926, "Krone", 187, "Ã˜re");
            dt.Rows.Add(62802, "Krone", 65, "Ã˜re");
            dt.Rows.Add(62772, "Krone", 35, "Ã˜re");
            dt.Rows.Add(62776, "Krone", 39, "Ã˜re");
            dt.Rows.Add(62786, "Krone", 49, "Ã˜re");
            dt.Rows.Add(62881, "Krone", 144, "Ã˜re");
            dt.Rows.Add(62783, "Kroon", 46, "Senti");
            dt.Rows.Add(62767, "Kuna", 30, "Lipas");
            dt.Rows.Add(62851, "Kwacha", 114, "Tambala");
            dt.Rows.Add(62964, "Kwacha", 225, "Ngwee");
            dt.Rows.Add(62868, "Kyat", 131, "Pyas");
            dt.Rows.Add(62796, "Lari", 59, "Tetri");
            dt.Rows.Add(62840, "Lat", 103, "Santims");
            dt.Rows.Add(62967, "Lek", 228, "Qindarka");
            dt.Rows.Add(62813, "Lempira", 76, "Centavos");
            dt.Rows.Add(62911, "Leone", 172, "Cents");
            dt.Rows.Add(62862, "Leu", 125, "");
            dt.Rows.Add(62901, "Leu", 162, "Bani");
            dt.Rows.Add(62927, "Lilangeni", 188, "Cents");
            dt.Rows.Add(62855, "Lira", 118, "Cents");
            dt.Rows.Add(62846, "Litas", 109, "Centu");
            dt.Rows.Add(62841, "Livre", 104, "Piastres");
            dt.Rows.Add(62842, "Loti", 105, "Lisente");
            dt.Rows.Add(62979, "Manat", 240, "Gopik");
            dt.Rows.Add(62943, "Manat", 204, "Tenga");
            dt.Rows.Add(62867, "Metical", 130, "Centavos");
            dt.Rows.Add(62878, "Naira", 141, "Kobo");
            dt.Rows.Add(62782, "Nakfa", 45, "Cents");
            dt.Rows.Add(62798, "New Cedi", 61, "Psewas");
            dt.Rows.Add(62932, "New Dollar", 193, "Cents");
            dt.Rows.Add(62839, "New Kip", 102, "At");
            dt.Rows.Add(62971, "New Kwanza", 232, "Lwei");
            dt.Rows.Add(62997, "New Lev", 258, "Stotinki");
            dt.Rows.Add(62942, "New Lira", 203, "New Kurus");
            dt.Rows.Add(62770, "New Lira", 33, "New Kurus");
            dt.Rows.Add(62831, "New Riel", 94, "Sen");
            dt.Rows.Add(63000, "New Riel", 261, "Sen");
            dt.Rows.Add(62823, "New Shekel", 86, "New Agorot");
            dt.Rows.Add(62795, "New Shekel", 58, "New Agorot");
            dt.Rows.Add(62891, "New Sol", 152, "Centimos");
            dt.Rows.Add(62892, "New Sol", 153, "Centimos");
            dt.Rows.Add(62989, "Ngultrum", 250, "Chetrum");
            dt.Rows.Add(62857, "Ouguiya", 120, "Khoums");
            dt.Rows.Add(62939, "PaAnga", 200, "Seniti");
            dt.Rows.Add(62848, "Pataca", 111, "Avos");
            dt.Rows.Add(62859, "Peso", 122, "Centavos");
            dt.Rows.Add(62893, "Peso", 154, "Centavos");
            dt.Rows.Add(62775, "Peso", 38, "Centavos");
            dt.Rows.Add(62768, "Peso", 31, "Centavos");
            dt.Rows.Add(62760, "Peso", 23, "Centavos");
            dt.Rows.Add(62974, "Peso", 235, "Centavos");
            dt.Rows.Add(63008, "Peso", 269, "Centavos");
            dt.Rows.Add(62951, "Peso Uruguayo", 212, "CentÃ©simos");
            dt.Rows.Add(62949, "Pound", 210, "Pence");
            dt.Rows.Add(62930, "Pound", 191, "Piasters");
            dt.Rows.Add(62920, "Pound", 181, "New Pence");
            dt.Rows.Add(62769, "Pound", 32, "Cents");
            dt.Rows.Add(62779, "Pound", 42, "Piasters");
            dt.Rows.Add(62787, "Pound", 50, "Pence");
            dt.Rows.Add(62828, "Pound", 91, "Pence");
            dt.Rows.Add(62822, "Pound", 85, "Pence");
            dt.Rows.Add(62799, "Pound", 62, "Pence");
            dt.Rows.Add(62800, "Pound", 63, "Pence");
            dt.Rows.Add(62807, "Pound", 70, "Pence");
            dt.Rows.Add(62992, "Pula", 253, "Thebe");
            dt.Rows.Add(62806, "Quetzal", 69, "Centavos");
            dt.Rows.Add(62917, "Rand", 178, "Cents");
            dt.Rows.Add(62993, "Real", 254, "Centavos");
            dt.Rows.Add(62962, "Rial", 223, "Fils");
            dt.Rows.Add(62819, "Rial", 82, "Rials");
            dt.Rows.Add(62882, "Rial", 145, "Baizas");
            dt.Rows.Add(62852, "Ringgit", 115, "Sen");
            dt.Rows.Add(62996, "Ringgit", 257, "Sen");
            dt.Rows.Add(62899, "Riyal", 160, "Dirhams");
            dt.Rows.Add(62907, "Riyal", 168, "Halala");
            dt.Rows.Add(62902, "Ruble", 163, "Kopecks");
            dt.Rows.Add(62984, "Ruble", 245, "");
            dt.Rows.Add(62853, "Rufiyaa", 116, "Lari");
            dt.Rows.Add(62858, "Rupee", 121, "Cents");
            dt.Rows.Add(62883, "Rupee", 146, "Paisa");
            dt.Rows.Add(62871, "Rupee", 134, "Paise");
            dt.Rows.Add(62817, "Rupee", 80, "Paise");
            dt.Rows.Add(62919, "Rupee", 180, "Cents");
            dt.Rows.Add(62910, "Rupee", 171, "Cents");
            dt.Rows.Add(62818, "Rupiah", 81, "Sen");
            dt.Rows.Add(62777, "Rupiah", 40, "Sen");
            dt.Rows.Add(62833, "Shilling", 96, "Cents");
            dt.Rows.Add(62916, "Shilling", 177, "Centesimi");
            dt.Rows.Add(62934, "Shilling", 195, "Cents");
            dt.Rows.Add(62946, "Shilling", 207, "Cents");
            dt.Rows.Add(62952, "Som", 213, "Tiyin");
            dt.Rows.Add(62838, "Som", 101, "Tyyn");
            dt.Rows.Add(62933, "Somoni", 194, "Dirams");
            dt.Rows.Add(62808, "Syli", 71, "Francs");
            dt.Rows.Add(62982, "Taka", 243, "Paisa");
            dt.Rows.Add(62961, "Tala", 222, "Sene");
            dt.Rows.Add(62832, "Tenge", 95, "Tiyn");
            dt.Rows.Add(62914, "Tolar", 175, "Stotinov");
            dt.Rows.Add(62864, "Tugrik", 127, "Mongos");
            dt.Rows.Add(62953, "Vatu", 214, "Centimes");
            dt.Rows.Add(62835, "Won", 98, "Chon");
            dt.Rows.Add(62836, "Won", 99, "Chon");
            dt.Rows.Add(62827, "Yen", 90, "Sen");
            dt.Rows.Add(63009, "Yuan Renminbi", 270, "Jiao");
            dt.Rows.Add(62895, "Zloty", 156, "Groszy");
            #endregion
            cmbcurrency.DataSource = dt;
            cmbcurrency.DisplayMember = "Name";
            cmbcurrency.ValueMember = "id";
            cmbcurrency.SelectedIndex = -1;
        }
        private void CreateDatabase(string filePath,string ServerName,string DatabaseName)
        {
            lblStatus.Invoke((MethodInvoker)delegate
            {
                lblStatus.Visible = true;
                lblStatus.Text = "Please wait, Creating Blank Database";
            });
            String str;
            using (SqlConnection myConn = new SqlConnection("Server=" + ServerName + ";Integrated security=SSPI;database=master;"))
            {
                str = "CREATE DATABASE [" + DatabaseName + "] ON PRIMARY " +
                   "(NAME = N'" + DatabaseName + "', " +
                   "FILENAME ='" + filePath + @"\\" + DatabaseName + "Data.mdf', " +
                   "SIZE = 5MB, FILEGROWTH = 10%) " +
                   "LOG ON (NAME =N'" + DatabaseName + "_Log', " +
                   "FILENAME = '" + filePath + @"\\" + DatabaseName + "Log.ldf', " +
                   "SIZE = 5MB" +
                   ", " +
                   "FILEGROWTH = 10%)";
                ExecuteSql(str, myConn);
            }
        }
        private void ExecuteSql(string str, SqlConnection myConn)
        {
            SqlCommand myCommand = new SqlCommand(str, myConn);
            try
            {
                myConn.Open();
                myCommand.CommandTimeout = 0;
                myCommand.ExecuteNonQuery();
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "Please wait, Creating Blank Database";
                });
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (myConn.State == ConnectionState.Open)
                {
                    myConn.Close();
                }
            }
        }
        public  void RestoreDatabase(string serverName, string databaseName)
        {
            DbServer = new Server(new ServerConnection(serverName));
            pbar.Value = 0;
            try
            {
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = "Restoring Mas Database.";
                });

                dbRestore = new Restore();
                string sPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                dbRestore.Devices.AddDevice(sPath + "\\atACCMas.bak", DeviceType.File);
                dbRestore.Database = databaseName;
                RelocateFile DataFile = new RelocateFile();
                string MDF = dbRestore.ReadFileList(DbServer).Rows[0][1].ToString();
                DataFile.LogicalFileName = dbRestore.ReadFileList(DbServer).Rows[0][0].ToString();
                DataFile.PhysicalFileName = DbServer.Databases[databaseName].FileGroups[0].Files[0].FileName;

                RelocateFile LogFile = new RelocateFile();
                string LDF = dbRestore.ReadFileList(DbServer).Rows[1][1].ToString();
                LogFile.LogicalFileName = dbRestore.ReadFileList(DbServer).Rows[1][0].ToString();
                LogFile.PhysicalFileName = DbServer.Databases[databaseName].LogFiles[0].FileName;


                dbRestore.RelocateFiles.Add(DataFile);
                dbRestore.RelocateFiles.Add(LogFile);
                dbRestore.Action = RestoreActionType.Database;
                
                dbRestore.NoRecovery = false;
                dbRestore.ReplaceDatabase = true;
                dbRestore.PercentComplete+=dbRestore_PercentComplete;
                dbRestore.Complete += dbRestore_Complete;
                dbRestore.SqlRestoreAsync(DbServer);
                
            }
            catch (SmoException ex)
            {
                throw new SmoException(ex.Message, ex.InnerException);
            }
            catch (IOException ex)
            {
                throw new IOException(ex.Message, ex.InnerException);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }
        #endregion
        #region Restore Events
        void dbRestore_Complete(object sender, ServerMessageEventArgs e)
        {
            if (e.Error != null)
            {
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = e.Error.Message;
                });
                GlobalFunctions.DatabaseName = sDatabaseName;
                GlobalFunctions.GenerateEntityConnection();
                UICommon.EncryptAllUserPasswords();
                MessageBox.Show("New Company Created...", MessageKeys.MsgApplicationName);
                this.DialogResult = DialogResult.OK;
            }
        }
        void dbRestore_PercentComplete(object sender, PercentCompleteEventArgs e)
        {
            pbar.Invoke((MethodInvoker)delegate
            {
                pbar.Value = e.Percent;
                pbar.Update();
            });
            lblPercentage.Invoke((MethodInvoker)delegate
            {
                lblPercentage.Text = e.Percent.ToString() + "%";
            });
        }
        #endregion
        #region private events
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(txtCompany.Text))
                {
                    errprvdr.SetError(txtCompany, "Company already exist choose different name!");
                    return;
                }
                if (txtCompany.Text.Trim() == "")
                {
                    errprvdr.SetError(txtCompany, "Company Must be Selected!");
                    return;
                }
                if(chktemplate.Checked)
                {
                    if(cmbdatabase.Text.Trim()=="")
                    {
                        MessageBox.Show("Template database must be selected!");
                        return;
                    }
                }
                pnlStatus.Visible = true;
                this.Cursor = Cursors.WaitCursor;
                sDatabaseName = txtCompany.Text.Substring(txtCompany.Text.LastIndexOf('\\')+1);
                sDataBasePath = txtCompany.Text.Substring(0, txtCompany.Text.LastIndexOf('\\'));
                CreateDatabase(sDataBasePath, GlobalFunctions.ServerName, sDatabaseName);
                ExecuteScript(GlobalFunctions.ServerName, sDatabaseName, "MasScript.sql");
                GlobalFunctions.DatabaseName = sDatabaseName;
                GlobalFunctions.sWindowsAuthenticationConnectionString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
                GlobalFunctions.sSqlAuthenticationConnectionString = @"Server=" + GlobalFunctions.ServerName + ";Integrated Security=False;User ID=" + GlobalFunctions.DbUserName + ";Password=" + GlobalFunctions.DbPassword + ";database=" + GlobalFunctions.DatabaseName + ";";
                this.Hide();
                try
                {
                    if (UICommon.isUpgradeRequired(true))
                    {
                        UICommon.UpgradeView(true);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Upgrade Failed...Check for Sql Authentication!");
                }
                if(chktemplate.Checked)
                {
                    CopyFromTemplateDb();
                }                
                GlobalFunctions.GenerateEntityConnection();
                UICommon.EncryptAllUserPasswords();
                //using (atACCContextEntities db = atContext.CreateContext())
                //{
                //    RegionInfo regionInfo = RegionInfo.CurrentRegion;

                //    List<MasterValue> countryList = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList &&
                //        x.Name.ToUpper().Contains(regionInfo.EnglishName.ToUpper())).ToList();
                //    if (countryList.Count > 0)
                //    {
                //        Company company = db.Companies.SingleOrDefault();
                //        company.FK_Country = countryList.First().id;
                //        company.FK_Currency = db.CurrencyHDRs.Where(x => x.FK_MasterValueCountryID == company.FK_Country).SingleOrDefault().id;
                //        db.ObjectStateManager.ChangeObjectState(company, EntityState.Modified);
                //        db.SaveChanges();
                //    }

                //}
                UpdateCompanyDetails();
                UICommon.IsNewCompany = true;
                lblStatus.Text = "Blank Database Created.";
                atMessageBox.Show("Company Created Successfully");
                
                this.Cursor = Cursors.Arrow;
                this.DialogResult = DialogResult.OK;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);                
                this.Cursor = Cursors.Arrow;
            }
            
        }
        #region Script Work for Template
        private static List<string> masTables;
        public static string DeleteMasScript = @"
            delete from TB_ADM_Slab
            delete from TB_ADM_ProductGroup
            delete from TB_ADM_Product
            delete from TB_ADM_ProductVRL
            delete from TB_ADM_ProductUnits
            delete from TB_ADM_ProductRates
            delete from TB_ADM_ProductSlab
            delete from TB_ADM_ProductBatch
            delete from TB_ADM_ProductSupplierMapping
            delete from TB_ADM_ProductOpeningStock
            delete from TB_ANI_AccountGroup
            delete from TB_ANI_AccountLedger
            delete from TB_ADM_Party
            delete from TB_ADM_PartyDTL
            delete from TB_ADM_Supplier
            delete from TB_ADM_SupplierDTL
            delete from TB_ADM_Employee
            delete from TB_ADM_EmployeeDTL
            delete from TB_ADM_FinanPeriod
            delete from TB_ADM_FinanPeriodDTL
            delete from TB_ADM_Project
            delete from TB_ADM_Bank
            delete from TB_ADM_BankDTL
            delete from TB_ADM_Agent
            delete from TB_ADM_AgentDTL
            delete from TB_ADM_Manufacturer
            delete from TB_ADM_LoginUser
            delete from TB_ADM_RoleAccessRights
            delete from TB_ADM_UserRole
            delete from TB_ANI_ANISetings
            delete from TB_ADM_Branch
            delete from TB_ADM_BranchDTL
            delete from TB_ADM_Denomination
            delete from TB_ADM_CurrencyHDR
            delete from TB_ADM_CurrencyDTL
            delete from TB_ADM_Distributer
            delete from TB_ADM_EditLock
            delete from TB_ADM_InvoiceDesignForm
            delete from TB_ADM_LoginSetting
            delete from TB_ADM_LoginSettingsMapping
            delete from TB_ADM_LoyaltyCard
            delete from TB_ADM_LoyaltyCustomer
            delete from TB_ADM_LoginSettingsMapping
            delete from TB_ADM_LoyaltyGeneralSetting
            delete from TB_ADM_LoyaltyPointSetting
            delete from TB_ADM_LoyaltyProgramHDR
            delete from TB_ADM_LoyaltyProgramDTL
            delete from TB_ADM_LoyaltyProductMapping
            delete from TB_ADM_MasterType
            delete from TB_ADM_MasterValue
            delete from TB_ADM_MenuAccessRights
            delete from TB_ADM_MultiRate
            delete from TB_ADM_OtherSetting
            delete from TB_ADM_PeriodRange
            delete from TB_ADM_PriceCode
            delete from TB_ADM_ProjectStatus
            delete from TB_ANI_ANIDecimalSettings
            delete from TB_ANI_ANIVariables
            delete from TB_ANI_DepoPrefix
            delete from TB_ANI_Service
            delete from TB_ANI_ServiceGroup
            delete from TB_ANI_ServiceSlab
            delete from TB_ANI_SlabAccountSetting
            delete from TB_ANI_DepoPrefix
            ";
        private static void initMasTables()
        {
            masTables = new List<string>();
            masTables.Add("TB_ADM_Slab");
            masTables.Add("TB_ADM_ProductGroup");
            masTables.Add("TB_ADM_Product");
            masTables.Add("TB_ADM_ProductVRL");
            masTables.Add("TB_ADM_ProductUnits");
            masTables.Add("TB_ADM_ProductRates");
            masTables.Add("TB_ADM_ProductSlab");
            masTables.Add("TB_ADM_ProductBatch");
            masTables.Add("TB_ADM_ProductSupplierMapping");
            masTables.Add("TB_ANI_AccountGroup");
            masTables.Add("TB_ANI_AccountLedger");
            masTables.Add("TB_ADM_Party");
            masTables.Add("TB_ADM_PartyDTL");
            masTables.Add("TB_ADM_Supplier");
            masTables.Add("TB_ADM_SupplierDTL");
            masTables.Add("TB_ADM_Employee");
            masTables.Add("TB_ADM_EmployeeDTL");
            masTables.Add("TB_ADM_FinanPeriod");
            masTables.Add("TB_ADM_FinanPeriodDTL");
            masTables.Add("TB_ADM_Project");
            masTables.Add("TB_ADM_Bank");
            masTables.Add("TB_ADM_BankDTL");
            masTables.Add("TB_ADM_Agent");
            masTables.Add("TB_ADM_AgentDTL");
            masTables.Add("TB_ADM_Manufacturer");
            masTables.Add("TB_ADM_LoginUser");
            masTables.Add("TB_ADM_RoleAccessRights");
            masTables.Add("TB_ADM_UserRole");
            masTables.Add("TB_ANI_ANISetings");

            masTables.Add("TB_ADM_Branch");
            masTables.Add("TB_ADM_BranchDTL");
            masTables.Add("TB_ADM_Denomination");
            masTables.Add("TB_ADM_CurrencyHDR");
            masTables.Add("TB_ADM_CurrencyDTL");
            masTables.Add("TB_ADM_Distributer");
            masTables.Add("TB_ADM_EditLock");
            masTables.Add("TB_ADM_InvoiceDesignForm");
            masTables.Add("TB_ADM_LoginSetting");
            masTables.Add("TB_ADM_LoginSettingsMapping");
            masTables.Add("TB_ADM_LoyaltyCard");
            masTables.Add("TB_ADM_LoyaltyCustomer");
            masTables.Add("TB_ADM_LoginSettingsMapping");
            masTables.Add("TB_ADM_LoyaltyGeneralSetting");
            masTables.Add("TB_ADM_LoyaltyPointSetting");
            masTables.Add("TB_ADM_LoyaltyProgramHDR");
            masTables.Add("TB_ADM_LoyaltyProgramDTL");
            masTables.Add("TB_ADM_LoyaltyProductMapping");
            masTables.Add("TB_ADM_MasterType");
            masTables.Add("TB_ADM_MasterValue");
            masTables.Add("TB_ADM_MenuAccessRights");
            masTables.Add("TB_ADM_MultiRate");
            masTables.Add("TB_ADM_OtherSetting");
            masTables.Add("TB_ADM_PeriodRange");
            masTables.Add("TB_ADM_PriceCode");
            masTables.Add("TB_ADM_ProjectStatus");
            masTables.Add("TB_ANI_ANIDecimalSettings");
            masTables.Add("TB_ANI_ANIVariables");
            masTables.Add("TB_ANI_DepoPrefix");
            masTables.Add("TB_ANI_Service");
            masTables.Add("TB_ANI_ServiceGroup");
            masTables.Add("TB_ANI_ServiceSlab");
            masTables.Add("TB_ANI_SlabAccountSetting");
            masTables.Add("TB_ANI_DepoPrefix");
        }

        public  void GenerateMasterScript()
        {
            try
            {
                initMasTables();
                string sPath = Application.StartupPath;
                if (!Directory.Exists(sPath))
                {
                    Directory.CreateDirectory(sPath);
                }
                string sFileID = Guid.NewGuid().ToString();
                string sFileName = sPath + "\\MasterFile.sql";
                if (File.Exists(sFileName))
                {
                    File.Delete(sFileName);
                }
                StringBuilder sb = new StringBuilder();
                string sconnString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + cmbdatabase.Text + ";";
                SqlConnection conn = new SqlConnection(sconnString);
                Server srv = new Server(new Microsoft.SqlServer.Management.Common.ServerConnection(conn));
                Database dbs = srv.Databases[cmbdatabase.Text];
                ScriptingOptions options = new ScriptingOptions();
                options.ScriptData = true;
                options.ScriptDrops = false;
                options.FileName = sFileName;
                options.EnforceScriptingOptions = true;
                options.ScriptSchema = false;
                options.IncludeHeaders = true;
                options.AppendToFile = true;
                options.Indexes = true;
                options.WithDependencies = false;
                int i = 1;
                int totalTabs = masTables.Count;
                pbar.Maximum = totalTabs;
                pbar.Value = 0;
                foreach (var tbl in masTables)
                {
                    dbs.Tables[tbl].EnumScript(options);
                    
                    pbar.Value = i;
                    lblStatus.Text = "Generating Master Script " + tbl;
                    Application.DoEvents();
                    i = i + 1;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
          
        }
        //private void ReadMasterScript()
        //{
        //    string sSqlScript = "";
        //    string sPath = Application.StartupPath + @"\MasterFile.sql";
        //    if(!File.Exists(sPath))
        //    {
        //        return;
        //    }
        //    sSqlScript = File.ReadAllText(sPath);
        //    string sconnString = "Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=" + GlobalFunctions.DatabaseName + ";";
        //    using (SqlConnection _conn = new SqlConnection(sconnString))
        //    {
        //        try
        //        {
        //            _conn.Open();
        //            SqlCommand cmd = new SqlCommand();
        //            cmd.Connection = _conn; cmd.CommandTimeout = 0;
        //            cmd.CommandText = " exec sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';";
        //            cmd.ExecuteNonQuery();
        //            Server server = new Server(new ServerConnection(_conn));
        //            server.ConnectionContext.ExecuteNonQuery(DeleteMasScript);
        //            server.ConnectionContext.ExecuteNonQuery(sSqlScript);
        //            cmd = new SqlCommand();
        //            cmd.Connection = _conn; cmd.CommandTimeout = 0;
        //            cmd.CommandText = " exec sp_MSforeachtable 'ALTER TABLE ? CHECK CONSTRAINT ALL';";
        //            cmd.ExecuteNonQuery();


        //            cmd = new SqlCommand();
        //            cmd.Connection = _conn; cmd.CommandTimeout = 0;
        //            cmd.CommandText = "delete from TB_ADM_ProductRates where isnull(isDefault,0)=0";
        //            cmd.ExecuteNonQuery();
        //        }
        //        catch (Exception ex)
        //        {

        //            throw ex;
        //        }
        //        finally
        //        {
        //            _conn.Close();
                    
        //        }
        //    }
        //}
        #endregion
        private void UpdateCompanyDetails()
        {
            using(SqlConnection con = new SqlConnection(GlobalFunctions.sSqlAuthenticationConnectionString))
            {
                SqlCommand cmd = new SqlCommand() { Connection = con };
                con.Open();

                string sCompanyName = txtCompany.Text.Substring(txtCompany.Text.LastIndexOf('\\')+1);
                cmd.CommandText = "Update tb_adm_company set CompanyName = N'" + sCompanyName
                    + "', NoofDecimals = " + txtnoofdecimal.Value 
                    + ", NoofDecimalinQty = " + txtNoofDecimalQty.Value;
                cmd.ExecuteNonQuery();

                cmd.CommandText = "Update TB_ANI_ANIDecimalSettings set NoofDecimals = " + txtnoofdecimal.Value;
                cmd.ExecuteNonQuery();

                int iCountryID = CmbCountry.SelectedValue.ToString2().ToInt32();
                if(iCountryID > 0)
                {
                    cmd.CommandText = "Update tb_adm_company set FK_Country = " + iCountryID ;
                    cmd.ExecuteNonQuery();
                }

                int iCurrencyID = cmbcurrency.SelectedValue.ToString2().ToInt32();
                if (iCurrencyID > 0)
                {
                    cmd.CommandText = "Update tb_adm_company set FK_Currency = " + iCurrencyID;
                    cmd.ExecuteNonQuery();
                }
                if(txtnoofdecimal.Value !=2)
                {
                    string sAmountFormat = "0.";
                    for (int i = 0; i < txtnoofdecimal.Value; i++)
                    {
                        sAmountFormat += "0";
                    }
                    sAmountFormat += ";(0.";
                    for (int i = 0; i < txtnoofdecimal.Value; i++)
                    {
                        sAmountFormat += "0";
                    }
                    sAmountFormat += ")";
                    sAmountFormat = "#," + sAmountFormat;
                    cmd.CommandText = "Update TB_ADM_FormatSetting set FromatForAmountInReport ='" + sAmountFormat + "'";
                    cmd.ExecuteNonQuery();
                }
                if (txtNoofDecimalQty.Value != 0)
                {
                    string sQtyFormat = "0.";
                    for (int i = 0; i < txtNoofDecimalQty.Value; i++)
                    {
                        sQtyFormat += "0";
                    }
                    sQtyFormat += ";(0.";
                    for (int i = 0; i < txtNoofDecimalQty.Value; i++)
                    {
                        sQtyFormat += "0";
                    }
                    sQtyFormat += ")";
                    sQtyFormat = "#," + sQtyFormat;
                    cmd.CommandText = "Update TB_ADM_FormatSetting set FromatForQtyReport ='" + sQtyFormat + "'";
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }
        private void CopyFromTemplateDb()
        {
            try
            {
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "Please wait, Copying template data...";
                });
                GenerateMasterScript();
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "Please wait, Restoring master data...";
                });
                ExecuteScriptMaster(GlobalFunctions.ServerName, GlobalFunctions.DatabaseName, "MasterFile.sql");
                
                lblStatus.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "Template Data Copied...";
                });
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void populateAllDatabases()
        {
            DataTable dtDatabases = new DataTable();
            string sql = @"SELECT [name] FROM master.dbo.sysdatabases WHERE dbid > 4 ";
            using (SqlConnection con = new SqlConnection(@"Server=" + GlobalFunctions.ServerName + ";Integrated security=SSPI;database=master;"))
            {
                con.Open();
                try
                {
                    SqlDataAdapter dad = new SqlDataAdapter(sql, con);
                    dad.Fill(dtDatabases);
                    cmbdatabase.DataSource = dtDatabases;
                    cmbdatabase.DisplayMember = "name";
                    cmbdatabase.ValueMember = "name";
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    ExceptionManager.Publish(ex);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private bool ExecuteScriptMaster(string ServerName, string DatabaseName, string sFileName)
        {
            if (File.Exists(Application.StartupPath + "\\" + sFileName))
            {
                pbar.Minimum = 0;
                string script = null;
                script = File.ReadAllText(Application.StartupPath + "\\" + sFileName);
                string[] ScriptSplitter = script.Split(new string[] { "GO" }, StringSplitOptions.None);
                using (SqlConnection con = new SqlConnection(@"Server=" + ServerName + ";Integrated security=SSPI;database=" + DatabaseName + ";"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = " exec sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand(); cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "DELETE FROM TB_ADM_FinanPeriod ";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand(); cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "DELETE FROM TB_ADM_FinanPeriodDTL ";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand(); cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "DELETE FROM TB_ANI_ANISetings ";
                    cmd.ExecuteNonQuery();



                    pbar.Maximum = ScriptSplitter.Length;

                    pbar.Value = 0;
                    int counter = 0;
                    double dblPercentage = 0, dblLength = 0;
                    dblLength = ScriptSplitter.Length;
                    foreach (string str in ScriptSplitter)
                    {
                        using (SqlCommand command = con.CreateCommand())
                        {
                            try
                            {
                                Application.DoEvents();
                                dblPercentage = (counter / dblLength) * 100.00;
                                lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                                lblPercentage.Refresh();
                                command.CommandText = str;
                                command.CommandTimeout = 0;
                                command.ExecuteNonQuery();
                            }
                            catch
                            {

                            }
                        }
                        pbar.Value = counter;
                        counter++;
                    }

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "delete from TB_ADM_ProductRates where isnull(isDefault,0)=0";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "update TB_ADM_Party set FK_VoucherHDRID = null";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "update TB_ADM_PartyDTL set OpeningBalance = 0";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "update TB_ADM_Supplier set FK_VoucherHDRID = null";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = "update TB_ADM_SupplierDTL set OpeningBalance = 0";
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand();
                    cmd.Connection = con; cmd.CommandTimeout = 0;
                    cmd.CommandText = " exec sp_MSforeachtable 'ALTER TABLE ? CHECK CONSTRAINT ALL';";
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                MessageBox.Show("Mas File Doesnot Exist Contat Your Administrator!");
            }
            return true;
        }
        private bool ExecuteScript(string ServerName, string DatabaseName,string sFileName)
        {
            if (File.Exists(Application.StartupPath + "\\" + sFileName))
            {
                pbar.Minimum = 0;
                string script = null;
                script = File.ReadAllText(Application.StartupPath + "\\" + sFileName);
                string[] ScriptSplitter = script.Split(new string[] { "GO" }, StringSplitOptions.None);
                using (SqlConnection con = new SqlConnection(@"Server=" + ServerName + ";Integrated security=SSPI;database=" + DatabaseName + ";"))
                {
                    con.Open();

                    pbar.Maximum = ScriptSplitter.Length;

                    pbar.Value = 0;
                    int counter = 0;
                    double dblPercentage = 0,dblLength=0;
                    dblLength = ScriptSplitter.Length;
                    foreach (string str in ScriptSplitter)
                    {
                        using (SqlCommand command = con.CreateCommand())
                        {
                            try
                            {
                                Application.DoEvents();
                                dblPercentage = (counter / dblLength) * 100.00;
                                lblPercentage.Text = Math.Round(dblPercentage, 0).ToString() + "%";
                                lblPercentage.Refresh();
                                command.CommandText = str;
                                command.CommandTimeout = 0;
                                command.ExecuteNonQuery();
                            }
                            catch
                            {

                            }
                        }
                        pbar.Value = counter;
                        counter++;
                    }
                }
            }
            else
            {
                MessageBox.Show("Mas File Does not Exist Contact Your Administrator!");
            }
            return true;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            //svFileDilog.Filter = "MDF File(*.MDF)|*.mdf";
            if (svFileDilog.ShowDialog() == DialogResult.OK)
            {
                txtCompany.Text = svFileDilog.FileName;
            }
        }
        #endregion

        

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void chktemplate_CheckedChanged(object sender, EventArgs e)
        {
            cmbdatabase.Enabled = chktemplate.Checked;
        }

        private void CmbCountry_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_onLoad) return;
            int icountryid = CmbCountry.SelectedValue.ToString().ToInt32();
            string sCountrName = CmbCountry.Text;
            DataTable dt = cmbcurrency.DataSource as DataTable;
            dt.DefaultView.RowFilter = "CountryID = " + icountryid;
            if(dt.DefaultView.Count>0)
            {
                cmbcurrency.SelectedValue = dt.DefaultView[0]["id"].ToString2().ToInt32();
                txtFractionalUnit.Text = dt.DefaultView[0]["Change"].ToString2();
                txtnoofdecimal.Text = sCountrName == "Oman" || sCountrName == "Bahrain"
                    ? "3" : "2";
            }
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
    }
}
