// <copyright company="CSC" file="ConstGlobals.cs">
// Copyright © 2016, CSC
// [Copyright]
// </copyright>
namespace Search.API.Helpers
{
    /// <summary>
    /// Class declaring constants
    /// </summary>
    public class ConstGlobals
    {
        /// <summary>
        ///Represents organizational hierarchy
        /// </summary> 
        public const int ORGHEI_SEARCH_PARAM = -3; 

        /// <summary>
        ///Represents organizational hierarchy
        /// </summary> 
        public const int CUSTOMHI_SEARCH_PARAM = -4;

        /// <summary>
        /// Claim search
        /// </summary>
        public const int CLAIM_SEARCH = 1; 

        /// <summary>
        /// The partialmask.
        /// </summary>
        public const int PARTIALMASK = 1220400602;

        /// <summary>
        /// Event search
        /// </summary> 
        public const int EVENT_SEARCH = 2;

        /// <summary>
        /// Employee search
        /// </summary>
        public const int EMPLOYEE_SEARCH = 3;

        /// <summary>
        /// Entity search
        /// </summary>
        public const int ENTITY_SEARCH = 4;

        /// <summary>
        /// Vehicle search
        /// </summary>
        public const int VEHICLE_SEARCH = 5;

        /// <summary>
        /// Policy search
        /// </summary>
        public const int POLICY_SEARCH = 6;

        /// <summary>
        /// Payment search
        /// </summary>
        public const int PAYMENT_SEARCH = 7;

        /// <summary>
        /// Patient search
        /// </summary>
        public const int PATIENT_SEARCH = 8;

        /// <summary>
        /// Physician search
        /// </summary>
        public const int PHYSICIAN_SEARCH = 9;

        /// <summary>
        /// Medical Staff search
        /// </summary>
        public const int MED_STAFF_SEARCH = 10;

        /// <summary>
        /// Disability Plan search
        /// </summary>
        public const int DISP_PLAN_SEARCH = 11;

        /// <summary>
        /// Leave Plan search
        /// </summary>
        public const int LV_PLAN_SEARCH = 23;

        /// <summary>
        /// Administrative Tracking search
        /// </summary>
        public const int AT_SEARCH = 20;

        /// <summary>
        /// Enhanced Policy Search
        /// </summary>
        public const int ENHANCED_POLICY_SEARCH = 21;

        /// <summary>
        /// The property search
        /// </summary>
        public const int PROPERTY_SEARCH = 12;

        /// <summary>
        /// The diary search
        /// </summary>
        public const int DIARY_SEARCH = 13;

        /// <summary>
        /// Catastrophe Search
        /// </summary>
        public const int CATASTROPHE_SEARCH = 24;

        /// <summary>
        /// Driver Search
        /// </summary>
        public const int DRIVER_SEARCH = 25;

        /// <summary>
        /// The address search
        /// </summary>
        public const int ADDRESS_SEARCH = 26;

        /// <summary>
        /// The arbitration search
        /// </summary>
        public const int ARBITRATION_SEARCH = 26;


        /// <summary>
        /// The Org. Hierarchy Search
        /// </summary>
        public const int ORGHIERARCH_SEARCH = 27;

        /// <summary>
        /// The Org. Hierarchy Search
        /// </summary>
        public const int CUSTOMHIERARCH_SEARCH = 28;

        /// <summary>
        /// The Client Program Search
        /// </summary>
        public const int CLIENTPROGRAM_SEARCH = 29;

        /// <summary>
        /// The Bank Account Search
        /// </summary>
        public const int BANKACCOUNT_SEARCH = 30;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstGlobals"/> class.
        /// </summary>
        protected ConstGlobals()
        {
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns></returns>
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
        /// <returns></returns>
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
