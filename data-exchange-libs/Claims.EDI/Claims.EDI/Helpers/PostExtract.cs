using Claims.Cache;
using Claims.Db;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Claims.EDI.Helpers
{
    public class PostExtract(string ConnectionString, LocalCache objCache)
    {
        private readonly LocalCache _objCache = objCache;
        private readonly string ConnectionString = ConnectionString;

        public void PostExtractOperations(Dictionary<string, dynamic> InputParams)
        {
            InputParams.TryGetValue("parentObj", out dynamic parentObj);

            //update edi_history
            if (parentObj["MaintenanceTypeCode"] == null)
            {
                string mtcSql = string.Format(@"SELECT TOP 1 FILING_MTC FROM EDI_HISTORY WHERE CLAIM_NUMBER = '{0}' AND FILING_TYPE LIKE '%148%' ORDER BY EDI_ROW_ID DESC", parentObj["ClaimAdministratorClaimNumber"]);
                using (DbReader objReader = DbFactory.ExecuteReader(ConnectionString, mtcSql.ToString()))
                    if (objReader.Read())
                    {
                        while (objReader.Read())
                        {
                            parentObj["MaintenanceTypeCode"] = objReader.GetString("FILING_MTC");
                        }
                    }
                    else
                    {
                        string sql2 = string.Format(@"update CLAIM_SUPP set FROI_MTC = {0} where CLAIM_ID = {1}", _objCache.GetCodeId("00", "FROI_MTC"), parentObj["pid"]);
                        DbFactory.ExecuteNonQuery(ConnectionString, sql2);
                        parentObj["MaintenanceTypeCode"] = "00";

                    }
            }
        }
    }
}
