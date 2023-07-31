namespace Claims.Application
{
    using Claims.Models;
    using System.Collections.Generic;

    public class Claim : ViewModel
    {
        /// <summary>
        /// Gets or sets the accident desc code.
        /// </summary>
        /// <value>
        /// The accident desc code.
        /// </value>
        public Codes AccidentDescCode { get; set; }

        /// <summary>
        /// Gets or sets the accident type code.
        /// </summary>
        /// <value>
        /// The accident type code.
        /// </value>
        public Codes AccidentTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the acord.
        /// </summary>
        /// <value>
        /// The acord.
        /// </value>
        public List<SupplementalField> Acord { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [adjust print dates flag].
        /// </summary>
        /// <value>
        /// <c>true</c> if [adjust print dates flag]; otherwise, <c>false</c>.
        /// </value>
        public bool AdjustPrintDatesFlag { get; set; }

        /// <summary>
        /// Gets or sets the aia code12.
        /// </summary>
        /// <value>
        /// The aia code12.
        /// </value>
        public Codes AIACode12 { get; set; }

        /// <summary>
        /// Gets or sets the aia code34.
        /// </summary>
        /// <value>
        /// The aia code34.
        /// </value>
        public Codes AIACode34 { get; set; }

        /// <summary>
        /// Gets or sets the aia code56.
        /// </summary>
        /// <value>
        /// The aia code56.
        /// </value>
        public Codes AIACode56 { get; set; }

        /// <summary>
        /// Gets or sets the ben calculate pay start.
        /// </summary>
        /// <value>
        /// The ben calculate pay start.
        /// </value>
        [DataType(DataType.Date)]
        public string BenCalcPayStart { get; set; }

        /// <summary>
        /// Gets or sets the ben calculate pay to.
        /// </summary>
        /// <value>
        /// The ben calculate pay to.
        /// </value>
        [DataType(DataType.Date)]
        public string BenCalcPayTo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [beneficiary known by caller flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [beneficiary known by caller flag]; otherwise, <c>false</c>.
        /// </value>
        public bool BeneficiaryKnownByCallerFlag { get; set; }

        /// <summary>
        /// Gets or sets the benefits start.
        /// </summary>
        /// <value>
        /// The benefits start.
        /// </value>
        [DataType(DataType.Date)]
        public string BenefitsStart { get; set; }

        /// <summary>
        /// Gets or sets the benefits through.
        /// </summary>
        /// <value>
        /// The benefits through.
        /// </value>
        [DataType(DataType.Date)]
        public string BenefitsThrough { get; set; }

        /// <summary>
        /// Gets or sets the catastrophe code.
        /// </summary>
        /// <value>
        /// The catastrophe code.
        /// </value>
        public Codes CatastropheCode { get; set; }

        /// <summary>
        /// Gets or sets the catastrophe row identifier.
        /// </summary>
        /// <value>
        /// The catastrophe row identifier.
        /// </value>
        public int CatastropheRowId { get; set; }

        /// <summary>
        /// Gets or sets the catstrophe decision flag.
        /// </summary>
        /// <value>
        /// The catstrophe decision flag.
        /// </value>
        public int CatstropheDecisionFlag { get; set; }

        /// <summary>
        /// Gets or sets the CauseOfDeath.
        /// </summary>
        /// <value>
        /// The Cause Of Death.
        /// </value>
        public Codes CauseOfDeath { get; set; }

        /// <summary>
        /// Gets or sets the channel code.
        /// </summary>
        /// <value>
        /// The channel code.
        /// </value>
        public Codes ChannelCode { get; set; }

        /// <summary>
        /// Gets or sets the claim category code.
        /// </summary>
        /// <value>
        /// The claim category code.
        /// </value>
        public Codes ClaimCategoryCode { get; set; }

        /// <summary>
        /// Gets or sets the claim description code.
        /// </summary>
        /// <value>
        /// The claim description code.
        /// </value>
        public Codes ClaimDescriptionCode { get; set; }

        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int ClaimId { get; set; }

        /// <summary>
        /// Gets or sets the claim lc.
        /// </summary>
        /// <value>
        /// The claim lc.
        /// </value>
        public ClaimXLC ClaimLC { get; set; }

        /// <summary>
        /// Gets or sets the claim number.
        /// </summary>
        /// <value>
        /// The claim number.
        /// </value>
        public string ClaimNumber { get; set; }

        /// <summary>
        /// Gets or sets the claim review code.
        /// </summary>
        /// <value>
        /// The claim review code.
        /// </value>
        public Codes ClaimReviewCode { get; set; }

        /// <summary>
        /// Gets or sets the claim status code.
        /// </summary>
        /// <value>
        /// The claim status code.
        /// </value>
        public Codes ClaimStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the claim supervisor identifier.
        /// </summary>
        /// <value>
        /// The claim supervisor identifier.
        /// </value>
        public List<UserLookup> ClaimSupervisorId { get; set; }

        /// <summary>
        /// Gets or sets the claim type code.
        /// </summary>
        /// <value>
        /// The claim type code.
        /// </value>
        public Codes ClaimTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the class row identifier.
        /// </summary>
        /// <value>
        /// The class row identifier.
        /// </value>
        public int ClassRowId { get; set; }

        /// <summary>
        /// Gets or Sets the Client Program ID.
        /// <value>
        /// The Client Program ID
        /// </value>
        /// </summary>
        public Lookups ClientProgramID { get; set; }

        /// <summary>
        /// Gets or sets the clue fault ind.
        /// </summary>
        /// <value>
        /// The clue fault ind.
        /// </value>
        public Codes ClueFaultInd { get; set; }

        /// <summary>
        /// Gets or sets the clue lossof dispos.
        /// </summary>
        /// <value>
        /// The clue lossof dispos.
        /// </value>
        public Codes ClueLossofDispos { get; set; }

        //nkatiyar, RMA-60959
        /// <summary>
        /// Gets or sets the CluePolicyType.
        /// </summary>
        /// <value>
        /// The Clue Policy Type.
        /// </value>
        public Codes CluePolicyType { get; set; }

        /// <summary>
        /// Gets or sets the clue removal reason.
        /// </summary>
        /// <value>
        /// The clue removal reason.
        /// </value>
        public Codes ClueRemovalReason { get; set; }

        /// <summary>
        /// Gets or sets the clue reporting status.
        /// </summary>
        /// <value>
        /// The clue reporting status.
        /// </value>
        public Codes ClueReportingStatus { get; set; }

        /// <summary>
        /// Gets or sets the comp rate.
        /// </summary>
        /// <value>
        /// The comp rate.
        /// </value>
        public double CompRate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [conf record flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [conf record flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ConfRecFlag { get; set; }

        /// <summary>
        /// Gets or sets the country of death code.
        /// </summary>
        /// <value>
        /// The country of death code.
        /// </value>
        public Codes CountryOfDeathCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the currency.
        /// </summary>
        /// <value>
        /// The type of the currency.
        /// </value>
        public Codes CurrencyType { get; set; }

        //Beg rgupta221 JIRA RMA-35024
        /// <summary>
        /// Gets or sets the dept eid.
        /// </summary>
        /// <value>
        /// The Custom eid.
        /// </value>
        public Codes CustomHierarchy { get; set; }

        /// <summary>
        /// Gets or sets the date fddot RPT.
        /// </summary>
        /// <value>
        /// The date fddot RPT.
        /// </value>
        [DataType(DataType.Date)]
        public string DateFddotRpt { get; set; }

        /// <summary>
        /// Gets or sets the date of claim.
        /// </summary>
        /// <value>
        /// The date of claim.
        /// </value>
        //[System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Date of claim is required")]
        [DataType(DataType.Date)]
        public string DateOfClaim { get; set; }

        /// <summary>
        /// Gets or sets the date of discovery.
        /// </summary>
        /// <value>
        /// The date of discovery.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfDiscovery { get; set; }

        /// <summary>
        /// Gets or sets the date RPTD to rm.
        /// </summary>
        /// <value>
        /// The date RPTD to rm.
        /// </value>
        [DataType(DataType.Date)]
        public string DateRptdToRm { get; set; }

        /// <summary>
        /// Gets or sets the date stdot RPT.
        /// </summary>
        /// <value>
        /// The date stdot RPT.
        /// </value>
        [DataType(DataType.Date)]
        public string DateStdotRpt { get; set; }

        /// <summary>
        /// Gets or sets the disabil from date.
        /// </summary>
        /// <value>
        /// The disabil from date.
        /// </value>
        [DataType(DataType.Date)]
        public string DisabilFromDate { get; set; }

        /// <summary>
        /// Gets or sets the disabil to date.
        /// </summary>
        /// <value>
        /// The disabil to date.
        /// </value>
        [DataType(DataType.Date)]
        public string DisabilToDate { get; set; }

        /// <summary>
        /// Gets or sets the dis type code.
        /// </summary>
        /// <value>
        /// The dis type code.
        /// </value>
        public Codes DisTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the document retention date.
        /// </summary>
        /// <value>
        /// The document retention date.
        /// </value>
        [DataType(DataType.Date)]
        public string DocRetentionDate { get; set; }

        /// <summary>
        /// Gets or sets the DTTM closed.
        /// </summary>
        /// <value>
        /// The DTTM closed.
        /// </value>
        [DataType(DataType.DateTime)]
        public string DttmClosed { get; set; }

        /// <summary>
        /// Gets or sets the duration.
        /// </summary>
        /// <value>
        /// The duration.
        /// </value>
        public int Duration { get; set; }

        /// <summary>
        /// Gets or sets the email addresses.
        /// </summary>
        /// <value>
        /// The email addresses.
        /// </value>
        public string EmailAddresses { get; set; }

        /// <summary>
        /// Gets or sets the error date.
        /// </summary>
        /// <value>
        /// The error date.
        /// </value>
        [DataType(DataType.Date)]
        public string ErrorDate { get; set; }

        /// <summary>
        /// Gets or sets the est collection.
        /// </summary>
        /// <value>
        /// The est collection.
        /// </value>
        public double EstCollection { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets the event number.
        /// </summary>
        /// <value>
        /// The event number.
        /// </value>
        public string EventNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [excl deletion flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [excl deletion flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ExclDeletionFlag { get; set; }

        /// <summary>
        /// Gets or sets the file number.
        /// </summary>
        /// <value>
        /// The file number.
        /// </value>
        public string FileNumber { get; set; }

        /// <summary>
        /// Gets or sets the filing state identifier.
        /// </summary>
        /// <value>
        /// The filing state identifier.
        /// </value>
        public Codes FilingStateId { get; set; }

        /// <summary>
        /// Gets or sets the fraud score.
        /// </summary>
        /// <value>
        /// The fraud score.
        /// </value>
        public int FraudScore { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [high priority flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [high priority flag]; otherwise, <c>false</c>.
        /// </value>
        public bool HighPriorityFlag { get; set; }

        /// <summary>
        /// Gets or sets the Information Req Date.
        /// </summary>
        /// <value>
        /// The InformationReqDate.
        /// </value>
        [DataType(DataType.Date)]
        public string InformationReqDate { get; set; }

        /// <summary>
        /// Gets or sets the insured claim dept eid.
        /// </summary>
        /// <value>
        /// The insured claim dept eid.
        /// </value>
        public Codes InsuredClaimDeptEid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [in traffic flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [in traffic flag]; otherwise, <c>false</c>.
        /// </value>
        public bool InTrafficFlag { get; set; }

        /// <summary>
        /// Gets or Sets the Jurisdictional  County.
        /// <value>
        /// The Jurisdictional  County
        /// </value>
        /// </summary>
        public string JurisCounty { get; set; }

        /// <summary>
        /// Gets or sets the jurisdictionals.
        /// </summary>
        /// <value>
        /// The jurisdictionals.
        /// </value>
        public List<SupplementalField> Jurisdictionals { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [leave only flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [leave only flag]; otherwise, <c>false</c>.
        /// </value>
        public bool LeaveOnlyFlag { get; set; }

        /// <summary>
        /// Gets or sets the line of bus code.
        /// </summary>
        /// <value>
        /// The line of bus code.
        /// </value>
        public Codes LineOfBusCode { get; set; }

        /// <summary>
        /// Gets or sets the loss description.
        /// </summary>
        /// <value>
        /// The loss description.
        /// </value>
        public string LossDescription { get; set; }

        /// <summary>
        /// Gets or sets the loss description HTML comments.
        /// </summary>
        /// <value>
        /// The loss description HTML comments.
        /// </value>
        public string LossDescription_HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [LSS claim ind].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LSS claim ind]; otherwise, <c>false</c>.
        /// </value>
        public bool LssClaimInd { get; set; }

        /// <summary>
        /// Gets or sets the mail sent.
        /// </summary>
        /// <value>
        /// The mail sent.
        /// </value>
        public string MailSent { get; set; }

        /// <summary>
        /// Gets or sets the mco eid.
        /// </summary>
        /// <value>
        /// The mco eid.
        /// </value>
        public Lookups McoEid { get; set; }

        /// <summary>
        /// Gets or sets the method closed code.
        /// </summary>
        /// <value>
        /// The method closed code.
        /// </value>
        public Codes MethodClosedCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [minor involved flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [minor involved flag]; otherwise, <c>false</c>.
        /// </value>
        public bool MinorInvolvedFlag { get; set; }

        /// <summary>
        /// Gets or sets the notice date.
        /// </summary>
        /// <value>
        /// The notice date.
        /// </value>
        [DataType(DataType.Date)]
        public string NoticeDate { get; set; }

        /// <summary>
        /// Gets or sets the notification method code.
        /// </summary>
        /// <value>
        /// The notification method code.
        /// </value>
        public Codes NotificationMethodCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [open flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [open flag]; otherwise, <c>false</c>.
        /// </value>
        public bool OpenFlag { get; set; }

        /// <summary>
        /// Gets or sets the other amt.
        /// </summary>
        /// <value>
        /// The other amt.
        /// </value>
        public double OtherAmt { get; set; }

        /// <summary>
        /// Gets or sets the other offset1.
        /// </summary>
        /// <value>
        /// The other offset1.
        /// </value>
        public double OtherOffset1 { get; set; }

        /// <summary>
        /// Gets or sets the other offset2.
        /// </summary>
        /// <value>
        /// The other offset2.
        /// </value>
        public double OtherOffset2 { get; set; }

        /// <summary>
        /// Gets or sets the other offset3.
        /// </summary>
        /// <value>
        /// The other offset3.
        /// </value>
        public double OtherOffset3 { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [paymnt frozen flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [paymnt frozen flag]; otherwise, <c>false</c>.
        /// </value>
        public bool PaymntFrozenFlag { get; set; }

        /// <summary>
        /// Gets or sets the pension amt.
        /// </summary>
        /// <value>
        /// The pension amt.
        /// </value>
        public double PensionAmt { get; set; }

        /// <summary>
        /// Gets or sets the plan identifier.
        /// </summary>
        /// <value>
        /// The plan identifier.
        /// </value>
        public Lookups PlanId { get; set; }

        /// <summary>
        /// Gets or sets the police agency eid.
        /// </summary>
        /// <value>
        /// The police agency eid.
        /// </value>
        public Lookups PoliceAgencyEid { get; set; }

        /// <summary>
        /// Gets or sets the policy lob code.
        /// </summary>
        /// <value>
        /// The policy lob code.
        /// </value>
        public Codes PolicyLOBCode { get; set; }

        /// <summary>
        /// Gets or sets the post tax ded1.
        /// </summary>
        /// <value>
        /// The post tax ded1.
        /// </value>
        public double PostTaxDed1 { get; set; }

        /// <summary>
        /// Gets or sets the post tax ded2.
        /// </summary>
        /// <value>
        /// The post tax ded2.
        /// </value>
        public double PostTaxDed2 { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [preventable flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [preventable flag]; otherwise, <c>false</c>.
        /// </value>
        public bool PreventableFlag { get; set; }

        /// <summary>
        /// Gets or sets the primary pi employee.
        /// </summary>
        /// <value>
        /// The primary pi employee.
        /// </value>
        public PiEmployee PrimaryPiEmployee { get; set; }

        /// <summary>
        /// Gets or sets the primary policy identifier.
        /// </summary>
        /// <value>
        /// The primary policy identifier.
        /// </value>
        public Lookups PrimaryPolicyId { get; set; }

        /// <summary>
        /// Gets or sets the primary policy identifier enh.
        /// </summary>
        /// <value>
        /// The primary policy identifier enh.
        /// </value>
        public Lookups PrimaryPolicyIdEnh { get; set; }

        /// <summary>
        /// Gets or sets the Proof of Loss Date.
        /// </summary>
        /// <value>
        /// The ProofofLossDate.
        /// </value>
        [DataType(DataType.Date)]
        public string ProofofLossDate { get; set; }

        /// <summary>
        /// Gets or sets the property claim.
        /// </summary>
        /// <value>
        /// The property claim.
        /// </value>
        public ClaimXProperty PropertyClaim { get; set; }

        /// <summary>
        /// Gets or sets the property row identifier.
        /// </summary>
        /// <value>
        /// The property row identifier.
        /// </value>
        public Lookups PropRowId { get; set; }

        /// <summary>
        /// Gets or sets the rate table identifier.
        /// </summary>
        /// <value>
        /// The rate table identifier.
        /// </value>
        public int RateTableId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [reportable flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [reportable flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ReportableFlag { get; set; }

        /// <summary>
        /// Gets or sets the report number.
        /// </summary>
        /// <value>
        /// The report number.
        /// </value>
        public string ReportNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [self insured flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [self insured flag]; otherwise, <c>false</c>.
        /// </value>
        public bool SelfInsuredFlag { get; set; }

        /// <summary>
        /// Gets or sets the service code.
        /// </summary>
        /// <value>
        /// The service code.
        /// </value>
        public Codes ServiceCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [sp handling flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [sp handling flag]; otherwise, <c>false</c>.
        /// </value>
        public bool SpHandlingFlag { get; set; }

        /// <summary>
        /// Gets or sets the ss amt.
        /// </summary>
        /// <value>
        /// The ss amt.
        /// </value>
        public double SsAmt { get; set; }

        /// <summary>
        /// Gets or sets the st dot RPT identifier.
        /// </summary>
        /// <value>
        /// The st dot RPT identifier.
        /// </value>
        public string StDotRptId { get; set; }

        /// <summary>
        /// Gets or sets the submit to iso flag.
        /// </summary>
        /// <value>
        /// The submit to iso flag.
        /// </value>
        public string SubmitToISOFlag { get; set; }

        /// <summary>
        /// Gets or sets the tax flags.
        /// </summary>
        /// <value>
        /// The tax flags.
        /// </value>
        public int TaxFlags { get; set; }

        /// <summary>
        /// Gets or sets the time of claim.
        /// </summary>
        /// <value>
        /// The time of claim.
        /// </value>
        [DataType(DataType.Time)]
        public string TimeOfClaim { get; set; }

        /// <summary>
        /// Gets or sets the underlying loss date.
        /// </summary>
        /// <value>
        /// The underlying loss date.
        /// </value>
        [DataType(DataType.Date)]
        public string UnderlyingLossDate { get; set; }

        /// <summary>
        /// Gets or sets the UnitStat.
        /// </summary>
        /// <value>
        /// The UnitStat.
        /// </value>
        public UnitStat UnitStat { get; set; } //mvinodkumars: added for RMA-71990 - web Api model missing for UnitStat

        /// <summary>
        /// Gets or sets a value indicating whether [VSS claim ind].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [VSS claim ind]; otherwise, <c>false</c>.
        /// </value>
        public bool VssClaimInd { get; set; }
    }
}