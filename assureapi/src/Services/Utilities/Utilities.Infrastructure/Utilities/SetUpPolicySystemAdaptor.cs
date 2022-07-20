namespace Claims.BusinessAdaptor
{
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.PolicySystemSetup;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>	
    ///	This class is used to call the application layer component for AssignLayouts class
    /// </summary>
    public class SetUpPolicySystemAdaptor : BusinessAdaptorBase , ISetUpPolicySystemAdaptor
    {

        /// <param name="p_objErrOut">Collection of Errors/Messages</param>  	
        /// <returns>True/False for success or failure of the function</returns>   
        public PolicySystemList GetPolicySystemList(int policySystemId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int pageSize, int pageNumber)
        {
            PolicySystemList policySystemList = new PolicySystemList();
            try
            {                
                SetUpPolicySystem objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                policySystemList = objSetUpPolicySystem.LoadData(policySystemId,pageSize, pageNumber);              
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);                
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.GetPolicySystemList.Error", base.ClientId), BusinessAdaptorErrorType.Error);
              
            }           

            return policySystemList;
        }

        /// <param name="p_objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool RefreshPolicySystems(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            try
            {
                SetUpPolicySystem objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                objSetUpPolicySystem.RefreshPolicySystems();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.RefreshPolicySystems.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
          
        }

        /// <param name="policySysId">policySysId</param>	
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool Delete(int policySysId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {         
            try
            {
                SetUpPolicySystem objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                objSetUpPolicySystem.Delete(policySysId);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc</param>		
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool Save(ref int policySystemId, XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {

            policySystemId = 0;
            XmlElement objElement;
            try
            {
                SetUpPolicySystem objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                objElement = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicySys");
                if (objElement == null)
                {
                    p_objErrOut.Add("SetUpPolicySystemAdaptor.Get.Error", Globalization.GetString("SetUpPolicySystemAdaptor.InputXMLMissing", base.ClientId), BusinessAdaptorErrorType.Warning);
                    return false;
                }

                objSetUpPolicySystem.Save(p_objInputXMLDoc, ref policySystemId);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }          

        }

        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc</param>	
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool ScheduleTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string taskName = string.Empty;
            string interval = string.Empty;
            XElement objTempElement;
            string policySystemId = string.Empty;
            TaskManager objTaskManagement = new TaskManager(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
            string sDSN = objUserLogin.objRiskmasterDatabase.DataSourceName;

            try
            {
                XElement objXElement = XElement.Load(new XmlNodeReader(p_objInputXMLDoc));

                objTempElement = objXElement.XPathSelectElement("//PolicySystems");
                if (objTempElement != null)
                    policySystemId = objXElement.XPathSelectElement("//PolicySystems").Value;

                objTempElement = objXElement.XPathSelectElement("//TaskName");
                if (objTempElement != null)
                    taskName = objXElement.XPathSelectElement("//TaskName").Value;

                objTempElement = objXElement.XPathSelectElement("//Interval");
                if (objTempElement != null)
                    interval = objXElement.XPathSelectElement("//Interval").Value;

                if (!objTaskManagement.CheckForDuplicateSchedule(taskName, policySystemId, "1", interval, sDSN))
                    return false;

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                XmlWriterSettings xws = new XmlWriterSettings
                {
                    OmitXmlDeclaration = true,
                    Indent = true
                };
                using (XmlWriter xw = XmlWriter.Create(sb, xws))
                    objXElement.WriteTo(xw);
                Console.WriteLine(sb.ToString());

                p_objInputXMLDoc.LoadXml(sb.ToString());
                objTaskManagement.SavePeriodicalSettings(p_objInputXMLDoc);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc</param>	
        /// <param name="connectionString">Connection String</param>	
        /// <param name="objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="clientId">Client ID</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool DeleteTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            const string TaskName = "Policy System Update";           
            const string Interval = "1";
            
            XElement objTempElement;
            string PolicySystemID = string.Empty;
            TaskManager objTaskManagement = new TaskManager(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
            string sDSN = objUserLogin.objRiskmasterDatabase.DataSourceName;

            try
            {
                XElement objXElement = XElement.Load(new XmlNodeReader(p_objInputXMLDoc));
                objTempElement = objXElement.XPathSelectElement("./PolicySystems");
                if (objTempElement != null)
                    PolicySystemID = objXElement.XPathSelectElement("./PolicySystems").Value;

                if (!objTaskManagement.CheckForDuplicateSchedule(TaskName, PolicySystemID, "1", Interval, sDSN))
                {
                    objTaskManagement.DeleteSchedule(TaskName, PolicySystemID, "1", Interval, sDSN);
                    return true;
                }
                else
                    return false;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Delete.Error", ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

        }

        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc</param>	        
        /// <param name="objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="clientId">Client ID</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool UpdatePassword(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            XmlElement objElement;         

            try
            {
                SetUpPolicySystem objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                objElement = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//PolicySys");
                if (objElement == null)
                {
                    p_objErrOut.Add("SetUpPolicySystemAdaptor.Get.Error", Globalization.GetString("SetUpPolicySystemAdaptor.InputXMLMissing", this.ClientId), BusinessAdaptorErrorType.Warning);
                    return false;
                }
               
                objSetUpPolicySystem.UpdatePassword(p_objInputXMLDoc);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }          
        }
       
        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc</param>	        
        /// <param name="objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="clientId">Client ID</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool ValidatePolicyDSN(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            SetUpPolicySystem objSetUpPolicySystem;
            int p_iPolicySystemId = 0;
            string[] sDSNDetails = new string[7];
            XmlElement objElement;
            bool bIsValid = false;
            try
            {
                objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputdrivername");
                if (objElement != null)
                {
                    sDSNDetails[0] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputservername");
                if (objElement != null)
                {
                    sDSNDetails[1] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputdatabasename");
                if (objElement != null)
                {
                    sDSNDetails[2] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputlibrarylist");
                if (objElement != null)
                {
                    sDSNDetails[3] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputloginuser");
                if (objElement != null)
                {
                    sDSNDetails[4] = objElement.InnerText;
                }

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//inputpassword");
                if (objElement != null)
                {
                    sDSNDetails[5] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//dsntype");
                if (objElement != null)
                {
                    sDSNDetails[6] = objElement.InnerText;
                }
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//control[@name='hdnPolicySystemId']");
                if (objElement != null)
                {
                    p_iPolicySystemId = Conversion.ConvertStrToInteger(objElement.Attributes["value"].Value);
                }
                bIsValid = objSetUpPolicySystem.IsValidPolicyDSN(sDSNDetails, p_iPolicySystemId, out string sConnectionString);
                ((XmlElement)p_objXmlIn.SelectSingleNode("//connkey")).InnerText = sConnectionString;
                if (objElement != null)
                {
                    objElement.InnerText = sConnectionString;
                }
                ((XmlElement)p_objXmlIn.SelectSingleNode("//dsnmessage")).Attributes["message"].Value = "Database Connection Wizard has successfully connected to the specified database.The Database appears to be a valid Policy system database.";
                ((XmlElement)p_objXmlIn.SelectSingleNode("//dsnmessage")).Attributes["mode"].Value = "connectionmessage";

            }
            catch (Exception p_objException)
            {
                ((XmlElement)p_objXmlIn.SelectSingleNode("//dsnmessage")).Attributes["message"].Value = p_objException.Message;
                p_objXmlOut = p_objXmlIn;
            }
            finally
            {               
                ((XmlElement)p_objXmlIn.SelectSingleNode("//dsnmessage")).Attributes["iserror"].Value = bIsValid ? "No" : "Yes";
                p_objXmlOut = p_objXmlIn;
            }
            return bIsValid;
        }

        public bool GetDsnDetailById(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            XmlElement objElement;
            SetUpPolicySystem objSetUpPolicySystem;
            try
            {
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySys");
                if (objElement == null)
                {
                    p_objErrOut.Add("SetUpPolicySystemAdaptor.GetById.Error", Globalization.GetString("SetUpPolicySystemAdaptor.InputXMLMissing", this.ClientId), BusinessAdaptorErrorType.Warning);
                    return false;
                }

               objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objSetUpPolicySystem.GetById(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.GetById.Error", this.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }         
        }

        public bool GetVersionInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            XmlElement objElement;
            SetUpPolicySystem objSetUpPolicySystem;

            try
            {
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySys/Versions");
                if (objElement == null)
                {
                    p_objErrOut.Add("SetUpPolicySystemAdaptor.GetVersionInfo.Error", Globalization.GetString("SetUpPolicySystemAdaptor.InputXMLMissing", this.ClientId), BusinessAdaptorErrorType.Warning);
                    return false;
                }

                objSetUpPolicySystem = new SetUpPolicySystem(objUserLogin, objUserLogin.ClientId, configJson, ConnectionStringKeys);
                p_objXmlOut = objSetUpPolicySystem.GetVersionDetails(objElement).OwnerDocument;
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.GetById.Error", this.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }           
        }
                
    }
}
