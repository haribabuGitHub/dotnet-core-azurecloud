// <copyright file="MaintenanceModeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.MaintenanceMode;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// MaintenanceModeHelper.
    /// </summary>
    public static class MaintenanceModeHelper
    {
        /// <summary>
        /// Get Maintenance Mode.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="maintenanceModeAdaptor">The maintenanceModeAdaptor.</param>
        /// <returns>Maintenance Mode.</returns>
        internal static MaintenanceMode GetMaintenanceMode(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IMaintenanceModeAdaptor maintenanceModeAdaptor)
        {
            MaintenanceMode maintenanceModeResponse = new MaintenanceMode();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();

            XmlDocument xmlTemplate = InputDocForMaintenanceMode();
            maintenanceModeAdaptor.GetMaintenanceStatus(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                maintenanceModeResponse = xmlDocumentOut.OuterXml.DeserializeXML<MaintenanceMode>();

                if (maintenanceModeResponse.AuthUsers[0].IDS.Count > 0)
                {
                    foreach (var details in maintenanceModeResponse.AuthUsers[0].IDS)
                    {
                        UserGroup userdetails = new UserGroup
                        {
                            Name = details.Name,
                        };
                        if (details.Text.Split('!')[0] == "0")
                        {
                            userdetails.Id = Conversion.ConvertStrToInteger(details.Text[^1..]);
                            userdetails.Type = "Group";
                        }
                        else
                        {
                            userdetails.Id = Conversion.ConvertStrToInteger(details.Text.Split('!')[0]);
                            userdetails.Type = "User";
                        }

                        maintenanceModeResponse.AuthUsersList.Add(userdetails);
                    }
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return maintenanceModeResponse;
        }

        /// <summary>
        /// SaveMaintenanceStatus.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="maintenanceModeAdaptor">The maintenanceModeAdaptor.</param>
        /// <param name="maintenanceModeSave">The maintenanceModeSave.</param>
        /// <returns>Save Maintenance Mode.</returns>
        internal static bool SaveMaintenanceStatus(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IMaintenanceModeAdaptor maintenanceModeAdaptor, MaintenanceModeSave maintenanceModeSave)
        {
            XmlDocument p_objXmlOut = new XmlDocument();
            bool output;
            XmlDocument xmlTemplate = InputDocForMaintenanceModeSave(maintenanceModeSave);

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);

            output = maintenanceModeAdaptor.SaveMaintenanceStatus(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return output;
        }

        /// <summary>
        /// InputDocForMaintenanceMode.
        /// </summary>
        /// <returns>InputDoc For Maintenance Mode.</returns>
        internal static XmlDocument InputDocForMaintenanceMode()
        {
            XElement templateObject = XElement.Parse(@"
             <MaintenanceMode>         
             </MaintenanceMode>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForMaintenanceModeSave.
        /// </summary>
        /// <param name="maintenanceModeSave">maintenanceModeSave.</param>
        /// <returns>Input xml.</returns>
        internal static XmlDocument InputDocForMaintenanceModeSave(MaintenanceModeSave maintenanceModeSave)
        {
            XmlDocument objXmlDoc;
            XmlNode objXmlNode;
            XmlElement objXmlRootElem = null;
            XmlElement objXmlElem;

            objXmlDoc = InputDocForMaintenanceMode();
            objXmlNode = objXmlDoc.SelectSingleNode("//MaintenanceMode");

            if (objXmlNode != null)
            {
                objXmlRootElem = objXmlDoc.CreateElement("AuthUsers");

                if (maintenanceModeSave.AuthUsersList.Count > 0)
                {
                    foreach (var details in maintenanceModeSave.AuthUsersList)
                    {
                        if (details.Type.ToLower() == "user")
                        {
                            objXmlElem = objXmlDoc.CreateElement("IDS");
                            objXmlElem.InnerText = details.Id + "!~" + 0;
                            objXmlRootElem.AppendChild(objXmlElem as XmlNode);
                        }
                        else
                        {
                            objXmlElem = objXmlDoc.CreateElement("IDS");
                            objXmlElem.InnerText = 0 + "!~" + details.Id;
                            objXmlRootElem.AppendChild(objXmlElem as XmlNode);
                        }
                    }
                }
            }

            if (objXmlNode != null)
            {
                objXmlNode.AppendChild(objXmlRootElem as XmlNode);

                objXmlRootElem = objXmlDoc.CreateElement("MaintenanceModeSetting");
                GetMaintenanceSettings(maintenanceModeSave.MaintenanceModeSetting, ref objXmlRootElem);

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);

                objXmlRootElem = objXmlDoc.CreateElement("TaskManagerSetting");
                GetMaintenanceSettings(maintenanceModeSave.TaskManagerSetting, ref objXmlRootElem);

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);

                objXmlRootElem = objXmlDoc.CreateElement("UnAuthMsg");
                objXmlRootElem.InnerText = maintenanceModeSave.UnAuthMsg;

                objXmlNode.AppendChild(objXmlRootElem as XmlNode);
            }

            return objXmlDoc;
        }

        /// <summary>
        /// GetMaintenanceSettings.
        /// </summary>
        /// <param name="maintenanceModeSave">maintenanceModeSave.</param>
        /// <param name="objXmlRootElem">objXmlRootElem.</param>
        private static void GetMaintenanceSettings(bool maintenanceModeSave, ref XmlElement objXmlRootElem)
        {
            objXmlRootElem.InnerText = maintenanceModeSave ? "-1" : "0";
        }
    }
}
