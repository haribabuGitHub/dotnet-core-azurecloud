namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using MongoDB.Bson.Serialization;
    using MongoDB.Driver;

    /// <summary>
    /// MongoDbHelper class.
    /// </summary>
    /// <typeparam name="T">Generic type.</typeparam>
    public class MongoDbHelper<T>
    {
        private static IMongoClient client;
        private IMongoDatabase database;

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

            if (object.ReferenceEquals(client, null))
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
        public List<T> GetRecords(string collection, Expression<Func<T, bool>> predicate)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            return dbcollection.Find(predicate).ToList();
        }

        /// <summary>
        /// Get records from mongodb.
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="predicate">filter predicate.</param>
        /// <returns>List<typeparamref name="T"/>.</returns>
        public T GetSingleRecord(string collection, Expression<Func<T, bool>> predicate)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            return dbcollection.Find(predicate).FirstOrDefault();
        }

        /// <summary>
        /// Get distinct records (single field).
        /// </summary>
        /// <param name="collection">collection to use.</param>
        /// <param name="predicate">filter predicate.</param>
        /// <param name="field">Unique field.</param>
        /// <param name="fieldtype">Field type.</param>
        /// <returns>List of field records.</returns>
        public object GetDistinctRecords(string collection, Expression<Func<T, bool>> predicate, string field, Type fieldtype)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            switch (fieldtype.Name)
            {
                case "Int32":
                    {
                        return dbcollection.Distinct<int>(field, predicate).ToList();
                    }
            }

            return null;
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
        public long DeleteRecords(string collection, Expression<Func<T, bool>> filter)
        {
            var dbcollection = this.database.GetCollection<T>(collection);
            var result = dbcollection.DeleteMany<T>(filter);
            return result.DeletedCount;
        }
    }
}
