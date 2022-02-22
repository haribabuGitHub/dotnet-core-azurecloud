using Claims.Db;
using System;

namespace Claims.DataModel
{
    /// <summary>
    /// Just holds a couple of helper routines for Script writers.  
    /// Much simpler now that our DataReader object can be exposed directly.
    /// </summary>
    public class ScriptEnvironment : DataRoot
    {
        //METHODS
        #region Constructor Logic
        internal ScriptEnvironment(Context context) : base(true, context)
        {
        }
        internal ScriptEnvironment(bool isLocked, Context context) : base(isLocked, context)
        {
        }
        #endregion
        //BSB Now that Recordsets are truly "object oriented" we can leave out all the other 
        //Data Access wrapper functions (Script can safely access them directly via the reader.).
        public DbReader ExecuteReader(string SQL)
        {
            return Context.DbConnLookup.ExecuteReader(SQL);
        }

        public string LookupUserID(int userId)//rkaur27 : Cloud Change
        {
            string userName = "";
            string sSQL = string.Format("SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE DSNID = {0} AND USER_ID = {1}", Context.RMDatabase.DataSourceId, userId);
            using (DbReader objReader = DbFactory.GetDbReader(Context.ConnectionStrings.RMXSecurity, sSQL))
            {
                if (objReader.Read())
                {
                    userName = objReader.GetString("LOGIN_NAME");
                }
            }

            return userName;
        }

        public Entity GetEntityParent(int entityId, int levelId)
        {
            Entity obj = Context.Factory.GetDataModelObject("Entity", false) as Entity;
            obj.MoveTo(entityId);

            if (obj.ParentEid == 0)
                return (Entity)null;

            while (obj.EntityTableId != levelId && obj.EntityId != 0)
                obj.MoveTo(obj.ParentEid);

            if (obj.EntityId != 0)
                return obj;
            else
                return (Entity)null;
        }
    }
}