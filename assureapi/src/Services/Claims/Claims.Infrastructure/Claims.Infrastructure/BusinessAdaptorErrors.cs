using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Security;
using System;
using System.Collections;

namespace Claims.Infrastructure
{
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

        public string ActiveLoginName { get { return m_LoginName; } }
        public string ActiveDataSourceName { get { return m_TargetDSN; } }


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
        /// Adds an exception-based message to the error collection.
        /// </summary>
        public int Add(Exception e, BusinessAdaptorErrorType ErrorType)
        {
#pragma warning disable S3247 // Duplicate casts should not be made
            if (e is PermissionViolationException)
            {
                PermissionViolationException ep = (PermissionViolationException)e;
                return AddPermissionError(ep.accessType, ep.module);
            }
            else
                return m_Errors.Add(new BusinessAdaptorError(e, ErrorType));
#pragma warning restore S3247 // Duplicate casts should not be made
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