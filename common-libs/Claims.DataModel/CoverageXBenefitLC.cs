
namespace Claims.DataModel
{
    /// <summary>
    /// The CoverageXBenefitLC.
    /// </summary>
    [Claims.DataModel.Summary("COVERAGE_BENEFIT_LC", "COVERAGE_BENEFIT_ROW_ID", "CoverageBenefitLC")]
    public class CoverageXBenefitLC : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"CovBenefitRowId", "COVERAGE_BENEFIT_ROW_ID"},
                                                        {"PolCvgRowId", "POLCVG_ROW_ID"},
                                                        {"BenefitAmount", "BENEFIT_AMOUNT"},
                                                        {"BenefitOption", "BENEFIT_OPTION"},
                                                        {"BenefitType", "BENEFIT_TYPE"},
                                                        {"AccidentBenefitPeriod", "ACC_BEN_PERIOD_CODE"},
                                                        {"AccidentEliminationPeriod", "ACC_ELIM_PERIOD_CODE"},
                                                        {"SickBenefitPeriod", "SICK_BEN_PERIOD_CODE"},
                                                        {"SickEliminationPeriod", "SICK_ELIM_PERIOD_CODE"},													                                                  
                                                        {"BaseBenefitFlag","BASE_BEN_FLAG"},
                                                        {"WaitingDurationValue","WAITING_PERIOD_VALUE" },
                                                        {"BenefitDurationValue","BENEFIT_PERIOD_VALUE" },
                                                        {"WaitingDurationType","WAITING_PERIOD_TYPE" },
                                                        {"BenefitDurationType","BENEFIT_PERIOD_TYPE" }
             };

        /// <summary>
        /// The PolCvgRowId.
        /// </summary>
        public int PolCvgRowId { get { return GetFieldInt("POLCVG_ROW_ID"); } set { SetField("POLCVG_ROW_ID", value); } }
        /// <summary>
        /// The CovBenefitRowId.
        /// </summary>
        public int CovBenefitRowId { get { return GetFieldInt("COVERAGE_BENEFIT_ROW_ID"); } set { SetField("COVERAGE_BENEFIT_ROW_ID", value); } }
        /// <summary>
        /// The BenefitAmount.
        /// </summary>
        public double BenefitAmount { get { return GetFieldDouble("BENEFIT_AMOUNT"); } set { SetField("BENEFIT_AMOUNT", value); } }
        /// <summary>
        /// The BenefitOption.
        /// </summary>
        public string BenefitOption { get { return GetFieldString("BENEFIT_OPTION"); } set { SetField("BENEFIT_OPTION", value); } }
        /// <summary>
        /// The BenefitType.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "RESERVE_TYPE")]
        public int BenefitType { get { return GetFieldInt("BENEFIT_TYPE"); } set { SetField("BENEFIT_TYPE", value); } }
        /// <summary>
        /// The AccidentBenefitPeriod.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "BENEFIT_PERIOD_CODE")]
        public int AccidentBenefitPeriod { get { return GetFieldInt("ACC_BEN_PERIOD_CODE"); } set { SetField("ACC_BEN_PERIOD_CODE", value); } }
        /// <summary>
        /// The AccidentEliminationPeriod.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "ELIMINATION_PERIOD_CODE")]
        public int AccidentEliminationPeriod { get { return GetFieldInt("ACC_ELIM_PERIOD_CODE"); } set { SetField("ACC_ELIM_PERIOD_CODE", value); } }
        /// <summary>
        /// The SickBenefitPeriod.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "BENEFIT_PERIOD_CODE")]
        public int SickBenefitPeriod { get { return GetFieldInt("SICK_BEN_PERIOD_CODE"); } set { SetField("SICK_BEN_PERIOD_CODE", value); } }
        /// <summary>
        /// The SickEliminationPeriod.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "ELIMINATION_PERIOD_CODE")]
        public int SickEliminationPeriod { get { return GetFieldInt("SICK_ELIM_PERIOD_CODE"); } set { SetField("SICK_ELIM_PERIOD_CODE", value); } }
        /// <summary>
        /// The BaseBenefitFlag.
        /// </summary>
        public bool BaseBenefitFlag { get { return GetFieldBool("BASE_BEN_FLAG"); } set { SetField("BASE_BEN_FLAG", value); } }
        
        /// <summary>
        /// The WaitingDurationValue.
        /// </summary>
        public double WaitingDurationValue { get { return GetFieldDouble("WAITING_PERIOD_VALUE"); } set { SetField("WAITING_PERIOD_VALUE", value); } }
        /// <summary>
        /// The BenefitDurationValue.
        /// </summary>
        public double BenefitDurationValue { get { return GetFieldDouble("BENEFIT_PERIOD_VALUE"); } set { SetField("BENEFIT_PERIOD_VALUE", value); } }
        /// <summary>
        /// The WaitingDurationType.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "COVERAGE_BEN_DURATION")]
        public int WaitingDurationType { get { return GetFieldInt("WAITING_PERIOD_TYPE"); } set { SetField("WAITING_PERIOD_TYPE", value); } }
        /// <summary>
        /// The BenefitDurationType.
        /// </summary>
        [ExtendedTypeAttribute(RMExtType.Code, "COVERAGE_BEN_DURATION")]
        public int BenefitDurationType { get { return GetFieldInt("BENEFIT_PERIOD_TYPE"); } set { SetField("BENEFIT_PERIOD_TYPE", value); } }
        #endregion


        internal CoverageXBenefitLC(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {

            
            this.m_sTableName = "COVERAGE_BENEFIT_LC";
            this.KeyFieldName = "COVERAGE_BENEFIT_ROW_ID";
            this.m_sFilterClause = "";

           
            base.InitFields(sFields);
            
            this.m_sParentClassName = "PolicyXCvgTypeLC";


            base.Initialize(); 

        }


    }
}
