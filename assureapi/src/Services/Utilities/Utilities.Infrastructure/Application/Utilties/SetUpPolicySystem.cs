using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Claims.Security.Encryption;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Utilities.Application.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{

    /// <summary>
    /// SetUpPolicySystem
    /// </summary>
    public class SetUpPolicySystem
    {
        private readonly string conectionString;
        private readonly ConnectionStrings connectionStrings;
        private readonly int clientId = 0;
        private readonly IConfiguration configKeys;

        /// <summary>
        ///constructor
        /// </summary>
        public SetUpPolicySystem(UserLogin objUserLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            clientId = p_iClientId;
            conectionString = objUserLogin.objRiskmasterDatabase.ConnectionString;
            connectionStrings = ConnectionStringKeys;
            configKeys = configJson;
        }

        #region LoadData
        ///<Summary>
        /// Gets the Policy System List
        ///</Summary>
        public PolicySystemList LoadData(int policySystemId, int pageSize, int pageNumber)
        {
            string sSQL;            
            LocalCache objLocalCache = null;
            PolicySystemList policySystemList = new PolicySystemList
            {
                PolicySystemSetupList = new List<PolicySystemModel>()
            };
            try
            {
                objLocalCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
                if(policySystemId > 0)
                {
                    sSQL = "SELECT * FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID = "+ policySystemId + " ORDER BY POLICY_SYSTEM_ID DESC";
                }
                else
                {
                    sSQL = "SELECT * FROM POLICY_X_WEB ORDER BY POLICY_SYSTEM_ID DESC";
                }                          

                using DataSet objDataset = DbFactory.GetDataSet(this.conectionString, sSQL, this.clientId);

                int totalRecords = objDataset.Tables[0].Rows.Count;              

                if (pageNumber == 0)
                {
                    pageNumber = 1;
                }

                int iTotalPages = ((totalRecords - 1) / pageSize) + 1;

                int iRowStart = (pageNumber - 1) * pageSize;
                int iRowEnd = iRowStart + pageSize;
                if (iRowEnd > (totalRecords - 1))
                {
                    iRowEnd = totalRecords;
                }

                if (objDataset.Tables[0].Rows.Count > 0)
                {
                    policySystemList.RowStart = iRowStart;
                    policySystemList.RowEnd = iRowEnd;
                    policySystemList.TotalRecords = totalRecords;
                    policySystemList.PageSize = pageSize;
                    policySystemList.PageNumber = pageNumber;
                    policySystemList.TotalPages = iTotalPages;
                }         
                
                SetPolicySystemDataList(objLocalCache, policySystemList, objDataset, iRowStart,iRowEnd);               

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException("Error in LoadData() in SetUpPolicySystem", p_objEx);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
            return policySystemList;
        }

        private void SetPolicySystemDataList(LocalCache objLocalCache, PolicySystemList policySystemList, DataSet objDataset,int iRowStart,int iRowEnd)
        {
            for (int i = iRowStart; i < iRowEnd; i++)
            {
                string sCode;
                string sDes;
                Versions versionsResponse = new Versions();
                VersionMappingModel versionMappingModel = new VersionMappingModel();
                _ = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_NAME"]) + "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DOMAIN"]) + "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["FINANCIAL_UPD_FLAG"]) +   //averma62 MITS - 27928
                    "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["LICENSE_KEY"]) + "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["PROXY"]) + "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["URL_PARAMETER"]) +
                    "," + Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_ID"]);

                sCode = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_STATE_CODE"]);
                sDes = objLocalCache.GetStateCode(Conversion.ConvertObjToInt(sCode, this.clientId));
                if (string.IsNullOrEmpty(sDes) && sCode != "0")
                {
                    sDes = sCode;
                }

                XmlDocument oDoc = new XmlDocument();
                XmlElement xmlElement = oDoc.CreateElement("Versions");
                xmlElement.InnerText = "";
                xmlElement.SetAttribute("Type", Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_CODE"]));

                oDoc.AppendChild(xmlElement);

                XmlNode version = GetVersionDetails(oDoc.SelectSingleNode("Versions"));

                if (version != null && version.SelectSingleNode("//Versions") != null)
                {
                    versionsResponse = version.SelectSingleNode("//Versions").OuterXml.DeserializeXML<Versions>();
                }

                foreach (string str in versionsResponse.Version)
                {
                    versionMappingModel.Label = str;
                    versionMappingModel.Value = str;
                }            
                
                PolicySystemModel policySystemModel = new PolicySystemModel
                {
                    PolicySysName = System.Web.HttpUtility.HtmlDecode(Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_NAME"])),
                    MappingTablePrefix = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["TABLE_PREFIX"]),
                    PolicySystemId = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_ID"]),
                    Domain = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DOMAIN"]),
                    License = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["LICENSE_KEY"])),
                    Proxy = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["PROXY"]),
                    UserName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["USERNAME"]),
                    Password = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["PASSWORD"])),
                    URLParam = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["URL_PARAMETER"]),
                    FinancialUpdate = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["FINANCIAL_UPD_FLAG"], this.clientId) == -1,
                    UsePointAPI = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["USE_CLIENT_API"], this.clientId) == -1,
                    DefaultPolicy = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["DEFAULT_POL_FLAG"], this.clientId) == -1,
                    SetResBalToZero = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["SET_RES_BAL_TO_ZERO"], this.clientId) == -1,
                    DefaultUploadFlag = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["DEFAULT_UPLOAD_FLAG"], this.clientId) == -1,
                    DownloadCovgDefault = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["AUTO_DWNLD_CVG"], this.clientId) == -1,
                    PointAPIURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POINT_API_URL"]),
                    RealTimeUpload = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["REAL_TIME_UPLOAD"]),
                    UploadServiceUrl = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["UPLOAD_SERVICE_URL"]),
                    TargetDatabase = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["TARGET_DATABASE"]),
                    LocCompny = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["LOC_COMPNY"]),
                    MasterCompany = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["Master_Company"]),
                    BusinessEntity = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["BUSINESS_ROLES"]),
                    MajorPeril = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["EXCLUDE_MAJOR_PERIL"]),
                    InterestList = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["EXCLUDE_INTEREST"]),
                    ClientFileFlag = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CLIENTFILE_FLAG"]),
                    UseRMAUserForCFW = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["USE_RMA_USER"], this.clientId) == -1,
                    CFWUserName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CFW_USERNAME"]),
                    CFWUserPassword = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CFW_PASSWORD"]),
                    PointURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POINT_URL"]),
                    Version = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["VERSION"]),
                    WSSearchURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_SEARCH_URL"]),
                    WSInquiryURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_INQUIRY_URL"]),
                    Region = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_PARAM_1"]),
                    SearchUserName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_SEARCH_USERNAME"]),
                    SearchPassword = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_SEARCH_PASSWORD"]),
                    SearchUserDomain = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_PARAM_3"]),
                    SearchInstance = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_PARAM_2"]),
                    InquiryUserName = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CFW_USERNAME"]),
                    InquiryPassword = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CFW_PASSWORD"]),

                    CSAValueType = new Codes
                    {
                        Id = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["WS_PARAM_4"] != DBNull.Value ? Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["WS_PARAM_4"]) : string.Empty, this.clientId)
                    },

                    CASServerURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CAS_SERVER_URL"]),
                    CASServiceURL = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CAS_SERVICE_URL"]),
                    CentAuthService = (Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CAS_SERVER_URL"])).Length > 0,
                    DataDSNConnStr = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DATA_DSN_CONN_STR"]),
                    ClientDSNConnStr = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["CLIENT_DSN_CONN_STR"]),                   
                    StagingConn = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["STAGING_DSN_CONN_STR"]),                   
                    DefaultClmOffice = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["ADDDEFAULT_CLMOFFICE"]),
                    DefaultExaminer = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["ADDDEFAULT_EXAMINER"]),
                    DefaultExaminerCD = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["ADDDEFAULT_EXAMINERCD"]),
                    DefaultAdjustor = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["ADDDEFAULT_ADJUSTOR"]),
                    EntryInPMSP0000For = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["ENTRYINPMSP0000FORAL"]),
                    Adjustor = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_ADJUSTOR"]),
                    ClmOffice = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_CLMOFFICE"]),
                    Examiner = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_EXAMINER"]),
                    ExaminerCD = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_EXAMINERCD"]),
                    ExemptClaimId = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["EXEMPTCLAIMID"]),
                    UpdatePolicyEntities = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["UPLOAD_POLICY_ENTITY_FLAG"]),
                    UploadVoucher = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["UPLOAD_VOUCHER_DRFTPMSPAP00"]),
                    Payee2inPMSPAP00 = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["UPLOAD_PAYEE2_PMSPAP00"]),
                    DefaultAdd = Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["DEFAULT_ADDR_TEXT"]),
                    DefaultState = sDes,
                    PolicySystemType = objLocalCache.GetShortCode(Conversion.ConvertObjToInt(Conversion.ConvertObjToStr(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_CODE"]), this.clientId)),
                    PolicySystemTypeCode = new Codes
                    {
                        Id = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["POLICY_SYSTEM_CODE"], this.clientId)
                    },
                    Versions = versionMappingModel

                };
                policySystemList.PolicySystemSetupList.Add(policySystemModel);
            }

        }
        #endregion

        #region RefreshPolicySystems
        public bool RefreshPolicySystems()
        {
            DbReader objReader = null;
            string sSQL;
            int iPolicysystemTypeId;

            string sMappingTablePrefix;	// aaggarwal29: Code mapping change
            try
            {
                // rrachev RMA-1663
                int iPointPolicySystemCode = 0;
                Dictionary<int, String> dctPolicyForUpdate = new Dictionary<int, String>(); // Dictionary<PolicyId, Version>
                using (LocalCache objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings)) // rrachev RMA-1663
                {
                    sSQL = "SELECT POLICY_SYSTEM_ID,VERSION,RELEASE_VERSION,POLICY_SYSTEM_CODE,TABLE_PREFIX FROM POLICY_X_WEB"; // aaggarwal29: Code mapping change, rrachev: add columns POLICY_SYSTEM_ID,VERSION,RELEASE_VERSION
                    objReader = DbFactory.GetDbReader(this.conectionString, sSQL);
                    while (objReader.Read())
                    {
                        iPolicysystemTypeId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(objReader.GetValue("POLICY_SYSTEM_CODE")), out bool bSuccess);
                        // rrachev RMA-1663 Begin
                        if (iPointPolicySystemCode == 0)
                        {
                            string policySystemName = objCache.GetShortCode(iPolicysystemTypeId);
                            if (!String.IsNullOrWhiteSpace(policySystemName) && policySystemName.ToUpper() == "POINT")
                                iPointPolicySystemCode = iPolicysystemTypeId;

                        }
                        if (iPointPolicySystemCode == iPolicysystemTypeId && (objReader.IsDBNull("RELEASE_VERSION") || objReader.GetInt("RELEASE_VERSION") == 0))
                        {
                            dctPolicyForUpdate.Add(objReader.GetInt("POLICY_SYSTEM_ID"), objReader.GetString("VERSION"));
                        }
                        // rrachev RMA-1663 End
                        sMappingTablePrefix = objReader.GetString("TABLE_PREFIX"); // aaggarwal29: Code mapping change
                        InsertPSMapTablesIntoGlossary(iPolicysystemTypeId, sMappingTablePrefix); // aaggarwal29: Code mapping change
                    }
                }

                // Update Release version
                // rrachev RMA-1663 Begin
                 UpdateReleaseVersion(dctPolicyForUpdate);
                // rrachev RMA-1663 End

                //rupal:end, mita 33290               
                CreateDBViewsForPointClaimBalancing(iPointPolicySystemCode.ToString());
                //rupal:end, mita 33290
                return true;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException("SetUpPolicySystem.RefreshPolicySystems.Error", p_objExp);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
            }

        }

        private void UpdateReleaseVersion(Dictionary<int, string> dctPolicyForUpdate)
        {
            if (dctPolicyForUpdate.Count > 0)
            {
                RMConfigurator objRMconfig = new RMConfigurator(this.configKeys);

                FileInfo oFile = new FileInfo(RMConfigurator.CombineFilePath(objRMconfig.UserDataPath, RMConfigurator.CombineFilePath("PolicyInterface", "POINT_VersionVerifier.xml")));
                if (oFile.Exists && oFile.Length > 0)
                {
                    XElement xDoc = XElement.Load(oFile.FullName, LoadOptions.PreserveWhitespace);
                    IEnumerable<XElement> xPointElements = xDoc.XPathSelectElements("//POINT");
                    foreach (var policyInfoItem in dctPolicyForUpdate)
                    {
                        XElement xPointInfo = xPointElements.FirstOrDefault((item) =>
                        {
                            XAttribute attr = item.Attribute("version");
                            return (attr != null && attr.Value == policyInfoItem.Value);
                        });
                       UpdatePolicyXWebReleseVesrion(policyInfoItem, xPointInfo);
                    }
                }
            }
           
        }

        private void UpdatePolicyXWebReleseVesrion(KeyValuePair<int, string> policyInfoItem, XElement xPointInfo)
        {
            string sSQL;
            if (xPointInfo != null)
            {
                XAttribute xReleaseVersion = xPointInfo.Attribute("ReleaseVersion");
                if (xReleaseVersion != null)
                {
                    int iReleaseVersion = Conversion.CastToType<int>(xReleaseVersion.Value, out bool bCastSuccess);
                    if (bCastSuccess && iReleaseVersion > 0)
                    {
                        // Update DB
                        sSQL = "UPDATE POLICY_X_WEB SET RELEASE_VERSION=" + iReleaseVersion.ToString() + " WHERE POLICY_SYSTEM_ID = " + policyInfoItem.Key.ToString();
                        using DbConnection objCon = DbFactory.GetDbConnection(this.conectionString);
                        objCon.Open();
                        objCon.ExecuteNonQuery(sSQL);
                    }
                }
            }

        }
        #endregion

        #region Delete
        public bool Delete(int policySysId)
        {
            // aaggarwal29: Code mapping changes start
           
            string sTableNm, sTableSuffix, sTableNmForMultiRelationship;
            string sMappingTablePrefix = string.Empty;           
            DbConnection objConn = null;
            string sSQL;
            int iPolicySystemCode = 0, iTableId;
            LocalCache objCache;            
            try
            {               
                objConn = DbFactory.GetDbConnection(this.conectionString);
                objConn.Open();

                if (policySysId > 0)
                {
                    sSQL = "SELECT POLICY_SYSTEM_CODE, TABLE_PREFIX FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + policySysId;
                    using (DbReader oReader = DbFactory.GetDbReader(this.conectionString, sSQL))
                    {                      
                        while (oReader.Read())
                        {
                            iPolicySystemCode = Conversion.ConvertObjToInt(oReader.GetValue("POLICY_SYSTEM_CODE"), this.clientId);
                            sMappingTablePrefix = Conversion.ConvertObjToStr(oReader.GetValue("TABLE_PREFIX"));                                                  
                        }
                    }
                    objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
                    if (iPolicySystemCode == objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE"))
                    {
                        throw new RMAppException(Globalization.GetString("SetUpPolicySystem.DeleteInternalSystem.Error", this.clientId));
                    }
                    sSQL = string.Empty;
                    sSQL = "SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID IN (SELECT RMX_TABLE_ID FROM PS_MAP_TABLES WHERE POLICY_SYSTEM_TYPE_ID = " + iPolicySystemCode + ")";
                    using (DbReader oReader = DbFactory.GetDbReader(this.conectionString, sSQL))
                    {
                        while (oReader.Read())
                        {
                            sTableSuffix = Conversion.ConvertObjToStr(oReader[0]);
                            sTableNm = sMappingTablePrefix + "_" + sTableSuffix;
                            sTableNmForMultiRelationship = sTableNm + "(M)";
                            sSQL = string.Empty;
                            sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME IN ('" + sTableNm + "','" + sTableNmForMultiRelationship + "')";
                            using DbReader oReaderNew = DbFactory.GetDbReader(this.conectionString, sSQL);
                          
                            if (oReaderNew != null && oReaderNew.Read())
                            {
                                iTableId = Conversion.ConvertObjToInt(oReaderNew[0], this.clientId);
                                sSQL = string.Empty;
                                sSQL = "DELETE FROM GLOSSARY WHERE TABLE_ID = " + iTableId;
                                objConn.ExecuteNonQuery(sSQL);
                                sSQL = "DELETE FROM GLOSSARY_TEXT WHERE TABLE_ID =" + iTableId;
                                objConn.ExecuteNonQuery(sSQL);
                            }                              
                        }
                    }
                    sSQL = string.Empty;
                    sSQL = "DELETE FROM POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + policySysId;                 
                    objConn.ExecuteNonQuery(sSQL);
                    sSQL = "DELETE FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID=" + policySysId;
                    objConn.ExecuteNonQuery(sSQL);                  
                    // delete entries from glossary table also
                    //get policy system code first, 
                    // then list of tables to be deleted
                    // then build table name to delete them
                    //delete from policy_code_mapping
                }
                //aaggarwal29: Code mapping changes end
                return true;
            }           
            catch (Exception p_objEx)
            {
                throw new RMAppException("SetUpPolicySystem.Delete.Error", p_objEx);
            }
            finally
            {              
                if (objConn != null)
                {
                    objConn.Dispose();                   
                }
            }
        }
        #endregion

        #region Save
        public bool Save(XmlDocument p_objInputXMLDoc, ref int policySystemId)
        {           
            DbConnection objCon = null;           
            bool bIsNew = false;
            LocalCache objCache = null;
            bool bIsInternalPolicySystem = false;
            StringBuilder sSql = new StringBuilder();
            DbParameter objParameter;
            DbCommand objCmd;
            string operation;
            PolicySystemModel objPolicySystemModel = new PolicySystemModel
            {
                PolicySystemTypeCode = new Codes()
            };
           
            try
            {
                SetPolicySystemModelFromXML(p_objInputXMLDoc, ref bIsNew, out XmlElement objPolicySysXMLEle, out objCache, ref bIsInternalPolicySystem, objPolicySystemModel);
                SetPolicySystemDataDefaultPolicy(objPolicySysXMLEle, objCache, objPolicySystemModel);
                SetDataInquiryPwdDftExm(objPolicySysXMLEle, objPolicySystemModel);
                int iUpdatePolicyEntities = UpdateDefaultPolFlag(objPolicySysXMLEle, objPolicySystemModel);
                operation = CheckOperation(bIsNew, bIsInternalPolicySystem, sSql, objPolicySystemModel);
                objCon = DbFactory.GetDbConnection(this.conectionString);
                objCon.Open();               
                objCmd = objCon.CreateCommand();
                if (operation == "INSERT")
                {
                    policySystemId = Conversion.ConvertObjToInt(objPolicySystemModel.PolicySysId, this.clientId);
                    objParameter = SetParameter(bIsInternalPolicySystem, objCmd, objPolicySystemModel, iUpdatePolicyEntities, "INSERT");
                }

                if (operation == "UPDATE")
                {
                    objParameter = SetParameter(bIsInternalPolicySystem, objCmd, objPolicySystemModel, iUpdatePolicyEntities, "UPDATE");
                }

                objCmd.CommandText = sSql.ToString();
                objCmd.ExecuteNonQuery();

                //Payal:RMA-6233 Ends
                //rupal:start

                if (bIsNew && !bIsInternalPolicySystem)     // aaggarwal29: Code mapping changes start
                {
                    InsertPSMapTablesIntoGlossary(Conversion.CastToType<int>(Conversion.ConvertObjToStr(objPolicySystemModel.PolicySystemTypeCode.Id), out bool bOut), objPolicySystemModel.MappingTablePrefix);
                }               //aaggarwal29: Code mapping changes end
                //rupal:end

                //RUPAL:MITS 33290
                CreateDBViewsForPointClaimBalancing(Conversion.ConvertObjToStr(objPolicySystemModel.PolicySystemTypeCode.Id));
                //RUPAL:MITS 33290
                return true;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException("SetUpPolicySystem.Save.Error", p_objExp);
            }
            finally
            {
                if (objCon != null)
                    objCon.Dispose();               
                if (objCache != null)
                    objCache.Dispose();             
            }
        }

        private static DbParameter SetParameter(bool bIsInternalPolicySystem, DbCommand objCmd, PolicySystemModel objPolicySystemModel, int iUpdatePolicyEntities, string operation)
        {
            DbParameter objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "PolicySysId";
            objParameter.Value = objPolicySystemModel.PolicySysId;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "PolicyName";
            objParameter.Value = objPolicySystemModel.PolicyName;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Domain";
            objParameter.Value = objPolicySystemModel.Domain;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "License";
            objParameter.Value = objPolicySystemModel.License;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Proxy";
            objParameter.Value = objPolicySystemModel.Proxy;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UserName";
            objParameter.Value = objPolicySystemModel.UserName;
            objCmd.Parameters.Add(objParameter);

            if (operation.Equals("INSERT"))
            {
                objParameter = objCmd.CreateParameter();
                objParameter.ParameterName = "Password";
                objParameter.Value = objPolicySystemModel.Password; 
                objCmd.Parameters.Add(objParameter);
            }
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "URLParam";
            objParameter.Value = objPolicySystemModel.URLParam;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultPolicy";
            objParameter.Value = objPolicySystemModel.DefaultPolicy ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "FinancialUpdate";
            objParameter.Value = objPolicySystemModel.FinancialUpdate ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);

            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "PolicyType";
            objParameter.Value = objPolicySystemModel.PolicySystemTypeCode.Id;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "TargetDatabase";
            objParameter.Value = objPolicySystemModel.TargetDatabase;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Version";
            objParameter.Value = objPolicySystemModel.Version;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ClientFileFlag";
            objParameter.Value = objPolicySystemModel.ClientFileFlag;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UseRMAUserForCFW";
            objParameter.Value = objPolicySystemModel.UseRMAUserForCFW ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "CFWUserName";
            objParameter.Value = objPolicySystemModel.CFWUserName;
            objCmd.Parameters.Add(objParameter);
            if (operation.Equals("INSERT"))
            {
                objParameter = objCmd.CreateParameter();
                objParameter.ParameterName = "MappingTablePrefix";   
                objParameter.Value = bIsInternalPolicySystem ? " " : objPolicySystemModel.MappingTablePrefix;
                objCmd.Parameters.Add(objParameter);
            }
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "LocCompny";
            objParameter.Value = objPolicySystemModel.LocCompny;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "MajorPeril";
            objParameter.Value = objPolicySystemModel.MajorPeril;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "InterestList";
            objParameter.Value = objPolicySystemModel.InterestList;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "BusinessEntity";
            objParameter.Value = objPolicySystemModel.BusinessEntity;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "MasterCompany";
            objParameter.Value = objPolicySystemModel.MasterCompany;
            objCmd.Parameters.Add(objParameter);

            if (operation.Equals("INSERT") || objPolicySystemModel.CFWPassword != "##########")
            {
                objParameter = objCmd.CreateParameter();
                objParameter.ParameterName = "CFWPassword";
                objParameter.Value = objPolicySystemModel.CFWPassword;
                objCmd.Parameters.Add(objParameter);
            }
           
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "PointURL";
            objParameter.Value = objPolicySystemModel.PointURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DatatDSNConnStr";
            objParameter.Value = objPolicySystemModel.DatatDSNConnStr;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ClientDSNConnStr";
            objParameter.Value = objPolicySystemModel.ClientDSNConnStr;
            objCmd.Parameters.Add(objParameter);
            //Anu Tennyson : Policy Staging Implementation Starts
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "StagingConnStr";
            objParameter.Value = objPolicySystemModel.StagingConn;
            objCmd.Parameters.Add(objParameter);
            //Anu Tennyson : Ends
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ReleaseVersion";
            objParameter.Value = objPolicySystemModel.ReleaseVersion;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "WSSearchURL";
            objParameter.Value = objPolicySystemModel.WSSearchURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "WSInquiryURL";
            objParameter.Value = objPolicySystemModel.WSInquiryURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "CASServerURL";
            objParameter.Value = objPolicySystemModel.CASServerURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "CASServiceURL";
            objParameter.Value = objPolicySystemModel.CASServiceURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultClmOffice";
            objParameter.Value = objPolicySystemModel.DefaultClmOffice;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultExaminer";
            objParameter.Value = objPolicySystemModel.DefaultExaminer;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultExaminerCD";
            objParameter.Value = objPolicySystemModel.DefaultExaminerCD;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultAdjustor";
            objParameter.Value = objPolicySystemModel.DefaultAdjustor;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "EntryInPMSP0000For";
            objParameter.Value = objPolicySystemModel.EntryInPMSP0000For;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Adjustor";
            objParameter.Value = objPolicySystemModel.Adjustor;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ClmOffice";
            objParameter.Value = objPolicySystemModel.ClmOffice;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Examiner";
            objParameter.Value = objPolicySystemModel.Examiner;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ExaminerCD";
            objParameter.Value = objPolicySystemModel.ExaminerCD;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "ExemptClaimId";
            objParameter.Value = objPolicySystemModel.ExemptClaimId;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UpdatePolicyEntities";
            objParameter.Value = iUpdatePolicyEntities;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UploadVoucher";
            objParameter.Value = objPolicySystemModel.UploadVoucher;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "RealTimeUpload";
            objParameter.Value = objPolicySystemModel.RealTimeUpload;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UploadServiceUrl";
            objParameter.Value = objPolicySystemModel.UploadServiceUrl;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UploadPayee2PMSPAP00";
            objParameter.Value = objPolicySystemModel.UploadPayee2PMSPAP00;
            objCmd.Parameters.Add(objParameter);
            // sranjan9 HMI Gap 2
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "Region";
            objParameter.Value = objPolicySystemModel.Region;
            objCmd.Parameters.Add(objParameter);
            // sranjan9 HMI Gap 2 Ends
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "SearchUserName";
            objParameter.Value = objPolicySystemModel.SearchUserName;
            objCmd.Parameters.Add(objParameter);

            if (operation.Equals("INSERT") || objPolicySystemModel.SearchPassword != "##########")
            {
                objParameter = objCmd.CreateParameter();
                objParameter.ParameterName = "SearchPassword";
                objParameter.Value = objPolicySystemModel.SearchPassword;
                objCmd.Parameters.Add(objParameter);
            }

            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "SearchUserDomain";
            objParameter.Value = objPolicySystemModel.SearchUserDomain;
            objCmd.Parameters.Add(objParameter);

            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "SearchInstance";
            objParameter.Value = objPolicySystemModel.SearchInstance;
            objCmd.Parameters.Add(objParameter);

            //RMA-16980 rgupta221--BEGIN
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "CSAValueType";
            objParameter.Value = objPolicySystemModel.CSAValueType.Id;
            objCmd.Parameters.Add(objParameter);
            //RMA-16980 rgupta221--END
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "SetResBalToZero";
            objParameter.Value = objPolicySystemModel.SetResBalToZero ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);
            //nkatiyar, RMA-57810 start
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultUploadFlag";
            objParameter.Value = objPolicySystemModel.DefaultUploadFlag ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);

            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultAdd";
            objParameter.Value = objPolicySystemModel.DefaultAdd;
            objCmd.Parameters.Add(objParameter);

            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DefaultState";
            objParameter.Value = objPolicySystemModel.DefaultState;
            objCmd.Parameters.Add(objParameter);
            //nkatiyar, RMA-57810 ends
            //akumar970: RMA - 57809 - Start
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "DownloadCovgDefault";
            objParameter.Value = objPolicySystemModel.DownloadAllCoveragesByDefault;
            objCmd.Parameters.Add(objParameter);
            //akumar970: RMA - 57809 - End
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UsePointAPIURL";
            objParameter.Value = objPolicySystemModel.PointAPIURL;
            objCmd.Parameters.Add(objParameter);
            objParameter = objCmd.CreateParameter();
            objParameter.ParameterName = "UsePointAPI";
            objParameter.Value = objPolicySystemModel.UsePointAPI ? "-1" : "0";
            objCmd.Parameters.Add(objParameter);
            return objParameter;
        }

        private string CheckOperation(bool bIsNew, bool bIsInternalPolicySystem, StringBuilder sSql, PolicySystemModel objPolicySystemModel)
        {
            string operation;
            if (bIsNew)
            {
                operation = GetQueryForInsert(bIsInternalPolicySystem, sSql, objPolicySystemModel);
                //aaggarwal29: Code mapping changes end
            }
            else
            {
                operation = GetQueryForUpdate(sSql, objPolicySystemModel);

            }

            return operation;
        }

        private int UpdateDefaultPolFlag(XmlElement objPolicySysXMLEle, PolicySystemModel objPolicySystemModel)
        {
            string sSQL;
            DbConnection objCon;
            int iUpdatePolicyEntities = 0;

            //aaggarwal29: RMA-7701 end
            //dbisht6 mits 36536
            if (string.Equals(objPolicySystemModel.ClientFileFlag.Trim(), "1"))
            {
                if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("UpdatePolicyEntities").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
                {

                    iUpdatePolicyEntities = -1;
                }
                else
                {
                    iUpdatePolicyEntities = 0;
                }
            }        
            if (string.Equals(objPolicySystemModel.ClientFileFlag.Trim(), "0") || string.IsNullOrEmpty(objPolicySystemModel.ClientFileFlag))
            {
                iUpdatePolicyEntities = -1;
            }
            //mits 36536 end
            //smahajan22 mits 36315 end
            if (Conversion.CastToType<bool>(objPolicySysXMLEle.GetElementsByTagName("DefaultPolicy").Item(0).InnerText, out _))
            {
                sSQL = "UPDATE POLICY_X_WEB SET DEFAULT_POL_FLAG =0 WHERE DEFAULT_POL_FLAG = -1";
                objCon = DbFactory.GetDbConnection(this.conectionString);
                objCon.Open();
                objCon.ExecuteNonQuery(sSQL);
                objCon.Close();

            }

            return iUpdatePolicyEntities;


        }

        private static string GetQueryForUpdate(StringBuilder sSql, PolicySystemModel objPolicySystemModel)
        {
            string operation = "UPDATE";
            sSql.Append("UPDATE POLICY_X_WEB SET POLICY_SYSTEM_NAME= ~PolicyName~, ");
            sSql.Append("DOMAIN= ~Domain~, ");
            sSql.Append("LICENSE_KEY= ~License~, ");
            sSql.Append("PROXY= ~Proxy~, ");
            sSql.Append("USERNAME= ~UserName~, ");
            sSql.Append("URL_PARAMETER= ~URLParam~, ");
            sSql.Append("DEFAULT_POL_FLAG= ~DefaultPolicy~, ");
            sSql.Append("FINANCIAL_UPD_FLAG= ~FinancialUpdate~, ");


            sSql.Append("POLICY_SYSTEM_CODE= ~PolicyType~, ");
            sSql.Append("TARGET_DATABASE= ~TargetDatabase~, ");
            sSql.Append("VERSION= ~Version~, ");
            sSql.Append("CLIENTFILE_FLAG = ~ClientFileFlag~, ");
            sSql.Append("USE_RMA_USER= ~UseRMAUserForCFW~, ");
            sSql.Append("CFW_USERNAME= ~CFWUserName~, ");
            sSql.Append("LOC_COMPNY= ~LocCompny~, ");
            sSql.Append("EXCLUDE_MAJOR_PERIL= ~MajorPeril~, ");
            sSql.Append("EXCLUDE_INTEREST= ~InterestList~, ");
            sSql.Append("BUSINESS_ROLES= ~BusinessEntity~, ");
            sSql.Append("Master_Company= ~MasterCompany~, ");
            if (objPolicySystemModel.CFWPassword != "##########")
            {
                sSql.Append("CFW_PASSWORD= ~CFWPassword~, ");

            }
            sSql.Append("POINT_URL= ~PointURL~, ");
            sSql.Append("DATA_DSN_CONN_STR= ~DatatDSNConnStr~, ");
            sSql.Append("CLIENT_DSN_CONN_STR= ~ClientDSNConnStr~, ");
            //Anu Tennyson : Policy Interface Implementation Starts
            sSql.Append("STAGING_DSN_CONN_STR= ~StagingConnStr~, ");
            //Anu Tennyson : Ends
            sSql.Append("RELEASE_VERSION= ~ReleaseVersion~, ");
            sSql.Append("WS_SEARCH_URL= ~WSSearchURL~, ");
            sSql.Append("WS_INQUIRY_URL= ~WSInquiryURL~, ");
            sSql.Append("CAS_SERVER_URL= ~CASServerURL~, ");
            sSql.Append("CAS_SERVICE_URL= ~CASServiceURL~, ");
            sSql.Append("ADDDEFAULT_CLMOFFICE= ~DefaultClmOffice~, ");
            sSql.Append("ADDDEFAULT_EXAMINER= ~DefaultExaminer~, ");
            sSql.Append("ADDDEFAULT_EXAMINERCD= ~DefaultExaminerCD~, ");
            sSql.Append("ADDDEFAULT_ADJUSTOR= ~DefaultAdjustor~, ");
            sSql.Append("ENTRYINPMSP0000FORAL= ~EntryInPMSP0000For~, ");
            sSql.Append("DEFAULT_ADJUSTOR= ~Adjustor~, ");
            sSql.Append("DEFAULT_CLMOFFICE= ~ClmOffice~, ");
            sSql.Append("DEFAULT_EXAMINER= ~Examiner~, ");
            sSql.Append("DEFAULT_EXAMINERCD= ~ExaminerCD~, ");
            sSql.Append("EXEMPTCLAIMID= ~ExemptClaimId~, ");
            sSql.Append("UPLOAD_POLICY_ENTITY_FLAG= ~UpdatePolicyEntities~, ");
            sSql.Append("UPLOAD_VOUCHER_DRFTPMSPAP00= ~UploadVoucher~, ");
            sSql.Append("REAL_TIME_UPLOAD= ~RealTimeUpload~, ");
            sSql.Append("UPLOAD_SERVICE_URL= ~UploadServiceUrl~, ");
            sSql.Append("UPLOAD_PAYEE2_PMSPAP00= ~UploadPayee2PMSPAP00~, "); //rgupta221
                                                                             //sranjan9 Gap 2 HMI
            sSql.Append("WS_PARAM_1= ~Region~ ,");

            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
            sSql.Append("WS_SEARCH_USERNAME= ~SearchUserName~, ");

            if (objPolicySystemModel.SearchPassword != "##########")
            {
                sSql.Append("WS_SEARCH_PASSWORD= ~SearchPassword~, ");
            }           
            sSql.Append("WS_PARAM_3= ~SearchUserDomain~, ");
            //RMA-16980 rgupta221--BEGIN
            sSql.Append("WS_PARAM_2= ~SearchInstance~, ");
            sSql.Append("WS_PARAM_4= ~CSAValueType~, ");
          
            sSql.Append("SET_RES_BAL_TO_ZERO= ~SetResBalToZero~, "); //nkatiyar, RMA-57810

            //RMA-16980 rgupta221--END
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End
            //sranjan9 HMI ends
            //nkatiyar, RMA-57810 starts
            sSql.Append("DEFAULT_UPLOAD_FLAG= ~DefaultUploadFlag~, ");
            sSql.Append("DEFAULT_ADDR_TEXT= ~DefaultAdd~, ");
            sSql.Append("DEFAULT_STATE_CODE= ~DefaultState~, ");
            sSql.Append("AUTO_DWNLD_CVG= ~DownloadCovgDefault~, "); //akumar970: RMA - 57809
                                                                    //nkatiyar, RMA-57810 ends
            sSql.Append("USE_CLIENT_API= ~UsePointAPI~, ");
            sSql.Append("POINT_API_URL= ~UsePointAPIURL~ ");
            sSql.Append(" WHERE POLICY_SYSTEM_ID= ~PolicySysId~ ");
            return operation;
        }

        private string GetQueryForInsert( bool bIsInternalPolicySystem, StringBuilder sSql, PolicySystemModel objPolicySystemModel)
        {
            string operation;
            bool bIsUnique = false;
            // aaggarwal29: Code mapping changes start
            if (!bIsInternalPolicySystem)
            {
                bIsUnique = IsUniqueTablePrefix(objPolicySystemModel.MappingTablePrefix);
            }
            if (bIsUnique || bIsInternalPolicySystem)
            {
                if (objPolicySystemModel.CFWPassword == "##########")
                {
                    objPolicySystemModel.CFWPassword = string.Empty;
                }

                //Rahul--HMI GAP 2 Cyber Life Policy download JIRA RMA 7792 BEGIN
                if (objPolicySystemModel.SearchPassword == "##########")
                {
                    objPolicySystemModel.SearchPassword = string.Empty;
                }
                //Rahul--HMI GAP 2 Cyber Life Policy download JIRA RMA 7792 END

                operation = "INSERT";
                sSql.Append("INSERT INTO POLICY_X_WEB(POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME,DOMAIN,LICENSE_KEY,PROXY,USERNAME,PASSWORD,URL_PARAMETER,DEFAULT_POL_FLAG,FINANCIAL_UPD_FLAG,");
                sSql.Append("POLICY_SYSTEM_CODE,TARGET_DATABASE,VERSION, CLIENTFILE_FLAG,USE_RMA_USER,CFW_USERNAME, TABLE_PREFIX, LOC_COMPNY,EXCLUDE_MAJOR_PERIL,EXCLUDE_INTEREST,BUSINESS_ROLES,Master_Company,CFW_PASSWORD,POINT_URL, DATA_DSN_CONN_STR, CLIENT_DSN_CONN_STR, STAGING_DSN_CONN_STR, RELEASE_VERSION,");
                sSql.Append("WS_SEARCH_URL,WS_INQUIRY_URL,CAS_SERVER_URL,CAS_SERVICE_URL,ADDDEFAULT_CLMOFFICE,ADDDEFAULT_EXAMINER,ADDDEFAULT_EXAMINERCD,ADDDEFAULT_ADJUSTOR,ENTRYINPMSP0000FORAL,DEFAULT_ADJUSTOR,DEFAULT_CLMOFFICE,DEFAULT_EXAMINER,DEFAULT_EXAMINERCD,EXEMPTCLAIMID,UPLOAD_POLICY_ENTITY_FLAG,UPLOAD_VOUCHER_DRFTPMSPAP00,REAL_TIME_UPLOAD,UPLOAD_SERVICE_URL,UPLOAD_PAYEE2_PMSPAP00,WS_PARAM_1,WS_SEARCH_USERNAME,WS_SEARCH_PASSWORD,WS_PARAM_3,WS_PARAM_2,WS_PARAM_4,SET_RES_BAL_TO_ZERO,DEFAULT_UPLOAD_FLAG,DEFAULT_ADDR_TEXT,DEFAULT_STATE_CODE,AUTO_DWNLD_CVG,POINT_API_URL,USE_CLIENT_API)");
                sSql.Append(" VALUES( ~PolicySysId~, ");
                sSql.Append("~PolicyName~, ");
                sSql.Append("~Domain~, ");
                sSql.Append("~License~, ");
                sSql.Append("~Proxy~, ");
                sSql.Append("~UserName~, ");
                sSql.Append("~Password~, ");
                sSql.Append("~URLParam~, ");
                sSql.Append("~DefaultPolicy~, ");
                sSql.Append("~FinancialUpdate~, ");
                sSql.Append("~PolicyType~, ");

                sSql.Append("~TargetDatabase~, ");
                sSql.Append("~Version~, ");
                sSql.Append("~ClientFileFlag~, ");
                sSql.Append("~UseRMAUserForCFW~, ");
                sSql.Append("~CFWUserName~, ");
                sSql.Append("~MappingTablePrefix~, ");
                sSql.Append("~LocCompny~, ");
                sSql.Append("~MajorPeril~, ");
                sSql.Append("~InterestList~, ");
                sSql.Append("~BusinessEntity~, ");
                sSql.Append("~MasterCompany~, ");
                sSql.Append("~CFWPassword~, ");
                sSql.Append("~PointURL~, ");
                sSql.Append("~DatatDSNConnStr~, ");
                sSql.Append("~ClientDSNConnStr~, ");
                //Anu Tennyson : Policy Staging Implementation Starts
                sSql.Append("~StagingConnStr~, ");
                //Anu Tennyson : Ends
                sSql.Append("~ReleaseVersion~, ");
                sSql.Append("~WSSearchURL~, ");
                sSql.Append("~WSInquiryURL~, ");
                sSql.Append("~CASServerURL~, ");
                sSql.Append("~CASServiceURL~, ");
                sSql.Append("~DefaultClmOffice~, ");
                sSql.Append("~DefaultExaminer~, ");
                sSql.Append("~DefaultExaminerCD~, ");
                sSql.Append("~DefaultAdjustor~, ");
                sSql.Append("~EntryInPMSP0000For~, ");
                sSql.Append("~Adjustor~, ");
                sSql.Append("~ClmOffice~, ");
                sSql.Append("~Examiner~, ");
                sSql.Append("~ExaminerCD~, ");
                sSql.Append("~ExemptClaimId~, ");
                sSql.Append("~UpdatePolicyEntities~, ");
                sSql.Append("~UploadVoucher~, ");
                sSql.Append("~RealTimeUpload~, ");
                sSql.Append("~UploadServiceUrl~, ");
                sSql.Append("~UploadPayee2PMSPAP00~, ");
                //Payal:RMA-6233 Ends
                //sranjan9 -Gap 2 HMI
                sSql.Append("~Region~ , ");
                //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
                sSql.Append("~SearchUserName~, ");
                sSql.Append("~SearchPassword~, ");
                sSql.Append("~SearchUserDomain~, ");
                //RMA-16980 rgupta221--BEGIN
                sSql.Append("~SearchInstance~, ");
                sSql.Append("~CSAValueType~,  ");
                sSql.Append("~SetResBalToZero~,  ");

                sSql.Append("~DefaultUploadFlag~, "); //nkatiyar, RMA-57810
                sSql.Append("~DefaultAdd~, "); //nkatiyar, RMA-57810
                                               //  sSql.Append("~DefaultState~ )"); //nkatiyar, RMA-57810

                sSql.Append("~DefaultState~, ");

                sSql.Append("~DownloadCovgDefault~, "); //akumar970: RMA - 57809 

                sSql.Append("~UsePointAPIURL~, ");
                sSql.Append("~UsePointAPI~ )");
                //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End
                //Ends -sranjan9 -HMI
            }
            else
            {

                throw new RMAppException(Globalization.GetString("SetUpPolicySystem.Save.NotAUniqueName", this.clientId));
            }

            return operation;
        }

        private void SetDataInquiryPwdDftExm(XmlElement objPolicySysXMLEle, PolicySystemModel objPolicySystemModel)
        {
            if (string.IsNullOrEmpty(objPolicySystemModel.Domain))
            {
                objPolicySystemModel.Domain = "0";
            }

            //Payal:RMA-6233 ends               
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
            if (!string.IsNullOrEmpty(objPolicySysXMLEle.GetElementsByTagName("InquiryPassword").Item(0).InnerText))
            {
                objPolicySystemModel.CFWPassword = objPolicySysXMLEle.GetElementsByTagName("InquiryPassword").Item(0).InnerText;
            }
            else
            {
                objPolicySystemModel.CFWPassword = objPolicySysXMLEle.GetElementsByTagName("CFWUserPassword").Item(0).InnerText;
            }
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End
            objPolicySystemModel.PointURL = objPolicySysXMLEle.GetElementsByTagName("PointURL").Item(0).InnerText;
            objPolicySystemModel.PointAPIURL = objPolicySysXMLEle.GetElementsByTagName("UsePointAPIURL").Item(0).InnerText;
            objPolicySystemModel.DatatDSNConnStr = objPolicySysXMLEle.GetElementsByTagName("DataDSNConnStr").Item(0).InnerText;
            objPolicySystemModel.ClientDSNConnStr = objPolicySysXMLEle.GetElementsByTagName("ClientDSNConnStr").Item(0).InnerText;
            //Anu Tennyson : Staging Implementation Starts
            objPolicySystemModel.StagingConn = objPolicySysXMLEle.GetElementsByTagName("StagingConn").Item(0).InnerText;
            //Anu Tennyson : Ends
            objPolicySystemModel.ReleaseVersion = GetVersionDetails(objPolicySysXMLEle.GetElementsByTagName("PolicySystemType").Item(0).Attributes["codeid"].Value, "ReleaseVersion", objPolicySysXMLEle.GetElementsByTagName("Version").Item(0).InnerText);
            //smahajan22 mits 36315 start 

            objPolicySystemModel.DefaultClmOffice = objPolicySysXMLEle.GetElementsByTagName("DefaultClmOffice").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.DefaultClmOffice))
            {
                objPolicySystemModel.DefaultClmOffice = "0";
            }
            objPolicySystemModel.DefaultExaminer = objPolicySysXMLEle.GetElementsByTagName("DefaultExaminer").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.DefaultExaminer))
            {
                objPolicySystemModel.DefaultExaminer = "0";
            }
            objPolicySystemModel.DefaultExaminerCD = objPolicySysXMLEle.GetElementsByTagName("DefaultExaminerCD").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.DefaultExaminerCD))
            {
                objPolicySystemModel.DefaultExaminerCD = "0";
            }
            objPolicySystemModel.DefaultAdjustor = objPolicySysXMLEle.GetElementsByTagName("DefaultAdjustor").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.DefaultAdjustor))
            {
                objPolicySystemModel.DefaultAdjustor = "0";
            }
            objPolicySystemModel.EntryInPMSP0000For = objPolicySysXMLEle.GetElementsByTagName("EntryInPMSP0000For").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.EntryInPMSP0000For))
            {
                objPolicySystemModel.EntryInPMSP0000For = "0";
            }
            objPolicySystemModel.Adjustor = objPolicySysXMLEle.GetElementsByTagName("Adjustor").Item(0).InnerText;
            objPolicySystemModel.ClmOffice = objPolicySysXMLEle.GetElementsByTagName("ClmOffice").Item(0).InnerText;
            objPolicySystemModel.Examiner = objPolicySysXMLEle.GetElementsByTagName("Examiner").Item(0).InnerText;
            objPolicySystemModel.ExaminerCD = objPolicySysXMLEle.GetElementsByTagName("ExaminerCD").Item(0).InnerText;
            objPolicySystemModel.ExemptClaimId = objPolicySysXMLEle.GetElementsByTagName("ExemptClaimId").Item(0).InnerText;

            if (string.IsNullOrEmpty(objPolicySystemModel.ExemptClaimId))
            {
                objPolicySystemModel.ExemptClaimId = "0";
            }
            //  start - Added by Nikhil.Upload voucher amount setting
            objPolicySystemModel.UploadVoucher = objPolicySysXMLEle.GetElementsByTagName("UploadVoucher").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.UploadVoucher))
            {
                objPolicySystemModel.UploadVoucher = "0";
            }
            //  end - Added by Nikhil.Upload voucher amount setting
            //aaggarwal29: RMA-7701 start
            objPolicySystemModel.UploadPayee2PMSPAP00 = objPolicySysXMLEle.GetElementsByTagName("Payee2inPMSPAP00").Item(0).InnerText;
            if (string.IsNullOrEmpty(objPolicySystemModel.UploadPayee2PMSPAP00))
            {
                objPolicySystemModel.UploadPayee2PMSPAP00 = "0";
            }           
        }

        private static void SetPolicySystemDataDefaultPolicy(XmlElement objPolicySysXMLEle, LocalCache objCache, PolicySystemModel objPolicySystemModel)
        {
            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("DefaultPolicy").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.DefaultPolicy = true;
            }
            else
            {
                objPolicySystemModel.DefaultPolicy = false;
            }

            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("SetResBalToZero").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.SetResBalToZero = true;
            }
            else
            {
                objPolicySystemModel.SetResBalToZero = false;
            }

            //nkatiyar, RMA-57810 start
            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("DefaultUploadFlag").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.DefaultUploadFlag = true;
            }
            else
            {
                objPolicySystemModel.DefaultUploadFlag = false;
            }
            if (!string.IsNullOrEmpty(objPolicySysXMLEle.GetElementsByTagName("DefaultAdd").Item(0).InnerText))
            {
                objPolicySystemModel.DefaultAdd = objPolicySysXMLEle.GetElementsByTagName("DefaultAdd").Item(0).InnerText;
            }

            if (!string.IsNullOrEmpty(objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0).InnerText))
            {
                objPolicySystemModel.DefaultState = Conversion.ConvertObjToStr(objCache.GetStateRowID(objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0).InnerText));
                //nkatiyar, RMA-64944 starts
                if (objPolicySystemModel.DefaultState == "0" && int.TryParse(objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0).InnerText, out _))
                {
                    objPolicySystemModel.DefaultState = objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0).InnerText;
                }
                //nkatiyar, RMA-64944 ends
            }
            //nkatiyar, RMA-57810 end


            //akumar970: RMA - 57809 - Start
            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("DownloadCovgDefault").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.DownloadAllCoveragesByDefault = "-1";
            }
            else
            {
                objPolicySystemModel.DownloadAllCoveragesByDefault = "0";
            }
            //akumar970: RMA - 57809 - End



            //Payal:RMA-6233 Starts
            objPolicySystemModel.UploadServiceUrl = objPolicySysXMLEle.GetElementsByTagName("UploadServiceUrl").Item(0).InnerText;

            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("RealTimeUpload").Item(0).InnerText.Trim(), "-1"))
            {
                objPolicySystemModel.RealTimeUpload = "-1";
            }
            else
            {
                objPolicySystemModel.RealTimeUpload = "0";
            }
        }

        private void SetPolicySystemModelFromXML(XmlDocument p_objInputXMLDoc, ref bool bIsNew, out XmlElement objPolicySysXMLEle, out LocalCache objCache, ref bool bIsInternalPolicySystem, PolicySystemModel objPolicySystemModel)
        {
            objPolicySysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicyInterface/PolicySys");

            objPolicySystemModel.PolicySysId = objPolicySysXMLEle.GetElementsByTagName("policysystemid").Item(0).InnerText;

            if (string.IsNullOrEmpty(objPolicySystemModel.PolicySysId) || Conversion.ConvertStrToInteger(objPolicySystemModel.PolicySysId) < 0 || Conversion.ConvertStrToInteger(objPolicySystemModel.PolicySysId) == 0)
            {
                bIsNew = true;
                objPolicySystemModel.PolicySysId = Claims.Common.Utilities.GetNextUID(this.conectionString, "POLICY_X_WEB", this.clientId).ToString();
            }

            objPolicySystemModel.PolicyName = objPolicySysXMLEle.GetElementsByTagName("PolicySysName").Item(0).InnerText;
            objPolicySystemModel.Domain = objPolicySysXMLEle.GetElementsByTagName("Domain").Item(0).InnerText;
            objPolicySystemModel.License = RMCryptography.EncryptString(objPolicySysXMLEle.GetElementsByTagName("License").Item(0).InnerText);
            objPolicySystemModel.Proxy = objPolicySysXMLEle.GetElementsByTagName("Proxy").Item(0).InnerText;
            objPolicySystemModel.UserName = objPolicySysXMLEle.GetElementsByTagName("UserName").Item(0).InnerText;
            objPolicySystemModel.Password = RMCryptography.EncryptString(objPolicySysXMLEle.GetElementsByTagName("Password").Item(0).InnerText);
            objPolicySystemModel.URLParam = objPolicySysXMLEle.GetElementsByTagName("URLParam").Item(0).InnerText;
            objPolicySystemModel.TargetDatabase = objPolicySysXMLEle.GetElementsByTagName("TargetDatabase").Item(0).InnerText;
            objPolicySystemModel.ClientFileFlag = objPolicySysXMLEle.GetElementsByTagName("ClientFileFlag").Item(0).InnerText;
            objPolicySystemModel.Version = objPolicySysXMLEle.GetElementsByTagName("Version").Item(0).InnerText;
            objPolicySystemModel.LocCompny = objPolicySysXMLEle.GetElementsByTagName("LocCompny").Item(0).InnerText;
            objPolicySystemModel.MasterCompany = objPolicySysXMLEle.GetElementsByTagName("MasterCompany").Item(0).InnerText;
            objPolicySystemModel.InterestList = objPolicySysXMLEle.GetElementsByTagName("IntertestList").Item(0).InnerText;
            objPolicySystemModel.MajorPeril = objPolicySysXMLEle.GetElementsByTagName("MajorPerils").Item(0).InnerText;
            objPolicySystemModel.BusinessEntity = objPolicySysXMLEle.GetElementsByTagName("BusinessEntities").Item(0).InnerText;

            objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
            //rupal:start,              
            objPolicySystemModel.PolicySystemTypeCode.Id = Conversion.ConvertStrToInteger(((XmlElement)(objPolicySysXMLEle.GetElementsByTagName("PolicySystemType").Item(0))).GetAttribute("codeid"));

            if (bIsNew && (objPolicySystemModel.PolicySystemTypeCode.Id == objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE")))
            {
                bIsInternalPolicySystem = true;
                int iInternalSystemId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.conectionString, "SELECT POLICY_SYSTEM_ID FROM POLICY_X_WEB WHERE POLICY_SYSTEM_CODE= " + objCache.GetCodeId(CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.RMA), "POLICY_SYSTEM_TYPE")), this.clientId);

                if (iInternalSystemId > 0)
                {
                    throw new RMAppException(Globalization.GetString("SetUpPolicySystem.InternalSystemExists.Error", this.clientId));
                }
            }

            //rupal:end
            objPolicySystemModel.MappingTablePrefix = objPolicySysXMLEle.GetElementsByTagName("MappingTablePrefix").Item(0).InnerText; // aaggarwal29: Code mapping change
            objPolicySystemModel.WSSearchURL = objPolicySysXMLEle.GetElementsByTagName("WSSearchURL").Item(0).InnerText;
            objPolicySystemModel.WSInquiryURL = objPolicySysXMLEle.GetElementsByTagName("WSInquiryURL").Item(0).InnerText;
            objPolicySystemModel.CASServerURL = objPolicySysXMLEle.GetElementsByTagName("CASServerURL").Item(0).InnerText;
            objPolicySystemModel.CASServiceURL = objPolicySysXMLEle.GetElementsByTagName("CASServiceURL").Item(0).InnerText;
            //added by sranjan9 Gap 2 HMI
            objPolicySystemModel.Region = objPolicySysXMLEle.GetElementsByTagName("CyberRegion").Item(0).InnerText;
            objPolicySystemModel.CyberMasterCompany = objPolicySysXMLEle.GetElementsByTagName("CyberMasterCompany").Item(0).InnerText;

            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin

            objPolicySystemModel.SearchUserName = objPolicySysXMLEle.GetElementsByTagName("SearchUserName").Item(0).InnerText;
            objPolicySystemModel.SearchPassword = objPolicySysXMLEle.GetElementsByTagName("SearchPassword").Item(0).InnerText;
            objPolicySystemModel.SearchUserDomain = objPolicySysXMLEle.GetElementsByTagName("SearchUserDomain").Item(0).InnerText;
            objPolicySystemModel.SearchInstance = objPolicySysXMLEle.GetElementsByTagName("SearchInstance").Item(0).InnerText;
            //RMA-16980 rgupta221--BEGIN
            if (objPolicySystemModel.CSAValueType == null)
            {
                objPolicySystemModel.CSAValueType = new Codes
                {
                    Id = Conversion.ConvertStrToInteger(((XmlElement)(objPolicySysXMLEle.GetElementsByTagName("CSAValueType").Item(0))).GetAttribute("codeid"))
                };
            }

            objPolicySystemModel.CSAValueType.Id = Conversion.ConvertStrToInteger(((XmlElement)(objPolicySysXMLEle.GetElementsByTagName("CSAValueType").Item(0))).GetAttribute("codeid"));

            //RMA-16980 rgupta221--END
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End

            if (!string.IsNullOrEmpty(objPolicySystemModel.CyberMasterCompany))
            {
                objPolicySystemModel.MasterCompany = objPolicySystemModel.CyberMasterCompany;
            }
            //end -sranjan9
            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("FinancialUpdate").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.FinancialUpdate = true;
            }
            else
            {
                objPolicySystemModel.FinancialUpdate = false;
            }
            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("UsePointAPI").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.UsePointAPI = true;
            }
            else
            {
                objPolicySystemModel.UsePointAPI = false;
            }
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
            SetCFWUserName(objPolicySysXMLEle, objPolicySystemModel);
        }

        private  void SetCFWUserName(XmlElement objPolicySysXMLEle, PolicySystemModel objPolicySystemModel)
        {
            if (!string.IsNullOrEmpty(objPolicySysXMLEle.GetElementsByTagName("InquiryUserName").Item(0).InnerText))
            {
                objPolicySystemModel.CFWUserName = objPolicySysXMLEle.GetElementsByTagName("InquiryUserName").Item(0).InnerText;
            }
            else
            {
                objPolicySystemModel.CFWUserName = objPolicySysXMLEle.GetElementsByTagName("CFWUserName").Item(0).InnerText;
            }

            if (string.Equals(objPolicySysXMLEle.GetElementsByTagName("UseRMAUserForCFW").Item(0).InnerText, "true", StringComparison.InvariantCultureIgnoreCase))
            {
                objPolicySystemModel.UseRMAUserForCFW = true;
            }
            else
            {
                objPolicySystemModel.UseRMAUserForCFW = false;
            }
        }

        #endregion

        #region Update Password
        public bool UpdatePassword(XmlDocument p_objInputXMLDoc)
        {
            string sSQL;
            DbConnection objCon = null;
            string sPolicySysId;
            XmlElement objPolicySysXMLEle;
            string sPassword;

            try
            {

                objPolicySysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicyInterface/PolicySys/ChangePassword");
                sPolicySysId = objPolicySysXMLEle.GetElementsByTagName("policysystemid").Item(0).InnerText;
                if (sPolicySysId == "")
                {
                    throw new RMAppException(Globalization.GetString("SetUpPolicySystem.GetById.NoRecordsFound", this.clientId));
                }              
                sPassword = RMCryptography.EncryptString(objPolicySysXMLEle.GetElementsByTagName("NewPassword").Item(0).InnerText);
                sSQL = "UPDATE POLICY_X_WEB SET PASSWORD='" + sPassword + "'" +
                         " WHERE POLICY_SYSTEM_ID=" + sPolicySysId;

                objCon = DbFactory.GetDbConnection(this.conectionString);
                objCon.Open();
                objCon.ExecuteNonQuery(sSQL);

                return true;

            }            
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SetUpPolicySystem.Save.Error", this.clientId), p_objExp);
            }
            finally
            {
                if (objCon != null)
                    objCon.Dispose();
            }
        }
        #endregion

        #region Validate DSN
        public bool IsValidPolicyDSN(string[] sDSNDetails, int p_iPolicySystemId, out string sConnectionString)
        {
            string sConnPwd, sDSNField = string.Empty;
         
            sConnectionString = string.Empty;
            if (sDSNDetails[5] == "##########" && p_iPolicySystemId != 0)
            {
                if (sDSNDetails[6] == "DataDSN")
                {
                    sDSNField = "DATA_DSN_CONN_STR";
                }
                else if (sDSNDetails[6] == "ClientDSN")
                {
                    sDSNField = "CLIENT_DSN_CONN_STR";
                }
                else if (sDSNDetails[6] == "StagingConn")
                {
                    sDSNField = "STAGING_DSN_CONN_STR";
                }

                sConnPwd = RMCryptography.DecryptString(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.conectionString, "select " + sDSNField + " from POLICY_X_WEB WHERE POLICY_SYSTEM_ID=" + p_iPolicySystemId)));
                if (string.IsNullOrEmpty(sConnPwd))
                {                        
                    throw new RMAppException(Globalization.GetString("Password not set for the connection string"));
                }
                sDSNDetails[5] = sConnPwd.Substring(sConnPwd.ToUpper().IndexOf("PWD=") + 4).Replace(";", "");
            }
            sConnectionString = CreatePolSysConnectionString(sDSNDetails);
            if (sDSNDetails[6] == "StagingConn")
            {
                using DbConnection objStgConnection = DbFactory.GetDbConnection(sConnectionString);
                objStgConnection.Open();
                if (objStgConnection.State == System.Data.ConnectionState.Open)
                {
                    objStgConnection.Close();
                    return true;
                }
            }
            using DbReader objRdr = DbFactory.GetDbReader(sConnectionString, "SELECT * FROM PMSPCL42 WHERE 0 = 1");
            return true;            
           
        }
        #endregion

        #region GET BY ID
        public XmlDocument GetById(XmlDocument p_objInputXMLDoc)
        {
            string sSQL;
            DbReader objDbReader = null;
            string sPolicySysRowId;
            XmlElement objPolicySysXMLEle;
           
            LocalCache objLocalCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings); //Beg rgupta221 JIRA RMA-16980         
            try
            {
                objPolicySysXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicyInterface/PolicySys");
                sPolicySysRowId = objPolicySysXMLEle.GetElementsByTagName("policysystemid").Item(0).InnerText;
                if (sPolicySysRowId != "")
                {
                    //RUPAL:POLICY INTERFACE CHANGE
                    sSQL = "SELECT POLICY_X_WEB.*,CODES_TEXT.CODE_DESC FROM POLICY_X_WEB INNER JOIN CODES_TEXT ON POLICY_X_WEB.POLICY_SYSTEM_CODE = CODES_TEXT.CODE_ID  WHERE POLICY_SYSTEM_ID = " + sPolicySysRowId;
                    objDbReader = DbFactory.GetDbReader(this.conectionString, sSQL);

                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                        {
                            SetXmlData(objDbReader, sPolicySysRowId, objPolicySysXMLEle, objLocalCache);

                        }
                    }
                    else
                        throw new RMAppException(Globalization.GetString("SetUpPolicySystem.GetById.NoRecordsFound", this.clientId));
                }

                return p_objInputXMLDoc;
            }            
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SetUpPolicySystem.GetById.Error", this.clientId), p_objExp);
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
                if (objLocalCache != null)
                    objLocalCache.Dispose();               
            }
        }

        private void SetXmlData(DbReader objDbReader, string sPolicySysRowId, XmlElement objPolicySysXMLEle, LocalCache objLocalCache)
        {            
            string sConnectionStr, sDataDSN = string.Empty, sDataUser = string.Empty, sDataPwd = string.Empty, sDataLibraryList = string.Empty, sServerNm = string.Empty, sDriverNm = string.Empty;
            objPolicySysXMLEle.GetElementsByTagName("PolicySysName").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["POLICY_SYSTEM_NAME"]);
            objPolicySysXMLEle.GetElementsByTagName("MappingTablePrefix").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["TABLE_PREFIX"]); // aaggarwal29: Code mapping change
            objPolicySysXMLEle.GetElementsByTagName("Domain").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DOMAIN"].ToString());
            objPolicySysXMLEle.GetElementsByTagName("License").Item(0).InnerText = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDbReader["LICENSE_KEY"].ToString()));
            objPolicySysXMLEle.GetElementsByTagName("Proxy").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["PROXY"]);
            objPolicySysXMLEle.GetElementsByTagName("UserName").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["USERNAME"]);
            objPolicySysXMLEle.GetElementsByTagName("Password").Item(0).InnerText = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDbReader["PASSWORD"]));
            objPolicySysXMLEle.GetElementsByTagName("URLParam").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["URL_PARAMETER"]);
            objPolicySysXMLEle.GetElementsByTagName("FinancialUpdate").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["FINANCIAL_UPD_FLAG"]);
            objPolicySysXMLEle.GetElementsByTagName("UsePointAPI").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["USE_CLIENT_API"]);

            objPolicySysXMLEle.GetElementsByTagName("DefaultPolicy").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_POL_FLAG"]);
            objPolicySysXMLEle.GetElementsByTagName("SetResBalToZero").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["SET_RES_BAL_TO_ZERO"]);
            objPolicySysXMLEle.GetElementsByTagName("DefaultUploadFlag").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_UPLOAD_FLAG"]); //nkatiyar, RMA-57810
            objPolicySysXMLEle.GetElementsByTagName("DownloadCovgDefault").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["AUTO_DWNLD_CVG"]); //akumar970: RMA - 57809
            objPolicySysXMLEle.GetElementsByTagName("policysystemid").Item(0).InnerText = sPolicySysRowId;
            objPolicySysXMLEle.GetElementsByTagName("UsePointAPIURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["POINT_API_URL"]);
            if (objPolicySysXMLEle.GetElementsByTagName("RealTimeUpload").Count > 0) //Payal: RMA:7506
                objPolicySysXMLEle.GetElementsByTagName("RealTimeUpload").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["REAL_TIME_UPLOAD"]); //Payal:RMA-6233

            if (objPolicySysXMLEle.GetElementsByTagName("UploadServiceUrl").Count > 0) //Payal: RMA:7506
                objPolicySysXMLEle.GetElementsByTagName("UploadServiceUrl").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["UPLOAD_SERVICE_URL"]); //Payal:RMA-6233

            //rupal:start
            ((XmlElement)(objPolicySysXMLEle.GetElementsByTagName("PolicySystemType").Item(0))).SetAttribute("codeid", Conversion.ConvertObjToStr(objDbReader["POLICY_SYSTEM_CODE"]));
            objPolicySysXMLEle.GetElementsByTagName("PolicySystemType").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CODE_DESC"]);
            //rupal:end
            objPolicySysXMLEle.GetElementsByTagName("TargetDatabase").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["TARGET_DATABASE"]);
            objPolicySysXMLEle.GetElementsByTagName("LocCompny").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["LOC_COMPNY"]);
            objPolicySysXMLEle.GetElementsByTagName("MasterCompany").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["Master_Company"]);
            objPolicySysXMLEle.GetElementsByTagName("BusinessEntities").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["BUSINESS_ROLES"]);
            objPolicySysXMLEle.GetElementsByTagName("MajorPerils").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["EXCLUDE_MAJOR_PERIL"]);
            objPolicySysXMLEle.GetElementsByTagName("IntertestList").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["EXCLUDE_INTEREST"]);

            objPolicySysXMLEle.GetElementsByTagName("ClientFileFlag").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CLIENTFILE_FLAG"]);
            objPolicySysXMLEle.GetElementsByTagName("UseRMAUserForCFW").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["USE_RMA_USER"]);
            objPolicySysXMLEle.GetElementsByTagName("CFWUserName").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CFW_USERNAME"]);
            objPolicySysXMLEle.GetElementsByTagName("CFWUserPassword").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CFW_PASSWORD"]);
            objPolicySysXMLEle.GetElementsByTagName("PointURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["POINT_URL"]);
            objPolicySysXMLEle.GetElementsByTagName("Version").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["VERSION"]);

            SetXmlDataWSSearchUrls(objDbReader, objPolicySysXMLEle, objLocalCache);

            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download End
            if (objPolicySysXMLEle.GetElementsByTagName("CASServerURL").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("CASServerURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CAS_SERVER_URL"]);

            if (objPolicySysXMLEle.GetElementsByTagName("CASServiceURL").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("CASServiceURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CAS_SERVICE_URL"]);

            XmlNode oNew = objPolicySysXMLEle.SelectSingleNode("Versions");
            oNew.Attributes["Type"].Value = Conversion.ConvertObjToStr(objDbReader["POLICY_SYSTEM_CODE"]);
            GetVersionDetails(objPolicySysXMLEle.SelectSingleNode("Versions"));

            objPolicySysXMLEle.GetElementsByTagName("DataDSNConnStr").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DATA_DSN_CONN_STR"]);
            objPolicySysXMLEle.GetElementsByTagName("ClientDSNConnStr").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CLIENT_DSN_CONN_STR"]);
            //Anu Tennyson : Policy Staging Implementation Starts
            objPolicySysXMLEle.GetElementsByTagName("StagingConn").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["STAGING_DSN_CONN_STR"]);
            //Anu Tennyson Ends

            if (objPolicySysXMLEle.GetElementsByTagName("DSNType").Item(0) != null) // Function called from Add DSN details
            {
                if (objPolicySysXMLEle.GetElementsByTagName("DSNType").Item(0).InnerText == "DataDSN")
                {
                    sConnectionStr = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDbReader["DATA_DSN_CONN_STR"]));
                    GetConnectionFields(sConnectionStr, ref sServerNm, ref sDataDSN, ref sDataLibraryList, ref sDriverNm, ref sDataUser, ref sDataPwd);
                }
                else if (objPolicySysXMLEle.GetElementsByTagName("DSNType").Item(0).InnerText == "ClientDSN")
                {
                    sConnectionStr = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDbReader["CLIENT_DSN_CONN_STR"]));
                    GetConnectionFields(sConnectionStr, ref sServerNm, ref sDataDSN, ref sDataLibraryList, ref sDriverNm, ref sDataUser, ref sDataPwd);
                }
                else if (objPolicySysXMLEle.GetElementsByTagName("DSNType").Item(0).InnerText == "StagingConn")
                {
                    sConnectionStr = RMCryptography.DecryptString(Conversion.ConvertObjToStr(objDbReader["STAGING_DSN_CONN_STR"]));
                    GetConnectionFields(sConnectionStr, ref sServerNm, ref sDataDSN, ref sDataLibraryList, ref sDriverNm, ref sDataUser, ref sDataPwd);
                }
                objPolicySysXMLEle.GetElementsByTagName("DataDriverNm").Item(0).InnerText = sDriverNm;
                objPolicySysXMLEle.GetElementsByTagName("DataServerNm").Item(0).InnerText = sServerNm;
                objPolicySysXMLEle.GetElementsByTagName("DataLibraryList").Item(0).InnerText = sDataLibraryList;
                objPolicySysXMLEle.GetElementsByTagName("DataDSN").Item(0).InnerText = sDataDSN;
                objPolicySysXMLEle.GetElementsByTagName("DataDSNUser").Item(0).InnerText = sDataUser;
                objPolicySysXMLEle.GetElementsByTagName("DataDSNPwd").Item(0).InnerText = sDataPwd;
            }

            //smahajan22 mits 36315 start

            if (objPolicySysXMLEle.GetElementsByTagName("DefaultClmOffice").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("DefaultClmOffice").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["ADDDEFAULT_CLMOFFICE"]);

            if (objPolicySysXMLEle.GetElementsByTagName("DefaultExaminer").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("DefaultExaminer").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["ADDDEFAULT_EXAMINER"]);

            if (objPolicySysXMLEle.GetElementsByTagName("DefaultExaminerCD").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("DefaultExaminerCD").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["ADDDEFAULT_EXAMINERCD"]);

            SetXmlDataDefaultAdjustor(objDbReader, objPolicySysXMLEle, objLocalCache);
            //nkatiyar, RMA-57810 end            
        }

        private void SetXmlDataDefaultAdjustor(DbReader objDbReader, XmlElement objPolicySysXMLEle, LocalCache objLocalCache)
        {
            string sStateCode;
            string sStateDesc;

            if (objPolicySysXMLEle.GetElementsByTagName("DefaultAdjustor").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("DefaultAdjustor").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["ADDDEFAULT_ADJUSTOR"]);

            if (objPolicySysXMLEle.GetElementsByTagName("EntryInPMSP0000For").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("EntryInPMSP0000For").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["ENTRYINPMSP0000FORAL"]);

            if (objPolicySysXMLEle.GetElementsByTagName("Adjustor").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("Adjustor").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_ADJUSTOR"]);

            if (objPolicySysXMLEle.GetElementsByTagName("ClmOffice").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("ClmOffice").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_CLMOFFICE"]);

            if (objPolicySysXMLEle.GetElementsByTagName("Examiner").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("Examiner").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_EXAMINER"]);

            if (objPolicySysXMLEle.GetElementsByTagName("ExaminerCD").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("ExaminerCD").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_EXAMINERCD"]);

            if (objPolicySysXMLEle.GetElementsByTagName("ExemptClaimId").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("ExemptClaimId").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["EXEMPTCLAIMID"]);

            if (objPolicySysXMLEle.GetElementsByTagName("UpdatePolicyEntities").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("UpdatePolicyEntities").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["UPLOAD_POLICY_ENTITY_FLAG"]);
            //smahajan22 mits 36315 end
            //start - Added by Nikhil.Upload voucher amount setting
            if (objPolicySysXMLEle.GetElementsByTagName("UploadVoucher").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("UploadVoucher").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["UPLOAD_VOUCHER_DRFTPMSPAP00"]);
            //End - Added by Nikhil.Upload voucher amount setting
            //aaggarwal29 :RMA-7701 start
            if (objPolicySysXMLEle.GetElementsByTagName("Payee2inPMSPAP00").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("Payee2inPMSPAP00").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["UPLOAD_PAYEE2_PMSPAP00"]);
            //aaggarwal29 :RMA-7701 end
            //nkatiyar, RMA-57810 start
            if (objPolicySysXMLEle.GetElementsByTagName("DefaultAdd").Item(0) != null)
                objPolicySysXMLEle.GetElementsByTagName("DefaultAdd").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["DEFAULT_ADDR_TEXT"]);
            if (objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0) != null)
            {
                sStateCode = Conversion.ConvertObjToStr(objDbReader["DEFAULT_STATE_CODE"]);
                sStateDesc = objLocalCache.GetStateCode(Conversion.ConvertObjToInt(sStateCode, this.clientId));
                //nkatiyar, RMA-64944
                if (string.IsNullOrEmpty(sStateDesc) && sStateCode != "0")
                {                   
                    sStateDesc = sStateCode;                    
                }
                objPolicySysXMLEle.GetElementsByTagName("DefaultState").Item(0).InnerText = sStateDesc;
            }
        }

        private void SetXmlDataWSSearchUrls(DbReader objDbReader, XmlElement objPolicySysXMLEle, LocalCache objLocalCache)
        {
            if (objPolicySysXMLEle.GetElementsByTagName("WSSearchURL").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("WSSearchURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_SEARCH_URL"]);

            if (objPolicySysXMLEle.GetElementsByTagName("WSInquiryURL").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("WSInquiryURL").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_INQUIRY_URL"]);

            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
            if (objPolicySysXMLEle.GetElementsByTagName("CyberRegion").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("CyberRegion").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_PARAM_1"]);
            if (objPolicySysXMLEle.GetElementsByTagName("SearchUserName").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("SearchUserName").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_SEARCH_USERNAME"]);
            if (objPolicySysXMLEle.GetElementsByTagName("SearchPassword").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("SearchPassword").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_SEARCH_PASSWORD"]);
            if (objPolicySysXMLEle.GetElementsByTagName("SearchUserDomain").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("SearchUserDomain").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_PARAM_3"]);
            if (objPolicySysXMLEle.GetElementsByTagName("SearchInstance").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("SearchInstance").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["WS_PARAM_2"]);
            if (objPolicySysXMLEle.GetElementsByTagName("InquiryUserName").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("InquiryUserName").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CFW_USERNAME"]);
            if (objPolicySysXMLEle.GetElementsByTagName("InquiryPassword").Count > 0)
                objPolicySysXMLEle.GetElementsByTagName("InquiryPassword").Item(0).InnerText = Conversion.ConvertObjToStr(objDbReader["CFW_PASSWORD"]);

            //Beg rgupta221 JIRA RMA-16980
            //Beg rgupta221 JIRA RMA-27475 July19,2016
            if (objPolicySysXMLEle.GetElementsByTagName("CSAValueType").Count > 0 && ((objDbReader["WS_PARAM_4"]) != DBNull.Value))
            {
                //Beg rgupta221 JIRA RMA-27644 Aug24,2016              
                    ((XmlElement)(objPolicySysXMLEle.GetElementsByTagName("CSAValueType").Item(0))).SetAttribute("codeid", Conversion.ConvertObjToStr(objDbReader["WS_PARAM_4"]));
                    objPolicySysXMLEle.GetElementsByTagName("CSAValueType").Item(0).InnerText = objLocalCache.GetCodeDesc(Convert.ToInt32(objDbReader["WS_PARAM_4"]));             
                //End rgupta221 JIRA RMA-27644 Aug24,2016
            }
            //end rgupta221 JIRA RMA-27475 July19,2016
            //End rgupta221 JIRA RMA-16980
        }
        #endregion

        #region Get Version Detail
        public XmlNode GetVersionDetails(XmlNode pVersionTemplate)
        {

            string sFileNm, sFileContent, sVal, sCodeDesc;           
            

            sVal = pVersionTemplate.Attributes["Type"].Value;
            sVal = sVal.Trim().ToUpper();
            RMConfigurator objRMconfig = new RMConfigurator(this.configKeys);
            sFileNm = RMConfigurator.CombineFilePath(objRMconfig.UserDataPath, "PolicyInterface");
            int iCodeId = Conversion.ConvertStrToInteger(sVal);
            LocalCache objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
            sCodeDesc = objCache.GetShortCode(iCodeId);
            switch (sCodeDesc)
            {
                case "POINT":

                    sFileNm = RMConfigurator.CombineFilePath(sFileNm, "POINT_VersionVerifier.xml");
                    sFileContent = File.ReadAllText(sFileNm);
                    GetFileContent(pVersionTemplate, sFileContent, "POINT");
                    break;
                case "INTEGRAL":
                    sFileNm = RMConfigurator.CombineFilePath(sFileNm, "INTEGRAL_VersionVerifier.xml");
                    sFileContent = File.ReadAllText(sFileNm);
                    GetFileContent(pVersionTemplate, sFileContent, "INTEGRAL");
                    break;
                //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin
                case "CLCSA":
                    sFileNm = RMConfigurator.CombineFilePath(sFileNm, "CLCSA_VersionVerifier.xml");
                    sFileContent = File.ReadAllText(sFileNm);
                    GetFileContent(pVersionTemplate, sFileContent, "CLCSA");
                    break;
            }
            return pVersionTemplate;
            //Rahul Gap 2 RMA 7792 HMI Cyber Life Policy Download Begin 
        }

        private void GetFileContent(XmlNode pVersionTemplate, string sFileContent ,string sCodeDesc)
        {
            XmlDocument oTemplate = new XmlDocument();          
            XmlNode oTest;
            if (!string.IsNullOrEmpty(sFileContent))
            {

                oTemplate.LoadXml(sFileContent);
                XmlDocument oDoc = pVersionTemplate.OwnerDocument;

                foreach (XmlNode oNode in oTemplate.SelectNodes("PolicySystem/"+ sCodeDesc + ""))
                {
                    oTest = oDoc.CreateElement("Version");
                    oTest.InnerText = oNode.Attributes["version"].Value;
                    pVersionTemplate.AppendChild(oTest);                   
                }
            }
        }
        #endregion

        public string CreatePolSysConnectionString(string[] sDSNDetails)
        {
            StringBuilder connBldr = new StringBuilder();
            string strConnectionString;

            if (sDSNDetails[0].ToLower().IndexOf("iseries") > -1)
            {
                connBldr.AppendFormat("Driver={{{0}}};", sDSNDetails[0]);
                connBldr.AppendFormat("System={0};", sDSNDetails[1]);
                connBldr.Append("Naming=SQL;");
                connBldr.AppendFormat("DefaultLibraries={0};", sDSNDetails[2] + "," + sDSNDetails[3]);
                connBldr.AppendFormat("UID={0};", sDSNDetails[4]);
                connBldr.AppendFormat("PWD={0};", sDSNDetails[5]);
                strConnectionString = connBldr.ToString();
            }
            else
            {
                strConnectionString = ADODbFactory.BuildRMConnectionString(sDSNDetails[0], sDSNDetails[1], sDSNDetails[2], sDSNDetails[4], sDSNDetails[5]);
            }
            return strConnectionString;
        }

        public bool GetConnectionFields(string sConnectionStr, ref string p_sServer, ref string p_sDatabase, ref string p_sLibraryList, ref string p_sDriver, ref string p_sUid, ref string p_sPwd)
        {
            bool bReturn = false;
            int iPos, iCount, iLastPos;
            string sDbq, s, sKey;
            string sValue; 
            const string DRIVER_KEY = "driver";
            const string DATABASE_KEY = "database";
            const string DATABASESYBASE_KEY = "db";   //--  Sybase
            const string SERVER_KEY = "server";
            const string SERVERSYBASE_KEY = "srvr";   //--  Sybase
            const string SERVERDB2_KEY = "dbalias";   //--  DB2
            const string DBQ_KEY = "dbq";
            const string UID = "uid";
            const string PWD = "pwd";

            const string SYSTEM_KEY = "system";
            const string LIBRARYLIST_KEY = "defaultlibraries";
            const string USER_KEY = "userid";
            const string USER_PASSWORD = "password";
            try
            {
                //--  We can edit only DSN-Less type of the connections
                if (sConnectionStr == string.Empty)
                    return bReturn;
                
                iLastPos = 0;
                do
                {
                    iPos = sConnectionStr.IndexOf(";", iLastPos);
                    s = GetConnectionString(sConnectionStr, ref iPos, iLastPos);

                    if (s != "")
                    {
                        iCount = s.IndexOf("=");
                        if (iCount > 0)
                        {
                            sKey = s.Substring(0, iCount);
                            sValue = s.Substring(iCount + 1);
                            switch (sKey.ToLower())
                            {
                                case DRIVER_KEY:
                                    p_sDriver = sValue[1..^1];
                                    break;
                                case DATABASE_KEY:
                                    p_sDatabase = sValue;
                                    break;
                                case LIBRARYLIST_KEY: // for iSeries DB2
                                    p_sDatabase = sValue.Substring(0, sValue.IndexOf(","));
                                    p_sLibraryList = sValue.Substring(sValue.IndexOf(",") + 1);
                                    break;
                                case DATABASESYBASE_KEY:
                                    p_sDatabase = sValue;
                                    break;
                                case SERVER_KEY:
                                    p_sServer = sValue;
                                    break;
                                case SYSTEM_KEY: // for iSeries DB2
                                    p_sServer = sValue;
                                    break;
                                case SERVERSYBASE_KEY:
                                    p_sServer = sValue;
                                    break;
                                case SERVERDB2_KEY:
                                    p_sServer = sValue;
                                    break;
                                case DBQ_KEY:
                                    sDbq = sValue;
                                    break;
                                case UID:
                                    p_sUid = sValue;
                                    break;
                                case USER_KEY: // for iSeries DB2
                                    p_sUid = sValue;
                                    break;
                                case PWD:
                                    p_sPwd = sValue;
                                    break;
                                case USER_PASSWORD: // for iSeries DB2
                                    p_sPwd = sValue;
                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                    iLastPos = iPos;
                } while (iLastPos > 0);
                               
                bReturn = true;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException("SetUpPolicySystem.GetConnectionFields.Error", p_objExp);
            }
            return bReturn;
        }

        private static string GetConnectionString(string sConnectionStr, ref int iPos, int iLastPos)
        {
            string s;
            if (iPos == -1)
                s = sConnectionStr.Substring(iLastPos, sConnectionStr.Length);
            else
            {
                s = sConnectionStr[iLastPos..iPos];
                iPos += 1;
                if (iPos >= sConnectionStr.Length)
                    iPos = 0;  //--  Last one
            }

            return s;
        }

        #region Private functions
        private void InsertPSMapTablesIntoGlossary(int iPolicySystemTypeId, string p_SystemTableName) // aaggarwal29: Code mapping change
        {
            DbReader objReader;
            DbReader objReaderGlos = null;
            LocalCache objCache = null;          
            string sMultipleRelationship;
            string sSQL;          
            int iRMXTableId;
            int iRowId;
            string sPSTableNameCopy;
            StringBuilder sPSTableName= new StringBuilder();

            DbConnection objCon = null;
            DataTable dtPsMapTables = new DataTable();
            try
            {
                objCon = DbFactory.GetDbConnection(this.conectionString);
                objCon.Open();
                objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);               

                sSQL = "SELECT RMX_TABLE_ID,MULTIPLE_RELATIONSHIP,ROW_ID FROM PS_MAP_TABLES WHERE POLICY_SYSTEM_TYPE_ID=" + iPolicySystemTypeId;

                using (objReader = objCon.ExecuteReader(sSQL))
                {
                    dtPsMapTables.Load(objReader);
                }

                foreach (DataRow dr in dtPsMapTables.Rows)
                {
                    iRMXTableId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(dr["RMX_TABLE_ID"]), out bool bSuccess);
                    iRowId = Conversion.CastToType<int>(Conversion.ConvertObjToStr(dr["ROW_ID"]), out bSuccess);
                    sMultipleRelationship = Conversion.ConvertObjToStr(dr["MULTIPLE_RELATIONSHIP"]);

                    sPSTableName.Clear();
                    // aaggarwal29: Code mapping changes start                   
                    sPSTableName.Append(p_SystemTableName + "_" + objCache.GetTableName(iRMXTableId));
                    //aaggarwal29: Code mapping changes end
                    sPSTableNameCopy = sPSTableName.ToString();

                    if (sMultipleRelationship == "1")
                    {
                        sPSTableName.Append("(M)");
                        //checkif glossary already conrtains a row for the table with out appending (M) in the table name
                        //if the table already exists which means, client has decided later on to support multiple relationship on this table, so we will just change the name of the table by appending (M) in the table name
                        UpdateGlossaryForMultiRelationship(sPSTableName.ToString(), sPSTableNameCopy, objCon);// incase there is no data read, reader does not get closed and so exception at later read so closing here again..
                    }
                    else
                    {
                        //check if earlier the table supported multiple_relationships but later on decided not to support multiple_relation ship, in that case we need to rename the table by removing the '(M)' phrase  from the table name
                        sPSTableNameCopy = sPSTableName + "(M)";
                        sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + sPSTableNameCopy + "'";
                        objReaderGlos = objCon.ExecuteReader(sSQL);
                        if (objReaderGlos.Read())
                        {
                            int iTableId = objReaderGlos.GetInt(0);
                            objReaderGlos.Close();
                            sSQL = "UPDATE GLOSSARY SET SYSTEM_TABLE_NAME='" + sPSTableName + "' WHERE TABLE_ID=" + iTableId;
                            objCon.ExecuteNonQuery(sSQL);
                            sSQL = "UPDATE GLOSSARY_TEXT SET TABLE_NAME='" + sPSTableName + "',DTTM_RCD_LAST_UPD = '" + DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='SYSTEM' WHERE TABLE_ID=" + iTableId;
                            objCon.ExecuteNonQuery(sSQL);
                        }

                        objReaderGlos.Close();
                    }
                    //checkif glossary already conrtains a row for the table
                     UpdateGlossaryTable( sPSTableName.ToString(), objCon);
                }                
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException("SetUpPolicySystem.InsertPSMapTablesIntoGlossary.Error", p_objExp);
            }
            finally
            {               
                if (objReaderGlos != null)
                    objReaderGlos.Dispose();
                if (objCache != null)
                    objCache.Dispose();
                if (objCon != null)
                    objCon.Dispose();
                if (dtPsMapTables != null)
                    dtPsMapTables.Dispose();

            }
        }

        private static void UpdateGlossaryForMultiRelationship(string sPSTableName, string sPSTableNameCopy, DbConnection objCon)
        {
            string sSQL;
            DbReader objReaderGlos;
            sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + sPSTableNameCopy + "'";
            objReaderGlos = objCon.ExecuteReader(sSQL);
            if (objReaderGlos.Read())
            {
                int iTableId = objReaderGlos.GetInt(0);
                objReaderGlos.Close();
                sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + sPSTableName + "'";
                objReaderGlos = objCon.ExecuteReader(sSQL);
                if (!objReaderGlos.Read())
                {
                    objReaderGlos.Close(); //aaggarwal29: Close the reader as it gives exception in below line
                    sSQL = "UPDATE GLOSSARY SET SYSTEM_TABLE_NAME='" + sPSTableName + "' WHERE TABLE_ID=" + iTableId;
                    objCon.ExecuteNonQuery(sSQL);
                    sSQL = "UPDATE GLOSSARY_TEXT SET TABLE_NAME='" + sPSTableName + "',DTTM_RCD_LAST_UPD = '" + DateTime.Now.ToString("yyyyMMddHHmmss") + "',UPDATED_BY_USER ='SYSTEM' WHERE TABLE_ID=" + iTableId;
                    objCon.ExecuteNonQuery(sSQL);
                }
                objReaderGlos.Close();
            }
            objReaderGlos.Close();
        }

        private void UpdateGlossaryTable(string sPSTableName, DbConnection objCon)
        {
           
            int iCount;
            int iPSTableId = 0;
            string sSQLInsert;
            string sSQL = "SELECT COUNT(TABLE_ID) FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + sPSTableName + "'";
            DbReader objReaderGlos = objCon.ExecuteReader(sSQL);
            if (objReaderGlos.Read())
            {
                iCount = objReaderGlos.GetInt(0);
                objReaderGlos.Close();
                if (iCount == 0) //if table not already exists=> insert
                {
                    //get next table id
                    sSQL = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
                    objReaderGlos = objCon.ExecuteReader(sSQL);
                    if (objReaderGlos.Read())
                    {
                        iPSTableId = objReaderGlos.GetInt(0);
                        objReaderGlos.Close();
                        //update next table id
                        string sQuery = String.Format("UPDATE GLOSSARY SET NEXT_UNIQUE_ID={0} WHERE SYSTEM_TABLE_NAME='GLOSSARY'", (iPSTableId + 1));
                        objCon.ExecuteNonQuery(sQuery);

                    }
                    //insert into glossary
                    sSQLInsert = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, " +
                    "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) " +
                    "VALUES(" + iPSTableId + ",'" + sPSTableName + "',3,1,0,0,0,0,0)";
                    objCon.ExecuteNonQuery(sSQLInsert);

                    //insert into glossary text
                    //insert the values into the GLOSSARY_TEXT table
                    sSQLInsert = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(" + iPSTableId + ",'" + sPSTableName + "',1033,'" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','SYSTEM','SYSTEM')";
                    objCon.ExecuteNonQuery(sSQLInsert);

                    //update glosary timestamp
                    string sTimeStamp = DateTime.Now.ToString("yyyyMMddHHmm00");
                    sSQLInsert = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = '" + sTimeStamp + "'  WHERE SYSTEM_TABLE_NAME = '" + sPSTableName + "'";
                    objCon.ExecuteNonQuery(sSQLInsert);

                }
            }
             
        }

        private void CreateDBViewsForPointClaimBalancing(string sPolicyType)
        {

            string sSQL;
            bool bCreateViews = false;
            StringBuilder sb;
            try
            {
                sSQL = "SELECT FINANCIAL_UPD_FLAG FROM POLICY_X_WEB WHERE POLICY_SYSTEM_CODE='" + sPolicyType + "' AND FINANCIAL_UPD_FLAG=-1";

                using (DbReader objReader = DbFactory.GetDbReader(this.conectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        bCreateViews = true;
                    }
                }
                if (bCreateViews)
                {

                    DropDBViews();

                    sb = new StringBuilder();
                    sb.Append("CREATE VIEW RMA_HOLD_RESCUR_V AS  ");
                    sb.Append("SELECT RESERVE_CURRENT.CLAIM_ID,RESERVE_CURRENT.RC_ROW_ID,RESERVE_CURRENT.POLICY_CURR_RESERVE_AMOUNT,RESERVE_CURRENT.DTTM_RCD_LAST_UPD,  ");
                    sb.Append("RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                    sb.Append("FROM RESERVE_CURRENT ");
                    //reserve status should be compared with parent reserve status
                    sb.Append("INNER JOIN CODES ON RESERVE_CURRENT.RES_STATUS_CODE=CODES.CODE_ID ");
                    sb.Append("INNER JOIN CODES CODES_RELATED ON CODES.RELATED_CODE_ID=CODES_RELATED.CODE_ID AND CODES_RELATED.SHORT_CODE='H'");
                    sb.Append("INNER JOIN GLOSSARY ON GLOSSARY.TABLE_ID=CODES_RELATED.TABLE_ID AND GLOSSARY.SYSTEM_TABLE_NAME='RESERVE_STATUS_PARENT' ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW PENDUP_RESHIS_V AS  ");
                    sb.Append("SELECT ACTIVITY_TRACK.ACTIVITY_ROW_ID,ACTIVITY_TRACK.CLAIM_ID,RESERVE_CURRENT.RC_ROW_ID,ACTIVITY_TRACK.CHANGE_AMOUNT, RESERVE_CURRENT.POLCVG_LOSS_ROW_ID,RESERVE_CURRENT.DTTM_RCD_LAST_UPD ");
                    sb.Append("FROM ACTIVITY_TRACK INNER JOIN RESERVE_CURRENT  ");
                    sb.Append("ON ACTIVITY_TRACK.CLAIM_ID=RESERVE_CURRENT.CLAIM_ID AND ACTIVITY_TRACK.FOREIGN_TABLE_ID=74  ");
                    sb.Append("AND ACTIVITY_TRACK.FOREIGN_TABLE_KEY=RESERVE_CURRENT.RC_ROW_ID ");
                    sb.Append("AND ACTIVITY_TRACK.UPLOAD_FLAG=-1 ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_PEND_RESERVE_V AS  ");
                    sb.Append("SELECT RC_ROW_ID,CLAIM_ID,POLCVG_LOSS_ROW_ID, SUM(CHANGE_AMOUNT) AS PEND_RESERVE, MIN(DTTM_RCD_LAST_UPD) AS LAST_TRAN_DATE    ");
                    sb.Append("FROM  PENDUP_RESHIS_V    ");
                    sb.Append("GROUP BY RC_ROW_ID, CLAIM_ID,POLCVG_LOSS_ROW_ID   ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW PENDUP_PAY_V AS  ");
                    sb.Append("SELECT FUNDS_TRANS_SPLIT.RC_ROW_ID,FUNDS.TRANS_ID,FUNDS_TRANS_SPLIT.DTTM_RCD_LAST_UPD,ACTIVITY_TRACK.ACTIVITY_TYPE AS TRIGGER_TYPE,  ");
                    sb.Append("ACTIVITY_TRACK.CLAIM_ID,  ");
                    sb.Append("CASE ACTIVITY_TRACK.VOID_FLAG ");
                    if (DbFactory.IsOracleDatabase(this.conectionString))
                    {
                        sb.Append("WHEN 1 THEN NVL(FUNDS_TRANS_SPLIT.POLICY_CURRENCY_AMOUNT,0)*-1  ");
                        sb.Append("ELSE NVL(FUNDS_TRANS_SPLIT.POLICY_CURRENCY_AMOUNT,0) ");
                    }
                    else
                    {
                        sb.Append("WHEN 1 THEN ISNULL(FUNDS_TRANS_SPLIT.POLICY_CURRENCY_AMOUNT,0)*-1  ");
                        sb.Append("ELSE ISNULL(FUNDS_TRANS_SPLIT.POLICY_CURRENCY_AMOUNT,0) ");
                    }
                    sb.Append("END AS AMOUNT ");
                    sb.Append("FROM  ACTIVITY_TRACK ");
                    sb.Append("INNER JOIN FUNDS ON FUNDS.TRANS_ID=ACTIVITY_TRACK.FOREIGN_TABLE_KEY AND ACTIVITY_TRACK.FOREIGN_TABLE_ID=85 AND ACTIVITY_TRACK.UPLOAD_FLAG=-1 AND NOT (ACTIVITY_TRACK.VOID_FLAG = 1 and ACTIVITY_TRACK.CHECK_STATUS <> 1054)");//vkumar258 RMA-10753 
                    sb.Append("INNER JOIN FUNDS_TRANS_SPLIT ON FUNDS.TRANS_ID=FUNDS_TRANS_SPLIT.TRANS_ID ");
                    sb.Append("INNER JOIN CODES ON CODES.CODE_ID=ACTIVITY_TRACK.ACTIVITY_TYPE ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_PEND_PAY_V AS  ");
                    sb.Append("SELECT     RC_ROW_ID, CLAIM_ID, SUM(AMOUNT) AS PEND_PAY, MIN(DTTM_RCD_LAST_UPD) AS LAST_TRAN_DATE  ");
                    sb.Append("FROM PENDUP_PAY_V    ");
                    sb.Append("GROUP BY CLAIM_ID,RC_ROW_ID ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_CLAIM_POLICY_V AS  ");
                    sb.Append("SELECT POLICY.POLICY_SYSTEM_ID,CLAIM.*  FROM CLAIM  ");
                    sb.Append("INNER JOIN CLAIM_X_POLICY ON CLAIM.CLAIM_ID=CLAIM_X_POLICY.CLAIM_ID  ");
                    sb.Append("INNER JOIN POLICY ON CLAIM_X_POLICY.POLICY_ID=POLICY.POLICY_ID   ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_CLAIM_V AS  ");
                    sb.Append("SELECT CLAIM.CLAIM_NUMBER,CLAIM.CLAIM_ID, CODES_CLAIMTYPE.SHORT_CODE AS CLAIMTYPE,   ");
                    sb.Append("CODES_CLAIM_STATUS.SHORT_CODE AS CLAIMSTATUS,CLAIM.CLAIM_TYPE_CODE,CLAIM_BALANCING_PARMS.CLAIM_TYPE,  ");
                    sb.Append("CASE CLAIM_BALANCING_PARMS.CLAIM_BASED_DATE   ");
                    sb.Append("WHEN -1 THEN CLAIM.DATE_OF_CLAIM    ");
                    sb.Append("ELSE EVENT.DATE_OF_EVENT   ");
                    sb.Append("END AS DATE_OF_CLAIM,  ");
                    sb.Append("CLAIM.LINE_OF_BUS_CODE ");
                    sb.Append("FROM ");
                    sb.Append("CLAIM INNER JOIN CODES CODES_CLAIMTYPE ON CLAIM.CLAIM_TYPE_CODE=CODES_CLAIMTYPE.CODE_ID   ");
                    sb.Append("INNER JOIN CODES CODES_CLAIM_STATUS ON CLAIM.CLAIM_STATUS_CODE=CODES_CLAIM_STATUS.CODE_ID      ");
                    sb.Append("INNER JOIN EVENT ON CLAIM.EVENT_ID=EVENT.EVENT_ID   ");
                    sb.Append("INNER JOIN CLAIM_BALANCING_PARMS ON 1=1 ");
                    sb.Append("AND ");
                    sb.Append("( ");
                    sb.Append("(CLAIM_BALANCING_PARMS.DATE_OF_CLAIM IS NULL)  ");
                    sb.Append("OR ");
                    sb.Append("( ");
                    sb.Append(" (CLAIM_BALANCING_PARMS.CLAIM_BASED_DATE='-1' AND CLAIM.DATE_OF_CLAIM >= CLAIM_BALANCING_PARMS.DATE_OF_CLAIM )  ");
                    sb.Append("   OR ");
                    sb.Append(" (CLAIM_BALANCING_PARMS.CLAIM_BASED_DATE='0' AND EVENT.DATE_OF_EVENT >= CLAIM_BALANCING_PARMS.DATE_OF_CLAIM )  ");
                    sb.Append(") ");
                    sb.Append(") ");
                    sb.Append("AND (CLAIM_BALANCING_PARMS.CLAIM_TYPE IS NULL OR CLAIM.CLAIM_TYPE_CODE=CLAIM_BALANCING_PARMS.CLAIM_TYPE)   ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW RMA_POINT_CODE_MAPPING  AS  ");
                    sb.Append("SELECT  RMA_CODES.CODE_ID AS RMA_CODEID, RMA_CODES.SHORT_CODE AS RMA_SHORT_CODE,  ");
                    sb.Append("POINT_CODES.CODE_ID AS POINT_CODEID, POINT_CODES.SHORT_CODE AS POINT_SHORT_CODE,  ");
                    sb.Append("POLICY_CODE_MAPPING.RMX_TABLE_ID,POLICY_CODE_MAPPING.POLICY_SYSTEM_ID ");
                    sb.Append("FROM POLICY_CODE_MAPPING  ");
                    sb.Append("INNER JOIN CODES RMA_CODES ON RMA_CODES.CODE_ID=POLICY_CODE_MAPPING.RMX_CODE_ID   ");
                    sb.Append("INNER JOIN CODES POINT_CODES ON POINT_CODES.CODE_ID=POLICY_CODE_MAPPING.PS_CODE_ID ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_COVERAGE_V AS ");
                    sb.Append("SELECT RESERVE_CURRENT.RC_ROW_ID,COVERAGE_X_LOSS.CVG_LOSS_ROW_ID,COVERAGE_X_LOSS.POLCVG_ROW_ID,CODES_TEXT.CODE_DESC AS LOSSCODE, ");
                    if (DbFactory.IsOracleDatabase(this.conectionString))
                    {
                        sb.Append("NVL(RMA_POINT_CODE_MAPPING.POINT_SHORT_CODE,CODES_TEXT.SHORT_CODE) AS POINTLOSSCODESHORTCODE,  ");
                    }
                    else
                    {
                        sb.Append("ISNULL(RMA_POINT_CODE_MAPPING.POINT_SHORT_CODE,CODES_TEXT.SHORT_CODE) AS POINTLOSSCODESHORTCODE,  ");
                    }
                    sb.Append("POLICY.POLICY_SYSTEM_ID, ");
                    sb.Append("CODES_TEXT.SHORT_CODE AS RMA_LOSS_SHORT_CODE  ");
                    sb.Append("FROM RESERVE_CURRENT   ");
                    sb.Append("INNER JOIN COVERAGE_X_LOSS ON RESERVE_CURRENT.POLCVG_LOSS_ROW_ID=COVERAGE_X_LOSS.CVG_LOSS_ROW_ID  ");
                    sb.Append("INNER JOIN POLICY_X_CVG_TYPE ON POLICY_X_CVG_TYPE.POLCVG_ROW_ID=COVERAGE_X_LOSS.POLCVG_ROW_ID  ");
                    sb.Append("INNER JOIN POLICY_X_UNIT ON POLICY_X_UNIT.POLICY_UNIT_ROW_ID=POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID  ");
                    sb.Append("INNER JOIN POLICY ON POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID  ");
                    sb.Append("INNER JOIN CODES_TEXT ON CODES_TEXT.CODE_ID=COVERAGE_X_LOSS.LOSS_CODE  ");
                    sb.Append("LEFT OUTER JOIN RMA_POINT_CODE_MAPPING ON RMA_POINT_CODE_MAPPING.RMA_CODEID=COVERAGE_X_LOSS.LOSS_CODE AND RMA_POINT_CODE_MAPPING.POLICY_SYSTEM_ID=POLICY.POLICY_SYSTEM_ID ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_RESERVE_V AS ");
                    sb.Append("SELECT RESERVE_CURRENT.POLICY_CURR_RESERVE_AMOUNT  AS RESERVE_AMOUNT,    ");
                    sb.Append("RESERVE_CURRENT.POLICY_CURR_INCURRED_AMOUNT  AS INCURRED_AMOUNT,  ");
                    sb.Append("RESERVE_CURRENT.POLICY_CURR_COLLECTION_TOTAL AS COLLECTION_TOTAL,    ");
                    sb.Append("RESERVE_CURRENT.POLICY_CURR_PAID_TOTAL AS PAID_TOTAL,   ");
                    sb.Append("RESERVE_CURRENT.POLICY_CURR_RESERVE_AMOUNT + RESERVE_CURRENT.POLICY_CURR_COLLECTION_TOTAL -RESERVE_CURRENT.POLICY_CURR_PAID_TOTAL AS BALANCE_AMOUNT,  ");
                    sb.Append("CLAIMANT.CLAIMANT_NUMBER,CODES_RESTYPE.CODE_DESC AS RESERVETYPE, CODES_RESTYPE.SHORT_CODE AS RESERVETYPESHORTCODE,  ");
                    sb.Append("RESERVE_CURRENT.RC_ROW_ID, CODES_CLAIMSTATUS.SHORT_CODE AS RESERVESTATUSCODE,CODES_CLAIMSTATUS.CODE_DESC AS RESERVESTATUSDESC, ");
                    sb.Append("RESERVE_CURRENT.CLAIM_ID,  RESERVE_CURRENT.CLAIMANT_EID,  RESERVE_CURRENT.POLCVG_LOSS_ROW_ID,  ");
                    if (DbFactory.IsOracleDatabase(this.conectionString))
                    {
                        sb.Append(" NVL(RMA_POINT_CODE_MAPPING.POINT_SHORT_CODE,CODES_RESTYPE.SHORT_CODE) POINTRESTYPESHORTCODE, ");
                    }
                    else
                    {
                        sb.Append(" ISNULL(RMA_POINT_CODE_MAPPING.POINT_SHORT_CODE,CODES_RESTYPE.SHORT_CODE) POINTRESTYPESHORTCODE, ");
                    }
                    sb.Append("RESERVE_CURRENT.POLICY_CVG_SEQNO,BAL_RMA_COVERAGE_V.POINTLOSSCODESHORTCODE,  ");
                    sb.Append("BAL_RMA_COVERAGE_V.POLICY_SYSTEM_ID,  ");
                    sb.Append("CODES_PARENT_RESTYPE.SHORT_CODE AS PARENT_RES_TYPE, ");
                    sb.Append("BAL_RMA_COVERAGE_V.RMA_LOSS_SHORT_CODE, ");
                    sb.Append("CODES_RES_STATUS_PARENT.SHORT_CODE AS PARENT_RES_STATUS, RESERVE_CURRENT.RESERVE_TYPE_CODE ");
                    sb.Append("FROM RESERVE_CURRENT   ");
                    sb.Append("INNER JOIN  CLAIMANT ON   CLAIMANT.CLAIMANT_EID =  RESERVE_CURRENT.CLAIMANT_EID AND  CLAIMANT.CLAIM_ID =  RESERVE_CURRENT.CLAIM_ID   ");
                    sb.Append("INNER JOIN CODES_TEXT CODES_RESTYPE ON CODES_RESTYPE.CODE_ID =  RESERVE_CURRENT.RESERVE_TYPE_CODE   ");
                    sb.Append("INNER JOIN CODES ON CODES.CODE_ID = CODES_RESTYPE.CODE_ID  ");
                    sb.Append("INNER JOIN CODES_TEXT CODES_CLAIMSTATUS ON RESERVE_CURRENT.RES_STATUS_CODE = CODES_CLAIMSTATUS.CODE_ID   ");
                    sb.Append("INNER JOIN CODES CODES_RES_STATUS ON CODES_RES_STATUS.CODE_ID=CODES_CLAIMSTATUS.CODE_ID ");//TO GET PARENT RESERVE STATUS
                    sb.Append("INNER JOIN  BAL_RMA_COVERAGE_V ON RESERVE_CURRENT.RC_ROW_ID =  BAL_RMA_COVERAGE_V.RC_ROW_ID   ");
                    sb.Append(" LEFT OUTER JOIN RMA_POINT_CODE_MAPPING ON RESERVE_CURRENT.RESERVE_TYPE_CODE=RMA_POINT_CODE_MAPPING.RMA_CODEID AND  RMA_POINT_CODE_MAPPING.POLICY_SYSTEM_ID=BAL_RMA_COVERAGE_V.POLICY_SYSTEM_ID  ");
                    sb.Append("LEFT OUTER JOIN CODES CODES_PARENT_RESTYPE ON CODES.RELATED_CODE_ID=CODES_PARENT_RESTYPE.CODE_ID  ");
                    sb.Append("LEFT OUTER JOIN GLOSSARY ON GLOSSARY.TABLE_ID=CODES_PARENT_RESTYPE.TABLE_ID AND GLOSSARY.SYSTEM_TABLE_NAME='MASTER_RESERVE'  ");
                    sb.Append("LEFT OUTER JOIN CODES CODES_RES_STATUS_PARENT ON CODES_RES_STATUS.RELATED_CODE_ID=CODES_RES_STATUS_PARENT.CODE_ID ");////TO GET PARENT RESERVE STATUS                  
                    sb.Append("WHERE BAL_RMA_COVERAGE_V.POLICY_SYSTEM_ID = (SELECT POLICY_SYSTEM_ID FROM CLAIM_BALANCING_PARMS) ");

                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    sb.Clear();
                    sb.Append("CREATE VIEW BAL_RMA_RESERVELEVEL_V AS SELECT ");

                    sb.Append(" BAL_RMA_CLAIM_V.CLAIM_ID,    ");
                    sb.Append("BAL_RMA_CLAIM_V.CLAIM_NUMBER AS RMA_CLAIM_NUMBER, ");
                    sb.Append("BAL_RMA_CLAIM_V.DATE_OF_CLAIM, ");
                    sb.Append("BAL_RMA_RESERVE_V.RC_ROW_ID,     ");
                    if (DbFactory.IsOracleDatabase(this.conectionString))
                    {
                        sb.Append("BAL_RMA_RESERVE_V.CLAIMANT_EID, NVL(ENTITY.FIRST_NAME, '') || ' ' ||  ENTITY.LAST_NAME AS CLAIMANT, ");
                    }
                    else
                    {
                        sb.Append("BAL_RMA_RESERVE_V.CLAIMANT_EID, LTRIM(ISNULL( ENTITY.FIRST_NAME, '') + ' ' +  ENTITY.LAST_NAME) AS CLAIMANT, ");
                    }
                    sb.Append(" BAL_RMA_RESERVE_V.CLAIMANT_NUMBER, ");
                    sb.Append(" BAL_RMA_RESERVE_V.RESERVETYPE, ");
                    sb.Append(" BAL_RMA_RESERVE_V.RESERVESTATUSCODE,");
                    sb.Append("BAL_RMA_RESERVE_V.POINTRESTYPESHORTCODE,  ");
                    sb.Append("BAL_RMA_RESERVE_V.POLCVG_LOSS_ROW_ID,  ");
                    sb.Append("BAL_RMA_RESERVE_V.POINTLOSSCODESHORTCODE,    ");
                    sb.Append("BAL_RMA_RESERVE_V.POLICY_CVG_SEQNO POLCOVSEQ, ");
                    sb.Append(" BAL_RMA_CLAIM_V.CLAIMSTATUS,");
                    sb.Append(" BAL_RMA_CLAIM_V.CLAIMTYPE,            ");
                    sb.Append("BAL_RMA_RESERVE_V.POLICY_SYSTEM_ID,    ");
                    sb.Append(" BAL_RMA_RESERVE_V.RESERVE_AMOUNT, ");
                    sb.Append(" BAL_RMA_RESERVE_V.INCURRED_AMOUNT,  ");
                    sb.Append(" BAL_RMA_RESERVE_V.COLLECTION_TOTAL,   ");
                    sb.Append(" BAL_RMA_RESERVE_V.PAID_TOTAL,      ");
                    sb.Append(" BAL_RMA_RESERVE_V.BALANCE_AMOUNT, ");
                    sb.Append(" BAL_RMA_PEND_PAY_V.PEND_PAY,     ");
                    sb.Append(" BAL_RMA_PEND_PAY_V.LAST_TRAN_DATE AS PEND_PAY_DATE,       ");
                    sb.Append(" BAL_RMA_PEND_RESERVE_V.PEND_RESERVE AS PEND_RESERVE,   ");
                    sb.Append(" BAL_RMA_PEND_RESERVE_V.LAST_TRAN_DATE AS PEND_RESERVE_DATE, ");
                    sb.Append(" RMA_HOLD_RESCUR_V.POLICY_CURR_RESERVE_AMOUNT AS HOLD_RESERVE,   ");
                    sb.Append("RMA_HOLD_RESCUR_V.DTTM_RCD_LAST_UPD AS HOLD_RESERVE_DATE, ");
                    sb.Append("BAL_RMA_RESERVE_V.PARENT_RES_TYPE, ");
                    sb.Append("BAL_RMA_CLAIM_V.LINE_OF_BUS_CODE, ");
                    sb.Append("BAL_RMA_RESERVE_V.RMA_LOSS_SHORT_CODE, ");
                    sb.Append("BAL_RMA_RESERVE_V.PARENT_RES_STATUS, ");
                    sb.Append("BAL_RMA_RESERVE_V.RESERVE_TYPE_CODE ");   //vfk rkotak
                    sb.Append("FROM RMA_HOLD_RESCUR_V     ");
                    sb.Append("RIGHT OUTER JOIN    ");
                    sb.Append("BAL_RMA_RESERVE_V   ");
                    sb.Append("INNER JOIN  BAL_RMA_CLAIM_V ON  BAL_RMA_CLAIM_V.CLAIM_ID =  BAL_RMA_RESERVE_V.CLAIM_ID ");
                    sb.Append("ON RMA_HOLD_RESCUR_V.RC_ROW_ID =  BAL_RMA_RESERVE_V.RC_ROW_ID AND RMA_HOLD_RESCUR_V.CLAIM_ID=BAL_RMA_RESERVE_V.CLAIM_ID   ");
                    sb.Append("LEFT OUTER JOIN   BAL_RMA_PEND_RESERVE_V ON  BAL_RMA_RESERVE_V.RC_ROW_ID =  BAL_RMA_PEND_RESERVE_V.RC_ROW_ID   ");
                    sb.Append("LEFT OUTER JOIN   BAL_RMA_PEND_PAY_V ON  BAL_RMA_RESERVE_V.RC_ROW_ID =  BAL_RMA_PEND_PAY_V.RC_ROW_ID    ");
                    sb.Append("LEFT OUTER JOIN   ENTITY ON  BAL_RMA_RESERVE_V.CLAIMANT_EID =  ENTITY.ENTITY_ID  ");
                    DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

                    //rkotak: vfk change starts
                    CreateDbViewBalRmaReserveLevelGrp(sb);
                    //rkotak : vfk changes ends

                    CreateDBViewsBalReservelevel(sb);
                    //rkotak : vfk changes starts
                    CreateDBViewsBalRmaPointAll(sb);
                    //rkotak : vfk changes ends
                    CreateDBViewsBalRmaPointOb(sb);
                }
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException("SetUpPolicySystem.CreateDBViewsForPointClaimBalancing.Error", p_objExp);
            }           
        }

        private void CreateDbViewBalRmaReserveLevelGrp(StringBuilder sb)
        {
            sb.Clear();
            sb.Append("CREATE VIEW BAL_RMA_RESERVELEVEL_GROUP_V AS SELECT ");

            sb.Append(" BAL_RMA_RESERVELEVEL_V.CLAIM_ID,    ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.RMA_CLAIM_NUMBER, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.DATE_OF_CLAIM, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.CLAIMANT_EID, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.CLAIMANT, ");
            sb.Append(" BAL_RMA_RESERVELEVEL_V.CLAIMANT_NUMBER, ");
            sb.Append(" BAL_RMA_RESERVELEVEL_V.RESERVETYPE, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.POINTRESTYPESHORTCODE,  ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.POLCVG_LOSS_ROW_ID,  ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.POINTLOSSCODESHORTCODE,    ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.POLCOVSEQ, ");
            sb.Append(" BAL_RMA_RESERVELEVEL_V.CLAIMSTATUS,");
            sb.Append(" BAL_RMA_RESERVELEVEL_V.CLAIMTYPE,            ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.POLICY_SYSTEM_ID,    ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.RESERVE_AMOUNT) RESERVE_AMOUNT, ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.INCURRED_AMOUNT) INCURRED_AMOUNT,  ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.COLLECTION_TOTAL) COLLECTION_TOTAL,   ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.PAID_TOTAL) PAID_TOTAL , ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.BALANCE_AMOUNT) BALANCE_AMOUNT, ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.PEND_PAY) PEND_PAY,     ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.PEND_RESERVE) PEND_RESERVE,   ");
            sb.Append(" SUM(BAL_RMA_RESERVELEVEL_V.HOLD_RESERVE) HOLD_RESERVE,   ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.PARENT_RES_TYPE, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.LINE_OF_BUS_CODE, ");
            sb.Append("BAL_RMA_RESERVELEVEL_V.RMA_LOSS_SHORT_CODE, ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append(" LISTAGG (RC_ROW_ID,',' ) WITHIN GROUP (ORDER BY RC_ROW_ID) AS RcRowId_Comma_Separated ");
            }
            else
            {
                sb.Append(" STUFF((SELECT ', ' + cast(RC_ROW_ID as varchar(25)) +'_'+ PARENT_RES_STATUS ");
                sb.Append(" FROM BAL_RMA_RESERVELEVEL_V b   ");
                sb.Append(" WHERE b.CLAIM_ID = BAL_RMA_RESERVELEVEL_V.CLAIM_ID and b.CLAIMANT_EID = BAL_RMA_RESERVELEVEL_V.CLAIMANT_EID ");
                sb.Append(" and  b.POLCVG_LOSS_ROW_ID = BAL_RMA_RESERVELEVEL_V.POLCVG_LOSS_ROW_ID ");
                sb.Append(" and b.RESERVE_TYPE_CODE=BAL_RMA_RESERVELEVEL_V.RESERVE_TYPE_CODE ");
                sb.Append(" FOR XML PATH('')), 1, 2, '') RcRowId_Comma_Separated ");
            }
            sb.Append("FROM BAL_RMA_RESERVELEVEL_V     ");
            sb.Append(" GROUP BY  CLAIM_ID, RMA_CLAIM_NUMBER,DATE_OF_CLAIM,CLAIMANT_EID,CLAIMANT,CLAIMANT_NUMBER,RESERVETYPE,");
            sb.Append(" RESERVESTATUSCODE,POINTRESTYPESHORTCODE,POLCVG_LOSS_ROW_ID,POINTLOSSCODESHORTCODE,POLCOVSEQ, ");
            sb.Append(" CLAIMSTATUS,CLAIMTYPE,POLICY_SYSTEM_ID,PARENT_RES_TYPE,LINE_OF_BUS_CODE,RMA_LOSS_SHORT_CODE,PARENT_RES_STATUS,RESERVE_TYPE_CODE ");
            DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());
        }

        private void CreateDBViewsBalRmaPointOb(StringBuilder sb)
        {
            sb.Clear();
            sb.Append("CREATE VIEW BALANCE_RMA_POINT_OB_V AS ");
            sb.Append("SELECT BALANCE_RMA_POINT_ALL_V.*  ");
            sb.Append("FROM  BALANCE_RMA_POINT_ALL_V ");
            sb.Append("WHERE ");
            //38866 starts                   
            ////38866 ends
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append(" (P_RECSTATUS <> 'T' OR P_RECSTATUS IS NULL) AND "); //RMA 38866
                sb.Append(" ( ");//38866
                sb.Append("(NVL(RMA_PAID_TOTAL, 0) <> NVL(P_PAID_TOTAL, 0)) OR ");
                sb.Append("(NVL(RMA_CURRESV, 0) <> NVL(P_CURRESV, 0))  ");
            }
            else
            {   //pagarwal42 start : RMA-33101                        
                sb.Append("P_RECSTATUS <> 'T' AND ");//RMA 38866
                sb.Append("( ");//RMA 38866
                sb.Append("(CAST(ISNULL(RMA_PAID_TOTAL, 0) AS DECIMAL(17,2)) <> CAST(ISNULL(P_PAID_TOTAL, 0) AS DECIMAL(17,2))) OR  ");
                sb.Append("(CAST(ISNULL(RMA_CURRESV, 0) AS DECIMAL(17,2)) <> CAST(ISNULL(P_CURRESV, 0) AS DECIMAL(17,2)))  ");
                ////pagarwal42 end : RMA-33101
            }
            sb.Append("OR RMA_CLAIM_NUMBER IS NULL OR P_CLAIM_NUMBER IS NULL ");
            sb.Append(") ");
            DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());
        }

        private void CreateDBViewsBalRmaPointAll(StringBuilder sb)
        {
            sb.Clear();
            sb.Append("CREATE VIEW BALANCE_RMA_POINT_ALL_V AS ");
            sb.Append("SELECT BAL_RMA_RESERVELEVEL_GROUP_V.RMA_CLAIM_NUMBER, ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_CLAIM_NUMBER AS P_CLAIM_NUMBER, ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_CLMTSEQ AS P_CLMTSEQ,   ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_POLCOVSEQ AS P_POLCOVSEQ, ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_RESVTYPE AS P_RESVTYPE,   ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_RESVNO AS P_RESVNO,  ");
            sb.Append("BAL_P_RESERVELEVEL_V.CURRENCY AS CURRENCY,   ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_CURRENCY AS P_CURRENCY,   ");
            sb.Append("CASE BAL_RMA_RESERVELEVEL_GROUP_V.PAID_TOTAL ");
            sb.Append("WHEN 0 THEN BAL_RMA_RESERVELEVEL_GROUP_V.COLLECTION_TOTAL ");
            sb.Append("ELSE ");
            sb.Append("CASE BAL_RMA_RESERVELEVEL_GROUP_V.COLLECTION_TOTAL ");
            sb.Append("WHEN 0 THEN BAL_RMA_RESERVELEVEL_GROUP_V.PAID_TOTAL ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("ELSE NVL(BAL_RMA_RESERVELEVEL_GROUP_V.PAID_TOTAL,0)-NVL(BAL_RMA_RESERVELEVEL_GROUP_V.COLLECTION_TOTAL,0) ");
            }
            else
            {
                sb.Append("ELSE ISNULL(BAL_RMA_RESERVELEVEL_GROUP_V.PAID_TOTAL,0)-ISNULL(BAL_RMA_RESERVELEVEL_GROUP_V.COLLECTION_TOTAL,0) ");
            }
            sb.Append("END ");
            sb.Append("END AS RMA_PAID_TOTAL, ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.BALANCE_AMOUNT AS RMA_CURRESV, ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("NVL(BAL_RMA_RESERVELEVEL_GROUP_V.BALANCE_AMOUNT,0) + NVL(BAL_P_RESERVELEVEL_V.P_CURRESV,0) AS SUMRESV, ");
            }
            else
            {
                sb.Append("ISNULL(BAL_RMA_RESERVELEVEL_GROUP_V.BALANCE_AMOUNT,0) + ISNULL(BAL_P_RESERVELEVEL_V.P_CURRESV,0) AS SUMRESV, ");
            }
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.PARENT_RES_TYPE,  ");
            sb.Append("CASE PARENT_RES_TYPE  ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("WHEN 'R' THEN NVL(BAL_P_RESERVELEVEL_V.P_CURRESV,0)*-1  ");
            }
            else
            {
                sb.Append("WHEN 'R' THEN ISNULL(BAL_P_RESERVELEVEL_V.P_CURRESV,0)*-1  ");
            }
            sb.Append("ELSE BAL_P_RESERVELEVEL_V.P_CURRESV  ");
            sb.Append("END AS P_CURRESV, ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.PEND_PAY AS RMA_PEND_PAY,  ");

            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.PEND_RESERVE AS RMA_PEND_RESERVE, ");

            sb.Append(" BAL_RMA_RESERVELEVEL_GROUP_V.HOLD_RESERVE AS RMA_HOLD_RESERVE, ");

            sb.Append(" BAL_P_RESERVELEVEL_V.P_PAID_TOTAL AS P_PAID_TOTAL, ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_OFFICE AS CLAIM_OFFICE, ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_CLAIMTYPE AS P_CLAIMTYPE, ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_CLAIM_STATUS AS P_CLAIMSTATUS, ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("NVL( BAL_P_RESERVELEVEL_V.P_LOSSDATE,  BAL_RMA_RESERVELEVEL_GROUP_V.DATE_OF_CLAIM) AS P_LOSSDTE, ");
                sb.Append("NVL( BAL_RMA_RESERVELEVEL_GROUP_V.CLAIMANT,'') AS CLAIMANT, ");
            }
            else
            {
                sb.Append("ISNULL( BAL_P_RESERVELEVEL_V.P_LOSSDATE,  BAL_RMA_RESERVELEVEL_GROUP_V.DATE_OF_CLAIM) AS P_LOSSDTE, ");
                sb.Append("ISNULL( BAL_RMA_RESERVELEVEL_GROUP_V.CLAIMANT,'') AS CLAIMANT, ");
            }
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.CLAIMTYPE AS RMA_CLAIM_TYPE,  ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.CLAIMSTATUS AS RMA_CLAIM_STATUS,");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.RcRowId_Comma_Separated AS RMA_RC_ROW_ID,   ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.POLICY_SYSTEM_ID,  ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_TRANS_SEQ, ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.LINE_OF_BUS_CODE, ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.COLLECTION_TOTAL, ");
            sb.Append("BAL_P_RESERVELEVEL_V.P_LOSSCODE, ");
            sb.Append("BAL_RMA_RESERVELEVEL_GROUP_V.RMA_LOSS_SHORT_CODE, ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("NVL(BAL_P_RESERVELEVEL_V.P_RECSTATUS,'') AS P_RECSTATUS,");
                sb.Append("NVL(BAL_P_RESERVELEVEL_V.P_MASTERCO,'') AS P_MASTERCO  ");
            }
            else
            {
                sb.Append("ISNULL(BAL_P_RESERVELEVEL_V.P_RECSTATUS,'') AS P_RECSTATUS,");
                sb.Append("ISNULL(BAL_P_RESERVELEVEL_V.P_MASTERCO,'') AS P_MASTERCO  ");
            }
            sb.Append("FROM  BAL_P_RESERVELEVEL_V ");
            sb.Append(" INNER JOIN");
            sb.Append("  RMA_RSV_MOVE_HIST_V ON BAL_P_RESERVELEVEL_V.RMACLAIMNUMBER = RMA_RSV_MOVE_HIST_V.RMACLAIMNUMBER AND ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_CLMTSEQ = RMA_RSV_MOVE_HIST_V.P_CLMTSEQ AND ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_POLCOVSEQ = RMA_RSV_MOVE_HIST_V.P_POLCOVSEQ AND");
            sb.Append(" BAL_P_RESERVELEVEL_V.POINTRESTYPEINRMAFORMAT = RMA_RSV_MOVE_HIST_V.POINTRESTYPEINRMAFORMAT AND ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_LOSSCODE = RMA_RSV_MOVE_HIST_V.P_LOSSCODE");
            sb.Append(" FULL OUTER JOIN   ");
            sb.Append(" BAL_RMA_RESERVELEVEL_GROUP_V ON  BAL_P_RESERVELEVEL_V.RMACLAIMNUMBER =  BAL_RMA_RESERVELEVEL_GROUP_V.RMA_CLAIM_NUMBER AND  BAL_P_RESERVELEVEL_V.RMACLAIMNUMBER IS NOT NULL AND       ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_CLMTSEQ =  BAL_RMA_RESERVELEVEL_GROUP_V.CLAIMANT_NUMBER AND  ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_POLCOVSEQ =  BAL_RMA_RESERVELEVEL_GROUP_V.POLCOVSEQ AND    ");
            sb.Append(" BAL_P_RESERVELEVEL_V.POINTRESTYPEINRMAFORMAT =  BAL_RMA_RESERVELEVEL_GROUP_V.POINTRESTYPESHORTCODE AND  ");
            sb.Append(" BAL_P_RESERVELEVEL_V.P_LOSSCODE =  BAL_RMA_RESERVELEVEL_GROUP_V.POINTLOSSCODESHORTCODE ");
            DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());
        }

        private void CreateDBViewsBalReservelevel(StringBuilder sb)
        {
            sb.Clear();
            sb.Append(" CREATE VIEW BAL_P_RESERVELEVEL_V AS  ");
            sb.Append("SELECT  CLAIM_BALANCING.*,  ");
            sb.Append("CLAIM.CLAIM_NUMBER RMACLAIMNUMBER, ");
            sb.Append("FUNDS.POLICY_CURRENCY_CODE CURRENCY, ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("CLAIM_BALANCING.P_RESVTYPE ||'('||CLAIM_BALANCING.P_RESVNO||')' AS POINTRESTYPEINRMAFORMAT  ");
            }
            else
            {
                sb.Append("CLAIM_BALANCING.P_RESVTYPE+'('+CAST(CLAIM_BALANCING.P_RESVNO AS VARCHAR(10))+')' AS POINTRESTYPEINRMAFORMAT  ");
            }
            sb.Append("FROM  ");
            sb.Append("CLAIM_BALANCING INNER JOIN   ");
            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("BAL_RMA_CLAIM_V CLAIM ON  LTRIM(CLAIM.CLAIM_NUMBER,'0')=LTRIM(CLAIM_BALANCING.P_CLAIM_NUMBER,'0') ");
            }
            else
            {
                sb.Append("BAL_RMA_CLAIM_V CLAIM ON  SUBSTRING(CLAIM.CLAIM_NUMBER,PATINDEX('%[^0]%',CLAIM.CLAIM_NUMBER),LEN(CLAIM.CLAIM_NUMBER))=SUBSTRING(CLAIM_BALANCING.P_CLAIM_NUMBER,PATINDEX('%[^0]%',CLAIM_BALANCING.P_CLAIM_NUMBER),LEN(CLAIM_BALANCING.P_CLAIM_NUMBER))  ");
            }
            sb.Append("LEFT OUTER JOIN  FUNDS ON  CLAIM.CLAIM_ID =  FUNDS.CLAIM_ID  ");
            sb.Append(" GROUP BY CLAIM_BALANCING.CLAIM_NUMBER,CLAIM_BALANCING.DTTM_ADDED,CLAIM_BALANCING.P_CLAIM_NUMBER,CLAIM_BALANCING.P_CLAIM_STATUS,CLAIM_BALANCING.P_CLAIMTYPE, CLAIM_BALANCING.P_CLMTSEQ,CLAIM_BALANCING.P_CURRENCY,CLAIM_BALANCING.P_CURRESV,CLAIM_BALANCING.P_LOSSCODE,CLAIM_BALANCING.P_LOSSDATE,CLAIM_BALANCING.P_MASTERCO,CLAIM_BALANCING.P_OFFICE,CLAIM_BALANCING.P_PAID_TOTAL,CLAIM_BALANCING.P_POLCOVSEQ,CLAIM_BALANCING.P_RECSTATUS,CLAIM_BALANCING.P_RESVNO,CLAIM_BALANCING.P_RESVTYPE,CLAIM_BALANCING.P_TRANS_SEQ,CLAIM_BALANCING.ROW_ID,CLAIM.CLAIM_NUMBER,FUNDS.POLICY_CURRENCY_CODE having count(*)>0");
            DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());

            sb.Clear();
            sb.Append("CREATE VIEW RMA_RSV_MOVE_HIST_V AS       ");

            sb.Append("   SELECT RMACLAIMNUMBER,P_CLMTSEQ,P_POLCOVSEQ,P_LOSSCODE, POINTRESTYPEINRMAFORMAT FROM BAL_P_RESERVELEVEL_V  ");


            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append(" MINUS ");

            }
            else
            {
                sb.Append("  EXCEPT ");
            }

            sb.Append("   SELECT CLAIM.CLAIM_NUMBER,CLAIMANT.CLAIMANT_NUMBER,RESERVE_MOVE_HIST.POLCOVSEQ,");


            if (DbFactory.IsOracleDatabase(this.conectionString))
            {
                sb.Append("  NVL(POLLOSSTYPE.SHORT_CODE,LOSSCODE.SHORT_CODE) LOSS_CODE,NVL(POLRSVTYPE.SHORT_CODE,RMRSVTYPE.SHORT_CODE) RSV_TYPE");

            }
            else
            {
                sb.Append("  ISNULL(POLLOSSTYPE.SHORT_CODE,LOSSCODE.SHORT_CODE) LOSS_CODE,ISNULL(POLRSVTYPE.SHORT_CODE,RMRSVTYPE.SHORT_CODE) RSV_TYPE");
            }
            sb.Append("  FROM RESERVE_CURRENT,RESERVE_MOVE_HIST,CLAIM,CLAIMANT,CODES LOSSCODE  ,");
            sb.Append("  CODES POLRSVTYPE,CODES RMRSVTYPE, POLICY_CODE_MAPPING RSV_MAPPING,POLICY_CODE_MAPPING LOSS_MAPPING,CLAIM_BALANCING_PARMS,");
            sb.Append("   CODES POLLOSSTYPE                 WHERE RESERVE_MOVE_HIST.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
            sb.Append("   AND RESERVE_CURRENT.CLAIM_ID= CLAIM.CLAIM_ID    AND CLAIM.CLAIM_ID=CLAIMANT.CLAIM_ID");
            sb.Append("  AND RESERVE_MOVE_HIST.CLAIMANT_EID= CLAIMANT.CLAIMANT_EID   AND RESERVE_MOVE_HIST.LOSS_CODE=LOSSCODE.CODE_ID");
            sb.Append("     AND RSV_MAPPING.POLICY_SYSTEM_ID = CLAIM_BALANCING_PARMS.POLICY_SYSTEM_ID        AND RSV_MAPPING.RMX_CODE_ID= RESERVE_MOVE_HIST.RESERVE_TYPE_CODE");
            sb.Append("  AND POLRSVTYPE.CODE_ID= RSV_MAPPING.PS_CODE_ID  AND RMRSVTYPE.CODE_ID= RESERVE_MOVE_HIST.RESERVE_TYPE_CODE   AND ");
            sb.Append("     LOSS_MAPPING.POLICY_SYSTEM_ID = CLAIM_BALANCING_PARMS.POLICY_SYSTEM_ID   AND LOSS_MAPPING.RMX_CODE_ID= RESERVE_MOVE_HIST.LOSS_CODE");
            sb.Append("     AND POLLOSSTYPE.CODE_ID= LOSS_MAPPING.PS_CODE_ID");
            DbFactory.ExecuteNonQuery(this.conectionString, sb.ToString());
        }

        private void DropDBViews()
        {
            //RUPAL:MITS 33290
            //DROP VIEWS FIRST AND THEN RECREATE VIEWS
            string sSQL;
            List<string> lstDBViews = new List<string>
            {
                "BALANCE_RMA_POINT_OB_V",
                "BAL_P_ReserveLevel_V",
                "RMA_HOLD_RESCUR_V",
                "PENDUP_RESHIS_V",
                "BAL_RMA_PEND_RESERVE_V",
                "PENDUP_PAY_V",
                "BAL_RMA_PEND_PAY_V",
                "BAL_RMA_CLAIM_POLICY_V",
                "BAL_RMA_Claim_V",
                "BAL_RMA_Coverage_V",
                "BAL_RMA_Reserve_V",
                "BAL_RMA_ReserveLevel_V",
                "BAL_RMA_RESERVELEVEL_GROUP_V",     //vfk       
                "RMA_POINT_CODE_MAPPING",
                "RMA_RSV_MOVE_HIST_V",               
                "BALANCE_RMA_Point_ALL_V"
            };
            foreach (string sView in lstDBViews)
            {
                try
                {                   
                    sSQL = "DROP VIEW " + sView;
                    DbFactory.ExecuteNonQuery(this.conectionString, sSQL);
                }
                catch (Exception)
                {
                    throw new RMAppException("SetUpPolicySystem.DropDBViews.Error");
                }
            }
        }

        private string GetVersionDetails(string sPolicySystemTypeCode, string sAttributeName, string sVersion)
        {
            string sFileNm, sFileContent, sCodeDesc;
            XmlDocument oTemplate = new XmlDocument();

            RMConfigurator objRMconfig = new RMConfigurator(this.configKeys);
            sFileNm = RMConfigurator.CombineFilePath(objRMconfig.UserDataPath, "PolicyInterface");

            // sPolicySystemTypeCode
            int iCodeId = Conversion.ConvertStrToInteger(sPolicySystemTypeCode);
            LocalCache objCache = new LocalCache(this.conectionString, this.clientId, this.configKeys, this.connectionStrings);
            sCodeDesc = objCache.GetShortCode(iCodeId);
            switch (sCodeDesc)
            {
                case "POINT":

                    sFileNm = RMConfigurator.CombineFilePath(sFileNm, "POINT_VersionVerifier.xml");
                    sFileContent = File.ReadAllText(sFileNm);
                    if (!string.IsNullOrEmpty(sFileContent))
                    {
                        oTemplate.LoadXml(sFileContent);

                        foreach (XmlNode oNode in oTemplate.SelectNodes("PolicySystem/POINT"))
                        {
                            if (oNode.Attributes["version"].Value == sVersion)
                            {
                                return oNode.Attributes[sAttributeName].Value;
                            }

                        }
                    }
                    break;
            }


            return string.Empty;

        }

        private bool IsUniqueTablePrefix(string p_sMappingTablePrefix)
        {
            bool bResult = true;
            int iOutput;
            string sSQL;
            DbConnection objCon;
            sSQL = "SELECT COUNT(*) FROM POLICY_X_WEB WHERE TABLE_PREFIX ='" + p_sMappingTablePrefix.Trim() + "'";
            objCon = DbFactory.GetDbConnection(this.conectionString);
            objCon.Open();
            iOutput = objCon.ExecuteInt(sSQL);
            if (iOutput == 0)
                bResult = true;
            else if (iOutput > 0)
                bResult = false;

            objCon.Close();
            return bResult;
        }       
        #endregion


    }
}
