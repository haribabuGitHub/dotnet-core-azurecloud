using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Core.Configuration;
using StackExchange.Redis.KeyspaceIsolation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Claims.Cache
{
    /// <summary>
    /// Implement the Distributed Cache through Redis.
    /// </summary>
    internal class LocalCacheTable : ICache
    {
        private IConnectionMultiplexer connectionMultiplexer;
        private IDatabase Database { get; }

        private ISerializer Serializer { get; }

        private bool isDisposed = false;

        /// <summary>
        /// LocalCacheTable constructor
        /// </summary>
        /// <param name="serializer">Serialization type</param>
        /// <param name="configuration">Redis Configuration</param>
        internal LocalCacheTable(ISerializer serializer, RedisConfiguration configuration)
        {
            connectionMultiplexer = ConnectionMultiplexer.Connect(configuration.ConfigurationOptions);
            Database = connectionMultiplexer.GetDatabase(configuration.Database);
            Serializer = serializer;
            if (!string.IsNullOrWhiteSpace(configuration.KeyPrefix))
            {
                Database = Database.WithKeyPrefix(configuration.KeyPrefix);
            }
        }

        /// <summary>
        /// Implement the method of IDisposable interface to suppress the finalize
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Override the Dispsose method to dispose the Connection object
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    connectionMultiplexer.Close();
                }
            }
            isDisposed = true;
        }

        /// <summary>
        /// Checks if the Cache is created and if the Key Exists in the Cache
        /// </summary>
        /// <param name="Key">Key of the Item to be checked</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud.</param>
        /// <returns>If the Key exists in the cache. If the cache is not yet created or Key is not present in Cache, then also it returns false</returns>
        public bool ContainsKey(string Key, int p_iClientId)
        {
            return Database.KeyExists(String.Format("{0}_{1}", Key, p_iClientId));
        }

        /// <summary>
        /// Retrievs the value corresponding to the key in the expected datatype
        /// </summary>
        /// <typeparam name="T">Expected Data Type</typeparam>
        /// <param name="Key">Key of the Item to be updated</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud.</param>
        /// <returns>The Value corresponding to the key present in cache in expected datatype</returns>
        /// <remarks>Convert.ChangeType function will convert only for type which implements IConvertible</remarks>
        public T Get<T>(string Key, int p_iClientId)
        {
            try
            {
                var valueBytes = Database.StringGet(String.Format("{0}_{1}", Key, p_iClientId));
                if (!valueBytes.HasValue)
                {
                    return default(T);
                }

                return Serializer.Deserialize<T>(valueBytes);
            }
            catch (InvalidCastException)
            {
                return default(T);
            }
        }

        /// <summary>
        /// If the Cache is not yet created, it creates the cache and inserts the item to the cache
        /// </summary>
        /// <typeparam name="T">The DataType of the Value being inserted.</typeparam>
        /// <param name="Key">Key of the Item to be added</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud.</param>
        /// <param name="Value">The Value which needs to be added to Cache</param>
        /// <returns>If the Insert is successful or not</returns>
        public bool Add<T>(string Key, int p_iClientId, T Value)
        {
            try
            {
                var entryBytes = Serializer.Serialize(Value);
                return Database.StringSet(String.Format("{0}_{1}", Key, p_iClientId), entryBytes);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates the given item to the corresponding key.
        /// </summary>
        /// <typeparam name="T">The DataType of the Value being updated.</typeparam>
        /// <param name="Key">Key of the Item to be updated</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud.</param>
        /// <param name="Value">The Value which needs to be updated to Cache</param>
        /// <returns>If the update is successful or not</returns>
        public bool Update<T>(string Key, int p_iClientId, T Value)
        {
            try
            {
                var entryBytes = Serializer.Serialize(Value);
                return Database.StringSet(String.Format("{0}_{1}", Key, p_iClientId), entryBytes);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the Cache is created and if the Key ClientId combination is present in Cache, then removes it
        /// </summary>
        /// <param name="Key">Key of the Item to be deleted</param>
        /// <param name="p_iClientId">Appropriate Client id for Cloud.</param>
        /// <returns>If the delete is successful or not. If the cache is not yet created or Key is not present in Cache, then also it returns true</returns>
        public bool Remove(string Key, int p_iClientId)
        {
            try
            {
                return Database.KeyDelete(String.Format("{0}_{1}", Key, p_iClientId));
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Remove all Keys
        /// </summary>
        /// <param name="Key"></param>
        /// <param name="p_iClientId"></param>
        /// <returns></returns>
        public bool RemoveSelectedKeys(List<string> keys, int p_iClientId)
        {
            try
            {
                int[] indexes = Enumerable.Range(0, keys.Count).ToArray();
                Array.ForEach(indexes, i => keys[i] = String.Format("{0}_{1}", keys[i], p_iClientId));

                var redisKeys = keys.Select(x => (RedisKey)x).ToArray();
                Database.KeyDelete(redisKeys);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool RemoveKeys()
        {
            try
            {
                var endpoints = connectionMultiplexer.GetEndPoints();
                var server = connectionMultiplexer.GetServer(endpoints.First());

                server.FlushDatabase();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
