using Claims.Common;
using Claims.Db;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
    public class PolicyProperty : PolicyXUnit
    {
        private readonly string[,] sChildren = { { "Property", "PropertyUnit" } };

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            if (childName == "Property")
            {
                (childValue as PropertyUnit).Save();
                this.m_Fields["UNIT_ID"] = (childValue as PropertyUnit).PropertyId;
                this.m_Fields["UNIT_TYPE"] = CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.PROPERTY);
            }
        }


        internal PolicyProperty(bool isLocked, Context context)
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
                return CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.PROPERTY);
            else
                return null;
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            if (this.m_sFilterClause != "")
                this.m_sFilterClause += " AND ";

            this.m_sFilterClause += " UNIT_TYPE='" + CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.PROPERTY) + "'";

            return base.OnApplyFilterClauseSQL(CurrentSQL);
        }


        virtual public PropertyUnit Property
        {
            get
            {
                PropertyUnit objItem = base.m_Children["Property"] as PropertyUnit;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("Property", (objItem as DataObject), this.UnitId) as PropertyUnit;
                return objItem;
            }
        }
    }
}
