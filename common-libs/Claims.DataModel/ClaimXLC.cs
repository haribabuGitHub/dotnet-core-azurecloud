using System;
using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    /// <summary>
    /// Claim LC Child DataModel
    /// </summary>
    [Claims.DataModel.Summary("CLAIM_X_LC", "ROW_ID")]
    public class ClaimXLc : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"RowId", "ROW_ID"},
														{"ClaimId", "CLAIM_ID"},
														{"ClaimGrossAmount", "CLAIM_GROSS_AMOUNT"},
                                                        {"ClaimNetAmount", "CLAIM_NET_AMOUNT"},
                                                        {"ClaimRemainingBalance", "CLAIM_REMAINING_BALANCE"},
                                                        {"ProcessingSiteCode", "PROCESSING_SITE"},
                                                        {"MannerOfDeath", "MANNER_OF_DEATH"},
                                                        {"SpecialEventCode","SPECIAL_EVENT"},
                                                        {"BeneficiaryName", "BENEFICIARY_NAME"},
                                                        {"AdditionalPolicies", "ADDITIONAL_POLICIES"},
                                                        {"EstateProbatedCode","ESTATE_PROBATED"},
                                                        {"DeceasedMaritalStatusCode","DECEASED_MARITAL_STATUS"},
                                                        {"SpouseLivingCode","SPOUSE_LIVING"},
                                                        {"SpouseName", "SPOUSE_NAME"},
                                                        {"SpouseDod", "SPOUSE_D0D"},
                                                        {"BenKnownByFlag","BEN_KNOWN_BY_FLAG"},
                                                        {"POEClaimFlag","POE_CLAIM_FLAG"},
                                                        {"DeceasedChildren", "DECEASED_CHILD_NAME"},
                                                        {"NotificationComments", "NOTIFICATION_COMMENTS"},
                                                        {"DttmRcdAdded","DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser","ADDED_BY_USER"},
                                                        {"UpdatedByUser","UPDATED_BY_USER"}
        };
        #endregion
        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }        
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        public double ClaimGrossAmount { get { return GetFieldDouble("CLAIM_GROSS_AMOUNT"); } set { SetField("CLAIM_GROSS_AMOUNT", value); } }
        public double ClaimNetAmount { get { return GetFieldDouble("CLAIM_NET_AMOUNT"); } set { SetField("CLAIM_NET_AMOUNT", value); } }
        public double ClaimRemainingBalance { get { return GetFieldDouble("CLAIM_REMAINING_BALANCE"); } set { SetField("CLAIM_REMAINING_BALANCE", value); } }        
        [ExtendedTypeAttribute(RMExtType.Code, "PROCESSING_SITE")]
        public int ProcessingSiteCode { get { return GetFieldInt("PROCESSING_SITE"); } set { SetField("PROCESSING_SITE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "MANNER_OF_DEATH")]
        public int MannerOfDeath { get { return GetFieldInt("MANNER_OF_DEATH"); } set { SetField("MANNER_OF_DEATH", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SPECIAL_EVENT")]
        public int SpecialEventCode { get { return GetFieldInt("SPECIAL_EVENT"); } set { SetField("SPECIAL_EVENT", value); } }
        public string BeneficiaryName { get { return GetFieldString("BENEFICIARY_NAME"); } set { SetField("BENEFICIARY_NAME", value); } }
        public string AdditionalPolicies { get { return GetFieldString("ADDITIONAL_POLICIES"); } set { SetField("ADDITIONAL_POLICIES", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ESTATE_PROBATED")]
        public int EstateProbatedCode { get { return GetFieldInt("ESTATE_PROBATED"); } set { SetField("ESTATE_PROBATED", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DECEASED_MARITAL_STATUS")]
        public int DeceasedMaritalStatusCode { get { return GetFieldInt("DECEASED_MARITAL_STATUS"); } set { SetField("DECEASED_MARITAL_STATUS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SPOUSE_LIVING")]
        public int SpouseLivingCode { get { return GetFieldInt("SPOUSE_LIVING"); } set { SetField("SPOUSE_LIVING", value); } }
        public string SpouseName { get { return GetFieldString("SPOUSE_NAME"); } set { SetField("SPOUSE_NAME", value); } }
        public string SpouseDod { get { return GetFieldString("SPOUSE_D0D"); } set { SetField("SPOUSE_D0D", Conversion.GetDate(value)); } }
        public bool BeneficiaryKnownByCallerFlag { get { return GetFieldBool("BEN_KNOWN_BY_FLAG"); } set { SetField("BEN_KNOWN_BY_FLAG", value); } }
        public bool POEClaimFlag { get { return GetFieldBool("POE_CLAIM_FLAG"); } set { SetField("POE_CLAIM_FLAG", value); } }
        public string DeceasedChildren { get { return GetFieldString("DECEASED_CHILD_NAME"); } set { SetField("DECEASED_CHILD_NAME", value); } }
        public string NotificationComments { get { return GetFieldString("NOTIFICATION_COMMENTS"); } set { SetField("NOTIFICATION_COMMENTS", value); } }
        /// <summary>
        /// Gets or sets the date added. 
        /// </summary>
        /// <value>
        /// Added Date.
        /// </value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        /// <summary>
        /// Gets or sets the date updated. 
        /// </summary>
        /// <value>
        /// Updated Date.
        /// </value>
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        /// <summary>
        /// Gets or sets the user added. 
        /// </summary>
        /// <value>
        /// Added User.
        /// </value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        /// <summary>
        /// Gets or sets the user updated. 
        /// </summary>
        /// <value>
        /// Updated User.
        /// </value>
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        internal ClaimXLc(bool isLocked, Context context)
            : base(isLocked, context)
		{
			this.Initialize();
		}

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_LC";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = string.Empty;

            base.InitFields(sFields);            
            this.m_sParentClassName = "Claim";
            base.Initialize();  
        }

        public void MoveToClaimId(int claimId)
        {
            if (claimId > 0)
            {
                this.MoveTo(Context.DbConnLookup.ExecuteInt("SELECT ROW_ID FROM CLAIM_X_LC WHERE  CLAIM_ID =  " + claimId));
                if (this.KeyFieldValue <= 0)
                {
                    throw new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.LoadData.Exception.RecordNotFound", this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue));
                }
            }
        }
    }
}