using Claims.Cache;
using Claims.Db;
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
            DbConnection objConn = null;
            objConn = DbFactory.GetDbConnection(ConnectionString);
            objConn.Open();

            //update edi_history
            try
            {
                
                if (parentObj != null && string.IsNullOrEmpty(parentObj["MaintenanceTypeCode"].ToString()))
                {
                    string mtcSql = string.Format(@"SELECT TOP 1 FILING_MTC FROM EDI_HISTORY WHERE CLAIM_NUMBER = '{0}' AND FILING_TYPE LIKE '%148%' ORDER BY EDI_ROW_ID DESC", parentObj["ClaimAdministratorClaimNumber"]);
                    using (DbReader objReader = objConn.ExecuteReader(mtcSql.ToString()))
                        if (objReader.Read())
                        {
                            while (objReader.Read())
                            {
                                parentObj["MaintenanceTypeCode"] = objReader.GetString("FILING_MTC");
                            }
                        }
                        else
                        {
                            objReader.Close();
                            string sql2 = string.Format(@"update CLAIM_SUPP set FROI_MTC = {0} where CLAIM_ID = {1}", _objCache.GetCodeId("00", "FROI_MTC"), parentObj["pid"]);
                            objConn.ExecuteScalar(sql2);
                            parentObj["MaintenanceTypeCode"] = "00";

                        }
                }
            }
            finally
            {
                objConn.Close();
            }
            
            
        }
    }
}
