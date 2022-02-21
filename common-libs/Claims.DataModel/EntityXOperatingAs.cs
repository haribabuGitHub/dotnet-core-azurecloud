namespace Claims.DataModel
{
	/// <summary>
	/// Summary description for EntityXOperatingAs.
	/// </summary>
	[Claims.DataModel.Summary("ENT_X_OPERATINGAS","OPERATING_ID", "OperatingAs")]
	public class EntityXOperatingAs : DataObject
	{
		#region Database Field List
		private readonly string[,] sFields = {
										{"OperatingId","OPERATING_ID"},
									   {"EntityId","ENTITY_ID"},
									   {"OperatingAs","OPERATING_AS"},
									   {"Initials","INITIALS"},
		};
		public int  OperatingId{get{  return GetFieldInt("OPERATING_ID");}set{ SetField("OPERATING_ID",value);}}
		public int EntityId{get{ return GetFieldInt("ENTITY_ID");}set{SetField("ENTITY_ID",value);}}
		public string OperatingAs{get{ return GetFieldString("OPERATING_AS");}set{SetField("OPERATING_AS",value);}}
		public string Initials{get{ return GetFieldString("INITIALS");}set{SetField("INITIALS",value);}}
		// MITS 9079
		//public string Initial{get{ return GetFieldString("INITIAL");}set{SetField("INITIAL",value);}}
		#endregion

		internal EntityXOperatingAs(bool isLocked,Context context):base(isLocked, context)
		{
			this.Initialize();
		}
		
		new private void Initialize()
		{
			this.m_sTableName = "ENT_X_OPERATINGAS";
			this.KeyFieldName = "OPERATING_ID";
			this.m_sFilterClause = "";
			base.InitFields(sFields);
			this.m_sParentClassName = "Entity";
			base.Initialize();
		}
	}
}