// <copyright file="ConstGlobals.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Infrastructure.Helpers
{
    /// <summary>
    /// Class declaring constants.
    /// </summary>
    public static class ConstGlobals
    {
        /// <summary>
        /// Represents organizational hierarchy.
        /// </summary>
        public const int OrgheiSearchParm = -3;

        /// <summary>
        /// Represents organizational hierarchy.
        /// </summary>
        /// public const int CUSTOMHISEARCHPARAM = -4;

        /// <summary>
        /// Claim search.
        /// </summary>
        public const int CLAIMSEARCH = 1;

        /// <summary>
        /// The partialmask.
        /// </summary>
        public const int PARTIALMASK = 1220400602;

        /// <summary>
        /// Event search.
        /// </summary>
        public const int EVENTSEARCH = 2;

        /// <summary>
        /// Employee search.
        /// </summary>
        public const int EMPLOYEESEARCH = 3;

        /// <summary>
        /// Entity search.
        /// </summary>
        public const int ENTITYSEARCH = 4;

        /// <summary>
        /// Vehicle search.
        /// </summary>
        public const int VEHICLESEARCH = 5;

        /// <summary>
        /// Policy search.
        /// </summary>
        public const int POLICYSEARCH = 6;

        /// <summary>
        /// Payment search.
        /// </summary>
        public const int PAYMENTSEARCH = 7;

        /// <summary>
        /// Patient search.
        /// </summary>
        public const int PATIENTSEARCH = 8;

        /// <summary>
        /// Physician search.
        /// </summary>
        public const int PHYSICIANSEARCH = 9;

        /// <summary>
        /// Medical Staff search.
        /// </summary>
        public const int MEDSTAFFSEARCH = 10;

        /// <summary>
        /// Disability Plan search.
        /// </summary>
        public const int DISPPLANSEARCH = 11;

        /// <summary>
        /// Leave Plan search.
        /// </summary>
        public const int LVPLANSEARCH = 23;

        /// <summary>
        /// Administrative Tracking search.
        /// </summary>
        public const int ATSEARCH = 20;

        /// <summary>
        /// Enhanced Policy Search.
        /// </summary>
        public const int ENHANCEDPOLICYSEARCH = 21;

        /// <summary>
        /// The property search.
        /// </summary>
        public const int PROPERTYSEARCH = 12;

        /// <summary>
        /// The diary search.
        /// </summary>
        public const int DIARYSEARCH = 13;

        /// <summary>
        /// Catastrophe Search.
        /// </summary>
        public const int CATASTROPHESEARCH = 24;

        /// <summary>
        /// Driver Search.
        /// </summary>
        public const int DRIVERSEARCH = 25;

        /// <summary>
        /// The address search.
        /// </summary>
        public const int ADDRESSSEARCH = 26;

        /// <summary>
        /// The arbitration search.
        /// </summary>
        public const int ARBITRATIONSEARCH = 26;

        /// <summary>
        /// The Org. Hierarchy Search.
        /// </summary>
        public const int ORGHIERARCHSEARCH = 27;

        /// <summary>
        /// The Org. Hierarchy Search.
        /// </summary>
        public const int CUSTOMHIERARCHSEARCH = 28;

        /// <summary>
        /// The Client Program Search.
        /// </summary>
        public const int CLIENTPROGRAMSEARCH = 29;

        /// <summary>
        /// The Bank Account Search.
        /// </summary>
        public const int BANKACCOUNTSEARCH = 30;

        /// <summary>
        /// The fullmask.
        /// </summary>
        public const int FULLMASK = 1220400601;

        /// <summary>
        /// The ismaskon.
        /// </summary>
        public const int ISMASKON = 1220400600;

        /// <summary>
        /// The temp tabl ename for policy.
        /// </summary>
        public const string POLICYTEMPTABLE = "[CLAIM_POL_TEMP]";

        /// <summary>
        /// The temp tabl ename for MMSEA ICD 10 Codes.
        /// </summary>
        public const string MMSEAICD10TEMPTABLE = "[MMSEA_ICD10_TEMP]";

        /// <summary>
        /// The temp tabl ename for MMSEA ICD 9 Codes.
        /// </summary>
        public const string MMSEAICD9TEMPTABLE = "[MMSEA_ICD9_TEMP]";

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns>special character.</returns>
        public static string ReplaceSpecialCharacterToWords(string strReplace)
        {
            string strRepalceString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH")
                    .Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD")
                    .Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP")
                    .Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE")
                    .Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace("?", "SQUES").Replace(".", "SDOTS");
            return strRepalceString;
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns>special character.</returns>
        public static string ReplaceWordsToSpecialCharacter(string strReplace)
        {
            string strRepalceString = strReplace.Replace("SBLANK", " ").Replace("SBSLASH", "/")
                    .Replace("STILED", "~").Replace("SXCLAIMATION", "!").Replace("SATADD", "@")
                    .Replace("SHASH", "#").Replace("SDOLLAR", "$").Replace("SPERCENT", "%").Replace("SCAP", "^")
                    .Replace("SAMPERSAND", "&").Replace("SSTAR", "*").Replace("SUBRACE", "(").Replace("SLBRACE", ")")
                    .Replace("SDASH", "-").Replace("SFSLASH", "\"").Replace("SQUES", "?").Replace("SDOTS", ".");
            return strRepalceString;
        }
    }
}
