using System;

namespace Claims.DataModel
{
    /// <summary>
    /// StopPayHistList Class.
    /// </summary>
    public class StopPayHistList : DataCollection
    {
        internal StopPayHistList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "STOP_PAY_ROW_ID";
            this.SQLFromTable = "STOP_PAY_HIST";
			
            this.TypeName = "StopPayHist";
		}
        public new StopPayHist this[int keyValue] { get { return base[keyValue] as StopPayHist; } }
        public new StopPayHist AddNew() { return base.AddNew() as StopPayHist; }
        public StopPayHist Add(ClaimStatusHist obj) { return base.Add(obj) as StopPayHist; }
        public new StopPayHist Add(int keyValue) { return base.Add(keyValue) as StopPayHist; }
        public StopPayHist LastStatusChange()
		{
			//BSB "fake SQL filter  1=0" may not have been set yet.
			// Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(STOP_PAY_ROW_ID) FROM STOP_PAY_HIST ";
			if(this.SQLFilter =="")
				this.SQLFilter = " 1=0 ";
			SQL += "WHERE " +  this.SQLFilter;
			int lastChangeId = Context.DbConnLookup.ExecuteInt(SQL);
			if(lastChangeId==0 && this.Count!=0)//Try to get "In Memory Only" item if available.
				foreach(object iKey in this.m_keySet.Keys)
					lastChangeId=Math.Min((int)iKey,lastChangeId);
			return this[lastChangeId];
		}
    }
}
