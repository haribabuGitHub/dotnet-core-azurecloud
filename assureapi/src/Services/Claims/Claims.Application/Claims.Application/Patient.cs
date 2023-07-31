namespace Claims.Application
{
    using Claims.Models;
    using System.Collections.Generic;

    public class Patient : ViewModel
    {
        public int PatientId { get; set; }
        public Lookups PatientEid { get; set; }
        public string PatientAcctNo { get; set; }
        public string MedicalRcdNo { get; set; }
        [DataType(DataType.Date)]
        public string DateOfAdmission { get; set; }
        public string TimeOfAdmission { get; set; }
        [DataType(DataType.Date)]
        public string DateOfDischarge { get; set; }
        public string TimeOfDischarge { get; set; }
        public string AdmissionReason { get; set; }
        public Codes AdmTypeCode { get; set; }
        public Codes AdmSourceCode { get; set; }
        public Codes AcuityLevelCode { get; set; }
        public bool CardiacArrest { get; set; }
        public Codes PatientStatCode { get; set; }
        public Codes PatientCondCode { get; set; }
        public Codes DischargeDspCode { get; set; }
        public int ExpLengthOfStay { get; set; }
        public double ExpectedCost { get; set; }
        public string InsPlanGroupNo { get; set; }
        public Codes QiSignifCode { get; set; }
        public string EpisodeOfCareId { get; set; }
        public Codes PatientTypeCode { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public Codes MaritalStatCode { get; set; }
        public Codes RaceEnthCode { get; set; }
        [DataType(DataType.Date)]
        public string DateOfDeath { get; set; }
        public Codes PrimaryPayCode { get; set; }
        public Codes SecondPayCode { get; set; }
        public string EmergencyContact { get; set; }
        public string EmergencyContNo { get; set; }
        public string PatientRoomNo { get; set; }
        public Codes FacilityUnitCode { get; set; }
        public Codes FacilityDeptEid { get; set; }
        public string HcoIdNo { get; set; }
        public string HcoSiteIdNo { get; set; }
        public Lookups PriPhysicianEid { get; set; }
        public Lookups AdmPhysicianEid { get; set; }
        public int NbApgarScore { get; set; }
        public double NbBirthWeight { get; set; }
        public int NbLenOfGest { get; set; }
        public Codes NbNicuStay { get; set; }
        [DataType(DataType.Date)]
        public string NbNicuAdmDate { get; set; }
        [DataType(DataType.Date)]
        public string NbNicuDischDate { get; set; }
        public Codes NbCephalicMold { get; set; }
        public string NbEpsOfCareId { get; set; }
        public int NbmParity { get; set; }
        public Codes NbmPriorCSect { get; set; }
        public Codes NbmMedIndLabor { get; set; }
        public int NbmLiveBirths { get; set; }
        public int NbmStillBirths { get; set; }
        public int NbmGravida { get; set; }
        public string NbmEpsOfCareId { get; set; }
        public Codes DisabilityCode { get; set; }
        public Codes IllnessCode { get; set; }
        public int LostConscFlag { get; set; }
        public string WhyAtFacility { get; set; }

        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity PatientEntity { get; set; }

        public List<Codes> ActionsTaken { get; set; }
        public List<Codes> DRGCodes { get; set; }
        public List<Lookups> AttendedPhysicians { get; set; }
        public List<Codes> BodyParts { get; set; }
        public List<Codes> DiagnosisList { get; set; }
        public List<Codes> InjuryCodes { get; set; }
        public List<Codes> Treatments { get; set; }

    }
}