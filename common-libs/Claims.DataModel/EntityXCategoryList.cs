namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXCategoryList.
    /// Created by avipinsrivas : Entity Category Enhancement JIRA - 15103
    /// </summary>
    public class EntityXCategoryList : DataCollection
    {
        internal EntityXCategoryList(bool isLocked, Context context)
            : base(isLocked, context)
           
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CATEGORY_X_ROW_ID";
            this.SQLFromTable = "ENTITY_X_CATEGORY";
            //			this.SQLFilter =				
            this.TypeName = "EntityXCategory";
        }
        public new EntityXCategory this[int keyValue] { get { return base[keyValue] as EntityXCategory; } }
        public new EntityXCategory AddNew() { return base.AddNew() as EntityXCategory; }
    }
}
