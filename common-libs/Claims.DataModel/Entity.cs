/**********************************************************************************************
 *   Date     |  MITS   | Programmer | Description                                            *
 **********************************************************************************************
 * 02/10/2014 | 34276  | achouhan3   | changes req for Entity ID Number and ID Number Type
 **********************************************************************************************/
using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using System.Linq;
using System.Xml;

namespace Claims.DataModel
{
    ///	<summary>
    ///	Summary	description	for	Entity.
    ///	</summary>
    [Claims.DataModel.Summary("ENTITY", "ENTITY_ID")]
    public class Entity : DataObject
    {
        public override string Default
        {
            get
            {
                if (this.FirstName != "")
                    return this.GetLastFirstName();
                else
                    return this.LastName;
            }
        }

        //Book-Keeping for Locking Modes
        protected bool m_LockEntityTableChange = false;
        protected bool m_LockMoveNavigation = false;

        //mits 35925 end
        #region	Database Field List
        private readonly string[,] sFields =
            {
            { "County", "COUNTY"},
            { "BusinessTypeCode", "BUSINESS_TYPE_CODE"},
            { "NatureOfBusiness", "NATURE_OF_BUSINESS"},
            { "SicCode", "SIC_CODE"},
            { "SicCodeDesc", "SIC_CODE_DESC"},
            { "WcFillingNumber", "WC_FILING_NUMBER"},
            { "EntityId", "ENTITY_ID"},
            { "EntityTableId", "ENTITY_TABLE_ID"},
            { "LastName", "LAST_NAME"},
            { "LastNameSoundex", "LAST_NAME_SOUNDEX"},
            { "FirstName", "FIRST_NAME"},
            { "AlsoKnownAs", "ALSO_KNOWN_AS"},
            { "Abbreviation", "ABBREVIATION"},
            { "CostCenterCode", "COST_CENTER_CODE"},
            { "Addr1", "ADDR1"},
            { "Addr2", "ADDR2"},
            { "Addr3", "ADDR3"},
            { "Addr4", "ADDR4"},
            { "City", "CITY"},
{ "CountryCode", "COUNTRY_CODE"},
{ "StateId", "STATE_ID"},
{ "ZipCode", "ZIP_CODE"},
{ "ParentEid", "PARENT_EID"},
{ "TaxId", "TAX_ID"},
{ "Contact", "CONTACT"},
{ "Comments", "COMMENTS"},
{ "EmailTypeCode", "EMAIL_TYPE_CODE"},
{ "EmailAddress", "EMAIL_ADDRESS"},
{ "SexCode", "SEX_CODE"},
{ "BirthDate", "BIRTH_DATE"},
{ "Phone1", "PHONE1"},
{ "Phone2", "PHONE2"},
{ "FaxNumber", "FAX_NUMBER"},
{"DttmRcdAdded","DTTM_RCD_ADDED"},
{"DttmRcdLastUpd","DTTM_RCD_LAST_UPD"},
{"EstablishmentId","ESTABLISHMENT_ID"},
{"OshaSubmittedDateTime","OSHA_SUBMITTED_DATETIME"},
{"UpdatedByUser","UPDATED_BY_USER"},
{"AddedByUser","ADDED_BY_USER"},
{ "DeletedFlag", "DELETED_FLAG"},
{ "TriggerDateField", "TRIGGER_DATE_FIELD"},
{ "EffStartDate", "EFF_START_DATE"},
{ "EffEndDate", "EFF_END_DATE"},
{ "Parent1099EID", "PARENT_1099_EID"},
{ "Entity1099Reportable", "REPORT_1099_FLAG"},
{ "MiddleName", "MIDDLE_NAME"},
{ "Title", "TITLE"},
{ "NaicsCode", "NAICS_CODE"},
{ "RMUserId", "RM_USER_ID"},
{ "FreezePayments", "FREEZE_PAYMENTS"},
{ "Deceased","DECEASED"},
{"HTMLComments","HTMLCOMMENTS"},
{"OrganizationType","ORGANIZATION_TYPE"},
{"NPINumber","NPI_NUMBER"},
{"HBRAmt","HOSPITAL_AMT"},
{"HBRFeeLines","HOSPITAL_LINES"},
{"MBRAmt","MEDICAL_AMT"},
{"MBRFeeLines","MEDICAL_LINES"},
{"MMSEATINEditFlag","MMSEA_TIN_EDT_FLAG"},
{"EmailPassword","FROI_ACORD_PASSWORD"},
{"AutoDiscFlg","DISCOUNT_FLAG"},
{"TimeZoneTracking","TIME_ZONE_TRACKING"},
{"TimeZoneCode","TIME_ZONE_CODE"},
{"AutoDiscount","AUTO_DISCOUNT"},
{"EntityApprovalStatusCode","ENTITY_APPROVAL_STATUS"},
{"RejectReasonText","ENTITY_REJECT_COMMENTS"},
{"RejectReasonText_HTMLComments","ENTITY_REJECT_HTMLCOMMENTS"},
{"OverrideOfacCheck","OVERRIDE_OFAC_CHECK"},
{"CurrencyType", "ORG_CURR_CODE"},
{"IDType", "ID_TYPE"},
{"LegalName","LEGAL_NAME"},
{"EffectiveDate", "EFFECTIVE_DATE"},
{"ExpirationDate", "EXPIRATION_DATE"},
{"Prefix", "PREFIX"},
{"SuffixCommon", "SUFFIX_COMMON"},
{"SuffixLegal", "SUFFIX_LEGAL"},
{"ReferenceNumber", "REFERENCE_NUMBER"},
{"ClientSequenceNumber", "CLIENT_SEQ_NUM"},
{"NameType","NAME_TYPE"},
{"AdjusterEId", "ASSIGNADJ_EID"},
{"LegacyUniqueIdentifier","LEGACY_UNIQUE_IDENTIFIER"},
{"NcciCarrierCode","NCCI_CARRIER_CODE"},
{"GSTRegistered","GST_REGISTERED"},
{"GSTNumber","GST_NUMBER"},
{"GSTStatus","GST_STATUS"},
{"DUNSNumber", "CLUE_DUNS_NUM"},
{"AUSTetraNumber", "CLUE_AUS_TETRA_NUM"},
{"ExperianBIN", "CLUE_EXPN_BIN_NUM"},
{"ContactFaxType", "CONT_FAX_TYPE" },
                                    {"ContactEmailType","CONT_EMAIL_TYPE"},
                                    {"ContactPhoneType" ,"CONT_PHONE_TYPE"},
                                    {"ContactPhone","CONT_PHONE" },
                                    {"ContactFax","CONT_FAX"},
                                    {"ContactEmail","CONT_EMAIL" }//neha goel MITS#36916 PMC gap 7 CLUE - RMA - 5499
		};

        [ExtendedTypeAttribute(RMExtType.Code, "FAX_TYPES")]
        public int ContactFaxType { get { return GetFieldInt("CONT_FAX_TYPE"); } set { SetField("CONT_FAX_TYPE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "EMAIL_TYPE")]
        public int ContactEmailType { get { return GetFieldInt("CONT_EMAIL_TYPE"); } set { SetField("CONT_EMAIL_TYPE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "PHONES_CODES")]
        public int ContactPhoneType { get { return GetFieldInt("CONT_PHONE_TYPE"); } set { SetField("CONT_PHONE_TYPE", value); } }
        public string ContactPhone { get { return GetFieldString("CONT_PHONE"); } set { SetField("CONT_PHONE", value); } }
        public string ContactEmail { get { return GetFieldString("CONT_EMAIL"); } set { SetField("CONT_EMAIL", value); } }
        public string ContactFax { get { return GetFieldString("CONT_FAX"); } set { SetField("CONT_FAX", value); } }

        public string GSTNumber { get { return GetFieldString("GST_NUMBER"); } set { SetField("GST_NUMBER", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "GST_STATUS")]
        public int GSTStatus { get { return GetFieldInt("GST_STATUS"); } set { SetField("GST_STATUS", value); } }


        public bool GSTRegistered { get { return GetFieldBool("GST_REGISTERED"); } set { SetField("GST_REGISTERED", value); } }

        public string LegacyUniqueIdentifier { get { return GetFieldString("LEGACY_UNIQUE_IDENTIFIER"); } set { SetField("LEGACY_UNIQUE_IDENTIFIER", value); } }
        //mbahl3 mits 30224
        public string EffectiveDate { get { return GetFieldString("EFFECTIVE_DATE"); } set { SetField("EFFECTIVE_DATE", Conversion.GetDate(value)); } }
        public string ExpirationDate { get { return GetFieldString("EXPIRATION_DATE"); } set { SetField("EXPIRATION_DATE", Conversion.GetDate(value)); } }
        //mbahl3 mits 30224
        //Ankit Start : Financial Enhancement - Prefix and Suffix Changes
        [ExtendedTypeAttribute(RMExtType.Code, "ENTITY_PREFIX")]
        public int Prefix { get { return GetFieldInt("PREFIX"); } set { SetField("PREFIX", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ENTITY_SUFFIX")]
        public int SuffixCommon { get { return GetFieldInt("SUFFIX_COMMON"); } set { SetField("SUFFIX_COMMON", value); } }
        public string SuffixLegal { get { return GetFieldString("SUFFIX_LEGAL"); } set { SetField("SUFFIX_LEGAL", value); } }
        //Ankit End
        //Ankit Start : Worked on MITS - 29721 - Adjuster Enhancement
        [ExtendedTypeAttribute(RMExtType.Entity, "ADJUSTERS")]
        public int AdjusterEId { get { return GetFieldInt("ASSIGNADJ_EID"); } set { SetField("ASSIGNADJ_EID", value); } }
        //Ankit End
        //mbahl3 mits:29316
        public int IDType { get { return GetFieldInt("ID_TYPE"); } set { SetField("ID_TYPE", value); } }
        //mbahl3 mits:29316
        //prashbiharis MITS:30225 
        public string LegalName { get { return GetFieldString("LEGAL_NAME"); } set { SetField("LEGAL_NAME", value); } }
        //prashbiharis MITS:30225
        public string County { get { return GetFieldString("COUNTY"); } set { SetField("COUNTY", value); } }
        public string NatureOfBusiness { get { return GetFieldString("NATURE_OF_BUSINESS"); } set { SetField("NATURE_OF_BUSINESS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "BUSINESS_TYPE")]
        public int BusinessTypeCode { get { return GetFieldInt("BUSINESS_TYPE_CODE"); } set { SetField("BUSINESS_TYPE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SIC_CODE")]
        public int SicCode { get { return GetFieldInt("SIC_CODE"); } set { SetField("SIC_CODE", value); } }
        public string SicCodeDesc { get { return GetFieldString("SIC_CODE_DESC"); } set { SetField("SIC_CODE_DESC", value); } }
        public string WcFillingNumber { get { return GetFieldString("WC_FILING_NUMBER"); } set { SetField("WC_FILING_NUMBER", value); } }
        public int EntityId { get { return GetFieldInt("ENTITY_ID"); } set { SetField("ENTITY_ID", value); } }
        public int EntityTableId
        {
            get { return GetFieldInt("ENTITY_TABLE_ID"); }
            set
            {
                int sEntityTableId = value;

                if (Context.InternalSettings.SysSettings.UseEntityRole && (sEntityTableId < 1005 || sEntityTableId > 1012))
                    sEntityTableId = 0;
                else if (m_LockEntityTableChange && this.EntityTableId != value)
                    throw new DataModelException(Globalization.GetString("Entity.EntityTableId.get.Exception.EntityTableIsLocked", this.Context.ClientId));
                SetField("ENTITY_TABLE_ID", sEntityTableId);
            }
        }
        public string LastName
        {
            get { return GetFieldString("LAST_NAME"); }
            set
            {
                SetField("LAST_NAME", value);
                // BSB 02.07.2006 Hack - Soundex defaulting to "000" causes dirty flag to flip for new
                // records during population.  
                // Just skip this if the record is new and value is null or empty string.
                if (!this.IsNew || (value != null && value != ""))
                    SetField("LAST_NAME_SOUNDEX", Utilities.FindSoundexValue(value));
            }
        }
        // address AddressDBSearchString for single entity 
        public string AddressDBSearchString
        {
            get
            {
                if (this.EntityXAddressesList?.Count > 0)
                {
                    EntityXAddresses primaryaddress = EntityXAddressesList.Cast<EntityXAddresses>().FirstOrDefault(x => x.PrimaryAddress != 0);
                    if (primaryaddress != null)
                    {
                        Address objAddress = primaryaddress.Address;
                        if (objAddress.PreviousObjectState != null)
                        {
                            if (CommonFunctions.PropertyExists(objAddress.PreviousObjectState, "SearchString"))
                            {
                                return objAddress.PreviousObjectState.SearchString;
                            }
                            else
                            {
                                return objAddress.SearchString;
                            }

                        }
                        else
                        {
                            return objAddress.SearchString;
                        }
                    }
                }
                return string.Empty;

            }

        }
        private bool? m_AddressVerifiedFlag;
        public bool AddressVerifiedFlag
        {
            get
            {
                if (m_AddressVerifiedFlag != null)
                {
                    return Conversion.ConvertObjToBool(m_AddressVerifiedFlag, base.Context.ClientId);
                }
                if (this.EntityId > 0 && this.EntityXAddressesList != null && this.EntityXAddressesList.Count > 0)
                {

                    EntityXAddresses primaryaddress = EntityXAddressesList.Cast<EntityXAddresses>().FirstOrDefault(x => x.PrimaryAddress != 0);
                    if (primaryaddress != null)
                    {
                        Address objAddress = primaryaddress.Address;
                        if (objAddress.PreviousObjectState != null)
                        {
                            if (CommonFunctions.PropertyExists(objAddress.PreviousObjectState, "AddressVerifiedFlag"))
                                return objAddress.PreviousObjectState.AddressVerifiedFlag;
                            else
                                return objAddress.AddressVerifiedFlag;
                        }
                        else
                            return objAddress.AddressVerifiedFlag;
                    }
                }
                return false;

            }
            set
            {
                m_AddressVerifiedFlag = value;
            }

        }
        private int? m_AddressId;
        public int AddressId
        {
            get
            {
                if (m_AddressId != null)
                {
                    return Conversion.ConvertObjToInt(m_AddressId, base.Context.ClientId);
                }
                if (this.EntityId > 0 && this.EntityXAddressesList != null && this.EntityXAddressesList.Count > 0)
                {
                    EntityXAddresses primaryaddress = EntityXAddressesList.Cast<EntityXAddresses>().FirstOrDefault(x => x.PrimaryAddress != 0);
                    if (primaryaddress != null)
                    {
                        Address objAddress = primaryaddress.Address;
                        if (objAddress.PreviousObjectState != null)
                        {
                            if (CommonFunctions.PropertyExists(objAddress.PreviousObjectState, "AddressId"))
                                return objAddress.PreviousObjectState.AddressId;
                            else
                                return objAddress.AddressId;
                        }
                        else
                            return objAddress.AddressId;
                    }

                }
                return 0;

            }
            set
            {
                m_AddressId = value;
            }

        }
        public string LastNameSoundex { get { return GetFieldString("LAST_NAME_SOUNDEX"); } }
        public string FirstName { get { return GetFieldString("FIRST_NAME"); } set { SetField("FIRST_NAME", value); } }
        public string AlsoKnownAs { get { return GetFieldString("ALSO_KNOWN_AS"); } set { SetField("ALSO_KNOWN_AS", value); } }
        public string Abbreviation { get { return GetFieldString("ABBREVIATION"); } set { SetField("ABBREVIATION", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "COST_CENTER")]
        public int CostCenterCode { get { return GetFieldInt("COST_CENTER_CODE"); } set { SetField("COST_CENTER_CODE", value); } }
        public string Addr1 { get { return GetFieldString("ADDR1"); } set { SetField("ADDR1", value); } }
        public string Addr2 { get { return GetFieldString("ADDR2"); } set { SetField("ADDR2", value); } }
        public string Addr3 { get { return GetFieldString("ADDR3"); } set { SetField("ADDR3", value); } }
        public string Addr4 { get { return GetFieldString("ADDR4"); } set { SetField("ADDR4", value); } }
        public string City { get { return GetFieldString("CITY"); } set { SetField("CITY", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "COUNTRY")]
        public int CountryCode { get { return GetFieldInt("COUNTRY_CODE"); } set { SetField("COUNTRY_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "STATES")]
        public int StateId { get { return GetFieldInt("STATE_ID"); } set { SetField("STATE_ID", value); } }
        public string ZipCode { get { return GetFieldString("ZIP_CODE"); } set { SetField("ZIP_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int ParentEid { get { return GetFieldInt("PARENT_EID"); } set { SetField("PARENT_EID", value); } }
        //public string TaxId{get{ return	GetFieldStringForTaxId("TAX_ID");}set{SetField("TAX_ID",value);}}
        //Deb MITS 25775 
        //mbahl3 mits:29316
        // public string TaxId { get { return GetFieldStringForTaxId("TAX_ID", "ID_TYPE"); } set { SetFieldForTaxId("TAX_ID", value, "ID_TYPE"); } }
        public string TaxId { get { return GetFieldStringForTaxId("TAX_ID", "COUNTRY_CODE"); } set { SetFieldForTaxId("TAX_ID", value); } } //added for RMA-24485 :aaggarwal29
        //mbahl3 mits:29316
        //skhare7 Start : Worked on JIRA - 1394
        public string UnMaskedTaxId
        {
            get
            {
                return GetFieldString("TAX_ID");
            }
        }
        //skhare7 End
        public string Contact { get { return GetFieldString("CONTACT"); } set { SetField("CONTACT", value); } }
        public string Comments { get { return GetFieldString("COMMENTS"); } set { SetField("COMMENTS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "EMAIL_TYPE")]
        public int EmailTypeCode { get { return GetFieldInt("EMAIL_TYPE_CODE"); } set { SetField("EMAIL_TYPE_CODE", value); } }
        public string EmailAddress { get { return GetFieldString("EMAIL_ADDRESS"); } set { SetField("EMAIL_ADDRESS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "SEX_CODE")]
        public int SexCode { get { return GetFieldInt("SEX_CODE"); } set { SetField("SEX_CODE", value); } }
        public string BirthDate { get { return GetFieldString("BIRTH_DATE"); } set { SetField("BIRTH_DATE", Conversion.GetDate(value)); } }
        public string Phone1 { get { return GetFieldString("PHONE1"); } set { SetField("PHONE1", value); } }
        public string Phone2 { get { return GetFieldString("PHONE2"); } set { SetField("PHONE2", value); } }
        public string FaxNumber { get { return GetFieldString("FAX_NUMBER"); } set { SetField("FAX_NUMBER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
        public string EstablishmentId { get { return GetFieldString("ESTABLISHMENT_ID"); } set { SetField("ESTABLISHMENT_ID", value); } }
        public string OshaSubmittedDateTime { get { return GetFieldString("OSHA_SUBMITTED_DATETIME"); } set { SetField("OSHA_SUBMITTED_DATETIME", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public bool DeletedFlag { get { return GetFieldBool("DELETED_FLAG"); } set { SetField("DELETED_FLAG", value); } }
        public bool Deceased { get { return GetFieldBool("DECEASED"); } set { SetField("DECEASED", value); } }
        public string TriggerDateField { get { return GetFieldString("TRIGGER_DATE_FIELD"); } set { SetField("TRIGGER_DATE_FIELD", value); } }
        public string EffStartDate { get { return GetFieldString("EFF_START_DATE"); } set { SetField("EFF_START_DATE", Conversion.GetDate(value)); } }
        public string EffEndDate { get { return GetFieldString("EFF_END_DATE"); } set { SetField("EFF_END_DATE", Conversion.GetDate(value)); } }
        [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int Parent1099EID { get { return GetFieldInt("PARENT_1099_EID"); } set { SetField("PARENT_1099_EID", value); } }
        public bool Entity1099Reportable { get { return GetFieldBool("REPORT_1099_FLAG"); } set { SetField("REPORT_1099_FLAG", value); } }
        public string MiddleName { get { return GetFieldString("MIDDLE_NAME"); } set { SetField("MIDDLE_NAME", value); } }
        public string Title { get { return GetFieldString("TITLE"); } set { SetField("TITLE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "NAICS_CODES")]
        public int NaicsCode { get { return GetFieldInt("NAICS_CODE"); } set { SetField("NAICS_CODE", value); } }
        //By Yatharth - to get/set Override Ofac Check
        public bool OverrideOfacCheck { get { return GetFieldBool("OVERRIDE_OFAC_CHECK"); } set { SetField("OVERRIDE_OFAC_CHECK", value); } }
        //By Yatharth- to get/set Time Zone Code
        [ExtendedTypeAttribute(RMExtType.Code, "TIME_ZONE_CODES")]
        public int TimeZoneCode { get { return GetFieldInt("TIME_ZONE_CODE"); } set { SetField("TIME_ZONE_CODE", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "RM_SYS_USERS")]
        public int RMUserId { get { return GetFieldInt("RM_USER_ID"); } set { SetField("RM_USER_ID", value); } }
        public bool FreezePayments { get { return GetFieldBool("FREEZE_PAYMENTS"); } set { SetField("FREEZE_PAYMENTS", value); } }
        //By Yatharth- to get/set Time Zone tracking
        public bool TimeZoneTracking { get { return GetFieldBool("TIME_ZONE_TRACKING"); } set { SetField("TIME_ZONE_TRACKING", value); } }
        //By Yatharth- to get/set Day Light Savings
        //public bool DayLightSavings { get { return GetFieldBool("DAY_LIGHT_SAVINGS"); } set { SetField("DAY_LIGHT_SAVINGS", value); } }
        // Start Naresh 9/20/2007 MI Forms Changes
        [ExtendedTypeAttribute(RMExtType.Code, "ORGANIZATION_TYPE")]
        public int OrganizationType { get { return GetFieldInt("ORGANIZATION_TYPE"); } set { SetField("ORGANIZATION_TYPE", value); } }
        // End Naresh 9/20/2007 MI Forms Changes
        // Start Gagan for MITS 11220       
        public string NPINumber { get { return GetFieldString("NPI_NUMBER"); } set { SetField("NPI_NUMBER", value); } }
        // End Gagan for MITS 11220     
        //start:troy9 HMI Health LOB - JIRA:RMA-27478 commenting it
        //[ExtendedTypeAttribute(RMExtType.Code, "ENTITY_STATUS")]
        //public int EntityStatus { get { return GetFieldInt("ENTITY_STATUS"); } set { SetField("ENTITY_STATUS", value); } }
        //end:troy9 HMI Health LOB
        //ADDED BY Navdeep  
        public string EmailPassword { get { return GetFieldString("FROI_ACORD_PASSWORD"); } set { SetField("FROI_ACORD_PASSWORD", value); } }
        //Animesh Inserted RMSC Bill Review  //skhare7 RMSC Merge 28397
        public int HBRFeeLines { get { return GetFieldInt("HOSPITAL_LINES"); } set { SetField("HOSPITAL_LINES", value); } }
        public double HBRAmt { get { return GetFieldDouble("HOSPITAL_AMT"); } set { SetField("HOSPITAL_AMT", value); } }
        public int MBRFeeLines { get { return GetFieldInt("MEDICAL_LINES"); } set { SetField("MEDICAL_LINES", value); } }
        public double MBRAmt { get { return GetFieldDouble("MEDICAL_AMT"); } set { SetField("MEDICAL_AMT", value); } }
        //Animesh Insertion Ends
        //sgoel6 Medicare 05/14/2009
        public bool MMSEATINEditFlag { get { return GetFieldBool("MMSEA_TIN_EDT_FLAG"); } set { SetField("MMSEA_TIN_EDT_FLAG", value); } }
        public bool AutoDiscFlg { get { return GetFieldBool("DISCOUNT_FLAG"); } set { SetField("DISCOUNT_FLAG", value); } }
        public double AutoDiscount { get { return GetFieldDouble("AUTO_DISCOUNT"); } set { SetField("AUTO_DISCOUNT", value); } }
        //public string HTMLComments{get{return GetFieldString("HTMLCOMMENTS");}set{SetField("HTMLCOMMENTS",value);}}
        public string HTMLComments { get { return GetFieldStringFallback("HTMLCOMMENTS", "COMMENTS"); } set { SetField("HTMLCOMMENTS", value); } }
        //Start rsushilaggar 05/05/2010 MITs 20606
        public string RejectReasonText { get { return GetFieldString("ENTITY_REJECT_COMMENTS"); } set { SetField("ENTITY_REJECT_COMMENTS", value); } }
        public string RejectReasonText_HTMLComments { get { return GetFieldStringFallback("ENTITY_REJECT_HTMLCOMMENTS", "ENTITY_REJECT_COMMENTS"); } set { SetField("ENTITY_REJECT_HTMLCOMMENTS", value); } }
        [ExtendedTypeAttribute(RMExtType.Code, "ENTITY_APPRV_REJ")]
        public int EntityApprovalStatusCode { get { return GetFieldInt("ENTITY_APPROVAL_STATUS"); } set { SetField("ENTITY_APPROVAL_STATUS", value); } }
        //End rsushilaggar
        [ExtendedTypeAttribute(RMExtType.Code, "CURRENCY_TYPE")]
        public int CurrencyType { get { return GetFieldInt("ORG_CURR_CODE"); } set { SetField("ORG_CURR_CODE", value); } }
        //Added for Froi Migration- Mits 33585,33586,33587
        public string WCFilingNumber
        {
            get
            {
                return this.WcFillingNumber;
            }
        }
        public string ReferenceNumber { get { return GetFieldString("REFERENCE_NUMBER"); } set { SetField("REFERENCE_NUMBER", value); } } // Praveen PI Changes
        public string ClientSequenceNumber { get { return GetFieldString("CLIENT_SEQ_NUM"); } set { SetField("CLIENT_SEQ_NUM", value); } }
        //  mits 35925 (dbisht6:removing all the refernce of ADDRESS_SEQ_NUM in code behind)
        // public string AddressSequenceNumber { get { return GetFieldString("ADDRESS_SEQ_NUM"); } set { SetField("ADDRESS_SEQ_NUM", value); } }
        //dbisht6 end
        [ExtendedTypeAttribute(RMExtType.Code, "ENTITY_NAME_TYPE")]
        public int NameType { get { return GetFieldInt("NAME_TYPE"); } set { SetField("NAME_TYPE", value); } }

        public int ClaimId { get; set; } = 0;
        //Ankit End
        //added by swati- RMA - 5497
        public string NcciCarrierCode { get { return GetFieldString("NCCI_CARRIER_CODE"); } set { SetField("NCCI_CARRIER_CODE", value); } }
        //change end here by swati- RMA - 5497
        //Neha Goel MITS# 36916 PMC Gap 7 CLUE --start- RMA - 5499
        public string DUNSNumber { get { return GetFieldString("CLUE_DUNS_NUM"); } set { SetField("CLUE_DUNS_NUM", value); } }
        public string AUSTetraNumber { get { return GetFieldString("CLUE_AUS_TETRA_NUM"); } set { SetField("CLUE_AUS_TETRA_NUM", value); } }
        public string ExperianBIN { get { return GetFieldString("CLUE_EXPN_BIN_NUM"); } set { SetField("CLUE_EXPN_BIN_NUM", value); } }
        //Neha Goel MITS# 36916 PMC Gap 7 CLUE --end- RMA - 5499
        #endregion
        #region	Child List
        //String array of the form {{ChildName1,ChildType1}{ChildName2,ChildType2}...}
        private readonly string[,] sChildren = {{"EntityXExposureList","EntityXExposureList"},
                {"EntityXCategoryList","EntityXCategoryList"},      //avipinsrivas start : Worked for Jira-15103 (Entity Category)
                {"EntityXOperatingAsList","EntityXOperatingAsList"},
                {"EntityXContactInfoList","EntityXContactInfoList"},
                {"EntityXSelfInsuredList","EntityXSelfInsuredList"},
                {"ClientLimitsList","ClientLimitsList"},
                {"JurisLicenseOrCodeList","JurisLicenseOrCodeList"},
                {"Instructions","EntInstructions"},
                {"CMMSEAXDataList","CMMSEAXDataList"},
                {"EntityXAddressesList","EntityXAddressesList"}, //Added Rakhi for R7:Add Employee Data Elements
                {"AddressXPhoneInfoList","AddressXPhoneInfoList"}, //Added Rakhi for R7:Add Employee Data Elements
                {"EntityXWithholding","EntityXWithholding"}, //smishra54: R8 Withholding Enhancement, MITS 26019
                {"EntityXSuperFunds","EntityXSuperFunds"},
                {"EntityXEntityIDTypeList","EntityXEntityIDTypeList"}, //MITS:34276-- Entity ID Type  
                {"EntityAppointmentList","EntityAppointmentList"},
                {"MedicalManagementList","MedicalManagementList"}
            };
        #endregion

        #region	Supplemental Fields	Exposed
        //Supplementals	are	implemented	in the base	class but not exposed externally.
        //This allows the derived class	to control whether the object appears to have
        //supplementals	or not.	
        //Entity exposes Supplementals.
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }
        #endregion


        internal Entity(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        new private void Initialize()
        {

            // base.Initialize();  //Moved after most init logic so	that scripting can be called successfully.

            this.m_sTableName = "ENTITY";
            this.KeyFieldName = "ENTITY_ID";
            this.m_sFilterClause = "";

            //Add all obect	Fields into	the	Field Collection from our Field	List.
            base.InitFields(sFields);

            //Add all object Children into the Children	collection from	our	"sChildren"	list.
            base.InitChildren(sChildren);
            this.m_sParentClassName = "";
            base.Initialize();	//Moved	after most init	logic so that scripting	can	be called successfully.

        }


        protected override void Clear()
        {
            int prevEntityTableId = this.EntityTableId;
            base.Clear();
            if (this.m_LockEntityTableChange)
                this.m_Fields["ENTITY_TABLE_ID"] = prevEntityTableId;

            this.DataChanged = false;
        }

        protected override bool OnForceParentSave()
        {
            return false;
        }

        internal override string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            string sSQL = CurrentSQL;
            string sExtendedFilterClause = m_sFilterClause;

            if (m_LockEntityTableChange)
            {
                if (sExtendedFilterClause != "")
                    sExtendedFilterClause += " AND ";
                sExtendedFilterClause += "ENTITY_TABLE_ID=" + this.EntityTableId;
            }

            if (this.HideDeletedRecords)
            {
                if (sExtendedFilterClause != "")
                    sExtendedFilterClause += " AND ";
                sExtendedFilterClause += "DELETED_FLAG=0";
            }

            if (sExtendedFilterClause != "")
                if (sSQL.IndexOf(" WHERE ") > -1)
                    sSQL += " AND (" + sExtendedFilterClause + ")";
                else
                    sSQL += " WHERE " + sExtendedFilterClause;

            return sSQL;
        }

        internal override string OnBuildDeleteSQL()
        {
            return String.Format("UPDATE ENTITY SET DELETED_FLAG = -1, DTTM_RCD_LAST_UPD= '{0}', UPDATED_BY_USER='{1}' WHERE ENTITY_ID={2}", Common.Conversion.ToDbDateTime(DateTime.Now), Context.RMUser.LoginName, EntityId);
        }

        // Cancel Deletion of Supplementals during "delete" of this object.
        internal override bool OnSuppDelete()
        {
            return false;
        }

        // This	is where for collection	items, the foreign key values on new items 
        // can be set by the parent	at the time	of collection membership.
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "EntityXExposureList":
                    itemValue.Parent = this;
                    (itemValue as EntityXExposure).EntityId = this.EntityId;
                    break;
                //avipinsrivas start : Worked for Jira-340
                case "EntityXCategoryList":
                    (itemValue as EntityXCategory).EntityId = this.EntityId;
                    break;
                //avipinsrivas End
                case "EntityXOperatingAsList":
                    itemValue.Parent = this;
                    (itemValue as EntityXOperatingAs).EntityId = this.EntityId;
                    break;
                case "EntityXContactInfoList":
                    itemValue.Parent = this;
                    (itemValue as EntityXContactInfo).EntityId = this.EntityId;
                    break;
                case "EntityXSelfInsuredList":
                    itemValue.Parent = this;
                    (itemValue as EntityXSelfInsured).EntityId = this.EntityId;
                    break;
                case "ClientLimitsList":
                    itemValue.Parent = this;
                    (itemValue as ClientLimits).ClientEid = this.EntityId;
                    break;
                case "JurisLicenseOrCodeList":
                    itemValue.Parent = this;
                    (itemValue as JurisLicenseOrCode).EntityId = this.EntityId;
                    break;
                case "CMMSEAXDataList":
                    itemValue.Parent = this;
                    (itemValue as CmmseaXData).EntityEID = this.EntityId;
                    break;
                case "EntityXAddressesList": //Added Rakhi for R7:Add Employee Data Elements
                    itemValue.Parent = this;
                    (itemValue as EntityXAddresses).EntityId = this.EntityId;
                    break;
                case "AddressXPhoneInfoList": //Added Rakhi for R7:Add Employee Data Elements
                    itemValue.Parent = this;
                    (itemValue as AddressXPhoneInfo).EntityId = this.EntityId;
                    break;
                case "EntityXEntityIDTypeList":  //MITS:34276-- Added for Entity ID Type 
                    itemValue.Parent = this;
                    (itemValue as EntityXEntityIDType).EntityId = this.EntityId;
                    break;
                case "EntityAppointmentList":
                    itemValue.Parent = this;
                    (itemValue as EntityAppointment).EmpEid = this.EntityId;
                    break;
                case "MedicalManagementList":
                    itemValue.Parent = this;
                    (itemValue as MedicalManagement).EmpEid = this.EntityId;
                    break;
            }
        }
        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            //Sets all parent foreign keys in the case of a	new	Entity Record Save.
            switch (childName)
            {
                case "EntityXExposureList":
                    PostSaveEntityXExposureList(childValue);
                    break;
                case "EntityXCategoryList":
                    PostSaveEntityXCategoryList(childValue, isNew);
                    break;
                case "EntityXOperatingAsList":
                    PostSaveEntityXOperatingAsList(childValue);
                    break;
                case "EntityXContactInfoList":
                    PostSaveEntityXContactInfoList(childValue);
                    break;
                case "EntityXSelfInsuredList":
                    PostSaveEntityXSelfInsuredList(childValue);
                    break;
                case "ClientLimitsList":
                    PostSaveClientLimitsList(childValue);
                    break;
                case "JurisLicenseOrCodeList":
                    PostSaveJurisLicenseOrCodeList(childValue);
                    break;
                case "Instructions":
                    (childValue as EntInstructions).EntityId = this.EntityId;
                    break;
                case "CMMSEAXDataList":
                    PostSaveCMMSEAXDataList(childValue);
                    break;
                case "EntityXAddressesList"://Added Rakhi for R7:Add Employee Data Elements
                    PostSaveEntityXAddressesList(childValue);
                    break;
                case "AddressXPhoneInfoList"://Added Rakhi for R7:Add Employee Data Elements
                    foreach (AddressXPhoneInfo itemValue in (childValue as DataCollection))
                        itemValue.EntityId = this.EntityId;
                    break;
                case "EntityXWithholding": //smishra54: R8 Withholding Enhancement, MITS 26019
                    (childValue as EntityXWithholding).EntityId = this.EntityId;
                    break;
                case "EntityXSuperFunds": //smishra54: R8 Withholding Enhancement, MITS 26019
                    (childValue as EntityXSuperFunds).EntityId = this.EntityId;
                    break;
                case "EntityXEntityIDTypeList":  //MITS:34276-- Added for Entity ID Type 
                    foreach (EntityXEntityIDType itemValue in (childValue as DataCollection))
                        itemValue.EntityId = this.EntityId;
                    break;
                case "EntityAppointmentList":
                    foreach (EntityAppointment itemValue in (childValue as DataCollection))
                        itemValue.EmpEid = this.EntityId;
                    break;
                case "MedicalManagementList":
                    foreach (MedicalManagement itemValue in (childValue as DataCollection))
                        itemValue.EmpEid = this.EntityId;
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);

            if (childName != "ClientLimitsList")
            {
                return;
            }

            if (this.EntityTableId >= 1005 && this.EntityTableId <= 1012) //Is	ORGH Entity...
            {
                //Update Glossary for proper Legacy	Caching	Behavior
                Context.DbConn.ExecuteNonQuery(String.Format("UPDATE GLOSSARY SET DTTM_LAST_UPDATE={0} WHERE SYSTEM_TABLE_NAME = 'ENTITY'", base.m_sDateTimeStamp), Context.DbTrans);

                //Update ORGH Table
                string sField = Common.Conversion.EntityTableIdToOrgTableName(this.EntityTableId);
                string sTable = sField;
                if (sTable == "CLIENT")
                {
                    sTable = "CLIENTENT";
                }

                string SQL = String.Format(@"DELETE FROM ORG_HIERARCHY	WHERE {0}_EID={1}", sField, this.EntityId);
                Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);

                SQL = String.Format(@"INSERT INTO ORG_HIERARCHY
															(DEPARTMENT_EID, FACILITY_EID,LOCATION_EID,	DIVISION_EID, REGION_EID,OPERATION_EID,COMPANY_EID,CLIENT_EID)
															SELECT DISTINCT	
															DEPARTMENT.ENTITY_ID DEPARTMENT_EID,
															FACILITY.ENTITY_ID FACILITY_EID,
															LOCATION.ENTITY_ID LOCATION_EID,
															DIVISION.ENTITY_ID DIVISION_EID,
															REGION.ENTITY_ID REGION_EID,
															OPERATION.ENTITY_ID	OPERATION_EID,
															COMPANY.ENTITY_ID COMPANY_EID, 
															CLIENTENT.ENTITY_ID	CLIENT_EID 
															FROM 
															ENTITY CLIENTENT,
															ENTITY COMPANY,
															ENTITY OPERATION,
															ENTITY REGION,
															ENTITY DIVISION,
															ENTITY LOCATION,
															ENTITY FACILITY,
															ENTITY DEPARTMENT
															WHERE
															{0}.ENTITY_ID =	{1}	AND
															(DEPARTMENT.ENTITY_TABLE_ID=1012) AND
															(DEPARTMENT.PARENT_EID = FACILITY.ENTITY_ID) AND
															(FACILITY.PARENT_EID = LOCATION.ENTITY_ID) AND
															(LOCATION.PARENT_EID = DIVISION.ENTITY_ID) AND
															(DIVISION.PARENT_EID =REGION.ENTITY_ID)	AND
															(REGION.PARENT_EID = OPERATION.ENTITY_ID) AND
															(OPERATION.PARENT_EID =	COMPANY.ENTITY_ID) AND
															(COMPANY.PARENT_EID	= CLIENTENT.ENTITY_ID)", sTable, this.EntityId);
                Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
            }
        }

        private void PostSaveEntityXAddressesList(IDataModel childValue)
        {
            foreach (EntityXAddresses itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        private void PostSaveCMMSEAXDataList(IDataModel childValue)
        {
            foreach (CmmseaXData itemValue in (childValue as DataCollection))
                itemValue.EntityEID = this.EntityId;
        }

        private void PostSaveJurisLicenseOrCodeList(IDataModel childValue)
        {
            foreach (JurisLicenseOrCode itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        private void PostSaveClientLimitsList(IDataModel childValue)
        {
            foreach (ClientLimits itemValue in (childValue as DataCollection))
                itemValue.ClientEid = this.EntityId;
        }

        private void PostSaveEntityXSelfInsuredList(IDataModel childValue)
        {
            foreach (EntityXSelfInsured itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        private void PostSaveEntityXContactInfoList(IDataModel childValue)
        {
            foreach (EntityXContactInfo itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        private void PostSaveEntityXOperatingAsList(IDataModel childValue)
        {
            foreach (EntityXOperatingAs itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        private void PostSaveEntityXCategoryList(IDataModel childValue, bool isNew)
        {
            if (isNew)
                foreach (EntityXCategory item in (childValue as EntityXCategoryList))
                    item.EntityId = this.EntityId;
            (childValue as IPersistence).Save();
        }

        private void PostSaveEntityXExposureList(IDataModel childValue)
        {
            foreach (EntityXExposure itemValue in (childValue as DataCollection))
                itemValue.EntityId = this.EntityId;
        }

        public EntityXExposureList EntityXExposureList
        {
            get
            {
                EntityXExposureList objList = base.m_Children["EntityXExposureList"] as EntityXExposureList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public EntityXCategoryList EntityXCategoryList
        {
            get
            {
                EntityXCategoryList objList = base.m_Children["EntityXCategoryList"] as EntityXCategoryList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1}", "ENTITY_ID", this.EntityId);
                return objList;
            }
        }
        public EntityXOperatingAsList EntityXOperatingAsList
        {
            get
            {
                EntityXOperatingAsList objList = base.m_Children["EntityXOperatingAsList"] as EntityXOperatingAsList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public EntityXContactInfoList EntityXContactInfoList
        {
            get
            {
                EntityXContactInfoList objList = base.m_Children["EntityXContactInfoList"] as EntityXContactInfoList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public EntityXSelfInsuredList EntityXSelfInsuredList
        {
            get
            {
                EntityXSelfInsuredList objList = base.m_Children["EntityXSelfInsuredList"] as EntityXSelfInsuredList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        //Added for Froi Migration- Mits 33585,33586,33587
        public EntityXSelfInsuredList SelfInsured
        {
            get
            {
                EntityXSelfInsuredList objList = base.m_Children["EntityXSelfInsuredList"] as EntityXSelfInsuredList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        public ClientLimitsList ClientLimitsList
        {
            get
            {
                ClientLimitsList objList = base.m_Children["ClientLimitsList"] as ClientLimitsList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = "CLIENT_EID" + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public CmmseaXDataList CMMSEAXDataList
        {
            get
            {
                CmmseaXDataList objList = base.m_Children["CMMSEAXDataList"] as CmmseaXDataList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public JurisLicenseOrCodeList JurisLicenseOrCodeList
        {
            get
            {
                JurisLicenseOrCodeList objList = base.m_Children["JurisLicenseOrCodeList"] as JurisLicenseOrCodeList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }

        public EntInstructions Instructions
        {
            get
            {
                EntInstructions objItem = base.m_Children["Instructions"] as EntInstructions;
                if ((objItem as IDataModel).IsStale)
                {
                    if (!base.IsNew)
                    {
                        try { objItem.MoveTo(this.EntityId); }
                        catch (RecordNotFoundException)
                        {// 12.27.2005 BSB Allow for creation of new record on the fly.
                            CallOnChildInit("Instructions", "EntInstructions");
                            objItem = base.m_Children["Instructions"] as EntInstructions;
                        }
                    }
                    else
                    {
                        objItem.Refresh();
                        objItem.EntityId = this.EntityId;
                    }
                }
                return objItem;
            }
        }
        //Added Rakhi for R7:Add Employee Data Elements
        public EntityXAddressesList EntityXAddressesList
        {
            get
            {
                EntityXAddressesList objList = base.m_Children["EntityXAddressesList"] as EntityXAddressesList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        public AddressXPhoneInfoList AddressXPhoneInfoList
        {
            get
            {
                AddressXPhoneInfoList objList = base.m_Children["AddressXPhoneInfoList"] as AddressXPhoneInfoList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = this.KeyFieldName + "=" + this.KeyFieldValue;
                return objList;
            }
        }
        //Added Rakhi for R7:Add Employee Data Elements

        //MITS:34276-- Entity ID Type start
        public EntityXEntityIDTypeList EntityXEntityIDTypeList
        {
            get
            {
                EntityXEntityIDTypeList objList = base.m_Children["EntityXEntityIDTypeList"] as EntityXEntityIDTypeList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                {
                    objList.SQLFilter = String.Format("{0}={1} AND DELETED_FLAG = 0", this.KeyFieldName, this.KeyFieldValue);
                }

                return objList;
            }
        }
        //MITS:34276-- Entity ID Type end

        public EntityAppointmentList EntityAppointmentList
        {
            get
            {
                EntityAppointmentList objList = base.m_Children["EntityAppointmentList"] as EntityAppointmentList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                    objList.SQLFilter = String.Format("{0}={1} ", "EMP_EID", this.KeyFieldValue);
                return objList;
            }
        }

        public MedicalManagementList MedicalManagementList
        {
            get
            {
                MedicalManagementList objList = base.m_Children["MedicalManagementList"] as MedicalManagementList;
                if (!base.IsNew && (objList as IDataModel).IsStale)
                {
                    objList.SQLFilter = string.Format("{0}={1} ", "EMP_EID", this.KeyFieldValue);
                }

                return objList;
            }
        }
        //smishra54: R8 Withholding Enhancement, MITS 26019
        public EntityXWithholding EntityXWithholding
        {
            get
            {
                EntityXWithholding objItem = base.m_Children["EntityXWithholding"] as EntityXWithholding;
                if ((objItem as IDataModel).IsStale)
                {
                    if (!base.IsNew)
                    {
                        (objItem as INavigation).Filter = this.KeyFieldName + "=" + this.EntityId;
                        objItem.MoveFirst();
                    }
                    else
                    {
                        objItem.Refresh();
                    }
                }
                return objItem;
            }
        }
        public EntityXSuperFunds EntityXSuperFunds
        {
            get
            {
                EntityXSuperFunds objItem = base.m_Children["EntityXSuperFunds"] as EntityXSuperFunds;
                if ((objItem as IDataModel).IsStale)
                {
                    if (!base.IsNew)
                    {
                        (objItem as INavigation).Filter = this.KeyFieldName + "=" + this.EntityId;
                        objItem.MoveFirst();
                    }
                    else
                    {
                        objItem.Refresh();
                    }
                }
                return objItem;
            }
        }
        //smishra54: End

        public bool HideDeletedRecords { get; set; } = true;

        public void SetLockEntityTableChange(bool value)
        { m_LockEntityTableChange = value; }

        internal void SetLockMoveNavigation(bool value)
        { m_LockMoveNavigation = value; }
        public string GetLastFirstName() //Bkuzhanthaim : JIRA : RMA-1117 : Error is seen on status detail page
        {
            if (this.LastName == "")
                return this.FirstName;
            else if (this.FirstName == "")
                return this.LastName;
            else
                return this.LastName + ", " + this.FirstName;
        }



        /// <summary>
        /// Gets the last name of the first.Added for Froi Migration- Mits 33585,33586,33587

        /// </summary>
        /// <param name="entityId">The entity identifier.</param>
        /// <returns></returns>
        public string GetLastFirstName(int entityId)
        {
            string sRet = "";
            if (entityId == 0)
            {
                return this.GetLastFirstName();
            }
            else
            {
                DbReader objReader = Context.DbConn.ExecuteReader(String.Format("SELECT LAST_NAME,FIRST_NAME FROM ENTITY WHERE ENTITY_ID={0} AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL)", entityId));
                if (objReader.Read())
                {
                    string sLast = objReader.GetString("LAST_NAME");
                    string sFirst = objReader.GetString("FIRST_NAME");
                    if (sFirst != "" && sLast != "")
                        sRet = sLast + ", " + sFirst;
                    else
                        sRet = sLast + sFirst;
                }
                objReader.Close();
                return sRet;
            }
        }

        public override string ToString()
        {
            return (this as DataObject).Dump();
        }
        public string FormName { get; set; } = string.Empty;
        // mits35925 start

        public int AddressSequenceNumber { get; set; } = 0;
        //mits35925 end
        public override void Save()
        {
            bool bOfficePhoneCodeExists = false;
            bool bHomePhoneCodeExists = false;
            LocalCache objCache = null;

            try
            {
                if (FormName == string.Empty)
                {
                    objCache = new LocalCache(this.Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings);
                    int iOfficeCode = objCache.GetCodeId("O", "PHONES_CODES");
                    int iHomeCode = objCache.GetCodeId("H", "PHONES_CODES");
                    string sOfficePhone = this.Phone1;
                    string sHomePhone = this.Phone2;
                    UpdateExtityXAddresses(objCache);                    //RMA-8753 nshah28(Added by ashish) End
                    #region Updating Phone Numbers
                    UpdateAddressXPhone(ref bOfficePhoneCodeExists, ref bHomePhoneCodeExists, iOfficeCode, iHomeCode, sOfficePhone, sHomePhone);
                    #endregion
                }
                AddLssAfterSave();

                if (this.NameType <= 0)
                {
                    int entityNameType = int.Equals(this.Context.LocalCache.GetGlossaryType(this.EntityTableId), 7) ? this.Context.LocalCache.GetCodeId("IND", "ENTITY_NAME_TYPE") : this.Context.LocalCache.GetCodeId("BUS", "ENTITY_NAME_TYPE");
                    this.NameType = !this.Context.InternalSettings.SysSettings.UseEntityRole && this.EntityTableId > 0
                        ? entityNameType
                        : this.Context.LocalCache.GetCodeId("BUS", "ENTITY_NAME_TYPE");
                }
                //avipinsrivas end

                base.Save();

                if (!this.IsMigrationImport && this.ClaimId != 0)
                {
                    int iAssignmentLvlCodeID = Context.LocalCache.GetCodeId("UN", "ASSIGNMENT_LEVEL");
                    string sAttachTable = Constants.WPA_DIARY_ENTRY_ATTACH_TABLE.OTHERUNIT.ToString();
                    int iAttachRecordID = this.EntityId;
                    CommonFunctions.UpdateAdjAssignment(Context.LocalCache.DbConnectionString, this.AdjusterEId, this.ClaimId, iAssignmentLvlCodeID, sAttachTable, iAttachRecordID, this.Context.ClientId);
                    CreateDiary(iAttachRecordID);
                }
            }
            finally
            {
                if (objCache != null)
                    objCache.Dispose();
            }
        }

        private void CreateDiary(int iAttachRecordID)
        {
            if (this.Context.InternalSettings.SysSettings.AdjAssignmentAutoDiary.Equals(-1))
            {
                string sEntryName = "Diary for Claim ";
                int iAdjUserID = CommonFunctions.GetAdjusterUserID(Context.LocalCache.DbConnectionString, this.AdjusterEId, this.Context.ClientId);
                if (!int.Equals(iAdjUserID, 0))
                {
                    string sAssignedUser = Context.LocalCache.GetSystemLoginName(iAdjUserID, Context.RMUser.DatabaseId, this.Context.ConnectionStrings.RMXSecurity, Context.ClientId);

                    if (!string.IsNullOrEmpty(sAssignedUser))
                    {
                        string sClaimNumber = GetClaimNumber();
                        sEntryName = string.Concat(sEntryName, sClaimNumber, ", New Other Unit Assignment, ", Context.LocalCache.GetEntityLastFirstName(this.EntityId));
                        CommonFunctions.CreateWPADiary(Context.LocalCache.DbConnectionString, sEntryName, null, 2, -1, sAssignedUser, "SYSTEM", string.Empty, -1, Constants.WPA_DIARY_ENTRY_ATTACH_TABLE.ENTITYMAINT.ToString(), iAttachRecordID, null, Conversion.GetTime(DateTime.Now.ToString()), Conversion.ToDbDate(Conversion.GetOverRideDate(this.Context.ClientId, Context.Configuration, Context.ConnectionStrings).Date), "0|0|0|0|0|0|0|0|0", this.Context.ClientId);
                    }
                }
            }
        }

        private void AddLssAfterSave()
        {
            if (this.Context.InternalSettings.SysSettings.RMXLSSEnable)
            {
                this.Context.OnPostTransCommit += new Context.PostTransCommitHandler(LSSAfterSave);
            }
        }

        private string GetClaimNumber()
        {
            Claim objClaim = this.Parent as Claim;
            if (objClaim == null && this.ClaimId != 0)
            {
                objClaim = (Claim)Context.Factory.GetDataModelObject("Claim", false);
                objClaim.MoveTo(this.ClaimId);
            }
            string sClaimNumber =string.Empty;
            if ((objClaim != null) && (this.ClaimId != 0))
            {
                sClaimNumber = objClaim.ClaimNumber;
            }

            return sClaimNumber;
        }

        private void UpdateAddressXPhone(ref bool bOfficePhoneCodeExists, ref bool bHomePhoneCodeExists, int iOfficeCode, int iHomeCode, string sOfficePhone, string sHomePhone)
        {
            if (this.AddressXPhoneInfoList.Count > 0)
            {
                foreach (AddressXPhoneInfo objAddressXPhoneInfo in this.AddressXPhoneInfoList)
                {
                    bOfficePhoneCodeExists = IsOfficePhoneCodeExists(iOfficeCode, sOfficePhone, objAddressXPhoneInfo);
                    bHomePhoneCodeExists = IsHomePhoneCodeExists(iHomeCode, sHomePhone, objAddressXPhoneInfo);
                }
                if (!bOfficePhoneCodeExists)
                {
                    AddOfficePhone(iOfficeCode, sOfficePhone);
                }
                if (!bHomePhoneCodeExists)
                {
                    AddHomePhone(iHomeCode, sHomePhone);
                }
            }
            else
            {
                AddOfficePhone(iOfficeCode, sOfficePhone);
                AddHomePhone(iHomeCode, sHomePhone);
            }
        }

        private bool IsOfficePhoneCodeExists(int iOfficeCode, string sOfficePhone, AddressXPhoneInfo objAddressXPhoneInfo)
        {
            bool bOfficePhoneCodeExists = false;
            if (objAddressXPhoneInfo.PhoneCode == iOfficeCode)
            {
                if (sOfficePhone.Trim() != string.Empty)
                    objAddressXPhoneInfo.PhoneNo = sOfficePhone;
                else
                    this.AddressXPhoneInfoList.Remove(objAddressXPhoneInfo.PhoneId);

                bOfficePhoneCodeExists = true;
            }

            return bOfficePhoneCodeExists;
        }

        private bool IsHomePhoneCodeExists(int iHomeCode, string sHomePhone, AddressXPhoneInfo objAddressXPhoneInfo)
        {
            bool bHomePhoneCodeExists = false;
            if (objAddressXPhoneInfo.PhoneCode == iHomeCode)
            {
                if (sHomePhone.Trim() != string.Empty)
                    objAddressXPhoneInfo.PhoneNo = sHomePhone;
                else
                    this.AddressXPhoneInfoList.Remove(objAddressXPhoneInfo.PhoneId);

                bHomePhoneCodeExists = true;
            }

            return bHomePhoneCodeExists;
        }

        private void AddHomePhone(int iHomeCode, string sHomePhone)
        {
            if (sHomePhone.Trim() != string.Empty)
            {
                AddressXPhoneInfo objAddressXPhoneInfo = this.AddressXPhoneInfoList.AddNew();
                objAddressXPhoneInfo.PhoneId = -1;
                objAddressXPhoneInfo.PhoneCode = iHomeCode;
                objAddressXPhoneInfo.PhoneNo = sHomePhone;
            }
        }

        private void AddOfficePhone(int iOfficeCode, string sOfficePhone)
        {
            if (sOfficePhone.Trim() != string.Empty)
            {
                AddressXPhoneInfo objAddressXPhoneInfo = this.AddressXPhoneInfoList.AddNew();
                objAddressXPhoneInfo.PhoneId = -1;
                objAddressXPhoneInfo.PhoneCode = iOfficeCode;
                objAddressXPhoneInfo.PhoneNo = sOfficePhone;
            }
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void UpdateExtityXAddresses(LocalCache objCache)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string sAddr1 = this.Addr1;
            string sAddr2 = this.Addr2;
            string sAddr3 = this.Addr3;
            string sAddr4 = this.Addr4;
            string sCity = this.City;
            int iCountryCode = this.CountryCode;
            int iStateId = this.StateId;
            string sEmailAddress = this.EmailAddress;
            string sFaxNumber = this.FaxNumber;
            string sCounty = this.County;
            string sZipCode = this.ZipCode;
            #region Updating Entity_X_Addresses Table
            if (ShouldUpdateAddress())
            {
                int iAddressSequenceNumber = this.AddressSequenceNumber;//AA//RMA-8753 nshah28(Added by ashish)
                string sEffectiveDate = this.EffectiveDate;  //mbahl3 mits 30221
                string sExpirationDate = this.ExpirationDate; //mbahl3 mits 30221
                string sStateDesc = string.Empty;
                string sStateCode = string.Empty;
                string sCountryDesc = string.Empty;
                string sCountryCode = string.Empty;
                string sSearchString;
                if (this.EntityXAddressesList.Count > 0)
                {
                    foreach (EntityXAddresses objEntityXAddressesInfo in this.EntityXAddressesList)
                    {
                        if ((objEntityXAddressesInfo != null) && (objEntityXAddressesInfo.PrimaryAddress == -1))
                        {
                            objCache.GetStateInfo(iStateId, ref sStateCode, ref sStateDesc);
                            objCache.GetCodeInfo(iCountryCode, ref sCountryCode, ref sCountryDesc);
                            sSearchString = (sAddr1 + sAddr2 + sAddr3 + sAddr4 + sCity + sStateDesc + sCountryDesc + sZipCode + iAddressSequenceNumber).ToLower().Replace(" ", "");
                            objEntityXAddressesInfo.Address.SearchString = sSearchString;
                            if (this.AddressId <= 0 || this.EntityXAddressesList.DataChanged)
                            {
                                objEntityXAddressesInfo.Address.AddressId = this.Context.DbTrans == null
                                    ? CommonFunctions.CheckAddressDuplication(sSearchString, Context.LocalCache.DbConnectionString, this.Context.ClientId)
                                    : CommonFunctions.CheckAddressDuplication(sSearchString, Context.LocalCache.DbConnectionString, this.Context.ClientId, this.Context.DbConnLookup);
                                if (objEntityXAddressesInfo.Address.DataChanged && this.AddressId != objEntityXAddressesInfo.Address.AddressId)
                                {
                                    objEntityXAddressesInfo.Address.AddressId = this.AddressId;
                                }
                            }
                            else
                            {
                                objEntityXAddressesInfo.Address.AddressId = this.AddressId;
                            }

                            if (!this.IsNew)
                            {
                                sEffectiveDate = objEntityXAddressesInfo.EffectiveDate;
                                sExpirationDate = objEntityXAddressesInfo.ExpirationDate;
                            }
                            objEntityXAddressesInfo.AddressId = objEntityXAddressesInfo.Address.AddressId;
                            objEntityXAddressesInfo.Address.Addr1 = sAddr1;
                            objEntityXAddressesInfo.Address.Addr2 = sAddr2;
                            objEntityXAddressesInfo.Address.Addr3 = sAddr3;
                            objEntityXAddressesInfo.Address.Addr4 = sAddr4;
                            objEntityXAddressesInfo.Address.City = sCity;
                            objEntityXAddressesInfo.Address.Country = iCountryCode;
                            objEntityXAddressesInfo.Address.State = iStateId;
                            objEntityXAddressesInfo.Address.County = sCounty;
                            objEntityXAddressesInfo.Address.ZipCode = sZipCode;
                            objEntityXAddressesInfo.Email = sEmailAddress;
                            objEntityXAddressesInfo.Fax = sFaxNumber;
                            objEntityXAddressesInfo.Address.AddressVerifiedFlag = AddressVerifiedFlag;
                            objEntityXAddressesInfo.EffectiveDate = sEffectiveDate; //mbahl3 mits 30221
                            objEntityXAddressesInfo.ExpirationDate = sExpirationDate;//mbahl3 mits 30221
                            objEntityXAddressesInfo.EntityId = this.EntityId;
                            objEntityXAddressesInfo.PrimaryAddress = -1;
                            break;
                        }

                    }
                }
                else
                {
                    objCache.GetStateInfo(iStateId, ref sStateCode, ref sStateDesc);
                    objCache.GetCodeInfo(iCountryCode, ref sCountryCode, ref sCountryDesc);
                    sSearchString = (sAddr1 + sAddr2 + sAddr3 + sAddr4 + sCity + sStateDesc + sCountryDesc + sZipCode + iAddressSequenceNumber).ToLower().Replace(" ", ""); //Remove "County"
                    EntityXAddresses objEntityXAddressesInfo = this.EntityXAddressesList.AddNew();
                    if (this.AddressId <= 0)
                    {
                        objEntityXAddressesInfo.Address.AddressId = this.Context.DbTrans == null
                            ? CommonFunctions.CheckAddressDuplication(sSearchString, Context.LocalCache.DbConnectionString, this.Context.ClientId)
                            : CommonFunctions.CheckAddressDuplication(sSearchString, Context.LocalCache.DbConnectionString, this.Context.ClientId, this.Context.DbConnLookup);
                    }
                    else
                    {
                        objEntityXAddressesInfo.Address.AddressId = this.AddressId;
                    }
                    objEntityXAddressesInfo.AddressId = objEntityXAddressesInfo.Address.AddressId;
                    objEntityXAddressesInfo.Address.Addr1 = sAddr1;
                    objEntityXAddressesInfo.Address.Addr2 = sAddr2;
                    objEntityXAddressesInfo.Address.Addr3 = sAddr3;
                    objEntityXAddressesInfo.Address.Addr4 = sAddr4;
                    objEntityXAddressesInfo.Address.City = sCity;
                    objEntityXAddressesInfo.Address.Country = iCountryCode;
                    objEntityXAddressesInfo.Address.State = iStateId;
                    objEntityXAddressesInfo.Address.County = sCounty;
                    objEntityXAddressesInfo.Address.ZipCode = sZipCode;
                    objEntityXAddressesInfo.Email = sEmailAddress;
                    objEntityXAddressesInfo.Fax = sFaxNumber;
                    objEntityXAddressesInfo.Address.AddressVerifiedFlag = AddressVerifiedFlag;
                    objEntityXAddressesInfo.EntityId = this.EntityId;
                    objEntityXAddressesInfo.PrimaryAddress = -1;
                    objEntityXAddressesInfo.AddressId = -1;
                    objEntityXAddressesInfo.EffectiveDate = sEffectiveDate;//mbahl3 mits 30221
                    objEntityXAddressesInfo.ExpirationDate = sExpirationDate; //mbahl3 mits 30221
                    objEntityXAddressesInfo.Address.SearchString = sSearchString;
                }
            }
            else
            {
                RemovePrimaryAddress();
            }

            #endregion
        }

        private void RemovePrimaryAddress()
        {
            if (this.EntityXAddressesList.Count > 0)
            {
                foreach (EntityXAddresses objEntityXAddressesInfo in this.EntityXAddressesList)
                {
                    if (objEntityXAddressesInfo.PrimaryAddress == -1)
                    {
                        this.EntityXAddressesList.Remove(objEntityXAddressesInfo.AddressId);
                        break;
                    }
                }
            }
        }

        private bool ShouldUpdateAddress()
        {
            return this.Addr1 != string.Empty || this.Addr2 != string.Empty || this.Addr3 != string.Empty || this.Addr4 != string.Empty || this.City != string.Empty ||
                                     this.CountryCode != 0 || this.StateId != 0 || this.EmailAddress != string.Empty ||
                                     this.FaxNumber != string.Empty || this.County != string.Empty || this.ZipCode != string.Empty;
        }

        public override void Delete()
        {
            if (this.ClaimId != 0)
            {
                string sSql = string.Format("DELETE FROM CLAIM_ADJ_ASSIGNMENT WHERE ATTACH_RECORDID={0} AND ATTACH_TABLE='{1}'", this.EntityId, Constants.WPA_DIARY_ENTRY_ATTACH_TABLE.OTHERUNIT.ToString());
                Context.DbConnLookup.ExecuteNonQuery(sSql);
            }

            base.Delete();
        }

        #region LSSAfterSave

        private void LSSAfterSave()
        {
            int sSentFlag = 0;
            string sEntityType = string.Empty;
            string sLSSTable = string.Empty;
            string sDTTM = Conversion.GetOverRideDate(Context.ClientId, Context.Configuration, Context.ConnectionStrings).ToString("yyyyMMddHHmmss");
            string sUser = Context.DbConnLookup.ExecuteString("SELECT RMX_LSS_USER FROM SYS_PARMS");

            if (sUser != this.Context.RMUser.LoginName)
            {
                if (this.Context.InternalSettings.SysSettings.UseEntityRole)
                {
                    InsertLssEntityRole(ref sSentFlag, ref sEntityType, ref sLSSTable, sDTTM);
                }
                else
                {
                    string sTableName = this.Context.LocalCache.GetTableName(this.EntityTableId);
                    GetEntityType(ref sEntityType, ref sLSSTable, sTableName);
                    if (this.AddedByUser != "LSSINF" && !String.IsNullOrEmpty(sEntityType))
                        this.Context.DbConnLookup.ExecuteString("INSERT INTO " + sLSSTable + " (ENTITY_ID, DTTM_CHANGED, TYPE_TEXT, SENT_FLAG) VALUES (" + this.EntityId + ", '" + sDTTM + "', '" + sEntityType + "', 0)");
                }
            }
        }

        private void InsertLssEntityRole(ref int sSentFlag, ref string sEntityType, ref string sLSSTable, string sDTTM)
        {
            EntityXCategoryList objEXCL = this.EntityXCategoryList;
            foreach (EntityXCategory oEXC in objEXCL)
            {
                sEntityType = "";
                string sShortCode = this.Context.LocalCache.GetShortCode(this.Context.LocalCache.GetRelatedCodeId(oEXC.CodeId));
                GetEntityType(ref sSentFlag, ref sEntityType, ref sLSSTable, sShortCode);
                if (!string.IsNullOrEmpty(sEntityType) && (sSentFlag != 0) && (this.AddedByUser != "LSSINF"))
                    this.Context.DbConnLookup.ExecuteString("INSERT INTO " + sLSSTable + " (ENTITY_ID, DTTM_CHANGED, TYPE_TEXT, SENT_FLAG) VALUES(" + this.EntityId + ", '" + sDTTM + "', '" + sEntityType + "', 0)");
            }

        }

        private static void GetEntityType(ref string sEntityType, ref string sLSSTable, string sTableName)
        {
            switch (sTableName.ToUpper())
            {
                case "ADJUSTERS":
                    sEntityType = "ADJUSTER";
                    sLSSTable = "RM_LSS_ADMIN_EXP"; //Debabrata 02/10/2010 MITS# 19730  Commented this Line for Adjusters pushed as PAYEE
                    break;
                case "ATTORNEY_FIRMS":
                    sEntityType = "ATTORNEY_FIRMS";
                    sLSSTable = "RM_LSS_PAYEE_EXP"; //Debabrata 02/10/2010 MITS# 19730  Commented this Line for Adjusters pushed as PAYEE
                    break;
            }
        }

        private void GetEntityType(ref int sSentFlag, ref string sEntityType, ref string sLSSTable, string sShortCode)
        {
            switch (sShortCode.ToUpper())
            {
                case "ADJ":
                    sEntityType = "ADJUSTER";
                    sLSSTable = "RM_LSS_ADMIN_EXP";
                    sSentFlag = this.Context.DbConnLookup.ExecuteInt("select SENT_FLAG from RM_LSS_ADMIN_EXP where ENTITY_ID =" + this.EntityId);
                    break;
                case "ATT":
                    sEntityType = "ATTORNEY_FIRMS";
                    sLSSTable = "RM_LSS_PAYEE_EXP";
                    sSentFlag = this.Context.DbConnLookup.ExecuteInt("select SENT_FLAG from RM_LSS_PAYEE_EXP where ENTITY_ID =" + this.EntityId);
                    break;
            }
        }

        //atavaragiri MITS 29058 //
        #endregion LSSAfterSave
        private EntityXExposure m_objEntityExposure = null;

        public EntityXExposure EntityExposure
        {
            get
            {
                if (m_objEntityExposure is null)
                {
                    m_objEntityExposure = this.Context.Factory.GetDataModelObject("EntityXExposure", false) as EntityXExposure;
                    m_objEntityExposure.Parent = this;
                    m_objEntityExposure.EntityId = this.EntityId;
                    if (this.EntityId != default)
                    {
                        INavigation pINav = m_objEntityExposure;
                        pINav.Filter = string.Format("{0} = {1}", this.KeyFieldName, this.EntityId);
                        pINav.MoveFirst();
                    }
                }
                return m_objEntityExposure;
            }
        }
        //avipinsrivas start : Worked for Jira-340
        //avipinsrivas Start : Worked for 7488 (Issue of 4634 - Epic 340)        
        public string RenderEntityCategoryList(XmlDocument objXML, Entity objEntity, string strNodeName)
        {
            string sReturnedCodeIds = string.Empty;
            if (this.Context.InternalSettings.SysSettings.UseEntityRole)
            {
                XmlElement objCategoryListElement = (XmlElement)objXML.SelectSingleNode(string.Concat("/SysExData/", strNodeName));
                if (objCategoryListElement != null)
                {
                    objCategoryListElement.ParentNode.RemoveChild(objCategoryListElement);
                }

                CommonFunctions.CreateElement(objXML.DocumentElement, strNodeName, ref objCategoryListElement, this.Context.ClientId);
                System.Collections.SortedList objSortedList = new System.Collections.SortedList();
                foreach (EntityXCategory objEntityXCategory in objEntity.EntityXCategoryList)
                {
                    objSortedList.Add(objEntity.Context.LocalCache.GetShortCode(objEntityXCategory.CodeId), objEntityXCategory);
                }

                EntityXCategory oEntityXCategory;
                for (int j = 0; j < objSortedList.Count; j++)
                {
                    oEntityXCategory = (EntityXCategory)objSortedList.GetByIndex(j);

                    if (string.IsNullOrEmpty(sReturnedCodeIds) && oEntityXCategory.CodeId != 0)
                    {
                        sReturnedCodeIds = oEntityXCategory.CodeId.ToString();
                    }
                    else if (oEntityXCategory.CodeId != 0)
                    {
                        sReturnedCodeIds = $"{sReturnedCodeIds} {oEntityXCategory.CodeId}";
                    }

                    CommonFunctions.CreateAndSetElement(objCategoryListElement, "Item", String.Concat(objEntity.Context.LocalCache.GetShortCode(oEntityXCategory.CodeId), " ", objEntity.Context.LocalCache.GetCodeDesc(oEntityXCategory.CodeId)), oEntityXCategory.CodeId, this.Context.ClientId);
                }
                objCategoryListElement.SetAttribute("codeid", sReturnedCodeIds);
            }
            return sReturnedCodeIds;
        }

        public bool IsEntityCatExists(EntityXCategoryList objEXCL, int intCodeId)
        {
            return objEXCL.Cast<EntityXCategory>().Any(x => x.CodeId == intCodeId);
        }

        public void UpdateEntityCategory(XmlDocument objXML, Entity objEntity, string strNodeName)
        {
            if (this.Context.InternalSettings.SysSettings.UseEntityRole && objXML.SelectSingleNode(string.Concat("//", strNodeName, "//@codeid")) != null)
            {
                string sTrimString = string.Concat("</", strNodeName, ">");
                string sEntityCategoryList = objXML.SelectSingleNode(string.Concat("//", strNodeName, "//@codeid")).InnerText;
                if (sEntityCategoryList.Contains(sTrimString))
                    sEntityCategoryList = sEntityCategoryList.Remove(0, (sEntityCategoryList.IndexOf(sTrimString) + sTrimString.Length)).Trim();
                UpdateEntityCategory((objEntity as IDataModel), sEntityCategoryList.Trim());
            }
        }
        public void UpdateEntityCategory(IDataModel childValue, string strCodeIdList, bool isCatSaveReq = false, bool isCatSave = false)
        {
            string[] array = null;
            Entity oEntity = (childValue as Entity);
            if (!string.IsNullOrEmpty(strCodeIdList))
            {
                array = strCodeIdList.Split(" "[0]);
            }

            if (Context.InternalSettings.SysSettings.UseEntityRole)
            {
                if (array != null)
                {
                    for (int count = 0; count <= array.Length - 1; count++)
                    {
                        AddEntityXCat(array, oEntity, count);
                    }
                }
                CatSaveIfOff(childValue, isCatSaveReq, isCatSave, array, oEntity);
            }
        }

        private static void AddEntityXCat(string[] array, Entity oEntity, int count)
        {
            bool bAdd = true;
            foreach (EntityXCategory OEntityXCategory in oEntity.EntityXCategoryList)
            {
                if (Conversion.CastToType<int>(array[count], out bool bSusscess) == OEntityXCategory.CodeId)
                {
                    bAdd = false;
                    break;
                }
            }
            if (bAdd)
            {
                EntityXCategory objEntityXCategory = oEntity.EntityXCategoryList.AddNew();
                objEntityXCategory.CodeId = Conversion.CastToType<int>(array[count], out _);
            }
        }

        private void CatSaveIfOff(IDataModel childValue, bool isCatSaveReq, bool isCatSave, string[] array, Entity oEntity)
        {
            if (!isCatSave)
            {
                foreach (EntityXCategory OEntityXCategory in oEntity.EntityXCategoryList)
                {
                    bool bDelete = true;
                    if (array != null)
                    {
                        for (int count = 0; count <= array.Length - 1; count++)
                        {
                            if (Conversion.CastToType<int>(array[count], out _) == OEntityXCategory.CodeId)
                            {
                                bDelete = false;
                                break;
                            }
                        }
                    }

                    PerformCatUpdate(childValue, isCatSaveReq, oEntity, OEntityXCategory, bDelete);
                }
            }
        }

        private void PerformCatUpdate(IDataModel childValue, bool isCatSaveReq, Entity oEntity, EntityXCategory OEntityXCategory, bool bDelete)
        {
            if (bDelete)
                oEntity.EntityXCategoryList.Remove(OEntityXCategory.CategoryXRowId);
            else if (isCatSaveReq)//rkatyal4 
            {
                (this.Children["EntityXCategoryList"] as IDataModel).IsStale = false;
                (childValue as IPersistence).Save();
            }
        }

        /// <summary>
        /// This Function will be used by EntityMaintForm.cs and PeopleForm.cs
        /// will get Space Seperated EntityTableIds for Given GlossaryTypeCode
        /// Unwanted TableIds will be removed from given sEntityTableIds
        /// </summary>
        /// <param name="sEntityTableIds">String of Space Separated Entity Table Ids</param>
        /// <param name="iGlossaryTypeCode">4 or 7</param>
        /// <param name="isBadGlossaryType">true if not needed; false if needed in return string</param>
        /// <returns>will Return Space Seperated EntityTableIds on behalf of given GlossaryTypeCode</returns>
        public string GetSpaceSepTableId(string sEntityTableIds, int iGlossaryTypeCode, bool isBadGlossaryType)
        {
            string sReturn = string.Empty;
            if (string.IsNullOrEmpty(sEntityTableIds) || iGlossaryTypeCode <= 0)
                return sReturn;

            string[] arrTableIds = sEntityTableIds.Split(' ');
            bool bAppendInReturnString = false;
            int iTableID = 0;

            foreach (string sTableId in arrTableIds)
            {
                if (!string.IsNullOrEmpty(sTableId))
                    iTableID = Conversion.CastToType<int>(sTableId, out bool bSuccess);

                if (iTableID > 0)
                {
                    GetSpaceSepTableId(iGlossaryTypeCode, isBadGlossaryType, ref sReturn, ref bAppendInReturnString, iTableID, sTableId);
                }
            }
            return sReturn;
        }

        private void GetSpaceSepTableId(int iGlossaryTypeCode, bool isBadGlossaryType, ref string sReturn, ref bool bAppendInReturnString, int iTableID, string sTableId)
        {
            if (int.Equals(iGlossaryTypeCode, 7))
            {
                bool bHiddenRoles;
                switch (Context.LocalCache.GetTableName(iTableID).ToUpper())
                {
                    case "EMPLOYEES":
                    case "PHYSICIANS":
                    case "MEDICAL_STAFF":
                    case "PATIENTS":
                    case "WITNESS":
                        bHiddenRoles = true;
                        break;
                    default:
                        bHiddenRoles = false;
                        break;
                }

                bAppendInReturnString = isBadGlossaryType
                    ? bHiddenRoles || !int.Equals(Context.LocalCache.GetGlossaryType(iTableID), iGlossaryTypeCode)
                    : !bHiddenRoles || int.Equals(Context.LocalCache.GetGlossaryType(iTableID), iGlossaryTypeCode);
            }
            else if (int.Equals(iGlossaryTypeCode, 4))
            {
                bAppendInReturnString = isBadGlossaryType
                    ? !int.Equals(Context.LocalCache.GetGlossaryType(iTableID), iGlossaryTypeCode)
                    : int.Equals(Context.LocalCache.GetGlossaryType(iTableID), iGlossaryTypeCode);
            }

            if (bAppendInReturnString)
            {
                sReturn = string.IsNullOrEmpty(sReturn.Trim()) ? sTableId : string.Concat(sReturn, " ", sTableId);
            }
        }

        //avipinsrivas End
        /// <summary>
        /// will get Space Seperated EntityTableIds from Given XML
        /// </summary>
        /// <param name="objXML">Object of base.SysEx</param>
        /// <param name="objEntity">Object of Entity DataModel</param>
        /// <param name="iGlossaryTypeCode">4 for EntityMaint and "7" for People</param>
        /// <returns>will Return Space Seperated EntityTableIds</returns>


        //avipinsrivas Start : Worked for 7488 (Issue of 4634 - Epic 340)
        //case "PATIENTS":      //avipinsrivas Start : Worked for JIRA - 9396 (Issue - 4634 / Epic - 340)
        //case "WITNESS":       //avipinsrivas Start : Worked for JIRA - 9378 (Issue - 4634 / Epic - 340)
        //avipinsrivas End
        /// <summary>
        /// To get Entity Table ID column on behalf of Use Entity Role Setting
        /// </summary>
        /// <param name="iErRowID">ER_ROW_ID of Entity_X_Role Table</param>
        /// <returns>will return Entity_Table_ID Value based on Use Entity Role Setting</returns>
        public int GetEntityTableID()
        {
            return this.EntityTableId;
        }
    }
}
