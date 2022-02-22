namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forCmXAccommodationList.
    /// </summary>
    public class CmXAccommodationList : DataCollection
	{
		internal CmXAccommodationList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CM_ACCOMM_ROW_ID";
			this.SQLFromTable =	"CM_X_ACCOMMODATION";
			
			this.TypeName = "CmXAccommodation";
		}
		public new CmXAccommodation this[int keyValue]{get{return base[keyValue] as CmXAccommodation;}}
		public new CmXAccommodation AddNew(){return base.AddNew() as CmXAccommodation;}
		public  CmXAccommodation Add(CmXAccommodation obj){return base.Add(obj) as CmXAccommodation;}
		public new CmXAccommodation Add(int keyValue){return base.Add(keyValue) as CmXAccommodation;}
	}
}