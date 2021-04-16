// <copyright file="BusinessAdaptorError.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Infrastructure.Common
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;

    /// <summary>
    /// BusinessAdaptorErrorType represents the types of errors that can be sent.
    /// </summary>
    public enum BusinessAdaptorErrorType : byte
    {
        SystemError = 1,
        Error = 2,
        Warning = 3,
        Message = 4,
        PopupMessage = 5,
        IgnoreErrorMessage = 6,
        RecordNotFound = 7
    }

    /// <summary>
    /// BusinessAdaptorError represents an error in the business adaptor.
    /// </summary>
    public class BusinessAdaptorError
    {
        public string ErrorCode = string.Empty, ErrorDescription = string.Empty;
        public BusinessAdaptorErrorType ErrorType;
        public Exception oException = null;

        /// <summary>
        /// Default class constructor
        /// </summary>
        public BusinessAdaptorError()
        {
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="ErrCode"></param>
        /// <param name="ErrDescription"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(string ErrCode, string ErrDescription,
            BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = ErrCode;
            ErrorDescription = ErrDescription;
            ErrorType = ErrType;
            oException = null;
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="e"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(Exception e, BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = "";
            ErrorDescription = "";
            ErrorType = ErrType;
            oException = e;
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="e"></param>
        /// <param name="AltErrDescription"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(Exception e, string AltErrDescription,
            BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = ""; 
            ErrorDescription = AltErrDescription;
            ErrorType = ErrType;
            oException = e;
        }
    }

    /// <summary>
    /// BusinessAdaptorErrors is a container class for adding errors that have occurred in
    /// the Business Adaptor functions. These are extracted by the common web service and
    /// formatted into the response XML message from the web service.
    /// </summary>
    public class BusinessAdaptorErrors : IEnumerable
    {
        protected ArrayList m_Errors = null;
        protected string m_LoginName = "unknown";
        protected string m_TargetDSN = "unknown";
        protected int m_iClientId = 0;
        public BusinessAdaptorErrors(int p_iClientId)
        {
            m_Errors = new System.Collections.ArrayList();
            m_iClientId = p_iClientId;
        }

        
        public string ActiveLoginName { get { return m_LoginName; } }
        public string ActiveDataSourceName { get { return m_TargetDSN; } }


        public BusinessAdaptorErrors(UserLogin objUser, int p_iClientId)
        {
            if (objUser != null)
            {
                m_LoginName = objUser.LoginName;
                m_TargetDSN = objUser.objRiskmasterDatabase.DataSourceName;
                m_iClientId = p_iClientId;
            }
            m_Errors = new System.Collections.ArrayList();
        }

        /// <summary>
        /// Count returns the number of errors in the collection.
        /// </summary>
        public int Count
        {
            get
            {
                return m_Errors.Count;
            }
        }

        /// <summary>
        /// Default indexer allows get and set by index into the list.
        /// </summary>

        public BusinessAdaptorError this[int index]
        {
            get { return (BusinessAdaptorError)m_Errors[index]; }
            set { m_Errors[index] = value; }
        }

        /// <summary>
        /// Allows a complete BusinessAdaptorError object to be added to the list.
        /// </summary>
        public int Add(BusinessAdaptorError value)
        {
            return m_Errors.Add(value);
        }

        /// <summary>
        /// Allows an error to be added by its base information (code, desc., type) rather
        /// than requiring a BusinessAdaptorError object to be created.
        /// </summary>
        public int Add(string ErrorCode, string ErrorDescription,
            BusinessAdaptorErrorType ErrorType)
        {
            return m_Errors.Add(new BusinessAdaptorError(ErrorCode, ErrorDescription,
                                    ErrorType));
        }

        /// <summary>
        /// Logs an error relating to a permission violation.
        /// </summary>
        /// <param name="accessType">The type of access that was requested in the permission check. Can be RMO_ACCESS (0), RMO_VIEW(1), etc.</param>
        /// <param name="module">The security module id that was requested in the permission check.</param>
        /// <returns>Index of error in error collection.</returns>
        public int AddPermissionError(int accessType, int module)
        {
            return Add(Globalization.GetString("PermissionFailure", m_iClientId),
                RMPermissions.FormatPermissionError(accessType, module, m_iClientId),
                BusinessAdaptorErrorType.SystemError);

        }

        /// <summary>
        /// Adds an exception-based message to the error collection.
        /// </summary>
        public int Add(Exception e, BusinessAdaptorErrorType ErrorType)
        {
            if (e is PermissionViolationException)
            {
                PermissionViolationException ep = (PermissionViolationException)e;
                return AddPermissionError(ep.accessType, ep.module);
            }
            else
                return m_Errors.Add(new BusinessAdaptorError(e, ErrorType));
        }

        /// <summary>
        /// Adds an exception-based message to the error collection. Allows an alternate
        /// message to be specified to use instead of the exception message.
        /// </summary>
        public int Add(Exception e, string AltErrorDescription,
            BusinessAdaptorErrorType ErrorType)
        {
            return m_Errors.Add(new BusinessAdaptorError(e, AltErrorDescription,
                ErrorType));
        }

        /// <summary>
        /// Removes all items from the error list.
        /// </summary>
        public void Clear()
        {
            m_Errors.Clear();
        }

        /// <summary>
        /// Removes error at given index.
        /// </summary>
        public void RemoveAt(int index)
        {
            m_Errors.RemoveAt(index);
        }

        /// <summary>
        /// Returns the enumerator for the error list. Supports for-each iteration.
        /// </summary>
        public System.Collections.IEnumerator GetEnumerator()
        { return m_Errors.GetEnumerator(); }

        /// <summary>
        /// This function checks if the errors collection has only 'WarningScriptErrors'. If all the
        /// errors in the collection are Warning errors for script, it should not be treated as an error
        /// but should execute the complete flow as normal.
        /// </summary>
        /// <returns></returns>
        public bool OnlyWarningErrors()
        {
            foreach (BusinessAdaptorError objError in m_Errors)
                if (objError.ErrorCode != "WarningScriptError")
                    return false;
            return true;
        }

    }
}
