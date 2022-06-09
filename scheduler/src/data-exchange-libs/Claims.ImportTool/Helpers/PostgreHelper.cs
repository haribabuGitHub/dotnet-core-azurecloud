using Claims.Postgre;
using ImportTools.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;

namespace ImportTools.Helpers
{
    public class PostGreHelper<T>
    {
        public readonly DBManager database;

        //sbose34 added a parameter of Globals class object
        public PostGreHelper(Globals Globals)
        {
            DBManager GetDbInitialisation() => new DBManager(Globals.StagingConnectionString + "Database=" + Globals.StagingDatabaseName);
            database = GetDbInitialisation();
        }
       

        public List<T> GetRecords(string cmdtext, Dictionary<string,dynamic> DictParm)
        {
            List<T> objList = new List<T>();
                using (var JsData = database.GetExecuteReader(cmdtext, CommandType.Text, DictParm))
                {
                    while (JsData.Read())
                    {
                        var jsonObj = JsData["data"];
                        dynamic values = JsonConvert.DeserializeObject<T>(Convert.ToString(jsonObj));
                        objList.Add(values);
                    }
                }
            return objList;
        }

        public int SaveRecord(string cmdst, IDbDataParameter[] parameters)
        {
            var result = database.ExecuteNonQuery(cmdst, CommandType.Text, parameters);
            return result;
        }

        public bool UpdateOrDeleteJsonRecord(string cmdst, IDbDataParameter[] parameters)
        {

            var result = database.ExecuteNonQuery(cmdst, CommandType.Text, parameters);
            if (result > 0)
            {
                return true;
            }

            return false;
        }
    }
}
