namespace Claims.EDI
{
    using Claims.EDI.Shared.Interfaces;

    public static class JurisdictionalFactory
    {
        public static IJurisdiction CreateJurisdictionObject(string countryShortCode, string jurisShortCode)
        {
            IJurisdiction juris = null;
            switch (countryShortCode + "_" + jurisShortCode)
            {
                case "US_PA":
                    juris = new JurisdictionalPA.JurisdictionalPA();
                    break;
            }
            return juris;
        }
    }
}
