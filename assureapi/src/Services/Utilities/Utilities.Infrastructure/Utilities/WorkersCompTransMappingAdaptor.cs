namespace Utilities.Infrastructure
{
    using System;
    using System.IO;
    using System.Security;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// This class is used to call the application layer component for WorkersCompTransMapping class.
    /// </summary>
    public class WorkersCompTransMappingAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        public WorkersCompTransMappingAdaptor() { }
        #endregion

        #region Public Function

        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// Output structure is as follows-:
        ///	Input Xml format is
        ///	<WorkersCompTransMapping><WCJurisdictions></WCJurisdictions></WorkersCompTransMapping>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            WorkersCompTransMapping objMapping = null;
            try
            {
                objMapping = new WorkersCompTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objMapping.LanguageCode = base.userLogin.objUser.NlsCode;
                p_objXmlOut = objMapping.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkersCompTransMappingAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objMapping = null;
            }
        }
        /// <summary>
        /// Deletes the Mapping information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Input structure is as follows-:
        ///	See Xml file named WorkersCompTransMapping.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool DeleteMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            WorkersCompTransMapping objMapping = null;
            try
            {
                objMapping = new WorkersCompTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objMapping.DeleteMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkersCompTransMappingAdaptor.DeleteMapping.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objMapping = null;
            }
        }
        /// <summary>
        /// Saves the Mapping information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Input structure is as follows-:
        ///	See Xml file named WorkersCompTransMapping.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            WorkersCompTransMapping objMapping = null;
            try
            {
                objMapping = new WorkersCompTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objMapping.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkersCompTransMappingAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objMapping = null;
            }
        }
        #endregion
    }
}
