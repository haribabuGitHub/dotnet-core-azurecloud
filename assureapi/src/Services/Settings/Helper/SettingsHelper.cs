namespace SettingsAPI.Helper
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Configuration;
    using Claims.Cache;
    using Claims.Db;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    public class SettingsHelper : ISettingsHelper
    {
        /// <summary>
        /// GetAppkeys
        /// </summary>
        /// <param name="keyname"></param>
        /// <param name="UserLogin"></param>
        /// <param name="ClientId"></param>
        /// <param name="configKeys"></param>
        /// <returns></returns>
        public string GetAppkeys(string keyname, UserLogin UserLogin,int ClientId,IConfiguration configKeys)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "KEYNAME", keyname }
            };
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
            string keyvalue;
            if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", keyname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId))
            {
                string sSQL = "SELECT VALUE FROM CONFIG_KEYS WHERE NAME=~KEYNAME~";
                object objRdr = DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters);
                if (objRdr != null)
                {
                    keyvalue = objRdr.ToString();
                }
                else
                {
                    keyvalue = configKeys.GetValue<string>(keyname);
                }
                objCacheCommonFunctions.AddValue2Cache<string>(String.Format("{0}_{1}", keyname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId, keyvalue);
            }
            else
            {
                keyvalue = objCacheCommonFunctions.RetreiveValueFromCache<string>(String.Format("{0}_{1}", keyname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId);
            }
            return (keyvalue);
        }

        /// <summary>
        /// GetNameValueKeys
        /// </summary>
        /// <param name="sectionname"></param>
        /// <param name="UserLogin"></param>
        /// <param name="ClientId"></param>
        /// <param name="configKeys"></param>
        /// <returns></returns>
        public Hashtable GetNameValueKeys(string sectionname, UserLogin UserLogin, int ClientId, IConfiguration configKeys)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
            {
                { "SECTIONAME", sectionname }
            };
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
            Hashtable objDictSection = new Hashtable();
            if (!objCacheCommonFunctions.CheckIfKeyExists(String.Format("{0}_{1}", sectionname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId))
            {
                string sSQL = "select distinct ck.name as NAME, ck.value as VALUE from config_sections cs"
                            + " inner join config_keys ck on cs.row_id=ck.section_id where cs.name=~SECTIONAME~";
                using (DbReader objRdr = DbFactory.ExecuteReader(UserLogin.objRiskmasterDatabase.ConnectionString, sSQL, sqlParameters))
                {
                    if (objRdr.Read())
                    {
                        do
                        {
                            objDictSection.Add(objRdr["NAME"].ToString(), objRdr["VALUE"].ToString());
                        }
                        while (objRdr.Read());
                    }
                    else
                    {
                        objDictSection = System.Configuration.ConfigurationManager.GetSection(sectionname) as Hashtable;
                    }
                }
                objCacheCommonFunctions.AddValue2Cache<Hashtable>(String.Format("{0}_{1}", sectionname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId, objDictSection);
            }
            else
            {
                objDictSection = objCacheCommonFunctions.RetreiveValueFromCache<Hashtable>(String.Format("{0}_{1}", sectionname, UserLogin.objRiskmasterDatabase.ConnectionString), ClientId);
            }
            CheckConfigurationSection(objDictSection, sectionname);
            return objDictSection;
        }
        internal static void CheckConfigurationSection(object objConfigSection, string strSectionName)
        {
            if (objConfigSection == null)
            {
                throw new ConfigurationErrorsException(string.Format("Specified configuration section does not exist or has been removed: {0}", strSectionName));
            }
        }

        /// <summary>
        /// Clear Cached Keys
        /// </summary>
        /// <param name="ClientId"></param>
        /// <param name="configKeys"></param>
        /// <returns></returns>
        public bool ClearCachedKeys(int ClientId, IConfiguration configKeys)
        {
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configKeys);
            return objCacheCommonFunctions.ClearCache(ClientId);
        }
    }
}
