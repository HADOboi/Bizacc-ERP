using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;

namespace atACC.CRM.ORM.Classes
{
    public static class atExtension
    {
        public static void DetachAllCRMEntities(this atACCContextEntities3 db)
        {

            foreach (ObjectStateEntry Entry in db.ObjectStateManager.GetObjectStateEntries(System.Data.EntityState.Added))
            {
                if (Entry.Entity != null)
                {
                    db.Detach(Entry.Entity);
                }
            }
            foreach (ObjectStateEntry Entry in db.ObjectStateManager.GetObjectStateEntries(System.Data.EntityState.Modified))
            {
                if (Entry.Entity != null)
                {
                    db.Detach(Entry.Entity);
                }
            }
        }
        public static void DetachAllEntities(this atACCContextEntities3 db)
        {

            db.DetachAllCRMEntities();
        }
    }
}
