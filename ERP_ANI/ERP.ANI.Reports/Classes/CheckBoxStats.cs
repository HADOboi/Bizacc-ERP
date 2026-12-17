using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Reports
{
    [Serializable]
    public sealed class CheckBoxStat
    {
        public int ContextID { get; set; }
        public string CheckBoxName { get; set; }
        public bool Checked { get; set; }

        public List<CheckBoxStat> CheckBoxStats { get; set; }
    }
}
