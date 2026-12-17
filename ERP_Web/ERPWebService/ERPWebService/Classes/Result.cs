using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPWebAPI.Classes
{
    public class Result
    {
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status { get; set; }

        //[Newtonsoft.Json.JsonProperty("Code")]
        //public int Code { get; set; }

        [Newtonsoft.Json.JsonProperty("Data")]
        public object Data { get; set; }
    }
}
