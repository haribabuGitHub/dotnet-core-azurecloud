using Claims.Models;
using System.Collections.Generic;

namespace Claims.Application
{

    public class Physician : ViewModel
    {
        /// <summary>
        /// Gets or sets the AppointDate.
        /// </summary>
        /// <value>
        /// The AppointDate.
        /// </value>
        [DataType(DataType.Date)]
        public string AppointDate { get; set; }

        /// <summary>
        /// Gets or sets the BeeperNumber.
        /// </summary>
        /// <value>
        /// The BeeperNumber.
        /// </value>
        public string BeeperNumber { get; set; }

        /// <summary>
        /// Gets or sets the CellularNumber.
        /// </summary>
        /// <value>
        /// The CellularNumber.
        /// </value>
        public string CellularNumber { get; set; }

        /// <summary>
        /// Gets or sets the ContEducation.
        /// </summary>
        /// <value>
        /// The ContEducation.
        /// </value>
        public string ContEducation { get; set; }

        /// <summary>
        /// Gets or sets the DeptAssignedEid.
        /// </summary>
        /// <value>
        /// The DeptAssignedEid.
        /// </value>
        public Codes DeptAssignedEid { get; set; }

        /// <summary>
        /// Gets or sets the EmergencyContact.
        /// </summary>
        /// <value>
        /// The EmergencyContact.
        /// </value>
        public string EmergencyContact { get; set; }

        /// <summary>
        /// Gets or sets the HomeAddr1.
        /// </summary>
        /// <value>
        /// The HomeAddr1.
        /// </value>
        public string HomeAddr1 { get; set; }

        /// <summary>
        /// Gets or sets the HomeAddr2.
        /// </summary>
        /// <value>
        /// The HomeAddr2.
        /// </value>
        public string HomeAddr2 { get; set; }

        /// <summary>
        /// Gets or sets the HomeAddr3.
        /// </summary>
        /// <value>
        /// The HomeAddr3.
        /// </value>
        public string HomeAddr3 { get; set; }

        /// <summary>
        /// Gets or sets the HomeAddr4.
        /// </summary>
        /// <value>
        /// The HomeAddr4.
        /// </value>
        public string HomeAddr4 { get; set; }

        /// <summary>
        /// Gets or sets the HomeCity.
        /// </summary>
        /// <value>
        /// The HomeCity.
        /// </value>
        public string HomeCity { get; set; }

        /// <summary>
        /// Gets or sets the HomeStateId.
        /// </summary>
        /// <value>
        /// The HomeStateId.
        /// </value>
        public Codes HomeStateId { get; set; }

        /// <summary>
        /// Gets or sets the HomeZipCode.
        /// </summary>
        /// <value>
        /// The HomeZipCode.
        /// </value>
        public string HomeZipCode { get; set; }

        /// <summary>
        /// Gets or sets the InternalNumber.
        /// </summary>
        /// <value>
        /// The InternalNumber.
        /// </value>
        public string InternalNumber { get; set; }

        /// <summary>
        /// Gets or sets the LicDeaExpDate.
        /// </summary>
        /// <value>
        /// The LicDeaExpDate.
        /// </value>
        [DataType(DataType.Date)]
        public string LicDeaExpDate { get; set; }

        /// <summary>
        /// Gets or sets the LicDeaNum.
        /// </summary>
        /// <value>
        /// The LicDeaNum.
        /// </value>
        public string LicDeaNum { get; set; }

        /// <summary>
        /// Gets or sets the LicExpiryDate.
        /// </summary>
        /// <value>
        /// The LicExpiryDate.
        /// </value>
        [DataType(DataType.Date)]
        public string LicExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the LicIssueDate.
        /// </summary>
        /// <value>
        /// The LicIssueDate.
        /// </value>
        [DataType(DataType.Date)]
        public string LicIssueDate { get; set; }

        /// <summary>
        /// Gets or sets the LicNum.
        /// </summary>
        /// <value>
        /// The LicNum.
        /// </value>
        public string LicNum { get; set; }

        /// <summary>
        /// Gets or sets the LicState.
        /// </summary>
        /// <value>
        /// The LicState.
        /// </value>
        public Codes LicState { get; set; }

        /// <summary>
        /// Gets or sets the MailingAddr1.
        /// </summary>
        /// <value>
        /// The MailingAddr1.
        /// </value>
        public string MailingAddr1 { get; set; }

        /// <summary>
        /// Gets or sets the MailingAddr2.
        /// </summary>
        /// <value>
        /// The MailingAddr2.
        /// </value>
        public string MailingAddr2 { get; set; }

        /// <summary>
        /// Gets or sets the MailingAddr3.
        /// </summary>
        /// <value>
        /// The MailingAddr3.
        /// </value>
        public string MailingAddr3 { get; set; }

        /// <summary>
        /// Gets or sets the MailingAddr4.
        /// </summary>
        /// <value>
        /// The MailingAddr4.
        /// </value>
        public string MailingAddr4 { get; set; }

        /// <summary>
        /// Gets or sets the MailingCity.
        /// </summary>
        /// <value>
        /// The MailingCity.
        /// </value>
        public string MailingCity { get; set; }

        /// <summary>
        /// Gets or sets the MailingStateId.
        /// </summary>
        /// <value>
        /// The MailingStateId.
        /// </value>
        public Codes MailingStateId { get; set; }

        /// <summary>
        /// Gets or sets the MailingZipCode.
        /// </summary>
        /// <value>
        /// The MailingZipCode.
        /// </value>
        public string MailingZipCode { get; set; }

        /// <summary>
        /// Gets or sets the MaritalStatCode.
        /// </summary>
        /// <value>
        /// The MaritalStatCode.
        /// </value>
        public Codes MaritalStatCode { get; set; }

        /// <summary>
        /// Gets or sets the MedicareNumber.
        /// </summary>
        /// <value>
        /// The MedicareNumber.
        /// </value>
        public string MedicareNumber { get; set; }

        /// <summary>
        /// Gets or sets the MedStaffNumber.
        /// </summary>
        /// <value>
        /// The MedStaffNumber.
        /// </value>
        public string MedStaffNumber { get; set; }

        /// <summary>
        /// Gets or sets the Membership.
        /// </summary>
        /// <value>
        /// The Membership.
        /// </value>
        public string Membership { get; set; }

        /// <summary>
        /// Gets or sets the PhysEid.
        /// </summary>
        /// <value>
        /// The PhysEid.
        /// </value>
        public int PhysEid { get; set; }

        /// <summary>
        /// Gets or sets the Physician Entity.
        /// </summary>
        /// <value>
        /// The PhysicianEntity.
        /// </value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity PhysEntity { get; set; }

        /// <summary>
        /// Gets or sets the PhysicianNumber.
        /// </summary>
        /// <value>
        /// The PhysicianNumber.
        /// </value>
        public string PhysicianNumber { get; set; }
        /// <summary>
        /// Gets or sets the PrimaryPolicyId.
        /// </summary>
        /// <value>
        /// The PrimaryPolicyId.
        /// </value>
        public Lookups PrimaryPolicyId { get; set; }

        /// <summary>
        /// Gets or sets the PrimaryPolicyIdEnh.
        /// </summary>
        /// <value>
        /// The PrimaryPolicyIdEnh.
        /// </value>
        public Lookups PrimaryPolicyIdEnh { get; set; }

        /// <summary>
        /// Gets or sets the PrimarySpecialty.
        /// </summary>
        /// <value>
        /// The PrimarySpecialty.
        /// </value>
        public Codes PrimarySpecialty { get; set; }
        /// <summary>
        /// Gets or sets the ReappointDate.
        /// </summary>
        /// <value>
        /// The ReappointDate.
        /// </value>
        [DataType(DataType.Date)]
        public string ReappointDate { get; set; }

        /// <summary>
        /// Gets or sets the StaffCatCode.
        /// </summary>
        /// <value>
        /// The StaffCatCode.
        /// </value>
        public Codes StaffCatCode { get; set; }

        /// <summary>
        /// Gets or sets the StaffStatusCode.
        /// </summary>
        /// <value>
        /// The StaffStatusCode.
        /// </value>
        public Codes StaffStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the StaffTypeCode.
        /// </summary>
        /// <value>
        /// The StaffTypeCode.
        /// </value>
        public Codes StaffTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the SubSpecialtyList.
        /// </summary>
        /// <value>
        /// The SubSpecialtyList.
        /// </value>
        public List<Codes> SubSpecialtyList { get; set; }

        /// <summary>
        /// Gets or sets the TeachingExp.
        /// </summary>
        /// <value>
        /// The TeachingExp.
        /// </value>
        public string TeachingExp { get; set; }
    }
}