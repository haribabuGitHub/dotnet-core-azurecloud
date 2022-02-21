using Claims.Common;
using Claims.Db;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("POLICY_X_UNIT", "POLICY_UNIT_ROW_ID")]
   public class PolicyVehicle : PolicyXUnit
    {
        private readonly string[,] sChildren = { { "Vehicle", "Vehicle" } }; 

		internal override void OnChildPreSave(string childName, IDataModel childValue)
		{
            if (childName == "Vehicle")
			{
                (childValue as Vehicle).Save();
                this.m_Fields["UNIT_ID"] = (childValue as Vehicle).UnitId;
                this.m_Fields["UNIT_TYPE"] = CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.VEHICLE);
			}
		}

	
        internal PolicyVehicle(bool isLocked, Context context)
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
                return CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.VEHICLE);
			else
				return null;
		}

		internal override string OnApplyFilterClauseSQL(string CurrentSQL)
		{
			if (this.m_sFilterClause !="")
				this.m_sFilterClause += " AND ";

            this.m_sFilterClause += " UNIT_TYPE='" +CommonFunctions.GetUnitTypeIndicatorText(Constants.UNIT_TYPE_INDICATOR.VEHICLE) + "'";
			
			return base.OnApplyFilterClauseSQL (CurrentSQL);
		}


        virtual public Vehicle Vehicle
		{
			get
			{
                Vehicle objItem = base.m_Children["Vehicle"] as Vehicle;
				if((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("Vehicle", (objItem as DataObject), this.UnitId) as Vehicle;
				return objItem;
			}
		}	
    }
}
