namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using Claims.Security;

    /// <summary>
    /// This class is used to call the application layer component for WorkLossRestriction class  
    /// </summary>
    public class WorkLossRestrictionAdaptor : BusinessAdaptorBase, IWorkLossRestriction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkLossRestrictionAdaptor"/> class.
        /// </summary>
        public WorkLossRestrictionAdaptor()
        {
        }

        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// Input structure is as follows-:
        /// <WorkLossRestriction><RowId></RowId></WorkLossRestriction>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            WorkLossRestriction objOption;
            try
            {
                objOption = new WorkLossRestriction(connectionString, base.ClientId, configKeys, connectionStringKeys);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkLossRestrictionAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Deletes the WorkLossRestriction information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// Output structure is as follows-:
        /// See Xml file named WorkLossRestriction.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WorkLossRestriction objOption;
            try
            {
                objOption = new WorkLossRestriction(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                objOption.Delete(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkLossRestrictionAdaptor.Delete.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Saves the WorkLossRestriction
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// 	Input structure is as follows-:
        ///	See Xml file named WorkLossRestriction.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            WorkLossRestriction objOption;
            try
            {
                objOption = new WorkLossRestriction(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                objOption.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("WorkLossRestrictionAdaptor.Save.Error", clientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}

