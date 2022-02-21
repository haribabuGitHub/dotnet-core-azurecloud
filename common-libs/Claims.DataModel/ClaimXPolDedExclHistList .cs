using System;

namespace Claims.DataModel
{
    public class ClaimXPolDedExclHistList : DataCollection
    {
        internal ClaimXPolDedExclHistList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CLM_X_POL_DED_EXCL_HIST_ID";
            this.SQLFromTable = "CLAIM_X_POL_DED_EXCLUSION_HIST";

            this.TypeName = "ClaimXPolDedExclHist";
		}

        public new ClaimXPolDedExclHist this[int keyValue] { get { return base[keyValue] as ClaimXPolDedExclHist; } }
        public new ClaimXPolDedExclHist AddNew() { return base.AddNew() as ClaimXPolDedExclHist; }
        public ClaimXPolDedExclHist Add(ClaimXPolDedExclHist obj) { return base.Add(obj) as ClaimXPolDedExclHist; }
        public new ClaimXPolDedExclHist Add(int keyValue) { return base.Add(keyValue) as ClaimXPolDedExclHist; }



        internal ClaimXPolDedExclHist LastStatusChange()
        {
            //BSB "fake SQL filter  1=0" may not have been set yet.
            // Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(CLM_X_POL_DED_HIST_ID) FROM CLAIM_X_POL_DED_EXCLUSION_HIST ";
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
