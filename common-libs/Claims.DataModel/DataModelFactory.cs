using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace Claims.DataModel
{
    /// <summary>
    /// Factory class centrally controls creation of DataModel objects.
    /// Takes responsibility for ensuring that all common initialization information
    /// has been accepted and populates the Context property of each
    /// object during creation.
    /// </summary>
    public sealed class DataModelFactory : IDisposable
    {
        private const string CodeAccessPublicKey = "0x00240000048000009400000006020000002400005253413100040000010001007D4803001C5CD7C2B19D9EE894D4BB28ED97F0AC4D3D5C101DA3EF7E12747BF213C1A0DA0F8EA293FA9643671D2B73746D5378F57C5F93E1BE68C1880FB6F1825D6EC9BDA12FB0C45960CD08AE493F0C7E6EB394F57461AD6496FA039C916293A395DC820D1F24B603EBBD69917EEE6A51FA2526E0FF376752DCE16083F587B6";
        private Context m_context = null;

        static internal void Dbg(string s, DMTrace traceDetailLevel)
        {
            if (IsDbgLevel((int)traceDetailLevel))
            {
                System.Diagnostics.Trace.WriteLine(s);
            }
        }

        static internal bool IsDbgLevel(int traceDetailLevel)
        {
            return ((traceDetailLevel) != 0);
        }

        #region Public properties
        /// <summary>
        /// Gets the context object associated with the DataModelFactory
        /// </summary>
        public Context Context
        {
#pragma warning disable SYSLIB0003 // Type or member is obsolete
            [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = CodeAccessPublicKey)]
#pragma warning restore SYSLIB0003 // Type or member is obsolete
            get { return m_context; }
        }
        #endregion



        #region Class constructors
        //mbahl3
        /// <summary>
        /// Constructor for scripting class
        /// </summary>
        public DataModelFactory(string dataSourceName, string username, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
        {
            if (CommonFunctions.CheckCallingStack("Claims.Scripting"))
            {
                int p_iClientId = 0;
                if (!Initialize(dataSourceName, username, p_iClientId, isDataCollection, dataCollectionName, isRequestFromApprover))
                    throw new InitializationException(Globalization.GetString("DataModelFactory.Ctor.InitializationFailed", p_iClientId));//dvatsa-cloud
            }
            else
                throw new RMAppException("DataModelFactory" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }

        /// <summary>
        /// Creates an instance of the DataModelFactory object
        /// </summary>
        /// <param name="dataSourceName">string containing the name of the selected User Data Source</param>
        /// <param name="username">string containing the user name</param>
        /// <param name="password">string containing the user password</param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        /// <example>DataModelFactory dmf = new DataModelFactory("Training", "rmxuser", "rmxuserpwd",10);</example>
        public DataModelFactory(string dataSourceName, string username, int p_iClientId)
        {

            if (!Initialize(dataSourceName, username, p_iClientId))
                throw (new InitializationException(Globalization.GetString("DataModelFactory.Ctor.InitializationFailed", p_iClientId)));//dvatsa-cloud
        }//constructor


        //mbahl3
        /// <summary>
        /// Constructor for scripting class
        /// </summary>
        public DataModelFactory(UserLogin objUserLogin)
        {
            if (CommonFunctions.CheckCallingStack("Claims.Scripting"))
            {
                int p_iClientId = 0;
                if (!Initialize(objUserLogin, p_iClientId))
                    throw (new InitializationException(Globalization.GetString("DataModelFactory.Ctor.InitializationFailed", p_iClientId)));//dvatsa-cloud
            }
            else
                throw new RMAppException("DataModelFactory" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only

        }
        //mbahl3 constructor for custom scripts
        public DataModelFactory(UserLogin objUserLogin, int p_iClientId)
        {
            if (!Initialize(objUserLogin, p_iClientId, false, "", false))
                throw (new InitializationException(Globalization.GetString("DataModelFactory.Ctor.InitializationFailed", p_iClientId)));//dvatsa-cloud
        }
        //RMA-79924


        /// <summary>
        /// Summary of DataModelFactory.DataModelFactory.  This ctor 
        /// takes a pre-populated UserLogin object.  This accomplishes two things:
        /// 1.) Avoids moving pwds around the system in plain-text.
        /// 2.) Performance improvement becuase duplication of Security Database 
        /// authentication can be eliminated.</summary>
        /// <param name="objUserLogin">Existing UserLogin object representing a logged in user.</param  
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        /// <example>
        /// UserLogin objUserLogin = new UserLogin(username, databaseName);
        /// DataModelFactory dmf = new DataModelFactory(objuserLogin,10);
        /// </example>
        public DataModelFactory(UserLogin objUserLogin, int p_iClientId, bool isDataCollection, string dataCollectionName, bool isRequestFromApprover)
        {
            if (!Initialize(objUserLogin, p_iClientId, isDataCollection, dataCollectionName, isRequestFromApprover))
                throw (new InitializationException(Globalization.GetString("DataModelFactory.Ctor.InitializationFailed", p_iClientId)));//dvatsa-cloud
        }

        /// <summary>
        /// Internal default constructor
        /// </summary>
        /// <param name="strDbConnString">string containing the database connection string</param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        internal DataModelFactory(Tuple<IConfiguration, ConnectionStrings, string, int, IWebHostEnvironment> tupleParameter, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
        {
            //Initialize instance values
            m_context = new Context(tupleParameter, this, isDataCollection, dataCollectionName, isRequestFromApprover);
        } // method: DataModelFactory 

        #endregion

        //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for CreateDataModelFactory
        /// </summary>     
        public static DataModelFactory CreateDataModelFactory(IConfiguration configuration, ConnectionStrings connectionStrings, string strDbConnString, IWebHostEnvironment webHostEnvironment)
        {
            if (CommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                Tuple<IConfiguration, ConnectionStrings, string, int, IWebHostEnvironment> tupleParamter = Tuple.Create(configuration, connectionStrings, strDbConnString, 0, webHostEnvironment);
                return CreateDataModelFactory(tupleParamter, false, "", false);
            }
            else
                throw new RMAppException("CreateDataModelFactory" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486
        /// <summary>
        /// Uses Abstract Factory pattern/Factory Method pattern
        /// to return an instance of the DataModelFactory class
        /// by instantiating through default internal constructor
        /// rather than overloaded constructor
        /// </summary>
        /// <param name="tupleParameter">Tuple Parameter.</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        /// <returns>instance of the DataModelFactory class</returns>
        /// <remarks>Used by tools and utilities which do not need
        /// to perform authentication prior to instantiating DataModelFactory</remarks>
        public static DataModelFactory CreateDataModelFactory(Tuple<IConfiguration, ConnectionStrings, string, int, IWebHostEnvironment> tupleParameter, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
        {
            //Initialize DataModelFactory with just a database connection string
            DataModelFactory dmf = new DataModelFactory(tupleParameter, isDataCollection, dataCollectionName, isRequestFromApprover);

            return dmf;
        } // method: CreateDataModelFatory



        /// <summary>
        /// Initialize.</summary>
        /// <param name="databaseName"></param>
        /// <param name="username"></param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        /// <returns>Not specified.</returns>
        /// <remarks>none</remarks>
        private bool Initialize(string databaseName, string username, int p_iClientid, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
        {
            if (!IsInitialized)
            {
                UserLogin objUserLogin = new UserLogin(username, databaseName, p_iClientid, Context.Configuration, Context.ConnectionStrings);
                m_context = new Context(objUserLogin, this, p_iClientid, objUserLogin.HostEnvironment, isDataCollection, dataCollectionName, isRequestFromApprover);
                return true;
            }
            return false;
        }//method: Initialize

        #region Custom instantiation logic (takes: userLogin object)
        /// <summary>
        /// Initialize.</summary>
        /// <param name="objUserLogin">Existing UserLogin object representing a logged in user.</param>
        /// <param name="p_iClientId">ClientId for Cloud Environment and 0 for Non Cloud environment</param>
        /// <param name="isDataCollection">boolean value for data collection</param>
        /// <param name="dataCollectionName">string containing the data collection name</param>
        /// <param name="isRequestFromApprover">boolean value for request from approver</param>
        /// <returns>boolean for success\failure</returns>
        /// <remarks>used by the Ctor with matching signature to avoid duplicating the Authentication logic.</remarks>
        private bool Initialize(UserLogin objUserLogin, int p_iClientId, bool isDataCollection = false, string dataCollectionName = "", bool isRequestFromApprover = false)
        {
            if (!IsInitialized && objUserLogin != null)
            {
                m_context = new Context(objUserLogin, this, p_iClientId, objUserLogin.HostEnvironment, isDataCollection, dataCollectionName, isRequestFromApprover);
                return true;
            }
            return false;
        }

        #endregion
        /// <summary>
        /// UnInitialize.</summary>
        /// <returns>Not specified.</returns>
        /// <remarks>none</remarks>
        /// <example>No example available.</example>
        public bool UnInitialize()
        {
            if (IsInitialized)
            {
                m_context.Dispose();
                m_context = null;
            }
            return true;
        }




        /// <summary>
        /// GetDataModelObject.</summary>
        /// <returns>Requested DataModelObject.</returns>
        /// <remarks>DataModelObject is the base class for all data classes in the object Model.</remarks>
        /// <example>No example available.</example>
        public DataRoot GetDataModelObject(string objectType, bool isLocked)
        {
            return this.GetDataModelObject(objectType, isLocked, null);
        }



        //BSB 10.10.2006 Allow for a PreInitHandler to fill in some object properties just before the Init Script
        // (if any) is fired.
        public DataRoot GetDataModelObject(string objectType, bool isLocked, PreInitHandler preInit)
        {
            try
            {
                if (preInit != null)
                {
                    m_context.PreInitOwner = objectType;
                    m_context.PreInit += preInit;
                }
                object[] constructorParams = { isLocked, m_context };
#pragma warning disable S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
                BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic;
#pragma warning restore S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
                Type t = Type.GetType("Claims.DataModel." + objectType, true);
                return (DataRoot)System.Activator.CreateInstance(t, bindingFlags, null, constructorParams, null, null);
            }
            catch (Exception e)
            { throw new RMAppException(Globalization.GetString("DataModelFactory.GetDataModel.Exception", this.Context.ClientId), e); }

        }
        public object GetModelObject(Assembly assemblyName, string sNamespace, string objectType)
        {
            try
            {
                Type t = assemblyName.GetType(sNamespace + "." + objectType, true, true);
                return Activator.CreateInstance(t);
            }
            catch (Exception e)
            { throw new RMAppException(Globalization.GetString("DataModelFactory.GetDataModel.Exception", this.Context.ClientId), e); }
        }

#pragma warning disable CA1822 // Mark members as static
        public IList GetModelObject(Assembly assemblyName, string st)
#pragma warning restore CA1822 // Mark members as static
        {
            Type t = assemblyName.GetType(st, true, true);
            var listType = typeof(List<>);
            var constructedListType = listType.MakeGenericType(t);
            var instance = Activator.CreateInstance(constructedListType);
            return (IList)instance;
        }

        /// <summary>
        /// IsInitialized.</summary>
        /// <returns>Not specified.</returns>
        /// <value>Value of DataModelFactory.IsInitialized.</value>
        /// <remarks>none</remarks>
        /// <example>No example available.</example>
        public bool IsInitialized { get { return m_context != null; } }
        #region IDisposable Members
        public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }
        public void Dispose(bool disposing)
        {
            if (!disposing)
            {
                UnInitialize();
            }
        }

        ~DataModelFactory()
        {
            Dispose(false);
        }
        #endregion
    }//class: DataModelFactory
}
