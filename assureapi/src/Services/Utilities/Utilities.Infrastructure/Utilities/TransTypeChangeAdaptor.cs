namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.Security;
    using Claims.ExceptionTypes;

    /// <summary>
    /// This class is used to call the application layer component for RM Utilities which implements the functionality of Trans Type Change form.
    /// </summary>
    public class TransactionTypeChangeAdaptor : BusinessAdaptorBase, ITransactionTypeChangeAdaptor
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public TransactionTypeChangeAdaptor() { }

        #endregion

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TransTypeChange.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.TransTypeChange.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin)
        {
            TransTypeChange objTrans;
            try
            {
                objTrans = new TransTypeChange(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings)
                {
                    LanguageCode = objUserLogin.objUser.NlsCode
                };
                p_objXmlOut = objTrans.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TransTypeChangeAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TransTypeChange.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.TransTypeChange.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin)
        {
            TransTypeChange objTrans;
            try
            {
                objTrans = new TransTypeChange(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
                p_objXmlOut = objTrans.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TransTypeChangeAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
    }
}
