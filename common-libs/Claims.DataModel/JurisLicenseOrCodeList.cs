namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for JurisAndLicenseCodesList.
    /// </summary>
    public class JurisLicenseOrCodeList : DataCollection
	{
		internal JurisLicenseOrCodeList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"TABLE_ROW_ID";
			this.SQLFromTable =	"ENTITY_X_CODELICEN";
			this.TypeName = "JurisLicenseOrCode";
		}
		
		public new JurisLicenseOrCode this[int keyValue]{get{return base[keyValue] as JurisLicenseOrCode;}}
		public new JurisLicenseOrCode AddNew(){return base.AddNew() as JurisLicenseOrCode;}
		public  JurisLicenseOrCode Add(JurisLicenseOrCode obj){return base.Add(obj) as JurisLicenseOrCode;}
		public new JurisLicenseOrCode Add(int keyValue){return base.Add(keyValue) as JurisLicenseOrCode;}
	}
}