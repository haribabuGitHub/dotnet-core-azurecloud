namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPiXRestrictList.
    /// </summary>
    public class PiXRestrictList : DataCollection
	{
		internal PiXRestrictList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"PI_RESTRICT_ROW_ID";
			this.SQLFromTable =	"PI_X_RESTRICT";
			
			this.TypeName = "PiXRestrict";
		}
		public new PiXRestrict this[int keyValue]{get{return base[keyValue] as PiXRestrict;}}
		public new PiXRestrict AddNew(){return base.AddNew() as PiXRestrict;}
		public  PiXRestrict Add(PiXRestrict obj){return base.Add(obj) as PiXRestrict;}
		public new PiXRestrict Add(int keyValue){return base.Add(keyValue) as PiXRestrict;}
	}
}