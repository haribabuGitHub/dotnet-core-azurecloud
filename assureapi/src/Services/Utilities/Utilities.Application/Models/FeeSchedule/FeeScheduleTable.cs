using Claims.Models;
using System.Collections.Generic;
using System.Xml.Serialization;
using Utilities.Application.Models.Common;
using Utilities.Application.Models.TaskManager;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "BRSFeeTableList")]
    public class FeeScheduleTable :ViewModel
    {

        public FeeScheduleTable()
        {
            DbTypeList = new List<ComboItems>();
            FeeScheduleList = new List<ComboItems>();
            UcrPercList = new List<ComboItems>();
            EobCodeList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RowId']")]
        public string RowId { get; set; }

        /// <summary>
        /// Gets or sets the UserTableName identifier.
        /// </summary>
        /// <value>
        /// The UserTableName identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UserTableName']")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets the FileName identifier.
        /// </summary>
        /// <value>
        /// The FileName identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FileName']")]
        public string FileName { get; set; }

        public string CalcType { get; set; }

        /// <summary>
        /// Gets or sets the StartDt identifier.
        /// </summary>
        /// <value>
        /// The StartDt identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StartDt']")]
        public string StartDt { get; set; }

        /// <summary>
        /// Gets or sets the EndDt identifier.
        /// </summary>
        /// <value>
        /// The EndDt identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EndDt']")]
        public string EndDt { get; set; }

        /// <summary>
        /// Gets or sets the AutoFill Dpteid.
        /// </summary>
        /// <value>
        /// The AutoFill Dpteid.
        /// </value>
        // [Mapping(rmARef = "/Instance/Document/form/SystemSettings/group/displaycolumn/systemcontrol[@name ='State']")]
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='State']")]
        public string State { get; set; }

        public Codes StateCode { get; set; }

        /// <summary>
        /// Gets or sets the Priority identifier.
        /// </summary>
        /// <value>
        /// The Priority identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Priority']")]
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the DefPerc identifier.
        /// </summary>
        /// <value>
        /// The DefPerc identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefPerc']")]
        public string DefPerc { get; set; }


        /// <summary>
        /// Gets or sets the EobFormName identifier.
        /// </summary>
        /// <value>
        /// The EobFormName identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EobFormName']")]
        public string EobFormName { get; set; }


        /// <summary>
        /// Gets or sets the CalculationType identifier.
        /// </summary>
        /// <value>
        /// The CalculationType identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CalculationType']")]
        public string CalculationType { get; set; }

        /// <summary>
        /// Gets or sets the CalculationType identifier.
        /// </summary>
        /// <value>
        /// The CalculationType identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='iCalculationType']")]
        public string ICalculationType { get; set; }

        /// <summary>
        /// Gets or sets the TableId identifier.
        /// </summary>
        /// <value>
        /// The TableId identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TableId']")]
        public string TableId { get; set; }

        /// <summary>
        /// Gets or sets the DefPercMin identifier.
        /// </summary>
        /// <value>
        /// The DefPercMin identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefPercMin']")]
        public string DefPercMin { get; set; }

        /// <summary>
        /// Gets or sets the DefPercMax identifier.
        /// </summary>
        /// <value>
        /// The DefPercMax identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DefPercMax']")]
        public string DefPercMax { get; set; }

        /// <summary>
        /// Gets or sets the TableType identifier.
        /// </summary>
        /// <value>
        /// The TableType identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TableType']")]
        public string TableType { get; set; }
		public string CalcTypeCode { get; set; }
		public string OdbcName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DbType']/@value")]
        public string DbType { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeSchedule']/@value")]
        public string FeeSchedule { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UCRPerc']")]
        public string UcrPerc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EobCode']")]
        public string EobCode { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public bool IsExtendedTable { get; set; }

        public bool IsActionEnable { get; set; }

        public string ActionTitle { get; set; }
        public string ExtendedTitle { get; set; }

        public string UploadStatus { get; set; }

        public EntityStatus Entity { get; set; }

        public string JobId { get; set; }

        public JobStatusOption Status { get; set; }

        public List<ComboItems> DbTypeList { get; set; }
        public List<ComboItems> FeeScheduleList { get; set; }
        public List<ComboItems> UcrPercList { get; set; }
        public List<ComboItems> EobCodeList { get; set; }

    }
}
