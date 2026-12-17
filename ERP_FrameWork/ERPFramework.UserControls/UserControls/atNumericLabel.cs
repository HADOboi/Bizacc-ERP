using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.CommonExtensions;
using System.ComponentModel;
using System.Drawing;
namespace atACCFramework.UserControls
{
   public class atNumericLabel:atLabel
    {
      
       private decimal _value;
       public string Format { get; set; }
       #region Override Methods
       protected override void InitLayout()
       {
           base.InitLayout();
           this.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
           

       }
       #endregion
       public decimal Value
       {
           get
           {
               return _value;
           }
           set
           {
               _value = value;
               
                    this.Text = GlobalFunctions2.getFormattedValue(Format, _value);
            
           }

       }
     [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
       public override string Text
       {
        
           get
           {
               
                   return base.Text;
              
           }
     
       }
       
    }
}
