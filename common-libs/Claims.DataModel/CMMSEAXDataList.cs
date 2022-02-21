namespace Claims.DataModel
{
    public class CmmseaXDataList:DataCollection
    {
        internal CmmseaXDataList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ENT_MMSEA_ROW_ID";
            this.SQLFromTable = "ENTITY_X_MMSEA";
            this.TypeName = "CMMSEAXData";
		}
        public new CmmseaXData this[int keyValue] { get { return base[keyValue] as CmmseaXData; } }
        public new CmmseaXData AddNew() { return base.AddNew() as CmmseaXData; }
        public CmmseaXData Add(CmXTreatmentPln obj) { return base.Add(obj) as CmmseaXData; }
        public new CmmseaXData Add(int keyValue) { return base.Add(keyValue) as CmmseaXData; }
    }
}