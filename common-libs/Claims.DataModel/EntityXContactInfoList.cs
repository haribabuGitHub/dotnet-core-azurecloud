namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXContactInfoList.
    /// </summary>
    public class EntityXContactInfoList : DataCollection
	{
		internal EntityXContactInfoList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CONTACT_ID";
			this.SQLFromTable =	"ENT_X_CONTACTINFO";
			
			this.TypeName = "EntityXContactInfo";
		}
		public new EntityXContactInfo this[int keyValue]{get{return base[keyValue] as EntityXContactInfo;}}
		public new EntityXContactInfo AddNew(){return base.AddNew() as EntityXContactInfo;}
	}
}