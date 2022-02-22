namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXEntityIDTypeList.
    /// </summary>
    public class EntityXEntityIDTypeList : DataCollection
    {
        internal EntityXEntityIDTypeList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ID_NUM_ROW_ID";
            this.SQLFromTable = "ENT_ID_TYPE";
            this.TypeName = "EntityXEntityIDType";
        }
        public new EntityXEntityIDType this[int keyValue] { get { return base[keyValue] as EntityXEntityIDType; } }
        public new EntityXEntityIDType AddNew() { return base.AddNew() as EntityXEntityIDType; }
    }
}
