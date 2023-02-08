// <copyright file="HistoryTrackingController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// The Hisotry Tracking Setup Controller.
    /// </summary>
    [Authorize]
    [Route("[controller]")]
    [ApiController]

    public class HistoryTrackingController : NonFdmBaseController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HistoryTrackingController"/> class.
        /// </summary>
        /// <param name="sharedServices">Shared services instance.</param>
        /// <param name="commonService">Common services instance.</param>
        public HistoryTrackingController(ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
        }

        /// <summary>
        /// Enable history tracking.
        /// </summary>
        /// <param name="meeting">Input object.</param>
        /// <returns>Enable status.</returns>
        [Route("enable", Name = "historytracking_enable")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult EnableHistoryTracking()
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetOrUpdateTrackStatusTemplate(true);
            return this.Ok(this.CallCWS("HistorySetUpAdaptor.UpdateHistoryFlags", xmlTemplate, out _, true, true, historyTracking, "historytracking"));
        }

        /// <summary>
        /// Disable history tracking.
        /// </summary>
        /// <returns>Meeting object.</returns>
        [Route("disable", Name = "historytracking_disable")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult DisableHistoryTracking()
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetOrUpdateTrackStatusTemplate(false);
            return this.Ok(this.CallCWS("HistorySetUpAdaptor.UpdateHistoryFlags", xmlTemplate, out _, true, true, historyTracking, "historytracking"));
        }

        /// <summary>
        /// Get status of history tracking.
        /// </summary>
        /// <returns>Status.</returns>
        [Route("status", Name = "historytracking_getstatus")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult StatusHistoryTracking()
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetOrUpdateTrackStatusTemplate(false);
            this.CallCWS("HistorySetUpAdaptor.GetHistoryFlag", xmlTemplate, out string data, false, false, historyTracking, "historytracking");
            XmlDocument xmlDocument = HistoryTrackingHelper.ReturnXmlDocument(data);
            HistoryTrackingStatus historyTrackingStatus = new HistoryTrackingStatus();
            historyTrackingStatus.HistoryEnableFlag = Conversion.ConvertStrToBool(xmlDocument.SelectSingleNode("//HistoryEnableFlag")?.InnerText);
            historyTrackingStatus.Options = this.CreateAccessLinks("historytracking");
            return this.Ok(historyTrackingStatus);
        }

        /// <summary>
        /// Purge history tracking tables.
        /// </summary>
        /// <param name="rowid">Table identifier.</param>
        /// <returns>Meeting object.</returns>
        [Route("purge/tables/{rowid:int}", Name = "historytracking_purge")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult PurgeHistoryTracking(int rowid)
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetDeletionTemplate(rowid);
            bool result = this.CallCWS("PurgeHistorySetUpAdaptor.Delete", xmlTemplate, out _, false, false, historyTracking, "historytracking");
            return this.Ok(result);
        }

        /// <summary>
        /// Purge history tracking tables.
        /// </summary>
        /// <param name="rowid">Table identifier.</param>
        /// <returns>Meeting object.</returns>
        [Route("purge/tables", Name = "historytracking_purgetables")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult PurgeTables()
        {
            XElement xmlTemplate;
            HistoryTrackingPurgeModel htPurgeTables = new HistoryTrackingPurgeModel();
            xmlTemplate = HistoryTrackingHelper.GetPurgeTemplate();
            this.CallCWS("PurgeHistorySetUpAdaptor.GetPurgeEntries", xmlTemplate, out string data, false, false, htPurgeTables, "historytracking");
            XmlDocument xmlDocument = HistoryTrackingHelper.ReturnXmlDocument(data);
            PurgeTables obj = xmlDocument.SelectSingleNode("//PurgeHistoryGrid")?.OuterXml?.DeserializeXML<PurgeTables>();
            htPurgeTables.Embedded = obj;
            PurgeTableList tableNames = xmlDocument?.SelectSingleNode("//PurgeTableList")?.OuterXml?.DeserializeXML<PurgeTableList>();
            tableNames?.Table?.ForEach(a => htPurgeTables.TableNames.Add(new ComboItems { Label = a.Name, Value = a.Id.ToString() }));
            return this.Ok(htPurgeTables);
        }

        /// <summary>
        /// Purge history tracking tables.
        /// </summary>
        /// <param name="rowid">Table identifier.</param>
        /// <returns>Meeting object.</returns>
        [Route("purge/tables/list", Name = "historytracking_purgetablelist")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult PurgeTableList()
        {
            XElement xmlTemplate;
            HistoryTrackingPurgeModel htPurgeTables = new HistoryTrackingPurgeModel();
            xmlTemplate = HistoryTrackingHelper.GetPurgeTableListTemplate();
            this.CallCWS("PurgeHistorySetUpAdaptor.GetTableList", xmlTemplate, out string data, false, false, htPurgeTables, "historytracking");
            XmlDocument xmlDocument = HistoryTrackingHelper.ReturnXmlDocument(data);
            PurgeTableList tables = xmlDocument?.SelectSingleNode("//PurgeTableList")?.OuterXml?.DeserializeXML<PurgeTableList>();
            List<ComboItems> comboItems = new List<ComboItems>();
            tables?.Table?.ForEach(a => comboItems.Add(new ComboItems { Label = a.Name, Value = a.Id.ToString() }));
            htPurgeTables.TableNames = comboItems;
            return this.Ok(htPurgeTables);
        }

        /// <summary>
        /// History tracking tables.
        /// </summary>
        /// <returns>Result status.</returns>
        [Route("tablecatalogue", Name = "historytracking_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult TablesCatalolgue()
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetTableCatalogueTemplate();
            this.CallCWS("HistoryDesignerAdaptor.GetTables", xmlTemplate, out string data, false, false, historyTracking, "historytracking");
            HistoryTrackingTreeModel obj = HistoryTrackingHelper.ReturnXmlDocument(data).SelectSingleNode("//Root")?.OuterXml?.DeserializeXML<HistoryTrackingTreeModel>() ?? new HistoryTrackingTreeModel();
            this.GetTableColumns(obj);
            obj.Options = this.CreateAccessLinks("historytracking");
            return this.Ok(obj);
        }

        /// <summary>
        /// History tracking save.
        /// </summary>
        /// <param name="treeView">Tree model.</param>
        /// <returns>Returns the save status.</returns>
        [Route("save", Name = "historytracking_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult SaveHistoryTracking(HistoryTrackingTreeModel treeView)
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetSaveTemplate(treeView);
            return this.Ok(this.CallCWS("HistoryDesignerAdaptor.Save", xmlTemplate, out _, false, false, historyTracking, "historytracking"));
        }

        /// <summary>
        /// Save purge configuration.
        /// </summary>
        /// <param name="table">Table to be purged.</param>
        /// <returns>Returns status.</returns>
        [Route("purge/tables", Name = "historytracking_purgesave")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult SaveHistoryTrackingPurgeTable(PurgeTable table)
        {
            this.SaveUpdate(table);
            return new OkResult();
        }

        /// <summary>
        /// Save purge configuration.
        /// </summary>
        /// <param name="table">Table to be purged.</param>
        /// <returns>Returns status.</returns>
        [Route("purge/tables/{recordId}", Name = "historytracking_purgeupdate")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "historytracking", tableName: "")]
        public IActionResult UpdateHistoryTrackingPurgeTable([FromBody]PurgeTable table)
        {
            this.SaveUpdate(table);
            return new OkResult();
        }

        /// <summary>
        /// Gets the table columns.
        /// </summary>
        /// <param name="obj">Appends the table columns.</param>
        private void GetTableColumns(HistoryTrackingTreeModel obj)
        {
            foreach (var table in obj.Client)
            {
                XElement xmlTemplate;
                HistoryTrackingModel historyTracking = new HistoryTrackingModel();
                xmlTemplate = HistoryTrackingHelper.GetColumnsTemplate(table.Id);
                this.CallCWS("HistoryDesignerAdaptor.GetColumns", xmlTemplate, out string data, false, false, historyTracking, "historytracking");
                table.Children = HistoryTrackingHelper.ReturnXmlDocument(data).SelectSingleNode("//Root")?.OuterXml?.DeserializeXML<DataModelColumnRoot>().Children;
                table.Children.ForEach(column => { column.Id = $"{column.Id}.{table.Id}"; });
            }
        }

        /// <summary>
        /// Save and update purge data.
        /// </summary>
        /// <param name="table">Purge table.</param>
        private void SaveUpdate(PurgeTable table)
        {
            XElement xmlTemplate;
            HistoryTrackingModel historyTracking = new HistoryTrackingModel();
            xmlTemplate = HistoryTrackingHelper.GetMsgTemplateForPurgeSave(table);
            _ = this.CallCWS("PurgeHistorySetUpAdaptor.Save", xmlTemplate, out _, false, false, historyTracking, "historytracking");
        }
    }
}