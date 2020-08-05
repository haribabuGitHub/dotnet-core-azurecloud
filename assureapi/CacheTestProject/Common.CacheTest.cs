using Claims.Cache;
using Claims.Common;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace CacheTestProject
{
    [TestFixture()]
    public class CommonCacheTest
    {
        private static IConfiguration configuration;

        private static IConnectionStringProvider connectionStringConfiguration;

        public CommonCacheTest() { }

        [SetUp]
        public void Setup()
        {
            if (connectionStringConfiguration == null)
            {
                IServiceCollection _serviceColledtion = new ServiceCollection();
                IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: true);
                configuration = configBuilder.Build();
                _serviceColledtion.AddSingleton<IConfiguration>(configuration);
                if (configuration.GetValue<bool>("CloudDeployed"))
                    _serviceColledtion.AddScoped<IConnectionStringProvider, MTConnectionStringProvider>();
                else
                    _serviceColledtion.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
                _serviceColledtion.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
                IServiceProvider _serviceProvider = _serviceColledtion.BuildServiceProvider();

                connectionStringConfiguration = _serviceProvider.GetService<IConnectionStringProvider>();
            }
        }

        [Test]
        public void TestCodeId()
        {
            string conStr = configuration.GetValue<string>("CacheTestDB");
            int clientId = configuration.GetValue<int>("ClientId");
            ConnectionStrings connnectionStringList = connectionStringConfiguration.GetConnectionStrings();

            LocalCache obj = new LocalCache(conStr, clientId, configuration, connnectionStringList);

            int intFromDb = obj.GetCodeId("PROD", "CLAIM_TYPE");
            int intFromCache = obj.GetCodeId("PROD", "CLAIM_TYPE");
            Assert.AreEqual(intFromDb, intFromCache);

            intFromDb = obj.GetCheckStatus("printed");
            intFromCache = obj.GetCheckStatus("printed");
            Assert.AreEqual(intFromDb, intFromCache);

            intFromDb = obj.GetStopPayStatus("Specific Loss");
            intFromCache = obj.GetStopPayStatus("Specific Loss");
            Assert.AreEqual(intFromDb, intFromCache);

            bool boolFromDb = obj.IsScriptEditorEnabled();
            bool boolFromCache = obj.IsScriptEditorEnabled();
            Assert.AreEqual(boolFromDb, boolFromCache);

            boolFromDb = obj.IsCaseManagementEnabled();
            boolFromCache = obj.IsCaseManagementEnabled();
            Assert.AreEqual(boolFromDb, boolFromCache);

            string stringFromDb = obj.GetShortCode(12);
            string stringFromCache = obj.GetShortCode(12);
            Assert.AreEqual(stringFromDb, stringFromCache);

            intFromDb = obj.GetWidth("TEXTML");
            intFromCache = obj.GetWidth("TEXTML");
            Assert.AreEqual(intFromCache, intFromDb);

            intFromDb = obj.GetHeight("TEXTML");
            intFromCache = obj.GetHeight("TEXTML");
            Assert.AreEqual(intFromDb, intFromCache);

            XmlDocument xmlFromDb = obj.GetXmlForHistTrack();
            XmlDocument xmlFromCache = obj.GetXmlForHistTrack();
            Assert.IsNotNull(xmlFromCache);

            stringFromDb = obj.GetStateCode(12);
            stringFromCache = obj.GetStateCode(12);
            Assert.AreEqual(stringFromDb, stringFromCache);

            intFromDb = obj.GetRelatedCodeId(12);
            intFromCache = obj.GetRelatedCodeId(12);
            Assert.AreEqual(intFromDb, intFromCache);

            stringFromDb = obj.GetStateCode(12);
            stringFromCache = obj.GetStateCode(12);
            Assert.AreEqual(stringFromDb, stringFromCache);

            intFromDb = obj.GetRelatedLOBCodeId(5205);
            intFromCache = obj.GetRelatedLOBCodeId(5205);
            Assert.AreEqual(intFromDb, intFromCache);

            intFromDb = obj.GetCodeTableId(10);
            intFromCache = obj.GetCodeTableId(10);
            Assert.AreEqual(intFromDb, intFromCache);

            stringFromDb = obj.GetUserTableName(10);
            stringFromCache = obj.GetUserTableName(10);
            Assert.AreEqual(stringFromDb, stringFromCache);

            stringFromDb = obj.GetAllParentCodesForClosedClaims(243,3);
            stringFromCache = obj.GetAllParentCodesForClosedClaims(243, 3);
            Assert.AreEqual(stringFromDb, stringFromCache);

            stringFromDb = obj.GetAllParentCodesForClosedEvents(243, 3);
            stringFromCache = obj.GetAllParentCodesForClosedEvents(243, 3);
            Assert.AreEqual(stringFromDb, stringFromCache);

            intFromDb = obj.GetRelatedLOBCodeId(5205);
            intFromCache = obj.GetRelatedLOBCodeId(5205);
            Assert.AreEqual(intFromDb, intFromCache);

            List<Tuple<int, string, string>> ListfromDb = new List<Tuple<int, string, string>>();
            List<Tuple<int, string, string>> ListFromCache = new List<Tuple<int, string, string>>();
            ListfromDb = obj.GetCodesForTable("CLAIM_TYPE" , 1033);
            ListFromCache = obj.GetCodesForTable("CLAIM_TYPE", 1033);
            Assert.AreEqual(ListfromDb.Count, ListFromCache.Count);
        }

        [TearDown]
        public void TestClearCahce()
        {
            CacheCommonFunctions objConfigurationInfo = new CacheCommonFunctions(configuration);
            objConfigurationInfo.ClearCache(0);
        }
    }
}
