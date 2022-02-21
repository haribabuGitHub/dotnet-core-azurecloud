using Claims.Common;
using System;
namespace Claims.DataModel
{
    /// <summary>
    /// Summary of PiDriver  Class.
    /// </summary>
    /// ///Created by skhare7 for PolicyInterface
    [Claims.DataModel.Summary("CLIENT_PROGRAM", "CLIENT_PROG_ID")]
    public class ClientProg : DataObject
    {
        public override string Default
        {
            get
            {
                return "";
            }
        }

        private readonly string[,] sFields = {
                                            {"ClientProgID", "CLIENT_PROG_ID"},
                                            {"ClientProgName", "CLIENT_PROG_NAME"},
                                            {"ClientProgNumber","CLIENT_PROG_NUMBER"},
                                            {"StatusCode","STATUS_CODE"},
                                            {"EffectiveDate","EFFECTIVE_DATE"},
                                            {"ExpiryDate","EXPIRY_DATE"},
                                            {"TypeOfProgramCode","TYPE_OF_PROGRAM_CODE"},
                                            {"RevenueTypeCode","REVENUE_TYPE_CODE"},
                                            {"CoverholderEID","COVERHOLDER_EID"},
                                            {"BrokerEID","BROKER_EID"},
                                            {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                            {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                            {"AddedByUser", "ADDED_BY_USER"},
                                            {"UpdatedByUser","UPDATED_BY_USER"}

        };

        public int ClientProgID { get { return GetFieldInt("CLIENT_PROG_ID"); } set { SetField("CLIENT_PROG_ID", value); } }
        public string ClientProgName { get { return GetFieldString("CLIENT_PROG_NAME"); } set { SetField("CLIENT_PROG_NAME", value); } }
        public string ClientProgNumber { get { return GetFieldString("CLIENT_PROG_NUMBER"); } set { SetField("CLIENT_PROG_NUMBER", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "StatusCode")]
        public int StatusCode { get { return GetFieldInt("STATUS_CODE"); } set { SetField("STATUS_CODE", value); } }
        public string EffectiveDate { get { return GetFieldString("EFFECTIVE_DATE"); } set { SetField("EFFECTIVE_DATE", Conversion.GetDate(value)); } } //umahajan2 - RMA-77803
        public string ExpiryDate { get { return GetFieldString("EXPIRY_DATE"); } set { SetField("EXPIRY_DATE", Conversion.GetDate(value)); } } //umahajan2 - RMA-77803
        [ExtendedTypeAttribute(RMExtType.Code, "TypeOfProgramCode")]
        public int TypeOfProgramCode { get { return GetFieldInt("TYPE_OF_PROGRAM_CODE"); } set { SetField("TYPE_OF_PROGRAM_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "RevenueTypeCode")]
        public int RevenueTypeCode { get { return GetFieldInt("REVENUE_TYPE_CODE"); } set { SetField("REVENUE_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "CoverholderEID")]
        public int CoverholderEID { get { return GetFieldInt("COVERHOLDER_EID"); } set { SetField("COVERHOLDER_EID", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "BrokerEID")]
        public int BrokerEID { get { return GetFieldInt("BROKER_EID"); } set { SetField("BROKER_EID", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }

        /* dkumar383 RMA-79994,RMA-79995,RMA-79996 start*/
        #region Child Implementation
        private readonly string[,] sChildren = { {"SyndicateList", "SyndicateList" }
        };

        public override IDataModel Parent
        {
            get
            {
                if (base.Parent != null &&
                    !base.Parent.IsStale &&
                    !(this as IDataModel).IsStale)
                {
                    // don't do anything.
                }
                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "SyndicateList":
                    (itemValue as Syndicate).ClientProgID = this.ClientProgID;
                    break;
            }

            base.OnChildItemAdded(childName, itemValue);
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "SyndicateList":
                    if (isNew)
                        foreach (Syndicate item in (childValue as SyndicateList))
                            item.ClientProgID = this.ClientProgID;
                    (childValue as IPersistence).Save();
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        public SyndicateList SyndicateList
        {
            get
            {
                SyndicateList objList = base.m_Children["SyndicateList"] as SyndicateList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1}", "CLIENT_PROG_ID", this.ClientProgID);
                return objList;
            }
        }
        #endregion
        
        public override void Refresh()
        {
            int l = this.ClientProgID;
            base.Refresh();
            this.ClientProgID = l;
        }
        internal ClientProg(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {

            this.m_sTableName = "CLIENT_PROGRAM";
            this.KeyFieldName = "CLIENT_PROG_ID";
            this.m_sFilterClause = "";
            this.m_sParentClassName = "";

            base.InitFields(sFields);
            base.InitChildren(sChildren);  //dkumar383 RMA-79994,RMA-79995,RMA-79996
            base.Initialize();

        }
        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        //Amandeep Driver Supplementals added
        internal override string OnBuildSuppTableName()
        {
            return "CLIENT_PROGRAM_SUPP";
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