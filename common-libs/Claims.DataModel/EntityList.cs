namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forEmpXViolationList.
    /// </summary>
    public class EntityList : DataCollection
	{
		internal EntityList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"ENTITY_ID";
			this.SQLFromTable =	"ENTITY";
			
			this.TypeName = "Entity";
		}
		public new Entity this[int keyValue]{get{return base[keyValue] as Entity;}}
		public new Entity AddNew(){return base.AddNew() as Entity;}
		public  Entity Add(Entity obj){return base.Add(obj) as Entity;}
		public new Entity Add(int keyValue){return base.Add(keyValue) as Entity;}
	}
}