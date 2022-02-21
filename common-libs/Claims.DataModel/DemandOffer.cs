using Claims.Common;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary of Demand Class.
    /// </summary>
    [Claims.DataModel.Summary("DEMAND_OFFER", "DEMAND_OFFER_ROW_ID")]
    public class DemandOffer : DataObject
    {
        public const string ParentKeyFieldName = "PARENT_ID";
        public const string ParentNameFieldName = "PARENT_NAME";
        #region Database Field List
        private readonly string[,] sFields = {
														{"ActivityCode", "ACTIVITY_CODE"},
														{"DemandOfferRowId", "DEMAND_OFFER_ROW_ID"},
														{"ParentId", "PARENT_ID"},
														{"ParentName", "PARENT_NAME"},
														{"DemandOfferAmount", "DEMAND_OFFER_AMOUNT"},
														{"DemandOfferDate", "DEMAND_OFFER_DATE"},
														{"ResultCode", "RESULT_CODE"},
														{"DecisionCode", "DECISION_CODE"},
														{"Comments", "COMMENTS"},
														{"HTMLComments","HTMLCOMMENTS"},
														{"AddedByUser","ADDED_BY_USER"},
														{"UpdatedByUser","UPDATED_BY_USER"},
														{"DttmRcdAdded","DTTM_RCD_ADDED"},
														{"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"}
		};

        [ExtendedTypeAttribute(RMExtType.Code, "DEM_OFFER_ACTV")]
        public int ActivityCode { get { return GetFieldInt("ACTIVITY_CODE"); } set { SetField("ACTIVITY_CODE", value); } }
        public int DemandOfferRowId { get { return GetFieldInt("DEMAND_OFFER_ROW_ID"); } set { SetField("DEMAND_OFFER_ROW_ID", value); } }
        public int ParentId { get { return GetFieldInt("PARENT_ID"); } set { SetField("PARENT_ID", value); } }
        public string ParentName { get { return GetFieldString("PARENT_NAME"); } set { SetField("PARENT_NAME", value); } }
        public double DemandOfferAmount { get { return GetFieldDouble("DEMAND_OFFER_AMOUNT"); } set { SetField("DEMAND_OFFER_AMOUNT", value); } }
        public string DemandOfferDate { get { return GetFieldString("DEMAND_OFFER_DATE"); } set { SetField("DEMAND_OFFER_DATE", Conversion.GetDate(value)); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DEM_OFFER_RSLT")]
        public int ResultCode { get { return GetFieldInt("RESULT_CODE"); } set { SetField("RESULT_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "DEM_OFFER_DECS")]
        public int DecisionCode { get { return GetFieldInt("DECISION_CODE"); } set { SetField("DECISION_CODE", value); } }

        public string Comments { get { return GetFieldString("COMMENTS"); } set { SetField("COMMENTS", value); } }
        public string HTMLComments { get { return GetFieldStringFallback("HTMLCOMMENTS", "COMMENTS"); } set { SetField("HTMLCOMMENTS", value); } }

        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        #endregion

        #region Child Implementation
        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            //Handle any sub-object(s) for which we need the key in our own table.
        }

        #endregion
        internal DemandOffer(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "DEMAND_OFFER";
            this.KeyFieldName = "DEMAND_OFFER_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = this.ParentName;
            base.Initialize();
        }
        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion
    }
}
