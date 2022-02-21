namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXSelfInsuredList.
    /// </summary>
    public class EntityXExposureList : DataCollection
	{
		internal EntityXExposureList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"EXPOSURE_ROW_ID";
			this.SQLFromTable =	"ENTITY_EXPOSURE";
			
			this.TypeName = "EntityXExposure";
		}
		public new EntityXExposure this[int keyValue]{get{return base[keyValue] as EntityXExposure;}}
		public new EntityXExposure AddNew(){return base.AddNew() as EntityXExposure;}
	}
}