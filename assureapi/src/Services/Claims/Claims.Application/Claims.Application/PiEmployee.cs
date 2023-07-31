namespace Claims.Application
{
    using Claims.Models;
    using System.Collections.Generic;

    public class PiEmployee : PersonInvolved
    {
        /// <summary>
        /// Gets or sets a value indicating whether [ActiveFlag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ActiveFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool ActiveFlag { get; set; }

        /// <summary>
        /// Gets or sets the Activity When Injured.
        /// </summary>
        /// <value>
        /// The ActivityWhenInjured.
        /// </value>
        public string ActivityWhenInjured { get; set; }

        /// <summary>
        /// Gets or sets the actual earning.
        /// </summary>
        /// <value>The Actual Earning.</value>
        public double ActualEarning { get; set; }

        /// <summary>
        /// Gets or sets the Acuity LevelCode.
        /// </summary>
        /// <value>
        /// The AcuityLevelCode.
        /// </value>
        public Codes AcuityLevelCode { get; set; }

        /// <summary>
        /// Gets or sets the Admission Reason.
        /// </summary>
        /// <value>
        /// The AdmissionReason.
        /// </value>
        public string AdmissionReason { get; set; }

        /// <summary>
        /// Gets or sets the Adm Source Code.
        /// </summary>
        /// <value>
        /// The AdmSourceCode.
        /// </value>
        public Codes AdmSourceCode { get; set; }

        /// <summary>
        /// Gets or sets the Body Parts.
        /// </summary>
        /// <value>
        /// The Body Parts list.
        /// </value>
        public List<Codes> BodyParts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Catastrophic Injury Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [CatastrophicInjuryFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool CatastrophicInjuryFlag { get; set; }

        /// <summary>
        /// Gets or sets the Claim Amount.
        /// </summary>
        /// <value>
        /// The ClaimAmount.
        /// </value>
        public double ClaimAmount { get; set; }

        /// <summary>
        /// Gets or sets the ClueSubj Identifier.
        /// </summary>
        /// <value>
        /// The ClueSubjIdentifier.
        /// </value>
        public Codes ClueSubjIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the ClueSubjRemoval Identifier.
        /// </summary>
        /// <value>
        /// The ClueSubjRemovalIdentifier.
        /// </value>
        public Codes ClueSubjRemovalIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the Collateral Offset.
        /// </summary>
        /// <value>
        /// The CollateralOffset.
        /// </value>
        public double CollateralOffset { get; set; }

        /// <summary>
        /// Gets or sets the Collateral Sources.
        /// </summary>
        /// <value>
        /// The CollateralSources.
        /// </value>
        public Codes CollateralSources { get; set; }

        /// <summary>
        /// Gets or sets the Comments.
        /// </summary>
        /// <value>
        /// The Comments.
        /// </value>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the County Of Residnc.
        /// </summary>
        /// <value>
        /// The aCountyOfResidnc.
        /// </value>
        public string CountyOfResidnc { get; set; }

        /// <summary>
        /// Gets or sets the CustomFed TaxPer.
        /// </summary>
        /// <value>
        /// The CustomFedTaxPer.
        /// </value>
        public double CustomFedTaxPer { get; set; }

        /// <summary>
        /// Gets or sets the Custom MedTaxPer.
        /// </summary>
        /// <value>
        /// The CustomMedTaxPer.
        /// </value>
        public double CustomMedTaxPer { get; set; }

        /// <summary>
        /// Gets or sets the Custom SSTaxPer.
        /// </summary>
        /// <value>
        /// The CustomSSTaxPer.
        /// </value>
        public double CustomSSTaxPer { get; set; }

        /// <summary>
        /// Gets or sets the Custom STTaxPer.
        /// </summary>
        /// <value>
        /// The CustomSTTaxPer.
        /// </value>
        public double CustomSTTaxPer { get; set; }

        /// <summary>
        /// Gets or sets the Daily Hours.
        /// </summary>
        /// <value>
        /// The DailyHours.
        /// </value>
        public double DailyHours { get; set; }

        /// <summary>
        /// Gets or sets the Daily Rate.
        /// </summary>
        /// <value>
        /// The DailyRate.
        /// </value>
        public double DailyRate { get; set; }

        /// <summary>
        /// Gets or sets the date of Driverslicexp.
        /// </summary>
        /// <value>
        /// The date of Driverslicexp.
        /// </value>
        [DataType(DataType.Date)]
        public string DateDriverslicexp { get; set; }

        /// <summary>
        /// Gets or sets the Date Hired.
        /// </summary>
        /// <value>
        /// The DateHired.
        /// </value>
        [DataType(DataType.Date)]
        public string DateHired { get; set; }

        /// <summary>
        /// Gets or sets the date of Admission.
        /// </summary>
        /// <value>
        /// The date of Admission.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfAdmission { get; set; }

        /// <summary>
        /// Gets or sets the date of Death.
        /// </summary>
        /// <value>
        /// The date of Death.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfDeath { get; set; }

        /// <summary>
        /// Gets or sets the date of Discharge.
        /// </summary>
        /// <value>
        /// The date of Discharge.
        /// </value>
        [DataType(DataType.Date)]
        public string DateOfDischarge { get; set; }

        /// <summary>
        /// Gets or sets the DeptAssigned Eid.
        /// </summary>
        /// <value>
        /// The DeptAssignedEid.
        /// </value>
        public Codes DeptAssignedEid { get; set; }

        /// <summary>
        /// Gets or sets the Desc By Witness.
        /// </summary>
        /// <value>
        /// The DescByWitness.
        /// </value>
        public string DescByWitness { get; set; }

        /// <summary>
        /// Gets or sets the diagnosis list.
        /// </summary>
        /// <value>
        /// The diagnosis list.
        /// </value>
        public List<Codes> DiagnosisList { get; set; }

        /// <summary>
        /// Gets or sets the diagnosis list ic D10.
        /// </summary>
        /// <value>
        /// The diagnosis list ic D10.
        /// </value>
        public List<Codes> DiagnosisListicd10 { get; set; }

        /// <summary>
        /// Gets or sets the diagnosis list V Codes
        /// </summary>
        /// <value>
        /// The diagnosis list V Codes
        /// </value>
        public List<Codes> DiagnosisListVCodes { get; set; }

        /// <summary>
        /// Gets or sets the Disabil From Date.
        /// </summary>
        /// <value>
        /// The DisabilFromDate.
        /// </value>
        [DataType(DataType.Date)]
        public string DisabilFromDate { get; set; }

        public Codes DisabilityCode { get; set; }

        /// <summary>
        /// Gets or sets the Disability Option.
        /// </summary>
        /// <value>
        /// The DisabilityOption.
        /// </value>
        public Codes DisabilityOption { get; set; }

        /// <summary>
        /// Gets or sets the DisabilTo Date.
        /// </summary>
        /// <value>
        /// The DisabilToDate.
        /// </value>
        [DataType(DataType.Date)]
        public string DisabilToDate { get; set; }

        /// <summary>
        /// Gets or sets the Discharge DspCode.
        /// </summary>
        /// <value>
        /// The DischargeDspCode.
        /// </value>
        public Codes DischargeDspCode { get; set; }

        /// <summary>
        /// Gets or sets the DriversLic No.
        /// </summary>
        /// <value>
        /// The DriversLicNo.
        /// </value>
        public string DriversLicNo { get; set; }

        /// <summary>
        /// Gets or sets the Drivers lictype code.
        /// </summary>
        /// <value>
        /// The Driverslictypecode.
        /// </value>
        public Codes Driverslictypecode { get; set; }

        /// <summary>
        /// Gets or sets the Drivlic Rstrctcode.
        /// </summary>
        /// <value>
        /// The DrivlicRstrctcode.
        /// </value>
        public Codes DrivlicRstrctcode { get; set; }

        /// <summary>
        /// Gets or sets the Drivlic State.
        /// </summary>
        /// <value>
        /// The DrivlicState.
        /// </value>
        public Codes DrivlicState { get; set; }

        /// <summary>
        /// Gets or sets the DutyStatus Code.
        /// </summary>
        /// <value>
        /// The DutyStatusCode.
        /// </value>
        public Codes DutyStatusCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Elig DisBen Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [EligDisBenFlag]; otherwise, <c>false</c>.
        /// </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public bool EligDisBenFlag { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or sets the Emergency Contact.
        /// </summary>
        /// <value>
        /// The EmergencyContact.
        /// </value>
        public string EmergencyContact { get; set; }

        /// <summary>
        /// Gets or sets the Emergency ContNo.
        /// </summary>
        /// <value>
        /// The EmergencyContNo.
        /// </value>
        public string EmergencyContNo { get; set; }

        /// <summary>
        /// Gets or sets the Employee Number.
        /// </summary>
        /// <value>
        /// The EmployeeNumber.
        /// </value>
        public string EmployeeNumber { get; set; }

        /// <summary>
        /// Gets or sets the employement country.
        /// </summary>
        /// <value>
        /// The employement country.
        /// </value>
        public Codes EmployementCountry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [employer contr sup funds].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [employer contr sup funds]; otherwise, <c>false</c>.
        /// </value>
        public bool EmployerContrSupFunds { get; set; }

        /// <summary>
        /// Gets or sets the EmploymentType Code.
        /// </summary>
        /// <value>
        /// The EmploymentTypeCode.
        /// </value>
        public Codes EmploymentTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the Episode Of CareId.
        /// </summary>
        /// <value>
        /// The EpisodeOfCareId.
        /// </value>
        public string EpisodeOfCareId { get; set; }

        /// <summary>
        /// Gets or sets the Estimated Length Of Disability.
        /// </summary>
        /// <value>
        /// The EstLenDisability.
        /// </value>
        public int EstLenDisability { get; set; }

        /// <summary>
        /// Gets or sets the Est Rtw Date.
        /// </summary>
        /// <value>
        /// The EstRtwDate.
        /// </value>
        [DataType(DataType.Date)]
        public string EstRtwDate { get; set; }

        /// <summary>
        /// Gets or sets the Event Id.
        /// </summary>
        /// <value>
        /// The EventId.
        /// </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public int EventId { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or sets a value indicating whether [Exempt StatusFlag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ExemptStatusFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool ExemptStatusFlag { get; set; }

        /// <summary>
        /// Gets or sets the Exp Length Of Stay.
        /// </summary>
        /// <value>
        /// The ExpLengthOfStay.
        /// </value>
        public int ExpLengthOfStay { get; set; }

        /// <summary>
        /// Gets or sets the ExtentOfIncapacity Code.
        /// </summary>
        /// <value>
        /// The ExtentOfIncapacityCode.
        /// </value>
        public Codes ExtentOfIncapacityCode { get; set; }

        /// <summary>
        /// Gets or sets the Facility DeptEid.
        /// </summary>
        /// <value>
        /// The FacilityDeptEid.
        /// </value>
        public Codes FacilityDeptEid { get; set; }

        /// <summary>
        /// Gets or sets the Facility UnitCode.
        /// </summary>
        /// <value>
        /// The FacilityUnitCode.
        /// </value>
        public Codes FacilityUnitCode { get; set; }

        /// <summary>
        /// Gets or sets the FEIN.
        /// </summary>
        /// <value>
        /// The FEIN.
        /// </value>
        public string FEIN { get; set; }

        /// <summary>
        /// Gets or sets the FileClosing date.
        /// </summary>
        /// <value>
        /// The FileClosingdate.
        /// </value>
        [DataType(DataType.Date)]
        public string FileClosingdate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [FullTime Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [FullTimeFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool FullTimeFlag { get; set; }

        /// <summary>
        /// Gets or sets the Gross Earnings.
        /// </summary>
        /// <value>
        /// The GrossEarnings.
        /// </value>
        public double GrossEarnings { get; set; }

        /// <summary>
        /// Gets or sets the HcoId No.
        /// </summary>
        /// <value>
        /// The HcoIdNo.
        /// </value>
        public string HcoIdNo { get; set; }

        /// <summary>
        /// Gets or sets the HcoSite Id No.
        /// </summary>
        /// <value>
        /// The HcoSiteIdNo.
        /// </value>
        public string HcoSiteIdNo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [help SSL applicable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [help SSL applicable]; otherwise, <c>false</c>.
        /// </value>
        public bool HelpSSLApplicable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Hired In Jurisdiction].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Hired In Jurisdiction]; otherwise, <c>false</c>.
        /// </value>
        public bool HiredInSteFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Hospital Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [HospitalFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool HospitalFlag { get; set; }

        /// <summary>
        /// Gets or sets the hospitals.
        /// </summary>
        /// <value>
        /// The hospitals.
        /// </value>
        public List<Lookups> Hospitals { get; set; }

        /// <summary>
        /// Gets or sets the Hourly Rate.
        /// </summary>
        /// <value>
        /// The HourlyRate.
        /// </value>
        public double HourlyRate { get; set; }

        /// <summary>
        /// Gets or sets the HrangeEnd Date.
        /// </summary>
        /// <value>
        /// The HrangeEndDate.
        /// </value>
        [DataType(DataType.Date)]
        public string HrangeEndDate { get; set; }

        /// <summary>
        /// Gets or sets the HrangeStart Date.
        /// </summary>
        /// <value>
        /// The HrangeStartDate.
        /// </value>
        [DataType(DataType.Date)]
        public string HrangeStartDate { get; set; }

        /// <summary>
        /// Gets or sets the HTML comments.
        /// </summary>
        /// <value>
        /// The HTML comments.
        /// </value>
        public string HtmlComments { get; set; }

        /// <summary>
        /// Gets or sets the Illness Code.
        /// </summary>
        /// <value>
        /// The IllnessCode.
        /// </value>
        public Codes IllnessCode { get; set; }

        /// <summary>
        /// Gets or sets the Impairment.
        /// </summary>
        /// <value>
        /// The Impairment.
        /// </value>
        public bool Impairment { get; set; }

        /// <summary>
        /// Gets or sets the Injury CatCode.
        /// </summary>
        /// <value>
        /// The InjuryCatCode.
        /// </value>
        public Codes InjuryCatCode { get; set; }

        /// <summary>
        /// Gets or sets the Injury Cause Code.
        /// </summary>
        /// <value>
        /// The InjuryCauseCode.
        /// </value>
        public Codes InjuryCauseCode { get; set; }

        /// <summary>
        /// Gets or sets the Injury Codes.
        /// </summary>
        /// <value>
        /// The Injury Codes list.
        /// </value>
        public List<Codes> InjuryCodes { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [InjuryIllnessFlg].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [InjuryIllnessFlg]; otherwise, <c>false</c>.
        /// </value>
        public int InjuryIllnessFlg { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Injury Inconsistent With PoliceRPT Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [InjuryInconsistentWithPoliceRPTFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool InjuryInconsistentWithPoliceRPTFlag { get; set; }

        /// <summary>
        /// Gets or sets the InsPlanGroupNo.
        /// </summary>
        /// <value>
        /// The InsPlanGroupNo.
        /// </value>
        public string InsPlanGroupNo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Insurable Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Insurable Flag]; otherwise, <c>false</c>.
        /// </value>
        public bool InsurableFlag { get; set; }

        /// <summary>
        /// Gets or sets the JobClass Code.
        /// </summary>
        /// <value>
        /// The JobClassCode.
        /// </value>
        public Codes JobClassCode { get; set; }

        /// <summary>
        /// Gets or sets the Last Verified Date.
        /// </summary>
        /// <value>
        /// The LastVerifiedDate.
        /// </value>
        [DataType(DataType.Date)]
        public string LastVerifiedDate { get; set; }

        /// <summary>
        /// Gets or sets the Len Of SvcDays.
        /// </summary>
        /// <value>
        /// The LenOfSvcDays.
        /// </value>
        public int LenOfSvcDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [LostConsc Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LostConscFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool LostConscFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Lost WorkFlag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [LostWorkFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool LostWorkFlag { get; set; }

        /// <summary>
        /// Gets or sets the MajorHand Code.
        /// </summary>
        /// <value>
        /// The MajorHandCode.
        /// </value>
        public Codes MajorHandCode { get; set; }

        /// <summary>
        /// Gets or sets the MaritalStat Code.
        /// </summary>
        /// <value>
        /// The MaritalStatCode.
        /// </value>
        public Codes MaritalStatCode { get; set; }

        /// </summary>
        /// <value>
        /// The Med Cert Rcd Date.
        /// </value>
        [DataType(DataType.Date)]
        public string MedCertRcdDate { get; set; }

        /// <summary>
        /// Gets or sets the Medical Conditions.
        /// </summary>
        /// <value>
        /// The Medical Conditions list.
        /// </value>
        public List<Codes> MedicalConditions { get; set; }

        /// <summary>
        /// Gets or sets the medical exemption.
        /// </summary>
        /// <value>
        /// The medical exemption.
        /// </value>
        public Codes MedicalExemption { get; set; }

        /// <summary>
        /// Gets or sets the Medical Rcd No.
        /// </summary>
        /// <value>
        /// The MedicalRcdNo.
        /// </value>
        public string MedicalRcdNo { get; set; }

        /// <summary>
        /// Gets or sets the Medications.
        /// </summary>
        /// <value>
        /// The Medications.
        /// </value>
        public string Medications { get; set; }

        /// <summary>
        /// Gets or sets the Monthly Rate.
        /// </summary>
        /// <value>
        /// The MonthlyRate.
        /// </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public double MonthlyRate { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        //mkaur33
        /// Gets or sets the NatureOfInjury.
        /// </summary>
        /// <value>
        /// The NatureOfInjury.
        /// </value>
        public Codes NatureOfInjury { get; set; }

        /// <summary>
        /// Gets or sets the NcciClassCode.
        /// </summary>
        /// <value>
        /// The NcciClassCode.
        /// </value>
        public Codes NcciClassCode { get; set; }

        /// <summary>
        /// Gets or sets the No Of Exemptions.
        /// </summary>
        /// <value>
        /// The NoOfExemptions.
        /// </value>
        public int NoOfExemptions { get; set; }

        /// <summary>
        /// Gets or sets the Num Of Violations.
        /// </summary>
        /// <value>
        /// The Num Of Violations.
        /// </value>
        public int NumOfViolations { get; set; }

        /// <summary>
        /// Gets or sets the Osha Acc Desc.
        /// </summary>
        /// <value>
        /// The OshaAccDesc.
        /// </value>
        public string OshaAccDesc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Osha RecFlag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [OshaRecFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool OshaRecFlag { get; set; }

        /// <summary>
        /// Gets or sets the Other Medcond.
        /// </summary>
        /// <value>
        /// The OtherMedcond.
        /// </value>
        public string OtherMedcond { get; set; }

        /// <summary>
        /// Gets or sets the Other Treatments.
        /// </summary>
        /// <value>
        /// The OtherTreatments.
        /// </value>
        public string OtherTreatments { get; set; }

        /// <summary>
        /// Gets or sets the Patient Acct No.
        /// </summary>
        /// <value>
        /// The PatientAcctNo.
        /// </value>
        public string PatientAcctNo { get; set; }

        /// <summary>
        /// Gets or sets the Patient CondCode.
        /// </summary>
        /// <value>
        /// The PatientCondCode.
        /// </value>
        public Codes PatientCondCode { get; set; }

        /// <summary>
        /// Gets or sets the Patient Id.
        /// </summary>
        /// <value>
        /// The PatientId.
        /// </value>
        public int PatientId { get; set; }

        /// <summary>
        /// Gets or sets the Patient RoomNo.
        /// </summary>
        /// <value>
        /// The PatientRoomNo.
        /// </value>
        public string PatientRoomNo { get; set; }

        ////  public Codes AdmTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the Patient StatCode.
        /// </summary>
        /// <value>
        /// The PatientStatCode.
        /// </value>
        public Codes PatientStatCode { get; set; }

        /// <summary>
        /// Gets or sets the Patient TypeCode.
        /// </summary>
        /// <value>
        /// The PatientTypeCode.
        /// </value>
        public Codes PatientTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the PayAmount.
        /// </summary>
        /// <value>
        /// The PayAmount.
        /// </value>
        public double PayAmount { get; set; }

        /// <summary>
        /// Gets or sets the PayType Code.
        /// </summary>
        /// <value>
        /// The PayTypeCode.
        /// </value>
        public Codes PayTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the physicians.
        /// </summary>
        /// <value>
        /// The physicians.
        /// </value>
        public List<Lookups> Physicians { get; set; }

        /// <summary>
        /// Gets or sets the Pi Eid.
        /// </summary>
        /// <value>
        /// The PiEid.
        /// </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public Lookups PiEid { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or sets the Pi row identifier.
        /// </summary>
        /// <value>
        /// The Pirowidentifier.
        /// </value>
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public int PiRowId { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword

        /// <summary>
        /// Gets or sets the Position Code.
        /// </summary>
        /// <value>
        /// The PositionCode.
        /// </value>
        public Codes PositionCode { get; set; }

        /// <summary>
        /// Gets or sets the PostWeekly Wage.
        /// </summary>
        /// <value>
        /// The PostWeeklyWage.
        /// </value>
        public double PostWeeklyWage { get; set; }

        /// <summary>
        /// Gets or sets the PreExisting Condition.
        /// </summary>
        /// <value>
        /// The PreExistingCondition.
        /// </value>
        public Codes PreExistingCondition { get; set; }

        /// <summary>
        /// Gets or sets the PrimaryPay Code.
        /// </summary>
        /// <value>
        /// The PrimaryPayCode.
        /// </value>
        public Codes PrimaryPayCode { get; set; }

        /// <summary>
        /// Gets or sets the Prognosis.
        /// </summary>
        /// <value>
        /// The Prognosis.
        /// </value>
        public string Prognosis { get; set; }

        /// <summary>
        /// Gets or sets the QiSignifCode.
        /// </summary>
        /// <value>
        /// The QiSignifCode.
        /// </value>
        public Codes QiSignifCode { get; set; }

        /// <summary>
        /// Gets or sets the RaceEnth Code.
        /// </summary>
        /// <value>
        /// The RaceEnthCode.
        /// </value>
        public Codes RaceEnthCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Regular Job].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Regular Job]; otherwise, <c>false</c>.
        /// </value>
        public bool RegularJobFlag { get; set; }

        /// <summary>
        /// Gets or sets the Drivlic State.
        /// </summary>
        /// <value>
        /// The DrivlicState.
        /// </value>
        public string RehabText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PiEmployee"/> is resident.
        /// </summary>
        /// <value>
        ///   <c>true</c> if resident; otherwise, <c>false</c>.
        /// </value>
        public bool Resident { get; set; }

        /// <summary>
        /// Gets or sets the salary currency.
        /// </summary>
        /// <value>
        /// The salary currency.
        /// </value>
        public Codes SalaryCurrency { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [SFSS applicable].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [SFSS applicable]; otherwise, <c>false</c>.
        /// </value>
        public bool SFSSApplicable { get; set; }

        /// <summary>
        /// Gets or sets the Std Disability Type.
        /// </summary>
        /// <value>
        /// The StdDisabilityType.
        /// </value>
        public Codes StdDisabilityType { get; set; }

        /// <summary>
        /// Gets or sets the supervisor eid.
        /// </summary>
        /// <value>
        /// The supervisor eid.
        /// </value>
        public Lookups SupervisorEid { get; set; }

        /// <summary>
        /// Gets or sets the Symptoms Desc.
        /// </summary>
        /// <value>
        /// The SymptomsDesc.
        /// </value>
        public string SymptomsDesc { get; set; }

        /// <summary>
        /// Gets or sets the Term Date.
        /// </summary>
        /// <value>
        /// The TermDate.
        /// </value>
        [DataType(DataType.Date)]
        public string TermDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [threshold claimed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [threshold claimed]; otherwise, <c>false</c>.
        /// </value>
        public bool ThresholdClaimed { get; set; }

        /// <summary>
        /// Gets or sets the Treatments.
        /// </summary>
        /// <value>
        /// The Treatments list.
        /// </value>
        public List<Codes> Treatments { get; set; }
        /// <summary>
        /// Gets or sets the Weekly Hours.
        /// </summary>
        /// <value>
        /// The WeeklyHours.
        /// </value>
        public double WeeklyHours { get; set; }

        /// <summary>
        /// Gets or sets the Weekly Rate.
        /// </summary>
        /// <value>
        /// The WeeklyRate.
        /// </value>
        public double WeeklyRate { get; set; }

        /// <summary>
        /// Gets or sets the Weight.
        /// </summary>
        /// <value>
        /// The Weight.
        /// </value>
        public int Weight { get; set; }

        /// <summary>
        /// Gets or sets the Where Injury Taken.
        /// </summary>
        /// <value>
        /// The WhereInjuryTaken.
        /// </value>
        public string WhereInjuryTaken { get; set; }

        /// <summary>
        /// Gets or sets the Why At Facility.
        /// </summary>
        /// <value>
        /// The WhyAtFacility.
        /// </value>
        public string WhyAtFacility { get; set; }

        /// <summary>
        /// Gets or sets the Workday StartTimee.
        /// </summary>
        /// <value>
        /// The WorkdayStartTime.
        /// </value>
        [DataType(DataType.Time)]
        public string WorkdayStartTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkFri Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkFriFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkFriFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkMon Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkMonFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkMonFlag { get; set; }

        /// <summary>
        /// Gets or sets the WorkPermit Date.
        /// </summary>
        /// <value>
        /// The WorkPermitDate.
        /// </value>
        [DataType(DataType.Date)]
        public string WorkPermitDate { get; set; }

        /// <summary>
        /// Gets or sets the WorkPermit Number.
        /// </summary>
        /// <value>
        /// The WorkPermitNumber.
        /// </value>
        public string WorkPermitNumber { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [WorkSat Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkSatFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkSatFlag { get; set; }

        /// Gets or sets a value indicating whether [WorkSun Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkSunFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkSunFlag { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [WorkThu Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkThuFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkThuFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkTue Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkTueFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkTueFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [WorkWed Flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [WorkWedFlag]; otherwise, <c>false</c>.
        /// </value>
        public bool WorkWedFlag { get; set; }
    }
}