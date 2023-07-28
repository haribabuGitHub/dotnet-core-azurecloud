using Claims.Models;
using System.Collections.Generic;

namespace Claims.Application
{
    public class Entity : ViewModel
    {
        private bool? deletedFlag;

        /// <summary>
        /// Gets or sets the abbreviation.
        /// </summary>
        /// <value>The abbreviation.</value>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the address1.
        /// </summary>
        /// <value>The address1.</value>
        public string Addr1 { get; set; }

        /// <summary>
        /// Gets or sets the address2.
        /// </summary>
        /// <value>The address2.</value>
        public string Addr2 { get; set; }

        /// <summary>
        /// Gets or sets the address3.
        /// </summary>
        /// <value>The address3.</value>
        public string Addr3 { get; set; }

        /// <summary>
        /// Gets or sets the address4.
        /// </summary>
        /// <value>The address4.</value>
        public string Addr4 { get; set; }

        public string AddressDBSearchString { get; set; }

        public int AddressId { get; set; }

        public bool? AddressVerifiedFlag { get; set; }

        /// <summary>
        /// Gets or sets the adjuster e identifier.
        /// </summary>
        /// <value>The adjuster e identifier.</value>
        public Lookups AdjusterEId { get; set; }

        /// <summary>
        /// Gets or sets the also known as.
        /// </summary>
        /// <value>The also known as.</value>
        public string AlsoKnownAs { get; set; }

        /// <summary>
        /// Gets or sets the aus tetra number.
        /// </summary>
        /// <value>The aus tetra number.</value>
        public string AUSTetraNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [automatic disc FLG].
        /// </summary>
        /// <value><c>true</c> if [automatic disc FLG]; otherwise, <c>false</c>.</value>
        public bool? AutoDiscFlg { get; set; }

        /// <summary>
        /// Gets or sets the automatic discount.
        /// </summary>
        /// <value>The automatic discount.</value>
        public double AutoDiscount { get; set; }

        /// <summary>
        /// Gets or sets the birth date.
        /// </summary>
        /// <value>The birth date.</value>
        [DataType(DataType.Date)]
        public string BirthDate { get; set; }

        /// <summary>
        /// Gets or sets the business type code.
        /// </summary>
        /// <value>The business type code.</value>
        public Codes BusinessTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>The city.</value>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the client sequence number.
        /// </summary>
        /// <value>The client sequence number.</value>
        public string ClientSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>The comments.</value>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the contact.
        /// </summary>
        /// <value>The contact.</value>
        public string Contact { get; set; }

        public string ContactEmail { get; set; }

        public Codes ContactEmailType { get; set; }

        public string ContactFax { get; set; }

        public Codes ContactFaxType { get; set; }

        public string ContactPhone { get; set; }

        public Codes ContactPhoneType { get; set; }

        /// <summary>
        /// Gets or sets the cost center code.
        /// </summary>
        /// <value>The cost center code.</value>
        public Codes CostCenterCode { get; set; }

        /// <summary>
        /// Gets or sets the country code.
        /// </summary>
        /// <value>The country code.</value>
        public Codes CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the county.
        /// </summary>
        /// <value>The county.</value>
        public string County { get; set; }

        /// <summary>
        /// Gets or sets the type of the currency.
        /// </summary>
        /// <value>The type of the currency.</value>
        public Codes CurrencyType { get; set; }

        /// <summary>
        /// Gets or sets a value of Deceased
        /// </summary>
        /// <value>Deceased</value>
        public bool Deceased { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [deleted flag].
        /// </summary>
        /// <value><c>true</c> if [deleted flag]; otherwise, <c>false</c>.</value>
        public bool? DeletedFlag
        { get => deletedFlag; set { deletedFlag = value; IsDeletedFlag = value; } }

        /// <summary>
        /// Gets or sets the duns number.
        /// </summary>
        /// <value>The duns number.</value>
        public string DUNSNumber { get; set; }

        /// <summary>
        /// Gets or sets the effective date.
        /// </summary>
        /// <value>The effective date.</value>
        [DataType(DataType.Date)]
        public string EffectiveDate { get; set; }

        /// <summary>
        /// Gets or sets the effective end date.
        /// </summary>
        /// <value>The effective end date.</value>
        [DataType(DataType.Date)]
        public string EffEndDate { get; set; }

        /// <summary>
        /// Gets or sets the effective start date.
        /// </summary>
        /// <value>The effective start date.</value>
        [DataType(DataType.Date)]
        public string EffStartDate { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>The email address.</value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the email password.
        /// </summary>
        /// <value>The email password.</value>
        public string EmailPassword { get; set; }

        /// <summary>
        /// Gets or sets the email type code.
        /// </summary>
        /// <value>The email type code.</value>
        public Codes EmailTypeCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [entity1099 reportable].
        /// </summary>
        /// <value><c>true</c> if [entity1099 reportable]; otherwise, <c>false</c>.</value>
        public bool? Entity1099Reportable { get; set; }

        /// <summary>
        /// Gets or sets the entity approval status code.
        /// </summary>
        /// <value>The entity approval status code.</value>
        public Codes EntityApprovalStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the entity identifier.
        /// </summary>
        /// <value>The entity identifier.</value>
        public int EntityId { get; set; }

        /// <summary>
        /// Gets or sets the experian bin.
        /// </summary>
        /// <value>The experian bin.</value>
        public string ExperianBIN { get; set; }

        /// <summary>
        /// Gets or sets the expiration date.
        /// </summary>
        /// <value>The expiration date.</value>
        [DataType(DataType.Date)]
        public string ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the fax number.
        /// </summary>
        /// <value>The fax number.</value>
        public string FaxNumber { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>The first name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [freeze payments].
        /// </summary>
        /// <value><c>true</c> if [freeze payments]; otherwise, <c>false</c>.</value>
        public bool? FreezePayments { get; set; }

        public string GSTNumber { get; set; }

        public bool? GSTRegistered { get; set; }

        public Codes GSTStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has accepted bankinginfo.
        /// </summary>
        /// <value><c>true</c> if this instance has accepted bankinginfo; otherwise, <c>false</c>.</value>
        public bool? HasAcceptedBankinginfo { get; set; }

        /// <summary>
        /// Gets or sets the HBR amt.
        /// </summary>
        /// <value>The HBR amt.</value>
        public double HBRAmt { get; set; }

        /// <summary>
        /// Gets or sets the HBR fee lines.
        /// </summary>
        /// <value>The HBR fee lines.</value>
        public int? HBRFeeLines { get; set; }

        /// <summary>
        /// Gets or sets the HTML comments.
        /// </summary>
        /// <value>The HTML comments.</value>
        public string HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the type of the identifier.
        /// </summary>
        /// <value>The type of the identifier.</value>
        public int? IDType { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the legacy unique identifier.
        /// </summary>
        /// <value>The legacy unique identifier.</value>
        public string LegacyUniqueIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the name of the legal.
        /// </summary>
        /// <value>The name of the legal.</value>
        public string LegalName { get; set; }

        /// <summary>
        /// Gets or sets the MBR amt.
        /// </summary>
        /// <value>The MBR amt.</value>
        public double MBRAmt { get; set; }

        /// <summary>
        /// Gets or sets the MBR fee lines.
        /// </summary>
        /// <value>The MBR fee lines.</value>
        public int? MBRFeeLines { get; set; }

        /// <summary>
        /// Gets or sets the name of the middle.
        /// </summary>
        /// <value>The name of the middle.</value>
        public string MiddleName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [mmseatin edit flag].
        /// </summary>
        /// <value><c>true</c> if [mmseatin edit flag]; otherwise, <c>false</c>.</value>
        public bool? MMSEATINEditFlag { get; set; }

        /// <summary>
        /// Gets or sets the naics code.
        /// </summary>
        /// <value>The naics code.</value>
        public Codes NaicsCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the name.
        /// </summary>
        /// <value>The type of the name.</value>
        public Codes NameType { get; set; }

        /// <summary>
        /// Gets or sets the nature of business.
        /// </summary>
        /// <value>The nature of business.</value>
        public string NatureOfBusiness { get; set; }

        /// <summary>
        /// Gets or sets the ncci carrier code.
        /// </summary>
        /// <value>The ncci carrier code.</value>
        public string NcciCarrierCode { get; set; }

        /// <summary>
        /// Gets or sets the npi number.
        /// </summary>
        /// <value>The npi number.</value>
        public string NPINumber { get; set; }

        /// <summary>
        /// Gets or sets the type of the organization.
        /// </summary>
        /// <value>The type of the organization.</value>
        public Codes OrganizationType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [override ofac check].
        /// </summary>
        /// <value><c>true</c> if [override ofac check]; otherwise, <c>false</c>.</value>
        public bool? OverrideOfacCheck { get; set; }

        /// <summary>
        /// Gets or sets the parent1099 eid.
        /// </summary>
        /// <value>The parent1099 eid.</value>
        public Lookups Parent1099EID { get; set; }

        /// <summary>
        /// Gets or sets the parent eid.
        /// </summary>
        /// <value>The parent eid.</value>
        public Lookups ParentEid { get; set; }

        /// <summary>
        /// Gets or sets the phone1.
        /// </summary>
        /// <value>The phone1.</value>
        public string Phone1 { get; set; }

        /// <summary>
        /// Gets or sets the phone2.
        /// </summary>
        /// <value>The phone2.</value>
        public string Phone2 { get; set; }

        /// <summary>
        /// Gets or sets the prefix.
        /// </summary>
        /// <value>The prefix.</value>
        public Codes Prefix { get; set; }

        /// <summary>
        /// Gets or sets the reference number.
        /// </summary>
        /// <value>The reference number.</value>
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the reject reason text.
        /// </summary>
        /// <value>The reject reason text.</value>
        public string RejectReasonText { get; set; }

        /// <summary>
        /// Gets or sets the reject reason text_ HTML comments.
        /// </summary>
        /// <value>The reject reason text_ HTML comments.</value>
        public string RejectReasonText_HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the rm user identifier.
        /// </summary>
        /// <value>The rm user identifier.</value>
        public List<UserLookup> RMUserId { get; set; }

        /// <summary>
        /// Gets or sets the sex code.
        /// </summary>
        /// <value>The sex code.</value>
        public Codes SexCode { get; set; }

        /// <summary>
        /// Gets or sets the sic code.
        /// </summary>
        /// <value>The sic code.</value>
        public Codes SicCode { get; set; }

        /// <summary>
        /// Gets or sets the sic code description.
        /// </summary>
        /// <value>The sic code description.</value>
        public string SicCodeDesc { get; set; }

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>The state identifier.</value>
        public Codes StateId { get; set; }

        /// <summary>
        /// Gets or sets the suffix common.
        /// </summary>
        /// <value>The suffix common.</value>
        public Codes SuffixCommon { get; set; }

        /// <summary>
        /// Gets or sets the suffix legal.
        /// </summary>
        /// <value>The suffix legal.</value>
        public string SuffixLegal { get; set; }

        /// <summary>
        /// Gets or sets the tax identifier.
        /// </summary>
        /// <value>The tax identifier.</value>
        public string TaxId { get; set; }

        /// <summary>
        /// Gets or sets the time zone code.
        /// </summary>
        /// <value>The time zone code.</value>
        public Codes TimeZoneCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [time zone tracking].
        /// </summary>
        /// <value><c>true</c> if [time zone tracking]; otherwise, <c>false</c>.</value>
        public bool? TimeZoneTracking { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>The title.</value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the trigger date field.
        /// </summary>
        /// <value>The trigger date field.</value>
        public string TriggerDateField { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use entity role].
        /// </summary>
        /// <value><c>true</c> if [use entity role]; otherwise, <c>false</c>.</value>
        public bool UseEntityRole { get; set; }

        /// <summary>
        /// Gets or sets the wc filling number.
        /// </summary>
        /// <value>The wc filling number.</value>
        public string WcFillingNumber { get; set; }
        /// <summary>
        /// Gets or sets the zip code.
        /// </summary>
        /// <value>The zip code.</value>
        public string ZipCode { get; set; }
        /// <summary>
        /// Gets or sets the combined payment.
        /// </summary>
        /// <value>The combined payment.</value>

#pragma warning disable S125 // Sections of code should not be commented out
                            //public CombinedPayment CombinedPayment { get; set; }

        ///// <summary>
        ///// Gets or sets the instructions.
        ///// </summary>
        ///// <value>The instructions.</value>
        //public EntInstructions Instructions { get; set; }
    }
#pragma warning restore S125 // Sections of code should not be commented out
}