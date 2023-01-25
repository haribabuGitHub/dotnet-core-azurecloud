// <copyright file="HistoryTrackingHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models;

    /// <summary>
    /// History tracking helper.
    /// </summary>
    public static class HistoryTrackingHelper
    {
        /// <summary>
        /// Deletion template.
        /// </summary>
        /// <param name="rowId">Row identifier.</param>
        /// <returns>Return template.</returns>
        public static XElement GetDeletionTemplate(int rowId)
        {
            StringBuilder template = new StringBuilder("<Message>");
            template.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            template.Append("<Call><Function></Function></Call><Document><PurgeHistory>");
            template.AppendFormat("<RecordId>{0}</RecordId>", rowId.ToString());
            template.Append("</PurgeHistory></Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Enable/ Disable history tracking template.
        /// </summary>
        /// <param name="status">Status.</param>
        /// <returns>Return template.</returns>
        public static XElement GetOrUpdateTrackStatusTemplate(bool status)
        {
            StringBuilder template = new StringBuilder("<Message>");
            template.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            template.AppendFormat("<Call><Function></Function></Call><Document><form><HistoryEnableFlag>{0}</HistoryEnableFlag></form>", status);
            template.Append("</Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Get catalogue template.
        /// </summary>
        /// <returns>Return template.</returns>
        public static XElement GetTableCatalogueTemplate()
        {
            StringBuilder template = new StringBuilder();
            template.Append("<Message><Authorization></Authorization><Call><Function>HistoryDesignerAdaptor.GetTables</Function></Call><Document><Form>");
            template.AppendFormat("<DataChanged>{0}</DataChanged>", "true");
            template.Append("</Form></Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Get columns template.
        /// </summary>
        /// <param name="rowId">Row identifier.</param>
        /// <returns>Return template.</returns>
        public static XElement GetPurgeTemplate()
        {
            StringBuilder template = new StringBuilder();
            template.Append("<Message><Authorization></Authorization><Call><Function>PurgeHistorySetUpAdaptor.GetPurgeEntries</Function></Call><Document><Form>");
            template.Append("</Form></Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Get columns template.
        /// </summary>
        /// <param name="rowId">Row identifier.</param>
        /// <returns>Return template.</returns>
        public static XElement GetColumnsTemplate(string rowId)
        {
            StringBuilder template = new StringBuilder();
            template.Append("<Message><Authorization></Authorization><Call><Function>HistoryDesignerAdaptor.GetColumns</Function></Call><Document><Form>");
            template.AppendFormat("<SelectedTableId>{0}</SelectedTableId>", rowId);
            template.AppendFormat("<DataChanged>{0}</DataChanged>", "true");
            template.Append("</Form></Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Gets the save template.
        /// </summary>
        /// <param name="treeView">Contains the table and columns.</param>
        /// <returns>The save template.</returns>
        public static XElement GetSaveTemplate(HistoryTrackingTreeModel treeView)
        {
            StringBuilder sbXml = new StringBuilder();
            bool bCreatedTableNode = false;

            sbXml.Append("<Message><Authorization></Authorization><Call><Function>HistoryDesignerAdaptor.Save</Function></Call><Document><Form>");
            sbXml.Append("<Tables>");

            foreach (var objTableNode in treeView.Client)
            {
                string tableTag = string.Empty;
                StringBuilder columnTags = new StringBuilder();
                bCreatedTableNode = false;

                FilterSelectedColumns(treeView, ref bCreatedTableNode, objTableNode, ref tableTag, columnTags);

                if (bCreatedTableNode)
                {
                    sbXml.Append(tableTag);
                    sbXml.Append(columnTags.ToString());
                    sbXml.Append("</Table>");
                }
            }

            sbXml.Append("</Tables>");
            sbXml.AppendFormat("<DataChanged>{0}</DataChanged>", "true");
            sbXml.Append("</Form>");
            sbXml.Append("</Document>");
            sbXml.Append("</Message>");

            return XElement.Parse(sbXml.ToString());
        }

        /// <summary>
        /// Gets the purge table listing.
        /// </summary>
        /// <returns>Returns the tables for purge.</returns>
        public static XElement GetPurgeTableListTemplate()
        {
            StringBuilder template = new StringBuilder();
            template.Append("<Message><Authorization></Authorization><Call><Function>PurgeHistorySetUpAdaptor.GetTableList</Function></Call><Document><Form>");
            template.Append("</Form></Document></Message>");
            return XElement.Parse(template.ToString());
        }

        /// <summary>
        /// Gets the message template for perge table.
        /// </summary>
        /// <param name="purgeTable">Purge table information.</param>
        /// <returns>The purge save template.</returns>
        public static XElement GetMsgTemplateForPurgeSave(PurgeTable purgeTable)
        {
            XElement oElement;

            StringBuilder template = new StringBuilder("<Message>");
            template.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>");
            template.Append("<Call><Function></Function></Call><Document><PurgeHistory>");
            template.AppendFormat("<RecordId>{0}</RecordId>", purgeTable.RecordId);
            template.AppendFormat("<TableId>{0}</TableId>", purgeTable.TableId);
            template.AppendFormat("<FromDate>{0}</FromDate>", purgeTable.FromDate);
            template.AppendFormat("<ToDate>{0}</ToDate>", purgeTable.ToDate);
            template.Append("</PurgeHistory></Document></Message>");
            oElement = XElement.Parse(template.ToString());

            return oElement;
        }

        /// <summary>
        /// Return an Xmldocument instance.
        /// </summary>
        /// <param name="data">XML string.</param>
        /// <returns>XmlDocument instance.</returns>
        public static XmlDocument ReturnXmlDocument(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            XmlDocument document = new XmlDocument();
            document.LoadXml(data);
            return document;
        }

        /// <summary>
        /// Filtering the columns selected/deselected.
        /// </summary>
        /// <param name="treeView">The tree and column hierarchy.</param>
        /// <param name="bCreatedTableNode">Flag indicating the tree is selected.</param>
        /// <param name="objTableNode">Table node.</param>
        /// <param name="tableTag">Table XML tag.</param>
        /// <param name="columnTags">Column XML tag.</param>
        private static void FilterSelectedColumns(HistoryTrackingTreeModel treeView, ref bool bCreatedTableNode, DataModelTable objTableNode, ref string tableTag, StringBuilder columnTags)
        {
            foreach (var objColNode in objTableNode.Children)
            {
                DataModelColumn col = treeView.selectedColumns.Find(x => x.Id == objColNode.Id);

                if (col != null && objColNode.Track_FLAG == "0")
                {
                    if (!bCreatedTableNode)
                    {
                        tableTag = $"<Table id = '{objTableNode.Id}'  Selected = '-1' > ";
                        bCreatedTableNode = true;
                    }

                    columnTags.AppendFormat("<Column id='{0}' Selected='{1}' />", objColNode.Id.Split('.')[0], "-1");
                }
                else if (col == null && objColNode.Track_FLAG == "-1")
                {
                    if (!bCreatedTableNode)
                    {
                        tableTag = $"<Table id = '{objTableNode.Id}' > ";
                        bCreatedTableNode = true;
                    }

                    columnTags.AppendFormat("<Column id='{0}' Selected='{1}' />", objColNode.Id.Split('.')[0], "0");
                }
            }
        }
    }
}
