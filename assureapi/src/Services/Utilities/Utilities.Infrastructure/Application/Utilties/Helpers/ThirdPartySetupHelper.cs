using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Infrastructure.Application.Utilties.Helpers
{
    internal class ThirdPartySetupHelper
    {
        private readonly string connString = string.Empty;
        private readonly int clientId = 0;
        private readonly string userName = string.Empty;

        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ThirdPartySetupHelper"/> class.
        /// </summary>
        /// <param name="p_sConnectString">p_sConnectString.</param>
        /// <param name="p_iClientId">p_iClientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        public ThirdPartySetupHelper(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.connString = p_sConnectString;
            this.clientId = p_iClientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// InsertTPAMapTablesIntoGlossary.
        /// </summary>
        /// <param name="systemTableName">systemTableName.</param>
        /// <param name="tpaId">tpaId.</param>
        /// <returns>bool.</returns>
        public bool InsertTPAMapTablesIntoGlossary(string systemTableName, int tpaId)
        {
            DbReader objReader = null;
            LocalCache objCache = null;
            bool isSuccess = false;
            string psTableName = string.Empty;
            string sql = string.Empty;
            string sqlInsert = string.Empty;
            int rmxTableId = 0;
            int rowId = 0;
            string rmxTableName = string.Empty;
            List<Tuple<string, string, int>> dbQueries = new List<Tuple<string, string, int>>();
            string sqlTPA = string.Empty;
            try
            {
                using (objCache = new LocalCache(this.connString, this.clientId, this.configKeys, this.connectionStrings))
                {
                    sql = "SELECT TPARISK_TABLE_NAME,TPARISK_ROW_ID FROM TPA_RISMASTER_TABLES";
                    using (objReader = DbFactory.GetDbReader(this.connString, sql))
                    {
                        while (objReader.Read())
                        {
                            rmxTableName = Conversion.ConvertObjToStr(objReader.GetValue("TPARISK_TABLE_NAME"));
                            rowId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(objReader.GetValue("TPARISK_ROW_ID")), out isSuccess);
                            psTableName = systemTableName + "_" + rmxTableName;
                            rmxTableId = objCache.GetTableId(rmxTableName);

                            sql = "SELECT COUNT(TABLE_ID) FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + psTableName + "'";
                            dbQueries.Add(Tuple.Create(sql, psTableName, rmxTableId));
                        }
                    }

                    this.SaveTPIMAP(dbQueries, tpaId);

                    return true;
                }
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SetUpTPASystem.InsertTPAMapTablesIntoGlossary.Error", this.clientId), p_objExp);
            }
        }

        /// <summary>
        /// TableName.
        /// </summary>
        /// <param name="tableId">tableId.</param>
        /// <returns>tableName.</returns>
        public string TableName(int tableId)
        {
            string sql = "SELECT TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID = " + tableId;
            return Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connString, sql));
        }

        /// <summary>
        /// SaveTPIMAP.
        /// </summary>
        /// <param name="dbQueries">dbQueries.</param>
        /// <param name="tpaId">tpaId.</param>
        private void SaveTPIMAP(List<Tuple<string, string, int>> dbQueries, int tpaId)
        {
            int count = 0;
            DbReader objReaderGlos = null;
            string sqlInsert = string.Empty;

            int pstableId = 0;
            foreach (Tuple<string, string, int> queries in dbQueries)
            {
                using (objReaderGlos = DbFactory.GetDbReader(this.connString, queries.Item1))
                {
                    if (objReaderGlos.Read())
                    {
                        count = objReaderGlos.GetInt(0);
                        if (count == 0)
                        {
                            string sql = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
                            using (objReaderGlos = DbFactory.GetDbReader(this.connString, sql))
                            {
                                if (objReaderGlos.Read())
                                {
                                    pstableId = objReaderGlos.GetInt(0);
                                    objReaderGlos.Close();
                                    DbFactory.ExecuteNonQuery(this.connString, string.Format("UPDATE GLOSSARY SET NEXT_UNIQUE_ID={0} WHERE SYSTEM_TABLE_NAME='GLOSSARY'", (pstableId + 1)));
                                }
                            }

                            sqlInsert = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, " +
                            "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) " +
                            "VALUES(" + pstableId + ",'" + queries.Item2 + "',3,1,0,0,0,0,0)";
                            DbFactory.ExecuteNonQuery(this.connString, sqlInsert);
                            sqlInsert = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE ,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(" + pstableId + ",'" + queries.Item2 + "',1033,'" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + this.userName + "','" + this.userName + "')";
                            DbFactory.ExecuteNonQuery(this.connString, sqlInsert);
                            string sTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm00");
                            sqlInsert = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = '" + sTimeStamp + "'  WHERE SYSTEM_TABLE_NAME = '" + queries.Item2 + "'";
                            DbFactory.ExecuteNonQuery(this.connString, sqlInsert);
                            sqlInsert = "INSERT INTO TPI_MAP_TABLES(RMX_TABLE_ID,TPI_TABLE_ID,TPI_SYSTEM_ID) VALUES (" + queries.Item3 + "," + pstableId + "," + tpaId + ")";
                            DbFactory.ExecuteNonQuery(this.connString, sqlInsert);
                        }
                    }
                }
            }
        }
    }
}
