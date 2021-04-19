namespace Utilities.Infrastructure
{
    using System;
    using System.Collections;
    using System.Data;
    using System.IO;
    using System.Xml;
    using System.Xml.XPath;
    using System.Xml.Xsl;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Utilities.Infrastructure.Security;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Settings;

    
    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the Acrosoft Pre-Fill Folder Strucure
    /// </summary>
    public class RMXPortalCustomizationAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public RMXPortalCustomizationAdaptor() { }

        #endregion

        #region Public Function
        
        /// <summary>
        ///		rsolanki2: This function gets the user list & group list
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml</param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool GetUserList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {            
            DataSet objGroupsAndUsers;

            RMXPortalCustomization objRMXPortalCustomization = null;            
            try
            {
               
                objRMXPortalCustomization = new RMXPortalCustomization(connectionString, userLogin.objRiskmasterDatabase.DataSourceId.ToString(), securityConnectionString, userLogin.UserId,base.ClientId);
                objGroupsAndUsers = objRMXPortalCustomization.GetUserList();
                MemoryStream objXmlStreamForGroupsAndUsers = new MemoryStream();
                objGroupsAndUsers.WriteXml(objXmlStreamForGroupsAndUsers);
                objXmlStreamForGroupsAndUsers.Seek(0, SeekOrigin.Begin);
                p_objXmlOut.Load(objXmlStreamForGroupsAndUsers);

                XslCompiledTransform xslt = new XslCompiledTransform();
                RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"frameset\RmxPortalGroupAndUsersTransform.xsl");
                xslt.Load(sPath);           
                XmlDocument docToReturn = new XmlDocument();
                MemoryStream objXmlStream = new MemoryStream();
                XmlWriter objXmlWriter = new XmlTextWriter(objXmlStream, System.Text.Encoding.UTF8);
                xslt.Transform(p_objXmlOut, null, objXmlStream);
                objXmlStream.Seek(0, SeekOrigin.Begin);
                docToReturn.Load(objXmlStream);

                p_objXmlOut = docToReturn;

                objGroupsAndUsers.Dispose();
                objXmlStreamForGroupsAndUsers.Dispose();
                objXmlStream.Dispose(); 
                
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMXPortalCustomizationAdaptor.GetUserList.Error",base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }            
            return true;
            
        }
      
        private void logDebug(string sAdaptorMethod, string p_sXmlSring)
        {
            XmlDocument xmlRequest = new XmlDocument();
            xmlRequest.Load(new StringReader("<debug></debug>"));
            XmlElement elem = xmlRequest.CreateElement("text");
            elem.InnerText = p_sXmlSring;
            xmlRequest.DocumentElement.AppendChild(elem);
         
            string sCall = sAdaptorMethod;            
            sCall += " (Debug logging)";

            LogItem oLogItem = new LogItem();
            oLogItem.EventId = 0;  
            oLogItem.Category = "CommonWebServiceLog";
            oLogItem.RMParamList.Add("Adaptor Call/Result", sCall);
            oLogItem.Message = sAdaptorMethod + " call debugging.";
            if (xmlRequest != null)
                try
                {
                    oLogItem.RMParamList.Add("XML Input Envelope", xmlRequest.OuterXml);
                }
                catch (Exception)
                {

                    oLogItem.RMParamList.Add("XML Input Envelope", "xmlRequest contents could not be logged - likely too large for available memory.");
                }
            Log.Write(oLogItem, base.ClientId);
        }

        #endregion


    }
}
