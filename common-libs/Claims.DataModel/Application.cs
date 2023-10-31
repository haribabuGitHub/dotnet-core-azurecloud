/*Initial Design: Wizard Dev Team
 * Initial Implementation: BSB 04.22.2004
 * 
 * Application.cs contains the two root objects for dealing with the Riskmaster.DataModel which is the 
 * reincarnation of the RMObjLib Visual Basic COM module.
 * 
 * All objects publicly accessible in the DataModel must derive from the base DataModel classes.  This
 * ensures proper interfaces exist for the DataModel framework itself and that interfaces exposed for 
 * product automation are consistent.
 * 
 * All DataModel objects must be created through the ModelFactory class methods.  These
 * methods gaurantee proper population of the Context property(ies) on all DataModel objects.
 * 
 * In order to instantiate the ModelFactory (required before any other DataModel objects can be used.)
 * the client must "initialize" the factory by providing appropriate credentials and or global configuration information.
 * 
 * The Context class completes the equivalence with CRMApplication by storing global information
 * that must be shared by all DataModel objects in a single session.
 *   
 * For example these objects must be able to share a single Database connection in order 
 * to accomplish transactional updates.  
 * 
 */


using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.Models;
using Claims.Scripting;
using Claims.Security;
using Claims.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Claims.DataModel
{
    #region Enumerations
    public enum SupplementalFieldTypes
	{
		SuppTypeText = 0,
		SuppTypeNumber = 1,
		SuppTypeCurrency = 2,
		SuppTypeDate = 3,
		SuppTypeTime = 4,
		SuppTypeMemo = 5,
		SuppTypeCode = 6,
		SuppTypePrimaryKey = 7,
		SuppTypeEntity = 8,
		SuppTypeState = 9,
		SuppTypeClaimLookup = 10,
		SuppTypeFreeText = 11,
		SuppTypeEventLookup = 12,
		SuppTypeVehicleLookup = 13,
		SuppTypeMultiCode = 14, //        ' JP 4/30/2002
		SuppTypeMultiState = 15, //       ' JP 4/30/2002
		SuppTypeMultiEntity = 16,//      ' JP 4/30/2002
		SuppTypeSecondaryKey = 20,
        SuppTypeUserLookup = 22,//sharishkumar Jira 6415
        SuppTypeCheckBox = 31,//MITS # 29793 - 20120926 - bsharma33 - BR Id # 5.1.22 
		SuppTypeGrid = 17, // Shivendu for Supplemental Grid
        SuppTypeAttachedRecord =21,//skhare7 attached recordNumber for Diary search
		SuppTypePolicyTrackingLookup = 18,
		SuppTypePolicyManagementLookup = 19,
        SuppTypeHTML = 25,//asharma326 JIRA 6422
        SuppTypeHyperlink = 23, //WWIG GAP20A - agupta298 - MITS 36804 - JIRA-4691
        SuppHistoryGrid = 26, //RMA-29109
        SuppTypeMultiTextCode = 34,
        SuppTypeAttachmentIC = 35,
        SuppTypeMultiEntityIC = 36,
        SuppTypeProgressNoteIC = 40,
		SuppTypeAdminTrackingLookup=41,
        SuppTypeEmail = 42,
		SuppTypeSysAdminTrackingLookup = 43
	}

	public enum PiType
	{
		PiEmployee = 1,
		PiMedicalStaff = 2,
		PiOther = 3,
		PiPatient = 4,
		PiPhysician = 5,
		PiWitness = 6, 
        PiDriver =7
	}

	enum DMTrace
	{
		None = 0,
		Connect = 1,
		Disconnect = 2,
		UnInitializerStack = 64,
		InitializerStack = 128
	} 
	#endregion

	/// <summary>
	/// Context class holds global context information for the current DataModel objects.
	/// During creation of DataModel objects in the Factory, the Context property of each
	/// is set to a single shared Context instance held in the factory.
	/// </summary>
	public sealed class Context : IDisposable
	{

		//So far this is the only application state we really have populated...
		public delegate void PostTransCommitHandler();

        private readonly Claims.Security.RiskmasterDatabase m_objRMDB;
		private readonly Claims.Security.UserLogin m_objUserLogin;
		private Claims.Db.DbConnection m_objConn = null;
		private Claims.Db.DbTransaction m_objTrans = null;
		private Claims.Db.DbConnection m_objConnLookup = null;
		private Claims.Settings.SysParms m_objSysParms = null;
		private WeakReference m_pFactory = null;
		private LocalCache m_LocalCache = null;
		private Claims.Scripting.ScriptEngine m_objScriptEngine = null;
		private bool m_RegScriptFlagsLoaded = false;
		private Hashtable m_objScriptValidationErrors = null;
		private Hashtable m_objScriptWarningErrors = null;
		private const string CodeAccessPublicKey = "0x00240000048000009400000006020000002400005253413100040000010001007D4803001C5CD7C2B19D9EE894D4BB28ED97F0AC4D3D5C101DA3EF7E12747BF213C1A0DA0F8EA293FA9643671D2B73746D5378F57C5F93E1BE68C1880FB6F1825D6EC9BDA12FB0C45960CD08AE493F0C7E6EB394F57461AD6496FA039C916293A395DC820D1F24B603EBBD69917EEE6A51FA2526E0FF376752DCE16083F587B6";
		public event PostTransCommitHandler OnPostTransCommit;
		private Hashtable m_RecordDefaults = null;
		private bool isDisposed = false;
		private bool m_runValidation = false;
		private bool m_runInitialization = false;
		private bool m_runCalculateData = false;
		private bool m_runBeforeSave = false;
		private bool m_runAfterSave = false;
        private bool m_runBeforeDelete = false;
		private bool m_WarningErrorsCleared = false;//Added by Shivendu for MITS 12258.
        private bool m_isDataCollection = false;
        private string m_dataCollectionName = string.Empty;
        private bool m_isRequestFromApprover = false;
        private readonly List<string> objPostCommitDataObjRefreshList = new List<string>();
        private readonly IConfiguration configuration;
		private readonly ConnectionStrings connectionStrings;
        private readonly IWebHostEnvironment webHostEnvironment;

        /// <summary>
        /// PostCommitDataObjRefreshList
        /// </summary>
        public List<string> PostCommitDataObjRefreshList
        {
            get
            {
                return objPostCommitDataObjRefreshList;
            }
        }
        /// <summary>
        /// Add ObjectTypes To RefreshList
        /// </summary>
        /// <param name="classTypeName">class name</param>
        public void AddObjectTypesToRefreshList(string classTypeName)
        {
            objPostCommitDataObjRefreshList.Add(classTypeName.ToLower());
        }
        /// <summary>
        /// Remove ObjectTypes From RefreshList
        /// </summary>
        /// <param name="classTypeName"></param>
        public void RemoveObjectTypesFromRefreshList(string classTypeName)
        {
            objPostCommitDataObjRefreshList.Remove(classTypeName.ToLower());
        }
        /// <summary>
        /// Returns Point Connection string only if it was set explicitely.
        /// </summary>
        public string PointConnectionString { get; set; } = string.Empty;
        //rupal:end, omig

        /// <summary>
        /// Gets or Sets value whether mode in which datamodel is initialised is import tool or not.
        /// </summary>
        public bool IsImportToolMigration { get; set; } = false;
        //rupal:end, omig

        public IConfiguration Configuration => this.configuration;
		public ConnectionStrings ConnectionStrings => this.connectionStrings;
        public IWebHostEnvironment WebHostEnvironment => this.webHostEnvironment;

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="tupleParameter">Tuple Paramter.</param>
        /// <param name="objFactory">instance of DataModelFactory</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
#pragma warning disable S107 // Methods should not have too many parameters
        internal Context(Tuple<IConfiguration, ConnectionStrings , string, int , IWebHostEnvironment> tupleParameter, DataModelFactory objFactory, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
#pragma warning restore S107 // Methods should not have too many parameters
        {
			IConfiguration _configuration = tupleParameter.Item1;
			ConnectionStrings _connectionStrings = tupleParameter.Item2;
			string _strDbConnectionString = tupleParameter.Item3;
			int _p_iClientId = tupleParameter.Item4;
			IWebHostEnvironment _webHostEnvironment = tupleParameter.Item5;
            this.configuration = _configuration;
			this.connectionStrings = _connectionStrings;
			this.webHostEnvironment = _webHostEnvironment;
			InitializeContext(_strDbConnectionString, objFactory, _p_iClientId, isDataCollection, dataCollectionName, isRequestFromApprover);
            m_objRMDB = new RiskmasterDatabase(_p_iClientId, connectionStrings)
            {
                ConnectionString = _strDbConnectionString
            };
            m_LocalCache = new LocalCache(_strDbConnectionString, _p_iClientId, configuration, connectionStrings);
			m_objSysParms = new SysParms(_strDbConnectionString, _p_iClientId, configuration, connectionStrings);
		} // constructor



        /// <summary>
        /// Provides handles to associated objects with DataModelFactory
        /// </summary>
        /// <param name="objUserLogin">instance of UserLogin class</param>
        /// <param name="objFactory">instance of current DataModelFactory class</param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
		/// <param name="webHostEnvironment">Web Host Environment.</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        internal Context(UserLogin objUserLogin, DataModelFactory objFactory, int p_iClientId,IWebHostEnvironment webHostEnvironment, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
		{
			m_objUserLogin = objUserLogin;
			this.configuration = objUserLogin.Configuration;
			this.connectionStrings = objUserLogin.ConnectionStrings;
			this.webHostEnvironment = webHostEnvironment;
			m_objRMDB = objUserLogin.objRiskmasterDatabase;
			InitializeContext(objUserLogin.objRiskmasterDatabase.ConnectionString, objFactory, p_iClientId, isDataCollection, dataCollectionName, isRequestFromApprover);
		}//constructor

        /// <summary>
        /// Initializes the context class with appropriate values to populate member variables etc.
        /// </summary>
        /// <param name="strDbConnectionString">string containing the database connection string</param>
        /// <param name="objFactory">instance of DataModelFactory</param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        internal void InitializeContext(string strDbConnectionString, DataModelFactory objFactory, int p_iClientId, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
		{
			m_pFactory = new WeakReference(objFactory);
			m_objSysParms = new SysParms(strDbConnectionString, p_iClientId, this.configuration, this.connectionStrings);
			
			//Open the required database connections
			m_objConn = DbFactory.GetDbConnection(strDbConnectionString);
			m_objConn.Open();
			// Add special case logic for Sharing a Connection on specific vendors when possible.
			if (m_objConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
			{
				m_objConnLookup = m_objConn;
			}//if
			else
			{
				m_objConnLookup = DbFactory.GetDbConnection(strDbConnectionString);
				m_objConnLookup.Open();
			}
			m_objScriptValidationErrors = new Hashtable();
			m_objScriptWarningErrors = new Hashtable();
            ClientId = p_iClientId;
            m_isDataCollection = isDataCollection;
            m_dataCollectionName = dataCollectionName;
            m_isRequestFromApprover = isRequestFromApprover;

        }

		public void PostTransThrow()
		{

			if (OnPostTransCommit != null)
			{
				PostTransCommitHandler objEventToInvoke = OnPostTransCommit;
				OnPostTransCommit = null;
				objEventToInvoke();
			}

		}
        public void DestroyPostTransForMigration()
        {
            OnPostTransCommit = null;
        }
		
		public void PreInitThrow(DataObject o, InitObjEventArgs e)
		{
			if (PreInit != null && PreInitOwner == o.GetType().Name)
			{

				PreInit(o, e);
				PreInit = null;
				PreInitOwner = null;
			}

		}

		#region Public Properties
		public DataModelFactory Factory
		{
			get
			{
				if (m_pFactory != null && m_pFactory.IsAlive)
					return (m_pFactory.Target as DataModelFactory);
				return null;
			}

		}

		public LocalCache LocalCache
		{
			get
			{
				if (m_LocalCache != null)
					return m_LocalCache;
				else
				{
					m_LocalCache = new LocalCache(this.RMDatabase.ConnectionString, ClientId, this.configuration, this.ConnectionStrings);
					return m_LocalCache;
				}
			}
		}

		public SysParms InternalSettings
		{
			get
			{
				if (m_objSysParms != null)
					return m_objSysParms;
				else
				{
					m_objSysParms = new SysParms(this.RMDatabase.ConnectionString, this.ClientId, this.configuration, this.ConnectionStrings);
					return m_objSysParms;
				}
			}
		}

        /// <summary>
        /// IsDataCollection
        /// </summary>
        public bool IsDataCollection
        {
            get
            {
                return m_isDataCollection;
            }            
        }

        /// <summary>
        /// DataCollectionName
        /// </summary>
        public string DataCollectionName
        {
            get
            {
                return m_dataCollectionName;
            }
        }

        /// <summary>
        /// IsRequestFromApprover
        /// </summary>
        public bool IsRequestFromApprover
        {
            get
            {
                return m_isRequestFromApprover;
            }
        }

        /// <summary>
        /// ClientId for Cloud Environment and 0 for Non Cloud environment
        /// </summary>
        public int ClientId { get; set; } = 0;
        #endregion


        /// <summary>
        /// Retrieves and increments the current unique id counter for "tableName" from the Riskmaster Glossary.</summary>
        /// <param name="tableName">The name of the table who's next unique row id should be retrieved and incremented.</param>
        /// <returns>Integer containing the requested unique id value.</returns>
        public string GetRecordDefault(string className, int recordId)
		{
			string ret = "";
			if (recordId == 0 || className == "")
				return ret;

			//BSB Hack to handle Enhanced Policy.
			if (className == "Policy" && InternalSettings.SysSettings.UseEnhPolFlag != 0)
			{
				className = "PolicyEnh";
			}

			string sKey = $"RD_{className}_{recordId}";

			if (m_RecordDefaults == null)
			{
				m_RecordDefaults = new Hashtable(10);
			}

			if (m_RecordDefaults.ContainsKey(sKey))
			{
				return m_RecordDefaults[sKey] as string;
			}

			try
			{
				DataObject obj = this.Factory.GetDataModelObject(className, false) as DataObject;
				if (obj == null)
					return ret;

				obj.MoveTo(recordId);
				ret = obj.Default;
				m_RecordDefaults.Add(sKey, ret);
			}
			catch (Exception) 
			{
				// Don't throw exception in case of failure.
			}

			return ret;

		}

		/// <summary>
		/// Retrieves and increments the current unique id counter for "tableName" from the Riskmaster Glossary.</summary>
		/// <param name="tableName">The name of the table who's next unique row id should be retrieved and incremented.</param>
		/// <returns>Integer containing the requested unique id value.</returns>
		public int GetNextUID(string tableName)
		{
            return Utilities.GetNextUID(this.DbConn.ConnectionString, tableName, ClientId);
		}

		#region Scripting Support

		public Hashtable ScriptWarningErrors
		{
			get
			{
				if (m_objScriptWarningErrors != null)
					return m_objScriptWarningErrors;
				else
				{
					m_objScriptWarningErrors = new Hashtable();
					return m_objScriptWarningErrors;
				}
			}
		}


		public void RunDataModelScript(ScriptTypes ScriptType, object objSender)
        {
#if NO_SCRIPT
			return;
#else

            string methodPrefix = "";
            string senderName = objSender.GetType().Name;
            if (string.Compare(senderName, "supplementals", true) == 0)
            {
                return;
            }

            LoadScriptFlags();
            if (!m_WarningErrorsCleared)
            {
                m_objScriptWarningErrors.Clear();
                m_WarningErrorsCleared = true;
            }
            switch (ScriptType)
            {
                case ScriptTypes.SCRIPTID_VALIDATE:
                    if (!m_runValidation)
                        return;
                    methodPrefix = "ValC";
                    m_objScriptValidationErrors.Clear();
                    break;
                case ScriptTypes.SCRIPTID_CALCULATE:
                    if (!m_runCalculateData)
                        return;
                    methodPrefix = "CalcC";
                    break;
                case ScriptTypes.SCRIPTID_INITIALIZE:
                    if (!m_runInitialization)
                        return;
                    methodPrefix = "InitC";
                    break;
                case ScriptTypes.SCRIPTID_BEFORESAVE:
                    if (!m_runBeforeSave)
                        return;
                    methodPrefix = "PSC";
                    break;
                case ScriptTypes.SCRIPTID_AFTERSAVE:
                    if (!m_runAfterSave)
                        return;
                    methodPrefix = "ASC";
                    break;
                case ScriptTypes.SCRIPTID_BEFOREDELETE:
                    if (!m_runBeforeDelete)
                        return;
                    methodPrefix = "PDC";
                    break;
            }

            RunDataModelScript(objSender, methodPrefix, senderName);
#endif
        }

        private void RunDataModelScript(object objSender, string methodPrefix, string senderName)
        {
            try
            {
                this.ScriptEngine.RunScriptMethod(methodPrefix + senderName, objSender);
                if (objSender is PersonInvolved)
                    this.ScriptEngine.RunScriptMethod(methodPrefix + "PersonInvolved", objSender);

            }
            catch (Exception ex)
            {
				StringBuilder sErrorMessage = new StringBuilder();
				sErrorMessage.Append(ex.Message);
                Exception oInnerEx = ex.InnerException;
                while (oInnerEx != null)
                {
					sErrorMessage.AppendFormat(" InnerException: {0}", oInnerEx.Message);
                    oInnerEx = oInnerEx.InnerException;
                }
                this.ScriptEngine.LogScriptError(methodPrefix + senderName, 0, ex.Source, sErrorMessage.ToString());
            }
        }

        public ScriptEngine ScriptEngine
		{
#pragma warning disable SYSLIB0003 // Type or member is obsolete
            [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = CodeAccessPublicKey)]
#pragma warning restore SYSLIB0003 // Type or member is obsolete
            get
			{
				if (m_objScriptEngine != null)
					return m_objScriptEngine;
				else
				{
					m_objScriptEngine = GetScriptEngine();
					return m_objScriptEngine;
				}
			}
		}

		public Hashtable ScriptValidationErrors
		{
			get
			{
				if (m_objScriptValidationErrors != null)
					return m_objScriptValidationErrors;
				else
				{
					m_objScriptValidationErrors = new Hashtable();
					return m_objScriptValidationErrors;
				}
			}
		}


		//Should be called AFTER all other context initialization is done.
		//Prepares a runnable script engine and sets flags from the Registry.
		private ScriptEngine GetScriptEngine()
		{
#if NO_SCRIPT
			return null;
#else
			ScriptEngine objEngine = new ScriptEngine(this.RMDatabase.ConnectionString, this.ClientId);

			LoadScriptFlags();

			// Plug in Helper Object Instances
			objEngine.SetGlobal(ScriptEngine.SCR_VAL_OBJ, m_objScriptValidationErrors);
			objEngine.SetGlobal(ScriptEngine.SCR_WAR_OBJ, m_objScriptWarningErrors);
			objEngine.SetGlobal(ScriptEngine.SCR_UTIL_OBJ, this.InternalSettings);
			objEngine.SetGlobal(ScriptEngine.SCR_USER_OBJ, this.RMUser);
			objEngine.SetGlobal(ScriptEngine.SCR_CACHE_OBJ, this.LocalCache);
			objEngine.SetGlobal(ScriptEngine.SCR_STORE_OBJ, this.Factory.GetDataModelObject("DataStorage", true));
			objEngine.SetGlobal(ScriptEngine.SCR_ENV_OBJ, this.Factory.GetDataModelObject("ScriptEnvironment", true));
			objEngine.StartEngine();
			return objEngine;
#endif
		}
		/// <summary>
		/// Reads the Configuration File to determine whether or not Scripting has been enabled
		/// </summary>
		internal void LoadScriptFlags()
		{
			if (m_RegScriptFlagsLoaded)
			{
				return;
			}

			try
			{
                Hashtable objScriptingEvents = RMConfigurationManager.GetDictionarySectionSettings("ScriptingEvents", this.RMDatabase.ConnectionString, this.ClientId, this.Configuration, m_objUserLogin.objUser.NlsCode, m_objUserLogin.AuthToken); //add by mbegum6 for MT-Cloud for runnuning scripts RMA-34442.//RMA-57212
				m_runValidation = System.Convert.ToBoolean(objScriptingEvents["ValidationEnabled"]);
				m_runInitialization = System.Convert.ToBoolean(objScriptingEvents["InitializationEnabled"]);
				m_runCalculateData = System.Convert.ToBoolean(objScriptingEvents["CalculationEnabled"]);
				m_runBeforeSave = System.Convert.ToBoolean(objScriptingEvents["BeforeSaveEnabled"]);
				m_runAfterSave = System.Convert.ToBoolean(objScriptingEvents["AfterSaveEnabled"]);
                m_runBeforeDelete = System.Convert.ToBoolean(objScriptingEvents["BeforeDeleteEnabled"]);
			}
			catch (System.Configuration.ConfigurationErrorsException)
			{
				// If the specified configuration section does not exist, default all values to true
				m_runValidation = true;
				m_runInitialization = true;
				m_runCalculateData = true;
				m_runBeforeSave = true;
				m_runAfterSave = true;
                m_runBeforeDelete = true;
			}//catch


			//Set the loaded flag to true
			m_RegScriptFlagsLoaded = true;
		}//LoadScriptFlags 
		#endregion


		/// <summary>
		/// Summary of Context.RMUser.</summary>
		/// <returns>Not specified.</returns>
		/// <value>Value of Context.RMUser.</value>
		/// <remarks>none</remarks>
		/// <example>No example available.</example>
		public UserLogin RMUser { get { return m_objUserLogin; } }

		/// <summary>
		/// Summary of Context.RMDatabase.</summary>
		/// <returns>Not specified.</returns>
		/// <value>Value of Context.RMDatabase.</value>
		/// <remarks>none</remarks>
		/// <example>No example available.</example>
		public RiskmasterDatabase RMDatabase { get { return m_objRMDB; } }

		public DbConnection DbConn { get { return m_objConn; } }
        public DbConnection DbConnLookup { get { return m_objConnLookup; } }
        internal void SQLBindToExistingTransContext(DbConnection objToShareFrom, DbConnection objToBeginSharing)
		{
			DbParameter p;
			DbCommand cmd;
			string sBindToken;

			if (objToShareFrom.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
			{
				//Invoke sp_getbindtoken on the existing transactional connection.
				cmd = objToShareFrom.CreateCommand();
				cmd.Transaction = m_objTrans;
				cmd.CommandType = System.Data.CommandType.StoredProcedure;

				if (objToShareFrom.ConnectionType == eConnectionType.Odbc)
				{
					objToShareFrom.ExecuteNonQuery("SELECT SHORT_CODE FROM CODES WHERE CODE_ID=241", m_objTrans);
					cmd.CommandText = "{? = CALL sp_getbindtoken (?)}";
				}
				else
                {
                    cmd.CommandText = "sp_getbindtoken";
                }

                //Add return value slot
                p = cmd.CreateParameter();
				p.Size = 255;
				p.Direction = System.Data.ParameterDirection.ReturnValue;
				cmd.Parameters.Add(p);

				//Add output parameter to hold active binding token from the server.
				p = cmd.CreateParameter();
				p.ParameterName = "out_token";
				p.Direction = System.Data.ParameterDirection.Output;
				p.DbType = System.Data.DbType.AnsiString;
				p.Size = 255;
				cmd.Parameters.Add(p);

				//Get Results.
				cmd.ExecuteNonQuery();
				sBindToken = (cmd.Parameters["out_token"] as DbParameter).Value.ToString();

				//Invoke sp_bindsession on the new connection joining the transaction.
				cmd = objToBeginSharing.CreateCommand();
				cmd.CommandType = System.Data.CommandType.StoredProcedure;
				if (objToShareFrom.ConnectionType == eConnectionType.Odbc)
                {
                    cmd.CommandText = "{? = CALL sp_bindsession (?)}";
                }
                else
                {
                    cmd.CommandText = "sp_bindsession";
                }

                //Create slot for return value
                p = cmd.CreateParameter();
				p.Direction = System.Data.ParameterDirection.ReturnValue;
				p.Size = 4;
				cmd.Parameters.Add(p);

				//Create slot for required bind_token input. (just fetched by previous stored proc call)
				p = cmd.CreateParameter();
				p.ParameterName = "bind_token";
				p.Direction = System.Data.ParameterDirection.Input;
				p.DbType = objToShareFrom.ConnectionType == eConnectionType.Odbc
					? (System.Data.DbType)System.Data.Odbc.OdbcType.VarChar
					: System.Data.DbType.AnsiString;
				p.Size = 8000;
				p.Value = sBindToken;
				cmd.Parameters.Add(p);
				cmd.ExecuteNonQuery();
			}
		}

		public DbTransaction TransStart()
		{
			if (DbTrans != null)
				return DbTrans;

			this.DbTrans = this.DbConn.BeginTransaction();
			return this.DbTrans;
		}
		public void TransCommit()
		{
			if (DbTrans != null)
			{
				DbTrans.Commit();
				PostTransThrow(); //Invoke any waiting handlers.
			}
			DbTrans = null;
		}
		public void TransRollback()
		{
			if (DbTrans != null)
			{
				DbTrans.Rollback();
				OnPostTransCommit = null; //Just Clear any waiting handlers.
			}
			DbTrans = null;
		}
		public DbTransaction DbTrans
		{
			get { return m_objTrans; }
			set
			{
				m_objTrans = value;
				if (value == null)
					return;
				if (m_objConn.DatabaseType == Claims.Db.eDatabaseType.DBMS_IS_SQLSRVR)
					this.SQLBindToExistingTransContext(m_objConn, m_objConnLookup);//Join the Lookup connection into the same context to dodge dead-lock issues.
			}
		}

        public string PreInitOwner { get; set; }
        public PreInitHandler PreInit { get; set; }

        #region IDisposable Members
        /// <summary>
        /// Dispose method to destroy all open
        /// managed and unmanaged resources in the class
        /// </summary>
        public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Protected method following IDisposable pattern
		/// for destroying managed and unmanaged resources
		/// </summary>
		/// <param name="disposing">boolean indicating whether or not the Dispose method was explicitly
		/// called on the class/object</param>
		private void Dispose(bool disposing)
		{

            if (!isDisposed && disposing)
            {
                Trace.WriteLine("*************Disposing Context (and closing associated Db Connections)******************");
                //Cleanup managed objects
                if (m_objConn != null)
                {
                    m_objConn.Close();
                    m_objConn.Dispose();
                } // if

                if (m_objConnLookup != null)
                {
                    m_objConnLookup.Close();
				} // if

                if (m_LocalCache != null)
                {
                    m_LocalCache.Dispose();
                    m_LocalCache = null;
                } // if

                if (m_objScriptEngine != null)
                {
                    m_objScriptEngine.StopEngine();
                    m_objScriptEngine = null;
                } // if
            } // if
            isDisposed = true;
		} // method: Dispose


		/// <summary>
		/// Class destructor in the event that the Dispose method
		/// is not called on the class
		/// </summary>
		~Context()
		{
			Dispose(false);
		}//destructor

		#endregion

		
	}
}
