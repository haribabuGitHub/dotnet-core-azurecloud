// <copyright file="SupplementalsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using Claims.BusinessAdaptor.Common;
    using Claims.BusinessAdaptor.RMUtilities;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.UtilitiesAPI.Helpers;
    using Claims.UtilitiesAPI.Models;
    using Claims.UtilitiesAPI.Models.Supplements;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// Supplementals Controller.
    /// </summary>
    [Route("supplementals")]
    [ApiController]
    public class SupplementalsController : NonFDMBaseController
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private IConfiguration configKeys;
        /// <summary>
        /// Connection String List.
        /// </summary>
        private ConnectionStrings connectionStringKeys;
        private int? clientId;
        private string userName;
        private string userDsn;

        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.Request.Headers["clientId"].ToString() != "0" ? Convert.ToInt32(RMCryptography.DecryptString(this.Request.Headers["clientId"])) : default(int);
                }

                return this.clientId.Value;
            }
        }

        private string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(userName))
                {
                    this.userName = this.Request.Headers["username"].ToString();
                }

                return this.userName;
            }
        }

        private string UserDsn
        {
            get
            {
                if (string.IsNullOrEmpty(this.userDsn))
                {
                    this.userDsn = this.Request.Headers["dsnname"].ToString();
                }

                return this.userDsn;
            }
        }

        /// <summary>
        ///  Initializes a new instance of the <see cref="SupplementalsController"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public SupplementalsController(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
            : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// GetSupplementals.
        /// </summary>
        /// <returns>List of Supplementals.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetSupplementals()
        {
            try
            {
                SupplementalList response = null;
                SupplementalListResponse supplementalListResponse = new SupplementalListResponse();
                XmlDocument xmlTemplate = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                XmlDocument xmlDocumentOut = new XmlDocument();
                string pageName = this.Request.Query.TryGetValue("PageName", out StringValues PageName) ? Convert.ToString(PageName.ToString()) : string.Empty;
                if (!string.IsNullOrEmpty(pageName) && pageName.ToLower() == "jurisdictional")
                {
                    xmlTemplate = RequestParmaHelper.InputForJurisdictional();
                    JurisdictionalDataAdaptor jurisdictionalDataAdaptor = new JurisdictionalDataAdaptor();
                    jurisdictionalDataAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                    jurisdictionalDataAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    JurisdictionalList jurisdictionalList = xmlDocumentOut.OuterXml.DeserializeXML<JurisdictionalList>();
                    supplementalListResponse = new SupplementalListResponse()
                    {
                        IsSystemTable = jurisdictionalList.IsSystemTable,
                        Listrow = FormatSupplementalsResponse.SupplementListResponse(jurisdictionalList.Listrow),
                        Listhead = jurisdictionalList.Listhead,
                    };
                    if (this.Errors.Count <= 0)
                    {
                        return this.Ok(supplementalListResponse);
                    }
                }
                else if (!string.IsNullOrEmpty(pageName) && pageName.ToLower() == "administrative")
                {
                    string isSysTable = this.Request.Query.TryGetValue("IsSystemTable", out StringValues isSystemTable) ? Convert.ToString(isSystemTable.ToString()) : "false";
                    xmlTemplate = RequestParmaHelper.InputAdminTraking(isSysTable);
                    AdministrativeTrackingAdaptor administrativeTrackingAdaptor = new AdministrativeTrackingAdaptor();
                    administrativeTrackingAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                    administrativeTrackingAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    AdminTrackingList adminTrackingList = xmlDocumentOut.OuterXml.DeserializeXML<AdminTrackingList>();
                    supplementalListResponse = new SupplementalListResponse()
                    {
                        IsSystemTable = adminTrackingList.IsSystemTable,
                        Listrow = FormatSupplementalsResponse.SupplementListResponse(adminTrackingList.Listrow),
                        Listhead = adminTrackingList.Listhead,
                    };
                    if (this.Errors.Count <= 0)
                    {
                        return this.Ok(supplementalListResponse);
                    }
                }
                else
                {
                    xmlTemplate = RequestParmaHelper.InputDocForSupplementalField();
                    SupplementalDataAdaptor supplementalDataAdaptor = new SupplementalDataAdaptor();
                    supplementalDataAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                    supplementalDataAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalList>();
                    supplementalListResponse = new SupplementalListResponse()
                    {
                        IsSystemTable = response.IsSystemTable,
                        Listrow = FormatSupplementalsResponse.SupplementListResponse(response.Listrow),
                        Listhead = response.Listhead,
                    };
                }

                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(supplementalListResponse);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// SupplementalFields.
        /// </summary>
        /// <returns>Supplemental Fields.</returns>
        [Route("tabletype/{type:int}/supplementalfields")]
        [HttpGet]
        public IActionResult SupplementalFields()
        {
            try
            {
                string sreturnValue = string.Empty;
                XmlDocument xmlDocumentOut = new XmlDocument();
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
                SuppDataFieldsParams p_objRequest = CommonHelper.DictionaryToObject<SuppDataFieldsParams>(requestParams);
                string tableType = this.Request.RouteValues["type"].ToString();
                XmlDocument xmlTemplate = RequestParmaHelper.InputDocForAccommodationSupplemental(p_objRequest, tableType);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.GetFieldList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                SupplementalsFields response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsFields>();

                SupplementalsFieldsResponse supplementalsFieldsResponse = new SupplementalsFieldsResponse()
                {
                    SysTableName = response.SysTableName,
                    TableType = response.TableType,
                    UserTableName = response.UserTableName,
                    IndexList = response.IndexList,
                    FieldList = new FieldListResponse() { ListRow = FormatSupplementalsResponse.SupplementFieldListResponse(response.FieldList.Listrow), Listhead = response.FieldList.Listhead },
                };
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(supplementalsFieldsResponse);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// SupplementalFieldsData.
        /// </summary>
        /// <param name="suppmentalsFieldsInput">suppmentals Fields Input.</param>
        /// <returns>Supplemental Field Data.</returns>
        [Route("tables/{tablename}/tabletype/{type:int}/fielddata")]
        [HttpPost]
        public IActionResult FieldData([FromBody] SuppmentalsFieldsInput suppmentalsFieldsInput)
        {
            try
            {
                string sreturnValue = string.Empty;
                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
                SuppDataFieldsParams p_objRequest = CommonHelper.DictionaryToObject<SuppDataFieldsParams>(requestParams);
                string tablename = (string)this.Request.RouteValues["tablename"];
                string tableId = this.Request.RouteValues["type"].ToString();
                string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
                XmlDocument xmlTemplate = RequestParmaHelper.InputForAddEditSupplemental(p_objRequest, tablename, tableId, suppmentalsFieldsInput, filePath);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                if (p_objRequest.Mode.ToLower().Equals("save"))
                {
                    tableManagerAdaptor.SaveField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    SupplementalsDataFieldsResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();
                    if (this.Errors.Count > 0)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = this.Errors[0].ErrorDescription;
                        objApiMessage.Type = MessageType.ERROR;
                        return this.Ok(objApiMessage);
                    }

                    return this.Ok(response);
                }
                else
                {
                    tableManagerAdaptor.GetField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                    SupplementalsDataFieldsResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsDataFieldsResponse>();
                    if (this.Errors.Count > 0)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = this.Errors[0].ErrorDescription;
                        objApiMessage.Type = MessageType.ERROR;
                        return this.Ok(objApiMessage);
                    }

                    return this.Ok(response);
                }
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// SupplementalIndex.
        /// </summary>
        /// <returns>Supplemental Indexes List.</returns>
        [Route("tables/{tablename}/indexes", Name = "Indexes")]
        [HttpGet]
        public IActionResult Indexes()
        {

            try
            {
                string sreturnValue = string.Empty;
                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
                SupplementalsIndexParams p_objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
                string tablename = (string)this.Request.RouteValues["tablename"];
                p_objRequest.SysTableName = tablename;
                XmlDocument xmlTemplate = RequestParmaHelper.InputForSupplementalIndex(p_objRequest);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.GetAddIndex(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                SupplementalsIndexResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsIndexResponse>();
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(response);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// Supplemental Create Index.
        /// </summary>
        /// <param name="supplementalsIndexParams">supplementals Index Params.</param>
        /// <returns>Indexes.</returns>
        [Route("tables/{tablename}/index", Name = "SupplementalIndexes")]
        [HttpPost]
        public IActionResult SupplementalIndexes([FromBody] SupplementalsIndexParams supplementalsIndexParams)
        {
            try
            {
                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = RequestParmaHelper.GetQueryStrings(this.Request);
                SupplementalsIndexParams p_objRequest = CommonHelper.DictionaryToObject<SupplementalsIndexParams>(requestParams);
                string tablename = (string)this.Request.RouteValues["tablename"];
                p_objRequest.SysTableName = tablename;
                p_objRequest.SelectedFieldList = supplementalsIndexParams.SelectedFieldList;
                p_objRequest.IndexName = supplementalsIndexParams.IndexName;
                XmlDocument xmlTemplate = RequestParmaHelper.InputForSupplementalIndex(p_objRequest);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.CreateIndex(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                SupplementalsIndexResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SupplementalsIndexResponse>();
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(response);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// Swap Field.
        /// </summary>
        /// <param name="supplementalsSwap">supplementalsSwap.</param>
        /// <returns>supplementals Swap Response.</returns>
        [Route("swap", Name = "SwapFields")]
        [HttpPost]
        public IActionResult SwapFields([FromBody] SupplementalsSwap supplementalsSwap)
        {
            try
            {
                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                XmlDocument xmlTemplate = RequestParmaHelper.InputForSwapSupplementalIndex(supplementalsSwap);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.SwapField(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                SwapFieldsResponse response = xmlDocumentOut.OuterXml.DeserializeXML<SwapFieldsResponse>();
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(response);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// Supplemental PV Upgrade.
        /// </summary>
        /// <returns>Boolean.</returns>
        [Route("tables/{tablename}/tabletype/{type:int}/powerview")]
        [HttpPost]
        public IActionResult SupplementalPVUpgrade()
        {
            try
            {
                XmlDocument xmlDocumentOut = new XmlDocument();
                bool isSuccess = false;
                string successMessage = string.Empty;
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                string tablename = (string)this.Request.RouteValues["tablename"];
                string tableId = this.Request.RouteValues["type"].ToString();
                string supplementalXml = this.configKeys.GetValue<string>("FileDirectory:SupplementalXml");
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), supplementalXml, "SupplementalUpgradeList.xml");
                XmlDocument xmlTemplate = RequestParmaHelper.InputForPVUpgradeSupplementals(tablename, tableId, filePath);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                isSuccess = tableManagerAdaptor.SaveField_PVUpgrade(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                if (isSuccess)
                {
                    successMessage = "Success";
                }

                SuccessResponse response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = successMessage }, Document = string.Empty };
                return this.Ok(response);

                // AppHelper.ClearUXSettings("supplementaldefinition");
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// Create Table.
        /// </summary>
        /// <param name="tableParams">Table Params.</param>
        /// <returns>Success Response.</returns>
        [Route("tabletype/{type:int}/indexes", Name = "CreateTable")]
        [HttpPost]
        public IActionResult CreateTable([FromBody] AdminTrackingParams tableParams)
        {
            try
            {
                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                string tableId = this.Request.RouteValues["type"].ToString();
                XmlDocument xmlTemplate = RequestParmaHelper.InputForNewTable(tableParams, tableId);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.CreateTable(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                SuccessResponse response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };
                return this.Ok(response);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }

        /// <summary>
        /// AdministrativeTable.
        /// </summary>
        /// <returns>SuccessResponse.</returns>
        [Route("")]
        [HttpDelete]
        public IActionResult AdministrativeTable()
        {
            try
            {
                string tableName = this.Request.Query.TryGetValue("UserTable", out StringValues usrTable) ? Convert.ToString(usrTable.ToString()) : string.Empty;
                string systemTable = this.Request.Query.TryGetValue("SystemTable", out StringValues sysTable) ? Convert.ToString(sysTable.ToString()) : string.Empty;
                if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(systemTable))
                {
                    return this.Ok(new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Invalid Request" } });
                }

                XmlDocument xmlDocumentOut = new XmlDocument();
                BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                XmlDocument xmlTemplate = RequestParmaHelper.InputForRemoveTable(tableName, systemTable);
                TableManagerAdaptor tableManagerAdaptor = new TableManagerAdaptor();
                tableManagerAdaptor.SetSecurityInfo(objUserLogin, this.ClientId, this.configKeys, this.connectionStringKeys);
                tableManagerAdaptor.DeleteTable(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors);
                SuccessResponse response = new SuccessResponse() { MsgStatus = new MsgStatus() { MsgStatusCd = "Success" }, Document = string.Empty };
                if (this.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = this.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }

                return this.Ok(response);
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
        }
    }
}