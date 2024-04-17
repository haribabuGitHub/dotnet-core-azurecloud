using Claims.Models;
using Claims.Security.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;
using System.IO;

namespace SecurityTestProject
{
    [TestFixture]
    public class AuthenticationTest
    {
        string securityConStr = string.Empty;
        string userName = string.Empty;
        string password = string.Empty;
        string dummyPassword = string.Empty;

        private static IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private static IConfigurationRoot configurationRoot
        {
            get
            {
                return new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();
            }
        }

        [SetUp]
        public void Setup()
        {
            if (string.IsNullOrEmpty(securityConStr))
            {
                securityConStr = ConfigurationExtensions.GetConnectionString(configurationRoot, "RMXSecurity");
            }

            if (configuration == null)
            {
                IServiceCollection _serviceColledtion = new ServiceCollection();
                IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: true);
                configuration = configBuilder.Build();
                userName = configuration.GetValue<string>("userName");
                password = configuration.GetValue<string>("password");
                dummyPassword = configuration.GetValue<string>("invalidString");
            }
        }

        [Test]
        public void TestSuccessAuthentication()
        {
            bool encryptStr = MembershipProviderFactory.AuthenticateUser(securityConStr, userName, password, out string message, 0,connectionStrings);
            Assert.True(encryptStr, "Authentication failed for valid user");
        }

        [Test]
        public void TestFailureAuthentication()
        {
            bool encryptStr = MembershipProviderFactory.AuthenticateUser(securityConStr, userName, dummyPassword, out string message, 0, connectionStrings);
            Assert.False(encryptStr, "Authentication passed for invalid user");
        }

        [Test]
        public void TestExceptionAuthentication()
        {
            Assert.Throws<ArgumentNullException>(() => MembershipProviderFactory.AuthenticateUser(securityConStr, string.Empty, password, out string message, 0,connectionStrings), "Authentication validated without user name");
        }
    }
}
