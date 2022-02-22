namespace Claims.DataModel
{
    using Claims.Db;
    using Claims.Common;

    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
    public class PolicyInsured : PolicyXUnit
    {
        private readonly string[,] sChildren = { { "InsuredUnit", "InsuredUnit" } };

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            if (childName == "InsuredUnit")
            {
                (childValue as InsuredUnit).Save();
                this.m_Fields["UNIT_ID"] = (childValue as InsuredUnit).InsuredUnitId;
                this.m_Fields["UNIT_TYPE"] = CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.INSURED);
            }
        }


        internal PolicyInsured(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {

            base.InitChildren(sChildren);
            this.m_sParentClassName = "PolicyXUnitList";
            base.Initialize();

        }
        // Throw a single init default value here (set piTypeCode)
        internal override object OnGetPropertyDefaultValue(string propName)
        {
            // Throw a single init default value here (set UnitType)
            if (propName == "UnitType")
                return CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.INSURED);
            else
                return null;
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            if (this.m_sFilterClause != "")
                this.m_sFilterClause += " AND ";

            this.m_sFilterClause += " UNIT_TYPE='" + CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.INSURED) + "'";

            return base.OnApplyFilterClauseSQL(CurrentSQL);
        }


        virtual public InsuredUnit InsuredUnit
        {
            get
            {
                InsuredUnit objItem = base.m_Children["InsuredUnit"] as InsuredUnit;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("InsuredUnit", (objItem as DataObject), this.UnitId) as InsuredUnit;
                return objItem;
            }
        }
    }
}
