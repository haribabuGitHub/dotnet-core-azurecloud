// <copyright company="CSC" file="MMSEA.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Xml.Serialization;

    /// <summary>
    /// MMSEA Model Class for Incoming Request.
    /// </summary>
    public class MMSEA
    {
        /// <summary>
        /// Gets or sets the test export.
        /// </summary>
        [XmlIgnore]
        private int testexport;

        /// <summary>
        /// Gets or sets the import file name.
        /// </summary>
        [XmlIgnore]
        private string importfilename = string.Empty;

        /// <summary>
        /// Gets or sets the primary claimant.
        /// </summary>
        [XmlIgnore]
        private int primaryclaimant;

        /// <summary>
        /// Gets or sets the threshold.
        /// </summary>
        [XmlIgnore]
        private int tpocs;

        /// <summary>
        /// Gets or sets the tin import file.
        /// </summary>
        [XmlIgnore]
        private string tinimportfile = string.Empty;

        /// <summary>
        /// Gets or sets the claim type.
        /// </summary>
        [XmlIgnore]
        private string claimtype = string.Empty;

        /// <summary>
        /// Gets or sets the other user id.
        /// </summary>
        [XmlIgnore]
        private string otheruserid = string.Empty;

        /// <summary>
        /// Gets or sets the other user.
        /// </summary>
        [XmlIgnore]
        private string otheruser = string.Empty;

        /// <summary>
        /// Gets or sets the other group id.
        /// </summary>
        [XmlIgnore]
        private string othergroupid = string.Empty;

        /// <summary>
        /// Gets or sets the other group name.
        /// </summary>
        [XmlIgnore]
        private string othergroupname = string.Empty;

        /// <summary>
        /// Gets or sets the Option Set ID.
        /// </summary>
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the Option set Name.
        /// </summary>
        [XmlIgnore]
        public string OptionsetName { get; set; }

        /// <summary>
        /// Gets or sets the RRE ID.
        /// </summary>
        public string RRE_ID { get; set; }

        /// <summary>
        /// Gets or sets Type of File.
        /// </summary>
        public string TYPE_OF_FILE { get; set; }

        /// <summary>
        /// Gets or sets the File format.
        /// </summary>
        public string FILE_FORMAT { get; set; }

        /// <summary>
        /// Gets or sets the Test Export.
        /// </summary>
        public int TEST_EXPORT
        {
            get
            {
                if (this.TYPE_OF_FILE == "Import")
                {
                    return this.testexport;
                }

                return this.testexport;
            }

            set
            {
                this.testexport = value;
            }
        }

        /// <summary>
        /// Gets or sets the Import File Name.
        /// </summary>
        public string IMPORTFILE_NAME
        {
            get
            {
                if (this.TYPE_OF_FILE == "Export")
                {
                    return this.importfilename = string.Empty;
                }

                return this.importfilename;
            }

            set
            {
                this.importfilename = value;
            }
        }

        /// <summary>
        /// Gets or sets the Import File Name.
        /// </summary>
        [XmlIgnore]
        public string IMPORTFILE_Data { get; set; }

        /// <summary>
        /// Gets or sets the Primary Claimant for the Export.
        /// </summary>
        public int PRIMARY_CLAIMANT
        {
            get
            {
                if (this.TYPE_OF_FILE == "Import")
                {
                    return this.primaryclaimant;
                }

                return this.primaryclaimant;
            }

            set
            {
                this.primaryclaimant = value;
            }
        }

        /// <summary>
        /// Gets or sets the TPOCs Threshold.
        /// </summary>
        public int TPOCS_THRESHOLD
        {
            get
            {
                if (this.TYPE_OF_FILE == "Import")
                {
                    return this.tpocs;
                }

                return this.tpocs;
            }

            set
            {
                this.tpocs = value;
            }
        }

        /// <summary>
        /// Gets or sets the TIN Import File Name.
        /// </summary>
        public string TIN_IMPORTFILE_NAME
        {
            get
            {
                if (this.TYPE_OF_FILE == "Export")
                {
                    return this.tinimportfile = string.Empty;
                }

                return this.tinimportfile;
            }

            set
            {
                this.tinimportfile = value;
            }
        }

        /// <summary>
        /// Gets or sets the TIN Import File Name.
        /// </summary>
        [XmlIgnore]
        public string TIN_IMPORTFILE_Data { get; set; }

        /// <summary>
        /// Gets or sets the dairy notification sent for the Export.
        /// </summary>
        public int DIARY_NOTIFICATION_SEND { get; set; }

        /// <summary>
        /// Gets or sets the dairy notification CURR_ADJ for the Export.
        /// </summary>
        public int DIARY_NOTIFICATION_CURR_ADJ { get; set; }

        /// <summary>
        /// Gets or sets the dairy other user id for the Export.
        /// </summary>
        public string DIARY_SEND_OTH_USER_ID
        {
            get
            {
                return this.otheruserid;
            }

            set
            {
                this.otheruserid = value;
            }
        }

        /// <summary>
        /// Gets or sets the dairy other group id for the Export.
        /// </summary>
        public string DIARY_SEND_OTH_GROUP_ID
        {
            get
            {
                return this.othergroupid;
            }

            set
            {
                this.othergroupid = value;
            }
        }

        /// <summary>
        /// Gets or sets the dairy other user name for the Export.
        /// </summary>
        public string DIARY_SEND_OTH_USER_NAME
        {
            get
            {
                return this.otheruser;
            }

            set
            {
                this.otheruser = value;
            }
        }

        /// <summary>
        /// Gets or sets the dairy other group name for the Export.
        /// </summary>
        public string DIARY_SEND_OTH_GROUP_NAME
        {
            get
            {
                return this.othergroupname;
            }

            set
            {
                this.othergroupname = value;
            }
        }

        /// <summary>
        /// Gets or sets the Claim Types.
        /// </summary>
        public string ClaimType
        {
            get
            {
                if (this.TYPE_OF_FILE == "Import")
                {
                    return this.claimtype = string.Empty;
                }

                return this.claimtype;
            }

            set
            {
                this.claimtype = value;
            }
        }

        /// <summary>
        /// Gets or sets the Claim Types.
        /// </summary>
        [XmlIgnore]
        public List<LOBModel> ClaimTypes { get; set; }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        [XmlIgnore]
        public List<LOBModel> Users { get; set; }
    }
}