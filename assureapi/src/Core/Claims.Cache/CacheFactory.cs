using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Claims.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis.Extensions.Binary;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.Extensions.Jil;

namespace Claims.Cache
{
    /// <summary>
    /// Factory responsible for creating instance of Cache Type. Local (Hashtable in memory) or cloud (Elastic Cache) both will be handled by Redis
    /// </summary>
    internal class CacheFactory
    {
        /// <summary>
        /// Redis Configuration Property
        /// </summary>
        private static RedisConfiguration cacheRedis;

        /// <summary>
        /// Function to initialize Redis Configuration
        /// </summary>
        /// <returns></returns>
        private static RedisConfiguration Initialize(IConfiguration configuration)
        {
            if (cacheRedis == null)
            {
                string hostIp = configuration.GetValue<string>("CacheHost");
                int hostPort = configuration.GetValue<int>("CachePort");
                cacheRedis = new RedisConfiguration()
                {
                    AbortOnConnectFail = false,
                    Hosts = new RedisHost[]
                    {
                    new RedisHost() { Host = hostIp, Port = hostPort }
                    },
                    AllowAdmin = true,
                    ConnectTimeout = 5000,
                    Database = 0,
                    PoolSize = 10,
                    ServerEnumerationStrategy = new ServerEnumerationStrategy()
                    {
                        Mode = ServerEnumerationStrategy.ModeOptions.All,
                        TargetRole = ServerEnumerationStrategy.TargetRoleOptions.Any,
                        UnreachableServerAction = ServerEnumerationStrategy.UnreachableServerActionOptions.Throw
                    }
                };
            }
            return cacheRedis;
        }

        /// <summary>
        /// This function is responsible for instantiating CacheTable Class.
        /// </summary>
        /// <param name="serializer">Serialization method specifier</param>
        /// <returns>An object of LocalCacheTable with Serialization specified</returns>
        public static ICache CreateCacheFactory(CacheTypeEnumeration.eCacheType cacheType, IConfiguration configuration, ISerializer serializer = null)
        {
            ICache objCache = null;
            switch (cacheType)
            {
                case CacheTypeEnumeration.eCacheType.Local:
                    objCache = new LocalCacheTable();
                    break;
                case CacheTypeEnumeration.eCacheType.Memcached:
                    objCache = new CloudCacheTable(configuration);
                    break;
                case CacheTypeEnumeration.eCacheType.Redis:
                    if (serializer == null)
                    {
                        serializer = new JilSerializer();
                    }

                    objCache = new RedisCache(serializer, Initialize(configuration));
                    break;
                default:
                    break;
            }

            return objCache;
        }
    }

    internal class CacheTypeEnumeration
    {
        /// <summary>
        /// Enumeration for Cache Type. It will be used to Instantiate appropriate Class.
        /// </summary>
        public enum eCacheType
        {
            Local = 1,
            Memcached = 2,
            Redis = 3,
        }
    }

    public class CacheCommonFunctions
    {
        /// <summary>
        /// IConfiguration property
        /// </summary>
        private IConfiguration localConfig;

        /// <summary>
        /// Constructor for injecting connection string list
        /// </summary>
        /// <param name="connectionStringList"></param>
        public CacheCommonFunctions(IConfiguration configData)
        {
            localConfig = configData;
        }

        /// <summary>
        /// This function retrieves the CacheType value from config and then instantiates appropriate class based on value from config.
        /// If this key is not available in config then it will instantiate the Local Cache Type
        /// </summary>
        internal static CacheTypeEnumeration.eCacheType CacheType(IConfiguration configData)
        {
            string sCacheLocation = string.Empty;
            CacheTypeEnumeration.eCacheType enumCacheType;
            sCacheLocation = configData.GetValue<string>("CacheMode") ?? "Local";
            enumCacheType = (CacheTypeEnumeration.eCacheType)Enum.Parse(typeof(CacheTypeEnumeration.eCacheType), sCacheLocation);
            return enumCacheType;
        }

        /// <summary>
        // This function verifies whether assembly name (passed as argument) was called or not, after ProcessRequest() funtion of RiskmasterService assembly
        // For example, When argument passed is "Scripting", then function verifies whether Custom Script is calling assembly or not.
        /// <summary>
        public static bool CheckCallingStack(string Key)
        {
            StackTrace stackTrace = new StackTrace();
            StackFrame[] frames = stackTrace.GetFrames();
            string sServiceAssembly = "RiskmasterService";

            var script = frames.FirstOrDefault(s => !object.ReferenceEquals(s.GetMethod().DeclaringType, null) && (s.GetMethod().DeclaringType.Assembly.ToString().Contains(Key) || s.GetMethod().DeclaringType.Assembly.ToString().Contains(sServiceAssembly)));
            if (script != null)
                return script.GetMethod().DeclaringType.Assembly.ToString().Contains(Key);           
            return false;
        }

        /// <summary>
        /// This function first checks the serialization and returns the value of key specified
        /// </summary>
        /// <typeparam name="T">The Expected DataType of the Value.</typeparam>
        /// <param name="Key">Key of the Item to be retrieved</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud. If the Application is not running on Cloud then we need to pass 0</param>
        /// <returns>The Value from Cache</returns>
        public T RetreiveValueFromCache<T>(string Key, int p_iClientId)
        {
            try
            {
                ISerializer objSerializer = GetSerialization<T>();
                ICache objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig, objSerializer);
                return objCache.Get<T>(Key, p_iClientId);
            }
            catch (StackExchange.Redis.RedisConnectionException ex)
            {
                return default(T);
                //To Do : Log the error
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("CacheCommonFunctions.RetreiveValueFromCache", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// This function first checks the type of Cache (Cloud or Local) and adds the value to proper cache (Hashtable or Elastic Cache)
        /// </summary>
        /// <typeparam name="T">The DataType of the Value being inserted.</typeparam>
        /// <param name="Key">Key of the Item to be added</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud. If the Application is not running on Cloud then we need to pass 0. 
        /// It will be concated with the Key to create a unique Key</param>
        /// <param name="Value">The Value which needs to be added to Cache</param>
        /// <returns>If the Insert is successful or not</returns>
        public bool AddValue2Cache<T>(string Key, int p_iClientId, T Value)
        {
            try
            {
                ISerializer objSerializer = GetSerialization<T>();
                ICache objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig, objSerializer);
                return objCache.Add(Key, p_iClientId, Value);
            }
            catch (StackExchange.Redis.RedisConnectionException ex)
            {
                return false;
                //To Do : Log the error
            }
            catch (Exception p_objEx)
            {
                return false;
                //To Do : Log the error
            }
        }

        /// <summary>
        /// This function will Update the value to proper cache (Distributed Cache)
        /// Adding to same key name will update the value, so we are adding to cache without checking any condition.
        /// </summary>
        /// <typeparam name="T">The DataType of the Value being updated/inserted.</typeparam>
        /// <param name="Key">Key of the Item to be updated/added</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud. If the Application is not running on Cloud then we need to pass 0. 
        /// It will be concated with the Key to create a unique Key</param>
        /// <param name="Value">The Value which needs to be updated/added to Cache</param>
        /// <returns>If the update is successful or not</returns>
        public bool UpdateValue2Cache<T>(string Key, int p_iClientId, T Value)
        {
            ICache objCache = null;
            try
            {
                ISerializer objSerializer = GetSerialization<T>();
                objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig, objSerializer);
                if (CheckIfKeyExists(Key, p_iClientId))
                {
                    return objCache.Update<T>(Key, p_iClientId, Value);
                }
                else
                {
                    return AddValue2Cache<T>(Key, p_iClientId, Value);
                }
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("CacheCommonFunctions.InsertValue2Cache", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Removes the Key value pair from Cache
        /// </summary>
        /// <param name="Key">Key of the Item to be deleted</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud. If the Application is not running on Cloud then we need to pass 0. 
        /// It will be concated with the Key to create a unique Key</param>
        /// <returns>If the delete is successful or not</returns>
        public bool RemoveValueFromCache(string Key, int p_iClientId)
        {
            try
            {     
                ICache objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig);
                return objCache.Remove(Key, p_iClientId);
            }
            catch (StackExchange.Redis.RedisConnectionException ex)
            {
                return false;
                //To Do : Log the error
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("CacheCommonFunctions.RemoveValueFromCache", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Scripting assembly overload for CheckIfKeyExists
        /// </summary>     
        public bool CheckIfKeyExists(string Key)
        {
            if (CheckCallingStack("Riskmaster.Scripting"))
            {     
                return CheckIfKeyExists(Key, 0);
            }
            else
                throw new Exception("CheckIfKeyExists" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Checks if the Key Exists in the Cache
        /// </summary>
        /// <param name="Key">Key of the Item to be checked</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud. If the Application is not running on Cloud then we need to pass 0. 
        /// It will be concated with the Key to create a unique Key</param>
        /// <returns>If the Key exists in the cache</returns>
        public bool CheckIfKeyExists(string Key, int p_iClientId)
        {          
            try
            {
                ICache objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig);
                return objCache.ContainsKey(Key, p_iClientId);
            }
            catch(StackExchange.Redis.RedisConnectionException ex)
            {
                return false;
                //To Do : Log the error
            }
            catch (Exception p_objEx)
            {
                return false;
                //To Do : Log the error
            }
        }

        /// <summary>
        /// Clearcache
        /// </summary>
        /// <param name="p_iClientId"></param>
        /// <returns></returns>
        public bool ClearCache(int p_iClientId)
        {
            try
            {
                ICache objCache = CacheFactory.CreateCacheFactory(CacheType(localConfig), localConfig);
                return objCache.RemoveKeys();
            }
            catch (StackExchange.Redis.RedisConnectionException ex)
            {
                return false;
                //To Do : Log the error
            }
            catch (Exception p_objEx)
            {
                throw new Exception(Globalization.GetString("CacheCommonFunctions.RemoveValueFromCache", p_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Select serialization type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>Jil serialization for simple type and binary serialization for complex type</returns>
        private static ISerializer GetSerialization<T>()
        {
            List<System.Type> primitiveDataTypes = new List<System.Type>() { typeof(string), typeof(int), typeof(bool), typeof(char), typeof(float) };

            if (primitiveDataTypes.Contains(typeof(T)))
                 return new JilSerializer();
            else
                return new BinarySerializer();
        }        
    }
}