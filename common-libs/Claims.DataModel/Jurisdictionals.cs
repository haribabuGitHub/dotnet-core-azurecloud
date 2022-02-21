namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Supplementals.
    /// </summary>
    public class Jurisdictionals : SupplementalObject, IDataModel
    {

        internal Jurisdictionals(bool isLocked, Context context) : base(isLocked, context) { Initialize(); }
        private void Initialize()
        {
            // Nothing to Initialize.
        }
        override protected string OnBuildSuppSectionName() { return "jurisgroup"; }
        override protected string OnBuildSuppSectionTitle() { return "Jurisdictionals"; }
    }
}