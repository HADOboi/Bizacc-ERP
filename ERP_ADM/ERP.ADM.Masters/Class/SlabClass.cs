using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ADM.Masters
{
  public class SlabClass
  {
      private int _id;

      public int Id
      {
          get { return _id; }
          set { _id = value; }
      }
      private string _Name;

      public string Name
      {
          get { return _Name; }
          set { _Name = value; }
      }
      private int _DispPosition;

      public int DispPosition
      {
          get { return _DispPosition; }
          set { _DispPosition = value; }
      }
      

    }
}
