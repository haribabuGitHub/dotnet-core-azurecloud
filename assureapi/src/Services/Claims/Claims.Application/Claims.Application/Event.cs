namespace Claims.Application
{

    using Claims.Models;
    using System.Collections.Generic;

    public class Event : ViewModel
    {
        /// <summary>
        /// Gets or sets the account identifier.
        /// </summary>
        /// <value>
        /// The account identifier.
        /// </value>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the address line 1.
        /// </summary>
        /// <value>
        /// The address line 1.
        /// </value>
        public string Addr1 { get; set; }

        /// <summary>
        /// Gets or sets the address line 2.
        /// </summary>
        /// <value>
        /// The address line 2.
        /// </value>
        public string Addr2 { get; set; }

        /// <summary>
        /// Gets or sets the address line 3.
        /// </summary>
        /// <value>
        /// The address line 3.
        /// </value>
        public string Addr3 { get; set; }

        /// <summary>
        /// Gets or sets the address line 4.
        /// </summary>
        /// <value>
        /// The address line 4.
        /// </value>
        public string Addr4 { get; set; }

        /// <summary>
        /// Gets or sets the brief desc.
        /// </summary>
        /// <value>
        /// The brief desc.
        /// </value>
        public string BriefDesc { get; set; }

        /// <summary>
        /// Gets or sets the catastrophe number.
        /// </summary>
        /// <value>
        /// The catastrophe number.
        /// </value>
        public Codes CatastropheNumber { get; set; }

        /// <summary>
        /// Gets or sets the cause code.
        /// </summary>
        /// <value>
        /// The cause code.
        /// </value>
        public Codes CauseCode { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        public string City { get; set; }

        /// <summary>
        /// Gets or Sets the Client Program ID.
        /// <value>
        /// The Client Program ID
        /// </value>
        /// </summary>
        public Lookups ClientProgramID { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [conf record flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [conf record flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ConfRecFlag { get; set; }

        /// <summary>
        /// Gets or sets the country code.
        /// </summary>
        /// <value>
        /// The country code.
        /// </value>
        public Codes CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the county of injury.
        /// </summary>
        /// <value>
        /// The county of injury.
        /// </value>
        public string CountyOfInjury { get; set; }

        /// <summary>
        /// Gets or sets the date carrier notif.
        /// </summary>
        /// <value>
        /// The date carrier notif.
        /// </value>
        [DataType(DataType.Date)]
        public string DateCarrierNotif { get; set; }

        /// <summary>
        /// Gets or sets the date of event.
        /// </summary>
        /// <value>
        /// The date of event.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfEvent { get; set; }

        /// <summary>
        /// Gets or sets the date physical advised.
        /// </summary>
        /// <value>
        /// The date physical advised.
        /// </value>
        [DataType(DataType.Date)]
        public string DatePhysAdvised { get; set; }

        /// <summary>
        /// Gets or sets the date reported.
        /// </summary>
        /// <value>
        /// The date reported.
        /// </value>
        [DataType(DataType.Date)]
        public string DateReported { get; set; }

        /// <summary>
        /// Gets or sets the date RPTD to rm.
        /// </summary>
        /// <value>
        /// The date RPTD to rm.
        /// </value>
        [DataType(DataType.Date)]
        public string DateRptdToRm { get; set; }

        /// <summary>
        /// Gets or sets the date to follow up.
        /// </summary>
        /// <value>
        /// The date to follow up.
        /// </value>
        [DataType(DataType.Date)]
        public string DateToFollowUp { get; set; }

        /// <summary>
        /// Gets or sets the dept eid.
        /// </summary>
        /// <value>
        /// The dept eid.
        /// </value>
        public Codes DeptEid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [dept head advised].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [dept head advised]; otherwise, <c>false</c>.
        /// </value>
        public bool DeptHeadAdvised { get; set; }

        /// <summary>
        /// Gets or sets the dept involved eid.
        /// </summary>
        /// <value>
        /// The dept involved eid.
        /// </value>
        public Codes DeptInvolvedEid { get; set; }

        /// <summary>
        /// Gets or sets the event description.
        /// </summary>
        /// <value>
        /// The event description.
        /// </value>
        public string EventDescription { get; set; }

        /// <summary>
        /// Gets or sets the event description_ HTML comments.
        /// </summary>
        /// <value>
        /// The event description_ HTML comments.
        /// </value>
        public string EventDescription_HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets the event ind code.
        /// </summary>
        /// <value>
        /// The event ind code.
        /// </value>
        public Codes EventIndCode { get; set; }

        /// <summary>
        /// Gets or sets the event number.
        /// </summary>
        /// <value>
        /// The event number.
        /// </value>
        public string EventNumber { get; set; }

        /// <summary>
        /// Gets or sets the event qm.
        /// </summary>
        /// <value>
        /// The event qm.
        /// </value>
        public EventQM EventQM { get; set; }

        /// <summary>
        /// Gets or sets the event status code.
        /// </summary>
        /// <value>
        /// The event status code.
        /// </value>
        public Codes EventStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the event type code.
        /// </summary>
        /// <value>
        /// The event type code.
        /// </value>
        public Codes EventTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the event x actions.
        /// </summary>
        /// <value>
        /// The event x actions.
        /// </value>
        public List<Codes> EventXAction { get; set; }

        /// <summary>
        /// Gets or sets the event x outcome.
        /// </summary>
        /// <value>
        /// The event x outcome.
        /// </value>
        public List<Codes> EventXOutcome { get; set; }

        /// <summary>
        /// Gets or sets the injury from date.
        /// </summary>
        /// <value>
        /// The injury from date.
        /// </value>
        [DataType(DataType.Date)]
        public string InjuryFromDate { get; set; }

        /// <summary>
        /// Gets or sets the injury to date.
        /// </summary>
        /// <value>
        /// The injury to date.
        /// </value>
        //[DataType(DataType.Date)]
        public string InjuryToDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Is Recipient].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Is Recipient]; otherwise, <c>false</c>.
        /// </value>
        public bool IsRecipient { get; set; }

        /// <summary>
        /// Gets or sets the location area desc.
        /// </summary>
        /// <value>
        /// The location area desc.
        /// </value>
        public string LocationAreaDesc { get; set; }

        /// <summary>
        /// Gets or sets the location area desc_ HTML comments.
        /// </summary>
        /// <value>
        /// The location area desc_ HTML comments.
        /// </value>
        public string LocationAreaDesc_HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the location type code.
        /// </summary>
        /// <value>
        /// The location type code.
        /// </value>
        public Codes LocationTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the no of fatalities.
        /// </summary>
        /// <value>
        /// The no of fatalities.
        /// </value>
        public int NoOfFatalities { get; set; }

        /// <summary>
        /// Gets or sets the no of injuries.
        /// </summary>
        /// <value>
        /// The no of injuries.
        /// </value>
        public int NoOfInjuries { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [on premise flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [on premise flag]; otherwise, <c>false</c>.
        /// </value>
        public bool OnPremiseFlag { get; set; }

        /// <summary>
        /// Gets or sets the physical notes.
        /// </summary>
        /// <value>
        /// The physical notes.
        /// </value>
        public string PhysNotes { get; set; }

        /// <summary>
        /// Gets or sets the primary loc code.
        /// </summary>
        /// <value>
        /// The primary loc code.
        /// </value>
        public Codes PrimaryLocCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [release signed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [release signed]; otherwise, <c>false</c>.
        /// </value>
        public bool ReleaseSigned { get; set; }

        /// <summary>
        /// Gets or sets the reporter entity.
        /// </summary>
        /// <value>
        /// The reporter entity.
        /// </value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity ReporterEntity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [require intervention].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [require intervention]; otherwise, <c>false</c>.
        /// </value>
        public bool RequireIntervention { get; set; }

        /// <summary>
        /// Gets or sets the RPTD by eid.
        /// </summary>
        /// <value>
        /// The RPTD by eid.
        /// </value>
        public Lookups RptdByEid { get; set; }

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        public Codes StateId { get; set; }

        /// <summary>
        /// Gets or sets the time of event.
        /// </summary>
        /// <value>
        /// The time of event.
        /// </value>
        [DataType(DataType.Time)]
        public string TimeOfEvent { get; set; }

        /// <summary>
        /// Gets or sets the time physical advised.
        /// </summary>
        /// <value>
        /// The time physical advised.
        /// </value>
        [DataType(DataType.Time)]
        public string TimePhysAdvised { get; set; }

        /// <summary>
        /// Gets or sets the time reported.
        /// </summary>
        /// <value>
        /// The time reported.
        /// </value>
        [DataType(DataType.Time)]
        public string TimeReported { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [treatment given].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [treatment given]; otherwise, <c>false</c>.
        /// </value>
        public bool TreatmentGiven { get; set; }

        /// <summary>
        /// Gets or sets the zip code.
        /// </summary>
        /// <value>
        /// The zip code.
        /// </value>
        public string ZipCode { get; set; }
    }
}