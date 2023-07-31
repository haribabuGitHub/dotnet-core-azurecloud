using Claims.Application;
using Claims.Common;
using Claims.DataModel;
using Claims.ExceptionTypes;
using Claims.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Claims.Infrastructure
{
    /// <summary>
    /// Delegate defines the method signature that business service entry-point methods are expected to follow.
    /// </summary>
    public delegate bool BusinessAdaptorMethod(RequestData request, ref ResponseData response, ref BusinessAdaptorErrors errOut);

    public delegate bool LoadRequestDataMethod(RequestData request, ref BusinessAdaptorErrors errOut);

    public class FormDataAdaptor : BusinessAdaptorBase
    {
        /// <summary>
        /// The language code
        /// </summary>
        private string languageCode = string.Empty;

        /// <summary>
        /// Gets or sets the DSN connection string.
        /// </summary>
        /// <value>
        /// The DSN connection string.
        /// </value>
        public string DSNConnectionString { get; set; }

        /// <summary>
        /// The _mapping
        /// </summary>
        static Dictionary<string, FormMappingCacheRecord> _mappings = new Dictionary<string, FormMappingCacheRecord>(StringComparer.InvariantCultureIgnoreCase);

        /// <summary>
        /// Initializes the <see cref="FormDataAdaptor"/> class.
        /// </summary>
        //static FormDataAdaptor()

#pragma warning disable S125 // Sections of code should not be commented out
                            //{
                            //    RMExtensibilityCollection extensibilityCollection = RMConfigurationManager.GetRMExtensibilityForms();
                            //    if (extensibilityCollection.Count > 0)
                            //    {
                            //        FormMappingCacheRecord formMappingCacheRecord;
                            //        foreach (RMExtensibilityElement xmlMapping in extensibilityCollection)
                            //        {
                            //            formMappin]gCacheRecord = new FormMappingCacheRecord();
                            //            formMappingCacheRecord.BaseFormName = xmlMapping.BaseFormName;
                            //            formMappingCacheRecord.FormName = xmlMapping.FormName;
                            //            formMappingCacheRecord.TypeName = xmlMapping.TypeName;
                            //            formMappingCacheRecord.Assembly = xmlMapping.Assembly;

        //            _mappings.Add(formMappingCacheRecord.BaseFormName, formMappingCacheRecord);
        //        }
        //    }
        //}

        /// <summary>
        /// Initializes a new instance of the <see cref="FormDataAdaptor"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public FormDataAdaptor(string connectionString)
#pragma warning restore S125 // Sections of code should not be commented out
        {
            this.DSNConnectionString = connectionString;
        }

        public FormDataAdaptor()
        {
            this.m_err = new BusinessAdaptorErrors(base.ClientId);
        }

        /// <summary>
        /// The request data
        /// </summary>
        internal RequestData requestData = default(RequestData);

        internal BusinessAdaptorErrors m_err = null;

        /// <summary>
        /// Form Mapping Cache Record Class.
        /// </summary>
#pragma warning disable S3260 // Non-derived "private" classes and records should be "sealed"
        private class FormMappingCacheRecord
#pragma warning restore S3260 // Non-derived "private" classes and records should be "sealed"
        {
            /// <summary>
            /// Gets or sets the name of the base form.
            /// </summary>
            /// <value>
            /// The name of the base form.
            /// </value>
#pragma warning disable S1144 // Unused private types or members should be removed
            public string BaseFormName { get; set; }
#pragma warning restore S1144 // Unused private types or members should be removed

            /// <summary>
            /// Gets or sets the name of the form.
            /// </summary>
            /// <value>
            /// The name of the form.
            /// </value>
#pragma warning disable S1144 // Unused private types or members should be removed            
            public string FormName { get; set; }
#pragma warning restore S1144 // Unused private types or members should be removed

            /// <summary>
            /// Gets or sets the name of the type.
            /// </summary>
            /// <value>
            /// The name of the type.
            /// </value>
#pragma warning disable S1144 // Unused private types or members should be removed            
#pragma warning disable S3459 // Unassigned members should be removed
            public string TypeName { get; set; }
#pragma warning restore S3459 // Unassigned members should be removed
#pragma warning restore S1144 // Unused private types or members should be removed

            /// <summary>
            /// Gets or sets the assembly.
            /// </summary>
            /// <value>
            /// The assembly.
            /// </value>
#pragma warning disable S1144
#pragma warning disable S3459 // Unassigned members should be removed
            public string Assembly { get; set; }
#pragma warning restore S3459 // Unassigned members should be removed
        }
#pragma warning restore S1144
        /// <summary>
        /// Gets the form implementation.
        /// </summary>
        /// <param name="sFormName">Name of the s form.</param>
        /// <returns></returns>
#pragma warning disable CA1822 // Mark members as static
        private FormBase GetFormImplementation(string sFormName, FormDataAdaptor formDataAdaptor)
#pragma warning restore CA1822 // Mark members as static
        {
            Type t = null;
            object[] constructorParams = { formDataAdaptor };
#pragma warning disable CA1854 // Prefer the 'IDictionary.TryGetValue(TKey, out TValue)' method
            if (_mappings.ContainsKey(sFormName)) //Override with Custom Form (Matches on BaseFormName attribute)
            {
                FormMappingCacheRecord mapping = _mappings[sFormName];
#pragma warning disable S3885
                // Load the assembly
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + mapping.Assembly);   // TO DO: Hardwired to go to bin subdirectory right now. Probably needs to change.
                if (a == null)
                {
                    return null;
                }
#pragma warning restore S3885
                // Get the type of the class
                t = a.GetType(mapping.TypeName, true, true);
                if (t == null)
                {
                    return null;
                }
            }
            else
            {
                t = Type.GetType(string.Format("Claims.Infrastructure.{0}Form", sFormName), true, true);
            }
#pragma warning restore CA1854 // Prefer the 'IDictionary.TryGetValue(TKey, out TValue)' method
            return (FormBase)System.Activator.CreateInstance(t, constructorParams);
        }

        /// <summary>
        /// Navigates the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        /// <param name="errOut">The error out.</param>
        /// <returns></returns>
#pragma warning disable S3776       
        public bool Navigate(RequestData requestData, ref ResponseData responseData, ref BusinessAdaptorErrors errOut)
        {
#pragma warning restore S3776  
            try
            {
                FormBase objFormBase = null;
                string sFormName;
                this.requestData = requestData;
                bool bIsNew = requestData.SysFormId <= 0;
                this.m_err = errOut;
                this.requestData.SysReadOnlyNodes ??= new List<string>();

                sFormName = requestData.SysFormName;

#pragma warning disable CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
                if (sFormName.IndexOf('|') >= 0)
                    sFormName = sFormName.Split('|')[0];
#pragma warning restore CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
                objFormBase = GetFormImplementation(sFormName, this);

                languageCode = Convert.ToString(objFormBase.Adaptor.LangCode);
                objFormBase.Init();
                objFormBase.SecurityId = requestData.SysSid;
                AdminTrackingForm objAdmForm = objFormBase as AdminTrackingForm;

                objFormBase.SysEx = this.requestData.SysExData;
                if (objAdmForm != null)
                {
                    objAdmForm.ClientId = base.ClientId;
                    NavAdm(objAdmForm);
                }
                DataEntryFormBase objDEForm = objFormBase as DataEntryFormBase;
                if (objDEForm != null && objAdmForm == null)
                {
                    objDEForm.ClientId = base.ClientId;
                    NavDataEntry(objDEForm);
                }

                ListFormBase objListForm = objFormBase as ListFormBase;
                if (objListForm != null)
                {
                    NavList(objListForm);
                }

                if (objAdmForm == null)
                {
                    UpdateZapatecGridData(objDEForm);
                }
                else
                {
                    UpdateZapatecGridDataAdmin(objAdmForm);
                }

                if ((this.requestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Save)) && (this.requestData.SysFormId <= 0))
                {
                    if (objAdmForm == null)
                    {
                        this.requestData.SysFormId = objDEForm.objData.KeyFieldValue;
                    }
                    else
                    {
                        this.requestData.SysFormId = objAdmForm.objAdm.KeyValue;
                    }
                }
                objFormBase.StoreModifiedControls();

                StringBuilder sbNodes = new StringBuilder();
                foreach (string snode in objFormBase.KillNodes)
                {
                    if (sbNodes.Length > 0)
                        sbNodes.Append('|');
                    sbNodes.Append(snode);
                }

                requestData.SysKilledNodes = sbNodes.ToString();
                requestData.SysReadWriteNodes = objFormBase.ReadWriteNodes;
                StringBuilder sbDisplayNodes = new StringBuilder();
                foreach (string sNode in objFormBase.DisplayNodes)
                {
                    if (sbDisplayNodes.Length > 0)
                    {
                        sbDisplayNodes.Append('|');
                    }

                    sbDisplayNodes.Append(sNode);
                }

                requestData.SysDisplayNodes = sbDisplayNodes.ToString();
                requestData.SysReadOnlyFieldMarkNode = objFormBase.ReadOnlyFieldMarkNode;
                StringBuilder sbKillFieldMarkNodes = new StringBuilder();
                foreach (string sNode in objFormBase.KillFieldMarkNodes)
                {
                    if (sbKillFieldMarkNodes.Length > 0)
                    {
                        sbKillFieldMarkNodes.Append("|");
                    }

                    sbKillFieldMarkNodes.Append(sNode);
                }

                requestData.SysKillFieldMarkNode = sbKillFieldMarkNodes.ToString();
                requestData.KillChildNodes = objFormBase.KillChildNodes;
                requestData.UpdateSysRequired = objFormBase.SysRequiredFields;
                requestData.ModifyControlProperties = objFormBase.ModifyControlProperty;
                requestData.RequiredForNavigation = objFormBase.RequiredForNavigation;

                if (bIsNew)
                {
                    if (objAdmForm != null)
                    {
                        bIsNew = objAdmForm.objAdm.IsNew;
                    }

                    if (objDEForm != null && objAdmForm == null)
                    {
                        bIsNew = objDEForm.IsNew;
                    }
                }

                switch (bIsNew)
                {
                    case true:
                        if ((!this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_CREATE) && !this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_CREATE)))//Deb: MITS 32257
                        {
                            objFormBase.AddReadOnlyNode("readOnlyPage");
                        }
                        else
                        {
                            if (!this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_CREATE))//Deb: MITS 32257
                            {
                                objFormBase.AddReadOnlyNode("readOnlyPageExceptSupp");
                            }
                            else if (!this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_CREATE))
                            {
                                objFormBase.AddReadOnlyNode("readOnlyPageForSupp");
                            }
                        }
                        break;
                    default:
                        object result = null;
                        this.requestData.SysExData.TryGetMember("isTempAccess", out result);
                        if ((!this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_UPDATE) && !this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_UPDATE)) && requestData.SysFormId > 0)//Deb sSysFormId > 0 bcoz it may be -1//Deb: MITS 32257
                        {
                            objFormBase.AddReadOnlyNode("readOnlyPage");
                        }
                        else
                        {
                            if (!this.UserLogin.IsAllowedEx(objFormBase.SecurityId, FormBase.RMO_UPDATE))
                            {
                                objFormBase.AddReadOnlyNode("readOnlyPageExceptSupp");
                            }
                            else if (!this.UserLogin.IsAllowedSuppEx(objFormBase.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_UPDATE))
                            {
                                objFormBase.AddReadOnlyNode("readOnlyPageForSupp");
                            }
                        }
                        break;
                }

                requestData.SysReadOnlyNodes = objFormBase.ReadOnlyNodes;
                requestData.SysLookUpButtonReadOnlyNodes = objFormBase.LookUpButtonReadOnlyNodes;
                requestData.SysLookUpInputFieldReadOnlyNodes = objFormBase.LookUpInputFieldReadOnlyNodes;
            }
            catch (RecordNotFoundException excep)
            {
                m_err.Add(Globalization.GetString("RecordNotFound", base.ClientId, languageCode), Globalization.GetString("RecordNotFound.Message", base.ClientId, languageCode),
                    BusinessAdaptorErrorType.RecordNotFound);

                Exception oInnerExceptoin = excep;
                while (oInnerExceptoin != null)
                {
#pragma warning disable S125  
                    //ServiceLogger.LogErrors(oInnerExceptoin, base.ClientId);
                    oInnerExceptoin = oInnerExceptoin.InnerException;
#pragma warning restore S125  
                }
            }
            catch (Exception e)
            {
                m_err.Add(Globalization.GetString("PermissionFailure", base.ClientId, languageCode),
                    string.Format(Globalization.GetString("Permission.FullPermissionMsg", base.ClientId, languageCode), e.Message.ToString()),
                    BusinessAdaptorErrorType.Error);

                Exception oInnerExceptoin = e;
                while (oInnerExceptoin != null)
                {
#pragma warning disable S125 
                    //ServiceLogger.LogErrors(oInnerExceptoin, base.ClientId);
                    oInnerExceptoin = oInnerExceptoin.InnerException;
                }
            }
#pragma warning restore S125 
            bool ErrorMessage = false;
            foreach (BusinessAdaptorError error in this.m_err)
            {
                ApiMessage message = new ApiMessage();
#pragma warning disable S3358 
                message.Message = !object.ReferenceEquals(error.oException, null) ? error.oException.Message : !string.IsNullOrEmpty(error.ErrorDescription) ? error.ErrorDescription : string.Empty;
                bool isPermissionError = !string.IsNullOrEmpty(error?.ErrorCode) && error.ErrorCode.Equals("LimitError", StringComparison.InvariantCultureIgnoreCase);
#pragma warning restore S3358 
                switch (error.ErrorType)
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
#pragma warning disable S125
                //this.requestData.Errors.Add(message);
            }
            if (ErrorMessage)
            {
                //this.requestData.Errors = this.requestData.Errors.Where((x) => x.Type.Equals(MessageType.ERROR)).ToList();
            }
#pragma warning restore S125
            return true;
        }
#pragma warning disable S3776
        public bool LoadRequestData(RequestData requestData, ref BusinessAdaptorErrors errOut)
        {
#pragma warning restore S3776
            try
            {
                this.requestData = requestData;
                this.m_err = errOut;
                string sFormName = requestData.SysFormName;

                if (sFormName.Contains('|'))
                    sFormName = sFormName.Split('|')[0];
                FormBase objFormBase = GetFormImplementation(sFormName, this);
                if (objFormBase is DataEntryFormBase objDEForm)
                {
                    objDEForm.ClientId = base.ClientId;
                    UpdateRequestData(objDEForm);
                }
            }
            catch (RecordNotFoundException excep)
            {
                m_err.Add(Globalization.GetString("RecordNotFound", base.ClientId, languageCode), Globalization.GetString("RecordNotFound.Message", base.ClientId, languageCode),
                    BusinessAdaptorErrorType.RecordNotFound);

                Exception oInnerExceptoin = excep;
                while (oInnerExceptoin != null)
                {
#pragma warning disable S125 
                    //ServiceLogger.LogErrors(oInnerExceptoin, base.ClientId);
                    oInnerExceptoin = oInnerExceptoin.InnerException;
                }
            }
#pragma warning restore S125 
            catch (Exception e)
            {
                m_err.Add(Globalization.GetString("PermissionFailure", base.ClientId, languageCode),
                    string.Format(Globalization.GetString("Permission.FullPermissionMsg", base.ClientId, languageCode), e.Message.ToString()),
                    BusinessAdaptorErrorType.Error);

                Exception oInnerExceptoin = e;
                while (oInnerExceptoin != null)
                {
#pragma warning disable S125
                    //ServiceLogger.LogErrors(oInnerExceptoin, base.ClientId);
                    oInnerExceptoin = oInnerExceptoin.InnerException;
                }
            }
#pragma warning restore S125
            bool ErrorMessage = false;
            foreach (BusinessAdaptorError error in this.m_err)
            {
                ApiMessage message = new ApiMessage();
#pragma warning disable S3358                
                message.Message = !object.ReferenceEquals(error.oException, null) ? error.oException.Message : !string.IsNullOrEmpty(error.ErrorDescription) ? error.ErrorDescription : string.Empty;
                bool isPermissionError = !string.IsNullOrEmpty(error?.ErrorCode) && error.ErrorCode.Equals("LimitError", StringComparison.InvariantCultureIgnoreCase);
#pragma warning restore S3358
                switch (error.ErrorType)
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
#pragma warning disable S125
                //this.requestData.Errors.Add(message);
            }
            if (ErrorMessage)
            {
                //this.requestData.Errors = this.requestData.Errors.Where((x) => x.Type.Equals(MessageType.ERROR)).ToList();
            }

            return true;
        }
#pragma warning restore S125
        private void NavList(ListFormBase objListForm)
        {
            ViewModel viewModel = this.requestData.ViewModel;
            object viewModelObject = viewModel as object;
            MapDataModelToDto.PopulateModelListObject(objListForm.objDataList, ref viewModelObject, objListForm.Adaptor.Factory, serializationConfig: this.requestData.SysSerializationConfig, optimisticLockFields: this.requestData.SysOptimisticLockfields, hostEnvironment: HostEnvironment);
            objListForm.Adaptor.requestData.ViewModel = viewModel;
        }

        private void UpdateRequestData(DataEntryFormBase objForm)
        {
            ViewModel viewModel = this.requestData.ViewModel;
            objForm.UpdateRequestData();
            this.requestData.Function = "FormDataAdaptor.Navigate";
        }

        /// <summary>
        /// Navs the data entry.
        /// </summary>
        /// <param name="objForm">The object form.</param>
        /// <returns></returns>
#pragma warning disable S3776
        private void NavDataEntry(DataEntryFormBase objForm)
        {
#pragma warning restore S3776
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
                        objForm.objData.MoveTo(this.requestData.SysFormId);
                    }
                    MapDtoToDataModel.PopulateDataModelObject(viewModelObject, objForm.objData, this.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
                    HelperObject helperObject = new HelperObject(this.Factory, null, this.requestData.SysOptimisticLockfields, this.UserLogin.HostEnvironment);
                    List<Dictionary<string, object>> children = MapDtoToDataModel.PopulateChildren(viewModelObject, objForm.objData, helperObject, objForm.objData.GetType(), "Children", viewModelObject.GetType().GetProperty("Children"));
                    children?.ForEach(
                        childrenCollection =>
                        {
                            foreach (var childList in childrenCollection)
                            {
                                PropertyInfo targetProperty = objForm.objData.GetType().GetProperty(childList.Key);
                                DataCollection targetValue = (targetProperty.GetValue(objForm.objData, null)) as DataCollection;

                                foreach (var child in childList.Value as IList)
                                {
                                    string formName = child.GetType().Name;
                                    if (formName == "Claim")
                                    {
                                        formName += (child as Application.Claim).LineOfBusCode.ShortCode;
                                    }

                                    FormDataAdaptor formDataAdaptor = new FormDataAdaptor();
                                    formDataAdaptor.SetSecurityInfo(this.UserLogin);
                                    formDataAdaptor.Factory = objForm.Adaptor.Factory;    
                                    RequestData request = new RequestData(false, ClientId);
                                    request.ViewModel = child as ViewModel;
                                    request.SysFormPForm = objForm.objData.GetType().Name;
                                    formDataAdaptor.requestData = request;
                                    DataEntryFormBase dataEntryFormBase = GetFormImplementation(formName, formDataAdaptor) as DataEntryFormBase;
                                    dataEntryFormBase.Init();
                                    if (request.SysFormId > 0)
                                    {
                                        dataEntryFormBase.objData.MoveTo(request.SysFormId);
                                    }
                                    
                                    MapDtoToDataModel.PopulateDataModelObject(child, dataEntryFormBase.objData, dataEntryFormBase.Adaptor.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
                                    dataEntryFormBase.IsChildren = true;
                                    dataEntryFormBase.objData.Parent = objForm.objData;
                                    dataEntryFormBase.UpdateObject();
                                    bool cancel = false;
                                    dataEntryFormBase.BeforeSave(ref cancel);
                                    dataEntryFormBase.Validate();
                                    dataEntryFormBase.AfterValidate();
                                    if (dataEntryFormBase.Errors.Count > 0)
                                    {
                                        throw new RMAppException(dataEntryFormBase.Errors[0].ErrorDescription);
                                    }

                                    targetValue.Add(dataEntryFormBase.objData);
                                }
                            }
                        });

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
                        objForm.objData.MoveTo(this.requestData.SysFormId);
                    }

                    MapDtoToDataModel.PopulateDataModelObject(viewModelObject, objForm.objData, objForm.Adaptor.Factory, this.HostEnvironment, optimisticLockFields: this.requestData.SysOptimisticLockfields);
                    objForm.UpdateObject();
                    objForm.UpdateForm();
                    break;
            }

            (viewModelObject as ViewModel).Supplementals?.Clear();
#pragma warning disable S3776
#pragma warning disable S125
            //VM.Claim claimViewModel = viewModelObject as VM.Claim;
            //if (!object.ReferenceEquals(claimViewModel, null))
            //{
            //    if (!object.ReferenceEquals(claimViewModel.Jurisdictionals, null))
            //    {
            //        claimViewModel.Jurisdictionals.Clear();
            //    }

            //    if (!object.ReferenceEquals(claimViewModel.Acord, null))
            //    {
            //        claimViewModel.Acord.Clear();
            //    }
            //}

            MapDataModelToDto.PopulateModelObject(objForm.objData, ref viewModelObject, objForm.Adaptor.Factory, objForm.m_ClassName, serializationConfig: this.requestData.SysSerializationConfig, optimisticLockFields: this.requestData.SysOptimisticLockfields, hostEnvironment: HostEnvironment);
            objForm.Adaptor.requestData.SysExData.TrySetMember("SysFormIdName", objForm.objData.SysUXFormIdName);
            objForm.Adaptor.requestData.ViewModel = viewModel;
            object result;
            this.requestData.SysExData.TryGetMember("source", out result);
            if (Convert.ToString(result) == "recordsummary")
            {
                this.requestData.SysView = SerializeObject(objForm);
            }
        }
#pragma warning restore S125
#pragma warning restore S3776
        private void ImportToolMigration(DataEntryFormBase objForm)
        {
            if (objForm.IsImportTool)
            {
                objForm.objData.Context.IsImportToolMigration = true;
                objForm.objData.ByPassScriptEditor = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("ByPassScriptEditor"), base.ClientId);
                objForm.objData.IsMigrationImport = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("MigrationImport"), base.ClientId);
                objForm.objData.ByPassPolicyactivityLogimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                objForm.objData.ByPassFasLogForimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                objForm.objData.ByPassClaimActivityLogimporttool = Conversion.ConvertObjToBool(objForm.GetOptionSetForImportTool("BypassActivityLogs"), base.ClientId);
                Type typeDest = objForm.objData.GetType();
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
                        targetProperty.SetValue(objForm.objData, Conversion.ConvertObjToStr(outresult), null);
                        bDefaultDatetimeandUser = true;
                    }
                }

                targetProperty = typeDest?.GetProperty("UpdatedByUser");
                if (targetProperty != null)
                {
                    this.requestData.SysExData.TryGetMember("ToolUpdatedByUser", out object outresult);
                    if (string.IsNullOrEmpty(Conversion.ConvertObjToStr(outresult)))
                    {
                        bDefaultDatetimeandUser = false;
                    }
                    else
                    {
                        targetProperty.SetValue(objForm.objData, Conversion.ConvertObjToStr(outresult), null);
                        bDefaultDatetimeandUser = true;
                    }
                }

                objForm.objData.DefaultDateTimeAndUser = !bDefaultDatetimeandUser;
                targetProperty = typeDest?.GetProperty("DttmRcdLastUpd");
                targetProperty?.SetValue(objForm.objData, Common.Conversion.ToDbDateTime(DateTime.Now), null);

                targetProperty = typeDest?.GetProperty("DttmRcdAdded");
                targetProperty?.SetValue(objForm.objData, Common.Conversion.ToDbDateTime(DateTime.Now), null);
            }
        }

        private void NavAdm(AdminTrackingForm objForm)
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
                        objForm.objAdm.MoveTo(this.requestData.SysFormId);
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
                    MapDtoToDataModel.PopulateAdminTrackingDataModelObject(viewModelObject, objForm.objAdm, objForm.Adaptor.Factory, HostEnvironment);
                    objForm.UpdateObject();
                    objForm.UpdateForm();
                    break;
            }

            if (!object.ReferenceEquals((viewModelObject as ViewModel).Supplementals, null))
            {
                (viewModelObject as ViewModel).Supplementals.Clear();
            }

            MapDataModelToDto.PopulateModelObject(objForm.objAdm, ref viewModelObject, objForm.Adaptor.Factory, objForm.m_ClassName, hostEnvironment: HostEnvironment);
            objForm.Adaptor.requestData.SysExData.TrySetMember("SysFormIdName", objForm.objAdm.SysUXFormIdName);
            objForm.Adaptor.requestData.ViewModel = viewModel;

            object result = null;
            this.requestData.SysExData.TryGetMember("source", out result);
            if (Convert.ToString(result) == "recordsummary")
            {
                XmlDocument documentView = new XmlDocument();
                string serializationconfig = this.requestData.SysView, value = string.Empty;

                documentView.LoadXml(this.requestData.SysView);
                this.requestData.View = this.requestData.SysView;

                if (documentView.SelectSingleNode("//internal[@name='SysSerializationConfig']") != null)
                    serializationconfig = documentView.SelectSingleNode("//internal[@name='SysSerializationConfig']").InnerXml;
                if (serializationconfig != "")
                {
                    XmlDocument dom = new XmlDocument();
                    while (serializationconfig.Contains("&amp;"))
                        serializationconfig = serializationconfig.Replace("&amp;", "&");
                    serializationconfig = serializationconfig.Replace("&lt;", "<").Replace("&gt;", ">");
                    dom.LoadXml(serializationconfig);
                    value = objForm.objAdm.SerializeObject(dom);
                }
                else
                {
                    value = objForm.objAdm.SerializeObject();
                }
                this.requestData.SysView = value;
            }
        }

        private DataModelFactory m_dmf = null;

        internal DataModelFactory Factory
        {
            get
            {
                this.requestData.SysExData.TryGetMember("IsDataCollection", out object isDataCollection);
                this.requestData.SysExData.TryGetMember("DataCollectionName", out object dataCollectionName);
                this.requestData.SysExData.TryGetMember("IsRequestFromApprover", out object isRequestFromApprover);
                if (m_dmf == null)
                    m_dmf = new DataModelFactory(base.UserLogin, base.ClientId, Conversion.ConvertObjToBool(isDataCollection, this.ClientId), Conversion.ConvertObjToStr(dataCollectionName), Conversion.ConvertObjToBool(isRequestFromApprover, this.ClientId));
                return m_dmf;
            }
            set { m_dmf = value; }
        }

#pragma warning disable CA1822 // Mark members as static
        void UpdateZapatecGridData(DataEntryFormBase objForm)
#pragma warning restore CA1822 // Mark members as static
        {
            ArrayList singleRow = null;
            if (objForm != null && objForm.objData != null && objForm.objData.GetType().GetProperty("Supplementals") != null)
            {
                Supplementals objSupps = (objForm.objData.GetProperty("Supplementals") as Supplementals);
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

#pragma warning disable CA1822 // Mark members as static
        void UpdateZapatecGridDataAdmin(AdminTrackingForm objForm)
#pragma warning restore CA1822 // Mark members as static
        {
            string sMinRows = "";
            string sMaxRows = "";
            ArrayList singleRow = null;
            if (objForm != null && objForm.objAdm != null && objForm.objAdm.ViewXml != null)
            {
                XmlDocument oXMLDoc = objForm.objAdm.ViewXml;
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
                        sMinRows = oNode.Attributes["minRows"].Value;
                        sMaxRows = oNode.Attributes["maxRows"].Value;
                        iCounter = iCounter + 1;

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

        private string SerializeObject(DataEntryFormBase objForm)
        {
            XmlDocument documentView = new XmlDocument();
            string serializationconfig = this.requestData.SysView, value = string.Empty;

            documentView.LoadXml(this.requestData.SysView);
            this.requestData.View = this.requestData.SysView;

            if (documentView.SelectSingleNode("//internal[@name='SysSerializationConfig']") != null)
                serializationconfig = documentView.SelectSingleNode("//internal[@name='SysSerializationConfig']").InnerXml;

            if (!string.IsNullOrEmpty(serializationconfig))
            {
                serializationconfig = serializationconfig.Replace("&lt;", "<").Replace("&gt;", ">");
                documentView.LoadXml(serializationconfig);
                value = objForm.objData.SerializeObject(documentView);
            }
            else
            {
                value = objForm.objData.SerializeObject();
            }

            UpdateFormImpRecordSummary(objForm);
            value = UpdatePIRecordSummary(value);
            return value;
        }

        /// <summary>
        /// Format response for record summary in case of data collection forms. 
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Returns view</returns>
 #pragma warning disable S3776
        private string UpdatePIRecordSummary(string data)
        {
#pragma warning restore S3776            
            string display = string.Empty;
            string fullName = string.Empty;
            object result = null;
            object check = null;
            object isClaim = null;
            object isEvent = null;
            XDocument sysView = XDocument.Parse(data);
            string entityType = string.Empty;
            string entityTypeObj = string.Empty;
            this.requestData.View = this.requestData.SysView;
            this.requestData.SysExData.TryGetMember("isDataCollection", out result);
            this.requestData.SysExData.TryGetMember("eventId", out check);
            this.requestData.SysExData.TryGetMember("newClaim", out isEvent);
            this.requestData.SysExData.TryGetMember("newEvent", out isClaim);
            if (Conversion.ConvertObjToBool(result, this.ClientId) && this.requestData.ViewModel.SysExDataIC != null)
            {
#pragma warning disable S3267
                foreach (JProperty key in this.requestData.ViewModel.SysExDataIC)
                {
#pragma warning restore S3267
                    if (key.Value.GetType().Name.Equals("JArray"))
                    {
#pragma warning disable S3217
                        foreach (JObject elem in key.Value)
                        {
#pragma warning restore S3217
                            display = string.Empty;
                            fullName = string.Empty;
                            if (elem.ToString().Contains("claimantEntity"))
                            {
                                entityType = "claimantEntity";
                            }
                            else if (elem.ToString().Contains("piEntity"))
                            {
                                entityType = "piEntity";
                            }
                            else if (elem.ToString().Contains("physician"))
                            {
                                entityType = "physician";
                                entityTypeObj = "physEntity";
                            }
                            else if (elem.ToString().Contains("patient"))
                            {
                                entityType = "patient";
                                entityTypeObj = "patientEntity";
                            }
                            else if (elem.ToString().Contains("medicalStaff"))
                            {
                                entityType = "medicalStaff";
                                entityTypeObj = "staffEntity";
                            }
                            else if (elem.ToString().Contains("driver"))
                            {
                                entityType = "driver";
                                entityTypeObj = "driverEntity";
                            }

                            if (elem.ToString().Contains("claimantEntity") || elem.ToString().Contains("piEntity"))
                            {
#pragma warning disable S2259
                                var entObj = elem.Children<JProperty>().FirstOrDefault(x => x.Name == entityType);
                                var entData = (JObject)entObj.Value;
                                foreach (var entProp in entData)
                                {
#pragma warning restore S2259
                                    if (!(entProp.Key.Contains("lastName") || entProp.Key.Contains("firstName") || entProp.Key.Contains("addr1") || entProp.Key.Contains("addr2") || entProp.Key.Contains("addr3") || entProp.Key.Contains("addr4") || entProp.Key.Contains("zipCode") || entProp.Key.Contains("city") || entProp.Key.Contains("stateId") || entProp.Key.Contains("countryCode")))
                                    {
                                        continue;
                                    }
                                    else if (entProp.Key.Contains("lastName"))
                                    {
                                        if (!string.IsNullOrEmpty(fullName))
                                        {
                                            fullName = entProp.Value.ToString() + ", " + fullName;
                                        }
                                        else
                                        {
                                            fullName = entProp.Value.ToString();
                                        }

                                        continue;
                                    }
                                    else if (entProp.Key.Contains("firstName"))
                                    {
                                        if (!string.IsNullOrEmpty(fullName))
                                        {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                                            fullName = fullName + ", " + entProp.Value.ToString();
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                                        }
                                        else
                                        {
                                            fullName = entProp.Value.ToString();
                                        }

                                        continue;
                                    }

                                    if (entProp.ToString().Contains("desc"))
                                    {
                                        if (!entProp.ToString().Contains("supplementals"))
                                        {
                                            var jsonValue = entProp.Value.Value<string>("desc");
                                            if (!string.IsNullOrEmpty(jsonValue) && !jsonValue.ToLower().Equals("false") && !jsonValue.ToLower().Equals("true") && !jsonValue.ToLower().Equals("0") && !jsonValue.ToLower().Equals("1") && !jsonValue.Contains("fieldType") && !jsonValue.Contains("###") && !jsonValue.Contains('('))
                                                display = string.Join(", ", display, jsonValue);
                                        }
                                    }
                                    else if (!entProp.ToString().Contains("rmUserId") && !entProp.ToString().Contains("links") && !entProp.ToString().Contains("associatedEntities"))
                                    {
#pragma warning disable S1066
                                        if (!entProp.ToString().Contains("entityId"))
                                        {
                                            var jsonValue = entProp.Value.ToString();
                                            if (!string.IsNullOrEmpty(jsonValue) && !jsonValue.ToLower().Equals("false") && !jsonValue.ToLower().Equals("true") && !jsonValue.ToLower().Equals("0") && !jsonValue.ToLower().Equals("1") && !jsonValue.Contains("fieldType") && !jsonValue.Contains("###") && !jsonValue.Contains('('))
                                                display = string.Join(", ", display, jsonValue);
                                        }
                                    }
                                }
                            }
#pragma warning restore S1066
                            else if (elem.ToString().Contains("physician") || elem.ToString().Contains("patient") || elem.ToString().Contains("medicalStaff") || elem.ToString().Contains("driver"))
                            {
#pragma warning disable S2259
                                var entObj = elem.Children<JProperty>().FirstOrDefault(x => x.Name == entityType);
                                var entData = (JObject)entObj.Value;
                                foreach (var entProp in entData)
                                {
                                    if (entProp.Key == entityTypeObj)
                                    {
#pragma warning restore S2259
                                        foreach (var obj in entProp.Value)
                                        {
                                            if (!(((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("lastName") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("firstName") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("addr1") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("addr2") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("addr3") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("addr4") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("zipCode") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("city") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("stateId") || ((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("countryCode")))
                                            {
                                                continue;
                                            }
                                            else if (((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("lastName"))
                                            {
                                                if (!string.IsNullOrEmpty(fullName))
                                                {
                                                    fullName = ((JProperty)obj).Value.ToString() + ", " + fullName;
                                                }
                                                else
                                                {
                                                    fullName = ((JProperty)obj).Value.ToString();
                                                }

                                                continue;
                                            }
                                            else if (((Newtonsoft.Json.Linq.JProperty)obj).Name.Contains("firstName"))
                                            {
                                                if (!string.IsNullOrEmpty(fullName))
                                                {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                                                    fullName = fullName + ", " + ((JProperty)obj).Value.ToString();
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                                                }
                                                else
                                                {
                                                    fullName = ((JProperty)obj).Value.ToString();
                                                }

                                                continue;
                                            }
                                            if (((JProperty)obj).ToString().Contains("desc"))
                                            {
                                                if (!obj.ToString().Contains("supplementals"))
                                                {
                                                    var jsonValue = ((JProperty)obj).Value.Value<string>("desc");
                                                    if (!string.IsNullOrEmpty(jsonValue) && !jsonValue.ToLower().Equals("false") && !jsonValue.ToLower().Equals("true") && !jsonValue.ToLower().Equals("0") && !jsonValue.ToLower().Equals("1") && !jsonValue.Contains("fieldType") && !jsonValue.Contains("###") && !jsonValue.Contains('('))
                                                        display = string.Join(", ", display, jsonValue);
                                                }
                                            }
                                            else if (!((JProperty)obj).ToString().Contains("entityId") && !((JProperty)obj).ToString().Contains("rmUserId") && !((JProperty)obj).ToString().Contains("links") && !((JProperty)obj).ToString().Contains("associatedEntities"))
                                            {
                                                var jsonValue = ((JProperty)obj).Value.ToString();
                                                if (!string.IsNullOrEmpty(jsonValue) && !jsonValue.ToLower().Equals("false") && !jsonValue.ToLower().Equals("true") && !jsonValue.ToLower().Equals("0") && !jsonValue.ToLower().Equals("1") && !jsonValue.Contains("fieldType") && !jsonValue.Contains("###") && !jsonValue.Contains('('))
                                                    display = string.Join(", ", display, jsonValue);
                                            }
                                        }
                                    }
                                }
                            }
#pragma warning disable S6610
                            display = display.StartsWith(",") ? display.Remove(0, 2) : display;
                            display = string.IsNullOrEmpty(display) ? string.Empty : "Address : " + display;
                            fullName = "Name : " + fullName;
                            string displayText = "#$&#" + fullName + "#$&#" + display + "#$&#";
#pragma warning restore S6610
                            if (!elem.ToString().Contains("claimantEntity"))
                            {
                                string[] eid = elem.SelectToken("piEid").Select(s => (string)s).ToArray();
                                var piData = sysView.Descendants().Where(e => e.Name == key.Name.ToUpper()).Select(e => e);

                                var defaultNode = piData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value == "0").Select(e => e).FirstOrDefault();

                                if (defaultNode != null && defaultNode.Value.Equals("None Selected"))
                                {
                                    defaultNode.Value = string.Empty;
                                }

                                if (Conversion.ConvertObjToStr(check) != "0" || Conversion.ConvertObjToStr(isEvent) == "0" || Conversion.ConvertObjToStr(isClaim) == "0")
                                {

                                    var piValue = piData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value == eid[0]).Select(e => e).FirstOrDefault();

                                    if (piValue != null)
                                    {
                                        piValue.ReplaceNodes(new XCData(displayText));
                                    }
                                    else
                                    {
                                        var newValue = piData.Descendants().Where(e => e.Name == "Item").Select(e => e).FirstOrDefault();
                                        if (newValue != null)
                                        {
                                            newValue.Add(new XCData(displayText));
                                        }
                                    }

                                }
                                else
                                {
                                    if (data.Contains("<ClaimId><![CDATA[-1]]></ClaimId>") || data.Contains("<EventId><![CDATA[0]]></EventId>"))
                                    {
                                        var piValue = piData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value == eid[0]).Select(e => e).FirstOrDefault();

                                        if (piValue != null)
                                            piValue.Add(new XCData(displayText));
                                    }
                                    else
                                    {
                                        var piValue = piData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value != eid[0]).Select(e => e).FirstOrDefault();

                                        if (piValue != null)
                                            piValue.Add(new XCData(displayText));
                                    }
                                }
                            }
                            else
                            {
                                string[] cid = elem.SelectToken("claimantEid").Select(s => (string)s).ToArray();
                                var cliData = sysView.Descendants().Where(e => e.Name == key.Name.ToUpper()).Select(e => e);
                                var cliValue = cliData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value == cid[0]).Select(e => e).FirstOrDefault();

                                var defaultNode = cliData.Descendants().Where(e => e.Name == "Item" && e.Attribute("value").Value == "0").Select(e => e).FirstOrDefault();

                                if (defaultNode != null && defaultNode.Value.Equals("None Selected"))
                                {
                                    defaultNode.Value = string.Empty;
                                }

                                if (cliValue != null && string.IsNullOrEmpty(cliValue.Value))
                                {
                                    cliValue.ReplaceNodes(new XCData(displayText));
                                }
                                else
                                {
                                    var newValue = cliData.Descendants().Where(e => e.Name == "Item").Select(e => e).FirstOrDefault();
                                    if (newValue != null)
                                    {
                                        newValue.Add(new XCData(displayText));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return sysView.ToString();

        }
#pragma warning disable S3776 
        private void UpdateFormImpRecordSummary(DataEntryFormBase objForm)
        {
            object result = null;
            object check = null;
#pragma warning disable S2737 // "catch" clauses should do more than rethrow
            try
            {
                this.requestData.View = this.requestData.SysView;
                XmlDocument sysView = new XmlDocument();
                XmlNode sys = null;
                sysView.LoadXml(this.requestData.View);
#pragma warning disable S1854 // Unused assignments should be removed
                sys = sysView.SelectSingleNode("//section");
#pragma warning restore S1854 // Unused assignments should be removed

                bool isPowerView = (Conversion.ConvertStrToInteger(((XmlElement)sysView.SelectSingleNode("//form")).GetAttribute("viewid")) != 0);
                bool isSuppViewAllowed = base.UserLogin.IsAllowedSuppEx(objForm.SecurityId + FormBase.RMO_SUPP, FormBase.RMO_ACCESS);
                bool isJurisViewAllowed = base.UserLogin.IsAllowedEx(objForm.SecurityId + FormBase.JUR_OFFSET, FormBase.RMO_VIEW);
                if (objForm.objData.GetType().GetProperty("Supplementals") != null)
                {
                    Supplementals suppfields = (objForm.objData.GetProperty("Supplementals", Array.Empty<object>()) as Supplementals);

                    if (isPowerView)
                    {

                        XmlElement gridElements = null;
                        string gridName = null;
                        XmlNodeList gridNodes = sysView.SelectNodes(@"//control[@type='ZapatecGrid']");
                        for (int i = 0; i < gridNodes.Count; i++)
                        {
                            gridElements = gridNodes[i] as XmlElement;
                            gridName = gridElements.GetAttribute("name");
                            gridName = gridName.ToUpper().Trim();
                            gridName = gridName.Substring(5);
                            foreach (DataModel.SupplementalField field in suppfields as IEnumerable)
                            {
                                if (field.FieldName == gridName)
                                {
                                    gridElements.SetAttribute("gridXML", field.GridXML.InnerXml);
                                    gridElements.SetAttribute("minRows", field.MinRows);
                                    gridElements.SetAttribute("maxRows", field.MaxRows);
                                }

                            }
                        }

                        if (suppfields.UsesAssociation)
                        {
                            foreach (DataModel.SupplementalField field in suppfields as IEnumerable)
                                if (!field.Visible)
                                {
                                    objForm.AddKillNode(field.FieldName.ToLower());
                                }
                        }
                    }
                    else if (isSuppViewAllowed)//Not PowerView and Has Supp View Permissions.
                    {
                        XmlElement suppelement = sysView.SelectSingleNode(@"//section[@name='suppdata']") as XmlElement;
                        if (suppelement == null)
                        {
                            suppelement = sysView.CreateElement("section");
                            suppelement.SetAttribute("name", "suppdata");
                            sysView.DocumentElement.AppendChild(suppelement);
                        }
                        if (suppfields != null)
                        {
                            this.requestData.SysExData.TryGetMember("isDataCollection", out check);
                            if (Conversion.ConvertObjToBool(check, this.ClientId))
                            {
                                XmlDocument objXMLFormDoc = new XmlDocument();
                                objXMLFormDoc.LoadXml(suppfields.ViewXml.OuterXml);

                                XmlNodeList controls = objXMLFormDoc.SelectNodes("group/displaycolumn/control[@fieldtype='supplementalfield'] | group/displaycolumn/control[@fieldtype='configurablesupphtmlfield']");
                                List<string> controlsToKill = new List<string>() { "supptypemultientityic", "supptypeattachmentic", "supptypeprogressnoteic" };

                                for (int k = controls.Count - 1; k >= 0; k--)
                                {
                                    if (controlsToKill.Contains(controls[k].Attributes["type"].Value.ToLower()))
                                    {
                                        controls[k].ParentNode.RemoveChild(controls[k]);
                                    }
                                }

                                suppelement.InnerXml = objXMLFormDoc.OuterXml;
                            }
                            else
                            {
                                suppelement.InnerXml = suppfields.ViewXml.OuterXml;
                            }
                        }
                    }
                }

                if (objForm.objData.GetType().GetProperty("Jurisdictionals") != null && isJurisViewAllowed)
                {
                    XmlElement juriselement = sysView.SelectSingleNode(@"//section[@name='jurisdata']") as XmlElement;
                    if (juriselement == null)
                    {
                        juriselement = sysView.CreateElement("section");
                        juriselement.SetAttribute("name", "jurisdata");
                        sysView.DocumentElement.AppendChild(juriselement);
                    }
                    Jurisdictionals objJur = (objForm.objData.GetProperty("Jurisdictionals", Array.Empty<object>()) as Jurisdictionals);
                    if (objJur != null)
                    {
                        juriselement.InnerXml = objJur.ViewXml.OuterXml;
                    }
                }


                if (objForm.objData.GetType().GetProperty("Acord") != null && !isPowerView)
                {
                    XmlElement accordelement = sysView.SelectSingleNode(@"//section[@name='acorddata']") as XmlElement;
                    if (accordelement == null)
                    {
                        accordelement = sysView.CreateElement("section");
                        accordelement.SetAttribute("name", "acorddata");
                        sysView.DocumentElement.AppendChild(accordelement);
                    }
                    Acord acord = (objForm.objData.GetProperty("Acord", Array.Empty<object>()) as Acord);
                    if (acord != null)
                    {
                        accordelement.InnerXml = acord.ViewXml.OuterXml;
                    }
                }

                this.requestData.SysExDataIC.TryGetMember("IsIncidentAccess", out result);

                if (Conversion.ConvertObjToBool(result, this.ClientId))
                {
                    FormatSupplementalGridDataForIncidentColl(sysView);
                }
                else
                {
                    FormatSupplementalGridData(sysView);
                }

                this.requestData.SysExData.TrySetMember("viewxml", sysView.OuterXml);
            }
            catch (Exception)
            {
                throw;
            }
#pragma warning restore S2737 // "catch" clauses should do more than rethrow
        }
#pragma warning restore S3776

        /// <summary>
        /// Format document with supplemental grid XML data.
        /// </summary>
        /// <param name="docview">View xml</param>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
#pragma warning disable CA1822 // Mark members as static
        private void FormatSupplementalGridData(XmlDocument docview)
#pragma warning restore CA1822 // Mark members as static
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int headercount = 0;
            XmlNodeList nodesList = docview.SelectNodes("//form//group[@name='suppgroup']//control[@type='ZapatecGrid']");

            if ((docview.SelectSingleNode("//form").Attributes["name"] != null) && (docview.SelectSingleNode("//form").Attributes["name"].Value == "admintracking"))
            {
                nodesList = docview.SelectNodes("//form//group[@name='admgroup']//control[@type='ZapatecGrid']");
            }

            // Loop through all the Zapatec Grid records and Get the XML in GridXML attribute
            foreach (XmlNode node in nodesList)
            {
                headercount = 0;
                XmlDocument nodeGridXml = new XmlDocument();
                XmlAttribute nodeAtt = node.Attributes["gridXML"];

                // Load the XML from Grid Xml Attribute
                nodeGridXml.LoadXml(nodeAtt.Value);

                // Loop through the Headers
                XmlNodeList nodeListHeader = nodeGridXml.SelectNodes("//fields/field/title");

                // Create an Attribute of name Header in SysView.
                XmlAttribute attribute = docview.CreateAttribute("Headers");

                foreach (XmlNode nodeHeader in nodeListHeader)
                {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                    attribute.InnerXml += nodeHeader.InnerText + "|";
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                    headercount++;
                }

                if (attribute != null && !string.IsNullOrEmpty(attribute.InnerXml))
                {
                    attribute.InnerXml = attribute.InnerXml.Substring(0, attribute.InnerXml.Length - 1);
                }

                node.Attributes.Append(attribute);

                attribute = docview.CreateAttribute("Data");
                XmlNodeList objNodeListData = nodeGridXml.SelectNodes("//rows/row");
                bool containsrow = false;
                int fieldcount = 0;
                string value = string.Empty;
                foreach (XmlNode data in objNodeListData)
                {
                    foreach (XmlElement dataelement in data)
                    {
                        if (fieldcount == 0)
                        {
                            fieldcount = headercount;
                        }

                        if (dataelement.InnerText != string.Empty)
                        {
                            containsrow = true;
                        }
                        fieldcount--;
                        value = string.IsNullOrEmpty(dataelement.InnerText) ? "-" : dataelement.InnerText;
                        if (fieldcount > 0)
                        {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                            attribute.InnerXml += value + "|";
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                        }
                        else
                        {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                            attribute.InnerXml += value + ";";
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                        }
                    }
                }

                if (containsrow)
                {
                    node.Attributes.Append(attribute);
                }
            }

            XmlNode objNodeSupHistGrid = docview.SelectSingleNode("//form//group[@name='suppgroup']");
            if ((docview.SelectSingleNode("//form").Attributes["name"] != null) && objNodeSupHistGrid != null)
            {
                foreach (XmlNode objNode in objNodeSupHistGrid.ChildNodes)
                {
                    XmlNode objSupHist = docview.SelectSingleNode("//control[@type='ZapatecHistoryGrid']");
                    if (objSupHist != null)
                    {
                        objSupHist.ParentNode.RemoveAll();
                    }
                }
            }
        }

        /// <summary>
        /// Format document with supplemental grid XML data for incident collection views.
        /// </summary>
        /// <param name="docview">View xml</param>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void FormatSupplementalGridDataForIncidentColl(XmlDocument docview)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int headercount = 0;
            string[] gridData = { "" };
            XmlNodeList nodesList = null;

            nodesList = docview.SelectNodes("//form//control[@type='ZapatecGrid']");

            if ((docview.SelectSingleNode("//form").Attributes["name"] != null) && (docview.SelectSingleNode("//form").Attributes["name"].Value == "admintracking"))
            {
                nodesList = docview.SelectNodes("//form//group[@name='admgroup']//control[@type='ZapatecGrid']");
            }

            // Loop through all the Zapatec Grid records and Get the XML in GridXML attribute
            foreach (XmlNode node in nodesList)
            {
                headercount = 0;
                XmlDocument nodeGridXml = new XmlDocument();
                XmlAttribute nodeAtt = node.Attributes["gridXML"];

                // Load the XML from Grid Xml Attribute
                nodeGridXml.LoadXml(nodeAtt.Value);

                // Loop through the Headers
                XmlNodeList nodeListHeader = nodeGridXml.SelectNodes("//fields/field/title");

                // Create an Attribute of name Header in SysView.
                XmlAttribute attribute = docview.CreateAttribute("Headers");

                foreach (XmlNode nodeHeader in nodeListHeader)
                {
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                    attribute.InnerXml += nodeHeader.InnerText + "|";
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                    headercount++;
                }

                if (attribute != null && !string.IsNullOrEmpty(attribute.InnerXml))
                {
                    attribute.InnerXml = attribute.InnerXml.Substring(0, attribute.InnerXml.Length - 1);
                }

                node.Attributes.Append(attribute);

                attribute = docview.CreateAttribute("Data");

                System.Xml.Linq.XElement element = System.Xml.Linq.XElement.Parse(node.OuterXml);

                var datum = (from suppfield in this.requestData.ViewModel.Supplementals where suppfield.FieldName.Equals(element.Attribute("name").Value.Substring(5, element.Attribute("name").Value.Length - 5), StringComparison.InvariantCultureIgnoreCase) select suppfield).ToList();
#pragma warning disable CA1829
#pragma warning disable S2971 // Use Length/Count property instead of Count() when available
#pragma warning disable S1155
#pragma warning disable S6608// "Any()" should be used to test for emptiness
                if (datum != null && datum.Count() > 0 && !string.IsNullOrEmpty(Conversion.ConvertObjToStr(datum.ElementAt(0).Value)))
                {
#pragma warning restore S2971 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"
 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"
                    gridData = Conversion.ConvertObjToStr(datum.ElementAt(0).Value).Replace("KNALB", "-").Split('~');
#pragma warning restore S6608 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"
                }
#pragma warning restore S1155 // "Any()" should be used to test for emptiness
#pragma warning restore CA1829 // Use Length/Count property instead of Count() when available

                bool containsrow = false;
                int fieldcount = 0, count = 0;
                string value = string.Empty;
                int rowCount = gridData.Length / headercount;

                while (rowCount > 0)
                {
                    fieldcount = 0;
                    do
                    {
                        if (fieldcount == 0)
                        {
                            fieldcount = headercount;
                        }

                        if (gridData[count] != string.Empty)
                        {
                            containsrow = true;
                        }
                        fieldcount--;
                        value = string.IsNullOrEmpty(gridData[count]) ? "-" : gridData[count];
#pragma warning disable S1643 // Strings should not be concatenated using '+' in a loop
                        attribute.InnerXml += fieldcount > 0 ? value + "|" : value + ";";
#pragma warning restore S1643 // Strings should not be concatenated using '+' in a loop
                        count++;
                    } while (fieldcount > 0 && count < gridData.Length);

                    rowCount--;
                }

                if (containsrow)
                {
                    node.Attributes.Append(attribute);
                }
            }
        }
    }
}