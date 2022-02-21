namespace Claims.DataModel
{
	/// <summary>
	/// Summary description for AdjudicationXDesigneeList.
	/// </summary>
	public class AdjudicationXDesigneeList : DataCollection
	{
		internal AdjudicationXDesigneeList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn = "DESIGNEE_ROW_ID";
			this.SQLFromTable = "ADJUDICATION_X_DESIGNEE";
			
			this.TypeName = "AdjudicationXDesignee";
		}
		
        public new AdjudicationXDesignee this[int keyValue]{get{return base[keyValue] as AdjudicationXDesignee; }}
		
        public new AdjudicationXDesignee AddNew(){return base.AddNew() as AdjudicationXDesignee; }
		
        public AdjudicationXDesignee Add(AdjudicationXDesignee obj){return base.Add(obj) as AdjudicationXDesignee; }
		
        public new AdjudicationXDesignee Add(int keyValue){return base.Add(keyValue) as AdjudicationXDesignee; }

        internal void SetDesigneeObject(int keyValue, AdjudicationXDesignee objAdjudicationXDesignee){base.m_keySet[keyValue]= objAdjudicationXDesignee; }		
	}
}