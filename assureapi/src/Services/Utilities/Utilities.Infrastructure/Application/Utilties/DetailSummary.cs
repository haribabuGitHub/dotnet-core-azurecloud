namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System.Xml;
    using Claims.Common;
    using System;
    using Claims.Security;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using System.Text;
    using System.Collections.Generic;
    using System.Linq;
    using System.Data;
    using System.IO;
    using System.Xml.Serialization;
    using Newtonsoft.Json.Linq;
    using System.Collections;
    using Utilities.Application.Models.DetailSummary;
    using static Utilities.Application.Models.DetailSummary.QueryParameterModel;

    /// <summary>
    /// DetailSummary Application Class.
    /// </summary>
    public static class DetailSummary
    {
        /// <summary>
        /// gets the xml document.
        /// </summary>
        /// <param name="objCustomModel">QueryParameter Model.</param>
        /// <param name="userlogin">UserLogin.</param>
        public static XmlDocument Get(QueryParameterModel objCustomModel, UserLogin userLogin)
        {
            string sQuery = GetJSONQuery(objCustomModel.Source, objCustomModel.Id, userLogin);
            FromDetailSummary(ref objCustomModel, userLogin);
            XmlDocument xmlDoc = GetXmlDocument(sQuery, objCustomModel, userLogin);
            return xmlDoc;
        }

        /// <summary>
        /// gets the QueryParameter model details.
        /// </summary>
        /// <param name="objCustomModel">QueryParameter Model.</param>
        /// <param name="userlogin">UserLogin.</param>
        private static void FromDetailSummary(ref QueryParameterModel objCustomModel, UserLogin userlogin)
        {
            bool isFromDetailSummary;
            objCustomModel.DicParameters.TryGetValue("isFromDetailSummary", out object test);
            isFromDetailSummary = Convert.ToBoolean(test);
            if (isFromDetailSummary)
            {
                var currCode = CommonFunctions.GetBaseCurrencyCode(userlogin.objRiskmasterDatabase.ConnectionString);
                var currvalue = CommonFunctions.ConvertByCurrencyCode(currCode, 0, userlogin.objRiskmasterDatabase.ConnectionString, userlogin.ClientId, userlogin.Configuration);

                var currencyValue = currvalue[..1];
                objCustomModel.DicParameters.Add("CurrId", currencyValue);

                string langCode = userlogin.objUser.NlsCode.ToString();
                var dateFormat = Conversion.GetDateFormatForLanguageCode(langCode, userlogin.ClientId, userlogin.Configuration, userlogin.ConnectionStrings);
                objCustomModel.DicParameters.Add("dateFormat", dateFormat);
            }
        }


        private static XmlDocument GetXmlDocument(string sQuery, QueryParameterModel objCustomModel, UserLogin objUserLogin)
        {
            XmlDocument xmlDoc = new();
            if (string.Compare(sQuery.Trim(), string.Empty, true) != 0)
            {
                if (objCustomModel.DatabaseType == DBType.Main)
                {
                    xmlDoc = GetSelectResult(sQuery, objCustomModel.DicParameters, objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId);
                }
                else if (objCustomModel.DatabaseType == DBType.Security)
                {
                    xmlDoc = GetSelectResult(sQuery, objCustomModel.DicParameters, objUserLogin.ConnectionStrings.RMXSecurity, objUserLogin.ClientId);
                }
                else if (objCustomModel.DatabaseType == DBType.Session)
                {
                    xmlDoc = GetSelectResult(sQuery, objCustomModel.DicParameters, objUserLogin.ConnectionStrings.SessionDataSource, objUserLogin.ClientId);
                }
                else if (objCustomModel.DatabaseType == DBType.TM)
                {
                    xmlDoc = GetSelectResult(sQuery, objCustomModel.DicParameters, objUserLogin.ConnectionStrings.TaskManagerDataSource, objUserLogin.ClientId);
                }
            }

            return xmlDoc;
        }

        /// <summary>
        /// gets the Selection Result.
        /// </summary>
        /// <param name="sQuery">Query.</param>
        /// <param name="objDicParams">parameters.</param>
        /// <param name="connectionString">connection string.</param>
        /// <param name="iClientId">client Id.</param>
        /// <returns>returns XML document.</returns>
        private static XmlDocument GetSelectResult(string sQuery, Dictionary<string, object> objDicParams, string connectionString, int iClientId)
        {
            XmlDocument objDoc = new();
            try
            {
                DataSet objDS = DbFactory.ExecuteDataSet(connectionString, sQuery, objDicParams, iClientId);
                string sOut = ToXml(objDS);
                objDoc.LoadXml(sOut);
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("DetailSummary.NoRecords", iClientId), ex);
            }

            return objDoc;
        }

        private static string ToXml(DataSet ds)
        {
            using (var memoryStream = new MemoryStream())
            {
                using TextWriter streamWriter = new StreamWriter(memoryStream);
                var xmlSerializer = new XmlSerializer(typeof(DataSet));
                xmlSerializer.Serialize(streamWriter, ds);
                return Encoding.UTF8.GetString(memoryStream.ToArray());
            }
        }

        /// <summary>
        /// Get the Json Query.
        /// </summary>
        /// <param name="sSource">source.</param>
        /// <param name="id">id.</param>
        /// <param name="objLogin">user login.</param>
        /// <returns>query.</returns>
        internal static string GetJSONQuery(string sSource, int id, UserLogin objLogin)
        {
            string sQuery = string.Empty;
            try
            {
                var queryData = string.Empty;
                Hashtable htRMUtilities = RMConfigurationManager.GetDictionarySectionSettings("RMUtilities", objLogin.objRiskmasterDatabase.ConnectionString, objLogin.ClientId, objLogin.Configuration, objLogin.objUser.NlsCode, objLogin.AuthToken);
                if (htRMUtilities != null && htRMUtilities[sSource] != null)
                {
                    queryData = Convert.ToString(htRMUtilities[sSource]);
                    if (queryData != null)
                    {
                        var result = JObject.Parse(queryData)["Query"].Select(x => new
                        {
                            jsonId = (int)x["id"],
                            jsonQuery = (string)x["DBquery"],
                        }).ToList();

                        var jsonId = result.Find(d => d.jsonId == id);
                        sQuery = jsonId != null ? jsonId.jsonQuery : string.Empty;
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("Validation.DataIntegrator", objLogin.ClientId));
                    }
                }
            }
            catch (XmlException e)
            {
                string msg = e.Message;
                string pos = msg[msg.IndexOf("Line")..];
                throw new RMAppException(Globalization.GetString("Validation.DataIntegratorInvalid", objLogin.ClientId) + pos);
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("DetailSummary.NoRecords", objLogin.ClientId), ex);
            }

            return sQuery;
        }

    }
}