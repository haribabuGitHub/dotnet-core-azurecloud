using Claims.Db;
using System;
using System.Text;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("INJ_X_ILNS_X_BP", "ROW_ID")]
    public class BodyInjuryIllness : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"RowId", "ROW_ID"},
														{"ParentTableName", "PARENT_TABLE_NAME"},                                                       
														{"ParentTableId", "PARENT_TABLE_ID"},
														{"InjuryCode", "INJURY_CODE"},
														{"IllnessCode", "ILLNESS_CODE"},
                                                        {"BodyPartCode", "BODY_PART_CODE"},
                                                        {"Compensable", "COMPENSABLE"},
                                                        {"PremDisabilityFlg", "PREM_DISABILITY_FLAG"},
                                                        {"DisabilityPercent", "DISABILITY_PERCENT"}
									};

        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }
        public string ParentTableName { get { return GetFieldString("PARENT_TABLE_NAME"); } set { SetField("PARENT_TABLE_NAME", value); } }
        public int ParentTableId { get { return GetFieldInt("PARENT_TABLE_ID"); } set { SetField("PARENT_TABLE_ID", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "INJURY_TYPE")]
        public int InjuryCode { get { return GetFieldInt("INJURY_CODE"); } set { SetField("INJURY_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ILLNESS_TYPE")]
        public int IllnessCode { get { return GetFieldInt("ILLNESS_CODE"); } set { SetField("ILLNESS_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "BODY_PART_CODE")]
        public int BodyPartCode { get { return GetFieldInt("BODY_PART_CODE"); } set { SetField("BODY_PART_CODE", value); } }
        public bool Compensable { get { return GetFieldBool("COMPENSABLE"); } set { SetField("COMPENSABLE", value); } }
        public bool PremDisabilityFlg { get { return GetFieldBool("PREM_DISABILITY_FLAG"); } set { SetField("PREM_DISABILITY_FLAG", value); } }
        public double DisabilityPercent { get { return GetFieldDouble("DISABILITY_PERCENT"); } set { SetField("DISABILITY_PERCENT", value); } }
        public string ParentFormName { get; set; }
        #endregion

        internal BodyInjuryIllness(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        public int GetDisabilityTypeCode(int id, string parentFormName)
        {
            int disablityTypeCode = 0;
            StringBuilder sbSQL = new StringBuilder();
            if (parentFormName.Equals("claimants"))
            {
                sbSQL.AppendFormat("SELECT DISABILITY_CODE FROM CLAIMANT WHERE CLAIMANT_ROW_ID = " + id.ToString());
            }
            else if (parentFormName.ToLower().Equals("piemployee"))
            {
                sbSQL.AppendFormat("SELECT DISABILITY_CODE FROM PERSON_INVOLVED WHERE PI_ROW_ID = " + id.ToString());
            }

            using (DbReader objReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sbSQL.ToString()))
            {
                while (objReader.Read())
                {
                    if (objReader.GetValue("DISABILITY_CODE") != DBNull.Value)
                    {
                        disablityTypeCode = objReader.GetInt32("DISABILITY_CODE");
                    }
                }
            }

            return disablityTypeCode;
        }

        new private void Initialize()
        {
            this.m_sTableName = "INJ_X_ILNS_X_BP";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.Initialize();
        }
    }
}