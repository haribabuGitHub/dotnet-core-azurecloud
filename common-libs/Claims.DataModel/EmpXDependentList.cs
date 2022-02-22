namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forEmpXDependentList.
	/// </summary>
	public class EmpXDependentList : DataCollection
	{
		internal EmpXDependentList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"EMP_DEP_ROW_ID";
			this.SQLFromTable =	"EMP_X_DEPENDENT";
			this.TypeName = "EmpXDependent";
		}
		public new EmpXDependent this[int keyValue]{get{return base[keyValue] as EmpXDependent;}}
		public new EmpXDependent AddNew(){return base.AddNew() as EmpXDependent;}
		public  EmpXDependent Add(EmpXDependent obj){return base.Add(obj) as EmpXDependent;}
		public new EmpXDependent Add(int keyValue){return base.Add(keyValue) as EmpXDependent;}
	}
}