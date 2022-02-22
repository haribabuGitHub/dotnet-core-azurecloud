namespace Claims.DataModel
{
    public class CvgXLossList:DataCollection
    {

        internal CvgXLossList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CVG_LOSS_ROW_ID";
            this.SQLFromTable = "COVERAGE_X_LOSS";
			this.TypeName = "CvgXLoss";
		}
        public new CvgXLoss this[int keyValue] { get { return base[keyValue] as CvgXLoss; } }
        public new CvgXLoss AddNew() { return base.AddNew() as CvgXLoss; }
        public CvgXLoss Add(CvgXLoss obj) { return base.Add(obj) as CvgXLoss; }
        public new CvgXLoss Add(int keyValue) { return base.Add(keyValue) as CvgXLoss; }
    }
}
