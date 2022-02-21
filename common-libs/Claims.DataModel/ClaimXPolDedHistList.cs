using System;

namespace Claims.DataModel
{
    public class ClaimXPolDedHistList:DataCollection
    {
        internal ClaimXPolDedHistList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CLM_X_POL_DED_HIST_ID";
            this.SQLFromTable = "CLAIM_X_POL_DED_HIST";
			
            this.TypeName = "ClaimXPolDedHist";
		}

        public new ClaimXPolDedHist this[int keyValue] { get { return base[keyValue] as ClaimXPolDedHist; } }
        public new ClaimXPolDedHist AddNew() { return base.AddNew() as ClaimXPolDedHist; }
        public ClaimXPolDedHist Add(ClaimXPolDedHist obj) { return base.Add(obj) as ClaimXPolDedHist; }
        public new ClaimXPolDedHist Add(int keyValue) { return base.Add(keyValue) as ClaimXPolDedHist; }

        public ClaimXPolDedHist LastStatusChange()
        {
            //BSB "fake SQL filter  1=0" may not have been set yet.
            // Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(CLM_X_POL_DED_HIST_ID) FROM CLAIM_X_POL_DED_HIST ";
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
