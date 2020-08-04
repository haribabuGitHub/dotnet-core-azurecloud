using Claims.Security.Authentication;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System;
using System.IO;

namespace SecurityTestProject
{
    [TestFixture]
    public class AuthenticationTest
    {
        string securityConStr = string.Empty;
        string userName = "csc";
        string password = "csc";
        string dummyPassword = "dummy";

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
            if(string.IsNullOrEmpty(securityConStr))
                securityConStr = ConfigurationExtensions.GetConnectionString(configurationRoot, "RMXSecurity");
        }

        [Test]
        public void TestSuccessAuthentication()
        {
            bool encryptStr = MembershipProviderFactory.AuthenticateUser(securityConStr, userName, password, out string message, 0);
            Assert.True(encryptStr);
        }

        [Test]
        public void TestFailureAuthentication()
        {
            bool encryptStr = MembershipProviderFactory.AuthenticateUser(securityConStr, userName, dummyPassword, out string message, 0);
            Assert.False(encryptStr);
        }

        [Test]
        public void TestExceptionAuthentication()
        {
            // When userName or Password is null
            Assert.Throws<ArgumentNullException>(() => MembershipProviderFactory.AuthenticateUser(securityConStr, string.Empty, password, out string message, 0));
        }
    }
}
