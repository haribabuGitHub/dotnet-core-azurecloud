namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXOperatingAsList.
    /// </summary>
    public class EntityXOperatingAsList : DataCollection
	{
		internal EntityXOperatingAsList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"OPERATING_ID";
			this.SQLFromTable =	"ENT_X_OPERATINGAS";
			
			this.TypeName = "EntityXOperatingAs";
		}
		public new EntityXOperatingAs this[int keyValue]{get{return base[keyValue] as EntityXOperatingAs;}}
		public new EntityXOperatingAs AddNew(){return base.AddNew() as EntityXOperatingAs;}
	}
}