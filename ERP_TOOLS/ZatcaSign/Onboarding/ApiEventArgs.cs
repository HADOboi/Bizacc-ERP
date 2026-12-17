using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class ApiEventArgs : EventArgs
    {
        public string Data { get; set; }
        public string Error { get; set; }

        public Exception Ex { get; set; }
        public string Comment {  get; set; }
    }
}
