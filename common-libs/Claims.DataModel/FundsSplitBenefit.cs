using System;
using Claims.Common;
using Claims.ExceptionTypes;
using System.Linq;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary of EOB/Benefit details associated with a funds split Class.    
    /// </summary>
    [Claims.DataModel.Summary("FUNDS_TRANS_SPLIT_BENEFIT", "FTS_BENEFIT_ROW_ID", "FundsSplitRowId")]
    public class FundsSplitBenefit : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"FtsBenefitRowId", "FTS_BENEFIT_ROW_ID"},
                                        {"FundsSplitRowId", "SPLIT_ROW_ID"},
                                        {"EligibleAmount", "ELIGIBLE_AMOUNT"},
                                        {"IneligibleAmount", "INELIGIBLE_AMOUNT"},
                                        {"NumberofServiceDays", "NUM_SRVC_DAYS"},
                                        {"DaysCalculationMethod", "DAYS_CALC_METHOD"},
                                        {"AddtlComments", "ADDTL_COMMENTS"},
                                        {"AddtlComments_HTMLComments", "ADDTL_COMMENTS_HTMLCOMMENTS"}
                                    };

        public int FtsBenefitRowId { get { return GetFieldInt("FTS_BENEFIT_ROW_ID"); } set { SetField("FTS_BENEFIT_ROW_ID", value); } }
        public int FundsSplitRowId { get { return GetFieldInt("SPLIT_ROW_ID"); } set { SetField("SPLIT_ROW_ID", value); } }
        public double EligibleAmount { get { return GetFieldDouble("ELIGIBLE_AMOUNT"); } set { SetField("ELIGIBLE_AMOUNT", value); } }
        public double IneligibleAmount { get { return GetFieldDouble("INELIGIBLE_AMOUNT"); } set { SetField("INELIGIBLE_AMOUNT", value); } }
        public int NumberofServiceDays { get { return GetFieldInt("NUM_SRVC_DAYS"); } set { SetField("NUM_SRVC_DAYS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DAYS_CALC_METHOD_CODE")]
        public int DaysCalculationMethod { get { return GetFieldInt("DAYS_CALC_METHOD"); } set { SetField("DAYS_CALC_METHOD", value); } }
        public string AddtlComments { get { return GetFieldString("ADDTL_COMMENTS"); } set { SetField("ADDTL_COMMENTS", value); } }
        public string AddtlComments_HTMLComments { get { return GetFieldStringFallback("ADDTL_COMMENTS_HTMLCOMMENTS", "ADDTL_COMMENTS"); } set { SetField("ADDTL_COMMENTS_HTMLCOMMENTS", value); } }


        #endregion

        internal FundsSplitBenefit(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "FUNDS_TRANS_SPLIT_BENEFIT";
            this.KeyFieldName = "FTS_BENEFIT_ROW_ID";
            this.m_sFilterClause = string.Empty;
            base.InitFields(sFields);
            this.m_sParentClassName = "";
            base.Initialize();
        }
        public void MoveToTransSplitId(int splitId)
        {
            if (splitId > 0)
            {
                this.MoveTo(Context.DbConnLookup.ExecuteInt("SELECT FTS_BENEFIT_ROW_ID FROM FUNDS_TRANS_SPLIT_BENEFIT WHERE  SPLIT_ROW_ID =  " + splitId));
                if (this.KeyFieldValue <= 0)
                {
                    throw new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.LoadData.Exception.RecordNotFound", this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue));
                }
            }
        }

        //start:troy9 - 04/26/2016- RMA:23135
        public FundsSplitBenefit CreateFundsSplitBenefitClone()
        {
            FundsSplitBenefit objSplitBenefit = Context.Factory.GetDataModelObject("FundsSplitBenefit", true) as FundsSplitBenefit;
            foreach (var sFieldName in
            //Copy all matching field level data
            from string sFieldName in this.m_Fields
            where objSplitBenefit.m_Fields.ContainsField(sFieldName)
            select sFieldName)
            {
                objSplitBenefit.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            objSplitBenefit.DataChanged = true;
            objSplitBenefit.FtsBenefitRowId = 0;
            objSplitBenefit.FundsSplitRowId = 0;

            return objSplitBenefit;
        }
        //end:troy9 - 04/26/2016- RMA:23135

    }
}
