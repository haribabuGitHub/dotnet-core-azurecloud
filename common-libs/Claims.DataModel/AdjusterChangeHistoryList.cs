using System;

namespace Claims.DataModel
{
    /// <summary>
    /// Instance for adjuster history list.
    /// </summary>
    public class AdjusterChangeHistoryList : DataCollection
    {
        internal AdjusterChangeHistoryList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ADJ_HIST_ROW_ID";
            this.SQLFromTable = "ADJUSTER_CHANGE_HISTORY";
            this.TypeName = "AdjusterChangeHistory";
        }

        /// <summary>
        /// Adjuster Status History
        /// </summary>
        public new AdjusterChangeHistory this[int keyValue] { get { return base[keyValue] as AdjusterChangeHistory; } }

        /// <summary>
        /// Add New
        /// </summary>
        public new AdjusterChangeHistory AddNew() { return base.AddNew() as AdjusterChangeHistory; }

        /// <summary>
        /// The add
        /// </summary>
        public AdjusterChangeHistory Add(AdjusterChangeHistory obj) { return base.Add(obj) as AdjusterChangeHistory; }

        /// <summary>
        /// Add
        /// </summary>
        public new AdjusterChangeHistory Add(int keyValue) { return base.Add(keyValue) as AdjusterChangeHistory; }

        /// <summary>
        /// Last Status Change
        /// </summary>
        public AdjusterChangeHistory LastStatusChange()
        {
            string SQL = "SELECT MAX(ADJ_HIST_ROW_ID) FROM ADJUSTER_CHANGE_HISTORY ";
            if (this.SQLFilter == "")
                this.SQLFilter = " 1=0 ";
            SQL += "WHERE " + this.SQLFilter;
            int lastChangeId = Context.DbConnLookup.ExecuteInt(SQL);
            if (lastChangeId == 0 && this.Count != 0)
                foreach (object iKey in this.m_keySet.Keys)
                    lastChangeId = Math.Min((int)iKey, lastChangeId);
            return this[lastChangeId];
        }
    }
}