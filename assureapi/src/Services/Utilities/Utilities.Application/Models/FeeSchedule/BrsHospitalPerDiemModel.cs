using System.Collections.Generic;
using System.Xml.Serialization;
using Utilities.Application.Models.Common;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "displaycolumn")]
    public class BrsHospitalPerDiemModel : ViewModel
    {

        public BrsHospitalPerDiemModel()
        {
            FeeScheduleList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the UserTableName identifier.
        /// </summary>
        /// <value>
        /// The UserTableName identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/control[@name ='UserTableName']")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets the TableId identifier.
        /// </summary>
        /// <value>
        /// The TableId identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/control[@name ='TableId']")]
        public string TableId { get; set; }

        /// <summary>
        /// Gets or sets the CalcTypeCode identifier.
        /// </summary>
        /// <value>
        /// The CalcTypeCode identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/control[@name ='CalcTypeCode']")]
        public string CalcTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the AcpSurgicalStay identifier.
        /// </summary>
        /// <value>
        /// The AcpSurgicalStay identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ACPSurgicalStay']")]
        public string ACPSurgicalStay { get; set; }

        /// <summary>
        /// Gets or sets the TcSurgicalStay identifier.
        /// </summary>
        /// <value>
        /// The TcSurgicalStay identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TCSurgicalStay']")]
        public string TCSurgicalStay { get; set; }

        /// <summary>
        /// Gets or sets the AcpNonSurgicalStay identifier.
        /// </summary>
        /// <value>
        /// The AcpNonSurgicalStay identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ACPNonSurgicalStay']")]
        public string ACPNonSurgicalStay { get; set; }

        /// <summary>
        /// Gets or sets the TcNonSurgicalStay identifier.
        /// </summary>
        /// <value>
        /// The TcNonSurgicalStay identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TCNonSurgicalStay']")]
        public string TCNonSurgicalStay { get; set; }

        /// <summary>
        /// Gets or sets the StopLossAmt identifier.
        /// </summary>
        /// <value>
        /// The StopLossAmt identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StopLossAmt']")]
        public string StopLossAmt { get; set; }

        /// <summary>
        /// Gets or sets the StopLossPer identifier.
        /// </summary>
        /// <value>
        /// The StopLossPer identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StopLossPer']")]
        public string StopLossPer { get; set; }

        /// <summary>
        /// Gets or sets the Rehab identifier.
        /// </summary>
        /// <value>
        /// The Rehab identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Rehab']")]
        public string Rehab { get; set; }


        /// <summary>
        /// Gets or sets the HospCarePer identifier.
        /// </summary>
        /// <value>
        /// The HospCarePer identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='HospCarePer']")]
        public string HospCarePer { get; set; }

        /// <summary>
        /// Gets or sets the SchedSurgPer identifier.
        /// </summary>
        /// <value>
        /// The SchedSurgPer identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SchedSurgPer']")]
        public string SchedSurgPer { get; set; }


        /// <summary>
        /// Gets or sets the BillFeeSch identifier.
        /// </summary>
        /// <value>
        /// The BillFeeSch identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BillFeeSch']")]
        public string BillFeeSch { get; set; }

        /// <summary>
        /// Gets or sets the NotInFeeSch identifier.
        /// </summary>
        /// <value>
        /// The NotInFeeSch identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='NotInFeeSch']")]
        public string NotInFeeSch { get; set; }


        /// <summary>
        /// Gets or sets the FeeSche identifier.
        /// </summary>
        /// <value>
        /// The FeeSche identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeSche']/@value")]
        public string FeeSche { get; set; }

        /// <summary>
        /// Gets or sets the BilledlessFeeSch identifier.
        /// </summary>
        /// <value>
        /// The BilledlessFeeSch identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='BilledlessFeeSch']")]
        public string BilledlessFeeSch { get; set; }

        /// <summary>
        /// Gets or sets the UploadIdCounty identifier.
        /// </summary>
        /// <value>
        /// The UploadIdCounty identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UploadIdCounty']")]
        public string UploadIdCounty { get; set; }

        /// <summary>
        /// Gets or sets the UploadIdCpt identifier.
        /// </summary>
        /// <value>
        /// The UploadIdCpt identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UploadIdCpt']")]
        public string UploadIdCpt { get; set; }

        /// <summary>
        /// Gets or sets the FileNameCpt identifier.
        /// </summary>
        /// <value>
        /// The FileNameCpt identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FileNameCpt']")]
        public string FileNameCpt { get; set; }

        /// <summary>
        /// Gets or sets the FileNameCounty identifier.
        /// </summary>
        /// <value>
        /// The FileNameCounty identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FileNameCounty']")]
        public string FileNameCounty { get; set; }

        public List<ComboItems> FeeScheduleList { get; set; }
    }
}
