using Claims.Common;
namespace Claims.DataModel
{
    [Claims.DataModel.Summary("ENTITY_X_ADDRESSES", "ROW_ID")]//RMA-8753 nshah28(Added by ashish)
    public class EntityXAddresses:DataObject
    {
        #region Database Field List
        private readonly string[,] sFields ={
                                         {"RowId", "ROW_ID"},      //RMA-8753 nshah28(Added by ashish)
                                         { "AddressId","ADDRESS_ID"},
                                         { "EntityId","ENTITY_ID"},
                                         { "Email", "EMAIL_ADDRESS"},	
                                         { "Fax", "FAX_NUMBER"}, 
                                         { "PrimaryAddress","PRIMARY_ADD_FLAG"},
                                         {"EffectiveDate", "EFFECTIVE_DATE"}, //mbahl3 mits 30221
                                         {"ExpirationDate", "EXPIRATION_DATE"}, //mbahl3 mits 30221
                                         { "AddedByUser", "ADDED_BY_USER"},//RMA-8753 nshah28(Added by ashish)
                                         { "UpdatedByUser", "UPDATED_BY_USER"},//RMA-8753 nshah28(Added by ashish)
                                         { "DttmRcdAdded", "DTTM_RCD_ADDED"},//RMA-8753 nshah28(Added by ashish)
                                         { "DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},//RMA-8753 nshah28(Added by ashish)
										{ "AddressType", "ADDRESS_TYPE_CODE"} //MITS:34276 Entity Address Type
                                 };
       // public string LegacyUniqueIdentifier { get { return GetFieldString("LEGACY_UNIQUE_IDENTIFIER"); } set { SetField("LEGACY_UNIQUE_IDENTIFIER", value); } }//RMA-8753 nshah28(Added by ashish)
        //mbahl3 mits 30221
        public string EffectiveDate { get { return GetFieldString("EFFECTIVE_DATE"); } set { SetField("EFFECTIVE_DATE", Conversion.GetDate(value)); } }
        public string ExpirationDate { get { return GetFieldString("EXPIRATION_DATE"); } set { SetField("EXPIRATION_DATE", Conversion.GetDate(value)); } }
        //mbahl3 mits 30221
        public int RowId { get { return GetFieldInt("ROW_ID"); } set { SetField("ROW_ID", value); } }//RMA-8753 nshah28(Added by ashish)
        public int AddressId { get { return GetFieldInt("ADDRESS_ID"); } set { SetField("ADDRESS_ID", value); } }
        public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }
        
        public string Email { get { return GetFieldString("EMAIL_ADDRESS"); } set { SetField("EMAIL_ADDRESS", value); } }
        public string Fax { get { return GetFieldString("FAX_NUMBER"); } set { SetField("FAX_NUMBER", value); } }
        public int PrimaryAddress { get { return GetFieldInt("PRIMARY_ADD_FLAG"); } set { SetField("PRIMARY_ADD_FLAG", value); } }
        //RMA-8753 nshah28(Added by ashish) Start
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        //RMA-8753 nshah28(Added by ashish) End
         // mits35925 start
        //public int AddressSeqNum { get { return GetFieldInt("ADDRESS_SEQ_NUM"); } set { SetField("ADDRESS_SEQ_NUM", value); } }//RMA-8753 nshah28(Added by ashish)
        //mits 35925 end
 //MITS:34276 Entity Address Type START 
        [ExtendedTypeAttribute(RMExtType.Code, "ADDRESS_TYPE")]
        public int AddressType { get { return GetFieldInt("ADDRESS_TYPE_CODE"); } set { SetField("ADDRESS_TYPE_CODE", value); } }
        //MITS:34276 Entity Address Type END 
        #endregion
		//Ashish Ahuja Address Master RMA-8753 START
        private readonly string[,] sChildren = {
                                      { "Address", "Address"} 
                                      };
		//Ashish Ahuja Address Master RMA-8753 END
        internal EntityXAddresses(bool isLocked, Context context): base(isLocked, context)
        {
            this.Initialize();
        }
       new private void Initialize()
		{

            this.m_sTableName = "ENTITY_X_ADDRESSES";
            this.KeyFieldName = "ROW_ID";//RMA-8753 nshah28(Added by ashish)
			this.m_sFilterClause = "";

			//Add all object Fields into the Field Collection from our Field List.
			base.InitFields(sFields);
            //Add all object Children into the Children	collection from	our	"sChildren"	list.
            base.InitChildren(sChildren);//RMA-8753 nshah28(Added by ashish)
			this.m_sParentClassName = "ENTITY";
			base.Initialize();

		}
        public Address Address
        {
            get
            {
                Address objItem = base.m_Children["Address"] as Address;
                if ((objItem as IDataModel).IsStale)
                    objItem = this.CreatableMoveChildTo("Address", (objItem as DataObject), this.AddressId) as Address;
                return objItem;
            }
        }
        internal override void LoadData(Claims.Db.DbReader objReader)
        {
            base.LoadData(objReader);
            this.SetFieldAndNavTo("ADDRESS_ID", this.AddressId, "Address", true);
        }
        //AA
        protected override bool OnForceParentSave()
        {
            return false;
        }
        //RMA-8753 nshah28(Added by ashish)
        internal override void OnChildPreSave(string childName, IDataModel childValue)
        {
            //rkulavil:RMA-50788 ends
            switch (childName)
            { //RMA-8753(Adding a condition)

                case "Address":
                    if ((childValue as Address).Isdupeoverride != "IsSaveDup") // RMA-8753 for Dup popup(RMA-14262) nshah28
                    {
                        this.AddressId = CommonFunctions.CheckAddressDuplication(this.Address.SearchString, this.Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.DbConnLookup);
                        this.Address.AddressId = this.AddressId;
                    }
                    string county = this.Address.County;
                    if (this.AddressId == 0 || (childValue as Address).DataChanged)
                    {
                        if (this.AddressId > 0)
                        {
                            (childValue as Address).MoveTo(this.AddressId);
                        }
                        (childValue as Address).County = county;
                        (childValue as Address).Save();
                        this.AddressId = (childValue as Address).AddressId;
                    }

                    break;
            }
        }
        internal override void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "Address":
                    break;
            }
        }
				//Ashish Ahuja Address Master RMA-8753 END
		//RMA-8753 nshah28(Added by ashish)
        internal override void OnChildDelete(string childName, IDataModel childValue)
        {
            if (childName == "Address")
                return;
            base.OnChildDelete(childName, childValue);
        }
    }
}
