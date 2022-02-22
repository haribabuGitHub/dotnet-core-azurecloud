namespace Claims.DataModel
{
    public class EntityXAddressesList:DataCollection
    {
        internal EntityXAddressesList(bool isLocked, Context context): base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ROW_ID"; //RMA-8753 nshah28(commenting "ADDRESS_ID" and introduce this)
            this.SQLFromTable = "ENTITY_X_ADDRESSES";
            this.TypeName = "EntityXAddresses";
		}
        public new EntityXAddresses this[int keyValue] { get { return base[keyValue] as EntityXAddresses; } }
        public new EntityXAddresses AddNew() { return base.AddNew() as EntityXAddresses; }
        public EntityXAddresses Add(EntityXAddresses obj) { return base.Add(obj) as EntityXAddresses; }
        public new EntityXAddresses Add(int keyValue) { return base.Add(keyValue) as EntityXAddresses; }
    }
}
