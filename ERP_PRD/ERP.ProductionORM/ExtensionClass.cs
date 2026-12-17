using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;

namespace atACC.ProductionORM
{
    public static class ExtensionClass
    {
        public static void DetachAllEntities2(this atACCContextEntities2 db)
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
    }
}
