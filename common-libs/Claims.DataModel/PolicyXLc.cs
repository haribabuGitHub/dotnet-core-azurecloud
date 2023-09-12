using System;
using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary of Policy X LC Class
    /// </summary>
    [Claims.DataModel.Summary("POLICY_X_LC", "ROW_ID")]
    public class PolicyXLc : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
														{"RowId", "ROW_ID"},
														{"PolicyId", "POLICY_ID"},
														{"AnnuityDateOfDeath", "ANNUITY_DATE_OF_DEATH"},
                                                        {"AnnuityAsOfDate", "ANNUITY_AS_OF_DATE"},
                                                        {"CurrentValuePercentTotal", "CURRENT_VALUE_PERCENT_TOTAL"},
                                                        {"PolicyCurrentValue", "POLICY_CURRENT_VALUE"},
                                                        {"PolicyAsOfDate", "POLICY_AS_OF_DATE"},
														{"ProductType", "PRODUCT_TYPE"},
                                                        {"ProductSubType", "PRODUCT_SUB_TYPE"},
                                                        {"ReptProductType", "REPT_PRODUCT_TYPE"},
                                                        {"IssueState", "ISSUE_STATE"},
                                                        {"MajorLob", "MAJOR_LOB"},
                                                        {"FaceAmount", "FACE_AMOUNT"},
                                                        {"Contestable", "CONTESTABLE"},
                                                        {"InsuredIndicator", "INSURED_INDICATOR"},
                                                        {"AnnuityQualType", "ANNUITY_QUAL_TYPE"},
                                                        {"ParType", "PAR_TYPE"},
                                                        {"AdminPaidDate", "ADMIN_PAID_DATE"},
                                                        {"PlanCode", "PLAN_CODE"},
                                                        {"AddedByUser", "ADDED_BY_USER"},
                                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"}

        }  ;

        /// <summary>
        /// Gets or sets the RowId.
        /// </summary>
        /// <value>The RowId.</value>
        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }

        /// <summary>
        /// Gets or sets the PolicyId.
        /// </summary>
        /// <value>The PolicyId.</value>
        public int PolicyId { get { return GetFieldInt("POLICY_ID"); } set { SetField("POLICY_ID", value); } }

        /// <summary>
        /// Gets or sets the AnnuityDateOfDeath.
        /// </summary>
        /// <value>The AnnuityDateOfDeath.</value>
        public string AnnuityDateOfDeath { get { return GetFieldString("ANNUITY_DATE_OF_DEATH"); } set { SetField("ANNUITY_DATE_OF_DEATH", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the AnnuityAsOfDate.
        /// </summary>
        /// <value>The AnnuityAsOfDate.</value>
        public string AnnuityAsOfDate { get { return GetFieldString("ANNUITY_AS_OF_DATE"); } set { SetField("ANNUITY_AS_OF_DATE", Conversion.GetDate(value)); } }
        
        /// <summary>
        /// Gets or sets the CurrentValuePercentTotal.
        /// </summary>
        /// <value>The CurrentValuePercentTotal.</value>
        public double CurrentValuePercentTotal { get { return GetFieldDouble("CURRENT_VALUE_PERCENT_TOTAL"); } set { SetField("CURRENT_VALUE_PERCENT_TOTAL", value); } }

        /// <summary>
        /// Gets or sets the PolicyCurrentValue.
        /// </summary>
        /// <value>The PolicyCurrentValue.</value>
        public double PolicyCurrentValue { get { return GetFieldDouble("POLICY_CURRENT_VALUE"); } set { SetField("POLICY_CURRENT_VALUE", value); } }
        
        /// <summary>
        /// Gets or sets the PolicyAsOfDate.
        /// </summary>
        /// <value>The PolicyAsOfDate.</value>
        public string PolicyAsOfDate { get { return GetFieldString("POLICY_AS_OF_DATE"); } set { SetField("POLICY_AS_OF_DATE", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the ProductType.
        /// </summary>
        /// <value>The ProductType.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "PRODUCT_TYPE")]
        public int ProductType { get { return GetFieldInt("PRODUCT_TYPE"); } set { SetField("PRODUCT_TYPE", value); } }

        /// <summary>
        /// Gets or sets the ProductSubType.
        /// </summary>
        /// <value>The ProductSubType.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "PRODUCT_SUB_TYPE")]
        public int ProductSubType { get { return GetFieldInt("PRODUCT_SUB_TYPE"); } set { SetField("PRODUCT_SUB_TYPE", value); } }

        /// <summary>
        /// Gets or sets the ReptProductType.
        /// </summary>
        /// <value>The ReptProductType.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "REPT_PRODUCT_TYPE")]
        public int ReptProductType { get { return GetFieldInt("REPT_PRODUCT_TYPE"); } set { SetField("REPT_PRODUCT_TYPE", value); } }

        /// <summary>
        /// Gets or sets the IssueState.
        /// </summary>
        /// <value>The IssueState.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "ISSUE_STATE")]
        public int IssueState { get { return GetFieldInt("ISSUE_STATE"); } set { SetField("ISSUE_STATE", value); } }

        /// <summary>
        /// Gets or sets the MajorLob.
        /// </summary>
        /// <value>The MajorLob.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "MAJOR_LOB")]
        public int MajorLob { get { return GetFieldInt("MAJOR_LOB"); } set { SetField("MAJOR_LOB", value); } }

        /// <summary>
        /// Gets or sets the FaceAmount.
        /// </summary>
        /// <value>The FaceAmount.</value>
        public double FaceAmount { get { return GetFieldDouble("FACE_AMOUNT"); } set { SetField("FACE_AMOUNT", value); } }

        /// <summary>
        /// Gets or sets the Contestable.
        /// </summary>
        /// <value>The Contestable.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "CONTESTABLE")]
        public int Contestable { get { return GetFieldInt("CONTESTABLE"); } set { SetField("CONTESTABLE", value); } }

        /// <summary>
        /// Gets or sets the InsuredIndicator.
        /// </summary>
        /// <value>The InsuredIndicator.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "INSURED_INDICATOR")]
        public int InsuredIndicator { get { return GetFieldInt("INSURED_INDICATOR"); } set { SetField("INSURED_INDICATOR", value); } }

        /// <summary>
        /// Gets or sets the AnnuityQualType.
        /// </summary>
        /// <value>The AnnuityQualType.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "ANNUITY_QUAL_TYPE")]
        public int AnnuityQualType { get { return GetFieldInt("ANNUITY_QUAL_TYPE"); } set { SetField("ANNUITY_QUAL_TYPE", value); } }

        /// <summary>
        /// Gets or sets the ParType.
        /// </summary>
        /// <value>The ParType.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "PAR_TYPE")]
        public int ParType { get { return GetFieldInt("PAR_TYPE"); } set { SetField("PAR_TYPE", value); } }

        /// <summary>
        /// Gets or sets the AdminPaidDate.
        /// </summary>
        /// <value>The AdminPaidDate.</value>
        public string AdminPaidDate { get { return GetFieldString("ADMIN_PAID_DATE"); } set { SetField("ADMIN_PAID_DATE", Conversion.GetDate(value)); } }

        /// <summary>
        /// Gets or sets the PlanCode.
        /// </summary>
        /// <value>The PlanCode.</value>
        public string PlanCode { get { return GetFieldString("PLAN_CODE"); } set { SetField("PLAN_CODE", value); } }

        /// <summary>
        /// Gets or sets the AddedByUser.
        /// </summary>
        /// <value>The AddedByUser.</value>
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }

        /// <summary>
        /// Gets or sets the UpdatedByUser.
        /// </summary>
        /// <value>The UpdatedByUser.</value>
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        /// <summary>
        /// Gets or sets the DttmRcdAdded.
        /// </summary>
        /// <value>The DttmRcdAdded.</value>
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }

        /// <summary>
        /// Gets or sets the DttmRcdLastUpd.
        /// </summary>
        /// <value>The DttmRcdLastUpd.</value>
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        #endregion

        internal PolicyXLc(bool isLocked, Context context)
            : base(isLocked, context)
		{
			this.Initialize();
		}
       
        new private void Initialize()
        {
            this.m_sTableName = "POLICY_X_LC";
            this.KeyFieldName = "ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Policy";
            base.Initialize();  
        }

        /// <summary>
        /// Move to PolicyId.
        /// </summary>
        /// <param name="policyId"></param>
        public void MoveToPolicyId(int policyId)
        {
            if (policyId > 0)
            {
                this.MoveTo(Context.DbConnLookup.ExecuteInt("SELECT ROW_ID FROM POLICY_X_LC WHERE  POLICY_ID =  " + policyId));
                if (this.KeyFieldValue <= 0)
                {
                    throw new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.LoadData.Exception.RecordNotFound", this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue));
                }
            }
        }
    }
}
