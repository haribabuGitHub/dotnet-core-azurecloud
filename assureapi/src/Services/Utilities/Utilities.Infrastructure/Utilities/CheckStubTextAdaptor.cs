namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;


    /// <summary>	
    ///	This class is used to call the application layer component for CheckStubText class  
    /// </summary>
    public class CheckStubTextAdaptor : BusinessAdaptorBase, ICheckStubTextAdaptor
    {
        public CheckStubTextAdaptor()
        {
        }
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Input structure is as follows-:
        ///	<CheckStubText><RowId></RowId></CheckStubText>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            CheckStubText objOption;
            try
            {
                objOption = new CheckStubText(connectionString, base.ClientId, base.userLogin, configKeys, connectionStringKeys);
                p_objXmlOut = objOption.Get(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("CheckStubTextAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// Deletes the CheckStubText information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named CheckStubText.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            CheckStubText objOption;
            try
            {
                objOption = new CheckStubText(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                p_objXmlOut = objOption.Delete(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("CheckStubTextAdaptor.Delete.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Saves the CheckStubText
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Input structure is as follows-:
        ///	See Xml file named CheckStubText.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            CheckStubText objOption;
            try
            {
                objOption = new CheckStubText(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                p_objXmlOut = objOption.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("CheckStubTextAdaptor.Save.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}