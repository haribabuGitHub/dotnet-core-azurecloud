using Claims.Common;
using Claims.Db;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
    public class PolicyOtherUnit : PolicyXUnit
    {
        private readonly string[,] sChildren = { { "OtherUnit", "OtherUnit" } };

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            if (childName == "OtherUnit")
            {
                (childValue as OtherUnit).Save();
                this.m_Fields["UNIT_ID"] = (childValue as OtherUnit).OtherUnitId;
                this.m_Fields["UNIT_TYPE"] = CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.STAT);
            }
        }


        internal PolicyOtherUnit(bool isLocked, Context context)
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
                return CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.STAT);
            else
                return null;
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            if (this.m_sFilterClause != "")
                this.m_sFilterClause += " AND ";

            this.m_sFilterClause += " UNIT_TYPE='" + CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.STAT) + "'";

            return base.OnApplyFilterClauseSQL(CurrentSQL);
        }


        virtual public OtherUnit OtherUnit
        {
            get
            {
                OtherUnit objItem = base.m_Children["OtherUnit"] as OtherUnit;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("OtherUnit", (objItem as DataObject), this.UnitId) as OtherUnit;
                return objItem;
            }
        }
    }
}
