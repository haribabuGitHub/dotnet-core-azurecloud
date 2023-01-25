namespace Claims.Scheduler.HistoryTrackingScheduler.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Table class
    /// </summary>
    internal class Table
    {
        public Table(string sTableName, int iTableId, bool bCDCEnabled, bool bCreatedFlag, AppGlobal global)
        {
            this.TableName = sTableName;
            this.TableId = iTableId;
            this.IsCDCEnabled = bCDCEnabled;
            this.IsTableCreated = bCreatedFlag;
            this.ColoumnList = Common.GetColoumnList(this.TableId, global);
        }

        internal string TableName { get; set; }
        internal int TableId { get; set; } = 0;
        internal bool IsCDCEnabled { get; set; } = false;
        internal bool IsTableCreated { get; set; } = false;
        internal List<ColoumnDetails> ColoumnList { get; set; } = null;
    }
}
