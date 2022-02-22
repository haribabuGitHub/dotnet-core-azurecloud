namespace Claims.DataModel
{
    [Claims.DataModel.Summary("PS_DOWNLOAD_DATA_XML", "PS_ROW_ID")]
    public class PsDownloadXmlData : DataObject
    {

        public const string ParentKeyFieldName = "TABLE_ROW_ID";
        public const string ParentNameFieldName = "TABLE_ID";
        private readonly string[,] sFields = {
                                             {"PsRowID",   "PS_ROW_ID"},
                                        {"TableID"  ,   "TABLE_ID"},
                                        {"TableRowID"    ,  "TABLE_ROW_ID"},
                                        {"DttmRcdLastUpd",  "DTTM_RCD_LAST_UPD"},
                                        {"DttmRcdAdded"   ,     "DTTM_RCD_ADDED"},
                                        {"UpdatedByUser"  ,     "UPDATED_BY_USER"},
                                        {"AddedByUser"   ,  "ADDED_BY_USER"},
                                        {"AcordXML"     ,  "ACORD_XML"},
                                        {"PolicySystemID" , "POLICY_SYSTEM_ID"}
                                    };


        public int PsRowID { get { return GetFieldInt("PS_ROW_ID"); } set { SetField("PS_ROW_ID", value); } }
        public int TableID { get { return GetFieldInt("TABLE_ID"); } set { SetField("TABLE_ID", value); } }
        public int TableRowID { get { return GetFieldInt("TABLE_ROW_ID"); } set { SetField("TABLE_ROW_ID", value); } }

        public string AcordXML { get { return GetFieldString("ACORD_XML"); } set { SetField("ACORD_XML", value); } }

        public int PolicySystemID { get { return GetFieldInt("POLICY_SYSTEM_ID"); } set { SetField("POLICY_SYSTEM_ID", value); } }

        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }




        internal PsDownloadXmlData(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "PS_DOWNLOAD_DATA_XML";
            this.KeyFieldName = "PS_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
    }
}