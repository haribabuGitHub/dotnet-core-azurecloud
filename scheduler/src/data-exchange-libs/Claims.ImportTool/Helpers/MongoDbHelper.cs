using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace ImportTools.Helpers
{
    /// <summary>
    /// MongoDbHelper class.
    /// </summary>
    /// <typeparam name="T">Generic type.</typeparam>
    public class MongoDbHelper<T>
    {
        private readonly IMongoClient client;
        private readonly IMongoDatabase database;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoDbHelper{T}"/> class.
        /// </summary>
        /// <param name="connstring">MongoDb Connectionstring.</param>
        /// <param name="database">MongoDb database.</param>
        public MongoDbHelper(string connstring, string database)
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(T)))
            {
                BsonClassMap.RegisterClassMap<T>(x =>
                {
                    x.AutoMap();
                    x.SetIgnoreExtraElements(true);
                });
            }

            if (client is null)
            {
                client = new MongoClient(connstring);
            }

            this.database = client.GetDatabase(database);
        }

        /// <summary>
        /// Get records from mongodb.
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="predicate">filter predicate.</param>
        /// <returns>List<typeparamref name="T"/>.</returns>
        public List<T> GetRecords(string collection, Expression<Func<T, bool>> predicate, bool randomrecord = false)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            if (randomrecord)
            {
                int documentcount = Convert.ToInt32(dbcollection.CountDocuments(predicate));
                if (documentcount > 1)
                {
                    return dbcollection.Find(predicate).Limit(100).ToList();
                }
                else if (documentcount == 1)
                {
                    return dbcollection.Find(predicate).Limit(1).ToList();
                }
                else
                {
                    return dbcollection.Find(predicate).ToList();
                }
            }
            else
            {
                return dbcollection.Find(predicate).ToList();
            }
        }

        /// <summary>
        /// Update mongodb document.
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="filter">Filter to select record.</param>
        /// <param name="replacement">Replacement record.</param>
        /// <returns>true if record is updated successfully.</returns>
        public bool UpdateRecord(string collection, Expression<Func<T, bool>> filter, T replacement)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            var result = dbcollection.ReplaceOne<T>(filter, replacement);
            if (result.ModifiedCount > 0)
            {
                return true;
            }

            return false;
        }


        /// <summary>
        /// Delete documents from mongodb.
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="filter">Filter to select records.</param>
        /// <returns>true if records are successfully deleted.</returns>
        public bool DeleteOneRecord(string collection, Expression<Func<T, bool>> filter)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            var result = dbcollection.DeleteOne<T>(filter);
            if (result.DeletedCount > 0)
            {
                return true;
            }

            return false;
        }


        /// <summary>
        /// Delete documents from mongodb.
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="filter">Filter to select records.</param>
        /// <returns>true if records are successfully deleted.</returns>
        public bool DeleteManyRecord(string collection, Expression<Func<T, bool>> filter)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            var result = dbcollection.DeleteMany<T>(filter);
            if (result.DeletedCount > 0)
            {
                return true;
            }

            return false;
        }
    }
}