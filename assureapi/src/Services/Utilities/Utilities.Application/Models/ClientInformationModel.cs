// <copyright file="ClientInformationModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// ClientInformationModel.
    /// </summary>
    /// <seealso cref="Utilities.Application.Models.ViewModel" />
    public class ClientInformationModel : ViewModel
    {
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RowId']")]
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the name of the client.
        /// </summary>
        /// <value>
        /// The name of the client.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ClientName']")]
        public string ClientName { get; set; }

        /// <summary>
        /// Gets or sets the taxid.
        /// </summary>
        /// <value>
        /// The taxid.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='taxid']")]
        public string TaxId { get; set; }

        /// <summary>
        /// Gets or sets the essp.
        /// </summary>
        /// <value>
        /// The essp.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Essp']")]
        public int Essp { get; set; }

        /// <summary>
        /// Gets or sets the hardware.
        /// </summary>
        /// <value>
        /// The hardware.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Hardware']")]
        public string Hardware { get; set; }

        /// <summary>
        /// Gets or sets the address1.
        /// </summary>
        /// <value>
        /// The address1.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Address1']")]
        public string Address1 { get; set; }

        /// <summary>
        /// Gets or sets the installation date.
        /// </summary>
        /// <value>
        /// The installation date.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='InstallationDate']")]
        public string InstallationDate { get; set; }

        /// <summary>
        /// Gets or sets the address2.
        /// </summary>
        /// <value>
        /// The address2.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Address2']")]
        public string Address2 { get; set; }

        /// <summary>
        /// Gets or sets the phone.
        /// </summary>
        /// <value>
        /// The phone.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Phone']")]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='City']")]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the fax.
        /// </summary>
        /// <value>
        /// The fax.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Fax']")]
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='State']")]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the distribution media.
        /// </summary>
        /// <value>
        /// The distribution media.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DistributionMedia']")]
        public Codes DistributionMedia { get; set; }

        /// <summary>
        /// Gets or sets the zip.
        /// </summary>
        /// <value>
        /// The zip.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Zip']")]
        public string Zip { get; set; }

        /// <summary>
        /// Gets or sets the client status.
        /// </summary>
        /// <value>
        /// The client status.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ClientStatus']")]
        public string ClientStatus { get; set; }

        /// <summary>
        /// Gets or sets the product.
        /// </summary>
        /// <value>
        /// The product.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Product']")]
        public string Product { get; set; }

        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Version']")]
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the printer.
        /// </summary>
        /// <value>
        /// The printer.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Printer']")]
        public string Printer { get; set; }

        /// <summary>
        /// Gets or sets the support.
        /// </summary>
        /// <value>
        /// The support.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Support']")]
        public string Support { get; set; }

        /// <summary>
        /// Gets or sets the primary contact.
        /// </summary>
        /// <value>
        /// The primary contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrimaryContact']")]
        public string PrimaryContact { get; set; }

        /// <summary>
        /// Gets or sets the primary title.
        /// </summary>
        /// <value>
        /// The primary title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='PrimaryTitle']")]
        public string PrimaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the secondary contact.
        /// </summary>
        /// <value>
        /// The secondary contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SecondaryContact']")]
        public string SecondaryContact { get; set; }

        /// <summary>
        /// Gets or sets the secondary title.
        /// </summary>
        /// <value>
        /// The secondary title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SecondaryTitle']")]
        public string SecondaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the data entry contact.
        /// </summary>
        /// <value>
        /// The data entry contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DataEntryContact']")]
        public string DataEntryContact { get; set; }

        /// <summary>
        /// Gets or sets the data entry title.
        /// </summary>
        /// <value>
        /// The data entry title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DataEntryTitle']")]
        public string DataEntryTitle { get; set; }

        /// <summary>
        /// Gets or sets the reporting contact.
        /// </summary>
        /// <value>
        /// The reporting contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ReportingContact']")]
        public string ReportingContact { get; set; }

        /// <summary>
        /// Gets or sets the reporting title.
        /// </summary>
        /// <value>
        /// The reporting title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ReportingTitle']")]
        public string ReportingTitle { get; set; }

        /// <summary>
        /// Gets or sets the dept MGR contact.
        /// </summary>
        /// <value>
        /// The dept MGR contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DeptMgrContact']")]
        public string DeptMgrContact { get; set; }

        /// <summary>
        /// Gets or sets the dept MGR title.
        /// </summary>
        /// <value>
        /// The dept MGR title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DeptMgrTitle']")]
        public string DeptMgrTitle { get; set; }

        /// <summary>
        /// Gets or sets the accounting contact.
        /// </summary>
        /// <value>
        /// The accounting contact.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AccountingContact']")]
        public string AccountingContact { get; set; }

        /// <summary>
        /// Gets or sets the accounting title.
        /// </summary>
        /// <value>
        /// The accounting title.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AccountingTitle']")]
        public string AccountingTitle { get; set; }

        /// <summary>
        /// Gets or sets the doing business as.
        /// </summary>
        /// <value>
        /// The doing business as.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='DoingBusinessAs']")]
        public string DoingBusinessAs { get; set; }

        /// <summary>
        /// Gets or sets the name of the legal.
        /// </summary>
        /// <value>
        /// The name of the legal.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='LegalName']")]
        public string LegalName { get; set; }

        /// <summary>
        /// Gets or sets MMSEAMedicareList.
        /// </summary>
        /// <value>
        /// MMSEAMedicareList.
        /// </value>
        public List<CmmseaModel> MMSEAMedicareList { get; set; }

        /// <summary>
        /// Gets or sets the LineOfBusinessOptionsList.
        /// </summary>
        /// <value>
        /// The LineOfBusinessOptionsList.
        /// </value>
        public List<IDictionary<string, object>> LineOfBusinessOptionsList { get; set; }

        /// <summary>
        /// Gets or sets the SecondLobOptionsList.
        /// </summary>
        /// <value>
        /// The SecondLobOptionsList.
        /// </value>
        public List<IDictionary<string, object>> SecondLobOptionsList { get; set; }
    }
}
