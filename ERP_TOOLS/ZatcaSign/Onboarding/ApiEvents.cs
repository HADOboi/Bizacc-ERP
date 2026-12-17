using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class ApiEvents
    {
        public event EventHandler Complete;
        public event EventHandler Error;
        protected virtual void OnComplete(EventArgs e)
        {
            EventHandler handler = Complete;
            handler?.Invoke(this, e);
        }
        protected virtual void OnError(EventArgs e)
        {
            EventHandler handler = Error;
            handler?.Invoke(this, e);
        }
        public void doComplete(string data,string Comment)
        {
            ApiEventArgs ee = new ApiEventArgs();
            ee.Data = data;
            ee.Comment = Comment;
            OnComplete(ee);
        }
        public void doError(string data, Exception ex)
        {
            ApiEventArgs ee = new ApiEventArgs();
            ee.Error = data;
            ee.Ex = ex;
            OnError(ee);
        }
    }
}
