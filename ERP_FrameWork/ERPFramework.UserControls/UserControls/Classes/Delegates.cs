using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework.UserControls
{
    public delegate void POSItemClickEventHandler(object source, POSItemClickEventArgs e);
    public delegate void POSItemRemoveEventHandler(object source, POSRemoveItemEventArgs e);
    public delegate void POSListClickEventHandler(object source, POSItemClickEventArgs e);
    public delegate void POSListRemoveEventHandler(object source, POSRemoveItemEventArgs e);
    public delegate bool AtUpDownEventHandler(object source);
    public delegate void QtyClickEventHandler(object source);
    public delegate void RateClickEventHandler(object source);
    public delegate void NumberClickEventHandler(object source);

}
