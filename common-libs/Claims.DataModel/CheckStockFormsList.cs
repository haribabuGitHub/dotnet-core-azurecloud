namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for CheckStockFormsList.
    /// </summary>
    public class CheckStockFormsList : DataCollection
	{
		internal CheckStockFormsList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"FORM_ROW_ID";
			this.SQLFromTable =	"CHECK_STOCK_FORMS";
			this.TypeName = "CheckStockForms";
		}
		public new CheckStockForms this[int keyValue]{get{return base[keyValue] as CheckStockForms;}}
		public new CheckStockForms AddNew(){return base.AddNew() as CheckStockForms;}
		public  CheckStockForms Add(CheckStockForms obj){return base.Add(obj) as CheckStockForms;}
		public new CheckStockForms Add(int keyValue){return base.Add(keyValue) as CheckStockForms;}
	}
}