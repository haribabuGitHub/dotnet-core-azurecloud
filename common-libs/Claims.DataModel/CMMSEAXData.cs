namespace Claims.DataModel
{
    [Claims.DataModel.Summary("ENTITY_X_MMSEA","ENT_MMSEA_ROW_ID")]
   public class CmmseaXData:DataObject
    {
        #region Database Field List
        private readonly string[,] sFields ={
                                        {"EntMMSEARowID","ENT_MMSEA_ROW_ID"},
                                         {"EntityEID","ENTITY_ID"},
                                         {"MMSEAReporterID","MMSEA_REPRTER_TEXT"},
                                         {"MMSEAOfficeSiteID","MMSEA_OFE_STE_TEXT"},
                                         {"LineOfBusCode","LINE_OF_BUS_CODE"},
                                         {"MMSEATINEditFlag","MMSEA_TIN_EDT_FLAG"},
                                         {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                         {"AddedByUser","ADDED_BY_USER"},
                                         {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                         {"UpdatedByUser","UPDATED_BY_USER"},
                                         {"ScheduleCode","REPORT_SCHED_CODE"},
                                         {"SecondLobCode","SECOND_LOB_CODE"}, //Added Mits 20818
                                         {"RecoveryAgentName","RECOVERY_AGENT_NAME"},//Sbhatnagar21 for RMA 23302
                                         {"Address1","RECOVERY_AGENT_ADDR1"},
                                         {"Address2","RECOVERY_AGENT_ADDR2"},
                                         {"City","RECOVERY_AGENT_CITY"},
                                         {"State","RECOVERY_AGENT_STATE_ID"},
                                         {"MMSEAZip","RECOVERY_AGENT_ZIP_CODE"},
                                         {"MMSEATin","MMSEA_TIN_EDT_FLAG"},//sdesai31 JIRA 26424

                                 };
        public int EntMMSEARowID{get{return GetFieldInt("ENT_MMSEA_ROW_ID");}set{SetField("ENT_MMSEA_ROW_ID",value);}}
        public int EntityEID{get{return GetFieldInt("ENTITY_ID");}set{SetField("ENTITY_ID",value);}}
        public string MMSEAReporterID{get{return GetFieldString("MMSEA_REPRTER_TEXT");} set{SetField("MMSEA_REPRTER_TEXT",value);}}
        public string MMSEAOfficeSiteID{get{return GetFieldString("MMSEA_OFE_STE_TEXT");} set{SetField("MMSEA_OFE_STE_TEXT",value);}}
        public int LineOfBusCode{get{return GetFieldInt("LINE_OF_BUS_CODE");}set{SetField("LINE_OF_BUS_CODE",value);}}
        public int MMSEATINEditFlag{get{return GetFieldInt("MMSEA_TIN_EDT_FLAG");}set{SetField("MMSEA_TIN_EDT_FLAG",value);}}
        public string DttmRcdAdded{get{return GetFieldString("DTTM_RCD_ADDED");}set{SetField("DTTM_RCD_ADDED",value);}}
		public string DttmRcdLastUpd{get{return GetFieldString("DTTM_RCD_LAST_UPD");}set{SetField("DTTM_RCD_LAST_UPD",value);}}
		public string AddedByUser{get{return GetFieldString("ADDED_BY_USER");}set{SetField("ADDED_BY_USER",value);}}
        public string UpdatedByUser{get{return GetFieldString("UPDATED_BY_USER");}set {SetField("UPDATED_BY_USER",value);}}
        public int ScheduleCode { get { return GetFieldInt("REPORT_SCHED_CODE"); } set { SetField("REPORT_SCHED_CODE", value); } }
        public int SecondLobCode { get { return GetFieldInt("SECOND_LOB_CODE"); } set { SetField("SECOND_LOB_CODE", value); } } //Added Mits 20818
        public string RecoveryAgentName { get { return GetFieldString("RECOVERY_AGENT_NAME"); } set { SetField("RECOVERY_AGENT_NAME", value); } }
        public string Address1 { get { return GetFieldString("RECOVERY_AGENT_ADDR1"); } set { SetField("RECOVERY_AGENT_ADDR1", value); } }
        public string Address2 { get { return GetFieldString("RECOVERY_AGENT_ADDR2"); } set { SetField("RECOVERY_AGENT_ADDR2", value); } }
        public string City { get { return GetFieldString("RECOVERY_AGENT_CITY"); } set { SetField("RECOVERY_AGENT_CITY", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "STATES")]
        public int State { get { return GetFieldInt("RECOVERY_AGENT_STATE_ID"); } set { SetField("RECOVERY_AGENT_STATE_ID", value); } }
        public string MMSEAZip { get { return GetFieldString("RECOVERY_AGENT_ZIP_CODE"); } set { SetField("RECOVERY_AGENT_ZIP_CODE", value); } }
        public int MMSEATin{get{return GetFieldInt("MMSEA_TIN_EDT_FLAG");}set{SetField("MMSEA_TIN_EDT_FLAG",value);}}//sdesai31 JIRA26424
#endregion
        internal CmmseaXData(bool isLocked,Context context):base(isLocked,context)
        {
            this.Initialize();
        }
       new private void Initialize()
		{
			this.m_sTableName = "ENTITY_X_MMSEA";
			this.KeyFieldName = "ENT_MMSEA_ROW_ID";
			this.m_sFilterClause = "";
			base.InitFields(sFields);
			this.m_sParentClassName = "ENTITY";
			base.Initialize();
		}
    }
}