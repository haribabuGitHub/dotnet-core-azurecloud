using System.Text.RegularExpressions;

namespace Claims.Common
{

    public static partial class RegexCollection
    {
        [GeneratedRegex("[^a-zA-Z0-9]+")]
        public static partial Regex AlphaNumeric();
    }

}
