namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forCmXMedmgtsavingsList.
    /// </summary>
    public class CmXMedmgtsavingsList : DataCollection
	{
		internal CmXMedmgtsavingsList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CMMS_ROW_ID";
			this.SQLFromTable =	"CM_X_MEDMGTSAVINGS";
			this.TypeName = "CmXMedmgtsavings";
		}
		public new CmXMedmgtsavings this[int keyValue]{get{return base[keyValue] as CmXMedmgtsavings;}}
		public new CmXMedmgtsavings AddNew(){return base.AddNew() as CmXMedmgtsavings;}
		public  CmXMedmgtsavings Add(CmXMedmgtsavings obj){return base.Add(obj) as CmXMedmgtsavings;}
		public new CmXMedmgtsavings Add(int keyValue){return base.Add(keyValue) as CmXMedmgtsavings;}
	}
}