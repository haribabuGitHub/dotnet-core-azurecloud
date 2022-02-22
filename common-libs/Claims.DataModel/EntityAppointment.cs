using System;
using Claims.Common;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("EHC_APPOINTMENT", "APP_ID")]
    public class EntityAppointment : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {   {"AppId","APP_ID"},
                                        {"EmpEid","EMP_EID"},
                                        {"AppStartDate","APP_START_DATE"},
                                        {"AppStartTime","APP_START_TIME"},
                                        {"AppEndDate","APP_END_DATE"},
                                        {"AppEndTime","APP_END_TIME"},
                                        {"AppLocation","APP_LOCATION"},
                                        {"AppBody","APP_BODY"},
                                        {"AppFromEmailAdd","APP_FROM_EMAIL_ADD"},
                                        {"AppToEmailAdd","APP_TO_EMAIL_ADD"},
                                        {"AppCcEmailAdd","APP_CC_EMAIL_ADD"},
                                        {"AppStatusCode","APP_STATUS_CODE"},
                                        {"AppRemindDays","APP_REMIND_DAYS"},
                                        {"RemSentFlag","REM_SENT_FLAG"},
                                        {"LastRemDate","LAST_REM_DATE"},
                                        {"EmailNotifyFlag","EMAIL_NOTIFY_FLAG" },
                                        {"Uid","USER_ID"},
                                        {"AppPrevLocation","APP_PREV_LOCATION"},
                                        {"AppPrevStartDate","APP_PREV_START_DATE"},
                                        {"AppPrevStartTime","APP_PREV_START_TIME"},
                                        {"AppPrevEndDate","APP_PREV_END_DATE"},
                                        {"AppPrevEndTime","APP_PREV_END_TIME"},
                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                        {"AddedByUser", "ADDED_BY_USER"},
                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                   };
        #endregion

        public int AppId { get { return GetFieldInt("APP_ID"); } set { SetField("APP_ID", value); } }
        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }
        public string AppStartDate { get { return GetFieldString("APP_START_DATE"); } set { SetField("APP_START_DATE", Conversion.GetDate(value)); } }
        public string AppStartTime { get { return GetFieldString("APP_START_TIME"); } set { SetField("APP_START_TIME", Conversion.GetTime(value)); } }
        public string AppEndDate { get { return GetFieldString("APP_END_DATE"); } set { SetField("APP_END_DATE", Conversion.GetDate(value)); } }
        public string AppEndTime { get { return GetFieldString("APP_END_TIME"); } set { SetField("APP_END_TIME", Conversion.GetTime(value)); } }
        public string AppLocation { get { return GetFieldString("APP_LOCATION"); } set { SetField("APP_LOCATION", value); } }
        //public string AppSubject { get { return GetFieldString("APP_SUBJECT"); } set { SetField("APP_SUBJECT", value); } }
        public string AppBody { get { return GetFieldString("APP_BODY"); } set { SetField("APP_BODY", value); } }
        public string AppFromEmailAdd { get { return GetFieldString("APP_FROM_EMAIL_ADD"); } set { SetField("APP_FROM_EMAIL_ADD", value); } }
        public string AppToEmailAdd { get { return GetFieldString("APP_TO_EMAIL_ADD"); } set { SetField("APP_TO_EMAIL_ADD", value); } }
        public string AppCcEmailAdd { get { return GetFieldString("APP_CC_EMAIL_ADD"); } set { SetField("APP_CC_EMAIL_ADD", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "EHC_APP_STATUS")]
        public int AppStatusCode { get { return GetFieldInt("APP_STATUS_CODE"); } set { SetField("APP_STATUS_CODE", value); } }

        public int AppRemindDays { get { return GetFieldInt("APP_REMIND_DAYS"); } set { SetField("APP_REMIND_DAYS", value); } }
        public bool RemSentFlag { get { return GetFieldBool("REM_SENT_FLAG"); } set { SetField("REM_SENT_FLAG", value); } }
        public string LastRemDate { get { return GetFieldString("LAST_REM_DATE"); } set { SetField("LAST_REM_DATE", Conversion.GetDate(value)); } }
        public bool EmailNotifyFlag { get { return GetFieldBool("EMAIL_NOTIFY_FLAG"); } set { SetField("EMAIL_NOTIFY_FLAG", value); } }
        public string Uid { get { return GetFieldString("USER_ID"); } set { SetField("USER_ID", value); } }

        public string AppPrevLocation { get { return GetFieldString("APP_PREV_LOCATION"); } set { SetField("APP_PREV_LOCATION", value); } }
        public string AppPrevStartDate { get { return GetFieldString("APP_PREV_START_DATE"); } set { SetField("APP_PREV_START_DATE", Conversion.GetDate(value)); } }
        public string AppPrevStartTime { get { return GetFieldString("APP_PREV_START_TIME"); } set { SetField("APP_PREV_START_TIME", Conversion.GetTime(value)); } }
        public string AppPrevEndDate { get { return GetFieldString("APP_PREV_END_DATE"); } set { SetField("APP_PREV_END_DATE", Conversion.GetDate(value)); } }
        public string AppPrevEndTime { get { return GetFieldString("APP_PREV_END_TIME"); } set { SetField("APP_PREV_END_TIME", Conversion.GetTime(value)); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }


        internal EntityAppointment(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }

        new private void Initialize()
        {
            this.m_sTableName = "EHC_APPOINTMENT";
            this.KeyFieldName = "APP_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }

        internal override string OnBuildDeleteSQL()
        {
            int AppCancelCode = Context.LocalCache.GetCodeId("4", "EHC_APP_STATUS");
            return string.Format("UPDATE EHC_APPOINTMENT SET APP_STATUS_CODE = {0}, DTTM_RCD_LAST_UPD= '{1}', UPDATED_BY_USER='{2}' WHERE APP_ID = {3}", AppCancelCode, Common.Conversion.ToDbDateTime(DateTime.Now), Context.RMUser.LoginName, AppId);
        }
    }
}