// <copyright file="SupplementalsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// SupplementalsHelper.
    /// </summary>
    public static class SupplementalsHelper
    {
        /// <summary>
        /// FillAdminTablesCombo.
        /// </summary>
        /// <param name="xmlNode">xmlNode.</param>
        /// <returns>adminTables.</returns>
        internal static List<ListItem> FillAdminTablesCombo(XmlNode xmlNode)
        {
            ListItem listItem = new ListItem();
            List<ListItem> adminTables = new List<ListItem>();
            adminTables.Add(new ListItem() { Text = string.Empty, Value = string.Empty, Label = "Please Select" });
            string tableValue = string.Empty;
            string tableText = string.Empty;
            string tableLabel = string.Empty;
            if (xmlNode != null && xmlNode.InnerXml != "0")
            {
                foreach (XmlElement objElement in xmlNode)
                {
                    tableText = objElement.InnerText.Split('~')[1];
                    tableLabel = objElement.InnerText.Split('~')[1];
                    tableValue = objElement.GetAttribute("value") + "~" + objElement.InnerText.Split('~')[0];
                    listItem = new ListItem()
                    {
                        Text = tableText,
                        Value = tableValue,
                        Label = tableLabel,
                    };
                    adminTables.Add(listItem);
                }
            }

            return adminTables;
        }

        /// <summary>
        /// Match regular expression not containing HTML tags.
        /// </summary>
        /// <param name="p_sObjectName">The filename.</param>
        /// <returns>Bool.</returns>
        internal static bool MatchHTMLTagPattern(string p_sObjectName)
        {
            Regex objectExpr = new Regex("^([A-Za-z0-9_]*)$");
            bool bCorrectFormat = objectExpr.IsMatch(p_sObjectName);
            return bCorrectFormat;
        }


    /// <summary>
    /// FillCodeFileCombo.
    /// </summary>
    /// <param name="xmlNode">xmlNode.</param>
    /// <returns>List.</returns>
    internal static List<ListItem> FillCodeFileCombo(XmlNode xmlNode)
        {
            ListItem objListItem = null;
            List<ListItem> codeFileList = new List<ListItem>();
            codeFileList.Add(new ListItem() { Text = string.Empty, Value = string.Empty, Label = "Please Select" });

            if (xmlNode.InnerXml != "0")
            {
                foreach (XmlElement objElement in xmlNode)
                {
                    objListItem = new ListItem() { Text = objElement.InnerText, Label = objElement.InnerText, Value = objElement.GetAttribute("value") };
                    codeFileList.Add(objListItem);
                }
            }

            return codeFileList;
        }

        internal static List<CodeType> FillGridData(XmlNode xmlNode)
        {
            CodeType objListItem = null;
            List<CodeType> codeFileList = new List<CodeType>();
            if (xmlNode.InnerXml != "0")
            {
                foreach (XmlElement objElement in xmlNode)
                {
                    objListItem = new CodeType() { ShortCode = string.Empty, Desc = objElement.InnerText, Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")) };
                    codeFileList.Add(objListItem);
                }
            }

            return codeFileList;
        }

        /// <summary>
        /// Gets the supplement List.
        /// </summary>
        /// <param name="objUserLogin">User Login.</param>
        /// <param name="configKeys">Config Keys.</param>
        /// <param name="connectionStringKeys">Connection Strings.</param>
        /// <param name="supplementalDataAdaptor">Supplemental Adaptor.</param>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">Card View/ListView.</param>
        /// <returns>Supplemental List.</returns>
        /// <exception cref="RMAppException">Return Exception.</exception>
        internal static SupplementalListResponse GetSupplementalList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ISupplementalDataAdaptor supplementalDataAdaptor, int pageSize, int start, string viewType)
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = RequestParmaHelper.InputDocForSupplementalField(pageSize, start, viewType);
            supplementalDataAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SupplementalList response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalList>();
                supplementalListResponse = new SupplementalListResponse()
                {
                    EnableFas = Convert.ToBoolean(response.IsFasEnabled),
                    IsSystemTable = response.IsSystemTable,
                    Listrow = FormatSupplementalsResponse.SupplementListResponse(response.Listrow, response.Paging),
                    Listhead = response.Listhead,
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return supplementalListResponse;
        }

        /// <summary>
        /// Gets The System Administrative List.
        /// </summary>
        /// <param name="objUserLogin">User Login.</param>
        /// <param name="configKeys">Config Keys.</param>
        /// <param name="connectionStringKeys">Connection Strings.</param>
        /// <param name="administrativeTrackingAdaptor">Adoptor.</param>
        /// <param name="isSystemTable">System Table Name.</param>
        /// <param name="paging">Paging Attributes.</param>
        /// <param name="viewType">View Type.</param>
        /// <returns>Return Administrative list.</returns>
        /// <exception cref="RMAppException">Exception.</exception>
        internal static SupplementalListResponse GetAdmintableList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IAdministrativeTrackingAdaptor administrativeTrackingAdaptor, string isSystemTable, Dictionary<string, int> paging, string viewType)
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();

            XmlDocument xmlTemplate;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            xmlTemplate = RequestParmaHelper.InputAdminTraking(isSystemTable, paging["pageSize"], paging["start"], viewType);
            administrativeTrackingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AdminTrackingList adminTrackingList = xmlDocumentOut.OuterXml.DeserializeXML<AdminTrackingList>();
                supplementalListResponse = new SupplementalListResponse()
                {
                    IsSystemTable = adminTrackingList.IsSystemTable,
                    Listrow = FormatSupplementalsResponse.SupplementListResponse(adminTrackingList.Listrow, adminTrackingList.Paging),
                    Listhead = adminTrackingList.Listhead,
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return supplementalListResponse;
        }

        /// <summary>
        /// Gets The Jurisdictional List.
        /// </summary>
        /// <param name="objUserLogin">User Login Object.</param>
        /// <param name="configKeys">Configkeys.</param>
        /// <param name="connectionStringKeys">Connection Strings.</param>
        /// <param name="jurisdictionalDataAdaptor">Adaptor.</param>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">ViewType.</param>
        /// <returns>Returns The List.</returns>
        /// <exception cref="RMAppException">Exception.</exception>
        internal static SupplementalListResponse GetjurisdictiontableList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IJurisdictionalDataAdaptor jurisdictionalDataAdaptor, int pageSize, int start, string viewType)
        {
            SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
            XmlDocument xmlTemplate;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            xmlTemplate = RequestParmaHelper.InputForJurisdictional(pageSize, start,viewType);
            jurisdictionalDataAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                JurisdictionalList jurisdictionalList = xmlDocumentOut.OuterXml.DeserializeXML<JurisdictionalList>();
                supplementalListResponse = new SupplementalListResponse()
                {
                    IsSystemTable = jurisdictionalList.IsSystemTable,
                    Listrow = FormatSupplementalsResponse.SupplementListResponse(jurisdictionalList.Listrow, jurisdictionalList.Paging),
                    Listhead = jurisdictionalList.Listhead,
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return supplementalListResponse;
        }

        internal static SupplementalsFieldsResponse GetSupplementalControls(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string tablename, string tableType)
        {
            SupplementalsFieldsResponse supplementalsFieldsResponse = new SupplementalsFieldsResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputDocForAccommodationSupplemental(tablename, tableType);
            tableManagerAdaptor.GetFieldList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SupplementalsFields response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsFields>();

                supplementalsFieldsResponse = new SupplementalsFieldsResponse()
                {
                    SysTableName = response.SysTableName,
                    TableType = response.TableType,
                    UserTableName = response.UserTableName,
                    FieldList = new FieldListResponse() { ListRow = FormatSupplementalsResponse.SupplementFieldListResponse(response.FieldList.Listrow), Listhead = response.FieldList.Listhead },
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return supplementalsFieldsResponse;
        }

        internal static SupplementalsFieldsResponse GetSupplementalIndexes(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string tablename, string tableType)
        {
            SupplementalsFieldsResponse supplementalsFieldsResponse = new SupplementalsFieldsResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputDocForAccommodationSupplemental(tablename, tableType);
            tableManagerAdaptor.GetFieldList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SupplementalsFields response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsFields>();

                supplementalsFieldsResponse = new SupplementalsFieldsResponse()
                {
                    SysTableName = response.SysTableName,
                    TableType = response.TableType,
                    UserTableName = response.UserTableName,
                    IndexList = new IndexListResponse() { ListRow = FormatSupplementalsResponse.SupplementIndexListResponse(response.IndexList.Listrow), Listhead = response.IndexList.Listhead },
                };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return supplementalsFieldsResponse;
        }

        internal static SupplementalsDataFieldsResponse GetSupplementalFieldData(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, int controlId, string tablename, string tableId, bool editMode)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            SupplementalsDataFieldsResponse supplementalsDataFieldsIn = new SupplementalsDataFieldsResponse();
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            XmlNode xmlTrackNode = null;
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);

            string supplementalXml = configKeys.GetValue<string>("FileDirectory:SupplementalXml");
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
            suppmentalsFieldsInput = RequestParmaHelper.ChangeTypetoSuppFieldInput(supplementalsDataFieldsIn, editMode);
            XmlDocument xmlServiceDoc = new XmlDocument();
            XmlDocument xmlTemplate = RequestParmaHelper.InputForAddEditSupplemental(controlId, tablename, tableId, suppmentalsFieldsInput, filePath, supplementalsDataFieldsIn);
            tableManagerAdaptor.GetField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);

            if (!string.IsNullOrEmpty(xmlDocumentOut.InnerXml))
            {
                response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();
                string trackXml = string.Empty;
                string enhanceXml = string.Empty;
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                xmlTrackNode = xmlServiceDoc.SelectSingleNode("form/internal[@name ='TrackPolFlag']");
                if (xmlTrackNode != null)
                {
                    trackXml = xmlTrackNode.InnerText;
                }

                AssignValues(xmlServiceDoc, ref response);

                switch (editMode)
                {
                    case true:
                        SupplementalsHelper.FillDataToControl(xmlServiceDoc, response);
                        switch (suppmentalsFieldsInput.FieldTypeValue)
                        {
                            case "41":
                                XmlNode xAdminComboValues = xmlServiceDoc.SelectSingleNode("//control [@name='CodeFileId']");
                                if (xAdminComboValues != null)
                                {
                                    response.AdminTables = SupplementalsHelper.FillAdminTablesCombo(xAdminComboValues);
                                }

                                break;
                        }

                        break;
                }

                response.FieldType = RequestParmaHelper.GetFieldTypes();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return response;
        }

        private static void AssignValues(XmlDocument xmlServiceDoc, ref SupplementalsDataFieldsResponse response)
        {
            XmlNode objNode = null;
            objNode = xmlServiceDoc.SelectSingleNode("form/internal[@name ='UseMultiCurrency']");
            if (objNode != null)
            {
                response.UseMultiCurrency = Conversion.ConvertStrToBool(objNode.InnerText);
            }

            objNode = xmlServiceDoc.SelectSingleNode("form/internal[@name ='UseIncidentCollection']");
            if (objNode != null)
            {
                response.UseIncidentCollection = Conversion.ConvertStrToInteger(objNode.InnerText);
            }

            response.SourceField = SupplementalsHelper.FillSourceFieldCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']"));

        }

        internal static List<ListItem> GetAdministrativeTableDisplayFields(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string userTableName, string sysTableName)
        {
            List<ListItem> displayField = new List<ListItem>();
            displayField.Add(new ListItem() { Text = string.Empty, Value = string.Empty, Label = "Please Select" });

            string tableFieldType = string.Empty;
            string[] validFieldTypes = new string[] { "0", "1", "2", "3", "4", "5", "6", "8", "9", "11" };
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            tableManagerAdaptor.GetFieldList(RequestParmaHelper.InputDocForAdminTrackingSupplemental(sysTableName, userTableName), ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.InnerXml))
            {
                XmlDocument documentObject = new XmlDocument();
                documentObject.LoadXml(xmlDocumentOut.InnerXml);
                foreach (XmlNode objListHead in documentObject.SelectNodes("//FieldList/listrow"))
                {
                    XmlNode userPrompt = objListHead.SelectSingleNode("./UserPrompt");
                    XmlNode systemFieldName = objListHead.SelectSingleNode("./SysFieldName");
                    XmlNode fieldType = objListHead.SelectSingleNode("./FieldType");
                    if (fieldType.Attributes["value"] != null)
                    {
                        tableFieldType = fieldType.Attributes["value"].Value;
                    }

                    if (Array.IndexOf(validFieldTypes, tableFieldType) > -1)
                    {
                        ListItem listItem = new ListItem()
                        {
                            Text = userPrompt.InnerText,
                            Label = userPrompt.InnerText,
                            Value = systemFieldName.InnerText,
                        };
                        displayField.Add(listItem);
                    }
                }
            }

            return displayField;
        }

        internal static SupplementalsDataFieldsResponse GetFieldTypeonChangeData(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();

            XmlDocument xmlDocumentOut = new XmlDocument();
            string serviceOutputString = string.Empty;
            XmlElement objXmlSourceElement;
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            suppmentalsFieldsInput = RequestParmaHelper.ChangeTypetoSuppFieldInput(supplementalsDataFieldsIn);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlDoc = RequestParmaHelper.InputDocForTableField(suppmentalsFieldsInput, false, supplementalsDataFieldsIn);
            tableManagerAdaptor.GetField(xmlDoc, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();

                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                if (string.Compare(suppmentalsFieldsInput.FieldTypeValue, "41") == 0)
                {
                    response.AdminTables = new List<ListItem>();
                    response.AdminTables = SupplementalsHelper.FillAdminTablesCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']"));
                }
                else
                {
                    response.CodeFileId = new List<ListItem>();
                    response.CodeFileId = SupplementalsHelper.FillCodeFileCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']"));
                }

                response.LineOfBusinessSuppGrid = new List<ListItem>();
                response.LineOfBusinessSuppGrid = SupplementalsHelper.FillLineOfBusinessSuppGridCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']"));

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='DisplayLOB']");
                response.DisplayLOB = objXmlSourceElement.GetAttribute("value");

                XmlNode objNode = xmlServiceDoc.SelectSingleNode("form/internal[@name ='UseMultiCurrency']");
                if (objNode != null)
                {
                    response.UseMultiCurrency = Conversion.ConvertStrToBool(objNode.InnerText);
                }

                objNode = null;
                objNode = xmlServiceDoc.SelectSingleNode("form/internal[@name ='UseIncidentCollection']");
                if (objNode != null)
                {
                    response.UseIncidentCollection = Conversion.ConvertStrToInteger(objNode.InnerText);
                }
            }

            return response;
        }

        internal static SuccessResponse UpdateAllFASFields(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string sysTableName, string tableType, bool chkAllFASReportable)
        {

            SuccessResponse response = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);

            XmlDocument xmlTemplate = RequestParmaHelper.InputForFasreportableFields(sysTableName, tableType, chkAllFASReportable);

            tableManagerAdaptor.UpdateAllFASFields(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };
            return response;

        }

        internal static SuccessResponse CreateAdmintrackingTable(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, AdminTrackingParams tableParams, string tableId)
        {
            SuccessResponse response = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);

            XmlDocument xmlTemplate = RequestParmaHelper.InputForNewTable(tableParams, tableId);
            tableManagerAdaptor.CreateTable(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };
            return response;
        }

        internal static SuccessResponse SaveSupplementalPowerviews(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string tablename, string tableId, string supplementalXml, string authToken)
        {
            SuccessResponse response = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            string successMessage = string.Empty;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            new UtilitiesHelper().ClearSysSettings(objUserLogin.ClientId, configKeys, authToken, "menuconfiguration/configurations/supplementaldefinition");
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
            XmlDocument xmlTemplate = RequestParmaHelper.InputForPVUpgradeSupplementals(tablename, tableId, filePath);
            bool isSuccess = tableManagerAdaptor.SaveFieldPowerview(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys, authToken);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (isSuccess)
            {
                successMessage = "Success";
            }

            response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = successMessage }, Document = string.Empty };

            return response;
        }

        internal static SuccessResponse SwapFields(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalsSwap supplementalsSwap)
        {
            SuccessResponse successResponse = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputForSwapSupplementalIndex(supplementalsSwap);
            tableManagerAdaptor.SwapField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SwapFieldsResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SwapFieldsResponse>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            successResponse = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };

            return successResponse;
        }

        internal static SuccessResponse SaveSupplementalIndexes(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalsIndexParams objRequest)
        {
            SuccessResponse successResponse = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);

            XmlDocument xmlTemplate = RequestParmaHelper.InputForSupplementalIndex(objRequest);
            tableManagerAdaptor.CreateIndex(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                SupplementalsIndexResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsIndexResponse>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            successResponse = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };

            return successResponse;
        }

        internal static SuccessResponse DeleteAdmintrackingTable(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, string tableName, string systemTable)
        {
            SuccessResponse response = new SuccessResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputForRemoveTable(tableName, systemTable);
            tableManagerAdaptor.DeleteTable(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return response;
        }

        internal static SupplementalsIndexResponse GetIndexes(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalsIndexParams objRequest)
        {
            SupplementalsIndexResponse response = new SupplementalsIndexResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlDocumentOutput = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputForSupplementalIndex(objRequest);
            tableManagerAdaptor.GetAddIndex(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsIndexResponse>();
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return response;
        }

        internal static SupplementalGrid GetGridfields(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalGridInput objRequest, int rowId, IHttpContextAccessor httpcontextaccessor)
        {
            SupplementalGrid response = new SupplementalGrid();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlTemplate = RequestParmaHelper.InputXmlforGrid(objRequest.TableType, rowId, objRequest.SysFieldName, objRequest.SysTableName, objRequest.UserPrompt, objRequest.Lob, objRequest.FieldType);
            XmlDocument supplementalDoc = new XmlDocument();
            tableManagerAdaptor.GetGridInformation(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {

                supplementalDoc.LoadXml(xmlDocumentOut.OuterXml);
                objRequest.Codes = FillGridData((XmlElement)supplementalDoc.SelectSingleNode("XMLCol/SupplementalFieldList"));
            }



            response.MinimumColumns = Conversion.ConvertStrToInteger(supplementalDoc.SelectSingleNode("XMLCol/MinCols").InnerText);
            response.MaximumColumns = Conversion.ConvertStrToInteger(supplementalDoc.SelectSingleNode("XMLCol/MaxCols").InnerText);

            int start = 0;
            int pagesize = objRequest.Codes.Count;

            response.Embedded = new CodesList();
            CodesList allCodes = new CodesList();
            allCodes.Codes = objRequest.Codes;
            response.Embedded = allCodes;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            response.Links = GetNavigationLinks(requestParams, start, pagesize, httpcontextaccessor, pagesize, configKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return response;
        }

        /// <summary>
        /// Gets the navigation links.
        /// </summary>
        /// <param name="requestParams">The request parameters.</param>
        /// <param name="start">The start.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="httpcontextaccessor">The httpcontextaccessor.</param>
        /// <param name="total">The total.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="hrefs">The hrefs.</param>
        /// <returns>the object of PageNavigationLinks class.</returns>
        internal static NavigationItems GetNavigationLinks(Dictionary<string, string> requestParams, int start, int pageSize,
                                                            IHttpContextAccessor httpcontextaccessor, int total, IConfiguration configuration, List<HrefLink> hrefs = null)
        {
            var linkBuilder = new PageLinkBuilder(requestParams, start, pageSize, httpcontextaccessor, total, configuration);

            NavigationItems navigationLinks = new NavigationItems();
            navigationLinks.First = new First() { Href = linkBuilder.FirstPage };
            navigationLinks.Last = new Last() { Href = linkBuilder.LastPage };
            navigationLinks.Next = new Next() { Href = linkBuilder.NextPage };
            navigationLinks.Prev = new Prev() { Href = linkBuilder.PreviousPage };
            navigationLinks.Self = new Self() { Href = linkBuilder.Self };
            navigationLinks.Item = hrefs;
            return navigationLinks;
        }

        internal static SupplementalsDataFieldsResponse UpdateFieldData(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, int controlId, string tablename, string tableId, string supplementalXml, SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlNode objectXmlNode = null;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            suppmentalsFieldsInput = RequestParmaHelper.ChangeTypetoSuppFieldInput(supplementalsDataFieldsIn);
            XmlDocument xmlTemplate = RequestParmaHelper.InputForAddEditSupplemental(controlId, tablename, tableId, suppmentalsFieldsInput, filePath, supplementalsDataFieldsIn);

            if (supplementalsDataFieldsIn.GAListbtn)
            {
                string codes = RequestParmaHelper.GetCodesId(supplementalsDataFieldsIn.MultiCodeLookup);
                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']");
                objectXmlNode.InnerXml = codes;
                objectXmlNode.Attributes["codeid"].Value = codes;

                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                objectXmlNode.InnerXml = codes;
            }
            else
            {
                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']");
                if (supplementalsDataFieldsIn.GAListHidden != null)
                {
                    objectXmlNode.InnerXml = supplementalsDataFieldsIn.GAListHidden.Trim();
                    objectXmlNode.Attributes["codeid"].Value = supplementalsDataFieldsIn.GAListHidden.Trim();
                    objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                    objectXmlNode.InnerXml = supplementalsDataFieldsIn.GAListHidden;
                }
            }

            tableManagerAdaptor.SaveField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();
                if (xmlDocumentOut.SelectSingleNode("//MsgStatusCd") != null && xmlDocumentOut.SelectSingleNode("//MsgStatusCd").InnerText == "Success")
                {
                    SuccessResponse successResponse = new SuccessResponse();
                    if (xmlDocumentOut.SelectSingleNode("form/internal[@name ='Duplicate_Flag']").InnerText == "Yes")
                    {
                        successResponse.MsgStatus = new MsgStatus() { MsgStatusCd = "Duplicate System Field Name not allowed" };
                    }
                    else
                    {
                        successResponse.MsgStatus = new MsgStatus() { MsgStatusCd = "Success" };
                    }
                }

            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }


            return response;
        }

        internal static string GetsupplementalFieldText(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, SupplementalsDataFieldsResponse supplementalsDataFieldsIn, string sourceFieldText, string sourceFieldValue)
        {
            string sourceListType = string.Empty;
            XmlDocument xmlDocumentOut = new XmlDocument();
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            suppmentalsFieldsInput = RequestParmaHelper.ChangeTypetoSuppFieldInput(supplementalsDataFieldsIn);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            XmlDocument xmlDoc = RequestParmaHelper.InputDocForTableField(suppmentalsFieldsInput, false, supplementalsDataFieldsIn);
            tableManagerAdaptor.GetField(xmlDoc, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            XmlDocument xmlServiceDoc = new XmlDocument();

            if (!string.IsNullOrEmpty(xmlDocumentOut.InnerXml))
            {
                xmlServiceDoc.LoadXml(xmlDocumentOut.InnerXml);
                if (xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name='GAList']") != null)
                {
                    XmlElement objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name='GAList']");
                    sourceListType = objXmlSourceElement.GetAttribute("type");
                }

                if (sourceListType != "eidlookup")
                {
                    if (sourceListType == "orglist")
                    {
                        sourceListType = sourceFieldValue.Split(new char[] { '*' })[0];
                    }
                    else if (sourceListType == "entitylookup")
                    {
                        sourceListType = "eidlookup";
                    }
                    else
                    {
                        sourceListType = sourceFieldText.Trim();
                    }
                }
            }

            return sourceListType;
        }

        internal static SupplementalsDataFieldsResponse SaveFieldData(UserLogin objUserLogin, int ClientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ITableManagerAdaptor tableManagerAdaptor, int controlId, string tablename, string tableId, string supplementalXml, SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {

            SupplementalsDataFieldsResponse response = new SupplementalsDataFieldsResponse();
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlNode objectXmlNode = null;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(ClientId);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            suppmentalsFieldsInput = RequestParmaHelper.ChangeTypetoSuppFieldInput(supplementalsDataFieldsIn);
            XmlDocument xmlTemplate = RequestParmaHelper.InputForAddEditSupplemental(controlId, tablename, tableId, suppmentalsFieldsInput, filePath, supplementalsDataFieldsIn);

            if (supplementalsDataFieldsIn.GAListbtn)
            {
                string codes = RequestParmaHelper.GetCodesId(supplementalsDataFieldsIn.MultiCodeLookup);
                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']");
                objectXmlNode.InnerXml = codes;
                objectXmlNode.Attributes["codeid"].Value = codes;

                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                objectXmlNode.InnerXml = codes;
            }
            else
            {
                objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']");
                if (supplementalsDataFieldsIn.GAListHidden != null)
                {
                    objectXmlNode.InnerXml = supplementalsDataFieldsIn.GAListHidden.Trim();
                    objectXmlNode.Attributes["codeid"].Value = supplementalsDataFieldsIn.GAListHidden.Trim();
                    objectXmlNode = xmlTemplate.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                    objectXmlNode.InnerXml = supplementalsDataFieldsIn.GAListHidden;
                }
            }

            tableManagerAdaptor.SaveField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, ClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();
                if (xmlDocumentOut.SelectSingleNode("//MsgStatusCd") != null && xmlDocumentOut.SelectSingleNode("//MsgStatusCd").InnerText == "Success")
                {
                    SuccessResponse successResponse = new SuccessResponse();
                    if (xmlDocumentOut.SelectSingleNode("form/internal[@name ='Duplicate_Flag']").InnerText == "Yes")
                    {
                        successResponse.MsgStatus = new MsgStatus() { MsgStatusCd = "Duplicate System Field Name not allowed" };
                    }
                    else
                    {
                        successResponse.MsgStatus = new MsgStatus() { MsgStatusCd = "Success" };
                    }
                }

            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return response;
        }

        /// <summary>
        /// FillLineOfBusinessSuppGridCombo.
        /// </summary>
        /// <param name="xmlNode">xmlNode.</param>
        /// <returns>List.</returns>
        internal static List<ListItem> FillLineOfBusinessSuppGridCombo(XmlNode xmlNode)
        {
            ListItem objListItem = null;
            List<ListItem> lineOfBusinessSuppGrid = new List<ListItem>();
            if (xmlNode != null)
            {
                if (xmlNode.InnerXml != "0")
                {
                    foreach (XmlElement objElement in xmlNode)
                    {
                        objListItem = new ListItem() { Text = objElement.InnerText, Label = objElement.InnerText, Value = objElement.GetAttribute("value") };
                        lineOfBusinessSuppGrid.Add(objListItem);
                    }
                }
            }

            return lineOfBusinessSuppGrid;
        }

        /// <summary>
        /// FillSourceFieldCombo.
        /// </summary>
        /// <param name="objSourceFieldList">objSourceFieldList.</param>
        /// <returns>ListItem.</returns>
        internal static List<ListItem> FillSourceFieldCombo(XmlNode objSourceFieldList)
        {
            List<ListItem> sourceField = new List<ListItem>();
            sourceField.Add(new ListItem() { Text = string.Empty, Value = string.Empty, Label = "None" });

            ListItem objListItem = null;
            foreach (XmlElement objElement in objSourceFieldList)
            {
                objListItem = new ListItem() { Text = objElement.InnerText, Label = objElement.InnerText, Value = objElement.GetAttribute("value") + "," + objElement.GetAttribute("fieldname") };
                sourceField.Add(objListItem);
            }

            return sourceField;
        }

        /// <summary>
        /// FillDataToControl.
        /// </summary>
        /// <param name="xmlServiceDoc">xmlServiceDoc.</param>
        /// <param name="response">response.</param>
        /// <returns>SupplementalsDataFieldsResponse.</returns>
        internal static SupplementalsDataFieldsResponse FillDataToControl(XmlDocument xmlServiceDoc, SupplementalsDataFieldsResponse response)
        {
            XmlElement objXmlSourceElement;
            XmlNode objXmlNode;
            if (xmlServiceDoc != null)
            {
                AssingDataFields(xmlServiceDoc, ref response);

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@id ='patterned']");
                response.Patterned = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='Pattern']");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldSize']");
                response.FieldSize = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");
                response.FieldTypeText = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GrpAssoFlag']");
                response.GrpAssoFlag = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                response.GAListHidden = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ListType']");
                response.ListType = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='AssoField']");
                response.AssoField = objXmlSourceElement.InnerXml;
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='Columns']");
                response.Columns = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ColCount']");
                response.ColCount = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SuppTblName']");
                response.SuppTblName = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='HelpContext']");
                response.HelpContext = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GridXML']");
                response.HdnGridXml = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='Columns']");
                response.HdnColName = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ColCount']");
                response.HdnColCnt = objXmlSourceElement.InnerXml;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");
                response.CodeFileId = FillCodeFileCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']"));
                response.SelectedCodeFileId = objXmlSourceElement.GetAttribute("value");
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='MultiSelect']");
                response.MultiSelectValue = objXmlSourceElement.InnerXml;
                response.MultiSelect = false;
                if (response.MultiSelectValue.ToLower() == "-1" || response.MultiSelectValue.ToLower() == "true")
                {
                    response.MultiSelect = true;
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ddUsersGroups']");
                response.DdUsersGroupsSelectedValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='chkhtmltextconfig']");
                response.ChkhtmltextconfigValue = objXmlSourceElement.InnerXml;
                response.ChkHtmlTextConfig = false;
                if (response.ChkhtmltextconfigValue.Equals("-1") || response.ChkhtmltextconfigValue.ToLower() == "true")
                {
                    response.ChkHtmlTextConfig = true;
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");

                response.LineOfBusinessSuppGrid = FillLineOfBusinessSuppGridCombo(xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']"));

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='DisplayLOB']");
                response.DisplayLOBValue = objXmlSourceElement.GetAttribute("value");

                objXmlNode = xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']");

                if (((XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']")).GetAttribute("type") == "codelist")
                {
                    SetMultiLookupValues(objXmlNode, ref response);

                }
                else if (((XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']")).GetAttribute("type") == "eidlookup" ||
                    ((XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']")).GetAttribute("type") == "entitylookup")
                {
                    response.OrgControls = false;
                    response.GAListbtn = false;
                    response.EntLookup = true;
                    foreach (XmlElement objElement in objXmlNode)
                    {
                        response.GAEntLookup = objElement.InnerXml;
                        response.GAListHidden = objElement.GetAttribute("value");
                    }

                    response.STable = ((XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAList']")).GetAttribute("codetable");
                }
                else
                {
                    EnableDisableButtons(objXmlNode, ref response);
                }

                response.GAListHidden = response.GAListHidden.Trim();
            }

            return response;
        }

        private static void SetMultiLookupValues(XmlNode objXmlNode, ref SupplementalsDataFieldsResponse response)
        {
            response.GAListbtn = true;
            response.OrgControls = false;
            response.EntLookup = false;
            ListItem objListItem = null;
            Codes codeListItem = null;
            foreach (XmlElement objElement in objXmlNode)
            {
                objListItem = new ListItem() { Text = objElement.InnerXml, Value = objElement.GetAttribute("value") };
                response.MultiCodeLookup.Add(objListItem);
            }

            foreach (XmlElement objElement in objXmlNode)
            {
                codeListItem = new Codes() { Desc = objElement.InnerXml, Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")) };
                response.MultiCodeLookupValues.Add(codeListItem);
            }
        }

        private static void EnableDisableButtons(XmlNode objXmlNode, ref SupplementalsDataFieldsResponse response)
        {
            response.OrgControls = true;
            response.GAListbtn = false;
            response.EntLookup = false;
            ListItem objListItem = null;
            foreach (XmlElement objElement in objXmlNode)
            {
                objListItem = new ListItem() { Text = objElement.InnerXml, Value = objElement.GetAttribute("value") };
                response.GAList.Add(objListItem);
                response.GAListHidden = response.GAListHidden + objElement.GetAttribute("value") + " ";
            }

            Codes codeListItem = null;
            foreach (XmlElement objElement in objXmlNode)
            {
                codeListItem = new Codes() { Desc = objElement.InnerXml, Id = Conversion.ConvertStrToInteger(objElement.GetAttribute("value")) };
                response.MultiCodeLookupValues.Add(codeListItem);
            }
        }

        private static void AssingDataFields(XmlDocument xmlServiceDoc, ref SupplementalsDataFieldsResponse response)
        {
            XmlElement objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RowId']");
            response.RowId = objXmlSourceElement.InnerXml;

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='DeleteFlag']");
            response.DeleteFlag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml.ToLower() == "-1")
            {
                response.DeleteFlag = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='UserPrompt']");
            response.UserPrompt = objXmlSourceElement.InnerXml;

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SysFieldName']");
            response.SysFieldName = objXmlSourceElement.InnerXml;

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RequiredFlag']");
            response.RequiredFlag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml.ToLower() == "true")
            {
                response.RequiredFlag = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FASReportableflag']");
            response.FASReportableflag = "False";
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml.ToLower() == "true")
            {
                response.FASReportableflag = "True";
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/control[@name ='hdnHistoryTracking']");
            if (objXmlSourceElement != null)
            {
                response.HdnHistTrack = objXmlSourceElement.InnerXml;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/internal[@name ='DttmLastUpdtd']");
            if (objXmlSourceElement != null)
            {
                response.HdnDttmLastUpdtd = objXmlSourceElement.InnerXml;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='chkBoxSearchable']");
            response.ChkBoxSearchable = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml.ToLower() == "true")
            {
                response.ChkBoxSearchable = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LookupFlag']");
            response.LookupFlag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml.ToLower() == "true")
            {
                response.LookupFlag = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@id ='free-form']");
            response.RBFreeform = objXmlSourceElement.GetAttribute("value");

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='IsPattern']");
            response.IsPattern = objXmlSourceElement.InnerXml;
            response.IsFreeform = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerXml == "0")
            {
                response.IsFreeform = true;
            }
        }

        /// <summary>
        /// FillDataToAdaptorModel.
        /// </summary>
        /// <param name="supplementalsDataFieldsInput">supplementalsDataFieldsInput.</param>
        /// <returns>SuppmentalsFieldsInput.</returns>
        internal static SuppmentalsFieldsInput FillDataToAdaptorModel(SupplementalsDataFieldsResponse supplementalsDataFieldsInput)
        {
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            XmlDocument xmlServiceDoc = new XmlDocument();
            xmlServiceDoc.LoadXml(RequestParmaHelper.Serialize<SupplementalsDataFieldsResponse>(supplementalsDataFieldsInput));
            XmlElement objXmlSourceElement;

            if (xmlServiceDoc != null)
            {
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RowId']");
                suppmentalsFieldsInput.RowId = Convert.ToInt32(objXmlSourceElement.InnerText);

                AssignAdaptorValues(xmlServiceDoc, ref suppmentalsFieldsInput);

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@id ='free-form']");
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='IsPattern']");
                var isPattern = objXmlSourceElement.InnerText;
                suppmentalsFieldsInput.FreeForm = 0;
                if (objXmlSourceElement != null && objXmlSourceElement.InnerText == "0")
                {
                    suppmentalsFieldsInput.FreeForm = -1;
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@id ='patterned']");
                var patrn = objXmlSourceElement.GetAttribute("value");
                if (patrn != null)
                {
                    suppmentalsFieldsInput.Patterned = patrn;
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='Pattern']");
                suppmentalsFieldsInput.PatternValue = objXmlSourceElement.GetAttribute("value");
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldSize']");
                suppmentalsFieldsInput.FieldSize = Conversion.ConvertStrToInteger(objXmlSourceElement.InnerText);

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");
                suppmentalsFieldsInput.FieldTypeValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']");
                suppmentalsFieldsInput.SourceFieldValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='AdminTrackTableName']");
                suppmentalsFieldsInput.AdminTablesValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='AdminTrackDisplayFld']");
                suppmentalsFieldsInput.AdminTablesDisplayValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");
                suppmentalsFieldsInput.LineOfBusinessSuppGridValue = objXmlSourceElement.GetAttribute("value");

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GrpAssoFlag']");
                suppmentalsFieldsInput.GrpAssoFlag = Conversion.ConvertStrToBool(objXmlSourceElement.InnerText);

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='GAListHidden']");
                suppmentalsFieldsInput.GAListHidden = objXmlSourceElement.InnerText;
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='HelpContext']");
                suppmentalsFieldsInput.HelpContext = objXmlSourceElement.InnerText;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ControlChanged']");
                suppmentalsFieldsInput.ControlChanged = objXmlSourceElement.InnerText;

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");
                suppmentalsFieldsInput.CodeFile = objXmlSourceElement.GetAttribute("value");
                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='MultiSelect']");

                suppmentalsFieldsInput.MultiSelectValue = objXmlSourceElement.InnerText;
                suppmentalsFieldsInput.MultiSelect = false;
                if (suppmentalsFieldsInput.MultiSelectValue.ToLower() == "-1" || suppmentalsFieldsInput.MultiSelectValue.ToLower() == "true")
                {
                    suppmentalsFieldsInput.MultiSelect = true;
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ddUsersGroups']");
                if (objXmlSourceElement != null && objXmlSourceElement.GetAttribute("value") != string.Empty)
                {
                    suppmentalsFieldsInput.UsersGroups = Convert.ToInt32(objXmlSourceElement.GetAttribute("value"));
                }

                objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='chkhtmltextconfig']");
                var chkhtmltextconfigValue = objXmlSourceElement.InnerText;
                suppmentalsFieldsInput.ChkHtmlTextConfig = false;
                if (chkhtmltextconfigValue.Equals("-1") || chkhtmltextconfigValue.ToLower() == "true")
                {
                    suppmentalsFieldsInput.ChkHtmlTextConfig = true;
                }
            }

            return suppmentalsFieldsInput;
        }

        /// <summary>
        /// AssignAdaptorValues.
        /// </summary>
        /// <param name="xmlServiceDoc">xmlService Doc.</param>
        /// <param name="suppmentalsFieldsInput">suppmentals Fields Input</param>
        private static void AssignAdaptorValues(XmlDocument xmlServiceDoc, ref SuppmentalsFieldsInput suppmentalsFieldsInput)
        {
            XmlElement objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='DeleteFlag']");
            suppmentalsFieldsInput.DeleteFlag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerText.ToLower() == "-1")
            {
                suppmentalsFieldsInput.DeleteFlag = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='UserPrompt']");
            suppmentalsFieldsInput.UserPrompt = objXmlSourceElement.InnerText;

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SysFieldName']");
            suppmentalsFieldsInput.SysFieldName = objXmlSourceElement.InnerText;

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RequiredFlag']");
            suppmentalsFieldsInput.Required = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerText.ToLower() == "true")
            {
                suppmentalsFieldsInput.Required = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FASReportableflag']");
            suppmentalsFieldsInput.FASReportableflag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerText.ToLower() == "true")
            {
                suppmentalsFieldsInput.FASReportableflag = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/internal[@name ='DttmLastUpdtd']");
            if (objXmlSourceElement != null)
            {
                suppmentalsFieldsInput.DttmLastUpdtd = objXmlSourceElement.InnerText;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='chkBoxSearchable']");
            suppmentalsFieldsInput.ChkBoxSearchable = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerText.ToLower() == "true")
            {
                suppmentalsFieldsInput.ChkBoxSearchable = true;
            }

            objXmlSourceElement = (XmlElement)xmlServiceDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LookupFlag']");
            suppmentalsFieldsInput.LookupFlag = false;
            if (objXmlSourceElement != null && objXmlSourceElement.InnerText.ToLower() == "true")
            {
                suppmentalsFieldsInput.LookupFlag = true;
            }
        }
    }

    public class NavigationItems : NavigationLinks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationItems"/> class.
        /// </summary>
        public NavigationItems()
        {
            this.Users = new Users();
        }

        /// <summary>
        /// Gets or sets Users.
        /// </summary>
        public Users Users { get; set; }

        /// <summary>
        /// ShouldSerializeUsers.
        /// </summary>
        /// <returns>bool.</returns>
        public bool ShouldSerializeUsers()
        {
            return !string.IsNullOrEmpty(this.Users.Href);
        }
    }
    public class Users
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
