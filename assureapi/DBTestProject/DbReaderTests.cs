using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using Claims.Db;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace DBTestProject
{
    [TestFixture("oracleconnectionstring.json")]
    [TestFixture("sqlconnectionstring.json")]
    public class DBTests
    {
        private string SessionConnectionString { get; set; }

        private string ConnctionString { get; set; }

        public DBTests(string connectionString)
        {
            this.ConnctionString = connectionString;
        }

        [SetUp]
        public void Setup()
        {
            IConfiguration configuration = DBTestHelper.GetIConfigurationRoot(TestContext.CurrentContext.TestDirectory, this.ConnctionString);
            this.SessionConnectionString = ConfigurationExtensions.GetConnectionString(configuration, "SessionDataSource");
        }

        [Test]
        public void DBReaderTest()
        {
            List<string> audienceNames = GetAudienceNames();
            Assert.Greater(audienceNames.Count, 0, "Audience count is zero.");
            Assert.IsTrue(audienceNames.Contains("rmAUX"), "Audience does not contains rmAUX audience");
        }

        private List<string> GetAudienceNames()
        {
            List<string> audienceNames = new List<string>();
            string query = "SELECT NAME FROM JWT_AUDIENCE_CONFIG";
            using (DbReader dBReader = DbFactory.ExecuteReader(connectionString: SessionConnectionString, strSQLStmt: query))
            {
                while (dBReader.Read())
                {
                    audienceNames.Add(dBReader.GetString("NAME"));
                }
            }

            return audienceNames;
        }

        [Test]
        public void ExecuteScalarTest()
        {
            bool bRowId = GetNextId(out int rowId);
            Assert.Positive(rowId, "Row Id should be positive");
            Assert.IsTrue(bRowId, "Unable to get MAX ID from JWT_AUDIENCE_CONFIG");
        }

        private bool GetNextId(out int rowID)
        {
            bool bRowId = int.TryParse(DbFactory.ExecuteScalar(this.SessionConnectionString, "SELECT MAX(ID) FROM JWT_AUDIENCE_CONFIG").ToString(), out rowID);
            return bRowId;
        }

        [Test]
        public void DBWriterTest()
        {
            GetNextId(out int rowID);
            DbWriter dbWriter = DbFactory.GetDbWriter(this.SessionConnectionString);
            Assert.IsNotNull(dbWriter, "DbWriter is not null");
            dbWriter.Tables.Add("JWT_AUDIENCE_CONFIG");
            dbWriter.Fields.Add("ID", rowID + 1);
            string audienceName = string.Format("rmAUX{0}", rowID + 1);
            dbWriter.Fields.Add("NAME", audienceName);
            dbWriter.Fields.Add("SECRET", audienceName);
            dbWriter.Fields.Add("LIFETIME", 20);
            dbWriter.Fields.Add("ALLOWED_ORIGIN", "http:\\localhost");
            dbWriter.Fields.Add("ACTIVE", 1);
            dbWriter.Fields.Add("IS_DATA_COLLECTION", 0);
            dbWriter.Execute();
            List<string> audienceNames = GetAudienceNames();
            Assert.Greater(audienceNames.Count, 0, "Audience count is zero.");
            Assert.IsTrue(audienceNames.Contains(audienceName), string.Format("Audience does not contains {0} audience", audienceName));
        }

        [Test]
        public void ExecuteNonQueryTest()
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            GetNextId(out int rowID);
            DbWriter dbWriter = DbFactory.GetDbWriter(this.SessionConnectionString);
            Assert.IsNotNull(dbWriter, "DbWriter is not null");
            dbWriter.Tables.Add("JWT_AUDIENCE_CONFIG");
            dbWriter.Fields.Add("ID", rowID + 1);
            string audienceName = string.Format("rmAUX{0}", rowID + 1);
            dbWriter.Fields.Add("NAME", audienceName);
            dbWriter.Fields.Add("SECRET", audienceName);
            dbWriter.Fields.Add("LIFETIME", 20);
            dbWriter.Fields.Add("ALLOWED_ORIGIN", "http:\\localhost");
            dbWriter.Fields.Add("ACTIVE", 1);
            dbWriter.Fields.Add("IS_DATA_COLLECTION", 0);
            dbWriter.Execute();
            List<string> audienceNames = GetAudienceNames();
            Assert.Greater(audienceNames.Count, 0, "Audience count is zero.");
            Assert.IsTrue(audienceNames.Contains(audienceName), string.Format("Audience does not contains {0} audience", audienceName));

            string sqlQuery = "DELETE FROM JWT_AUDIENCE_CONFIG WHERE NAME = ~NAME~";
            dictParams.Add("NAME", audienceName);

            DbFactory.ExecuteNonQuery(this.SessionConnectionString, sqlQuery, dictParams);

            audienceNames = GetAudienceNames();
            Assert.Greater(audienceNames.Count, 0, "Audience count is zero.");
            Assert.IsTrue(!audienceNames.Contains(audienceName), string.Format("Audience contains {0} audience", audienceName));
        }
    }
}