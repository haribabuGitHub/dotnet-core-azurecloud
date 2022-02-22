using Claims.Common;
using Claims.Db;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
    public class PolicySite : PolicyXUnit
    {
        private readonly string[,] sChildren = { { "Site", "SiteUnit" } };

        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            if (childName == "Site")
            {
                (childValue as SiteUnit).Save();
                this.m_Fields["UNIT_ID"] = (childValue as SiteUnit).SiteId;
                this.m_Fields["UNIT_TYPE"] = CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.SITE);
            }
        }


        internal PolicySite(bool isLocked, Context context)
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
                return CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.SITE);
            else
                return null;
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            if (this.m_sFilterClause != "")
                this.m_sFilterClause += " AND ";

            this.m_sFilterClause += " UNIT_TYPE='" + CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.SITE) + "'";

            return base.OnApplyFilterClauseSQL(CurrentSQL);
        }


        virtual public SiteUnit Site
        {
            get
            {
                SiteUnit objItem = base.m_Children["Site"] as SiteUnit;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("Site", (objItem as DataObject), this.UnitId) as SiteUnit;
                return objItem;
            }
        }
    }
}
