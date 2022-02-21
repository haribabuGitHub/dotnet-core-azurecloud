namespace Claims.Security.Encryption
{
    /// <summary>
    /// Encapsulates the CSC RISKMASTER Cryptography algorithms
    /// for encrypting string contents
    /// </summary>
    public static class RMCryptography
    {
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
            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            string strEncrypted = objDTGCrypt.EncryptString(strUnencrypted, CRYPTKEY);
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
            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            string strDecrypted = objDTGCrypt.DecryptString(strEncrypted, CRYPTKEY);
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
            DtgCrypt32 objDTGCrypt = new DtgCrypt32();
            string strHashValue = objDTGCrypt.ComputeHashAsString(bytArray, CRYPTKEY);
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

            return intHashValue;
        } 
        #endregion
    }
}
