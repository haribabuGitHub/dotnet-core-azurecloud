namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forClientLimitsList.
    /// </summary>
    public class ClientLimitsList : DataCollection
	{
		internal ClientLimitsList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CLIENT_LIMITS_ROWID";
			this.SQLFromTable =	"CLIENT_LIMITS";
			this.TypeName = "ClientLimits";
		}
		public new ClientLimits this[int keyValue]{get{return base[keyValue] as ClientLimits;}}
		public new ClientLimits AddNew(){return base.AddNew() as ClientLimits;}
		public  ClientLimits Add(ClientLimits obj){return base.Add(obj) as ClientLimits;}
		public new ClientLimits Add(int keyValue){return base.Add(keyValue) as ClientLimits;}
		
	}
}