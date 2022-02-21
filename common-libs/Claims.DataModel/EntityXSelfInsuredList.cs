namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXSelfInsuredList.
    /// </summary>
    public class EntityXSelfInsuredList : DataCollection
	{
		internal EntityXSelfInsuredList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"SI_ROW_ID";
			this.SQLFromTable =	"ENTITY_X_SELFINSUR";
			
			this.TypeName = "EntityXSelfInsured";
		}
		public new EntityXSelfInsured this[int keyValue]{get{return base[keyValue] as EntityXSelfInsured;}}
		public new EntityXSelfInsured AddNew(){return base.AddNew() as EntityXSelfInsured;}
	}
}