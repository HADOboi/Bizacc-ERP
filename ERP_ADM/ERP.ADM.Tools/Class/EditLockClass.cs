using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
namespace atACC.ADM.Tools
{
   public  class EditLockClass
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _TransactionName;

        public string TransactionName
        {
            get { return _TransactionName; }
            set { _TransactionName = value; }
        }
        private EditLock _editLock;

        public EditLock m_EditLock
        {
            get { return _editLock; }
            set { _editLock = value; }
        }

    }
}
