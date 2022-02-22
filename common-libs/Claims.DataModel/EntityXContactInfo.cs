/**********************************************************************************************
 *   Date     |  MITS   | Programmer | Description                                            *
 **********************************************************************************************
 * 02/19/2014 | 34276  | anavinkumars   | Added Contact_Type for any contact type
 **********************************************************************************************/
using System;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for EntityXContactInfo.
    /// </summary>
    [Claims.DataModel.Summary("ENT_X_CONTACTINFO","CONTACT_ID", "ContactName")]
	public class EntityXContactInfo : DataObject
	{
		#region Database Field List
		private readonly string[,] sFields = {
										{"ContactId","CONTACT_ID"},
									   {"EntityId","ENTITY_ID"},
									   {"ContactName","CONTACT_NAME"},
									   {"Title","TITLE"},
									   {"Initials","INITIALS"},
									   {"Addr1","ADDR1"},
									   {"Addr2","ADDR2"},
                                       {"Addr3","ADDR3"},
									   {"Addr4","ADDR4"},
									   {"City","CITY"},
									   {"State","STATE_ID"},
										{"ZipCode","ZIP_CODE"},
										{"Phone","PHONE1"},
										{"Fax","FAX_NUMBER"},
										{"Email","EMAIL_ADDRESS"},
                                        {"EmailAck","EMAIL_ACK"}, //added by navdeep
                                        {"EmailFroi","EMAIL_FROI"},
                                        {"EmailAcord","EMAIL_ACORD"},
                                        //{"LineofBusCode","LINE_OF_BUS_CODE"},
                                        {"ContactType","CONTACT_TYPE_CODE"}, //MITS:34276 Contact Type
                                        {"Primary","PRIMARY_FLAG"}, 
                                        {"SocialId","SOCIAL_ID"},                                        
                                        {"PhoneTypeCode","PHONE1_TYPE_CODE"},
										{"FaxTypeCode","FAX_TYPE_CODE"},
										{"EmailTypeCode","EMAIL_TYPE_CODE"},
                                        {"SocialIdTypeCode","SOCIAL_ID_TYPE_CODE"},
                                        {"AddressId","ADDRESS_ID"}, 
                                        { "Country", "COUNTRY_CODE"},//RMA-82595
                                        { "County", "COUNTY"},//for RMA-83944
                                        { "AddedByUser", "ADDED_BY_USER"},
                                        { "UpdatedByUser", "UPDATED_BY_USER"},
                                        { "DttmRcdAdded", "DTTM_RCD_ADDED"},
                                        { "DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"}
		};

		public int  ContactId{get{  return GetFieldInt("CONTACT_ID");}set{ SetField("CONTACT_ID",value);}}
		public int EntityId{get{ return GetFieldInt("ENTITY_ID");}set{SetField("ENTITY_ID",value);}}
		public string ContactName{get{ return GetFieldString("CONTACT_NAME");}set{SetField("CONTACT_NAME",value);}}
		public string Title{get{ return GetFieldString("TITLE");}set{SetField("TITLE",value);}}
		public string Initials{get{ return GetFieldString("INITIALS");}set{SetField("INITIALS",value);}}
		public string Addr1{get{ return GetFieldString("ADDR1");}set{SetField("ADDR1",value);}}
		public string Addr2{get{ return GetFieldString("ADDR2");}set{SetField("ADDR2",value);}}
        public string Addr3 { get { return GetFieldString("ADDR3"); } set { SetField("ADDR3", value); } }
        public string Addr4 { get { return GetFieldString("ADDR4"); } set { SetField("ADDR4", value); } }
		public string City{get{ return GetFieldString("CITY");}set{SetField("CITY",value);}}
        [ExtendedTypeAttribute(RMExtType.Code,"STATES")]
        public int State{get{ return GetFieldInt("STATE_ID");}set{SetField("STATE_ID",value);}}
		public string ZipCode{get{ return GetFieldString("ZIP_CODE");}set{SetField("ZIP_CODE",value);}}
		public string Phone{get{ return GetFieldString("PHONE1");}set{SetField("PHONE1",value);}}
		public string Fax{get{ return GetFieldString("FAX_NUMBER");}set{SetField("FAX_NUMBER",value);}}
        public string SocialId { get { return GetFieldString("SOCIAL_ID"); } set { SetField("SOCIAL_ID", value); } }
		public string Email{get{ return GetFieldString("EMAIL_ADDRESS");}set{SetField("EMAIL_ADDRESS",value);}}
        //added by navdeep for Chubb
        public bool EmailAck { get { return GetFieldBool("EMAIL_ACK"); } set { SetField("EMAIL_ACK", value); } }
        public bool EmailFroi { get { return GetFieldBool("EMAIL_FROI"); } set { SetField("EMAIL_FROI", value); } }
        public bool EmailAcord { get { return GetFieldBool("EMAIL_ACORD"); } set { SetField("EMAIL_ACORD", value); } }
        //[ExtendedTypeAttribute(RMExtType.Code, "LINE_OF_BUSINESS")]
        //public string LineofBusCode { get { return GetFieldString("LINE_OF_BUS_CODE"); } set { SetField("LINE_OF_BUS_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ENT_CONTACT_TYPE")]
        public int ContactType { get { return GetFieldInt("CONTACT_TYPE_CODE"); } set { SetField("CONTACT_TYPE_CODE", value); } }//MITS:34276 Contact Type
        public int Primary { get { return GetFieldInt("PRIMARY_FLAG"); } set { SetField("PRIMARY_FLAG", value); } }   //rsaini31-RMA-54887
        [ExtendedTypeAttribute(RMExtType.Code, "SOCIAL_TYPES")]    
        public int SocialIdTypeCode { get { return GetFieldInt("SOCIAL_ID_TYPE_CODE"); } set { SetField("SOCIAL_ID_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PHONES_CODES")]     
        public int PhoneTypeCode { get { return GetFieldInt("PHONE1_TYPE_CODE"); } set { SetField("PHONE1_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "FAX_TYPES")]        
        public int FaxTypeCode { get { return GetFieldInt("FAX_TYPE_CODE"); } set { SetField("FAX_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "EMAIL_TYPE")]       
        public int EmailTypeCode { get { return GetFieldInt("EMAIL_TYPE_CODE"); } set { SetField("EMAIL_TYPE_CODE", value); } }
        public int AddressId { get { return GetFieldInt("ADDRESS_ID"); } set { SetField("ADDRESS_ID", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }

        [ExtendedTypeAttribute(RMExtType.Code, "COUNTRY")]
        public int Country { get { return GetFieldInt("COUNTRY_CODE"); } set { SetField("COUNTRY_CODE", value); } }//RMA-82595
         public string County { get { return GetFieldString("COUNTY"); } set { SetField("COUNTY", value); } }//for RMA-83944

		#endregion
        //Geeta Mits 18718 : Child Implemented for Acord Comma Seperated List Issue
        #region Child Implementation

        private readonly string[,] sChildren = {{"LineofBusList","DataSimpleList"},
                                         {"ContactXPhoneInfoList","ContactXPhoneInfoList"}
									  };

        // Lock Entity Tables
        // Also Initialize SimpleList with desired table, field details.
        override internal void OnChildInit(string childName, string childType)
        {
            //Do default per-child processing.
            base.OnChildInit(childName, childType);

            //Do any custom per-child processing.
            switch (childType)
            {                
                case "DataSimpleList": //There's currently only one so just assume it's LineofBusList.                    
                    DataSimpleList objList = base.m_Children[childName] as DataSimpleList;
                    objList.Initialize("LINE_OF_BUS_CODE", "CONTACT_LOB", "CONTACT_ID");
                    break;
            }
        }        
                
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "ContactXPhoneInfoList":
                    itemValue.Parent = this;
                    (itemValue as ContactXPhoneInfo).ContInfoRowId = this.ContactId;
                    break;
            }
            base.OnChildItemAdded(childName, itemValue);
        }
        //Handle child saves.  Set the current key into the children since this could be a new record.
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "LineofBusList":
                    (childValue as DataSimpleList).SetKeyValue(this.ContactId);                    
                    (childValue as DataSimpleList).SaveSimpleList();
                    break;                
                case "ContactXPhoneInfoList":
                        foreach (ContactXPhoneInfo itemValue in (childValue as ContactXPhoneInfoList))
                            itemValue.ContInfoRowId = this.ContactId;
                    (childValue as IPersistence).Save();
                    break;                
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        internal override void OnChildDelete(string childName, IDataModel childValue)
        {
            switch (childName)
            {
                case "LineofBusList":
                    string sSQL = String.Format("DELETE FROM CONTACT_LOB WHERE CONTACT_ID={0}", ContactId);
                    Context.DbConn.ExecuteNonQuery(sSQL, Context.DbTrans);	
                break;
            }            
        }

        [ExtendedTypeAttribute(RMExtType.CodeList, "LINE_OF_BUSINESS")]
        public DataSimpleList LineofBusList
        {
            get
            {
                DataSimpleList objList = base.m_Children["LineofBusList"] as DataSimpleList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                {
                    objList.LoadSimpleList(String.Format("SELECT LINE_OF_BUS_CODE FROM CONTACT_LOB WHERE CONTACT_ID={0}", KeyFieldValue));					                
                }
                return objList;
            }
        }    
          
        #endregion


		internal EntityXContactInfo(bool isLocked,Context context):base(isLocked, context)
		{
			this.Initialize();
		}
        public ContactXPhoneInfoList ContactXPhoneInfoList
        {
            get
            {
                ContactXPhoneInfoList objList = base.m_Children["ContactXPhoneInfoList"] as ContactXPhoneInfoList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                {
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                }
                return objList;
            }
        }
		
		new private void Initialize()
		{
			this.m_sTableName = "ENT_X_CONTACTINFO";
			this.KeyFieldName = "CONTACT_ID";
			this.m_sFilterClause = "";
			base.InitFields(sFields);
			base.InitChildren(sChildren);
			this.m_sParentClassName = "Entity";
			base.Initialize();
		}
	}
}