// <copyright file="OccurenceParameter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class OccurenceParameter : ViewModel
    {
        public OccurenceParameter()
        {
            this.FallEventCategList = new List<Codes>();
            this.EquipmentList = new List<Codes>();
            this.MedicationList = new List<Codes>();
            this.SentinelList = new List<Codes>();
        }
        /// <summary>
        /// Gets or sets the FacilityName.
        /// </summary>
        /// <value>
        ///   The Facility Name.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='FacilityName']")]
        public string FacilityName { get; set; }

        /// <summary>
        /// Gets or sets the FacilityAddress.
        /// </summary>
        /// <value>
        ///   The Facility Address.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='FacilityAddress']")]
        public string FacilityAddress { get; set; }


        /// <summary>
        /// Gets or sets the Address2.
        /// </summary>
        /// <value>
        ///   The Address2.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='Address2']")]
        public string Address2 { get; set; }

        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        /// <value>
        ///   The City.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='City']")]
        public string City { get; set; }
        /// <summary>
        /// Gets or sets the StateZip.
        /// </summary>
        /// <value>
        ///   The State Zip.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='StateZip']")]
        public string StateZip { get; set; }
        /// <summary>
        /// Gets or sets the HCFANumber.
        /// </summary>
        /// <value>
        ///   The HCFANumber.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='HCFANumber']")]
        public string HCFANumber { get; set; }
        /// <summary>
        /// Gets or sets the ContactPerson.
        /// </summary>
        /// <value>
        ///   The ContactPerson.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='ContactPerson']")]
        public string ContactPerson { get; set; }
        /// <summary>
        /// Gets or sets the FacilityPhone .
        /// </summary>
        /// <value>
        ///   The Facility Phone.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name='FacilityPhone']")]
        public string FacilityPhone { get; set; }
        /// <summary>
        /// Gets or sets the EventCateg .
        /// </summary>
        /// <value>
        ///   The Event Categ.
        /// </value>
        public List<Codes> FallEventCategList { get; set; }
        /// <summary>
        /// Gets or sets the EventCateg .
        /// </summary>
        /// <value>
        ///   The Event Categ.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FallEventCategId']")]
        [JsonIgnore]
        public string FallEventCategIds { get; set; }
        /// <summary>
        /// Gets or sets the MediCateg .
        /// </summary>
        /// <value>
        ///   The Medication Event Categ.
        /// </value>
        public List<Codes> MedicationList { get; set; }
        /// <summary>
        /// Gets or sets the MediCateg .
        /// </summary>
        /// <value>
        ///   The Medication Event Categ.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='MedicationId']")]
        [JsonIgnore]
        public string MedicationIds { get; set; }
        /// <summary>
        /// Gets or sets the SentinelCateg .
        /// </summary>
        /// <value>
        ///   The Sentinel Event Categ.
        /// </value>
        public List<Codes> SentinelList { get; set; }
        /// <summary>
        /// Gets or sets the SentinelCateg .
        /// </summary>
        /// <value>
        ///   The Sentinel Event Categ.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SentinelId']")]
        [JsonIgnore]
        public string SentinelIds { get; set; }
        /// <summary>
        /// Gets or sets the EquipmentCateg .
        /// </summary>
        /// <value>
        ///   The Equipment Event Categ.
        /// </value>
        public List<Codes> EquipmentList { get; set; }
        /// <summary>
        /// Gets or sets the EquipmentCateg .
        /// </summary>
        /// <value>
        ///   The Equipment Event Categ.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='EquipmentId']")]
        [JsonIgnore]
        public string EquipmentIds { get; set; }

    }
}
