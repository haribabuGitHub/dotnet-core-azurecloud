namespace Claims.EDI.Factories
{
    using Claims.EDI.Interfaces;
    using Claims.EDI.Services;
    public static class EdiFactory
    {
        public static IEdi CreateEDIObject(string countryShortCode)
        {
            IEdi edi = null;
            switch (countryShortCode)
            {
                case "US":
                    edi = new EdiUS();
                    break;
            }
            return edi;
        }
    }
}
