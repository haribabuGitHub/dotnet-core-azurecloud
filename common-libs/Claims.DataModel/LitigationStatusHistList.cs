using System;
namespace Claims.DataModel
{
    ///************************************************************** 
    ///* $File				: LitigationStatusHistList.cs
    ///* $Revision			: 1.0.0.0 
    ///* $Creation Date		: 08/05/2008
    ///* $Author			: Saurav Mahajan
    ///***************************************************************

    /// <summary>
    /// Summary description for LitigationStatusHistList.--retrofit MITS 33149
    /// </summary>
    public class LitigationStatusHistList : DataCollection
    {
        internal LitigationStatusHistList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "LIT_STATUS_ROW_ID";
            this.SQLFromTable = "LIT_STATUS_HIST";
            this.TypeName = "LitigationStatusHist";
        }
        public new LitigationStatusHist this[int keyValue] { get { return base[keyValue] as LitigationStatusHist; } }
        public new LitigationStatusHist AddNew() { return base.AddNew() as LitigationStatusHist; }
        public LitigationStatusHist Add(LitigationStatusHist obj) { return base.Add(obj) as LitigationStatusHist; }
        public new LitigationStatusHist Add(int keyValue) { return base.Add(keyValue) as LitigationStatusHist; }
        public LitigationStatusHist LastStatusChange()
        {
            //BSB "fake SQL filter  1=0" may not have been set yet.
            // Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(LIT_STATUS_ROW_ID) FROM LIT_STATUS_HIST ";
            if (this.SQLFilter == "")
                this.SQLFilter = " 1=0 ";
            SQL += "WHERE " + this.SQLFilter;
            int lastChangeId = Context.DbConnLookup.ExecuteInt(SQL);
            if (lastChangeId == 0 && this.Count != 0)//Try to get "In Memory Only" item if available.
                foreach (object iKey in this.m_keySet.Keys)
                    lastChangeId = Math.Min((int)iKey, lastChangeId);
            return this[lastChangeId];
        }
    }
}