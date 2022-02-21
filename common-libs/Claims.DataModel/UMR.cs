//dkumar383 RMA-80003
//Created UMR DataObject class
using Claims.Common;

namespace Claims.DataModel
{

    [Claims.DataModel.Summary("SYNDICATE_UMR", "UMR_ROW_ID")]
    public class Umr: DataObject
    {
        public override string Default
        {
            get
            {
                if (this.UmrRowID > 0)
                    return Context.LocalCache.GetEntityLastFirstName(this.UmrRowID);
                else
                    return "";
            }
        }
        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"UmrRowID", "UMR_ROW_ID"},
                                                        {"SynRowId", "SYN_ROW_ID"},
                                                        {"UmrNumber", "UMR_NUMBER"},
                                                        {"EffectiveDate", "EFFECTIVE_DATE"},
                                                        {"ExpirationDate", "EXPIRATION_DATE"},
                                                        {"YearOfAccount", "YEAR_OF_ACCOUNT"},
                                                        {"AuthorityLimit", "AUTHORITY_LIMIT"},
                                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser", "ADDED_BY_USER"},
                                                        {"UpdatedByUser", "UPDATED_BY_USER"},
                                                        {"BrokerEID","BROKER_EID"}
        };

        public int UmrRowID { get { return GetFieldInt("UMR_ROW_ID"); } set { SetField("UMR_ROW_ID", value); } }
        public int SynRowId { get { return GetFieldInt("SYN_ROW_ID"); } set { SetField("SYN_ROW_ID", value); } }
        public string UmrNumber { get { return GetFieldString("UMR_NUMBER"); } set { SetField("UMR_NUMBER", value); } }
        public string EffectiveDate { get { return GetFieldString("EFFECTIVE_DATE"); } set { SetField("EFFECTIVE_DATE", Conversion.GetDate(value)); } }
        public string ExpirationDate { get { return GetFieldString("EXPIRATION_DATE"); } set { SetField("EXPIRATION_DATE", Conversion.GetDate(value)); } }
        public string YearOfAccount { get { return GetFieldString("YEAR_OF_ACCOUNT"); } set { SetField("YEAR_OF_ACCOUNT", value); } }
        public double AuthorityLimit { get { return GetFieldDouble("AUTHORITY_LIMIT"); } set { SetField("AUTHORITY_LIMIT", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "BrokerEID")]
        public int BrokerEID { get { return GetFieldInt("BROKER_EID"); } set { SetField("BROKER_EID", value); } }
        #endregion


        private readonly string[,] sChildren = { { "LOB", "DataSimpleList" }, { "RiskCode", "DataSimpleList" }, { "UmrBankAccountList", "UmrBankAccountList" } };

        override internal void OnChildInit(string childName, string childType)
        {

            base.OnChildInit(childName, childType);
            object obj = base.m_Children[childName];
            DataSimpleList objList = obj as DataSimpleList;
            switch (childName)
            {
                case "LOB":
                    objList.Initialize("LOB_CODE_ID", "UMR_X_LOB", "UMR_ROW_ID");
                    break;
                case "RiskCode":
                    objList.Initialize("RISK_CODE_ID", "UMR_X_RISKCODES", "UMR_ROW_ID");
                    break;
            }

        }
        //dvats3 RMA-83238 : Child link to be added for Bank Account Screen at UMR.
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "UmrBankAccountList":
                    (itemValue as UmrBankAccount).UmrRowID = this.UmrRowID;
                    break;
            }
            base.OnChildItemAdded(childName, itemValue);
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "LOB":
                case "RiskCode":
                    if (isNew)
                        (childValue as DataSimpleList).SetKeyValue(this.UmrRowID);
                    (childValue as DataSimpleList).SaveSimpleList();
                    break;
                case "UmrBankAccountList":
                    if (isNew)
                        foreach (UmrBankAccount item in (childValue as UmrBankAccountList))
                            item.UmrRowID = this.UmrRowID;
                    (childValue as IPersistence).Save();
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "RISK_CODES")]
        public DataSimpleList RiskCode
        {
            get
            {
                DataSimpleList objList = base.m_Children["RiskCode"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;
            }
        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "LINE_OF_BUSINESS")]
        public DataSimpleList LOB
        {
            get
            {
                DataSimpleList objList = base.m_Children["LOB"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;
            }
        }


        internal Umr(bool isLocked, Context context)
         : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "SYNDICATE_UMR";
            this.KeyFieldName = "UMR_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);

            this.m_sParentClassName = "Syndicate";
            base.Initialize();
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        internal override string OnBuildSuppTableName()
        {
            return "SYNDICATE_UMR_SUPP";
        }
        //dvats3 RMA-83238 : Child link to be added for Bank Account Screen at UMR
        public UmrBankAccountList UmrBankAccountList
        {
            get
            {
                UmrBankAccountList objList = base.m_Children["UmrBankAccountList"] as UmrBankAccountList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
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
