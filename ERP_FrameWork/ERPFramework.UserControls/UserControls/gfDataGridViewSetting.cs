using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace atACCFramework.UserControls
{
    internal sealed class gfDataGridViewSetting : ApplicationSettingsBase
    {
        private static gfDataGridViewSetting _defaultInstace =
            (gfDataGridViewSetting)ApplicationSettingsBase
            .Synchronized(new gfDataGridViewSetting());
        //---------------------------------------------------------------------
        public static gfDataGridViewSetting Default
        {
            get { return _defaultInstace; }
        }
        //---------------------------------------------------------------------
        // Because there can be more than one DGV in the user-application
        // a dictionary is used to save the settings for this DGV.
        // As key the name of the control is used.
        [UserScopedSetting]
        [SettingsSerializeAs(SettingsSerializeAs.Binary)]
        [DefaultSettingValue("")]
        public Dictionary<string, List<ColumnOrderItem>> ColumnOrder
        {
            get
            {
                return this["ColumnOrder"] as Dictionary<string,
                         List<ColumnOrderItem>>;
            }
            set { this["ColumnOrder"] = value; }
        }
    }
}
