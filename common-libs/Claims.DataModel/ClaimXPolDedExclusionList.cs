using System;

namespace Claims.DataModel
{
    public class ClaimXPolDedExclusionList:DataCollection
    {
        internal ClaimXPolDedExclusionList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "CLM_X_POL_EXCL_ID";
            this.SQLFromTable = "CLAIM_X_POL_DED_EXCLUSION";

            this.TypeName = "ClaimXPolDedExclusion";
		}

        public new ClaimXPolDedExclusion this[int keyValue] { get { return base[keyValue] as ClaimXPolDedExclusion; } }
        public new ClaimXPolDedExclusion AddNew() { return base.AddNew() as ClaimXPolDedExclusion; }
        public ClaimXPolDedExclusion Add(ClaimXPolDedExclusion obj) { return base.Add(obj) as ClaimXPolDedExclusion; }
        public new ClaimXPolDedExclusion Add(int keyValue) { return base.Add(keyValue) as ClaimXPolDedExclusion; }

        public ClaimXPolDedExclusion LastStatusChange()
        {
            //BSB "fake SQL filter  1=0" may not have been set yet.
            // Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(CLM_X_POL_EXCL_ID) FROM CLAIM_X_POL_DED_EXCLUSION ";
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
