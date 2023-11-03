using Claims.Application;
using Claims.Common;
using Claims.DataModel;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Xml;

namespace Claims.Infrastructure
{
    /// <summary>
    /// Delegate defines the method signature that business service entry-point methods are expected to follow.
    /// </summary>
    public delegate bool BusinessAdaptorMethod(RequestData request, ref BusinessAdaptorErrors errOut, ILogger logger);

    /// <summary>
    /// Delegate defination to load initial data.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="errOut">The error out.</param>
    /// <param name="logger">The logger.</param>
    /// <returns></returns>
    public delegate bool LoadRequestDataMethod(RequestData request, ref BusinessAdaptorErrors errOut, ILogger logger);

    /// <summary>
    /// Form data adaptor.
    /// </summary>
    /// <seealso cref="Claims.Infrastructure.BusinessAdaptorBase" />
    public class FormDataAdaptor : BusinessAdaptorBase
    {
        internal BusinessAdaptorErrors m_err = null;

        /// <summary>
        /// The request data
        /// </summary>
        internal RequestData requestData = default;

        /// <summary>
        /// The _mapping
        /// </summary>
        static readonly Dictionary<string, FormMappingCacheRecord> _mappings = new();

        /// <summary>
        /// The language code
        /// </summary>
        private string languageCode = string.Empty;

        /// <summary>
        /// The m DMF
        /// </summary>
        private DataModelFactory m_dmf = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="FormDataAdaptor"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public FormDataAdaptor(string connectionString)
        {
            this.DSNConnectionString = connectionString;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FormDataAdaptor"/> class.
        /// </summary>
        public FormDataAdaptor()
        {
            this.m_err = new BusinessAdaptorErrors(base.ClientId);
        }

        /// <summary>
        /// Gets or sets the DSN connection string.
        /// </summary>
        /// <value>
        /// The DSN connection string.
        /// </value>
        public string DSNConnectionString { get; set; }

        /// <summary>
        /// Gets or sets the factory.
        /// </summary>
        /// <value>
        /// The factory.
        /// </value>
        internal DataModelFactory Factory
        {
            get
            {
                this.requestData.SysExData.TryGetMember("IsDataCollection", out object isDataCollection);
                this.requestData.SysExData.TryGetMember("DataCollectionName", out object dataCollectionName);
                this.requestData.SysExData.TryGetMember("IsRequestFromApprover", out object isRequestFromApprover);
                m_dmf ??= new DataModelFactory(base.UserLogin, base.ClientId, Conversion.ConvertObjToBool(isDataCollection, this.ClientId), Conversion.ConvertObjToStr(dataCollectionName), Conversion.ConvertObjToBool(isRequestFromApprover, this.ClientId));
                return m_dmf;
            }
            set { m_dmf = value; }
        }

        /// <summary>
        /// Gets the mappings.
        /// </summary>
        /// <value>
        /// The mappings.
        /// </value>
        private Dictionary<string, FormMappingCacheRecord> Mappings
        {
            get
            {
                if (_mappings.Count == default)
                {
                    LoadMappings();
                }

                return _mappings;
            }
        }

        /// <summary>
        /// Loads the request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="errOut">The error out.</param>
        /// <returns></returns>
        public bool LoadRequestData(RequestData requestData, ref BusinessAdaptorErrors errOut, ILogger logger)
        {
            try
            {
                this.requestData = requestData;
                this.m_err = errOut;

                string sFormName = requestData.SysFormName.Contains('|') ? requestData.SysFormName.Split('|')[0] : requestData.SysFormName;
                FormBase objFormBase = GetFormImplementation(sFormName, this);

                if (objFormBase is DataEntryFormBase objDEForm)
                {
                    objDEForm.ClientId = base.ClientId;
                    UpdateRequestData(objDEForm);
                }
            }
            catch (RecordNotFoundException excep)
            {
                HandleException(excep, BusinessAdaptorErrorType.RecordNotFound, logger);
            }
            catch (Exception e)
            {
                HandleException(e, BusinessAdaptorErrorType.Error, logger);
            }

            FilterAndProcessErrors(logger);

            return true;
        }

        /// <summary>
        /// Navigates the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        /// <param name="errOut">The error out.</param>
        /// <returns></returns>
        public bool Navigate(RequestData requestData, ref BusinessAdaptorErrors errOut, ILogger logger)
        {
            try
            {
                this.requestData = requestData;
                bool isNewForm = requestData.SysFormId <= 0;
                this.m_err = errOut;
                InitializeReadOnlyNodes();
                FormBase objFormBase = GetFormBaseInstance();
                languageCode = Convert.ToString(objFormBase.Adaptor.LangCode);
                objFormBase.Init();
                objFormBase.SecurityId = requestData.SysSid;

                if (objFormBase is AdminTrackingForm objAdmForm)
                {
                    SetupAdminTrackingForm(objAdmForm, logger);
                }
                else if (objFormBase is DataEntryFormBase objDEForm)
                {
                    SetupDataEntryForm(objDEForm, logger);
                }

                if (objFormBase is ListFormBase objListForm)
                {
                    SetupListForm(objListForm, logger);
                }

                UpdateZapatecGridData(objFormBase);
                logger.LogInformation("Update the zapatec Grid Data method");
                UpdateSysFormId(objFormBase, isNewForm);
                logger.LogInformation("Update the sys form id method");
                StoreRequestDataProperties(objFormBase);
                logger.LogInformation("Update the store request data method");
                SetReadOnlyNodesBasedOnPermission(objFormBase, isNewForm);
                logger.LogInformation("Update Set Readonly Nodes Based on Permission method");
                UpdateRequestDataNodes(objFormBase);
                logger.LogInformation("Update Request Data Nodes method");
                UpdateRequestDataErrorNode(objFormBase);
                logger.LogInformation("Update Request Data Error method");

                return true;
            }
            catch (RecordNotFoundException excep)
            {
                HandleException(excep, BusinessAdaptorErrorType.RecordNotFound, logger);
            }
            catch (Exception e)
            {
                HandleException(e, BusinessAdaptorErrorType.Error, logger);
            }

            FilterAndProcessErrors(logger);
            return false;
        }

        private void UpdateRequestDataErrorNode(FormBase objFormBase)
        {
            bool ErrorMessage = false;
            foreach (BusinessAdaptorError error in objFormBase.Errors)
            {
                ApiMessage message = new ()
                {
                    Message = GetErrorMessage(error)
                };

                bool isPermissionError = (error is not null) && !string.IsNullOrEmpty(error.ErrorCode) && error.ErrorCode.Equals("LimitError", StringComparison.InvariantCultureIgnoreCase);

                switch (error?.ErrorType)
                {
                    case BusinessAdaptorErrorType.IgnoreErrorMessage:
                        message.Type = MessageType.IGNORERROR;
                        break;
                    case BusinessAdaptorErrorType.Message:
                        message.Type = MessageType.INFO;
                        break;
                    case BusinessAdaptorErrorType.Warning:
                        message.Type = MessageType.WARNING;
                        break;
                    case BusinessAdaptorErrorType.RecordNotFound:
                        message.Type = MessageType.RECORDNOTFOUND;
                        break;
                    default:
                        message.ErrorCode = isPermissionError ? ErrorSubType.PermissionError : ErrorSubType.None;
                        message.Type = MessageType.ERROR;
                        ErrorMessage = true;
                        break;
                }

                this.requestData.Errors.Add(message);
            }

            if (ErrorMessage)
            {
                this.requestData.Errors = this.requestData.Errors.Where((x) => x.Type.Equals(MessageType.ERROR)).ToList();
            }
        }

        private static string GetErrorMessage(BusinessAdaptorError error)
        {
            if (error.OException is not null)
            {
                return error.OException.Message;
            }

            return (!string.IsNullOrEmpty(error.ErrorDescription) ? error.ErrorDescription : string.Empty);
        }

        /// <summary>
        /// Updates the zapatec grid data.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        private static void UpdateZapatecGridData(DataEntryFormBase objForm)
        {
            ArrayList singleRow = null;
            if (objForm?.Data?.GetType().GetProperty("Supplementals") != null)
            {
                Supplementals objSupps = (objForm.Data.GetProperty("Supplementals") as Supplementals);
                XmlDocument oXMLDoc = objSupps.ViewXml;
                XmlNodeList oNodeList = oXMLDoc.SelectNodes("//control[@type='ZapatecGrid']");
                int iCounter = 0;
                foreach (XmlNode oNode in oNodeList)
                {
                    string sGridXML = oNode.Attributes["gridXML"].Value;
                    string sId = oNode.Attributes["name"].Value;
                    singleRow = new ArrayList();
                    objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                    objForm.AddElementToList(ref singleRow, "id", sId + "_zapatecgridxml");
                    objForm.AddElementToList(ref singleRow, "NewControl", "true");
                    objForm.AddElementToList(ref singleRow, "Text", sGridXML);
                    objForm.ModifiedControls.Add(singleRow);

                    if (iCounter == 0)
                    {
                        string sMinRows = oNode.Attributes["minRows"].Value;
                        string sMaxRows = oNode.Attributes["maxRows"].Value;
                        iCounter++;
                        singleRow = new ArrayList();
                        objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                        objForm.AddElementToList(ref singleRow, "id", "zapatecminrows");
                        objForm.AddElementToList(ref singleRow, "NewControl", "true");
                        objForm.AddElementToList(ref singleRow, "Text", sMinRows);
                        objForm.ModifiedControls.Add(singleRow);
                        singleRow = new ArrayList();
                        objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                        objForm.AddElementToList(ref singleRow, "id", "zapatecmaxrows");
                        objForm.AddElementToList(ref singleRow, "NewControl", "true");
                        objForm.AddElementToList(ref singleRow, "Text", sMaxRows);
                        objForm.ModifiedControls.Add(singleRow);
                    }
                }

                XmlNodeList oNodeHistList = oXMLDoc.SelectNodes("//control[@type='ZapatecHistoryGrid']");
                foreach (XmlNode oNode in oNodeHistList)
                {
                    string sGridXML = oNode.Attributes["gridXML"].Value;
                    string sId = oNode.Attributes["name"].Value;
                    singleRow = new ArrayList();
                    objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                    objForm.AddElementToList(ref singleRow, "id", sId + "_zapatecgridxml");
                    objForm.AddElementToList(ref singleRow, "NewControl", "true");
                    objForm.AddElementToList(ref singleRow, "Text", sGridXML);
                    objForm.ModifiedControls.Add(singleRow);
                }
            }

        }

        /// <summary>
        /// Updates the zapatec grid data.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        private static void UpdateZapatecGridData(FormBase objFormBase)
        {
            if (objFormBase is AdminTrackingForm objAdmForm)
            {
                UpdateZapatecGridDataAdmin(objAdmForm);
            }
            else if (objFormBase is DataEntryFormBase objDEForm)
            {
                UpdateZapatecGridData(objDEForm);
            }
        }

        /// <summary>
        /// Updates the zapatec grid data admin.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        static void UpdateZapatecGridDataAdmin(AdminTrackingForm objForm)
        {
            ArrayList singleRow = null;
            if (objForm != null && objForm.AdmTable != null && objForm.AdmTable.ViewXml != null)
            {
                XmlDocument oXMLDoc = objForm.AdmTable.ViewXml;
                XmlNodeList oNodeList = oXMLDoc.SelectNodes("//control[@type='ZapatecGrid']");
                int iCounter = 0;
                foreach (XmlNode oNode in oNodeList)
                {
                    string sGridXML = oNode.Attributes["gridXML"].Value;
                    string sId = oNode.Attributes["name"].Value;

                    singleRow = new ArrayList();
                    objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                    objForm.AddElementToList(ref singleRow, "id", sId + "_zapatecgridxml");
                    objForm.AddElementToList(ref singleRow, "NewControl", "true");
                    objForm.AddElementToList(ref singleRow, "Text", sGridXML);
                    objForm.ModifiedControls.Add(singleRow);

                    if (iCounter == 0)
                    {
                        string sMinRows = oNode.Attributes["minRows"].Value;
                        string sMaxRows = oNode.Attributes["maxRows"].Value;
                        iCounter++;

                        singleRow = new ArrayList();
                        objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                        objForm.AddElementToList(ref singleRow, "id", "zapatecminrows");
                        objForm.AddElementToList(ref singleRow, "NewControl", "true");
                        objForm.AddElementToList(ref singleRow, "Text", sMinRows);
                        objForm.ModifiedControls.Add(singleRow);

                        singleRow = new ArrayList();
                        objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                        objForm.AddElementToList(ref singleRow, "id", "zapatecmaxrows");
                        objForm.AddElementToList(ref singleRow, "NewControl", "true");
                        objForm.AddElementToList(ref singleRow, "Text", sMaxRows);
                        objForm.ModifiedControls.Add(singleRow);
                    }
                }

                XmlNodeList oNodeHistList = oXMLDoc.SelectNodes("//control[@type='ZapatecHistoryGrid']");
                foreach (XmlNode oNode in oNodeHistList)
                {
                    string sGridXML = oNode.Attributes["gridXML"].Value;
                    string sId = oNode.Attributes["name"].Value;

                    singleRow = new ArrayList();
                    objForm.AddElementToList(ref singleRow, "ControlType", ModifiedControlType.Hidden.ToString());
                    objForm.AddElementToList(ref singleRow, "id", sId + "_zapatecgridxml");
                    objForm.AddElementToList(ref singleRow, "NewControl", "true");
                    objForm.AddElementToList(ref singleRow, "Text", sGridXML);
                    objForm.ModifiedControls.Add(singleRow);
                }
            }
        }

        /// <summary>
        /// Filters the and process errors.
        /// </summary>
        private void FilterAndProcessErrors(ILogger logger)
        {
            bool hasErrorMessage = false;
            foreach (BusinessAdaptorError error in this.m_err)
            {
                ApiMessage message = new()
                {
                    Message = error.OException?.Message ?? (!string.IsNullOrEmpty(error.ErrorDescription) ? error.ErrorDescription : string.Empty)
                };

                if (!string.IsNullOrEmpty(error.ErrorCode) && error.ErrorCode.Equals("LimitError", StringComparison.InvariantCultureIgnoreCase))
                {
                    message.ErrorCode = ErrorSubType.PermissionError;
                }

                switch (error.ErrorType)
                {
                    case BusinessAdaptorErrorType.IgnoreErrorMessage:
                        message.Type = MessageType.IGNORERROR;
                        break;
                    case BusinessAdaptorErrorType.Message:
                        message.Type = MessageType.INFO;
                        logger.LogInformation("{information}", message.Message);
                        break;
                    case BusinessAdaptorErrorType.Warning:
                        message.Type = MessageType.WARNING;
                        logger.LogWarning("{warning}", message.Message);
                        break;
                    case BusinessAdaptorErrorType.RecordNotFound:
                        message.Type = MessageType.RECORDNOTFOUND;
                        logger.LogError("{error}", message.Message);
                        break;
                    default:
                        message.Type = MessageType.ERROR;
                        hasErrorMessage = true;
                        logger.LogError("{error}", message.Message);
                        break;
                }

                this.requestData.Errors.Add(message);
            }

            if (hasErrorMessage)
            {
                this.requestData.Errors = this.requestData.Errors.Where((x) => x.Type.Equals(MessageType.ERROR)).ToList();
            }
        }

        /// <summary>
        /// Gets the form base instance.
        /// </summary>
        /// <returns></returns>
        private FormBase GetFormBaseInstance()
        {
            string sFormName = requestData.SysFormName.Contains('|') ? requestData.SysFormName.Split('|')[0] : requestData.SysFormName;
            return GetFormImplementation(sFormName, this);
        }

        /// <summary>
        /// Gets the form implementation.
        /// </summary>
        /// <param name="formName">Name of the form.</param>
        /// <returns>The form implementation.</returns>
        private FormBase GetFormImplementation(string formName, FormDataAdaptor formDataAdaptor)
        {
            object[] constructorParams = { formDataAdaptor };
            Type t;
            if (Mappings.TryGetValue(formName, out FormMappingCacheRecord value))
            {
                FormMappingCacheRecord mapping = value;
                Assembly a = AssemblyLoadContext.Default.LoadFromAssemblyPath(AppDomain.CurrentDomain.BaseDirectory + mapping.Assembly);
                if (a == null)
                {
                    return null;
                }
                // Get the type of the class
                t = a.GetType(mapping.TypeName, true, true);
                if (t == null)
                {
                    return null;
                }
            }
            else
            {
                t = Type.GetType(string.Format("Claims.Infrastructure.{0}Form", formName), true, true);
            }

            return (FormBase)Activator.CreateInstance(t, constructorParams);
        }

        /// <summary>
        /// Handles the exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="errorType">Type of the error.</param>
        /// <param name="logger">The logger.</param>
        private void HandleException(Exception exception, BusinessAdaptorErrorType errorType, ILogger logger)
        {
            string errorMessage = exception.Message;

            if (errorType == BusinessAdaptorErrorType.Error)
            {
                errorMessage = string.Format(Globalization.GetString("Permission.FullPermissionMsg", base.ClientId, languageCode), exception.Message);
            }

            m_err.Add(Globalization.GetString("PermissionFailure", base.ClientId, languageCode), errorMessage, errorType);

            Exception innerException = exception.InnerException;
            while (innerException != null)
            {
                logger.LogError(innerException, "{error}", errorMessage);
                innerException = innerException.InnerException;
            }
        }

        /// <summary>
        /// Imports the tool migration.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        private void ImportToolMigration(DataEntryFormBase objForm)
        {
            if (objForm.IsImportTool)
            {
                objForm.Data.Context.IsImportToolMigration = true;
                objForm.Data.ByPassScriptEditor = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("ByPassScriptEditor"), base.ClientId);
                objForm.Data.IsMigrationImport = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("MigrationImport"), base.ClientId);
                objForm.Data.ByPassPolicyactivityLogimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                objForm.Data.ByPassFasLogForimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                objForm.Data.ByPassClaimActivityLogimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                Type typeDest = objForm.Data.GetType();
                bool bDefaultDatetimeandUser = false;
                PropertyInfo targetProperty = typeDest.GetProperty("AddedByUser");
                if (targetProperty != null)
                {
                    this.requestData.SysExData.TryGetMember("ToolAddedByUser", out object outresult);
                    if (string.IsNullOrEmpty(Conversion.ConvertObjToStr(outresult)))
                    {
                        bDefaultDatetimeandUser = false;
                    }
                    else
                    {
                        targetProperty.SetValue(objForm.Data, Conversion.ConvertObjToStr(outresult), null);
                        bDefaultDatetimeandUser = true;
                    }
                }

                targetProperty = typeDest.GetProperty("UpdatedByUser");
                if (targetProperty != null)
                {
                    this.requestData.SysExData.TryGetMember("ToolUpdatedByUser", out object outresult);
                    if (string.IsNullOrEmpty(Conversion.ConvertObjToStr(outresult)))
                    {
                        bDefaultDatetimeandUser = false;
                    }
                    else
                    {
                        targetProperty.SetValue(objForm.Data, Conversion.ConvertObjToStr(outresult), null);
                        bDefaultDatetimeandUser = true;
                    }
                }

                objForm.Data.DefaultDateTimeAndUser = !bDefaultDatetimeandUser;
                targetProperty = typeDest.GetProperty("DttmRcdLastUpd");
                targetProperty?.SetValue(objForm.Data, Common.Conversion.ToDbDateTime(DateTime.Now), null);

                targetProperty = typeDest.GetProperty("DttmRcdAdded");
                targetProperty?.SetValue(objForm.Data, Common.Conversion.ToDbDateTime(DateTime.Now), null);
            }
        }

        /// <summary>
        /// Initializes the read only nodes.
        /// </summary>
        private void InitializeReadOnlyNodes()
        {
            this.requestData.SysReadOnlyNodes ??= new List<string>();
        }

        /// <summary>
        /// Loads the mappings.
        /// </summary>
        private void LoadMappings()
        {
            List<FormMappingCacheRecord> formMappings = new();
            this.UserLogin.Configuration.GetSection("Extensibility").Bind(formMappings);
            formMappings.ForEach(formMapping =>
            {
                _mappings.Add(formMapping.BaseFormName, formMapping);
            });
        }

        /// <summary>
        /// Navs the adm.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="logger"> logger.</param>
        private void NavAdm(AdminTrackingForm objForm, ILogger logger)
        {
            ViewModel viewModel = this.requestData.ViewModel;
            object viewModelObject = viewModel as object;
            switch (this.requestData.SysCmd)
            {
                case -1:
                    objForm.AddNew();
                    break;
                case 0:
                    objForm.MoveTo(Convert.ToInt32(requestData.SysFormId));
                    break;
                case 1:
                    objForm.MoveFirst();
                    break;
                case 9:
                case 5:
                    if (this.requestData.SysFormId > 0)
                    {
                        objForm.AdmTable.MoveTo(this.requestData.SysFormId);
                    }

                    objForm.UpdateObject();
                    //if (bIsValid)
                    objForm.Save();

                    break;
                case 6:
                    objForm.MoveTo(Convert.ToInt32(this.requestData.SysFormId));
                    objForm.Delete();
                    break;
                case (int)EnumSystemCmd.PostBack:
                    MapDtoToDataModel.PopulateAdminTrackingDataModelObject(viewModelObject, objForm.AdmTable, objForm.Adaptor.Factory, HostEnvironment);
                    objForm.UpdateObject();
                    objForm.UpdateForm();
                    break;
            }

            (viewModelObject as ViewModel).Supplementals?.Clear();

            MapDataModelToDto.PopulateModelObject(objForm.AdmTable, ref viewModelObject, objForm.Adaptor.Factory, objForm.ClassName, hostEnvironment: HostEnvironment);
            objForm.Adaptor.requestData.SysExData.TrySetMember("SysFormIdName", objForm.AdmTable.SysUXFormIdName);
            objForm.Adaptor.requestData.ViewModel = viewModel;
            logger.LogInformation("mapDataModelToDto executed from NavAdm");
        }

        /// <summary>
        /// Navs the data entry.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="logger"> logger.</param>
        /// <returns></returns>
        private void NavDataEntry(DataEntryFormBase objForm, ILogger logger)
        {
            ViewModel viewModel = this.requestData.ViewModel;
            object viewModelObject = viewModel as object;
            switch (this.requestData.SysCmd)
            {
                case -1:
                    objForm.AddNew();
                    break;
                case 0:
                    objForm.MoveTo(Convert.ToInt32(requestData.SysFormId));
                    break;
                case 1:
                    objForm.MoveFirst();
                    break;
                case 9:
                case 5:
                    if (this.requestData.SysFormId > 0)
                    {
                        objForm.Data.MoveTo(this.requestData.SysFormId);
                    }

                    ProcessChildrenRecursive(objForm, viewModelObject);

                    // We want to set ismigration import to true when isimportTool is true. If isimport is false, then the value of ismigrationimport should be retained and not changed.
                    ImportToolMigration(objForm);
                    objForm.UpdateObject();
                    objForm.Save();
                    break;
                case 6:
                    objForm.MoveTo(Convert.ToInt32(this.requestData.SysFormId));
                    objForm.Delete();
                    break;
                case (int)EnumSystemCmd.PostBack:
                    if (this.requestData.SysFormId > 0)
                    {
                        objForm.Data.MoveTo(this.requestData.SysFormId);
                    }

                    MapDtoToDataModel.PopulateDataModelObject(viewModelObject, objForm.Data, objForm.Adaptor.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
                    objForm.UpdateObject();
                    objForm.UpdateForm();
                    break;
            }

            (viewModelObject as ViewModel).Supplementals?.Clear();

            MapDataModelToDto.PopulateModelObject(objForm.Data, ref viewModelObject, objForm.Adaptor.Factory, objForm.ClassName, serializationConfig: this.requestData.SysSerializationConfig, optimisticLockFields: this.requestData.SysOptimisticLockfields, hostEnvironment: HostEnvironment);
            logger.LogInformation("MapDataModelToDTO executed from NavDataEntry");
            objForm.Adaptor.requestData.SysExData.TrySetMember("SysFormIdName", objForm.Data.SysUXFormIdName);
            objForm.Adaptor.requestData.ViewModel = viewModel;
        }

        /// <summary>
        /// Navs the list.
        /// </summary>
        /// <param name="objListForm">The object list form.</param>
        private void NavList(ListFormBase objListForm, ILogger logger)
        {
            ViewModel viewModel = this.requestData.ViewModel;
            object viewModelObject = viewModel as object;
            MapDataModelToDto.PopulateModelListObject(objListForm.DataList, ref viewModelObject, objListForm.Adaptor.Factory, serializationConfig: this.requestData.SysSerializationConfig, optimisticLockFields: this.requestData.SysOptimisticLockfields, hostEnvironment: HostEnvironment);
            objListForm.Adaptor.requestData.ViewModel = viewModel;
            logger.LogInformation("Nav list method and map data model dto executed");
        }

        /// <summary>
        /// Processes the child collection.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="childCollection">The child collection.</param>
        private void ProcessChildCollection(DataEntryFormBase objForm, Dictionary<string, object> childCollection)
        {
            foreach (var childList in childCollection)
            {
                PropertyInfo targetProperty = objForm.Data.GetType().GetProperty(childList.Key);
                DataCollection targetValue = (DataCollection)targetProperty.GetValue(objForm.Data, null);

                foreach (var child in (IList)childList.Value)
                {
                    ProcessSingleChild(objForm, targetValue, child);
                }
            }
        }

        /// <summary>
        /// Processes the children collection.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="children">The children.</param>
        private void ProcessChildrenCollection(DataEntryFormBase objForm, List<Dictionary<string, object>> children)
        {
            if (children == null)
                return;

            foreach (var childrenCollection in children)
            {
                ProcessChildCollection(objForm, childrenCollection);
            }
        }

        /// <summary>
        /// Processes the children recursive.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="viewModelObject">The view model object.</param>
        private void ProcessChildrenRecursive(DataEntryFormBase objForm, object viewModelObject)
        {
            MapDtoToDataModel.PopulateDataModelObject(viewModelObject, objForm.Data, this.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
            HelperObject helperObject = new(this.Factory, null, this.requestData.SysOptimisticLockfields, this.UserLogin.HostEnvironment);
            if (viewModelObject.GetType().GetProperty("Children") is not null)
            {
                List<Dictionary<string, object>> children = MapDtoToDataModel.PopulateChildren(viewModelObject, objForm.Data, helperObject, objForm.Data.GetType(), "Children", viewModelObject.GetType().GetProperty("Children"));
                ProcessChildrenCollection(objForm, children);
            }
        }

        /// <summary>
        /// Processes the single child.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <param name="targetValue">The target value.</param>
        /// <param name="child">The child.</param>
        /// <exception cref="Claims.ExceptionTypes.RMAppException"></exception>
        private void ProcessSingleChild(DataEntryFormBase objForm, DataCollection targetValue, object child)
        {
            string formName = child.GetType().Name;
            if (formName == "Claim")
            {
                formName += ((Application.Claim)child).LineOfBusCode.ShortCode;
            }

            FormDataAdaptor formDataAdaptor = new();
            formDataAdaptor.SetSecurityInfo(this.UserLogin);
            formDataAdaptor.Factory = objForm.Adaptor.Factory;
            RequestData request = new(false, ClientId)
            {
                ViewModel = child as ViewModel,
                SysFormPForm = objForm.Data.GetType().Name
            };
            formDataAdaptor.requestData = request;
            DataEntryFormBase dataEntryFormBase = GetFormImplementation(formName, formDataAdaptor) as DataEntryFormBase;
            dataEntryFormBase.Init();
            dataEntryFormBase.IsChildren = true;
            dataEntryFormBase.Data.Parent = objForm.Data;
            dataEntryFormBase.SetParent();
            int operationType = GetOperationType(request.ViewModel.Action ?? string.Empty);
            if (operationType == default)
            {
                return;
            }
            bool isOperationAllowed = MapDataModelToDto.UserHasPermission(objForm.Data, new HelperObject(this.Factory, null, this.requestData.SysOptimisticLockfields, this.UserLogin.HostEnvironment), targetValue, dataEntryFormBase.Data, operationType);
            if (!isOperationAllowed)
            {
                throw new RMAppException("User Permission Error.");
            }

            if (request.ViewModel.Action.Equals("update", StringComparison.InvariantCultureIgnoreCase) || request.ViewModel.Action.Equals("delete", StringComparison.InvariantCultureIgnoreCase))
            {
                string keyProperty = dataEntryFormBase.Data.FieldNameToProperty(dataEntryFormBase.Data.KeyFieldName);
                int keyValue = (int)child.GetType().GetProperty(keyProperty).GetValue(child, null);
                if (request.ViewModel.Action.Equals("update", StringComparison.InvariantCultureIgnoreCase))
                {
                    dataEntryFormBase.Data = targetValue[keyValue];
                }
                else
                {
                    if (targetValue.ContainsKey(keyValue))
                    {
                        targetValue.Remove(keyValue);
                    }
                    return;
                }
            }

            MapDtoToDataModel.PopulateDataModelObject(child, dataEntryFormBase.Data, dataEntryFormBase.Adaptor.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
            
            dataEntryFormBase.UpdateObject();
            bool cancel = false;
            dataEntryFormBase.BeforeSave(ref cancel);
            dataEntryFormBase.Validate();
            dataEntryFormBase.AfterValidate();
            if (dataEntryFormBase.Errors.Count > 0)
            {
                throw new RMAppException(dataEntryFormBase.Errors[0].ErrorDescription);
            }

            // Recursively process children of the current child
            if (child.GetType().GetProperty("Children") is not null)
            {
                List<Dictionary<string, object>> childChildren = MapDtoToDataModel.PopulateChildren(child, dataEntryFormBase.Data, new HelperObject(this.Factory, null, this.requestData.SysOptimisticLockfields, this.UserLogin.HostEnvironment), dataEntryFormBase.Data.GetType(), "Children", child.GetType().GetProperty("Children"));
                ProcessChildrenCollection(dataEntryFormBase, childChildren);
            }

            if (request.ViewModel.Action.Equals("add", StringComparison.InvariantCultureIgnoreCase))
            {
                targetValue.Add(dataEntryFormBase.Data);
            }
        }

        private static int GetOperationType(string action)
        {
            return action.ToLower() switch
            {
                "view" => 1,
                "update" => 2,
                "add" => 3,
                "delete" => 4,
                _ => 0,
            };
        }

        /// <summary>
        /// Sets the read only nodes based on permission.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        /// <param name="isNewForm">if set to <c>true</c> [is new form].</param>
        private void SetReadOnlyNodesBasedOnPermission(FormBase objFormBase, bool isNewForm)
        {
            if (isNewForm)
            {
                SetReadOnlyNodesForNewForm(objFormBase);
            }
            else
            {
                SetReadOnlyNodesForExistingForm(objFormBase);
            }
        }

        /// <summary>
        /// Sets the read only nodes for existing form.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        private void SetReadOnlyNodesForExistingForm(FormBase objFormBase)
        {
            bool isUpdateAllowed = this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_UPDATE);
            bool isUpdateAllowedSupp = this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_UPDATE);

            if ((!isUpdateAllowed && !isUpdateAllowedSupp) && requestData.SysFormId > 0)
            {
                objFormBase.AddReadOnlyNode("readOnlyPage");
            }
            else
            {
                if (!isUpdateAllowed)
                {
                    objFormBase.AddReadOnlyNode("readOnlyPageExceptSupp");
                }
                else if (!isUpdateAllowedSupp)
                {
                    objFormBase.AddReadOnlyNode("readOnlyPageForSupp");
                }
            }
        }

        /// <summary>
        /// Sets the read only nodes for new form.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        private void SetReadOnlyNodesForNewForm(FormBase objFormBase)
        {
            bool isCreateAllowed = this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_CREATE);
            bool isCreateAllowedSupp = this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_CREATE);

            if (!isCreateAllowed && !isCreateAllowedSupp)
            {
                objFormBase.AddReadOnlyNode("readOnlyPage");
            }
            else
            {
                if (!isCreateAllowed)
                {
                    objFormBase.AddReadOnlyNode("readOnlyPageExceptSupp");
                }
                else if (!isCreateAllowedSupp)
                {
                    objFormBase.AddReadOnlyNode("readOnlyPageForSupp");
                }
            }
        }

        /// <summary>
        /// Setups the admin tracking form.
        /// </summary>
        /// <param name="objAdmForm">The object adm form.</param>
        private void SetupAdminTrackingForm(AdminTrackingForm objAdmForm, ILogger logger)
        {
            objAdmForm.ClientId = base.ClientId;
            NavAdm(objAdmForm, logger);
        }

        /// <summary>
        /// Setups the data entry form.
        /// </summary>
        /// <param name="objDEForm">The object de form.</param>
        /// <param name="logger">logger.</param>
        private void SetupDataEntryForm(DataEntryFormBase objDEForm, ILogger logger)
        {
            objDEForm.ClientId = base.ClientId;
            NavDataEntry(objDEForm, logger);
        }

        /// <summary>
        /// Setups the list form.
        /// </summary>
        /// <param name="objListForm">The object list form.</param>
        /// <param name="logger">Logger.</param>
        private void SetupListForm(ListFormBase objListForm, ILogger logger)
        {
            NavList(objListForm, logger);
        }

        /// <summary>
        /// Stores the request data properties.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        private void StoreRequestDataProperties(FormBase objFormBase)
        {
            objFormBase.StoreModifiedControls();
            requestData.SysKilledNodes = string.Join('|', objFormBase.KillNodes);
            requestData.SysReadWriteNodes = objFormBase.ReadWriteNodes;
            requestData.SysDisplayNodes = string.Join('|', objFormBase.DisplayNodes);
            requestData.SysReadOnlyFieldMarkNode = objFormBase.ReadOnlyFieldMarkNode;
            requestData.SysKillFieldMarkNode = string.Join('|', objFormBase.KillFieldMarkNodes);
            requestData.KillChildNodes = objFormBase.KillChildNodes;
            requestData.UpdateSysRequired = objFormBase.SysRequiredFields;
            requestData.ModifyControlProperties = objFormBase.ModifyControlProperty;
            requestData.RequiredForNavigation = objFormBase.RequiredForNavigation;
        }

        /// <summary>
        /// Updates the request data.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        private void UpdateRequestData(DataEntryFormBase objForm)
        {
            objForm.UpdateRequestData();
            this.requestData.Function = "FormDataAdaptor.Navigate";
        }

        /// <summary>
        /// Updates the request data nodes.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        private void UpdateRequestDataNodes(FormBase objFormBase)
        {
            requestData.SysReadOnlyNodes = objFormBase.ReadOnlyNodes;
            requestData.SysLookUpButtonReadOnlyNodes = objFormBase.LookUpButtonReadOnlyNodes;
            requestData.SysLookUpInputFieldReadOnlyNodes = objFormBase.LookUpInputFieldReadOnlyNodes;
        }

        /// <summary>
        /// Updates the system form identifier.
        /// </summary>
        /// <param name="objFormBase">The object form base.</param>
        /// <param name="isNewForm">if set to <c>true</c> [is new form].</param>
        private void UpdateSysFormId(FormBase objFormBase, bool isNewForm)
        {
            if (isNewForm && this.requestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Save))
            {
                int keyFieldValue;
                if (objFormBase is DataEntryFormBase deForm)
                {
                    keyFieldValue = deForm.Data.KeyFieldValue;
                }
                else
                {
                    keyFieldValue = objFormBase is AdminTrackingForm admForm ? admForm.AdmTable.KeyValue : -1;
                }

                this.requestData.SysFormId = keyFieldValue;
            }
        }
    }
}