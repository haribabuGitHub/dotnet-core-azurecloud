namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forCmXVocrehabList.
    /// </summary>
    public class CmXVocrehabList : DataCollection
	{
		internal CmXVocrehabList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CMVR_ROW_ID";
			this.SQLFromTable =	"CM_X_VOCREHAB";
			this.TypeName = "CmXVocrehab";
		}
		public new CmXVocrehab this[int keyValue]{get{return base[keyValue] as CmXVocrehab;}}
		public new CmXVocrehab AddNew(){return base.AddNew() as CmXVocrehab;}
		public  CmXVocrehab Add(CmXVocrehab obj){return base.Add(obj) as CmXVocrehab;}
		public new CmXVocrehab Add(int keyValue){return base.Add(keyValue) as CmXVocrehab;}
	}
}