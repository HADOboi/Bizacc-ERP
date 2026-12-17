using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
namespace atACC.CommonExtensions
{
   public interface ISearchFormBase
   {
        int iContextID { get; set; }
        List<ControlProperti> ControlProperties { get; set; }
		
    }
}
