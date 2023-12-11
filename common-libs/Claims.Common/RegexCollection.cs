using System.Text.RegularExpressions;

namespace Claims.Common
{

    public static partial class RegexCollection
    {
        [GeneratedRegex("[^a-zA-Z0-9]+")]
        public static partial Regex AlphaNumeric();

        [GeneratedRegex("'")]
        public static partial Regex SingleQuote();

        [GeneratedRegex("[^0-9\\-]")]
        public static partial Regex m_IsNumericRegEx();

        [GeneratedRegex("[^a-z0-9]")]
        public static partial Regex SmallAlphaNumeric();
        [GeneratedRegex(" @\"SysExData/([A-Za-z0-9\\-]+)/Instance\", RegexOptions.IgnoreCase")]
        public static partial Regex SysEXData();

        [GeneratedRegex("^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$")]
        public static partial Regex CheckOracleDb();

        [GeneratedRegex("[A-Za-z]+")]
        public static partial Regex CellReference();

        [GeneratedRegex("([A-Z]+)")]
        public static partial Regex SplitColumn();

       

    }

}
