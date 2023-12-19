using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using CronExpressionDescriptor;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Utilities.Application.Models.Common;
using Utilities.Application.Models.FeeSchedule;
using Utilities.Application.Models.ImportFeeSchedule;
using Utilities.Application.Models.TaskManager;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   BRS Fee Table List Form 
    /// </summary>
    public class BrsFeeTable : UtilitiesUIListBase
	{
		/// <summary>
		/// String array for database field mapping
		/// </summary>
		private readonly string[,] arrFields = {
			{"RowId", "TABLE_ID"},
			{"UserTableName","USER_TABLE_NAME"},
			{"CalcType","CALC_TYPE"},
			{"StartDt","START_DATE"},
			{"TableType","TABLE_TYPE"},
			{"CalcTypeCode","CALC_TYPE"},
			{"OdbcName","ODBC_NAME"},
			{"HiddenUserTableName","USER_TABLE_NAME"},
			{"EndDt","END_DATE"},
			{"Priority","PRIORITY"},
			{"EobFormName","EOB_FORM"},
			{"State","STATE"},
			{"DbType","CALC_TYPE"},
			{"UcrPerc","UCR_PERCENTILES"},
			{"DefPerc","DEFAULT_PERCENTILE"},
			{"EobCode","EOB_CODE_FILE" },
            {"UploadStatus","UPLOAD_STATUS" },
			{"JobId","JOB_ID" }
            };

		/// <summary>
		/// String array for UCR
		/// </summary>
		private readonly string[] arrUCR =
				{
            "Standard(50,60,70,75,80,85,90,95)",
            "Expanded(25,30,40,50,60,70,80,90)",
            "Combined(25,30,40,50,60,70,75,80,85,90,95)"
            };

		readonly int m_iClientId = 0;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        private readonly bool isLinux;


        /// <summary>
        /// Default constructor with connection string
        /// </summary>		
        public BrsFeeTable(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
			: base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
			m_iClientId = p_iClientId;
			connectionStrings = ConnectionStringKeys;
            isLinux = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppkeys("UseFeeScheduleLinux", p_UserLogin.objRiskmasterDatabase.ConnectionString, p_UserLogin.ClientId, p_UserLogin.Configuration));
            this.Initialize();
		}

		/// <summary>
		/// Initialize private variables and properties
		/// </summary>
		new private void Initialize()
		{
			base.TableName = "FEE_TABLES ";
			base.KeyField = "TABLE_ID";
			base.RadioName = "BRSFeeTableList";
			base.WhereClause = "1=1";
			base.OrderByClause = " PRIORITY, START_DATE DESC";
			base.InitFields(arrFields);
			base.Initialize();
		}

		/// <summary>
		/// Gets the data for the form with xml structure
		/// </summary>
		/// <param name="p_objXmlDocument">Input xml document with structure</param>
		/// <returns>Xml document with data and structure</returns>
		public FeeScheduleList Get(XmlDocument p_objXmlDocument, UserLogin objUserLogin, string lookupSearchFilter)
		{
            XmlNodeList objNodLst;
			FeeScheduleList feeScheduleList = new ();
			StringBuilder strSQL = new ();
			Dictionary<string, object> dicParams = new ();
			int iEOBCodeId;
			int j;
			try
			{
				XMLDoc = p_objXmlDocument;

                if (!string.IsNullOrEmpty(lookupSearchFilter))
                {
                    base.WhereClause = $"TABLE_ID > 0 AND {lookupSearchFilter}";
                }
                else
                {
                    base.WhereClause = "TABLE_ID > 0";
                }

				base.Get();
				objNodLst = p_objXmlDocument.SelectNodes("//listrow//CalcType");
				foreach (XmlElement objElm in objNodLst)
				{
					objElm.InnerText = UTILITY.BRSDatabaseType[Conversion.ConvertStrToInteger(objElm.InnerText)];

				}

                using (DbConnection objConn = DbFactory.GetDbConnection(ConnectString))
                {
                    objConn.Open();
                    objNodLst = p_objXmlDocument.SelectNodes("//listrow//BrsModCount");
                    foreach (XmlElement objElm in objNodLst)
                    {
                        objElm.InnerText = objConn.ExecuteScalar("SELECT COUNT(*) FROM BRS_MOD_VALUES WHERE FEETABLE_ID = " + objElm.ParentNode.FirstChild.InnerText).ToString();
                    }

                    objNodLst = p_objXmlDocument.SelectNodes("//listrow//OdbcCount");
                    foreach (XmlElement objElm in objNodLst)
                    {
                        objElm.InnerText = objConn.ExecuteInt("SELECT COUNT(*) FROM FEE_TABLES WHERE ODBC_NAME = " + objElm.ParentNode.SelectSingleNode("//OdbcName").ToString()).ToString();
                    }
                }

				if (p_objXmlDocument != null && p_objXmlDocument.SelectSingleNode("//BRSFeeTableList") != null)
				{
					feeScheduleList = p_objXmlDocument.SelectSingleNode("//BRSFeeTableList").OuterXml.DeserializeXML<FeeScheduleList>();
				}

				List<ComboItems> dbTypeList = new ();
				foreach (KeyValuePair<int, string> kvp in UTILITY.BRSDatabaseType.OrderBy(i => i.Value))
				{
					dbTypeList.Add(new ComboItems { Value = kvp.Key.ToString(), Label = kvp.Value });
				}


				List<ComboItems> eobList = new ();
				using (LocalCache objCache = new (ConnectString, m_iClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings))
				{
					iEOBCodeId = objCache.GetTableId("EOB_CODES");
				}

                strSQL.Append("SELECT SYSTEM_TABLE_NAME,TABLE_ID FROM GLOSSARY  ");
				strSQL.Append(string.Format(" WHERE RELATED_TABLE_ID = {0}", "~RELATED_TABLE_ID~"));

				dicParams.Add("RELATED_TABLE_ID", iEOBCodeId);
				
                using (DbReader objRdr = DbFactory.ExecuteReader(base.ConnectString, strSQL.ToString(), dicParams))
				{
					while (objRdr.Read())
					{
						eobList.Add(new ComboItems { Value = objRdr.GetInt32("TABLE_ID").ToString(), Label = objRdr.GetString("SYSTEM_TABLE_NAME") });
					}
				}
				List<ComboItems> ucrList = new ();

				for (int i = 0; i < arrUCR.GetLength(0); i++)
				{
					j = i + 1;
					ucrList.Add(new ComboItems { Value = j.ToString(), Label = arrUCR[i] });
				}

                ucrList = ucrList.OrderBy(i => i.Label).ToList();

				for (int i= 0; i< feeScheduleList.feeScheduleList.Count; i++)
                {
                    using LocalCache objCache = new (ConnectString, m_iClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
                    string shortCode = string.Empty;
                    string stateName = string.Empty;
                    objCache.GetStateInfo(Conversion.ConvertStrToInteger(feeScheduleList.feeScheduleList[i].State), ref shortCode, ref stateName);

                    Codes codes = new ()
                    {
                        Id = Conversion.ConvertStrToInteger(feeScheduleList.feeScheduleList[i].State),
                        Desc = stateName,
                        ShortCode = shortCode,
                    };
                    string sKey = string.Format("local_{0}_{1}_{2}", 682, m_iClientId, objUserLogin.objUser.NlsCode.ToString());
                    Dictionary<string, object> valuePairs = objCache.GetLocalResourcesByPage(sKey, 682, string.Empty, objUserLogin.objUser.NlsCode.ToString());
                    switch (feeScheduleList.feeScheduleList[i].DbType)
                    {
                        case "12":
                            feeScheduleList.feeScheduleList[i].ActionTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblBasicTable")).Value).Description;
                            feeScheduleList.feeScheduleList[i].IsActionEnable = true;
                            break;
                        case "14":
                            feeScheduleList.feeScheduleList[i].ActionTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblModifierVal")).Value).Description;
                            feeScheduleList.feeScheduleList[i].IsActionEnable = true; 
                            feeScheduleList.feeScheduleList[i].ExtendedTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblExtendedTable")).Value).Description;
                            feeScheduleList.feeScheduleList[i].IsExtendedTable = true;
                            break;
                        case "15":
                            feeScheduleList.feeScheduleList[i].ActionTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblFactor")).Value).Description; 
                            feeScheduleList.feeScheduleList[i].IsActionEnable = true; 
                            break;
                        case "16":
                        case "17":
                            feeScheduleList.feeScheduleList[i].IsActionEnable = false;
                            break;
                        case "20":
                            feeScheduleList.feeScheduleList[i].ActionTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblperdiem")).Value).Description;
                            feeScheduleList.feeScheduleList[i].IsActionEnable = true; 
                            break;
                        default:
                            feeScheduleList.feeScheduleList[i].ActionTitle = ((Claims.Models.Resource)valuePairs.FirstOrDefault(x => x.Key.Equals("lblModifierVal")).Value).Description;
                            feeScheduleList.feeScheduleList[i].IsActionEnable = true;
                            break;
                    }

                    string jobType = string.Empty;

                    SetUploadStatus (feeScheduleList, i);

                    string jobStatus = GetJobStatus(feeScheduleList.feeScheduleList[i].UploadStatus);

                    GetStatus(jobStatus, out jobType);

                    JobStatusOption jobStatusOption = new()
                    {
                        State = jobStatus,
                        Type = jobType
                    };

                    EntityStatus entityStatus = new()
                    {
                        State = jobStatus
                    };

                    feeScheduleList.feeScheduleList[i].Entity = entityStatus;
                    feeScheduleList.feeScheduleList[i].Status = jobStatusOption;
                    feeScheduleList.feeScheduleList[i].StateCode = codes;
                    feeScheduleList.feeScheduleList[i].FeeSchedule = feeScheduleList.feeScheduleList[i].OdbcName;
                    feeScheduleList.feeScheduleList[i].StartDate = feeScheduleList.feeScheduleList[i].StartDt;
                    feeScheduleList.feeScheduleList[i].EndDate = feeScheduleList.feeScheduleList[i].EndDt;
                    feeScheduleList.feeScheduleList[i].StartDt = Conversion.GetDate(Conversion.GetDateInServerFormat(feeScheduleList.feeScheduleList[i].StartDt, objUserLogin.objUser.NlsCode.ToString(), m_iClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings));
                    feeScheduleList.feeScheduleList[i].EndDt = Conversion.GetDate(Conversion.GetDateInServerFormat(feeScheduleList.feeScheduleList[i].EndDt, objUserLogin.objUser.NlsCode.ToString(), m_iClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings));
                    feeScheduleList.feeScheduleList[i].DbTypeList = dbTypeList;
                    feeScheduleList.feeScheduleList[i].EobCodeList = eobList;
                    feeScheduleList.feeScheduleList[i].UcrPercList = ucrList;
                }

                return feeScheduleList;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("BRSFeeTable.Get.Err", m_iClientId), p_objEx);
			}
		}

       
        private void SetUploadStatus(FeeScheduleList feeScheduleList, int i)
        {
            if (string.IsNullOrEmpty(feeScheduleList.feeScheduleList[i].UploadStatus) || feeScheduleList.feeScheduleList[i].UploadStatus.Equals("0"))
            {
                if (isLinux)
                {
                    var isActionRequried = Conversion.ConvertObjToInt(feeScheduleList.feeScheduleList[i].DbType, m_iClientId) switch
                    {
                        0 or 1 or 2 or 3 or 4 or 7 or 8 or 13 => true,
                        _ => false,
                    };

                    if (isActionRequried)
                    {
                        feeScheduleList.feeScheduleList[i].UploadStatus = "11";
                    }
                    else
                    {
                        feeScheduleList.feeScheduleList[i].UploadStatus = "3";
                    }
                }
                else
                {
                    feeScheduleList.feeScheduleList[i].UploadStatus = "3";
                }
            }
        }
      
        public string GetJobStatus(string uploadStateId)
        {
            string sSQL = "SELECT JOB_STATE FROM TM_JOB_STATE WHERE JOB_STATE_ID = " + uploadStateId;
            string jobState = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, sSQL));
			return jobState;
        }

        private static void GetStatus(string jobState, out string jobType)
        {
            switch (jobState.ToLower())
            {
                case "completed with error":
                case "failure to launch":
                    {
                        jobType = "danger";
                    }
                    break;
                case "disabled":
                case "scheduled to abort":
                case "aborted":
                    {
                        jobType = "secondary";
                    }
                    break;
                case "running":
                    {
                        jobType = "warning progress-bar-animated";
                    }
                    break;
                case "completed":
                    {
                        jobType = "success";
                    }
                    break;
                case "scheduled to run":
                    {
                        jobType = "dark";
                    }
                    break;
                case "pending user verification":
                case "completed with validation errors":
                    {
                        jobType = "validation-error";
                    }
                    break;
                case "action required":
                    {
                        jobType = "info";
                    }
                    break;
                default:
                    {
                        jobType = "light";
                    }
                    break;
            }
        }

        public MdbFilesList GetMdbList(string lookupSearchFilter)
		{
			MdbFilesList mdbFilesList = new ();

            string sSQL;

            sSQL = "SELECT FEESCHD_NAME, DB_PATH, CALC_TYPE FROM BRS_FEESCHD WHERE IS_FEESCH_CONVERT != 1 AND ";

            if (DbFactory.GetDatabaseType(ConnectString) == eDatabaseType.DBMS_IS_ORACLE)
            {
                 sSQL = $"{sSQL} DB_PATH IS NOT NULL";
            }
            else
            {
                sSQL = $"{sSQL} (DB_PATH !='' OR DB_PATH != NULL)";
            }

            if (!string.IsNullOrEmpty(lookupSearchFilter))
            {
                sSQL = $"{sSQL} AND {lookupSearchFilter}";
            }

            using (DbReader objRdr = DbFactory.ExecuteReader(ConnectString, sSQL))
			{
				while (objRdr.Read())
				{
					    MdbFileModel mdbFileModel = new () { FeeScheduleName = objRdr.GetString("FEESCHD_NAME") , 
						Path = objRdr.GetString("DB_PATH"),
						FeeSchudleType = objRdr.GetInt32("CALC_TYPE"),
                        FileName = objRdr.GetString("DB_PATH").Split("\\").LastOrDefault(),
						FeeScheduleMDBFile = objRdr.GetString("DB_PATH").Split("\\").LastOrDefault()?.Split(".").FirstOrDefault(),
                    };

					mdbFilesList.MdbList.Add(mdbFileModel);
				}
			}

			return mdbFilesList;
		}

		/// <summary>
		/// Deletes a record from the fee table list
		/// </summary>
		/// <param name="p_objXmlDoc">Input xml document</param>
		/// <returns>Xml document without the deleted record</returns>
		public XmlDocument Delete(XmlDocument p_objXmlDoc)
		{
			string sSQL;
			string sTableId = string.Empty;
			string sODBCFeeTable = "";
            string sFeeTablePath = "";
            int feeScheduleType = 0;
            int uploadStatus = 0;
			XmlElement objNod;
			try
			{
				XMLDoc = p_objXmlDoc;
                 objNod = (XmlElement)p_objXmlDoc.SelectSingleNode("//control[@name='RowId']");
				if (objNod is not null && !String.IsNullOrEmpty(objNod.InnerText))
				{
					sTableId = objNod.InnerText;
                }

                sSQL = "SELECT ODBC_NAME, DB_PATH, FEE_TABLES.CALC_TYPE, UPLOAD_STATUS FROM BRS_FEESCHD, FEE_TABLES WHERE TABLE_ID = " +
                      sTableId + " AND ODBC_NAME = FEESCHD_NAME";

				using (DbReader objRdr = DbFactory.GetDbReader(ConnectString, sSQL))
				{
					if (objRdr.Read())
					{
						sODBCFeeTable = objRdr.GetString("ODBC_NAME");
                        feeScheduleType = objRdr.GetInt32("CALC_TYPE");
                        sFeeTablePath = objRdr.GetString("DB_PATH");
                        uploadStatus = objRdr.GetInt32("UPLOAD_STATUS");

                    }
				}
               
				base.KeyFieldValue = sTableId;
				base.Delete();

                sSQL = "DELETE FROM BRS_FEESCHD WHERE FEESCHD_NAME = '" + sODBCFeeTable + "'";
				using (DbConnection objCon = DbFactory.GetDbConnection(ConnectString))
				{
					objCon.Open();
					objCon.ExecuteNonQuery(sSQL);
				}

				if (!isLinux)
				{
                    DeleteTempTableData(sODBCFeeTable);

                    if (File.Exists(sFeeTablePath))
                        File.Delete(sFeeTablePath);
                }
				else
				{
                    if (uploadStatus == 3)
                    {
                        DeleteFeeScheduleTypeTable(feeScheduleType, sODBCFeeTable);
                    }
                }

                return p_objXmlDoc;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("BRSFeeTable.Delete.Err", m_iClientId), p_objEx);
			}
		}

        private void DeleteTempTableData(string feeTable)
        {
            string fileName = $"MDB_{feeTable}.zip";

            Dictionary<string, object> dictParams = new()
            {
                { "fileName", fileName }
            };
            string sql = $"DELETE FROM TEMP_DOCUMENT_STORAGE WHERE FILENAME = ~fileName~";
            DbFactory.ExecuteNonQuery(ConnectString, sql, dictParams);
        }

        private void DeleteFeeScheduleTypeTable(int feeScheduleType, string feeScheduleName)
        {
			try
			{
                string tableList = string.Empty;
                bool isAllowDeleted = false;

                switch (feeScheduleType)
                {
                    case 0:   //ImportUCR94
                        tableList = "UCRCPT_" + feeScheduleName + ", UCRFCT_" + feeScheduleName + ", UCRRVS_" + feeScheduleName + ", UCRZIP_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 1:
                        tableList = "UCRCPTCE_" + feeScheduleName + ", UCRFCT_" + feeScheduleName + ", UCRRVSCE_" + feeScheduleName + ", UCRZIP_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 2:
                    case 13:
                        tableList = "WRKMAS_" + feeScheduleName + ", WRKZIP_" + feeScheduleName + ", WRKUVA_" + feeScheduleName + ", WRKFCT_" + feeScheduleName + ", WRKMOD_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 3:
                        tableList = "OPUCPTCE_" + feeScheduleName + ", OPUFCT_" + feeScheduleName + ", OPURVSCE_" + feeScheduleName + ", OPUWRD_" + feeScheduleName + ", OPUZIP_" + feeScheduleName + ", OPUSPC_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 4:
                        tableList = "HCPCPTCE_" + feeScheduleName + ", HCPFCT_" + feeScheduleName + ", HCPRVSCE_" + feeScheduleName + ", HCPSPC_" + feeScheduleName + ", HCPWRD_" + feeScheduleName + ", HCPZIP_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 7:
                        tableList = "ANECPT_" + feeScheduleName + ", ANECRX_" + feeScheduleName + ", ANEFCT_" + feeScheduleName + ", ANERVS_" + feeScheduleName + ", ANEZIP_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 8:
                        tableList = "DENADACE_" + feeScheduleName + ", DENFCT_" + feeScheduleName + ", DENRVSCE_" + feeScheduleName + ", DENSPC_" + feeScheduleName + ", DENWRD_" + feeScheduleName + ", DENZIP_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    case 19:
                        tableList = "CODE_RVU_CF_" + feeScheduleName + ", GPCI_BY_ZIP_" + feeScheduleName + ", MODS_" + feeScheduleName;
                        isAllowDeleted = true;
                        break;
                    default:
                        isAllowDeleted = false;
                        break;
                }

                if (isAllowDeleted)
                {
                    string sSQL = "DROP TABLE " + tableList;
                    using DbConnection objCon = DbFactory.GetDbConnection(ConnectString);
                    objCon.Open();
                    objCon.ExecuteNonQuery(sSQL);
                }
            }
            catch (Exception)
            {
                throw new RMAppException("DeleteFeeScheduleTypeTable");
            }
        }

		public bool CheckAllFeeScheduleStatusCompleted()
		{
            string sSQL = "SELECT COUNT(UPLOAD_STATUS) FROM FEE_TABLES where UPLOAD_STATUS in (1,2)";
            int count = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.ConnectString, sSQL), m_iClientId);
            return count <= 0 ;
        }

        public static bool ScheduleTask(UserLogin userLogin, ImportFeeScheduleModel importFeeScheduleModel, bool isValidToken)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager;
            string mdbToXlsxUrl = RMConfigurationManager.GetAppSetting(userLogin.Configuration, "ExportFeeSchduleUrl", userLogin.ClientId, userLogin.objUser.NlsCode, userLogin.AuthToken);
            string sTMConnectionString;
            int tempFileRowId = 0;
            try
            {
                string sSQL = "SELECT TABLE_ID FROM FEE_TABLES WHERE USER_TABLE_NAME='" + importFeeScheduleModel.FeeScheduleName + "'";
                string feeSchTableId = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQL));

                objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(userLogin, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                ScheduleDetails objSchedule;
                int iTypeId = 0;
                objSchedule = new ScheduleDetails
                {
                    ScheduleState = 1,
                    ScheduleTypeId = 1,
                };

                sTMConnectionString = userLogin.ConnectionStrings.TaskManagerDataSource;
                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE NAME  = 'Import Fee Schedule' ";
                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], userLogin.ClientId);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("LossCodeMapping.NotFound.Task", userLogin.ClientId));
                    }
                }

                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = string.Empty;
                objSchedule.FinalRunDTTM = string.Empty;
                objSchedule.TaskName = "Import Fee Schedule";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;
                objSchedule.Config = "<Task Name=\"ImportFeeSchedule\" cmdline=\"yes\"><Path>ImportFeeSchedule.exe</Path><Args><arg type=\"datasource\" key=\"datasource\">"
                            + userLogin.objRiskmasterDatabase.DataSourceName
                            + "</arg><arg type=\"loginname\" key=\"loginname\">"
                            + userLogin.LoginName
                            + "</arg><arg type=\"tempfilerowid\" key=\"tempfilerowid\">"
                            + Conversion.ConvertObjToStr(tempFileRowId)
                            + "</arg><arg type=\"importfeeSchedule\"  key=\"jobid\">0</arg>"
                            + "<arg type =\"clientid\" key=\"clientid\">"
                            + Conversion.ConvertObjToStr(userLogin.ClientId)
                            + "</arg>"
                            + "<arg type =\"provider\" key=\"provider\">"
                            + importFeeScheduleModel.Provider
                            + "</arg>"
                            + "<arg type =\"feeschedulename\" key=\"feeschedulename\">"
                            + importFeeScheduleModel.FeeScheduleName
                            + "</arg>"
                            + "<arg type =\"feescheduletype\" key=\"feescheduletype\">"
                            + importFeeScheduleModel.FeeScheduleType
                            + "</arg>"
                            + "<arg type =\"uploadstatus\" key=\"uploadstatus\">"
                            + importFeeScheduleModel.UploadStatus
                            + "</arg>"
                            + "<arg type =\"cptrvu\" key=\"cptrvu\">"
                            + importFeeScheduleModel.CptRvu
                            + "</arg>"
                            + "<arg type =\"gpci\" key=\"gpci\">"
                            + importFeeScheduleModel.Gpci
                            + "</arg>"
                            + "<arg type =\"mods\" key=\"mods\">"
                            + importFeeScheduleModel.Mods
                            + "</arg>"
                            + "<arg type =\"isvalidtoken\" key=\"isvalidtoken\">"
                            + Conversion.ConvertObjToStr(isValidToken)
                            + "</arg>"
                            + "<arg type =\"targetdir\" key=\"targetdir\">"
                            + importFeeScheduleModel.TargetDir
                            + "</arg>"
                            + "<arg type =\"mdbtoxlsxurl\" key=\"mdbtoxlsxurl\">"
                            + mdbToXlsxUrl
                            + "</arg>"
                            + "<arg type =\"feeschtableid\" key=\"feeschtableid\">"
                            + feeSchTableId
                            + "</arg>"
                            + "<arg type=\"uploadid\" key=\"uploadid\">"
                            + importFeeScheduleModel.UploadId
                            + "</arg>"
                            + "</Args></Task>";

                int iAlreadyScheduledCount = 0;
                sSql = RegexCollection.CheckOracleDb().Match(sTMConnectionString).Success
                    ? $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('{objSchedule.Config}'))"
                    : $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('{objSchedule.Config}')";

                iAlreadyScheduledCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(sTMConnectionString, sSql), userLogin.ClientId);

                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return false;
                }

                DateTime date;
                string dateTime = $"{Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).ToShortDateString()} {Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).ToShortTimeString()}";
                date = Convert.ToDateTime(dateTime);
                objSchedule.NextRunDTTM = date.ToString("yyyyMMddHHmmss");
                objSchedule.DayOfMonth = 0;
                string cronExpression = $"0 {date.Minute} {date.Hour} {date.Day} {date.Month} ? {date.Year}";
                objSchedule.CronExpression = cronExpression;
                objSchedule.CronDescription = ExpressionDescriptor.GetDescription(cronExpression);

                objTaskManager.SaveSettings(objSchedule);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.TaskScheduler.Exception", userLogin.ClientId), e);
            }

            return true;
        }

    }
}