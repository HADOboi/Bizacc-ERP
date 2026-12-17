using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ERPWebService
{
    public class Result
    {
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status { get; set; }

        [Newtonsoft.Json.JsonProperty("Code")]
        public int Code { get; set; }

        [Newtonsoft.Json.JsonProperty("Data")]
        public object Data { get; set; }
    }
    public class ResultItem
    {
        [Newtonsoft.Json.JsonProperty("IntegrationID")]
        public List<int> IntegrationID { get; set; }

    }
}
