// <copyright file="ActivationCodeHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models;

    /// <summary>
    /// General System Parameter ActivationCode Helper Class.
    /// </summary>
    internal class ActivationCodeHelper
    {
        /// <summary>
        /// Extract ActivationCode Details before Save.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter Instance.</param>
        /// <returns>ActivationCode Detail List.</returns>
        internal List<ActivationCodeParams> PreSaveValidation(GeneralSystemParameter objGeneralSystemParameter)
        {
            objGeneralSystemParameter.PSOEventIdList = new List<int>();
            foreach (Codes code in objGeneralSystemParameter.PSOEventTypes)
            {
                objGeneralSystemParameter.PSOEventIdList.Add(code.Id);
            }

            objGeneralSystemParameter.TMUserIdList = new List<string>();
            foreach (UserGroup userGroup in objGeneralSystemParameter.TMEmailUsersList)
            {
                objGeneralSystemParameter.TMUserIdList.Add(userGroup.Type + "_" + userGroup.Id);
            }

            objGeneralSystemParameter.StratawareUserID = 0;
            if (!object.ReferenceEquals(objGeneralSystemParameter.StratawareUserName, null))
            {
                objGeneralSystemParameter.StratawareUserID = objGeneralSystemParameter.StratawareUserName.Id;
            }

            List<ActivationCodeParams> lstLicenseModule = new List<ActivationCodeParams>();
            ActivationCodeParams objActivationCodeParams;
            if (objGeneralSystemParameter.UseGCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseGCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "UseGCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseGCLobActivationCode;
                objActivationCodeParams.LobShortCode = "GC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDILOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDILobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDILOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDILobActivationCode;
                objActivationCodeParams.LobShortCode = "DI";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePCLobActivationCode;
                objActivationCodeParams.LobShortCode = "PC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseVALOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseVALobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEVALOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseVALobActivationCode;
                objActivationCodeParams.LobShortCode = "VA";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseWCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseWCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEWCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseWCLobActivationCode;
                objActivationCodeParams.LobShortCode = "WC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseHCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseHCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEHCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseHCLobActivationCode;
                objActivationCodeParams.LobShortCode = "HC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseLCLOB && !string.IsNullOrEmpty(objGeneralSystemParameter.UseLCLobActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USELCLOB";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseLCLobActivationCode;
                objActivationCodeParams.LobShortCode = "LC";
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseCaseMgmt && !string.IsNullOrEmpty(objGeneralSystemParameter.UseCaseMgmtActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECASEMGMT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseCaseMgmtActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseScriptEditor && !string.IsNullOrEmpty(objGeneralSystemParameter.UseScriptEditorActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESCRIPTEDITOR";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseScriptEditorActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseClaimDelTool && !string.IsNullOrEmpty(objGeneralSystemParameter.UseClaimDelToolActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USECLAIMDELTOOL";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseClaimDelToolActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseBRS && !string.IsNullOrEmpty(objGeneralSystemParameter.UseBRSActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEBRS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseBRSActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.BillingFlag && !string.IsNullOrEmpty(objGeneralSystemParameter.BillingFlagActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "BILLINGFLAG";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.BillingFlagActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseIncidentCollection != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseIncidentCollectionActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEINCIDENTCOLLECTION";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseIncidentCollectionActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDataCollectionTemplates && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDATACOLLECTIONTEMPLATES";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDataCollectionTemplatesActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePaperVisionInterface && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPAPERVISIONINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePaperVisionInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMediaViewInterface && !string.IsNullOrEmpty(objGeneralSystemParameter.UseMediaViewInterfaceActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDIAVIEWINTERFACE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMediaViewInterfaceActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UsePSOReportingSys && !string.IsNullOrEmpty(objGeneralSystemParameter.UsePSOReportingSysActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPSOREPORTINGSYS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UsePSOReportingSysActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseSSO && !string.IsNullOrEmpty(objGeneralSystemParameter.UseSSOActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USESSO";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseSSOActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseRuleEngine && !string.IsNullOrEmpty(objGeneralSystemParameter.UseRuleEngineActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USERULEENGINE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseRuleEngineActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseToken != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTokenActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETOKEN";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTokenActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTempAccess != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTempAccessActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETEMPACCESS";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTempAccessActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseMedicalManagement && !string.IsNullOrEmpty(objGeneralSystemParameter.UseMedicalManagementActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEMEDICALMANAGEMENT";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseMedicalManagementActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseDocumentSearch && !string.IsNullOrEmpty(objGeneralSystemParameter.UseDocumentSearchActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEDOCUMENTSEARCH";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseDocumentSearchActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRTWEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRTWEnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRTWENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRTWEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRiskScoreEnable && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRiskScoreEnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRISKSCOREENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRiskScoreEnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.XybionMBREnable && !string.IsNullOrEmpty(objGeneralSystemParameter.XybionMBREnableActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "XYBIONMBRENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.XybionMBREnableActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ODGRCENABLE && !string.IsNullOrEmpty(objGeneralSystemParameter.ODGRCENABLEActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "ODGRCENABLE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ODGRCENABLEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.ExtendEvaluationMode != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.ExtendEvaluationModeActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "EXTENDEVALUATIONMODE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.ExtendEvaluationModeActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseEntityCleanUp && !string.IsNullOrEmpty(objGeneralSystemParameter.UseEntityCleanUpActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEENTITYCLEANUP";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseEntityCleanUpActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.FASSystem != 0 && !string.IsNullOrEmpty(objGeneralSystemParameter.FASSystemActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "FASSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.FASSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseTnE && !string.IsNullOrEmpty(objGeneralSystemParameter.UseTnEActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USETNE";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseTnEActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseXybionDocumentSystem && !string.IsNullOrEmpty(objGeneralSystemParameter.UseXybionDocumentSystemActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEXYBIONDOCUMENTSYSTEM";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseXybionDocumentSystemActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            if (objGeneralSystemParameter.UseProgressNotesUsingOutlook && !string.IsNullOrEmpty(objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode))
            {
                objActivationCodeParams = new ActivationCodeParams();
                objActivationCodeParams.ModuleName = "USEPROGRESSNOTESUSINGOUTLOOK";
                objActivationCodeParams.ActivationCode = objGeneralSystemParameter.UseProgressNotesUsingOutlookActivationCode;
                lstLicenseModule.Add(objActivationCodeParams);
            }

            return lstLicenseModule;
        }

        /// <summary>
        /// Gets Method for thr the Activation Code Setting..
        /// </summary>
        /// <param name="objActivationCodeParams">ActivationCodeParams Instance.</param>
        /// <returns>Method for thr the Activation Code.</returns>
        internal string GetValidationMethod(ActivationCodeParams objActivationCodeParams)
        {
            string methodName = string.Empty;
            switch (objActivationCodeParams.ModuleName.ToUpper())
            {
                case "USEGCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "GC";
                    break;
                case "USEDILOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "DI";
                    break;
                case "USEPCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "PC";
                    break;
                case "USEVALOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "VA";
                    break;
                case "USEWCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "WC";
                    break;
                case "USEHCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "HC";
                    break;
                case "USELCLOB":
                    methodName = "SystemParameterAdaptor.UseLOB";
                    objActivationCodeParams.LobShortCode = "LC";
                    break;
                case "USECASEMGMT":
                    methodName = "SystemParameterAdaptor.UseCaseMgt";
                    break;
                case "USESCRIPTEDITOR":
                    methodName = "SystemParameterAdaptor.UseScriptEditor";
                    break;
                case "USECLAIMDELTOOL":
                    methodName = "SystemParameterAdaptor.UseClaimDelTool";
                    break;
                case "USECARRIERCLAIMS":
                    methodName = "SystemParameterAdaptor.UseCarrierClaims";
                    break;
                case "USEBRS":
                    methodName = "SystemParameterAdaptor.UseBRS";
                    break;
                case "USEENHPOL":
                    methodName = "SystemParameterAdaptor.UseEnhPol";
                    break;
                case "BILLINGFLAG":
                    methodName = "SystemParameterAdaptor.UsePolicyBilling";
                    break;
                case "USEINCIDENTCOLLECTION":
                    methodName = "SystemParameterAdaptor.UseIncidentCollection";
                    break;
                case "USEDATACOLLECTIONTEMPLATES":
                    methodName = "SystemParameterAdaptor.UseDataCollectionTemplates";
                    break;
                case "USEPAPERVISIONINTERFACE":
                    methodName = "SystemParameterAdaptor.UsePaperVisionInterface";
                    break;
                case "USEMEDIAVIEWINTERFACE":
                    methodName = "SystemParameterAdaptor.UseMediaViewInterface";
                    break;
                case "USEPSOREPORTINGSYS":
                    methodName = "SystemParameterAdaptor.UsePSOReportingSys";
                    break;
                case "USESSO":
                    methodName = "SystemParameterAdaptor.UseSSO";
                    break;
                case "USERULEENGINE":
                    methodName = "SystemParameterAdaptor.UseRuleEngine";
                    break;
                case "USETOKEN":
                    methodName = "SystemParameterAdaptor.UseToken";
                    break;
                case "USETEMPACCESS":
                    methodName = "SystemParameterAdaptor.UseTempAccess";
                    break;
                case "USEMEDICALMANAGEMENT":
                    methodName = "SystemParameterAdaptor.UseMedicalManagement";
                    break;
                case "USEDOCUMENTSEARCH":
                    methodName = "SystemParameterAdaptor.UseDocumentSearch";
                    break;
                case "ODGRISKSCOREENABLE":
                    methodName = "SystemParameterAdaptor.UseODGMT";
                    break;
                case "ODGRTWENABLE":
                    methodName = "SystemParameterAdaptor.UseODGRTW";
                    break;
                case "XYBIONMBRENABLE":
                    methodName = "SystemParameterAdaptor.UseXybionMBR";
                    break;
                case "ODGRCENABLE":
                    methodName = "SystemParameterAdaptor.UseODGRC";
                    break;
                case "EXTENDEVALUATIONMODE":
                    methodName = "SystemParameterAdaptor.UseExtendEvaluationMode";
                    break;
                case "USEXYBIONDOCUMENTSYSTEM":
                    methodName = "SystemParameterAdaptor.UseXybionDocumentInterface";
                    break;
                case "USEENTITYCLEANUP":
                    methodName = "SystemParameterAdaptor.UseEntityCleanUp";
                    break;
                case "USEPROGRESSNOTESUSINGOUTLOOK":
                    methodName = "SystemParameterAdaptor.UseProgressNoteUsingOutlook";
                    break;
                case "FASSYSTEM":
                    methodName = "SystemParameterAdaptor.UseIBMFASSystem";
                    break;
                case "USETNE":
                    methodName = "SysParmTnEAdaptor.SavePermission";
                    break;
                default:
                    break;
            }

            return methodName;
        }

        /// <summary>
        /// This function updates the user pref xml for the value of  ignoring SSN check.
        /// </summary>
        /// <param name="ignoreSSN">Whether to ignore SSN check or not.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        internal void UpdatePrefXML(bool ignoreSSN, UserLogin objUserLogin)
        {
            string sSQL = string.Empty;
            string sXml = string.Empty;
            XmlDocument objPrefXml = new XmlDocument();
            XmlElement objElem = null;
            DbCommand objCmd = null;
            DbParameter objParam = null;

            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(objUserLogin.objRiskmasterDatabase.ConnectionString))
                {
                    objConn.Open();
                    objCmd = objConn.CreateCommand();
                    objParam = objCmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.ParameterName = "XML";
                    objParam.SourceColumn = "PREF_XML";
                    objCmd.Parameters.Add(objParam);

                    sSQL = "SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + objUserLogin.objUser.UserId;
                    using (DbReader objReader = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        if (objReader != null)
                        {
                            if (objReader.Read())
                            {
                                if (!string.IsNullOrEmpty(objReader.GetString("PREF_XML")))
                                {
                                    sXml = Conversion.ConvertObjToStr(objReader.GetValue("PREF_XML"));
                                    objReader.Close();
                                    objPrefXml.LoadXml(sXml);
                                    objElem = (XmlElement)objPrefXml.SelectSingleNode("//IgnoreSSNChecking");

                                    if (objElem == null)
                                    {
                                        objElem = objPrefXml.CreateElement("IgnoreSSNChecking");
                                        objPrefXml.SelectSingleNode("//setting").AppendChild(objElem);
                                    }

                                    if (ignoreSSN)
                                    {
                                        objElem.InnerText = "1";
                                    }
                                    else
                                    {
                                        objElem.InnerText = "0";
                                    }

                                    objParam.Value = objPrefXml.OuterXml;
                                    sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~XML~ WHERE USER_ID = " + objUserLogin.objUser.UserId;
                                }
                                else
                                {
                                    sXml = "<setting><IgnoreSSNChecking>";
                                    if (ignoreSSN)
                                    {
                                        sXml = sXml + "1" + "</IgnoreSSNChecking></setting>";
                                    }
                                    else
                                    {
                                        sXml = sXml + "0" + "</IgnoreSSNChecking></setting>";
                                    }

                                    objParam.Value = sXml;
                                    sSQL = "UPDATE USER_PREF_XML SET PREF_XML=~XML~ WHERE USER_ID = " + objUserLogin.objUser.UserId;
                                }
                            }
                            else
                            {
                                sXml = "<setting><IgnoreSSNChecking>";
                                if (ignoreSSN)
                                {
                                    sXml = sXml + "1" + "</IgnoreSSNChecking></setting>";
                                }
                                else
                                {
                                    sXml = sXml + "0" + "</IgnoreSSNChecking></setting>";
                                }

                                objParam.Value = sXml;
                                sSQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + objUserLogin.objUser.UserId + ",~XML~)";
                            }
                        }
                        else
                        {
                            sXml = "<setting><IgnoreSSNChecking>";
                            if (ignoreSSN)
                            {
                                sXml = sXml + "1" + "</IgnoreSSNChecking></setting>";
                            }
                            else
                            {
                                sXml = sXml + "0" + "</IgnoreSSNChecking></setting>";
                            }

                            objParam.Value = sXml;
                            sSQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + objUserLogin.objUser.UserId + ",~XML~)";
                        }
                    }

                    objCmd.CommandText = sSQL;
                    objCmd.ExecuteNonQuery();
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("EntitySSNCheck.IgnoreSSNChecking.Error", objUserLogin.ClientId), p_objEx);
            }
        }
    }
}
