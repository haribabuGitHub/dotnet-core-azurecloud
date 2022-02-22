using System;
namespace Claims.DataModel
{

    /// <summary>
    /// Summary description for MediationStatusHistList.--retrofit MITS 33149
    /// </summary>
    public class MediationStatusHistList : DataCollection
    {
        internal MediationStatusHistList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "MED_STATUS_ROW_ID";
            this.SQLFromTable = "MED_STATUS_HIST";
            this.TypeName = "MediationStatusHist";
        }
        public new MediationStatusHist this[int keyValue] { get { return base[keyValue] as MediationStatusHist; } }
        public new MediationStatusHist AddNew() { return base.AddNew() as MediationStatusHist; }
        public MediationStatusHist Add(MediationStatusHist obj) { return base.Add(obj) as MediationStatusHist; }
        public new MediationStatusHist Add(int keyValue) { return base.Add(keyValue) as MediationStatusHist; }
        public MediationStatusHist LastStatusChange()
        {
            //BSB "fake SQL filter  1=0" may not have been set yet.
            // Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
            string SQL = "SELECT MAX(MED_STATUS_ROW_ID) FROM MED_STATUS_HIST ";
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