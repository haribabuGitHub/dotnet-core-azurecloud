namespace Claims.DataModel
{
    using System;
    /// <summary>
    /// Summary description forClaimStatusHistList.
    /// </summary>
    public class ClaimTypeHistList : DataCollection
    {
        internal ClaimTypeHistList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CLM_TYPE_ROW_ID";
            this.SQLFromTable = "CLAIM_TYPE_HIST";
            this.TypeName = "ClaimTypeHist";
        }
        public new ClaimTypeHist this[int keyValue] { get { return base[keyValue] as ClaimTypeHist; } }
        public new ClaimTypeHist AddNew() { return base.AddNew() as ClaimTypeHist; }
        public ClaimTypeHist Add(ClaimTypeHist obj) { return base.Add(obj) as ClaimTypeHist; }
        public new ClaimTypeHist Add(int keyValue) { return base.Add(keyValue) as ClaimTypeHist; }
        public ClaimTypeHist LastStatusChange()
        {
            string SQL = "SELECT MAX(CLM_TYPE_ROW_ID) FROM CLAIM_TYPE_HIST ";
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