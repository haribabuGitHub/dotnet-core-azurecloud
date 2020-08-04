using Claims.Security.Encryption;
using NUnit.Framework;

namespace SecurityTestProject
{
    [TestFixture()]
    public class RMCryptographyTest
    {
        string upperCaseValue = "ASSURECLAIMS";
        string lowerCaseValue = "assureclaims";

        [Test]
        public void TestEncryption()
        {
            string encryptStr = RMCryptography.EncryptString(upperCaseValue);
            Assert.IsNotEmpty(encryptStr);
        }

        [Test]
        public void TestDecryption()
        {
            string lowerCaseEncrypt = RMCryptography.EncryptString(lowerCaseValue);
            string upperCaseEncrypt = RMCryptography.EncryptString(upperCaseValue);
            Assert.AreNotSame(lowerCaseEncrypt, upperCaseEncrypt);
        }

        [Test]
        public void TestDecryptionException()
        {
            string invalidString = "Unencrypted String";
            Assert.Throws<DTGCryptFormatException>(() => RMCryptography.DecryptString(invalidString));
        }

        [Test]
        public void TestModifiedDecryptionException()
        {
            string lowerCaseEncrypt = RMCryptography.EncryptString(lowerCaseValue);
            Assert.Throws<DTGCryptFormatException>(() => RMCryptography.DecryptString(lowerCaseEncrypt + "dummy"));
        }

        [Test]
        public void TestSuccessValidation()
        {
            string encryptStr = RMCryptography.EncryptString(upperCaseValue);
            string decryptStr = RMCryptography.DecryptString(encryptStr);
            Assert.AreEqual(upperCaseValue, decryptStr);
        }

        [Test]
        public void TestFailureValidation()
        {
            string encryptString = RMCryptography.EncryptString(lowerCaseValue);
            string decryptString = RMCryptography.DecryptString(encryptString + "198ea2ff282f697ef210ec5ad5815920");
            Assert.AreNotSame(lowerCaseValue, decryptString);
        }
    }
}