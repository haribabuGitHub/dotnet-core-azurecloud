using Claims.Common;
using System;

namespace Claims.DataModel
{
    /// <summary>
    /// ClaimXQuotation
    /// </summary>
    [Claims.DataModel.Summary("CLAIM_X_QUOTATION", "QUOTATION_ID")]
    public class ClaimXQuotation : DataObject
    {

        #region Database Field List
        private readonly string[,] sFields = {
                                                        {"QuotationId","QUOTATION_ID"},
                                                        {"QuotationType","QUOTATION_TYPE"},
                                                        {"RowId", "ROW_ID"},
                                                        {"ClaimId","CLAIM_ID" },
                                                        {"QuotationNumber","QUOTATION_NUMBER" },
                                                        {"QuotationStatusCode","QUOTATION_STATUS_CODE" },
                                                        {"VendorEId","VENDOR_EID" },
                                                        {"QuotationDescription","QUOTATION_DESCRIPTION" },
                                                        {"QuotationComments","QUOTATION_COMMENTS" },
                                                        {"ExpirationDate","EXPIRATION_DATE" }

        };
        /// <summary>
        /// Gets or sets the Quotation Identifier.
        /// </summary>
        /// <value>The Quotation Identifier.</value>
        public int QuotationId { get { return GetFieldInt("QUOTATION_ID"); } set { SetField("QUOTATION_ID", value); } }

        /// <summary>
        /// Gets or sets the Quotation Type.
        /// </summary>
        /// <value>The Quotation Type.</value>
        public int QuotationType
        {
            get { return GetFieldInt("QUOTATION_TYPE"); }
            set
            {
                SetField("QUOTATION_TYPE", value);
                if (value == Context.LocalCache.GetCodeId("VQ", "QUOTATION_TYPE"))
                {
                    ParentKeyFieldName = "ROW_ID";
                    this.m_sParentClassName = "UnitXClaim";
                }
                else if (value == Context.LocalCache.GetCodeId("PQ", "QUOTATION_TYPE"))
                {
                    if (this.FormName != null && this.FormName.Equals("claimpc"))
                    {
                        ParentKeyFieldName = "CLAIM_ID";
                        this.m_sParentClassName = "Claim";
                    }
                    else
                    {
                        ParentKeyFieldName = "ROW_ID";
                        this.m_sParentClassName = "ClaimXPropertyLoss";
                    }

                }
            }
        }
        /// <summary>
        /// Gets or sets the Row Identifier.
        /// </summary>
        /// <value>The Row Identifie.</value>
        public int RowId
        {
            get { return GetFieldInt("ROW_ID"); }
            set
            {
                int prevId = this.RowId;
                SetField("ROW_ID", value);
                
                m_isParentStale |= (this.RowId != prevId);
            }
        }
        /// <summary>
        /// Gets or sets the Claim Identifier.
        /// </summary>
        /// <value>The Claim Identifier.</value>
        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }
        /// <summary>
        /// Gets or sets the Quotation Number.
        /// </summary>
        /// <value>The Quotation Number.</value>
        public string QuotationNumber { get { return GetFieldString("QUOTATION_NUMBER"); } set { SetField("QUOTATION_NUMBER", value); } }
        /// <summary>
        /// Gets or sets the Quotation Status Code.
        /// </summary>
        /// <value>The Quotation Status Code.</value>
        [ExtendedTypeAttribute(RMExtType.Code, "CLAIM_STATUS")]
        public int QuotationStatusCode { get { return GetFieldInt("QUOTATION_STATUS_CODE"); } set { SetField("QUOTATION_STATUS_CODE", value); } }
        /// <summary>
        /// Gets or sets the Expiration Date.
        /// </summary>
        /// <value>The Expiration Date.</value>
        public string ExpirationDate { get { return GetFieldString("EXPIRATION_DATE"); } set { SetField("EXPIRATION_DATE", Conversion.GetDate(value)); } }
        /// <summary>
        /// Gets or sets the VendorEid.
        /// </summary>
        /// <value>The VendorEid.</value>
        //public int VendorEId { get { return GetFieldInt("VENDOR_EID"); } set { SetField("VENDOR_EID", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int VendorEId
        {
            get { return GetFieldInt("VENDOR_EID"); }
            set
            {
                SetFieldAndNavTo("VENDOR_EID", value, "VendorEntity");
            }
        }
        /// <summary>
        /// Gets or sets the Quotation Description.
        /// </summary>
        /// <value>The Quotation Description.</value>
        public string QuotationDescription { get { return GetFieldString("QUOTATION_DESCRIPTION"); } set { SetField("QUOTATION_DESCRIPTION", value); } }
        /// <summary>
        /// Gets or sets the Quotation Comments.
        /// </summary>
        /// <value>The Quotation Comments.</value>
        public string QuotationComments { get { return GetFieldString("QUOTATION_COMMENTS"); } set { SetField("QUOTATION_COMMENTS", value); } }
		/// <summary>
        /// Gets or sets the Form Name.
        /// </summary>
        /// <value>The Form Name.</value>
        public string FormName { get; set ;}


        #endregion
        #region	Child List
        //String array of the form {{ChildName1,ChildType1}{ChildName2,ChildType2}...}
        private readonly string[,] sChildren = {
            {"QuotationDetailsList","QuotationDetailsList"},
              {"VendorEntity","Entity"}
            };
        #endregion
        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);
            this.SetFieldAndNavTo("VENDOR_EID", this.VendorEId, "VendorEntity", true);
        }

        internal ClaimXQuotation(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {
            this.m_sTableName = "CLAIM_X_QUOTATION";
            this.KeyFieldName = "QUOTATION_ID";
            this.m_sFilterClause = "";
			this.SysUXFormIdName = "quotationId";
            base.InitFields(sFields);
            base.InitChildren(sChildren);
            base.Initialize();
        }

        internal void SetVendorEntity(Entity objEntity)
        {
            base.m_Children["VendorEntity"] = objEntity;
        }
        public Entity VendorEntity
        {
            get
            {
                Entity objItem = base.m_Children["VendorEntity"] as Entity;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("VendorEntity", (objItem as DataObject), this.VendorEId) as Entity;

                return objItem;
            }
        }
        //Override allow create on demand of parent event
        public override IDataModel Parent
        {
            get
            {
                if (base.Parent == null ||
                   base.Parent.IsStale ||
                   (this as IDataModel).IsStale)
                {
                    base.Parent = Context.Factory.GetDataModelObject(this.m_sParentClassName, true);
                    m_isParentStale = false;
                    if (this.RowId != 0)
                        (base.Parent as DataObject).MoveTo(this.RowId);
                }
                
                return base.Parent;
            }
            set
            {
                base.Parent = value;
            }
        }

        protected override void OnBuildNewUniqueId()
        {
            base.OnBuildNewUniqueId();

            if (string.IsNullOrEmpty(this.QuotationNumber))
                this.QuotationNumber = GetQuotationNumber();
        }

        private string GetQuotationNumber()
        {
#if NO_SCRIPT
#else
            Context.ScriptEngine.RunScriptMethod("GenerateQuotationNumber", this);
#endif
            if (!string.IsNullOrEmpty(this.QuotationNumber))
                return this.QuotationNumber;

            return this.QuotationNumber = Context.LocalCache.GetShortCode(this.QuotationType) + DateTime.Now.ToString("MMddyyyy") + this.QuotationId;
        }
        
        internal override void OnChildInit(string childName, string childType)
        {
            base.OnChildInit(childName, childType);
            switch (childType)
            {
                case "Entity":
                    switch (childName)
                    {

                        case "VendorEntity":
                            Entity objEnt = (base.m_Children[childName] as Entity);
                            objEnt.EntityTableId = Context.LocalCache.GetTableId(Globalization.IndividualGlossaryTableNames.VENDOR.ToString());
                            objEnt.SetLockEntityTableChange(false);
                            objEnt.SetLockMoveNavigation(true);
                            objEnt.DataChanged = false;
                            break;
                    }
                    break;

            }
        }

        //Handle any sub-object(s) for which we need the key in our own table.
        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            // If Entity is involved we save this first (in case we need the EntityId.)
            if (childName == "VendorEntity")
            {
                if ((childValue as Entity).EntityTableId == 0)
                    (childValue as Entity).EntityTableId = Context.LocalCache.GetTableId(Globalization.BusinessGlossaryTableNames.VENDOR.ToString());
                (childValue as IPersistence).Save();
                this.m_Fields["VENDOR_EID"] = (childValue as Entity).EntityId;
            }
        }

        //Protect Entities that should not be deleted.
        internal override void OnChildDelete(string childName, IDataModel childValue)
        {
            if (childName == "VendorEntity")
                return;
            base.OnChildDelete(childName, childValue);
        }
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {

            switch (childName)
            {

                case "QuotationDetailsList":
                    itemValue.Parent = this;
                    (itemValue as QuotationDetails).QuotationId = this.QuotationId;
                    base.OnChildItemAdded(childName, itemValue);
                    break;

            }


        }
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {

            //Sets all parent foreign keys in the case of a	new	Entity Record Save.
            switch (childName)
            {

                case "QuotationDetailsList":
                    foreach (QuotationDetails itemValue in (childValue as DataCollection))
                        itemValue.QuotationId = this.QuotationId;
                    (childValue as IPersistence).Save();
                    break;

            }
            base.OnChildPostSave(childName, childValue, isNew);


        }        
        
        /// <summary>
        /// UnitXVehicleQuotationList
        /// </summary>
        public QuotationDetailsList QuotationDetailsList
        {
            get
            {
                QuotationDetailsList objList = base.m_Children["QuotationDetailsList"] as QuotationDetailsList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        #region Supplemental Fields Exposed
        //Supplementals are implemented in the base class but not exposed externally.
        //This allows the derived class to control whether the object appears to have
        //supplementals or not. 
        //Entity exposes Supplementals.
        internal override string OnBuildSuppTableName()
        {
            return "QUOTATION_SUPP";
        }

        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }

        public static string ParentKeyFieldName { get; private set; } = "ROW_ID";

        #endregion

    }
}