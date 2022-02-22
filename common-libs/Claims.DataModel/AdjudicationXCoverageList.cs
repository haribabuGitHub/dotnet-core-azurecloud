namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Adjudication Coverage List.
    /// </summary>
    public class AdjudicationXCoverageList : DataCollection
    {
        internal AdjudicationXCoverageList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ADJUDICATION_X_COVERAGE_ROW_ID";
            this.SQLFromTable = "ADJUDICATION_X_COVERAGE";
            this.TypeName = "AdjudicationXCoverage";
        }

        public new AdjudicationXCoverage this[int keyValue] { get { return base[keyValue] as AdjudicationXCoverage; } }

        public new AdjudicationXCoverage AddNew() { return base.AddNew() as AdjudicationXCoverage; }

        public AdjudicationXCoverage Add(AdjudicationXCoverage obj) { return base.Add(obj) as AdjudicationXCoverage; }

        public new AdjudicationXCoverage Add(int keyValue) { return base.Add(keyValue) as AdjudicationXCoverage; }
    }
}
