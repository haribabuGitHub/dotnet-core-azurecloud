namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forEmpXViolationList.
    /// </summary>
    public class EmpXViolationList : DataCollection
	{
		internal EmpXViolationList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"VIOLATION_ID";
			this.SQLFromTable =	"EMP_X_VIOLATION";
			this.TypeName = "EmpXViolation";
		}
		public new EmpXViolation this[int keyValue]{get{return base[keyValue] as EmpXViolation;}}
		public new EmpXViolation AddNew(){return base.AddNew() as EmpXViolation;}
		public  EmpXViolation Add(EmpXViolation obj){return base.Add(obj) as EmpXViolation;}
		public new EmpXViolation Add(int keyValue){return base.Add(keyValue) as EmpXViolation;}
	}
}