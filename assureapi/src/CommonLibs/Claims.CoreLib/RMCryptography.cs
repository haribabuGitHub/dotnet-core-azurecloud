using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
//using Microsoft.Practices.EnterpriseLibrary.Security.Cryptography;
//using Microsoft.Practices.EnterpriseLibrary.Security.Cryptography.Configuration;

namespace Claims.Security.Encryption
{
    /// <summary>
    /// Encapsulates the CSC RISKMASTER Cryptography algorithms
    /// for encrypting string contents
    /// </summary>
    public class RMCryptography
    {
        private const string CODE_ACCESS_PUBLICKEY = "0x00240000048000009400000006020000002400005253413100040000010001007D4803001C5CD7C2B19D9EE894D4BB28ED97F0AC4D3D5C101DA3EF7E12747BF213C1A0DA0F8EA293FA9643671D2B73746D5378F57C5F93E1BE68C1880FB6F1825D6EC9BDA12FB0C45960CD08AE493F0C7E6EB394F57461AD6496FA039C916293A395DC820D1F24B603EBBD69917EEE6A51FA2526E0FF376752DCE16083F587B6";
        
        #region Riskmaster Legacy TripleDES Cryptography Algorithms
        private static string CRYPTKEY
        {
            get
            {
                return "6378b87457a5ecac8674e9bac12e7cd9";
            }//get
        }//property: CRYPTKEY

        /// <summary>
        /// Encrypts the specified clear text string and returns
        /// the encrypted string
        /// </summary>
        /// <param name="strUnencrypted">string containing the clear text/plain text</param>
        /// <returns>string containing the encrypted text</returns>
        //[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = CODE_ACCESS_PUBLICKEY)]
        public static string EncryptString(string strUnencrypted)
        {
            string strEncrypted = string.Empty;

            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            strEncrypted = objDTGCrypt.EncryptString(strUnencrypted, CRYPTKEY);

            //Clean up
            objDTGCrypt = null;

            return strEncrypted;
        } // method: EncryptString

        /// <summary>
        /// Decrypts the specified encrypted string and returns
        /// the string in clear text
        /// </summary>
        /// <param name="strEncrypted">string containing the currently encrypted contents</param>
        /// <returns>string in clear text form/decrypted</returns>
        //[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = CODE_ACCESS_PUBLICKEY)]
        public static string DecryptString(string strEncrypted)
        {
            string strDecrypted = string.Empty;

            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            strDecrypted = objDTGCrypt.DecryptString(strEncrypted, CRYPTKEY);

            //Clean up
            objDTGCrypt = null;

            return strDecrypted;
        } // method: DecryptString

        /// <summary>
        /// Computes the Hash value for a byte array
        /// </summary>
        /// <param name="bytArray">byte array containing a value to be hashed</param>
        /// <returns>Hashed value for the byte array</returns>
        //[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = CODE_ACCESS_PUBLICKEY)]
        public static string ComputeHashAsString(byte[] bytArray)
        {
            string strHashValue = string.Empty;

            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            strHashValue = objDTGCrypt.ComputeHashAsString(bytArray, CRYPTKEY);

            //Clean up
            objDTGCrypt = null;

            return strHashValue;
        }//method: ComputeHashAsString()

        /// <summary>
        /// Computes a Hash Value given a byte array
        /// </summary>
        /// <param name="bytArray">byte array containing value to be hashed</param>
        /// <returns>string containing the resultant computed Hash</returns>
        //[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = CODE_ACCESS_PUBLICKEY)]
        public static uint[] ComputeHash(byte[] bytArray)
        {
            uint[] intHashValue;

            DtgCrypt32 objCrypt = new DtgCrypt32();

            intHashValue = objCrypt.ComputeHash(bytArray, CRYPTKEY);

            //Clean up
            objCrypt = null;

            return intHashValue;
        } // method: ComputeHash 
        #endregion


        #region Enterprise Library Cryptography Algorithms
        private static string HASH_PROVIDER
        {
            get
            {
                return "SHA256Managed";
            }//get
        }//property: HASH_PROVIDER

        private static string CRYPTOGRAPHY_PROVIDER
        {
            get
            {
                return "RijndaelManaged";
            }//get
        }//property: CRYPTOGRAPHY_PROVIDER

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strPlainText"></param>
        /// <returns></returns>
        //public static string EncryptSymmetric(string strPlainText)
        //{
        //    return Cryptographer.EncryptSymmetric(CRYPTOGRAPHY_PROVIDER, strPlainText);
        //}//method: EncryptSymmetric

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strEncrypted"></param>
        /// <returns></returns>
        //public static string DecryptSymmetric(string strEncrypted)
        //{
        //    return Cryptographer.DecryptSymmetric(CRYPTOGRAPHY_PROVIDER, strEncrypted);
        //}//method: DecryptSymmetric

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strPlainText"></param>
        /// <returns></returns>
        //public static string CreateHash(string strPlainText)
        //{
        //    return Cryptographer.CreateHash(HASH_PROVIDER, strPlainText);
        //}//method: CreateHash

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strPlainText"></param>
        /// <param name="strHashedText"></param>
        /// <returns></returns>
        //public static bool CompareHash(string strPlainText, string strHashedText)
        //{
        //    return Cryptographer.CompareHash(HASH_PROVIDER, strPlainText, strHashedText);
        //}//method: CompareHash 
        #endregion

    }//class
}
