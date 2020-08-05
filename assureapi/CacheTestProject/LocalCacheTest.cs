using Claims.Cache;
using NUnit.Framework;
using Microsoft.Extensions.DependencyInjection;
using System;
using Microsoft.Extensions.Configuration;
using System.IO;
using Claims.Models;
using Microsoft.AspNetCore.Http;

namespace CacheTestProject
{
    [TestFixture()]
    public class LocalCacheTest
    {
        private static IConfiguration configuration;

        private static IConnectionStringProvider connectionStringConfiguration;

        private static ConnectionStrings connnectionStringList;

        public LocalCacheTest() { }
        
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
                connnectionStringList = connectionStringConfiguration.GetConnectionStrings();
            }
        }

        [Test]
        public void TestSecurity()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetSecurityConnectionString(getClientId(configuration));           
            string conStrCache = objConfigurationInfo.GetSecurityConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

       [Test]
        public void TestSession()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetSessionConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetSessionConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestView()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetViewConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetViewConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestTaskMgr()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetTaskManagerConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetTaskManagerConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestThirdParty()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetThridPartyConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetThridPartyConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestHistoryTracking()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetHistoryTrackingConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetHistoryTrackingConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestMDA()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetMDAConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetMDAConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [Test]
        public void TestReportServer()
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStringList);
            string conStr = objConfigurationInfo.GetReportServerConnectionString(getClientId(configuration));
            string conStrCache = objConfigurationInfo.GetReportServerConnectionString(getClientId(configuration));
            Assert.AreEqual(conStr, conStrCache);
        }

        [TearDown]
        public void TestClearCahce()
        {
            CacheCommonFunctions objConfigurationInfo = new CacheCommonFunctions(configuration);
            objConfigurationInfo.ClearCache(0);
        }

        
        private int getClientId(IConfiguration configuration)
        {
            bool mtCloud = configuration.GetValue<bool>("CloudDeployed");
            if (mtCloud)
                return configuration.GetValue<int>("ClientId");
            else
                return 0;
        }
    }
}
