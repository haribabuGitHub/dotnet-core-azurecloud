using Claims.Security.Encryption;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System.IO;

namespace SecurityTestProject
{
    [TestFixture()]
    public class RMCryptographyTest
    {
        string upperCaseValue = string.Empty;
        string lowerCaseValue = string.Empty;
        string invalidString = string.Empty;
        string encryptedString = string.Empty;

        private static IConfiguration configuration;

        [SetUp]
        public void Setup()
        {
            if (configuration == null)
            {
                IServiceCollection _serviceColledtion = new ServiceCollection();
                IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: true);
                configuration = configBuilder.Build();
                upperCaseValue = configuration.GetValue<string>("upperCaseValue");
                lowerCaseValue = configuration.GetValue<string>("lowerCaseValue");
                invalidString = configuration.GetValue<string>("invalidString");
                encryptedString = configuration.GetValue<string>("encryptedString");
            }
        }

        [Test]
        public void TestEncryption()
        {
            string encryptStr = RMCryptography.EncryptString(upperCaseValue);
            Assert.IsNotEmpty(encryptStr, "Unable to encrypt a string");
        }

        [Test]
        public void TestDecryption()
        {
            string lowerCaseEncrypt = RMCryptography.EncryptString(lowerCaseValue);
            string upperCaseEncrypt = RMCryptography.EncryptString(upperCaseValue);
            Assert.AreNotSame(lowerCaseEncrypt, upperCaseEncrypt, "Encrypted code is same for two different text");
        }

        [Test]
        public void TestDecryptionException()
        {
            Assert.Throws<DtgCryptFormatException>(() => RMCryptography.DecryptString(invalidString), "Invalid text is decrypted successfully");
        }

        [Test]
        public void TestModifiedDecryptionException()
        {
            string lowerCaseEncrypt = RMCryptography.EncryptString(lowerCaseValue);
            Assert.Throws<DtgCryptFormatException>(() => RMCryptography.DecryptString(lowerCaseEncrypt + invalidString), "Modified encrypted text is decrypted successfully");
        }

        [Test]
        public void TestSuccessValidation()
        {
            string encryptStr = RMCryptography.EncryptString(upperCaseValue);
            string decryptStr = RMCryptography.DecryptString(encryptStr);
            Assert.AreEqual(upperCaseValue, decryptStr, "Decryption doesnot generate the correct encrypted text");
        }

        [Test]
        public void TestFailureValidation()
        {
            string encryptString = RMCryptography.EncryptString(lowerCaseValue);
            string decryptString = RMCryptography.DecryptString(encryptString + encryptedString);
            Assert.AreNotSame(lowerCaseValue, decryptString, "Invalid decrypted text matched the correct encrypted text");
        }
    }
}