using System;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("UMR_X_BANK_AC", "UMR_X_BANK_AC_ROW_ID")]
    public class UmrBankAccount : DataObject
    {

        public override string Default
        {
            get
            {
                if (this.UmrBankAccountRowID > 0)
                    return Context.LocalCache.GetEntityLastFirstName(this.UmrBankAccountRowID);
                else
                    return "";
            }
        }

        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"UmrBankAccountRowID", "UMR_X_BANK_AC_ROW_ID"},
                                                        {"UmrRowID", "UMR_ROW_ID"},
                                                        {"AccountID", "ACCOUNT_ID"},
                                                        {"IsDeleted", "IS_DELETED"},
                                                        {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                                        {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                                        {"AddedByUser", "ADDED_BY_USER"},
                                                        {"UpdatedByUser", "UPDATED_BY_USER"}
        };
        #endregion
        public int UmrBankAccountRowID { get { return GetFieldInt("UMR_X_BANK_AC_ROW_ID"); } set { SetField("UMR_X_BANK_AC_ROW_ID", value); } }
        public int UmrRowID { get { return GetFieldInt("UMR_ROW_ID"); } set { SetField("UMR_ROW_ID", value); } }
        public int IsDeleted { get { return GetFieldInt("IS_DELETED"); } set { SetField("IS_DELETED", value); } }

        [ExtendedTypeAttribute(RMExtType.BankAccIDLookup, "BANKACCOUNT")]
        public int AccountID { get { return GetFieldInt("ACCOUNT_ID"); } set { SetFieldAndNavTo("ACCOUNT_ID", value, "UmrBankAccountDetails"); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }

        private readonly string[,] sChildren = { { "CatastropheTypesCode", "DataSimpleList" }, { "UmrBankAccountDetails", "Account" } };
        public Account UmrBankAccountDetails
        {
            get
            {
                Account objItem = base.m_Children["UmrBankAccountDetails"] as Account;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("UmrBankAccountDetails", (objItem as DataObject), this.AccountID) as Account;
                if (base.IsNew && (objItem as IDataModel).IsStale)
                {
                    objItem.Refresh();
                }
                return objItem;
            }
        }
        override internal void OnChildInit(string childName, string childType)
        {

            base.OnChildInit(childName, childType);
            object obj = base.m_Children[childName];
            DataSimpleList objList = obj as DataSimpleList;
            switch (childName)
            {
                case "CatastropheTypesCode":
                    objList.Initialize("CATASTROPHE_CODE_ID", "UMR_X_BANK_AC_CATASTROPHE", "UMR_X_BANK_AC_ROW_ID");
                    break;

            }

        }
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "CatastropheTypesCode":
                    if (isNew)
                        (childValue as DataSimpleList).SetKeyValue(this.UmrBankAccountRowID);
                    (childValue as DataSimpleList).SaveSimpleList();
                    break;
            }

        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "CATASTROPHE_TYPES")]
        public DataSimpleList CatastropheTypesCode
        {
            get
            {
                DataSimpleList objList = base.m_Children["CatastropheTypesCode"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.LoadSimpleList(KeyFieldValue);
                return objList;
            }
        }
        internal UmrBankAccount(bool isLocked, Context context)
         : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "UMR_X_BANK_AC";
            this.KeyFieldName = "UMR_X_BANK_AC_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            this.m_sParentClassName = "UMR";
            base.Initialize();

        }


        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);
            this.SetFieldAndNavTo("ACCOUNT_ID", this.AccountID, "UmrBankAccountDetails", true);
        }

        internal override void OnChildDelete(string childName, IDataModel childValue)
        {
            if (childName == "UmrBankAccountDetails")
                return;
            base.OnChildDelete(childName, childValue);
        }
        internal override bool OnSuppDelete()
        {
            return false;
        }
        internal override string OnBuildDeleteSQL()
        {
            return String.Format("UPDATE UMR_X_BANK_AC SET IS_DELETED = -1, DTTM_RCD_LAST_UPD= '{0}', UPDATED_BY_USER='{1}' WHERE UMR_X_BANK_AC_ROW_ID={2}", Common.Conversion.ToDbDateTime(DateTime.Now), Context.RMUser.LoginName, UmrBankAccountRowID);
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        //Amandeep Driver Supplementals added
        internal override string OnBuildSuppTableName()
        {
            return "UMR_X_BANK_AC_SUPP";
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
