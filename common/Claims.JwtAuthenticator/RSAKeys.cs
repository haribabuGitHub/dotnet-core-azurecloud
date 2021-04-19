// <copyright company="DXC.Technology" file="RSAKeys.cs">
// Copyright © 2019, CSC
// [Copyright]
// </copyright>
namespace Claims.JwtAuthenticator
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Security.Cryptography;
    using Org.BouncyCastle.Crypto;
    using Org.BouncyCastle.OpenSsl;
    using Org.BouncyCastle.Security;
    using Claims.Common;
    using Claims.Db;
    using Claims.Security.Encryption;

    /// <summary>The RSA keys class.</summary>
    public sealed class RSAKeys
    {
        /// <summary>The lock object</summary>
        private static readonly object lockObject = new object();

        /// <summary>The RSA keys</summary>
        private static RSAKeys rsaKeys = null;

        /// <summary>The RSA keys pair</summary>
        private Tuple<string, string> rsaKeysPair = null;

        /// <summary>Gets the instance.</summary>
        /// <value>The instance.</value>
        public static RSAKeys Instance
        {
            get
            {
                if (ReferenceEquals(rsaKeys, null))
                {
                    lock (lockObject)
                    {
                        if (ReferenceEquals(rsaKeys, null))
                        {
                            rsaKeys = new RSAKeys();
                        }
                    }
                }
                return rsaKeys;
            }
        }

        internal static string ConnectionString { get; set; }

        /// <summary>Gets the public key.</summary>
        /// <value>The public key.</value>
        public string PublicKey
        {
            get
            {
                return this.rsaKeysPair.Item2;
            }
        }

        /// <summary>Gets the private key.</summary>
        /// <value>The private key.</value>
        internal string PrivateKey
        {
            get
            {
                return this.rsaKeysPair.Item1;
            }
        }

        /// <summary>Prevents a default instance of the <see cref="RSAKeys"/> class from being created.</summary>
        internal RSAKeys()
        {
            if (ReferenceEquals(rsaKeysPair, null))
            {
                rsaKeysPair = LoadKeysFromDataBase();
                if (ReferenceEquals(rsaKeysPair, null))
                {
                    Tuple<string, string> keys = CreatKeys();
                    if (!ReferenceEquals(keys, null))
                    {
                        if (this.InsertKeys(keys))
                        {
                            rsaKeysPair = keys;
                        }
                    }
                }
            }
        }

        /// <summary>Loads the keys from data base.</summary>
        /// <returns>The keys from data base.</returns>
        private Tuple<string, string> LoadKeysFromDataBase()
        {
            string sql = "SELECT INTERNAL_SEC, EXTERNAL_SEC FROM APISECURITY_INFO";
            Tuple<string, string> rsaKeyPair = null;
            using (DbReader reader = DbFactory.ExecuteReader(RSAKeys.ConnectionString, sql))
            {
                if (reader.Read())
                {
                    rsaKeyPair = Tuple.Create<string, string>(RMCryptography.DecryptString(reader.GetString("INTERNAL_SEC")), RMCryptography.DecryptString(reader.GetString("EXTERNAL_SEC")));
                }
            }

            return rsaKeyPair;
        }

        /// <summary>Inserts the keys.</summary>
        /// <param name="keyPair">The key pair.</param>
        /// <returns>Is key inserted.</returns>
        private bool InsertKeys(Tuple<string, string> keyPair)
        {
            bool isInserted = default(bool);
            string sql = string.Empty;
            sql = "INSERT INTO APISECURITY_INFO (INTERNAL_SEC, EXTERNAL_SEC) VALUES(~PRIVATE_KEY~, ~PUBLIC_KEY~)";
            Dictionary<string, string> dictParams = new Dictionary<string, string>
            {
                { "PRIVATE_KEY", RMCryptography.EncryptString(keyPair.Item1) },
                { "PUBLIC_KEY", RMCryptography.EncryptString(keyPair.Item2) }
            };

            isInserted = DbFactory.ExecuteNonQuery(RSAKeys.ConnectionString, Convert.ToString(sql), dictParams) > 0;
            return isInserted;
        }

        /// <summary>Creats the keys.</summary>
        /// <returns>The new key pair.</returns>
        private Tuple<string, string> CreatKeys()
        {
            RSACryptoServiceProvider rsa = default(RSACryptoServiceProvider);
            PemWriter pemWriter = default(PemWriter);
            string publickey = string.Empty;
            string privateKey = string.Empty;
            AsymmetricCipherKeyPair rsaKeyPair = default(AsymmetricCipherKeyPair);

            using (rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                rsaKeyPair = DotNetUtilities.GetRsaKeyPair(rsa);
            }

            Tuple<string, string> keyPair = null;
            using (StringWriter writerPublic = new StringWriter())
            {
                pemWriter = new PemWriter(writerPublic);
                pemWriter.WriteObject(rsaKeyPair.Public);
                publickey = writerPublic.ToString();
                writerPublic.Flush();
            }

            using (StringWriter writerPrivate = new StringWriter())
            {
                pemWriter = new PemWriter(writerPrivate);
                pemWriter.WriteObject(rsaKeyPair.Private);
                privateKey = writerPrivate.ToString();
                writerPrivate.Flush();
            }

            keyPair = Tuple.Create<string, string>(privateKey, publickey);
            return keyPair;
        }
    }
}