namespace Claims.Common
{
    using Claims.Cache;
    using Microsoft.Extensions.Configuration;
    using System;

    public class CacheTable
    {
        private readonly int m_iClientId = 0;

        private readonly CacheCommonFunctions objCacheCommonFunctions;

        public CacheTable(int p_iClientId, IConfiguration configJson)
        {
            m_iClientId = p_iClientId;
            objCacheCommonFunctions = new CacheCommonFunctions(configJson);
        }

        public object this[string sKey]
        {
            get { return objCacheCommonFunctions.RetreiveValueFromCache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId); }
            set { objCacheCommonFunctions.UpdateValue2Cache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId, value); }
        }

        public void Add(object sKey, object objValue)
        {
            try { objCacheCommonFunctions.AddValue2Cache<object>(String.Format("$$|MC|$$_{0}", sKey), m_iClientId, objValue); }
            // Don't throw exception in case of failure.
            catch
            {
                // Don't throw exception in case of failure.
            }
        }

        public bool ContainsKey(object sKey)
        {
            return objCacheCommonFunctions.CheckIfKeyExists(String.Format("$$|MC|$$_{0}", sKey), m_iClientId);
        }

        public void Remove(object sKey)
        {
            try
            {
                objCacheCommonFunctions.RemoveValueFromCache($"$$|MC|$$_{sKey}", m_iClientId);
            }
            // Don't throw exception in case of failure.
            catch
            {
                // Don't throw exception in case of failure.
            }
        }
    }
}