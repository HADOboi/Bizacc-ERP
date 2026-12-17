using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbModel
{
    public static class DbContext
    {
        public static DbEntities NewContext(string connStr)
        {
            try
            {
                return new DbEntities("metadata=\"res://*/DbModel.csdl|res://*/DbModel.ssdl|res://*/DbModel.msl\";provider=System.Data.SqlClient;provider connection string=\"" + connStr.Replace("Server=", "Data Source=").Replace("database=", "Initial Catalog=") + "\"");
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }
        public static void DetachAllEntities(this DbEntities db)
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
