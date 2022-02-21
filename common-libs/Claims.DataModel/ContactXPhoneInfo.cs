using Newtonsoft.Json;
namespace Claims.DataModel
{
    [Claims.DataModel.Summary("CONTACT_X_PHONEINFO", "PHONE_ID")]
    public class ContactXPhoneInfo : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields ={


{ "PrimaryFlag","PRIMARY_FLAG" },
{ "PhoneCode","PHONE_CODE" },
{"PhoneId", "PHONE_ID" },
{ "AddedByUser","ADDED_BY_USER"},
{ "DttmRcdUpdated","DTTM_RCD_UPDATED" },
{ "UpdatedByUser","UPDATED_BY_USER" },
{ "ContInfoRowId","CONTACT_ID" },
                {"PhoneNo","PHONE_NO" }
                                 };
        public int ContInfoRowId { get { return GetFieldInt("CONTACT_ID"); } set { SetField("CONTACT_ID", value); } }
        public int PhoneId { get { return GetFieldInt("PHONE_ID"); } set { SetField("PHONE_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PHONES_CODES")]
        public int PhoneCode { get { return GetFieldInt("PHONE_CODE"); } set { SetField("PHONE_CODE", value); } }
        //public string PhoneCode { get { return GetCodeField("PHONE_CODE", "PHONES_CODES"); } set { SetCodeField("PHONE_CODE", "PHONES_CODES", value); } }
        public string PhoneNo { get { return GetFieldString("PHONE_NO"); } set { SetField("PHONE_NO", value); } }
        public int PrimaryFlag { get { return GetFieldInt("PRIMARY_FLAG"); } set { SetField("PRIMARY_FLAG", value); } }

        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        [JsonIgnore]
        public string DttmRcdUpdated { get { return GetFieldString("DTTM_RCD_UPDATED"); } set { SetField("DTTM_RCD_UPDATED", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        

        #endregion

        internal ContactXPhoneInfo(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        

        new private void Initialize()
        {
            this.m_sTableName = "CONTACT_X_PHONEINFO";
            this.KeyFieldName = "PHONE_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "EntityXContactInfo";
            base.Initialize();
        }
    }
}