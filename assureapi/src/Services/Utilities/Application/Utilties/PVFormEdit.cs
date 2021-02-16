using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.IO; 
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Claims.Models;

namespace Claims.Application.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class is responsible for Creating, saving the View Definations
    /// </summary>
    public class PVFormEdit
	{
        private string m_netViewFormsConnString = "";
        private string s_DataSourceId = "329";

        

        private static string PV_FORMLISTFILE = "formlist.xml";
        private static string PV_FORMLISTFILEPATH = string.Empty;
        private static string PV_FORMS_EXC_FILE = "FormsException.xml";
        private static string PV_XMLFILEPATH = string.Empty;


        private string p_PageId="0";
        private string p_LangCode="1033";
        private int m_iClientId = 0; 
        Dictionary<string, string> strDictResourceValues = null; 
        Dictionary<string, List<string>> controlGroups = new Dictionary<string, List<string>>();

        XslCompiledTransform uxXsltTransform = default(XslCompiledTransform);

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        private XslCompiledTransform UXXsltTransform
        {
            get
            {
                if (object.ReferenceEquals(uxXsltTransform, null))
                {
                    uxXsltTransform = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\xmlTransform.xslt");
                    uxXsltTransform.Load(sPath, sets, resolver);
                    //uxXsltTransform.Load(typeof(xmlTransform));
                }

                return uxXsltTransform;
            }
        }       
        private List<string> RequiredOnlyInPowerViewControls { get; set; }
		#region Private variables
		private string m_sConnString = "";
		private string m_sUserId="";
		private string m_sPassword="";
		private string m_sDSNName="";
		private string m_sDSNId="";
		private string m_sSecurityDSN="";
        private static Dictionary<string, List<XElement>> m_dictDefaultViewXmls = null;
        private static List<string> formExcList = null;
        internal List<string> FormExcList
        {
            get
            {
                if (formExcList == null)
                {
                    XmlDocument objXMLDocFormList = new XmlDocument();

                    string sFileName = PV_XMLFILEPATH + @"\" + PV_FORMS_EXC_FILE;
                    if (System.IO.File.Exists(sFileName))
                    {
                        objXMLDocFormList.Load(sFileName);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("PVFormEdit.FormExceptionListNotFound"));
                    }

                    formExcList = new List<string>();
                    foreach (XmlNode oNode in objXMLDocFormList.SelectNodes("//ExceptionTabbing/formname"))
                    {
                        formExcList.Add(oNode.InnerText);
                    }
                    return formExcList;
                }
                else
                {
                    return formExcList;
                }
            }
        }
        
		#endregion

		#region Constructor
		/// <summary>
		/// Constructor, initializes the variables to the default value
		/// </summary>
		/// <param name="p_sUserId">User Id</param>
		/// <param name="p_sPassword">Password</param>
		/// <param name="p_sDSNName">DSN Name</param>
		/// <param name="p_sDSNId">DSN Id</param>
		/// <param name="p_sConnString">Conn String</param>
		public PVFormEdit(string p_sUserId, string p_sPassword,string p_sDSNName,string p_sDSNId, string p_sConnString , int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sDSNName = p_sDSNName;
			m_sUserId = p_sUserId;
			m_sPassword = p_sPassword;
			m_sConnString = p_sConnString;
			m_sDSNId = p_sDSNId;
            s_DataSourceId = p_sDSNId;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_sSecurityDSN = ConnectionStringKeys.RMXSecurity; 
           
            m_netViewFormsConnString = ConnectionStringKeys.ViewDataSource;
            RMConfigurator objRMConfig = new RMConfigurator(configJson);
            PV_FORMLISTFILEPATH = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, "PV");
            PV_XMLFILEPATH = UTILITY.GetAppFilesDirectory("PV", configJson);
        }
		

		#endregion

		#region "private functions"
		/// <summary>
		/// Sets the attribute for showing buttons on top of UI
		/// </summary>
		/// <param name="p_objDoc">XML Document containg page Info</param>
		/// <returns>boolean for success/failure</returns>
		private bool ShowButtonsOnTop(XmlDocument p_objDoc)
		{
			XmlElement  objElemForm=null;
			try
			{
				objElemForm=(XmlElement)p_objDoc.GetElementsByTagName("form").Item(0);
				if (objElemForm.GetAttribute("topbuttons").Equals("1"))
				{
					return true;
				}
				else
				{
					return false;
				}
			}
			finally
			{
				objElemForm = null;
			}
		}

		/// <summary>
        /// It removes nodes from XML such as control nodes, button nodes & group nodes. 
        /// Change by Naresh : It now removes the hidden control/Javascript from the XML and copies them from the base xml to this view xml.
		/// </summary>
		/// <param name="p_objTargetDoc">The View Xml</param>
		/// <param name="p_objSourceDoc">The Base Xml</param>
		/// <returns></returns>
		private bool RemoveAllControls(XmlDocument p_objTargetDoc, XmlDocument p_objSourceDoc)
		{
			XmlNodeList objXmlNodeList = null;
			
			int iNodeCount = 0;

			try
			{
                if (p_objTargetDoc == null)
					return false;

              

                objXmlNodeList = p_objTargetDoc.GetElementsByTagName("button");
				if(objXmlNodeList != null)
				{
					iNodeCount = objXmlNodeList.Count;
					while(iNodeCount > 0)
					{
						objXmlNodeList.Item(0).ParentNode.RemoveChild(objXmlNodeList.Item(0));
						iNodeCount--;
					}
				}
               
                objXmlNodeList = p_objTargetDoc.GetElementsByTagName("buttonscript");
                if (objXmlNodeList != null)
                {
                    iNodeCount = objXmlNodeList.Count;
                    while (iNodeCount > 0)
                    {
                        objXmlNodeList.Item(0).ParentNode.RemoveChild(objXmlNodeList.Item(0));
                        iNodeCount--;
                    }
                }
             

                try
                {
                    objXmlNodeList = p_objTargetDoc.GetElementsByTagName("displaycolumn");
                    if (objXmlNodeList != null)
                    {
                        iNodeCount = objXmlNodeList.Count;
                        while (iNodeCount > 0)
                        {
                            objXmlNodeList.Item(0).ParentNode.RemoveChild(objXmlNodeList.Item(0));
                            iNodeCount--;
                        }
                    }
                }
                catch(Exception)
                {
                }

                objXmlNodeList = p_objTargetDoc.GetElementsByTagName("group");
                if (objXmlNodeList != null)
                {
                    iNodeCount = objXmlNodeList.Count;
                    while (iNodeCount > 0)
                    {
                        objXmlNodeList.Item(0).ParentNode.RemoveChild(objXmlNodeList.Item(0));
                        iNodeCount--;
                    }
                }

				return true;
			}
			finally
			{
				objXmlNodeList = null;
			}
		}

		/// <summary>
		/// Gets the title attribute for the xmlelement passed
		/// </summary>
		/// <param name="p_objElement">XML Element</param>
		/// <returns>Title value</returns>
		private string GetFieldTitle(XmlElement p_objElement)
		{
			string sReturnValue="";
			if (p_objElement.GetAttribute("title")!=null)
			{
				if (p_objElement.GetAttribute("title").Trim()!="")
				{
					sReturnValue=p_objElement.GetAttribute("title");
				}
			}
			if (p_objElement.GetAttribute("required")!=null)
			{
				if (p_objElement.GetAttribute("required").Trim()=="yes")
				{
					sReturnValue="- "+sReturnValue;
				}
			}
			if (p_objElement.GetAttribute("title")=="")
			{
				
				if (p_objElement.GetAttribute("pvtitle")!=null)
					if (p_objElement.GetAttribute("pvtitle").Trim() != "")
						sReturnValue = p_objElement.GetAttribute("pvtitle");
					else
						sReturnValue="-";
				
			}
			return sReturnValue;
		}

		/// <summary>
		/// Copy XML Element to XMLDocument 
		/// </summary>
		/// <param name="p_objXMlEle">XML Element which is to be copied</param>
		/// <param name="p_objXMlDocTo">XML Doc into which the XML Element need to be copied</param>
		/// <returns>Copied XML Element</returns>
		private XmlElement CopyXMLElement(XmlElement p_objXMlEle, XmlDocument p_objXMlDocTo)
		{
			XmlElement objXMLEle = null;
			
			if(p_objXMlEle == null || p_objXMlDocTo == null)
				return null;

			objXMLEle = p_objXMlDocTo.CreateElement(p_objXMlEle.Name);
			for(int i = 0; i < p_objXMlEle.Attributes.Count; i++)
				objXMLEle.SetAttribute(p_objXMlEle.Attributes[i].Name,p_objXMlEle.Attributes[i].Value);   
 
			
			if((p_objXMlEle.ChildNodes.Count>0)&& (p_objXMlEle.InnerXml.IndexOf("control")<0))
				
				objXMLEle.InnerXml = p_objXMlEle.InnerXml;  

			return objXMLEle;
		}

		/// <summary>
		/// Inserts XML Element to the Node after doing some formatting to the element values
		/// </summary>
		/// <param name="p_objElement">Element to be copied</param>
		/// <param name="p_objNode">Node in which the element needs to be copied</param>
		/// <param name="p_objXMLDocument">For creating new child elements</param>
		private void WriteFieldOption(XmlElement p_objElement,XmlNode p_objNode,XmlDocument p_objXMLDocument)
		{
			string sName="";
            string reserveflag = "1";
            SysSettings objSys = null;
            objSys = new SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings); 
			XmlElement objElemTemp=null;
			sName=p_objElement.Name.ToLower();
         
            string sFormName = string.Empty;
            XmlElement objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName");
            if (objSelectElement != null)
            {
                sFormName = objSelectElement.InnerText.Replace("%", "|");
                
            }

            
			if (sName=="control")
			{
				if (p_objElement.GetAttribute("type")!=null)
				{
					if (p_objElement.GetAttribute("type")=="message")
					{	
						objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
						objElemTemp.SetAttribute("value",p_objElement.GetAttribute("name"));
                      
						objElemTemp.InnerText="[MS* "+p_objElement.GetAttribute("title") + " *MS]";
						p_objNode.AppendChild(objElemTemp);	
					}
					else if(p_objElement.GetAttribute("type")=="textlabel")
					{
						objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
						objElemTemp.SetAttribute("value",p_objElement.GetAttribute("name"));
                      
						objElemTemp.InnerText = GetFieldTitle(p_objElement);
						p_objNode.AppendChild(objElemTemp);	
					}
                    
                    else if ((p_objElement.GetAttribute("type") == "linebreak"))
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                        objElemTemp.InnerText = "[LB* " + "Line Break" + " *LB]";
                        p_objNode.AppendChild(objElemTemp);
                    }
                    
					else if(p_objElement.GetAttribute("type")=="controlgroup")//Inner controls inside the control groups need to be taken care of
					{
						objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
						objElemTemp.SetAttribute("value",p_objElement.GetAttribute("name"));
                       
						objElemTemp.InnerText="[Hidden Control Group]"; //+ displays the control groups. cannot be moved individually
						p_objNode.AppendChild(objElemTemp);	

						foreach(XmlElement objCtl in p_objElement.SelectNodes("//control[@name='"+ p_objElement.GetAttribute("name") + "']//control"))
						{
                            objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
							objElemTemp.SetAttribute("value",objCtl.GetAttribute("name"));
                           
							objElemTemp.InnerText = "+" + GetFieldTitle(objCtl);
							p_objNode.AppendChild(objElemTemp);	
						}
					}
                   
                    else if (p_objElement.GetAttribute("type") == "space")
                    {
                        if (p_objElement.GetAttribute("name").ToString().Substring(0, 7).Equals("pvspace"))
                        {
                            objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                            objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                          
                            objElemTemp.InnerText = "[HS* " + "New Space" + " *HS]";
                            p_objNode.AppendChild(objElemTemp);
                        }
                    }
                  
                    else if (string.Compare(p_objElement.GetAttribute("type"), "phonetype", true) == 0 && !string.IsNullOrEmpty(p_objElement.GetAttribute("helpmsg")))
					{
						objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                      
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                        if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))
                        {
                            objElemTemp.SetAttribute("basereadonly", "1");
                        }
                        else
                        {
                            objElemTemp.SetAttribute("basereadonly", "0");
                        }
                        objElemTemp.InnerText=GetFieldTitle(p_objElement);
						p_objNode.AppendChild(objElemTemp);	
					}
                    
                    else if (string.Compare(p_objElement.GetAttribute("mandatory"), "true", true) == 0 && sFormName.StartsWith("admintracking|"))
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                     
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                        if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))
                        {
                            objElemTemp.SetAttribute("basereadonly", "1");
                        }
                        else
                        {
                            objElemTemp.SetAttribute("basereadonly", "0");
                        }
                        objElemTemp.InnerText = GetFieldTitle(p_objElement);
                        p_objNode.AppendChild(objElemTemp);
                       
                    }
                    
					else
					{
                 
                        if (p_objElement.GetAttribute("name") == "ReserveTypeCodeFt" && sFormName == "split.xml")
						{
                            if (!objSys.UseResFilter)
                            {
                                reserveflag = "0";
                            }
                        }
						else if (p_objElement.GetAttribute("name") == "ReserveTypeCode" && sFormName == "split.xml")
                        {
                            if (objSys.UseResFilter)
                            {
                                reserveflag = "0";
                            }
                        }

                        if (reserveflag == "1")
                        {

						objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        if (!string.IsNullOrEmpty(p_objElement.GetAttribute("PowerViewReadOnly")))
                            objElemTemp.SetAttribute("powerviewreadonly", p_objElement.GetAttribute("PowerViewReadOnly") + "|");    
                            
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                        
                        if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))
                        {
                            objElemTemp.SetAttribute("basereadonly", "1");
                        }
                        else
                        {
                            objElemTemp.SetAttribute("basereadonly", "0");
                        }
						objElemTemp.InnerText=GetFieldTitle(p_objElement);
						p_objNode.AppendChild(objElemTemp);
                        }
					}
				}
			}
			else if (sName=="group")
			{
				objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
				objElemTemp.SetAttribute("value",p_objElement.GetAttribute("name"));
             
				objElemTemp.InnerText="[*** "+p_objElement.GetAttribute("title")+" ***]";
				p_objNode.AppendChild(objElemTemp);	
			}
            else if (sName == "button" || sName == "buttonscript")
			{
				if (p_objElement.ParentNode.Name=="toolbar")
				{
					objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                    if (p_objElement.Attributes["type"] != null && p_objElement.Attributes["name"] != null &&
                        string.Compare(p_objElement.GetAttribute("type"), "customButton", true) == 0)
                    {
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                    }
                    else
                    {

                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("type")); 
                    }
					objElemTemp.InnerText=GetFieldTitle(p_objElement);
					p_objNode.AppendChild(objElemTemp);	
				}
				else
				{
					objElemTemp=p_objXMLDocument.CreateElement(p_objNode.Name + "option");
					objElemTemp.SetAttribute("value",p_objElement.GetAttribute("name"));
                    
					objElemTemp.InnerText=GetFieldTitle(p_objElement);
					p_objNode.AppendChild(objElemTemp);	
				}
			}
		}

        /// <summary>
        /// WriteFieldOptionNew
        /// </summary>
        /// <param name="p_objElement"></param>
        /// <param name="p_objNode"></param>
        /// <param name="p_objXMLDocument"></param>
        private void WriteFieldOptionNew(XmlElement p_objElement, XmlNode p_objNode, XmlDocument p_objXMLDocument)
        {
            string sName = "";
            string reserveflag = "1";
            SysSettings objSys = null; 
            objSys = new SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings);
            XmlElement objElemTemp = null;
            sName = p_objElement.Name.ToLower();
            string sFormName = string.Empty;
            XmlElement objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName");
            if (objSelectElement != null)
            {
                sFormName = objSelectElement.InnerText.Replace("%", "|");

            }

            if (sName == "control")
            {
                if (p_objElement.GetAttribute("type") != null)
                {
                    if (p_objElement.GetAttribute("type") == "message")
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                       
                        string sKeyName = p_objElement.GetAttribute("name");
                       
                        string sKeyValue = string.Empty;
                        if (!string.IsNullOrEmpty(p_PageId))
                        {
                            
                            strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                            
                        }
                    
                        if (!string.IsNullOrEmpty(sKeyValue))
                        {
                            objElemTemp.InnerText = "[MS* " + sKeyValue + " *MS]";
                        }
                        else
                        {
                            objElemTemp.InnerText = "[MS* " + p_objElement.GetAttribute("title") + " *MS]";
                        }
                    
                        p_objNode.AppendChild(objElemTemp);
                    }
                    else if (p_objElement.GetAttribute("type") == "textlabel")//Text label special case as the title is in innertext and not as an attrib
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                       
                        string sKeyName = p_objElement.GetAttribute("name");
                       
                        string sKeyValue = string.Empty;
                        if (!string.IsNullOrEmpty(p_PageId))
                        {
                            
                            strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                           
                        }
                      if (!string.IsNullOrEmpty(sKeyValue))
                        {
                            objElemTemp.InnerText = sKeyValue;
                        }
                        else
                        {
                            objElemTemp.InnerText = GetFieldTitle(p_objElement);
                        }
                      
                        p_objNode.AppendChild(objElemTemp);
                    }
                    
                    else if ((p_objElement.GetAttribute("type") == "linebreak"))
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                        objElemTemp.InnerText = "[LB* " + "Line Break" + " *LB]";
                        p_objNode.AppendChild(objElemTemp);
                    }
                  
                    else if (p_objElement.GetAttribute("type") == "controlgroup")//Inner controls inside the control groups need to be taken care of
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                        objElemTemp.InnerText = "[Hidden Control Group]"; //+ displays the control groups. cannot be moved individually
                        p_objNode.AppendChild(objElemTemp);

                        foreach (XmlElement objCtl in p_objElement.SelectNodes("//control[@name='" + p_objElement.GetAttribute("name") + "']//control"))
                        {
                            objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                            objElemTemp.SetAttribute("value", objCtl.GetAttribute("name"));
                           
                            string sKeyName = objCtl.GetAttribute("name");
                         
                            string sKeyValue = string.Empty;
                            if (!string.IsNullOrEmpty(p_PageId))
                            {
                                strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                                
                            }
                            
                            if (!string.IsNullOrEmpty(sKeyValue))
                            {
                                objElemTemp.InnerText = "+" + sKeyValue;
                            }
                            else
                            {
                                objElemTemp.InnerText = "+" + GetFieldTitle(objCtl);
                            }
                            
                            p_objNode.AppendChild(objElemTemp);
                        }
                    }
                    
                    else if (p_objElement.GetAttribute("type") == "space")
                    {
                        if (p_objElement.GetAttribute("name").ToString().Substring(0, 7).Equals("pvspace"))
                        {
                            objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                            objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                            objElemTemp.InnerText = "[HS* " + "New Space" + " *HS]";
                            p_objNode.AppendChild(objElemTemp);
                        }
                    }

                   


                    else if (string.Compare(p_objElement.GetAttribute("type"), "phonetype", true) == 0 && !string.IsNullOrEmpty(p_objElement.GetAttribute("helpmsg")))
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                       
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                        if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))
                        {
                            objElemTemp.SetAttribute("basereadonly", "1");
                        }
                        else
                        {
                            objElemTemp.SetAttribute("basereadonly", "0");
                        }
                       
                        string sKeyName = p_objElement.GetAttribute("name");
                        
                        string sKeyValue = string.Empty;
                        if (!string.IsNullOrEmpty(p_PageId))
                        {
                           
                            strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                           
                        }
                       
                        if (!string.IsNullOrEmpty(sKeyValue))
                        {
                            objElemTemp.InnerText = sKeyValue;
                        }
                        else
                        {
                            objElemTemp.InnerText = GetFieldTitle(p_objElement);
                        }
                        
                        p_objNode.AppendChild(objElemTemp);
                    }
                    else if (string.Compare(p_objElement.GetAttribute("mandatory"), "true", true) == 0 && sFormName.StartsWith("admintracking|"))
                    {
                        objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                       
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                        
                        if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))
                        {
                            objElemTemp.SetAttribute("basereadonly", "1");
                        }
                     
                        string sKeyName = p_objElement.GetAttribute("name");
                      
                        string sKeyValue = string.Empty;
                        if (!string.IsNullOrEmpty(p_PageId))
                        {
                            
                            strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                          
                        }
                        
                        if (!string.IsNullOrEmpty(sKeyValue))
                        {
                            objElemTemp.InnerText = sKeyValue;
                        }
                        else
                        {
                            objElemTemp.InnerText = GetFieldTitle(p_objElement);
                        }
                       
                        p_objNode.AppendChild(objElemTemp);
                    }
                    else
                    {
                     
                        if (p_objElement.GetAttribute("name") == "ReserveTypeCodeFt" && sFormName == "split.xml")
                        {
                            if (!objSys.UseResFilter)
                            {
                                reserveflag = "0";
                            }
                        }

                        else if (p_objElement.GetAttribute("name") == "ReserveTypeCode" && sFormName == "split.xml")
                        {
                            if (objSys.UseResFilter)
                            {
                                reserveflag = "0";
                            }
                        }
                        if (reserveflag == "1")
                        {
                            objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                            if (!string.IsNullOrEmpty(p_objElement.GetAttribute("PowerViewReadOnly")))//asharma326 jira 7508
                                objElemTemp.SetAttribute("powerviewreadonly", p_objElement.GetAttribute("PowerViewReadOnly") + "|");

                            objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name") + "|" + p_objElement.GetAttribute("helpmsg"));
                            if (this.CheckDefaultReadOnly(0, sFormName, p_objElement.GetAttribute("name")))//asharma326 JIRA 6411
                            {
                                objElemTemp.SetAttribute("basereadonly", "1");
                            }
                            else
                            {
                                objElemTemp.SetAttribute("basereadonly", "0");
                            }
                           
                            string sKeyName = p_objElement.GetAttribute("name");
                          
                            string sKeyValue = string.Empty;
                            if (!string.IsNullOrEmpty(p_PageId))
                            {
                                
                                strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                                
                            }
                          
                            if (!string.IsNullOrEmpty(sKeyValue))
                            {
                                objElemTemp.InnerText = sKeyValue;
                            }
                            else
                            {
                                objElemTemp.InnerText = GetFieldTitle(p_objElement);
                            }
                           
                            p_objNode.AppendChild(objElemTemp);
                        }
                    }
                }
            }
            else if (sName == "group")
            {
                objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
               
                string sKeyName = p_objElement.GetAttribute("name");
              
                string sKeyValue = string.Empty;
                if (!string.IsNullOrEmpty(p_PageId))
                {
                  
                    strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                    
                }
             

                if (!string.IsNullOrEmpty(sKeyValue))
                {
                    objElemTemp.InnerText = "[*** " + sKeyValue + " ***]";
                }
                else
                {
                    objElemTemp.InnerText = "[*** " + p_objElement.GetAttribute("title") + " ***]";
                }
               
                p_objNode.AppendChild(objElemTemp);
            }
            else if (sName == "button" || sName == "buttonscript")
            {
                if (p_objElement.ParentNode.Name == "toolbar")
                {
                    objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                    
                    if (p_objElement.Attributes["type"] != null && p_objElement.Attributes["name"] != null && 
                        string.Compare(p_objElement.GetAttribute("type"), "customButton", true) == 0)
                    {
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                    }
                    else
                    {
                        objElemTemp.SetAttribute("value", p_objElement.GetAttribute("type"));
                       
                    }

                    string sKeyName = p_objElement.GetAttribute("type");
                    string sKeyValue = string.Empty;
                    if (!string.IsNullOrEmpty(p_PageId))
                    {
                     
                        strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                        
                    }
                 
                    if (!string.IsNullOrEmpty(sKeyValue))
                    {
                        objElemTemp.InnerText = sKeyValue;
                    }
                    else
                    {
                        objElemTemp.InnerText = GetFieldTitle(p_objElement);
                    }
                    
                    p_objNode.AppendChild(objElemTemp);
                }
                else
                {
                    objElemTemp = p_objXMLDocument.CreateElement(p_objNode.Name + "option");
                    objElemTemp.SetAttribute("value", p_objElement.GetAttribute("name"));
                  
                    string sKeyName = p_objElement.GetAttribute("name");
                
                    string sKeyValue = string.Empty;
                    if (!string.IsNullOrEmpty(p_PageId))
                    {
                        
                        strDictResourceValues.TryGetValue(sKeyName, out sKeyValue);
                       
                    }
                 
                    if (!string.IsNullOrEmpty(sKeyValue))
                    {
                        objElemTemp.InnerText = sKeyValue;
                    }
                    else
                    {
                        objElemTemp.InnerText = GetFieldTitle(p_objElement);
                    }
                   
                    p_objNode.AppendChild(objElemTemp);
                }
            }
        }
        /// <summary>
        /// asharma326 JIRA 6411 for checking whether Field is readonly in defaultpowerview or not.
        /// </summary>
        /// <param name="p_iViewId"></param>
        /// <param name="sFormName"></param>
        /// <param name="sFieldName"></param>
        /// <returns></returns>

        private bool CheckDefaultReadOnly(int p_iViewId, string sFormName,string sFieldName)
        {
            string sSql = string.Empty, sXml = string.Empty, sReturnValue=string.Empty ;
            DbReader objReader = null;
            XElement xEle = null;
            try
            {
                if (m_dictDefaultViewXmls == null)
                    m_dictDefaultViewXmls=new Dictionary<string, List<XElement>>();
                if (!m_dictDefaultViewXmls.ContainsKey(sFormName))
                {
                    sSql = string.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'", p_iViewId, sFormName, m_sDSNId);
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sSql);
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));
                    }
                    objReader.Dispose();
                    xEle = XElement.Parse(sXml);
                  
                    var IsFieldDisabledInDefaultView = (from el in xEle.Descendants("control")
                                                        where (el.Attribute("type") != null && (string)el.Attribute("type").Value.ToLower() == "readonly")
                                                        || (el.Attribute("type") != null && (string)el.Attribute("type").Value.ToLower() == "multilinetextcomment"
                                                       && el.Attribute("readonly") != null && (string)el.Attribute("readonly").Value.ToLower() == "true"
                                                       && el.Attribute("name") != null && (string)el.Attribute("name").Value.ToLower() == "catastrophedes")
                                                        select el).ToList();
                    m_dictDefaultViewXmls.Add(sFormName, IsFieldDisabledInDefaultView);

                   
                }

                if (m_dictDefaultViewXmls.ContainsKey(sFormName))
                {
                    var elements =m_dictDefaultViewXmls.Where(x => x.Key == sFormName).Select(x => x.Value).FirstOrDefault().ToList();
                    var returnvalues = elements.Attributes("name").Where(s => s.Value == sFieldName);
                    if (returnvalues.Count() >0)
                        return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
      
        /// <summary>
        /// Update the colrowspan attribute for view.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="document"></param>
        /// <returns></returns>
        public  static XmlDocument UpdateColRowSpan<T>(T document)
        {
            XmlDocument XmlDoc = null;
            Type type = document.GetType();
            if (type.Name == "XDocument")
            {
                var xmlDocumentObj = new XmlDocument();
                using (var xmlReader = (document as XDocument).CreateReader())
                {
                    xmlDocumentObj.Load(xmlReader);
                    XmlDoc = xmlDocumentObj;
                }
            }
            else {
                XmlDoc = (document as XmlDocument);
            }
            if (!object.Equals(XmlDoc, null))
            {
                XmlNodeList DisplayColumns = XmlDoc.GetElementsByTagName("displaycolumn");
                if (DisplayColumns != null)
                {
                    if (DisplayColumns.Count > 0)
                    {
                        foreach (XmlNode Controls in DisplayColumns)
                        {
                            int childCount = Controls.ChildNodes.Count;
                            var attribute = Controls.Attributes["colrowspan"];
                            if (object.Equals(attribute, null) && childCount > 0 && childCount < 4)
                            {
                                var colrowspan = XmlDoc.CreateAttribute("colrowspan");
                                Controls.Attributes.Append(colrowspan);
                            }
                            switch (childCount)
                            {
                                case 3:
                                    Controls.Attributes["colrowspan"].Value = "4";
                                    break;
                                case 2:
                                    Controls.Attributes["colrowspan"].Value = "6";
                                    break;
                                case 1:
                                    Controls.Attributes["colrowspan"].Value = "12";
                                    break;
                            }
                        }
                    }
                }
            }
            return XmlDoc;
        }
		#endregion

		#region Public Functions
		
		/// <summary>
		/// Retrieves data to load on to the screen
		/// </summary>
		/// <returns>XmlDocument containing data to be shown on screen</returns>
		public XmlDocument Get(XmlDocument p_objXMLDocument)
		{
			DbReader objReader=null;
			XmlElement objSelectElement=null;
			StringBuilder sbSql=null;
			string sViewId="";
			string sFormName="";
			string sXml="";
			string sChecked="";
			string sPVTitle = "";
			XmlNode objNode=null;
			XmlNodeList objNodeList=null;
           
            XmlNodeList objBaseNodeList = null;
			XmlDocument objXMLlstFields=null;
			XmlDocument objXMLForm=null;
			XmlElement objForm=null;
			XmlNodeList objXMLSysRequired=null;
			XmlNodeList objXMLSysRequiredHidden=null;
			XmlNodeList objXMLPVTitle = null;
			bool bAdt=false;
			string sReset="";
			XmlElement objXMLTempEle = null;
            bool bIgnoreScripting = false;

          
            XmlElement objIgnoreScripting = null;

          
            string sExtendedFormsList = string.Empty;
           
            XmlAttribute objAttribute = null;
            LobSettings objLOBSettings = null;
            ColLobSettings objColLOBSettings=null;
            SysSettings objSys = null;
            XmlNode oClaimDepartment = null;
            bool sBaseViewReadOnly = false;
			try
			{
               
                objSys = new SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings); 

				objSelectElement=(XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/Reset");
				if (objSelectElement!=null)
				{
					sReset=objSelectElement.InnerText;
				}

                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");
                
				sbSql=new StringBuilder();
				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName"); 
				
				sFormName=objSelectElement.InnerText.Replace("%","|");

				if(sFormName.Trim() == "")
					return null;

				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVList/RowId"); 
				sViewId=objSelectElement.InnerText;
                p_PageId = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", sFormName.ToLower().Substring(0, sFormName.ToLower().IndexOf(".xml")) + ".aspx")));
                p_LangCode = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT  LANGUAGE_CODE FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", sViewId, s_DataSourceId)));
               
                if (string.IsNullOrEmpty(p_PageId)) { p_PageId = "0"; }
                if (string.IsNullOrEmpty(p_LangCode)) { p_LangCode = "1033"; }
               
                strDictResourceValues = new Dictionary<string, string>();
                sbSql.Length = 0;
                sbSql = sbSql.AppendFormat("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", p_PageId, p_LangCode);
                objReader = DbFactory.ExecuteReader(m_netViewFormsConnString, sbSql.ToString());
                while (objReader.Read())
                {
                    strDictResourceValues.Add(objReader.GetString(0), objReader.GetString(1));
                }
                objReader.Close();
                sbSql.Length = 0;
                
                sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID =" 
                    + sViewId 
                    + " AND LOWER(FORM_NAME)='" 
                    + sFormName.ToLower() 
                    + "' AND DATA_SOURCE_ID='" 
                    + s_DataSourceId 
                    + "'");
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
				if(objReader.Read())
				{
					sXml=Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));
					
				}
				objReader.Dispose();
                

               
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, 
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        ,s_DataSourceId 
                        , "'"));
                
                sbSql.Length=0;
                while (objReader.Read())
                {
                    sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                    sbSql.Append("|");
                }
                sExtendedFormsList = "|" + sbSql.ToString();
                objReader.Dispose();
              

				if (sXml.Trim()==""  || (sReset=="1"))
				{
					sbSql.Length=0;
					if (sFormName.StartsWith("admintracking|"))
					
						sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID=0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'"); 						
                    else
                    {   
                        int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))  
                                        ? Constants.Views.EXTENDED_SCREEN_VIEWID 
                                        : Constants.Views.BASE_VIEWID;
                        sbSql.Append(String.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            ,ViewId,sFormName.ToLower()
                            ,s_DataSourceId));
                    }
					objXMLForm=new XmlDocument();
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
					if(objReader.Read())
					{
						sXml = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
						objXMLForm.LoadXml(sXml);
					}
					objReader.Dispose(); 
					if((sReset=="1")&& (sFormName.StartsWith("admintracking|")))
						objXMLForm = GetDefaultAdmView(sFormName);
				}
				else
				{
					objXMLForm=new XmlDocument();
					objXMLForm.LoadXml(sXml);
				}
				
				try
				{
					
				}
				catch{}
				
				
				objXMLlstFields=new XmlDocument();

				if (sFormName.StartsWith("admintracking|"))
				{
					objXMLlstFields = GetDefaultAdmView(sFormName);
                   
                    XmlNode objTempNode = null;
                    XmlAttribute objAttr = null;
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='recordid']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='btnGoTo']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                   
				}
				else
				{
					
                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))  
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID 
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , sFormName.ToLower()
                            , s_DataSourceId)));
					if(objReader.Read())
					{
						sXml = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
						objXMLlstFields.LoadXml(sXml);

                      
                        objForm = (XmlElement)objXMLlstFields.GetElementsByTagName("form").Item(0);
                        if ((objForm.Attributes["readonly"]!=null) && (objForm.GetAttribute("readonly")== "true"))
                            sBaseViewReadOnly = true;                 
                        
                        if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                            bIgnoreScripting = true;

                       
                        if(!bIgnoreScripting)
                            UTILITY.AddSuppDefinition(m_sUserId,m_sPassword,m_sConnString,m_sDSNName,objXMLlstFields,m_iClientId, configKeys); 
                        else
                            UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys); 
                        
					}
				}
				objReader.Dispose();

			
                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
              
                {
                    XmlNode oCM;

                   
                    bool bUnitStat = objSys.UnitStat == -1 ? true : false;
                   
                    
                    objReader.Close();
                    objReader.Dispose();

                    if (!bUnitStat)
                    {
                        
                        oCM = objXMLForm.SelectSingleNode("//group[@name='unitstat']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);

                        
                    }
					

                }
 
			
                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
              
     				{
					XmlNode oCM;

					
                    bool bCaseMgt = objSys.CaseMgmtFlag == -1 ? true : false;

                   
					objReader.Close();
					objReader.Dispose();
				
					if (bCaseMgt)  
					{
						
						oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);

						
						oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
					}
					else
					{

                        oCM = objXMLForm.SelectSingleNode("//group[@name='medicalinfo']");
                        if (oCM == null)
                        {                 
                            XmlNode oCMTemp;                           
                            oCMTemp = objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']");
                            if (oCMTemp != null)
                            {
                                XmlNode rootNodeTemp = objXMLForm.ImportNode(objXMLlstFields.SelectSingleNode("//group[@name='medicalinfo']"), true);
                                XmlNode InsertLoc = objXMLForm.DocumentElement.SelectSingleNode("//group[@name='employeeeventdetail']");
                                objXMLForm.DocumentElement.InsertAfter(rootNodeTemp, InsertLoc);
                            }
                        }
						oCM = objXMLForm.SelectSingleNode("//group[@name='casemgt']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfo']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//control[@name='empworkdaystarttime']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//control[@name='emplostconsciousness']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//control[@name='emposharecordable']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLForm.SelectSingleNode("//control[@name='emposhaaccdesc']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);

						oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfo']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
						oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
						if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
					}
				}
              
                else if (sFormName == "claimpc.xml")
                {
                    bool bFilterPropertyForPolicy = false;
                    objColLOBSettings= new ColLobSettings(m_sConnString,m_iClientId);
                    
                    objLOBSettings = objColLOBSettings[845];                    
                    bFilterPropertyForPolicy = objLOBSettings.IsPolicyFilter;
                    
                    if (bFilterPropertyForPolicy)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='primarypolicyid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("mandatory");
                            objAttribute.InnerText = "true";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }

                if (sFormName == "entitymaint.xml")
                {
                    if (objSys.UseEntityRole)
                    {
                        XmlNode oCM = objXMLlstFields.SelectSingleNode("//control[@name='lastname']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                    else
                    {
                        XmlNode oCM = objXMLlstFields.SelectSingleNode("//control[@name='erlastname']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                }
                
                if (sFormName == "event.xml" || sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimwc.xml" || sFormName == "claimdi.xml" || sFormName == "claimwcd.xml" || sFormName == "claimvad.xml" || sFormName == "claimgcd.xml" || sFormName == "claimhc.xml")
                {
                    
                    if (objSys.AutoPopulateDpt != -1)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLForm.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }

                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        } 
                    }
                }
               
                if (sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimvad.xml" || sFormName == "claimgcd.xml")
                {
                   
               
                if (sFormName == "funds.xml" && !objSys.RMXLSSEnable)
                {
                    objNode = objXMLForm.SelectSingleNode("//group[@name='lssfundsinfo']");
                    if (objNode != null)
                    {
                        objNode.ParentNode.RemoveChild(objNode);
                    }
                }
               
                  
                }
               
                if (!Conversion.ConvertStrToBool(objSys.FilterfinancialkeywithPolicyLOB.ToString()) && !CommonFunctions.CheckFinancialKeySetupForCarrier(m_sConnString, sFormName))
                    {

                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='policyLOBCode']");
                        if (objNode != null && !object.ReferenceEquals(objNode.Attributes["required"],null))
                        {
                            objAttribute = objNode.Attributes["required"];
                            objAttribute.InnerText = "no";
                        }

                        objNode = objXMLForm.SelectSingleNode("//control[@name='policyLOBCode']");
                        if (objNode != null && !object.ReferenceEquals(objNode.Attributes["required"],null))
                        {
                            objAttribute = objNode.Attributes["required"];
                            objAttribute.InnerText = "no";
                        }
                    }
               

                if (sFormName == "bankaccount.xml" || sFormName == "bankaccountsub.xml")
                {

                    objNode = objXMLForm.SelectSingleNode("//control[@name='policyLOBCode']");
                    if (objNode != null)
                    {
                        objNode.ParentNode.RemoveChild(objNode);
                    }

                    objNode = objXMLlstFields.SelectSingleNode("//control[@name='policyLOBCode']");
                    if (objNode != null)
                    {
                        objNode.ParentNode.RemoveChild(objNode);
                    }
                }
             
               
				string sElementValue = "";
				objXMLSysRequired=objXMLlstFields.SelectNodes("//control[@required='yes']");
				objXMLSysRequiredHidden=objXMLForm.SelectNodes("//control[@type='hidden']");
                XmlNodeList requiredInPV = objXMLForm.SelectNodes("//control[@required='yes']");
                List<string> baseRequiredNames = objXMLSysRequired.Cast<XmlElement>().Select(x => x.GetAttribute("name")).ToList();
                this.RequiredOnlyInPowerViewControls = requiredInPV.Cast<XmlElement>().Where(x => !baseRequiredNames.Contains(x.GetAttribute("name"))).Select(x => x.GetAttribute("name")).ToList();

                objXMLPVTitle = objXMLForm.SelectNodes("//control[@pvtitle != '']");
				if(objXMLPVTitle != null)
				{
					foreach(XmlElement objElem in objXMLPVTitle)
					{
						if(objElem.ParentNode.Attributes.GetNamedItem("type") != null)
						{
							if(objElem.ParentNode.Attributes.GetNamedItem("type").Value == "controlgroup")
								sPVTitle += "+" + objElem.GetAttribute("name") + ","; 
							else
								sPVTitle += objElem.GetAttribute("name") + ",";
						}
						else
						{
							sPVTitle += objElem.GetAttribute("name") + ",";
						}
					}
					
					if(objSelectElement != null)
						objSelectElement.SetAttribute("value",sPVTitle);
				}
			

				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//sysrequired"); 
				if(objSelectElement != null)
				{
					foreach(XmlElement objElem in objXMLSysRequired)
						sElementValue += objElem.GetAttribute("name") + ",";  	
					foreach(XmlElement objElem in objXMLSysRequiredHidden)
						sElementValue += objElem.GetAttribute("name") + ",";  	
				}
				objSelectElement.SetAttribute("value",sElementValue);
                objSelectElement.InnerText = sElementValue;
              
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsBaseEditAllow");
              
                if (objSelectElement != null)
                {
                    var BaseEditAllow = objSys.PowerViewReadOnly;
                    objSelectElement.SetAttribute("value", BaseEditAllow.ToString());
                    objSelectElement.InnerText = BaseEditAllow.ToString();
                }

				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormFields");

             
                objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                
                if (sFormName.Equals("claimgc.xml") || sFormName.Equals("claimpc.xml") || sFormName.Equals("claimva.xml") || sFormName.Equals("claimwc.xml") || sFormName.Equals("claimhc.xml")) 
                {
                    if (objSys.UseInsuredClaimDept != -1)
                    {
                        oClaimDepartment = objNode.SelectSingleNode("//control[@name='clm_insdepteid']");
                        if (oClaimDepartment != null)
                            oClaimDepartment.ParentNode.RemoveChild(oClaimDepartment);
                    }
                }

                if (sFormName.Equals("reservecurrent.xml") || sFormName.Equals("funds.xml"))
                {
                    if (objXMLForm.SelectNodes("//toolbar/button[@type='save']").Count > 1)
                    {
                        XmlElement secondSave = objXMLForm.SelectNodes("//toolbar/button[@type='save']").Cast<XmlElement>().LastOrDefault();
                        if (!ReferenceEquals(secondSave, null))
                        {
                            secondSave.SetAttribute("type", "saveandexit");
                        }
                    }
                }

                if (objSys.UseEntityRole)
                {
                    RemoveTbnodes(sFormName, objNode); 

                    #region Employee.xml
                    if (sFormName.Equals("employee.xml"))
                    {
                        XmlNode ENode = objNode.SelectSingleNode("//group[@name='employee']");
                        string[] Enodes = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber"};
                        EditDropdownField(Enodes, ENode);

                        XmlNode EInfNode = objNode.SelectSingleNode("//group[@name='employeeinfo']");
                        string[] EInfNodes = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                        EditDropdownField(EInfNodes, EInfNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Driver.xml
                    if (sFormName.Equals("driver.xml"))
                    {
                        XmlNode PNode = objNode.SelectSingleNode("//group[@name='Driverinfo']");
                        string[] nodes = {"entitytableid","maritalstatcode","LicenceDate","DriversLicNo" };
                        EditDropdownField(nodes, PNode);
                    }
                    #endregion

                    #region Staff.xml
                    if (sFormName.Equals("staff.xml"))
                    {
                        XmlNode StfNode = objNode.SelectSingleNode("//group[@name='staff']");
                        string[] StfNodes = { "medstaffnumber", "beepernumber", "cellularnumber", "emergencycontact", "phone1", "phone2" };
                        EditDropdownField(StfNodes, StfNode);
                        
                        XmlNode PinfoNode = objNode.SelectSingleNode("//group[@name='staffinfo']");
                        string[] PinfoNodes = { "primarypolicyid", "maritalstatcode", "hiredate", "licencenumber", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "homestateid", "homezipcode", "licenceissuedate", "licencestateid", "licenceexpirydate", "licencedeaexpdate", "licencedeanumber" };
                        EditDropdownField(PinfoNodes, PinfoNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Patient.xml
                    if (sFormName.Equals("patient.xml"))
                    {
                        XmlNode PNode = objNode.SelectSingleNode("//group[@name='patient']");
                        string[] PNodes = { "patphone1", "patphone2", "patmaritalstatcode" };
                        EditDropdownField(PNodes, PNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Physician.xml
                    if (sFormName.Equals("physician.xml"))
                    {
                        XmlNode PhyNode = objNode.SelectSingleNode("//group[@name='physician']");
                        string[] PhyNodes = { "physiciannumber", "medstaffnumber", "phone1", "phone2", "beepernumber", "cellularnumber", "emergencycontact" };
                        EditDropdownField(PhyNodes, PhyNode);

                        XmlNode PhInfNode = objNode.SelectSingleNode("//group[@name='physicianinfo']");
                        string[] PhInfNodes = { "medicarenumber", "primaryspecialty", "subspecialtylist", "maritalstatcode", "mailingaddr1", "mailingcity", "mailingaddr2", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "mailingstateid", "homestateid", "mailingzipcode", "homezipcode", "primarypolicyid" };
                        EditDropdownField(PhInfNodes, PhInfNode);
                        

                        XmlNode StaffInfNode = objNode.SelectSingleNode("//group[@name='staffinfo']");
                        int StfInfnChildIndx = 0;

                        foreach (XmlNode RemNode in StaffInfNode.ChildNodes)
                        {
                            if (RemNode.NodeType.Equals(XmlNodeType.Comment))
                                continue;
                            else if (RemNode.NodeType.Equals(XmlNodeType.Element))
                            {
                                int RemChildCount = RemNode.ChildNodes.Count;
                                int RemChildIndex = 0;
                                for (int i = 0; i < RemChildCount; i++)
                                {
                                    XmlNode xNode = RemNode.ChildNodes[RemChildIndex];
                                    if (xNode.NodeType.Equals(XmlNodeType.Comment))
                                    {
                                        RemChildIndex++;
                                        continue;
                                    }
                                    else if (xNode.NodeType.Equals(XmlNodeType.Element))
                                    {
                                        if (xNode.Attributes["name"].Value == "npinumber")
                                        {
                                            RemNode.RemoveChild(RemNode.ChildNodes[RemChildIndex]);
                                        }
                                        else
                                        {
                                            RemChildIndex++;
                                            continue;
                                        }
                                    }
                                }
                            }
                            StfInfnChildIndx++;
                        }

                        XmlNode EduNode = objNode.SelectSingleNode("//group[@name='education']");
                        string[] EduNodes = { "conteducation", "membership", "teachingexp" };
                        EditDropdownField(EduNodes, EduNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion
                }
                
				foreach(XmlNode objElem in objNode.ChildNodes)
				{
					if (objElem.NodeType== XmlNodeType.Element)
					{
						if (((XmlElement)objElem).GetAttribute("type")!= "id")
						{
							if (((XmlElement)objElem).GetAttribute("type")!="hidden")
							{
								if (((XmlElement)objElem).GetAttribute("type")!="javascript")
								{
								if (objElem.Name.ToLower()=="control")
								{
									if (((XmlElement)objElem).GetAttribute("required")!=null)
									{
										if (((XmlElement)objElem).GetAttribute("required").ToLower() != "yes")
										{
											WriteFieldOptionNew((XmlElement)objElem,objForm,p_objXMLDocument);
										}
									}
								}
								else if (objElem.Name.ToLower()=="group")
								{
									WriteFieldOptionNew((XmlElement)objElem,objForm,p_objXMLDocument);
									
									foreach(XmlNode objGroupChildNode in objElem.ChildNodes)
									{
										if (objGroupChildNode.Name.ToLower()=="displaycolumn")
										{
											//' Parse all child nodes of <displaycolumn>
											foreach(XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
											{
												//' If the child node is <control>
												if (objDisplayColumnChildNode.Name.ToLower()=="control")
												{
													if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!=null)
													{
														if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="id")
														{
															//'-- Check for hidden fields
															if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="hidden")
															{
																	if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="javascript")
																	{
																WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode,objForm,p_objXMLDocument);
															}
																}

														}
													}
												}
											}
										}
									}
								}
							}
							}
						}
					}
				}

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
				objXMLTempEle.SetAttribute("value","newgroupcaption");
				objXMLTempEle.InnerText="[*** Add New Group Caption ***]";
				objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
				objXMLTempEle.SetAttribute("value","newgroupcaption");
				objXMLTempEle.InnerText="[MS* Add New Message *MS]";
				objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[HS* New Space *HS]";
                objForm.AppendChild(objXMLTempEle);

				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormList"); 
                if (sReset == "1")
                {
                    objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                }
                else
                {
                    objNode = objXMLForm.GetElementsByTagName("form").Item(0);
                }
				foreach(XmlNode objElem in objNode.ChildNodes)
				{
					if (objElem.NodeType== XmlNodeType.Element)
					{
						if ( ((XmlElement)objElem).GetAttribute("type")!="id")
						{
							if (((XmlElement)objElem).GetAttribute("type")!="hidden")
							{
								if (((XmlElement)objElem).GetAttribute("type")!="javascript")
								{
								if (objElem.Name.ToLower()=="control")
								{
									WriteFieldOption((XmlElement)objElem,objForm,p_objXMLDocument);
								}
								else if (objElem.Name.ToLower()=="group")
								{
                                    
                                    if (objSys.UseEntityRole)
                                    {
                                        #region Employee Field List
                                        if (sFormName.Equals("employee.xml"))
                                        {
                                            if (objElem.Attributes["name"].Value == "employee")
                                            {
                                                string[] fieldList = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber" };
                                                EditFieldList(fieldList, objElem);
                                            }
                                            
                                            if (objElem.Attributes["name"].Value == "employeeinfo")
                                            {
                                                string[] fieldList = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                                                EditFieldList(fieldList, objElem);
                                            }
                                            if (objElem.Attributes["name"].Value == "addressesinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                            if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                        }
                                        #endregion

                                        #region Driver Field list
                                        if (sFormName.Equals("driver.xml"))
                                        {
                                            string[] fieldList = { "entitytableid", "maritalstatcode", "DriversLicNo", "LicenceDate" };
                                                EditFieldList(fieldList, objElem);
                                        }
                                        #endregion

                                        #region staff Field list
                                        if (sFormName.Equals("staff.xml"))
                                        {
                                            if (objElem.Attributes["name"].Value == "staff")
                                            {
                                                string[] fieldList = { "medstaffnumber", "beepernumber", "cellularnumber", "emergencycontact", "phone1", "phone2" };
                                                EditFieldList(fieldList, objElem);
                                            }

                                            if (objElem.Attributes["name"].Value == "staffinfo")
                                            {
                                                string[] fieldList = { "primarypolicyid", "maritalstatcode", "hiredate", "licencenumber", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "homestateid", "homezipcode", "licenceissuedate", "licencestateid", "licenceexpirydate", "licencedeaexpdate", "licencedeanumber" };
                                                EditFieldList(fieldList, objElem);
                                            }

                                            if (objElem.Attributes["name"].Value == "addressesinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                            if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                        }
                                        #endregion

                                        #region Patient Field List
                                        if (sFormName.Equals("patient.xml"))
                                        {
                                            if (objElem.Attributes["name"].Value == "patient")
                                                foreach (XmlNode Xpnode in objElem)
                                                {
                                                    string[] fieldList = { "patphone1", "patphone2", "patmaritalstatcode" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                            if (objElem.Attributes["name"].Value == "addressesinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                            if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                        }
                                        #endregion

                                        #region Physician Field List
                                        if (sFormName.Equals("physician.xml"))
                                        {
                                            if (objElem.Attributes["name"].Value == "physician")
                                            {
                                                string[] fieldList = { "physiciannumber", "medstaffnumber", "phone1", "phone2", "beepernumber", "cellularnumber", "emergencycontact" };
                                                EditFieldList(fieldList, objElem);
                                            }

                                            if (objElem.Attributes["name"].Value == "physicianinfo")
                                            {
                                                string[] fieldList = { "medicarenumber", "primaryspecialty", "subspecialtylist", "maritalstatcode", "mailingaddr1", "mailingcity", "mailingaddr2", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "mailingstateid", "homestateid", "mailingzipcode", "homezipcode", "primarypolicyid" };
                                                EditFieldList(fieldList, objElem);
                                            }

                                            if (objElem.Attributes["name"].Value == "staffinfo")
                                                foreach (XmlNode Xpnode in objElem)
                                                {
                                                    if (Xpnode.NodeType.Equals(XmlNodeType.Comment))
                                                        continue;
                                                    else if (Xpnode.NodeType.Equals(XmlNodeType.Element))
                                                    {
                                                        int XpChildCount = Xpnode.ChildNodes.Count;
                                                        int XpChildIndex = 0;
                                                        for (int i = 0; i < XpChildCount; i++)
                                                        {
                                                            XmlNode xNode = Xpnode.ChildNodes[XpChildIndex];
                                                            if (xNode.NodeType.Equals(XmlNodeType.Comment))
                                                            {
                                                                XpChildIndex++;
                                                                continue;
                                                            }
                                                            else if (xNode.NodeType.Equals(XmlNodeType.Element))
                                                            {
                                                                if (xNode.Attributes["name"].Value == "npinumber")
                                                                {
                                                                    Xpnode.RemoveChild(Xpnode.ChildNodes[XpChildIndex]);
                                                                }
                                                                else
                                                                {
                                                                    XpChildIndex++;
                                                                    continue;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                            if (objElem.Attributes["name"].Value == "education")
                                            {
                                                string[] fieldList = { "conteducation", "membership", "teachingexp" };
                                                EditFieldList(fieldList, objElem);
                                            }

                                            if (objElem.Attributes["name"].Value == "addressesinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                            if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                            {
                                                objElem.InnerXml.Remove(0);
                                            }
                                        }
                                        #endregion
                                    }
                                    
									WriteFieldOption((XmlElement)objElem,objForm,p_objXMLDocument);
									
									foreach(XmlNode  objGroupChildNode in objElem.ChildNodes)
									{
										//If the child node is <displaycolumn>
										if (objGroupChildNode.Name.ToLower()=="displaycolumn")
										{
											//' Parse all child nodes of <displaycolumn>
											foreach(XmlNode  objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
											{
												//' If the child node is <control>
												if (objDisplayColumnChildNode.Name.ToLower()=="control")
												{
													if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!=null)
													{
														if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="id")
														{
															//'-- Check for hidden fields
															if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="hidden")
															{
																if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type")!="javascript")
																{
																	WriteFieldOption((XmlElement)objDisplayColumnChildNode,objForm,p_objXMLDocument);
																}
															}
														}
													}
												}
											}
										}
										else if (objGroupChildNode.Name.ToLower()=="message")
										{
											WriteFieldOption((XmlElement)objGroupChildNode,objForm,p_objXMLDocument);
										}
									}
								}
							}
							}
						}
					}
				}
				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons"); 
				objNodeList=objXMLlstFields.SelectNodes("form/button");
				foreach(XmlElement objElem in objNodeList)
				{
                    if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                    {
                        WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                    }
                }

               

                objBaseNodeList = objXMLlstFields.SelectNodes("form/buttonscript|form/button");
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonList");
               
                objNodeList = objXMLForm.SelectNodes("form/buttonscript|form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {

                        if (objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                            {
                                WriteFieldOption(objElem, objForm, p_objXMLDocument);
                                break;
                            }
                        }
                    }
                }

              
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                    {
                        WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                    }
                }
               

				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarButtons"); 
				objBaseNodeList=objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objBaseNodeList)
				{
                    if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                    {
                        WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                    }
                }

				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList"); 
				objNodeList=objXMLForm.SelectNodes("form/toolbar/button");
				foreach(XmlElement objElem in objNodeList)
				{
                    
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objElem.Attributes["type"].Value == objBaseElem.Attributes["type"].Value)
                        {
                            if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                            {
                                WriteFieldOption(objElem, objForm, p_objXMLDocument);
                                break;
                            }
                        }
                    }
				}

             
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if(objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                            {
                                XmlElement objElemTemp = p_objXMLDocument.CreateElement(objForm.Name + "option");
                                objElemTemp.SetAttribute("value", objBaseElem.GetAttribute("type"));
                                objElemTemp.InnerText = GetFieldTitle(objElem);
                                objForm.AppendChild(objElemTemp);
                                break;
                            }
                        }
                    }

                }

            
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
               
                objNodeList = objXMLForm.SelectNodes("form/button");
                objBaseNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    if (objElem.Attributes["name"] == null) continue;
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            if (objElem.Attributes["isUXField"] == null || (objElem.Attributes["isUXField"] != null && objElem.Attributes["isUXField"].Value != "true"))
                            {
                                XmlElement objElemTemp = p_objXMLDocument.CreateElement(objForm.Name + "option");
                                objElemTemp.SetAttribute("value", objBaseElem.GetAttribute("type"));
                                objElemTemp.InnerText = GetFieldTitle(objElem);
                                objForm.AppendChild(objElemTemp);
                                break;

                            }
                        }
                    }
                }

				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout"); 
				objForm.SetAttribute("value","1");
                objForm.InnerText = "true";
				if (ShowButtonsOnTop(objXMLForm))
				{
					objForm.InnerText="1";
				}
				else
				{
					objForm.InnerText="0";
				}
				if (bAdt)
				{
					objForm = (XmlElement) objXMLForm.GetElementsByTagName("form").Item(0);
					if (objForm.GetAttribute("goto")!=null)
					{
						sChecked=objForm.GetAttribute("goto");
					}
					objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdmTracGoButton"); 
					objForm.SetAttribute("value","1");
					objForm.SetAttribute("visible","1");
					objForm.InnerText=sChecked;	
				}

				objForm = (XmlElement) objXMLForm.GetElementsByTagName("form").Item(0);
				if (objForm.GetAttribute("readonly")!=null)
					sChecked=objForm.GetAttribute("readonly");
				objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnlyForm"); 
				objForm.SetAttribute("value","1");
				objForm.InnerText=sChecked;
               
                sChecked = "false";
                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("LayOut") != null)
                    sChecked = objForm.GetAttribute("LayOut");

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;
              
                objXMLTempEle = p_objXMLDocument.CreateElement("BaseViewReadOnly");
                objXMLTempEle.SetAttribute("value", "1");                
                objXMLTempEle.InnerText = sBaseViewReadOnly.ToString();                
                XmlNode rootNode = p_objXMLDocument.DocumentElement;
                rootNode.InsertAfter(objXMLTempEle, rootNode.LastChild);                
                
				return p_objXMLDocument;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("PVFormEdit.Get.Error", m_iClientId),p_objEx); 
			}
			finally
			{
				if(objReader != null)
				{
					if (!objReader.IsClosed)
					{
						objReader.Close();                        
					}
                    objReader.Dispose();					
				}
				objSelectElement=null;
				sbSql=null;
				objNode=null;
				objNodeList=null;
                objBaseNodeList = null;
				objXMLlstFields=null;
				objXMLForm=null;
				objForm=null;
				objXMLSysRequired=null;
				objXMLSysRequiredHidden=null;
                objLOBSettings = null;
			}
		}

        public XmlDocument GetUX(XmlDocument p_objXMLDocument)
        {
            DbReader objReader = null;
            XmlElement objSelectElement = null;
            StringBuilder sbSql = null;
            string sViewId = "";
            string sFormName = "";
            string sXml = "";
            string sChecked = "";
            string sPVTitle = "";
            XmlNode objNode = null;
            XmlNodeList objNodeList = null;

            XmlNodeList objBaseNodeList = null;
            XmlDocument objXMLlstFields = null;
            XmlDocument objXMLForm = null;
            XmlElement objForm = null;
            XmlNodeList objXMLSysRequired = null;
            XmlNodeList objXMLSysRequiredHidden = null;
            XmlNodeList objXMLPVTitle = null;
            bool bAdt = false;
            string sReset = "";
            XmlElement objXMLTempEle = null;
            bool bIgnoreScripting = false;
            XmlElement objIgnoreScripting = null;
            string sExtendedFormsList = string.Empty;
            XmlAttribute objAttribute = null;
            LobSettings objLOBSettings = null;
            ColLobSettings objColLOBSettings = null;
            SysSettings objSys = null;
            XmlNode oClaimDepartment = null; 
            bool sBaseViewReadOnly = false;
            try
            {
                objSys = new SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings); 
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/Reset");
                if (objSelectElement != null)
                {
                    sReset = objSelectElement.InnerText;
                }

                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");

                sbSql = new StringBuilder();
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName");

                sFormName = objSelectElement.InnerText.Replace("%", "|");

                if (sFormName.Trim() == "")
                    return null;

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVList/RowId");
                sViewId = objSelectElement.InnerText;
                p_PageId = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", sFormName.ToLower().Substring(0, sFormName.ToLower().IndexOf(".xml")) + ".aspx")));
                p_LangCode = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT  LANGUAGE_CODE FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", sViewId, s_DataSourceId)));

                if (string.IsNullOrEmpty(p_PageId)) { p_PageId = "0"; }
                if (string.IsNullOrEmpty(p_LangCode)) { p_LangCode = "1033"; }

                strDictResourceValues = new Dictionary<string, string>();
                sbSql.Length = 0;
                sbSql = sbSql.AppendFormat("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", p_PageId, p_LangCode);
                objReader = DbFactory.ExecuteReader(m_netViewFormsConnString, sbSql.ToString());
                while (objReader.Read())
                {
                    strDictResourceValues.Add(objReader.GetString(0), objReader.GetString(1));
                }
                objReader.Close();
                sbSql.Length = 0;

                sbSql.Append("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID ="
                    + sViewId
                    + " AND LOWER(FORM_NAME)='"
                    + sFormName.ToLower()
                    + "' AND DATA_SOURCE_ID='"
                    + s_DataSourceId
                    + "'");

                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                if (objReader.Read())
                {
                    sXml = Conversion.ConvertObjToStr(objReader.GetValue("UX_VIEW_XML"));
                }
                objReader.Dispose();

                objReader = DbFactory.GetDbReader(m_netViewFormsConnString,
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        , s_DataSourceId
                        , "'"));

                sbSql.Length = 0;
                while (objReader.Read())
                {
                    sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                    sbSql.Append("|");
                }
                sExtendedFormsList = "|" + sbSql.ToString();
                objReader.Dispose();


                if (sXml.Trim() == "" || (sReset == "1"))
                {
                    sbSql.Length = 0;
                    if (sFormName.StartsWith("admintracking|"))

                        sbSql.Append("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID=0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                    else
                    {
                        int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                        ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                        : Constants.Views.BASE_VIEWID;
                        sbSql.Append(String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId, sFormName.ToLower()
                            , s_DataSourceId));
                    }
                    objXMLForm = new XmlDocument();
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]);
                        objXMLForm.LoadXml(sXml);
                    }
                    objReader.Dispose();
                    if ((sReset == "1") && (sFormName.StartsWith("admintracking|")))
                        objXMLForm = GetDefaultAdmView(sFormName);
                }
                else
                {
                    objXMLForm = new XmlDocument();
                    objXMLForm.LoadXml(sXml);
                }

                objXMLlstFields = new XmlDocument();

                if (sFormName.StartsWith("admintracking|"))
                {
                    objXMLlstFields = GetDefaultAdmUXView(sFormName);

                    XmlNode objTempNode = null;
                    XmlAttribute objAttr = null;
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='recordid']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='btnGoTo']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }

                }
                else
                {

                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , sFormName.ToLower()
                            , s_DataSourceId)));
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]);
                        objXMLlstFields.LoadXml(sXml);


                        objForm = (XmlElement)objXMLlstFields.GetElementsByTagName("form").Item(0);
                        if ((objForm.Attributes["readonly"] != null) && (objForm.GetAttribute("readonly") == "true"))
                            sBaseViewReadOnly = true;

                        if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                            bIgnoreScripting = true;


                        if (!bIgnoreScripting)
                            UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys); 
                        else
                            UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);

                    }
                }
                objReader.Dispose();


                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
                {
                    XmlNode oCM;
                    bool bUnitStat = objSys.UnitStat == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();
                    if (!bUnitStat)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='unitstat']");
                        if (oCM != null)
                        {
                            oCM.ParentNode.RemoveChild(oCM);
                        }
                    }
                }


                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
                {
                    XmlNode oCM;
                    bool bCaseMgt = objSys.CaseMgmtFlag == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();
                    if (bCaseMgt)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null)
                        {
                            oCM.ParentNode.RemoveChild(oCM);
                        }

                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                    else
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                }

                else if (sFormName == "claimpc.xml")
                {
                    bool bFilterPropertyForPolicy = false;
                    objColLOBSettings = new ColLobSettings(m_sConnString, m_iClientId);

                    objLOBSettings = objColLOBSettings[845];
                    bFilterPropertyForPolicy = objLOBSettings.IsPolicyFilter;

                    if (bFilterPropertyForPolicy)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='primarypolicyid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("mandatory");
                            objAttribute.InnerText = "true";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }

                if (sFormName == "entitymaint.xml")
                {
                    if (objSys.UseEntityRole)
                    {
                        XmlNode oCM = objXMLlstFields.SelectSingleNode("//control[@name='lastname']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                    else
                    {
                        XmlNode oCM = objXMLlstFields.SelectSingleNode("//control[@name='erlastname']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                }

                if (sFormName == "event.xml" || sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimwc.xml" || sFormName == "claimdi.xml" || sFormName == "claimwcd.xml" || sFormName == "claimvad.xml" || sFormName == "claimgcd.xml" || sFormName == "claimhc.xml")
                {

                    if (objSys.AutoPopulateDpt != -1)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLForm.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }

                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }

                if (sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimvad.xml" || sFormName == "claimgcd.xml")
                {
                    if (sFormName == "funds.xml" && !objSys.RMXLSSEnable)
                    {
                        objNode = objXMLForm.SelectSingleNode("//group[@name='lssfundsinfo']");
                        if (objNode != null)
                        {
                            objNode.ParentNode.RemoveChild(objNode);
                        }
                    }
                }

                if (!CommonFunctions.CheckFinancialKeySetupForCarrier(m_sConnString, sFormName))
                {

                    objNode = objXMLlstFields.SelectSingleNode("//control[@name='policyLOBCode']");
                    if (objNode != null && !object.ReferenceEquals(objNode.Attributes["required"], null))
                    {
                        objAttribute = objNode.Attributes["required"];
                        objAttribute.InnerText = "no";
                    }

                    objNode = objXMLForm.SelectSingleNode("//control[@name='policyLOBCode']");
                    if (objNode != null && !object.ReferenceEquals(objNode.Attributes["required"], null))
                    {
                        objAttribute = objNode.Attributes["required"];
                        objAttribute.InnerText = "no";
                    }
                }
                if (!((XmlElement)objXMLForm.SelectSingleNode("//form")).HasAttribute("modifiedinux"))
                {
                    foreach (string fieldName in this.RequiredOnlyInPowerViewControls)
                    {
                        XmlElement element = (XmlElement)objXMLForm.SelectSingleNode("//control[@name='" + fieldName + "']");
                        if (element != null && !element.GetAttribute("required").Equals("yes"))
                        {
                            element.SetAttribute("required", "yes");
                        }
                    }
                }

                string sElementValue = "";
                objXMLSysRequired = objXMLlstFields.SelectNodes("//control[@required='yes']");
                objXMLSysRequiredHidden = objXMLForm.SelectNodes("//control[@type='hidden']");
                objXMLPVTitle = objXMLForm.SelectNodes("//control[@pvtitle != '']");

                if (objXMLPVTitle != null)
                {
                    foreach (XmlElement objElem in objXMLPVTitle)
                    {
                        if (objElem.ParentNode.Attributes.GetNamedItem("type") != null)
                        {
                            if (objElem.ParentNode.Attributes.GetNamedItem("type").Value == "controlgroup")
                                sPVTitle += "+" + objElem.GetAttribute("name") + ",";
                            else
                                sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                        else
                        {
                            sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                    }

                    if (objSelectElement != null)
                        objSelectElement.SetAttribute("value", sPVTitle);
                }


                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//sysrequired");
                if (objSelectElement != null)
                {
                    foreach (XmlElement objElem in objXMLSysRequired)
                        sElementValue += objElem.GetAttribute("name") + ",";
                    foreach (XmlElement objElem in objXMLSysRequiredHidden)
                        sElementValue += objElem.GetAttribute("name") + ",";
                }
                objSelectElement.SetAttribute("value", sElementValue);
                objSelectElement.InnerText = sElementValue;

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsBaseEditAllow");

                if (objSelectElement != null)
                {
                    var BaseEditAllow = objSys.PowerViewReadOnly;
                    objSelectElement.SetAttribute("value", BaseEditAllow.ToString());
                    objSelectElement.InnerText = BaseEditAllow.ToString();
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormFields");
                objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);

                if (sFormName.Equals("claimgc.xml") || sFormName.Equals("claimpc.xml") || sFormName.Equals("claimva.xml") || sFormName.Equals("claimwc.xml") || sFormName.Equals("claimhc.xml")) //RMA-7803
                {
                    if (objSys.UseInsuredClaimDept != -1)
                    {
                        oClaimDepartment = objNode.SelectSingleNode("//control[@name='clm_insdepteid']");
                        if (oClaimDepartment != null)
                            oClaimDepartment.ParentNode.RemoveChild(oClaimDepartment);
                    }
                }

                if (sFormName.Equals("reservecurrent.xml") || sFormName.Equals("funds.xml"))
                {
                    if (objXMLForm.SelectNodes("//toolbar/button[@type='save']").Count > 1)
                    {
                        XmlElement secondSave = objXMLForm.SelectNodes("//toolbar/button[@type='save']").Cast<XmlElement>().LastOrDefault();
                        if (!ReferenceEquals(secondSave, null))
                        {
                            secondSave.SetAttribute("type", "saveandexit");
                        }
                    }
                }

                if (objSys.UseEntityRole)
                {
                    RemoveTbnodes(sFormName, objNode); //rkatyal4: Refactored

                    #region Employee.xml
                    if (sFormName.Equals("employee.xml"))
                    {
                        XmlNode ENode = objNode.SelectSingleNode("//group[@name='employee']");
                        string[] Enodes = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber" };
                        EditDropdownField(Enodes, ENode);

                        XmlNode EInfNode = objNode.SelectSingleNode("//group[@name='employeeinfo']");
                        string[] EInfNodes = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                        EditDropdownField(EInfNodes, EInfNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Driver.xml
                    if (sFormName.Equals("driver.xml"))
                    {
                        XmlNode PNode = objNode.SelectSingleNode("//group[@name='Driverinfo']");
                        string[] nodes = { "entitytableid", "maritalstatcode", "LicenceDate", "DriversLicNo" };
                        EditDropdownField(nodes, PNode);
                    }
                    #endregion

                    #region Staff.xml
                    if (sFormName.Equals("staff.xml"))
                    {
                        XmlNode StfNode = objNode.SelectSingleNode("//group[@name='staff']");
                        string[] StfNodes = { "medstaffnumber", "beepernumber", "cellularnumber", "emergencycontact", "phone1", "phone2" };
                        EditDropdownField(StfNodes, StfNode);

                        XmlNode PinfoNode = objNode.SelectSingleNode("//group[@name='staffinfo']");
                        string[] PinfoNodes = { "primarypolicyid", "maritalstatcode", "hiredate", "licencenumber", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "homestateid", "homezipcode", "licenceissuedate", "licencestateid", "licenceexpirydate", "licencedeaexpdate", "licencedeanumber" };
                        EditDropdownField(PinfoNodes, PinfoNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Patient.xml
                    if (sFormName.Equals("patient.xml"))
                    {
                        XmlNode PNode = objNode.SelectSingleNode("//group[@name='patient']");
                        string[] PNodes = { "patphone1", "patphone2", "patmaritalstatcode" };
                        EditDropdownField(PNodes, PNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion

                    #region Physician.xml
                    if (sFormName.Equals("physician.xml"))
                    {
                        XmlNode PhyNode = objNode.SelectSingleNode("//group[@name='physician']");
                        string[] PhyNodes = { "physiciannumber", "medstaffnumber", "phone1", "phone2", "beepernumber", "cellularnumber", "emergencycontact" };
                        EditDropdownField(PhyNodes, PhyNode);

                        XmlNode PhInfNode = objNode.SelectSingleNode("//group[@name='physicianinfo']");
                        string[] PhInfNodes = { "medicarenumber", "primaryspecialty", "subspecialtylist", "maritalstatcode", "mailingaddr1", "mailingcity", "mailingaddr2", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "mailingstateid", "homestateid", "mailingzipcode", "homezipcode", "primarypolicyid" };
                        EditDropdownField(PhInfNodes, PhInfNode);


                        XmlNode StaffInfNode = objNode.SelectSingleNode("//group[@name='staffinfo']");
                        int StfInfnChildIndx = 0;

                        foreach (XmlNode RemNode in StaffInfNode.ChildNodes)
                        {
                            if (RemNode.NodeType.Equals(XmlNodeType.Comment))
                                continue;
                            else if (RemNode.NodeType.Equals(XmlNodeType.Element))
                            {
                                int RemChildCount = RemNode.ChildNodes.Count;
                                int RemChildIndex = 0;
                                for (int i = 0; i < RemChildCount; i++)
                                {
                                    XmlNode xNode = RemNode.ChildNodes[RemChildIndex];
                                    if (xNode.NodeType.Equals(XmlNodeType.Comment))
                                    {
                                        RemChildIndex++;
                                        continue;
                                    }
                                    else if (xNode.NodeType.Equals(XmlNodeType.Element))
                                    {
                                        if (xNode.Attributes["name"].Value == "npinumber")
                                        {
                                            RemNode.RemoveChild(RemNode.ChildNodes[RemChildIndex]);
                                        }
                                        else
                                        {
                                            RemChildIndex++;
                                            continue;
                                        }
                                    }
                                }
                            }
                            StfInfnChildIndx++;
                        }

                        XmlNode EduNode = objNode.SelectSingleNode("//group[@name='education']");
                        string[] EduNodes = { "conteducation", "membership", "teachingexp" };
                        EditDropdownField(EduNodes, EduNode);

                        XmlNode addinfoNode = objNode.SelectSingleNode("//group[@name='addressesinfo']");
                        addinfoNode.ParentNode.RemoveChild(addinfoNode);

                        XmlNode PEntinfoNode = objNode.SelectSingleNode("//group[@name='entityidtypeinfo']");
                        PEntinfoNode.ParentNode.RemoveChild(PEntinfoNode);
                    }
                    #endregion
                }

                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        if (((XmlElement)objElem).GetAttribute("required") != null)
                                        {
                                            if (((XmlElement)objElem).GetAttribute("required").ToLower() != "yes")
                                            {
                                                WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                        // Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }

                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[*** Add New Group Caption ***]";
                objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[MS* Add New Message *MS]";
                objForm.AppendChild(objXMLTempEle);

                 
                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[HS* New Space *HS]";
                objForm.AppendChild(objXMLTempEle);
                
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormList");
                
                if (sReset == "1")
                {
                    objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                }
                else
                {
                    objNode = objXMLForm.GetElementsByTagName("form").Item(0);
                }
                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        WriteFieldOption((XmlElement)objElem, objForm, p_objXMLDocument);
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        
                                        if (objSys.UseEntityRole)
                                        {
                                            #region Employee Field List
                                            if (sFormName.Equals("employee.xml"))
                                            {
                                                if (objElem.Attributes["name"].Value == "employee")
                                                {
                                                    string[] fieldList = { "employeenumber", "phone1", "phone2", "maritalstatcode", "feinnumber" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "employeeinfo")
                                                {
                                                    string[] fieldList = { "emailtypecode", "emailaddress", "costcentercode", "hdDttmRcdAdded", "hdDttmRcdLastUpd", "hdupdatedbyuser", "hdaddedbyuser" };
                                                    EditFieldList(fieldList, objElem);
                                                }
                                                if (objElem.Attributes["name"].Value == "addressesinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                                if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                            }
                                            #endregion

                                            #region Driver Field list
                                            if (sFormName.Equals("driver.xml"))
                                            {
                                                string[] fieldList = { "entitytableid", "maritalstatcode", "DriversLicNo", "LicenceDate" };
                                                EditFieldList(fieldList, objElem);
                                            }
                                            #endregion

                                            #region staff Field list
                                            if (sFormName.Equals("staff.xml"))
                                            {
                                                if (objElem.Attributes["name"].Value == "staff")
                                                {
                                                    string[] fieldList = { "medstaffnumber", "beepernumber", "cellularnumber", "emergencycontact", "phone1", "phone2" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "staffinfo")
                                                {
                                                    string[] fieldList = { "primarypolicyid", "maritalstatcode", "hiredate", "licencenumber", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "homestateid", "homezipcode", "licenceissuedate", "licencestateid", "licenceexpirydate", "licencedeaexpdate", "licencedeanumber" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "addressesinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                                if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                            }
                                            #endregion

                                            #region Patient Field List
                                            if (sFormName.Equals("patient.xml"))
                                            {
                                                if (objElem.Attributes["name"].Value == "patient")
                                                    foreach (XmlNode Xpnode in objElem)
                                                    {
                                                        string[] fieldList = { "patphone1", "patphone2", "patmaritalstatcode" };
                                                        EditFieldList(fieldList, objElem);
                                                    }

                                                if (objElem.Attributes["name"].Value == "addressesinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                                if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                            }
                                            #endregion

                                            #region Physician Field List
                                            if (sFormName.Equals("physician.xml"))
                                            {
                                                if (objElem.Attributes["name"].Value == "physician")
                                                {
                                                    string[] fieldList = { "physiciannumber", "medstaffnumber", "phone1", "phone2", "beepernumber", "cellularnumber", "emergencycontact" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "physicianinfo")
                                                {
                                                    string[] fieldList = { "medicarenumber", "primaryspecialty", "subspecialtylist", "maritalstatcode", "mailingaddr1", "mailingcity", "mailingaddr2", "homeaddr1", "homeaddr2", "homeaddr3", "homeaddr4", "homecity", "mailingstateid", "homestateid", "mailingzipcode", "homezipcode", "primarypolicyid" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "staffinfo")
                                                    foreach (XmlNode Xpnode in objElem)
                                                    {
                                                        if (Xpnode.NodeType.Equals(XmlNodeType.Comment))
                                                            continue;
                                                        else if (Xpnode.NodeType.Equals(XmlNodeType.Element))
                                                        {
                                                            int XpChildCount = Xpnode.ChildNodes.Count;
                                                            int XpChildIndex = 0;
                                                            for (int i = 0; i < XpChildCount; i++)
                                                            {
                                                                XmlNode xNode = Xpnode.ChildNodes[XpChildIndex];
                                                                if (xNode.NodeType.Equals(XmlNodeType.Comment))
                                                                {
                                                                    XpChildIndex++;
                                                                    continue;
                                                                }
                                                                else if (xNode.NodeType.Equals(XmlNodeType.Element))
                                                                {
                                                                    if (xNode.Attributes["name"].Value == "npinumber")
                                                                    {
                                                                        Xpnode.RemoveChild(Xpnode.ChildNodes[XpChildIndex]);
                                                                    }
                                                                    else
                                                                    {
                                                                        XpChildIndex++;
                                                                        continue;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }

                                                if (objElem.Attributes["name"].Value == "education")
                                                {
                                                    string[] fieldList = { "conteducation", "membership", "teachingexp" };
                                                    EditFieldList(fieldList, objElem);
                                                }

                                                if (objElem.Attributes["name"].Value == "addressesinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                                if (objElem.Attributes["name"].Value == "entityidtypeinfo")
                                                {
                                                    objElem.InnerXml.Remove(0);
                                                }
                                            }
                                            #endregion
                                        }
                                       
                                        WriteFieldOption((XmlElement)objElem, objForm, p_objXMLDocument);
                                        // Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOption((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else if (objGroupChildNode.Name.ToLower() == "message")
                                            {
                                                WriteFieldOption((XmlElement)objGroupChildNode, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objBaseNodeList = objXMLlstFields.SelectNodes("form/buttonscript|form/button");
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonList");

                objNodeList = objXMLForm.SelectNodes("form/buttonscript|form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {

                        if (objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            WriteFieldOption(objElem, objForm, p_objXMLDocument);
                            break;
                        }
                    }
                }


                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarButtons");
                objBaseNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objBaseNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {

                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objElem.Attributes["type"].Value == objBaseElem.Attributes["type"].Value)
                        {                           
                            WriteFieldOption(objElem, objForm, p_objXMLDocument);
                            break;
                        }
                    }
                }


                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {

                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            XmlElement objElemTemp = p_objXMLDocument.CreateElement(objForm.Name + "option");
                            objElemTemp.SetAttribute("value", objBaseElem.GetAttribute("type"));
                            objElemTemp.InnerText = GetFieldTitle(objElem);
                            objForm.AppendChild(objElemTemp);
                            break;
                        }
                    }

                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/button");
                objBaseNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    if (objElem.Attributes["name"] == null) continue;
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objBaseElem.Attributes["name"] == null) continue;
                        if (objElem.Attributes["name"].Value == objBaseElem.Attributes["name"].Value)
                        {
                            XmlElement objElemTemp = p_objXMLDocument.CreateElement(objForm.Name + "option");
                            objElemTemp.SetAttribute("value", objBaseElem.GetAttribute("type"));
                            objElemTemp.InnerText = GetFieldTitle(objElem);
                            objForm.AppendChild(objElemTemp);
                            break;

                        }
                    }
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = "true";
                if (ShowButtonsOnTop(objXMLForm))
                {
                    objForm.InnerText = "1";
                }
                else
                {
                    objForm.InnerText = "0";
                }
                if (bAdt)
                {
                    objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                    if (objForm.GetAttribute("goto") != null)
                    {
                        sChecked = objForm.GetAttribute("goto");
                    }
                    objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdmTracGoButton");
                    objForm.SetAttribute("value", "1");
                    objForm.SetAttribute("visible", "1");
                    objForm.InnerText = sChecked;
                }

                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("readonly") != null)
                    sChecked = objForm.GetAttribute("readonly");
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnlyForm");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;

                sChecked = "false";
                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("LayOut") != null)
                    sChecked = objForm.GetAttribute("LayOut");

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;

                objXMLTempEle = p_objXMLDocument.CreateElement("BaseViewReadOnly");
                objXMLTempEle.SetAttribute("value", "1");
                objXMLTempEle.InnerText = sBaseViewReadOnly.ToString();
                XmlNode rootNode = p_objXMLDocument.DocumentElement;
                rootNode.InsertAfter(objXMLTempEle, rootNode.LastChild);

                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVFormEdit.Get.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
                objSelectElement = null;
                sbSql = null;
                objNode = null;
                objNodeList = null;
                objBaseNodeList = null;
                objXMLlstFields = null;
                objXMLForm = null;
                objForm = null;
                objXMLSysRequired = null;
                objXMLSysRequiredHidden = null;
                objLOBSettings = null;
            }
        }

        private void RemoveTbnodes(string sFormName, XmlNode objNode)
        {
            if (sFormName.Equals("driver.xml") || sFormName.Equals("staff.xml") || sFormName.Equals("patient.xml") || sFormName.Equals("physician.xml"))
            {
                string[] nodes = { "lookup", "attach", "diary", "withholding", "BankingInfo" };
                foreach (string node in nodes)
                {
                    XmlNode RemNode = objNode.SelectSingleNode("//button[@type='" + node + "']");
                    RemNode.ParentNode.RemoveChild(RemNode);
                }
            }
            else if (sFormName.Equals("employee.xml"))
            {
                string[] nodes = { "lookup", "attach", "diary", "comments", "withholding", "BankingInfo" };
                foreach (string node in nodes)
                {
                    XmlNode RemNode = objNode.SelectSingleNode("//button[@type='" + node + "']");
                    RemNode.ParentNode.RemoveChild(RemNode);
                }
            }
        }

        private void EditDropdownField(string[] nodes, XmlNode PNode)
        {
            int PnChildIndx = 0;

            foreach (XmlNode RemNode in PNode.ChildNodes)
            {
                if (RemNode.NodeType.Equals(XmlNodeType.Comment))
                    continue;
                else if (RemNode.NodeType.Equals(XmlNodeType.Element))
                {
                    int RemChildCount = RemNode.ChildNodes.Count;
                    int RemChildIndex = 0;
                    for (int i = 0; i < RemChildCount; i++)
                    {
                        XmlNode xNode = RemNode.ChildNodes[RemChildIndex];
                        if (xNode.NodeType.Equals(XmlNodeType.Comment))
                        {
                            RemChildIndex++;
                            continue;
                        }
                        else if (xNode.NodeType.Equals(XmlNodeType.Element))
                        {
                          
                            if (nodes.Contains<string>(xNode.Attributes["name"].Value))
                            {
                                RemChildIndex++;
                                continue;
                            }
                            else
                            {
                                RemNode.RemoveChild(RemNode.ChildNodes[RemChildIndex]);
                            }
                        }
                    }
                }
                PnChildIndx++;
            }
        }

        private void EditFieldList(string[] nodes, XmlNode objElem)
        {
            foreach (XmlNode Xpnode in objElem)
            {
                if (Xpnode.NodeType.Equals(XmlNodeType.Comment))
                    continue;
                else if (Xpnode.NodeType.Equals(XmlNodeType.Element))
                {
                    int XpChildCount = Xpnode.ChildNodes.Count;
                    int XpChildIndex = 0;
                    for (int i = 0; i < XpChildCount; i++)
                    {
                        XmlNode xNode = Xpnode.ChildNodes[XpChildIndex];
                        if (xNode.NodeType.Equals(XmlNodeType.Comment))
                        {
                            XpChildIndex++;
                            continue;
                        }
                        else if (xNode.NodeType.Equals(XmlNodeType.Element))
                        {
                            if (nodes.Contains<string>(xNode.Attributes["name"].Value))
                            {
                                XpChildIndex++;
                                continue;
                            }
                            else
                            {
                                Xpnode.RemoveChild(Xpnode.ChildNodes[XpChildIndex]);
                            }
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// GetNew
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <returns></returns>
        public XmlDocument GetNew(XmlDocument p_objXMLDocument)
        {
            DbReader objReader = null;
            XmlElement objSelectElement = null;
            StringBuilder sbSql = null;
            string sViewId = "";
            string sFormName = "";
            string sXml = "";
            string sChecked = "";
            string sPVTitle = "";
            XmlNode objNode = null;
            XmlNodeList objNodeList = null;
            XmlNodeList objBaseNodeList = null;
            XmlDocument objXMLlstFields = null;
            XmlDocument objXMLForm = null;
            XmlElement objForm = null;
            XmlNodeList objXMLSysRequired = null;
            XmlNodeList objXMLSysRequiredHidden = null;
            XmlNodeList objXMLPVTitle = null;
            bool bAdt = false;
            string sReset = "";
            XmlElement objXMLTempEle = null;
            bool bIgnoreScripting = false;

            XmlElement objIgnoreScripting = null;

            string sExtendedFormsList = string.Empty;
            XmlAttribute objAttribute = null;
            LobSettings objLOBSettings = null;
            ColLobSettings objColLOBSettings = null;
            SysSettings objSys = null;

            try
            {
                objSys = new SysSettings(m_sConnString,m_iClientId, configKeys, connectionStrings);

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/Reset");
                if (objSelectElement != null)
                {
                    sReset = objSelectElement.InnerText;
                }

                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");

                sbSql = new StringBuilder();
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName");

                sFormName = objSelectElement.InnerText.Replace("%", "|");

                if (sFormName.Trim() == "")
                    return null;

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVList/RowId");
                sViewId = objSelectElement.InnerText;
                p_PageId = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", sFormName.ToLower().Substring(0, sFormName.ToLower().IndexOf(".xml")) + ".aspx")));
                p_LangCode = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT  LANGUAGE_CODE FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", sViewId, s_DataSourceId)));
               
                if (string.IsNullOrEmpty(p_PageId)) { p_PageId = "0"; }
                if (string.IsNullOrEmpty(p_LangCode)) { p_LangCode = "1033"; }
               
                strDictResourceValues = new Dictionary<string, string>();
                sbSql.Length = 0;
                sbSql = sbSql.AppendFormat("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", p_PageId, p_LangCode);
                objReader = DbFactory.ExecuteReader(m_netViewFormsConnString, sbSql.ToString());
                while (objReader.Read())
                {
                    strDictResourceValues.Add(objReader.GetString(0), objReader.GetString(1));
                }
                objReader.Close();
              
                

                sbSql.Length = 0;
                sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID ="
                    + sViewId
                    + " AND LOWER(FORM_NAME)='"
                    + sFormName.ToLower()
                    + "' AND DATA_SOURCE_ID='"
                    + s_DataSourceId
                    + "'");
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                if (objReader.Read())
                {
                    sXml = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));

                }
                objReader.Dispose();


                objReader = DbFactory.GetDbReader(m_netViewFormsConnString,
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        , s_DataSourceId
                        , "'"));

                sbSql.Length = 0;
                while (objReader.Read())
                {
                    sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                    sbSql.Append("|");
                }
                sExtendedFormsList = "|" + sbSql.ToString();
                objReader.Dispose();

                if (sXml.Trim() == "" || (sReset == "1"))
                {
                    sbSql.Length = 0;
                    if (sFormName.StartsWith("admintracking|"))
                        sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID=0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                    else
                    {    
                        int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                        ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                        : Constants.Views.BASE_VIEWID;
                        sbSql.Append(String.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId, sFormName.ToLower()
                            , s_DataSourceId));
                    }
                    objXMLForm = new XmlDocument();
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
                        objXMLForm.LoadXml(sXml);
                    }
                    objReader.Dispose();
                    if ((sReset == "1") && (sFormName.StartsWith("admintracking|")))
                        objXMLForm = GetDefaultAdmView(sFormName);
                }
                else
                {
                    objXMLForm = new XmlDocument();
                    objXMLForm.LoadXml(sXml);
                }

                try
                {
                }
                catch { }

                objXMLlstFields = new XmlDocument();

                if (sFormName.StartsWith("admintracking|"))
                {
                    objXMLlstFields = GetDefaultAdmView(sFormName);
                    XmlNode objTempNode = null;
                    XmlAttribute objAttr = null;
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='recordid']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='btnGoTo']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                }
                else
                {
                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , sFormName.ToLower()
                            , s_DataSourceId)));
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
                        objXMLlstFields.LoadXml(sXml);

                        if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                            bIgnoreScripting = true;

                        if (!bIgnoreScripting)
                            UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);
                        else
                            UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);

                    }
                }
                objReader.Dispose();

               
                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
              
                {
                    XmlNode oCM;

                    bool bUnitStat = objSys.UnitStat == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();

                    if (!bUnitStat)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='unitstat']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }


                }

                
                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
               
                {
                    XmlNode oCM;

                    bool bCaseMgt = objSys.CaseMgmtFlag == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();

                    if (bCaseMgt)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                    else
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);

                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                }
                else if (sFormName == "claimpc.xml")
                {
                    bool bFilterPropertyForPolicy = false;
                    objColLOBSettings = new ColLobSettings(m_sConnString,m_iClientId);

                    objLOBSettings = objColLOBSettings[845];
                    bFilterPropertyForPolicy = objLOBSettings.IsPolicyFilter;

                    if (bFilterPropertyForPolicy)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='primarypolicyid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("mandatory");
                            objAttribute.InnerText = "true";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }
               
                if (sFormName == "event.xml" || sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimvad.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimdi.xml" || sFormName == "claimgcd.xml" || sFormName == "claimhc.xml")
                
                {
                    if (objSys.AutoPopulateDpt != -1)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLForm.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }

                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }
               
                if (sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimvad.xml" || sFormName == "claimhc.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimgcd.xml")
                {
                  
                }
                string sElementValue = "";
                objXMLSysRequired = objXMLlstFields.SelectNodes("//control[@required='yes']");
                objXMLSysRequiredHidden = objXMLForm.SelectNodes("//control[@type='hidden']");

                objXMLPVTitle = objXMLForm.SelectNodes("//control[@pvtitle != '']");
                if (objXMLPVTitle != null)
                {
                    foreach (XmlElement objElem in objXMLPVTitle)
                    {
                        if (objElem.ParentNode.Attributes.GetNamedItem("type") != null)
                        {
                            if (objElem.ParentNode.Attributes.GetNamedItem("type").Value == "controlgroup")
                                sPVTitle += "+" + objElem.GetAttribute("name") + ",";
                            else
                                sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                        else
                        {
                            sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                    }
                    if (objSelectElement != null)
                        objSelectElement.SetAttribute("value", sPVTitle);
                }


                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//sysrequired");
                if (objSelectElement != null)
                {
                    foreach (XmlElement objElem in objXMLSysRequired)
                        sElementValue += objElem.GetAttribute("name") + ",";
                    foreach (XmlElement objElem in objXMLSysRequiredHidden)
                        sElementValue += objElem.GetAttribute("name") + ",";
                }
                objSelectElement.SetAttribute("value", sElementValue);
                objSelectElement.InnerText = sElementValue;

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormFields");

               
                objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        if (((XmlElement)objElem).GetAttribute("required") != null)
                                        {
                                            if (((XmlElement)objElem).GetAttribute("required").ToLower() != "yes")
                                            {
                                                WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                        /*
                                         ' The XML structure is
                                                ' <group ..>
                                                '	<displaycolumn>
                                                '		<control ../>
                                                '		<control ../>
                                                '	</displaycolumn>
                                                ' </group>
                                         */
                                        //' Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }

                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[*** Add New Group Caption ***]";
                objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[MS* Add New Message *MS]";
                objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[HS* New Space *HS]";
                objForm.AppendChild(objXMLTempEle);

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormList");
                if (sReset == "1")
                {
                    objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                }
                else
                {
                    objNode = objXMLForm.GetElementsByTagName("form").Item(0);
                }
                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                        /*
                                         ' The XML structure is
                                                ' <group ..>
                                                '	<displaycolumn>
                                                '		<control ../>
                                                '		<control ../>
                                                '	</displaycolumn>
                                                ' </group>
                                         */
                                        //' Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else if (objGroupChildNode.Name.ToLower() == "message")
                                            {
                                                WriteFieldOptionNew((XmlElement)objGroupChildNode, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonList");
                objNodeList = objXMLForm.SelectNodes("form/button|form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarButtons");
                objBaseNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objBaseNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objElem.Attributes["type"].Value == objBaseElem.Attributes["type"].Value)
                        {
                            WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                            break;
                        }
                    }

                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = "true";
                if (ShowButtonsOnTop(objXMLForm))
                {
                    objForm.InnerText = "1";
                }
                else
                {
                    objForm.InnerText = "0";
                }
                if (bAdt)
                {
                    objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                    if (objForm.GetAttribute("goto") != null)
                    {
                        sChecked = objForm.GetAttribute("goto");
                    }
                    objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdmTracGoButton");
                    objForm.SetAttribute("value", "1");
                    objForm.SetAttribute("visible", "1");
                    objForm.InnerText = sChecked;
                }

                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("readonly") != null)
                    sChecked = objForm.GetAttribute("readonly");
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnlyForm");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;
                sChecked = "false";
                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("LayOut") != null)
                    sChecked = objForm.GetAttribute("LayOut");

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;
                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVFormEdit.Get.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
                objSelectElement = null;
                sbSql = null;
                objNode = null;
                objNodeList = null;
                objBaseNodeList = null;
                objXMLlstFields = null;
                objXMLForm = null;
                objForm = null;
                objXMLSysRequired = null;
                objXMLSysRequiredHidden = null;
                objLOBSettings = null;
            }
        }
        /// <summary>
        /// GetNewUX
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <returns></returns>
        public XmlDocument GetNewUX(XmlDocument p_objXMLDocument)
        {
            DbReader objReader = null;
            XmlElement objSelectElement = null;
            StringBuilder sbSql = null;
            string sViewId = "";
            string sFormName = "";
            string sXml = "";
            string sChecked = "";
            string sPVTitle = "";
            XmlNode objNode = null;
            XmlNodeList objNodeList = null;
            XmlNodeList objBaseNodeList = null;
            XmlDocument objXMLlstFields = null;
            XmlDocument objXMLForm = null;
            XmlElement objForm = null;
            XmlNodeList objXMLSysRequired = null;
            XmlNodeList objXMLSysRequiredHidden = null;
            XmlNodeList objXMLPVTitle = null;
            bool bAdt = false;
            string sReset = "";
            XmlElement objXMLTempEle = null;
            bool bIgnoreScripting = false;

            XmlElement objIgnoreScripting = null;

            string sExtendedFormsList = string.Empty;
            XmlAttribute objAttribute = null;
            LobSettings objLOBSettings = null;
            ColLobSettings objColLOBSettings = null;
            SysSettings objSys = null;

            try
            {
                objSys = new SysSettings(m_sConnString, m_iClientId, configKeys, connectionStrings);

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/Reset");
                if (objSelectElement != null)
                {
                    sReset = objSelectElement.InnerText;
                }

                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");

                sbSql = new StringBuilder();
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVFormEdit/FormName");

                sFormName = objSelectElement.InnerText.Replace("%", "|");

                if (sFormName.Trim() == "")
                    return null;

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//PVList/RowId");
                sViewId = objSelectElement.InnerText;
                p_PageId = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT PAGE_ID FROM PAGE_INFO WHERE PAGE_NAME='{0}'", sFormName.ToLower().Substring(0, sFormName.ToLower().IndexOf(".xml")) + ".aspx")));
                p_LangCode = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format("SELECT  LANGUAGE_CODE FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", sViewId, s_DataSourceId)));

                if (string.IsNullOrEmpty(p_PageId)) { p_PageId = "0"; }
                if (string.IsNullOrEmpty(p_LangCode)) { p_LangCode = "1033"; }

                strDictResourceValues = new Dictionary<string, string>();
                sbSql.Length = 0;
                sbSql = sbSql.AppendFormat("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE  PAGE_ID={0} AND LANGUAGE_ID={1} ORDER BY RESOURCE_TYPE", p_PageId, p_LangCode);
                objReader = DbFactory.ExecuteReader(m_netViewFormsConnString, sbSql.ToString());
                while (objReader.Read())
                {
                    strDictResourceValues.Add(objReader.GetString(0), objReader.GetString(1));
                }
                objReader.Close();



                sbSql.Length = 0;
                sbSql.Append("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID ="
                    + sViewId
                    + " AND LOWER(FORM_NAME)='"
                    + sFormName.ToLower()
                    + "' AND DATA_SOURCE_ID='"
                    + s_DataSourceId
                    + "'");
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                if (objReader.Read())
                {
                    sXml = Conversion.ConvertObjToStr(objReader.GetValue("UX_VIEW_XML"));

                }
                objReader.Dispose();


                objReader = DbFactory.GetDbReader(m_netViewFormsConnString,
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        , s_DataSourceId
                        , "'"));

                sbSql.Length = 0;
                while (objReader.Read())
                {
                    sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                    sbSql.Append("|");
                }
                sExtendedFormsList = "|" + sbSql.ToString();
                objReader.Dispose();

                if (sXml.Trim() == "" || (sReset == "1"))
                {
                    sbSql.Length = 0;
                    if (sFormName.StartsWith("admintracking|"))
                        sbSql.Append("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID=0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                    else
                    {
                        int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                        ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                        : Constants.Views.BASE_VIEWID;
                        sbSql.Append(String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId, sFormName.ToLower()
                            , s_DataSourceId));
                    }
                    objXMLForm = new XmlDocument();
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]);
                        objXMLForm.LoadXml(sXml);
                    }
                    objReader.Dispose();
                    if ((sReset == "1") && (sFormName.StartsWith("admintracking|")))
                        objXMLForm = GetDefaultAdmView(sFormName);
                }
                else
                {
                    objXMLForm = new XmlDocument();
                    objXMLForm.LoadXml(sXml);
                }

                try
                {
                }
                catch { }

                objXMLlstFields = new XmlDocument();

                if (sFormName.StartsWith("admintracking|"))
                {
                    objXMLlstFields = GetDefaultAdmView(sFormName);
                    XmlNode objTempNode = null;
                    XmlAttribute objAttr = null;
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='recordid']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                    objTempNode = objXMLForm.SelectSingleNode("//control[@name='btnGoTo']");
                    if (objTempNode != null)
                    {
                        objAttr = objXMLForm.CreateAttribute("mandatory");
                        objAttr.InnerText = "true";
                        objTempNode.Attributes.Append(objAttr);
                    }
                }
                else
                {
                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), "|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , sFormName.ToLower()
                            , s_DataSourceId)));
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader["UX_VIEW_XML"]);
                        objXMLlstFields.LoadXml(sXml);

                        if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                            bIgnoreScripting = true;

                        if (!bIgnoreScripting)
                            UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);
                        else
                            UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);

                    }
                }
                objReader.Dispose();


                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
                {
                    XmlNode oCM;

                    bool bUnitStat = objSys.UnitStat == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();

                    if (!bUnitStat)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='unitstat']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }


                }


                if (sFormName == "claimwc.xml" || sFormName == "claimwcd.xml")
                {
                    XmlNode oCM;

                    bool bCaseMgt = objSys.CaseMgmtFlag == -1 ? true : false;
                    objReader.Close();
                    objReader.Dispose();

                    if (bCaseMgt)
                    {
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfowocasemgmt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                    else
                    {
                        
                        oCM = objXMLForm.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLForm.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);

                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='casemgt']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employmentinfo']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='empworkdaystarttime']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//group[@name='employeeeventdetail']//control[@name='empregularjobflag']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emplostconsciousness']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposharecordable']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                        oCM = objXMLlstFields.SelectSingleNode("//control[@name='emposhaaccdesc']");
                        if (oCM != null) oCM.ParentNode.RemoveChild(oCM);
                    }
                }
                else if (sFormName == "claimpc.xml")
                {
                    bool bFilterPropertyForPolicy = false;
                    objColLOBSettings = new ColLobSettings(m_sConnString, m_iClientId);

                    objLOBSettings = objColLOBSettings[845];
                    bFilterPropertyForPolicy = objLOBSettings.IsPolicyFilter;

                    if (bFilterPropertyForPolicy)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='primarypolicyid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("mandatory");
                            objAttribute.InnerText = "true";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }


                if (sFormName == "event.xml" || sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimvad.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimdi.xml" || sFormName == "claimgcd.xml" || sFormName == "claimhc.xml")
                
                {
                    if (objSys.AutoPopulateDpt != -1)
                    {
                        objNode = objXMLForm.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLForm.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLForm.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }

                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                        objNode = objXMLlstFields.SelectSingleNode("//control[@name='ev_depteid']");
                        if (objNode != null)
                        {
                            objAttribute = objXMLlstFields.CreateAttribute("required");
                            objAttribute.InnerText = "yes";
                            objNode.Attributes.Append(objAttribute);
                        }
                    }
                }

                if (sFormName == "claimgc.xml" || sFormName == "claimpc.xml" || sFormName == "claimva.xml" || sFormName == "claimvad.xml" || sFormName == "claimhc.xml" || sFormName == "claimwc.xml" || sFormName == "claimwcd.xml" || sFormName == "claimgcd.xml")
                
                {

                }
                string sElementValue = "";
                objXMLSysRequired = objXMLlstFields.SelectNodes("//control[@required='yes']");
                objXMLSysRequiredHidden = objXMLForm.SelectNodes("//control[@type='hidden']");

                objXMLPVTitle = objXMLForm.SelectNodes("//control[@pvtitle != '']");
                if (objXMLPVTitle != null)
                {
                    foreach (XmlElement objElem in objXMLPVTitle)
                    {
                        if (objElem.ParentNode.Attributes.GetNamedItem("type") != null)
                        {
                            if (objElem.ParentNode.Attributes.GetNamedItem("type").Value == "controlgroup")
                                sPVTitle += "+" + objElem.GetAttribute("name") + ",";
                            else
                                sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                        else
                        {
                            sPVTitle += objElem.GetAttribute("name") + ",";
                        }
                    }
                    if (objSelectElement != null)
                        objSelectElement.SetAttribute("value", sPVTitle);
                }


                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//sysrequired");
                if (objSelectElement != null)
                {
                    foreach (XmlElement objElem in objXMLSysRequired)
                        sElementValue += objElem.GetAttribute("name") + ",";
                    foreach (XmlElement objElem in objXMLSysRequiredHidden)
                        sElementValue += objElem.GetAttribute("name") + ",";
                }
                objSelectElement.SetAttribute("value", sElementValue);
                objSelectElement.InnerText = sElementValue;

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormFields");


                objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);

                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        if (((XmlElement)objElem).GetAttribute("required") != null)
                                        {
                                            if (((XmlElement)objElem).GetAttribute("required").ToLower() != "yes")
                                            {
                                                WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                        /*
                                         ' The XML structure is
                                                ' <group ..>
                                                '	<displaycolumn>
                                                '		<control ../>
                                                '		<control ../>
                                                '	</displaycolumn>
                                                ' </group>
                                         */
                                        //' Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }

                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[*** Add New Group Caption ***]";
                objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[MS* Add New Message *MS]";
                objForm.AppendChild(objXMLTempEle);

                objXMLTempEle = p_objXMLDocument.CreateElement("FormFieldsoption");
                objXMLTempEle.SetAttribute("value", "newgroupcaption");
                objXMLTempEle.InnerText = "[HS* New Space *HS]";
                objForm.AppendChild(objXMLTempEle);

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormList");
                if (sReset == "1")
                {
                    objNode = objXMLlstFields.GetElementsByTagName("form").Item(0);
                }
                else
                {
                    objNode = objXMLForm.GetElementsByTagName("form").Item(0);
                }
                foreach (XmlNode objElem in objNode.ChildNodes)
                {
                    if (objElem.NodeType == XmlNodeType.Element)// NODE_ELEMENT=1
                    {
                        if (((XmlElement)objElem).GetAttribute("type") != "id")
                        {
                            if (((XmlElement)objElem).GetAttribute("type") != "hidden")
                            {
                                if (((XmlElement)objElem).GetAttribute("type") != "javascript")
                                {
                                    if (objElem.Name.ToLower() == "control")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                    }
                                    else if (objElem.Name.ToLower() == "group")
                                    {
                                        WriteFieldOptionNew((XmlElement)objElem, objForm, p_objXMLDocument);
                                        /*
                                         ' The XML structure is
                                                ' <group ..>
                                                '	<displaycolumn>
                                                '		<control ../>
                                                '		<control ../>
                                                '	</displaycolumn>
                                                ' </group>
                                         */
                                        //' Parse all child nodes of <group>
                                        foreach (XmlNode objGroupChildNode in objElem.ChildNodes)
                                        {
                                            //If the child node is <displaycolumn>
                                            if (objGroupChildNode.Name.ToLower() == "displaycolumn")
                                            {
                                                //' Parse all child nodes of <displaycolumn>
                                                foreach (XmlNode objDisplayColumnChildNode in objGroupChildNode.ChildNodes)
                                                {
                                                    //' If the child node is <control>
                                                    if (objDisplayColumnChildNode.Name.ToLower() == "control")
                                                    {
                                                        if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != null)
                                                        {
                                                            if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "id")
                                                            {
                                                                //'-- Check for hidden fields
                                                                if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "hidden")
                                                                {
                                                                    if (((XmlElement)objDisplayColumnChildNode).GetAttribute("type") != "javascript")
                                                                    {
                                                                        WriteFieldOptionNew((XmlElement)objDisplayColumnChildNode, objForm, p_objXMLDocument);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else if (objGroupChildNode.Name.ToLower() == "message")
                                            {
                                                WriteFieldOptionNew((XmlElement)objGroupChildNode, objForm, p_objXMLDocument);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonList");
                objNodeList = objXMLForm.SelectNodes("form/button|form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//CommandButtons");
                objNodeList = objXMLlstFields.SelectNodes("form/buttonscript");
                foreach (XmlElement objElem in objNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarButtons");
                objBaseNodeList = objXMLlstFields.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objBaseNodeList)
                {
                    WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                }

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ToolBarList");
                objNodeList = objXMLForm.SelectNodes("form/toolbar/button");
                foreach (XmlElement objElem in objNodeList)
                {
                    foreach (XmlElement objBaseElem in objBaseNodeList)
                    {
                        if (objElem.Attributes["type"].Value == objBaseElem.Attributes["type"].Value)
                        {
                            WriteFieldOptionNew(objElem, objForm, p_objXMLDocument);
                            break;
                        }
                    }

                }
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = "true";
                if (ShowButtonsOnTop(objXMLForm))
                {
                    objForm.InnerText = "1";
                }
                else
                {
                    objForm.InnerText = "0";
                }
                if (bAdt)
                {
                    objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                    if (objForm.GetAttribute("goto") != null)
                    {
                        sChecked = objForm.GetAttribute("goto");
                    }
                    objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdmTracGoButton");
                    objForm.SetAttribute("value", "1");
                    objForm.SetAttribute("visible", "1");
                    objForm.InnerText = sChecked;
                }

                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("readonly") != null)
                    sChecked = objForm.GetAttribute("readonly");
                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnlyForm");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;
                sChecked = "false";
                objForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                if (objForm.GetAttribute("LayOut") != null)
                    sChecked = objForm.GetAttribute("LayOut");

                objForm = (XmlElement)p_objXMLDocument.SelectSingleNode("//IsTopDownLayout");
                objForm.SetAttribute("value", "1");
                objForm.InnerText = sChecked;
                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVFormEdit.Get.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
                objSelectElement = null;
                sbSql = null;
                objNode = null;
                objNodeList = null;
                objBaseNodeList = null;
                objXMLlstFields = null;
                objXMLForm = null;
                objForm = null;
                objXMLSysRequired = null;
                objXMLSysRequiredHidden = null;
                objLOBSettings = null;
            }
        }
       
		/// <summary>
		/// Saves the Form View info to the XML file.
		/// </summary>
		/// <returns>XmlDocument containing data to be saved</returns>
		public bool Save(XmlDocument p_objXMLDocument)
		{
			StringBuilder sbSql=null;
			DbReader objReader=null;
			DbConnection objDbConnection = null;
			XmlElement objXMLControlEle = null;
			XmlElement objXMLFormEle = null;
			XmlElement objXMLParentEle = null;
             Claims.Common.Constants objConst= new Claims.Common.Constants();
			XmlDocument objXMLForm = null;
			XmlElement objXMLEle = null;
			XmlDocument objXMLlstFields = null;
			XmlElement objSelectElement = null;
			DbCommand objCmd=null;
			DbParameter objParam=null;
            DbParameter objParamAspx = null;
			string sSelectedFields = "";
			string sSelectedFieldCaptions = "";
			string sSelectedFieldHelp = "";
            var sSelectedFieldReadOnly = string.Empty;
			string sSelectedButtons = "";
			string sSelectedButtonCaption = "";
			string sSelectedToolBar = "";
			string sSelectedToolBarCaption = "";
			string sViewId = "";
			string [] arrFields;
			string [] arrCaptions;
			string [] arrHelps;
            string[] arrReadOnly=null;
			string sExt = "";
			string sViewXML = "";
			int iNewNode = 0;
			string sFormName = "";
			string sReset = "";
			string sXml = "";
			string uxViewXML = string.Empty;
            StringBuilder sViewAspx = new StringBuilder("");
			string sGroupName="";
			string sGroupTitle="";
			int iOddTabIndex = 1;
			int iEvenTabIndex = 2;
			int iIncrement = 10;
			bool bAdminTracking = false;
            
            bool buttonScript = false;
          
            bool bReadOnly = false;
          
            bool isPrevbuttonScript = false;
           
            bool isTopDownLayout = false;
            bool TabExcepForm = false;  

            bool bIgnoreScripting = false;

           
            XmlElement objIgnoreScripting = null;

          
            XmlElement objIgnoreASPXConversion = null;

            
            string sExtendedFormsList = string.Empty;

           
            int iTabIndex = 0;
            string sFormTitle = string.Empty;
            XmlElement objXMLTitle = null;
            string sKeyName = string.Empty;
            string uxFormXML = string.Empty;
            bool saveUXFromViewXML = default(bool);
            XmlDocument uxXMLDocument = default(XmlDocument);
            try
			{
                saveUXFromViewXML = p_objXMLDocument.SelectSingleNode("//SaveUXFromViewXML") == null || (p_objXMLDocument.SelectSingleNode("//SaveUXFromViewXML") != null && p_objXMLDocument.SelectSingleNode("//SaveUXFromViewXML").InnerText.ToLower() == "true");

                if (p_objXMLDocument.SelectSingleNode("//IsTopDownLayout").InnerText.ToLower() == "true" || p_objXMLDocument.SelectSingleNode("//IsTopDownLayout").InnerText == "1")
                {
                    isTopDownLayout = true;
                }
                PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(m_iClientId, configKeys, connectionStrings); 
                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");
                objIgnoreASPXConversion = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreASPXGeneration");

				objSelectElement=(XmlElement)p_objXMLDocument.SelectSingleNode("//Reset");
				if (objSelectElement!=null)
				{
					sReset=objSelectElement.InnerText;
				}
				sbSql=new StringBuilder();
				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormName"); 
				
				sFormName=objSelectElement.InnerText;
				sExt=".xml";
                if (FormExcList.Contains(sFormName))
                {
                    TabExcepForm = true;
                }

                sFormName =sFormName.Substring(0,sFormName.Length-4).Replace("%","|");
				objSelectElement.InnerText=sFormName;
				objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//RowId"); 
				sViewId=objSelectElement.InnerText;
                
                
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, 
                    string.Concat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='"
                        ,s_DataSourceId 
                        , "'"));
                
                sbSql.Length=0;
                while (objReader.Read())
                {
                    sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                    sbSql.Append("|");
                }
                sExtendedFormsList = "|" + sbSql.ToString();
                objReader.Dispose();
                sbSql.Length = 0;

                sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND LOWER(FORM_NAME)='" + (sFormName + sExt).ToLower() + "' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString());
				if(objReader.Read())
				{
					sXml=Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));
				}
				objReader.Dispose(); 

				objXMLForm = new XmlDocument();

                if (sXml.Trim()==""  || (sReset=="1"))
				{
					if (sFormName.StartsWith("admintracking"))
					{
						objXMLForm = GetDefaultAdmView(sFormName);  
					}
				}
				else
				{
					objXMLForm.LoadXml(sXml);
				}

				objXMLlstFields=new XmlDocument();
				if(sFormName.StartsWith("admintracking"))
				{ 
					objXMLlstFields = GetDefaultAdmView(sFormName);
					bAdminTracking = true;
				}
				else
				{
                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), ".xml|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT VIEW_XML, UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , (sFormName + sExt).ToLower()
                            , s_DataSourceId)));

					if(objReader.Read())
					{
						sXml = Conversion.ConvertObjToStr(objReader["VIEW_XML"]);
                        uxFormXML = objReader.GetString("UX_VIEW_XML");
						objXMLlstFields.LoadXml(sXml); 
					}

                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , sViewId
                            , (sFormName + sExt).ToLower()
                            , s_DataSourceId)));

                    if (objReader.Read())
                    {
                        uxViewXML = objReader.GetString("UX_VIEW_XML");
                    }

                    if (objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true")
                        bIgnoreScripting = true;

                   
                    if (!bIgnoreScripting)
                        UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields,m_iClientId, configKeys);
                    else
                        UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);

                    
                    if (isTopDownLayout)
                    {
                        string sXML = objXMLlstFields.OuterXml;
                        sXml = sXML.Replace("class=\"half\"", pvUpgrade.FindClass2Replace((sFormName + sExt).ToLower()));
                        objXMLlstFields.LoadXml(sXml);
                    }
				}

				if(sReset != "1")
				{
					
					sSelectedFields = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Fields")).InnerText;
					sSelectedFieldCaptions = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Captions")).InnerText;
					sSelectedFieldHelp = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Helps")).InnerText;
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnly"))!=null) //asharma326 JIRA 7508
                    {
                        sSelectedFieldReadOnly = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnly")).InnerText;
                    }

                    RemoveAllControls(objXMLForm, objXMLlstFields);
                    objXMLTitle = objXMLForm.SelectSingleNode("/form") as XmlElement;
                    sKeyName = objXMLTitle.GetAttribute("name");
                    if (strDictResourceValues != null)
                    {
                        strDictResourceValues.TryGetValue(sKeyName, out sFormTitle);
                    }
                    else 
                    {
                        sFormTitle = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format(@"SELECT DISTINCT LR.RESOURCE_VALUE FROM LOCAL_RESOURCE LR
                                    INNER JOIN PAGE_INFO PI ON PI.PAGE_ID = LR.PAGE_ID 
                                    INNER JOIN NET_VIEWS NV ON NV.LANGUAGE_CODE=LR.LANGUAGE_ID
                                    WHERE PI.PAGE_NAME = '{0}' AND LR.RESOURCE_KEY='{1}' ", sKeyName + ".aspx", sKeyName)));
                    }
                    if (!string.IsNullOrEmpty(sFormTitle))
                    {
                        if (objXMLTitle != null)
                        {
                            objXMLTitle.SetAttribute("title", sFormTitle);
                        }
                    }
                    objXMLFormEle = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                 
                    bool isReadonly = objXMLFormEle.GetAttribute("readonly") == "true";
                    if(isReadonly)
                        bReadOnly = isReadonly;
                    else if (p_objXMLDocument.SelectSingleNode("//ReadOnlyForm").InnerText == "1" || p_objXMLDocument.SelectSingleNode("//ReadOnlyForm").InnerText.ToLower() == "true")//sachin jira 18481 ends
                    {
                        objXMLFormEle.SetAttribute("readonly", "true");
                        bReadOnly = true;
                    }
                    else
                    {
                        objXMLFormEle.SetAttribute("readonly", "false");
                        bReadOnly = false;
                    }                   

                    if (p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout").InnerText == "1" || p_objXMLDocument.SelectSingleNode("//OnlyTopDownLayout").InnerText.ToLower() == "true")
						objXMLFormEle.SetAttribute("topbuttons","1");
					else
						objXMLFormEle.SetAttribute("topbuttons","0");

                 
                    if (p_objXMLDocument.SelectSingleNode("//IsTopDownLayout").InnerText.ToLower() == "true" || p_objXMLDocument.SelectSingleNode("//IsTopDownLayout").InnerText == "1")
                        objXMLFormEle.SetAttribute("LayOut", "1");
                    else
                        objXMLFormEle.SetAttribute("LayOut", "0");

                  
                    if (!String.IsNullOrEmpty(sViewId))
                        objXMLFormEle.SetAttribute("viewid", sViewId);
                

                    if(p_objXMLDocument.SelectSingleNode("//AdmTracGoButton")!=null)
                    if (p_objXMLDocument.SelectSingleNode("//AdmTracGoButton").InnerText == "1" || p_objXMLDocument.SelectSingleNode("//AdmTracGoButton").InnerText.ToLower() == "true")
						objXMLFormEle.SetAttribute("goto","1");
					else
						objXMLFormEle.SetAttribute("goto","0");

                  
                    if (p_objXMLDocument.SelectSingleNode("//FormRequiredTabs") != null && objXMLFormEle.SelectSingleNode("//internal[@name='txtRequiredTabs']") != null)
                    {
                        (objXMLFormEle.SelectSingleNode("//internal[@name='txtRequiredTabs']") as XmlElement).SetAttribute("value", p_objXMLDocument.SelectSingleNode("//FormRequiredTabs").InnerText);
                    }
                   
				
					arrFields = sSelectedFields.Split('|');  
					arrCaptions = sSelectedFieldCaptions.Split('|');
					arrHelps = sSelectedFieldHelp.Split('|');
                    if (sSelectedFieldReadOnly != null)
                        arrReadOnly = sSelectedFieldReadOnly.Split('|');
					objXMLParentEle = objXMLFormEle;

                   
                    bool bIsSuppGridOnLeft = false;
                    int iGridTabIndex = 0;
                    
                    if(arrFields.Length > 0)
					{
						for(int i = 0; i < arrFields.Length; i++)
						{
							if(arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0,5).Equals("[*** "))
							{
								sGroupName= arrFields[i].ToString();
								sGroupTitle= arrCaptions[i].ToString();
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//group[@name='" + sGroupName + "']");
                                if (objXMLControlEle != null)
                                {
                                    objXMLControlEle.SetAttribute("name", sGroupName);
                                    objXMLControlEle.SetAttribute("title", ModifyGroupTitle(sGroupTitle));
                                    objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);
                                }
                                else
                                {
                                    objXMLEle = objXMLForm.CreateElement("group");
                                    objXMLEle.SetAttribute("name", sGroupName);
                                    objXMLEle.SetAttribute("title", ModifyGroupTitle(sGroupTitle));
                                }
                                    if (objXMLForm.SelectNodes("//group").Count == 0)
                                    {
                                        objXMLEle.SetAttribute("selected", "1");
                                        if (bAdminTracking)
                                            objXMLFormEle.AppendChild(objXMLEle);
                                        else
                                            objXMLFormEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//toolbar"));
                                    }
                                    else
                                        objXMLFormEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//group")[objXMLForm.SelectNodes("//group").Count - 1]);
                                    objXMLParentEle = objXMLEle;
                                    iNewNode = 1;
                                //}
							}
							else if(arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0,5).Equals("[MS* "))
							{
                                while (objXMLParentEle.Name != "group")
                                {
                                    if (objXMLParentEle.Name.Equals("control", StringComparison.OrdinalIgnoreCase) && objXMLParentEle.ParentNode.ParentNode!=null)
                                        objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode.ParentNode;
                                    if (iNewNode != 1 && objXMLParentEle.ParentNode!=null)
                                    objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode;
                                }
                                objXMLEle = objXMLForm.CreateElement("displaycolumn");
                                objXMLParentEle.AppendChild(objXMLEle);
                                objXMLParentEle = objXMLEle;
                                objXMLEle = objXMLForm.CreateElement("control");
                               
                                objXMLEle.SetAttribute("name", arrFields[i].ToString());
                            
                                objXMLEle.SetAttribute("type", "message");
                                objXMLEle.SetAttribute("title", arrCaptions[i].ToString().Substring(5, arrCaptions[i].ToString().Length - 10));
                                objXMLParentEle.AppendChild(objXMLEle);
                                objXMLParentEle = objXMLEle;
                                iNewNode = 1;
                            }
                            
                            else if (arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0, 5).Equals("[LB* "))
                            {
                                try
                                {
                                    if ((iNewNode % 2) != 0)
                                    {
                                        if (objXMLParentEle.Name == "control")
                                            objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode.ParentNode;
                                        if (iNewNode != 1)
                                            objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode;
                                        if (objXMLParentEle.Name == "group")//dont create displaycolumn if no group. this is for admin tracking
                                        {
                                            objXMLEle = objXMLForm.CreateElement("displaycolumn");
                                            objXMLParentEle.AppendChild(objXMLEle);
                                            objXMLParentEle = objXMLEle;
                                        }
                                    }
                                    
                                    objXMLEle = objXMLForm.CreateElement("control");
                                    objXMLEle.SetAttribute("name", "linebreak" + i.ToString());
                                    objXMLEle.SetAttribute("type", "linebreak");
                                    objXMLEle.SetAttribute("title", "");
                                    objXMLParentEle.AppendChild(objXMLEle);
                                }
                                catch (Exception)
                                {
                                    
                                }
                                iNewNode++;
                            }
                            else if (arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0, 5).Equals("[HS* "))
                            {
                                
                                if ((iNewNode % 2) != 0)
                                {
                                    if (objXMLParentEle.Name == "control")
                                        objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode.ParentNode;
                                    if (iNewNode != 1)
                                        objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode;
                                    if (objXMLParentEle.Name == "group")//dont create displaycolumn if no group. this is for admin tracking
                                    {
                                        objXMLEle = objXMLForm.CreateElement("displaycolumn");
                                        objXMLParentEle.AppendChild(objXMLEle);
                                        objXMLParentEle = objXMLEle;
                                    }
                                }                               
                               
                                objXMLEle = objXMLForm.CreateElement("control");
                                objXMLEle.SetAttribute("name", "pvspace" + i.ToString());
                                objXMLEle.SetAttribute("type", "space");
                                objXMLEle.SetAttribute("title", "");
                                objXMLParentEle.AppendChild(objXMLEle);
                                iNewNode++;
                            }
							else if(arrCaptions[i].ToString()=="[Hidden Control Group]")//handle controlgroup main
							{
								iNewNode=1;
							
								while(objXMLParentEle.Name != "group")
								{
									objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode;
								}
								objXMLEle = objXMLForm.CreateElement("displaycolumn");
								objXMLParentEle.AppendChild(objXMLEle);
								objXMLParentEle = objXMLEle;
								objXMLEle = CopyXMLElement((XmlElement)objXMLlstFields.SelectSingleNode("//control[@name='" + arrFields[i].ToString() + "']"),objXMLForm);
								objXMLParentEle.AppendChild(objXMLEle);
								objXMLParentEle = objXMLEle;
							}
							else if(arrCaptions[i].ToString().IndexOf("+")==0)//handle control group individual elements
							{
								objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//control[@name='" + objXMLParentEle.GetAttribute("name") +"']//control[@name='"+  arrFields[i].ToString() + "']"); 

								if(objXMLControlEle != null)
								{
									objXMLEle = CopyXMLElement(objXMLControlEle,objXMLForm);
									objXMLParentEle.AppendChild(objXMLEle);
									if(arrCaptions[i].ToString().Length > 2 && arrCaptions[i].ToString().Substring(0,2).Equals("- "))
									{
										arrCaptions[i] = arrCaptions[i].ToString().Substring(2);
										if(objXMLEle.GetAttribute("required") != "yes")
											objXMLEle.SetAttribute("required","yes");
									}

									if (objXMLEle.GetAttributeNode("pvtitle") != null)
									{}
									else
										objXMLEle.SetAttribute("title",arrCaptions[i].ToString().Replace("+",""));
									
									if(arrHelps[i].ToString()!="")
										objXMLEle.SetAttribute("helpmsg",arrHelps[i].ToString());

                                    if (arrReadOnly != null && arrReadOnly.Length == arrCaptions.Length && arrReadOnly[i].ToString().ToLower() == "true")
                                        objXMLEle.SetAttribute("PowerViewReadOnly", "true");  
									
									if(objXMLControlEle.GetAttribute("type")=="textlabel")//Text label has the title in the inner text. special case
										objXMLEle.InnerText= arrCaptions[i].ToString();
								}
							}
							else
							{
                                if ((iNewNode % 2) != 0) 
								{
									if(objXMLParentEle.Name=="control")
										objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode.ParentNode;
									if(iNewNode != 1)
										objXMLParentEle = (XmlElement)objXMLParentEle.ParentNode;
									if(objXMLParentEle.Name=="group")//dont create displaycolumn if no group. this is for admin tracking
									{
										objXMLEle = objXMLForm.CreateElement("displaycolumn");
										objXMLParentEle.AppendChild(objXMLEle);
										objXMLParentEle = objXMLEle;	
									}
								}
								iNewNode++;
								objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//control[@name='" + arrFields[i].ToString() + "']"); 

								if(objXMLControlEle != null)
								{
                                    if (isTopDownLayout || TabExcepForm)
                                    {
                                        while (iTabIndex > 32767)
                                        {
                                            iTabIndex = iTabIndex - 32767;
                                        }
                                        iTabIndex = iTabIndex + 10;
                                        objXMLControlEle.SetAttribute("tabindex", iTabIndex.ToString());
                                    }
                                    else
                                    {
                                        if (((iNewNode % 2) != 0) && (string.Compare(objXMLControlEle.GetAttribute("type"), "gridandbuttons", true) != 0))
                                        {
                                            int itabindex = Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex"));
                                            if ((!(arrFields[i].ToString().Equals("entitytableidtextname"))) && itabindex != 1)
                                            {
                                                iTabIndex = (Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex")) * 1000);
                                                while (iTabIndex > 32767)
                                                {
                                                    iTabIndex = iTabIndex - 32767;
                                                }

                                                if (bIsSuppGridOnLeft)
                                                {
                                                    iTabIndex = iGridTabIndex;
                                                    bIsSuppGridOnLeft = false;
                                                    objXMLControlEle.SetAttribute("tabindex", iTabIndex.ToString());
                                                }
                                                else
                                                {
                                                    objXMLControlEle.SetAttribute("tabindex", iTabIndex.ToString());

                                                    if (((Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex")) - iEvenTabIndex) != 1) && (iEvenTabIndex != 2))
                                                    {

                                                        iTabIndex = iEvenTabIndex + iIncrement;

                                                        while (iTabIndex > 32767)
                                                        {
                                                            iTabIndex = iTabIndex - 32767;
                                                        }
                                                        objXMLControlEle.SetAttribute("tabindex", iTabIndex.ToString());

                                                    } // if 
                                                    iEvenTabIndex = Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex"));
                                                }
                                            }
                                        } // if
                                        else
                                        {
                                            if (((Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex")) - iOddTabIndex) != 1) && (iOddTabIndex != 1))
                                            {
                                                iTabIndex = iOddTabIndex + iIncrement;

                                                while (iTabIndex > 32767)
                                                {
                                                    iTabIndex = iTabIndex - 32767;
                                                }
                                                if (objXMLControlEle.GetAttribute("type") == "ZapatecGrid" || objXMLControlEle.GetAttribute("type") == "linebreak")
                                                {
                                                    bIsSuppGridOnLeft = true;
                                                    iGridTabIndex = iTabIndex;
                                                }
                                                objXMLControlEle.SetAttribute("tabindex", iTabIndex.ToString());

                                            } 
                                            iOddTabIndex = Conversion.ConvertStrToInteger(objXMLControlEle.GetAttribute("tabindex"));
                                        } 
                                    }
                                    
									objXMLEle = CopyXMLElement(objXMLControlEle,objXMLForm);
									
									if( objXMLParentEle.Name == "form" )
										objXMLParentEle.AppendChild(objXMLEle);
									else
										objXMLParentEle.AppendChild(objXMLEle);
									if(arrCaptions[i].ToString().Length > 2 && arrCaptions[i].ToString().Substring(0,2).Equals("- "))
									{
										arrCaptions[i] = arrCaptions[i].ToString().Substring(2);
										if(objXMLEle.GetAttribute("required") != "yes")
											objXMLEle.SetAttribute("required","yes");
									}
                               
                                    if (objXMLControlEle.GetAttribute("type") == "labelonly" && (objXMLControlEle.GetAttribute("name") == "labelonly1" || objXMLControlEle.GetAttribute("name") == "labelonly2" || objXMLControlEle.GetAttribute("name") == "labelonly3"))
									    objXMLEle.SetAttribute("title","");
                                    else if (string.Compare(objXMLControlEle.GetAttribute("type"), "gridandbuttons", true) == 0 || string.Compare(objXMLControlEle.GetAttribute("type"), "Grid", true) == 0)
                                    {
                                        string sCaption = arrCaptions[i].ToString().Replace("-", "");
                                        if (sCaption != string.Empty)
                                        {
                                            objXMLEle.SetAttribute("gridtitle", sCaption);
                                            objXMLEle.SetAttribute("pvtitle", sCaption);
                                        }
                                        else
                                        {
                                            objXMLEle.SetAttribute("pvtitle", objXMLEle.GetAttribute("gridtitle"));
                                        }
                                    }
                                    else
                                    {
                                        objXMLEle.SetAttribute("title", arrCaptions[i].ToString().Replace("-", ""));
                                       
                                        if (objXMLEle.GetAttribute("type") == "radio")
                                        {
                                          objXMLEle.SetAttribute("label", arrCaptions[i].ToString().Replace("-", ""));
                                        }
                                      
                                    }
                                    
									if(arrHelps[i].ToString()!="")
										objXMLEle.SetAttribute("helpmsg",arrHelps[i].ToString());

                                    if (arrReadOnly != null && arrReadOnly.Length == arrCaptions.Length && arrReadOnly[i].ToString().ToLower() == "true")
                                        objXMLEle.SetAttribute("PowerViewReadOnly", "true");  

									if(objXMLControlEle.GetAttribute("type")=="textlabel")//Text label has the title in the inner text. special case
										objXMLEle.InnerText= arrCaptions[i].ToString();

                                   if (string.Compare(objXMLControlEle.GetAttribute("type"), "phonetype", true) == 0)
                                    {
                                        objXMLEle.SetAttribute("ignorelabel", "true");
                                    }
								}
							}
						}
					}

                    // Copy the Controls of Type Id from base xml to the view xml
                    XmlElement objElemForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                    XmlNodeList objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='id']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='hidden']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='javascript']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    if (sFormName.StartsWith("admintracking"))
                    {
                        if(objXMLForm.SelectNodes("//control[@name='btnGoTo']").Count == 2)
                        {
                            XmlNode objCtrl = objXMLForm.SelectSingleNode("/form/control[@name='btnGoTo']");
                            if (objCtrl != null)
                            {
                                objCtrl.ParentNode.RemoveChild(objCtrl);
                            }
                            objCtrl = objXMLForm.SelectSingleNode("/form/control[@name='recordid']");
                            if (objCtrl != null)
                            {
                                objCtrl.ParentNode.RemoveChild(objCtrl);
                            }
                        }
                    }

					//Getting the selected buttons
					sSelectedButtons = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Buttons")).InnerText;
					sSelectedButtonCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonCaptions")).InnerText;

					arrFields = sSelectedButtons.Split('|');  
					arrCaptions = sSelectedButtonCaption.Split('|');
					if(arrFields.Length > 0 && arrCaptions.Length > 0)
					{
						objXMLParentEle = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
						for(int i = 0; i < arrFields.Length; i++)
						{
							objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//button[@name='" + arrFields[i] + "']"); 
						
                            if (objXMLControlEle == null)
                            {
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//buttonscript[@name='" + arrFields[i] + "']");
                                buttonScript = true;
                            }
                            
                            if (objXMLControlEle != null)
                            {
                                objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);

                                if (!buttonScript) 
                                {
                                    if (objXMLForm.SelectNodes("//button").Count == 0 && objXMLForm.SelectNodes("//buttonscript").Count == 0)
                                    {
                                        objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//section"));
                                    }
                                    else
                                    {
                                        if (isPrevbuttonScript)
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//buttonscript")[objXMLForm.SelectNodes("//buttonscript").Count - 1]);
                                        }
                                        else
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//button")[objXMLForm.SelectNodes("//button").Count - 1]);
                                        }
                                    }
                                    isPrevbuttonScript = false;
                                }
                                else 
                                {

                                    if (objXMLForm.SelectNodes("//buttonscript").Count == 0 && objXMLForm.SelectNodes("//button").Count == 0)
                                    {
                                        objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//section"));
                                    }
                                    else
                                    {
                                        if (isPrevbuttonScript)
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//buttonscript")[objXMLForm.SelectNodes("//buttonscript").Count - 1]);
                                        }
                                        else
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//button")[objXMLForm.SelectNodes("//button").Count - 1]);
                                        }

                                    }
                                    isPrevbuttonScript = true;
                                }
                                
                                objXMLEle.SetAttribute("title", arrCaptions[i].ToString());
                            }
                            buttonScript = false;
						}
					}

					sSelectedToolBar = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Toolbar")).InnerText;
					sSelectedToolBarCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ToolbarCaptions")).InnerText;

					arrFields = sSelectedToolBar.Split('|');  
					arrCaptions = sSelectedToolBarCaption.Split('|');

                    StringBuilder sbCustomButtonList = new StringBuilder();                    
                    XmlNodeList xCustomButtons = objXMLlstFields.SelectNodes("//toolbar/button[@type='customButton']");
                    foreach (XmlNode xCustomButton in xCustomButtons)
                    {
                        if (xCustomButton.Attributes["name"] != null && !string.IsNullOrEmpty(xCustomButton.Attributes["name"].Value))
                        {
                            sbCustomButtonList.Append(xCustomButton.Attributes["name"].Value).Append("|");
                        }
                    }
					if(arrFields.Length > 0 && arrCaptions.Length > 0)
					{
						objXMLParentEle = (XmlElement)objXMLForm.GetElementsByTagName("toolbar").Item(0);
						for(int i = 0; i < arrFields.Length; i++)
						{
                            if (sbCustomButtonList.ToString().Contains(arrFields[i] + "|") && !string.IsNullOrEmpty(arrFields[i].ToString()))
                            {
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//toolbar/button[@name='" + arrFields[i] + "']");
                            }
                            else
                            {
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//toolbar/button[@type='" + arrFields[i].ToString() + "']");

                              
                            }
                            
                            if (objXMLControlEle != null)
							{
                                if ((objXMLControlEle.Attributes["isUXField"] == null) || ((objXMLControlEle.Attributes["isUXField"] != null) && (objXMLControlEle.Attributes["isUXField"].Value != "true")))
                                {
                                    objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);
                                    objXMLParentEle.AppendChild(objXMLEle);
                                    objXMLEle.SetAttribute("title", arrCaptions[i].ToString());
                                }
							}
						}
					}
                
                    if (Conversion.ConvertStrToInteger(((XmlElement)objXMLForm.SelectSingleNode("//form")).GetAttribute("viewid")) == 0) 
                        ((XmlElement)objXMLForm.SelectSingleNode("//form")).SetAttribute("viewid", sViewId.ToString());
					sViewXML = objXMLForm.OuterXml;
                   
                    if (objIgnoreASPXConversion == null)
                       pvUpgrade.UpgradeXmlToAspx(bReadOnly, isTopDownLayout, objXMLForm, sFormName + sExt, out sViewAspx);

                    bool updateUXView = false;
                    bool updateLanguageChanges = false;
                    XDocument objUXView = default(XDocument);

                    if (saveUXFromViewXML)
                    {
                        updateUXView = p_objXMLDocument.SelectSingleNode("//UpdateUXView") == null ? true : p_objXMLDocument.SelectSingleNode("//UpdateUXView").InnerText.Equals("true", StringComparison.InvariantCultureIgnoreCase) || p_objXMLDocument.SelectSingleNode("//UpdateUXView").InnerText.Equals("1");

                        if (objConst.UxViews.Contains(sFormName + ".xml") || sFormName.StartsWith("admintracking|"))
                        {
                            updateUXView = false;
                        }

                        if (objConst.UxViews.Contains(sFormName + ".xml"))
                        {
                            updateLanguageChanges = true;
                        }

                        objUXView = new XDocument();
                        if (updateUXView)
                        {
                            XsltArgumentList xslArg = new XsltArgumentList();
                            StringWriter sw = new StringWriter();
                             
                            UXXsltTransform.Transform(objXMLForm, xslArg, sw);
                            objUXView = XDocument.Parse(sw.ToString());
                            sSelectedButtons = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Buttons")).InnerText;
                            sSelectedButtonCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonCaptions")).InnerText;
                            arrFields = sSelectedButtons.Split('|');
                            arrCaptions = sSelectedButtonCaption.Split('|');

                            XDocument objBaseViewXML = XDocument.Parse(objXMLlstFields.OuterXml);
                            XElement objLastToolbarButton = objUXView.Elements("form").Elements("toolbar").Elements("button").LastOrDefault();
                            sSelectedToolBar = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Toolbar")).InnerText;
                            sSelectedToolBarCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ToolbarCaptions")).InnerText;

                            string[] arrFields1 = sSelectedToolBar.Split('|');
                            string[] arrsSelectedToolBarCaption = sSelectedToolBarCaption.Split('|');

                            XElement objLastButton = objUXView.Elements("form").Elements("internal").FirstOrDefault();
                            if (arrFields.Length > 0 && arrCaptions.Length > 0)
                            {
                                List<XElement> element = objBaseViewXML.Descendants("button").Where(node => node.Attribute("isUXField") != null && node.Attribute("isUXField").Value.Equals("true")).ToList();
                                foreach (XElement objEle in element)
                                {
                                    if ((objEle.Attribute("parentcontrolfield") != null) && (arrFields.Contains(objEle.Attribute("parentcontrolfield").Value)))
                                    {
                                        if (objEle.Attribute("type") != null)
                                        {
                                            string elementName = objEle.Attribute("type").Value;
                                            if (objUXView.Elements("form").Elements("toolbar").Elements("button").FirstOrDefault(x => x.Attribute("type").Value.Equals(elementName)) == null)
                                            {
                                                objEle.SetAttributeValue("title", arrCaptions[Array.IndexOf(arrFields, objEle.Attribute("parentcontrolfield").Value.ToString())]);
                                                objLastToolbarButton.AddAfterSelf(objEle);
                                            }
                                        }
                                    }

                                    if ((objEle.Attribute("parentcontrolfield") != null) && (arrFields1.Contains(objEle.Attribute("parentcontrolfield").Value)))
                                    {
                                        if (objEle.Attribute("name") != null)
                                        {
                                            string elementName = objEle.Attribute("name").Value;
                                            if (objUXView.Elements("form").Elements("button").FirstOrDefault(x => x.Attribute("name").Value.Equals(elementName)) == null)
                                            {
                                                objEle.SetAttributeValue("title", arrsSelectedToolBarCaption[Array.IndexOf(arrFields1, objEle.Attribute("parentcontrolfield").Value.ToString())]);
                                                objLastButton.AddBeforeSelf(objEle);
                                            }
                                        }
                                    }
                                }
                            }

                            if (sFormName == "claimwc" || sFormName == "claimdi")
                            {
                                List<XElement> element = objBaseViewXML.Descendants("button").Where(node => node.Attribute("isUXField") != null && node.Attribute("isUXField").Value.Equals("true") && node.Attribute("parentcontrolfield") != null).ToList();
                                foreach (XElement objEle in element)
                                {
                                    if ((objEle.Attribute("parentcontrolfield") != null) && (objEle.Attribute("parentcontrolfield").Value).Equals("btnCaseManagement"))
                                        objLastToolbarButton.AddAfterSelf(objEle);
                                }

                            }
                        }

                        if (updateLanguageChanges)
                        {
                            if (!string.IsNullOrEmpty(uxFormXML))
                            {
                                objUXView = this.UpdateUXView(p_objXMLDocument, uxFormXML, sViewXML);
                            }
                            else
                            {
                                updateLanguageChanges = false;
                            }
                        }

                        if (updateUXView || updateLanguageChanges)
                        {
                            uxXMLDocument = new XmlDocument();
                            uxXMLDocument.LoadXml(objUXView.ToString());
                            UTILITY.UpdateSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLForm, uxXMLDocument, PowerViewMode.SUPP, m_iClientId, configKeys);
                        }
                    }

                    objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString);
					objDbConnection.Open(); 
					sbSql.Remove(0,sbSql.Length);  
					objCmd=objDbConnection.CreateCommand();
					objParam=objCmd.CreateParameter();
                    objParamAspx = objCmd.CreateParameter();
					objParam.Direction=ParameterDirection.Input;
                    objParamAspx.Direction = ParameterDirection.Input;
					objParam.Value=sViewXML ;
                    objParamAspx.Value = sViewAspx.ToString();
					objParam.ParameterName = "XML";
                    objParamAspx.ParameterName = "ASPX";
					objParam.SourceColumn="VIEW_XML";
                    objParamAspx.SourceColumn = "PAGE_CONTENT";
					objCmd.Parameters.Add(objParam);
                    objCmd.Parameters.Add(objParamAspx);

                    if (updateUXView || updateLanguageChanges)
                    {
                        DbParameter uxView = objCmd.CreateParameter();
                        uxView.Direction = ParameterDirection.Input;
                        XmlDocument XmlDoc = UpdateColRowSpan<XDocument>(objUXView);
                        using (var reader = new XmlNodeReader(XmlDoc))
                        {
                            reader.MoveToContent();
                            objUXView = XDocument.Load(reader);
                        }
			uxView.Value = objUXView.ToString();
                        uxView.ParameterName = "UX_VIEW";
                        uxView.SourceColumn = "UX_VIEW_XML";
                        objCmd.Parameters.Add(uxView);
                    }

                    sbSql.AppendFormat("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~, PAGE_CONTENT=~ASPX~, PAGE_NAME = '{0}.aspx', LAST_UPDATED = '{1}' {5} WHERE DATA_SOURCE_ID = {2} AND VIEW_ID={3} AND LOWER(FORM_NAME) = '{4}'"
                        , sFormName.Replace("|", "")
                        , System.DateTime.Now.ToString("yyyyMMddHHmmss")
                        , s_DataSourceId
                        , sViewId
                        , (sFormName + sExt).ToLower()
                        , updateUXView || updateLanguageChanges ? ",UX_VIEW_XML=~UX_VIEW~" : string.Empty);

					objCmd.CommandText=sbSql.ToString();
					objCmd.ExecuteNonQuery();
					if(objDbConnection != null)
					{
						objDbConnection.Dispose();
					}
				}
				return true;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("PVFormEdit.Save.Error", m_iClientId),p_objEx); 
			}
			finally
			{
				sbSql=null;
				objCmd=null;
                if (objReader != null)
                {
                    if (!(objReader.IsClosed))
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
				if(objDbConnection != null)
				{
                    if (objDbConnection.State == ConnectionState.Open)
                    {
                        objDbConnection.Close();
                    }
					objDbConnection.Dispose();
				}
				objXMLControlEle = null;
				objXMLParentEle = null;
				objXMLForm = null;
				objXMLEle = null;
				objXMLlstFields = null;
				objSelectElement = null;
			}
		}

        public bool SaveUXView(XmlDocument p_objXMLDocument, string viewXML)
        {
            StringBuilder sbSql = null;
            DbReader objReader = null;
            DbConnection objDbConnection = null;
            XmlElement objXMLControlEle = null;
            XmlElement objXMLFormEle = null;
            XmlElement objXMLParentEle = null;
            Claims.Common.Constants objConst = new Claims.Common.Constants();
            XmlDocument objXMLForm = null;
            XmlElement objXMLEle = null;
            XmlDocument objXMLlstFields = null;
            XmlElement objSelectElement = null;
            DbCommand objCmd = null;
            string sSelectedFields = "";
            string sSelectedFieldCaptions = "";
            string sSelectedFieldHelp = "";
            var sSelectedFieldReadOnly = string.Empty;
            string sSelectedButtons = "";
            string sSelectedButtonCaption = "";
            string sSelectedToolBar = "";
            string sSelectedToolBarCaption = "";
            string sViewId = "";
            string[] arrFields;
            string[] arrCaptions;
            string[] arrHelps;
            string[] arrReadOnly = null;
            string sExt = "";
            string sViewXML = "";
            string sFormName = "";
            string sReset = "";
            string sXml = "";
            StringBuilder sViewAspx = new StringBuilder("");
            string sGroupName = "";
            string sGroupTitle = "";
            bool bAdminTracking = false;
            bool buttonScript = false;
            bool bReadOnly = false;
            bool isPrevbuttonScript = false;
            bool bIgnoreScripting = false;
            XmlElement objIgnoreScripting = null;
            XmlElement objIgnoreASPXConversion = null;
            string sExtendedFormsList = string.Empty;
            string sFormTitle = string.Empty;
            XmlElement objXMLTitle = null;
            string sKeyName = string.Empty;
            string uxFormXML = string.Empty;
            XmlDocument objViewXML = new XmlDocument();
              
            try
            {
                if (!string.IsNullOrEmpty(viewXML))
                {
                    objViewXML.LoadXml(viewXML);
                }

                PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(m_iClientId, configKeys, connectionStrings);
                objIgnoreScripting = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreScripting");
                objIgnoreASPXConversion = (XmlElement)p_objXMLDocument.SelectSingleNode("//form/group/IgnoreASPXGeneration");

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Reset");
                if (objSelectElement != null)
                {
                    sReset = objSelectElement.InnerText;
                }
                sbSql = new StringBuilder();
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//FormName");

                sFormName = objSelectElement.InnerText;
                sExt = ".xml";

                sFormName = sFormName.Substring(0, sFormName.Length - 4).Replace("%", "|");
                objSelectElement.InnerText = sFormName;
                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//RowId");
                sViewId = objSelectElement.InnerText;

                using (objReader = DbFactory.GetDbReader(m_netViewFormsConnString, string.Format("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID = -1 and DATA_SOURCE_ID='{0}'", s_DataSourceId)))
                {
                    while (objReader.Read())
                    {
                        sbSql.Append(Conversion.ConvertObjToStr(objReader.GetValue("FORM_NAME")));
                        sbSql.Append("|");
                    }
                    sExtendedFormsList = "|" + sbSql.ToString();
                }

                sbSql.Length = 0;
                sbSql.AppendFormat("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND LOWER(FORM_NAME)='{0}' AND DATA_SOURCE_ID={1}", (sFormName + sExt).ToLower(),s_DataSourceId);
                using (objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
                {
                    if (objReader.Read())
                    {
                        sXml = Conversion.ConvertObjToStr(objReader.GetValue("UX_VIEW_XML"));
                    }
                }

                objXMLForm = new XmlDocument();

                if (sXml.Trim() == "" || (sReset == "1"))
                {
                    if (sFormName.StartsWith("admintracking"))
                    {
                        objXMLForm = GetDefaultAdmUXView(sFormName);
                    }
                }
                else
                {
                    objXMLForm.LoadXml(sXml);
                }

                objXMLlstFields = new XmlDocument();
                if (sFormName.StartsWith("admintracking"))
                {
                    objXMLlstFields = GetDefaultAdmUXView(sFormName);
                    bAdminTracking = true;
                }
                else
                {
                    int ViewId = sExtendedFormsList.ToLower().Contains(string.Concat("|", sFormName.ToLower(), ".xml|"))
                                    ? Constants.Views.EXTENDED_SCREEN_VIEWID
                                    : Constants.Views.BASE_VIEWID;
                    objReader = DbFactory.GetDbReader(m_netViewFormsConnString
                        , (String.Format("SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = {0} AND LOWER(FORM_NAME)='{1}' AND DATA_SOURCE_ID='{2}'"
                            , ViewId
                            , (sFormName + sExt).ToLower()
                            , s_DataSourceId)));

                    if (objReader.Read())
                    {
                        sXml = objReader.GetString("UX_VIEW_XML");
                        objXMLlstFields.LoadXml(sXml);
                    }

                    bIgnoreScripting = objIgnoreScripting != null && objIgnoreScripting.InnerText.ToLower() == "true";

                    if (!bIgnoreScripting)
                    {
                        UTILITY.AddSuppDefinition(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);
                    }
                    else
                    {
                        UTILITY.AddSuppDefinitionIgnoreScripts(m_sUserId, m_sPassword, m_sConnString, m_sDSNName, objXMLlstFields, m_iClientId, configKeys);
                    }
                }

                if (sReset != "1")
                {
                    sSelectedFields = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Fields")).InnerText;
                    sSelectedFieldCaptions = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Captions")).InnerText;
                    sSelectedFieldHelp = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Helps")).InnerText;
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnly")) != null)
                    {
                        sSelectedFieldReadOnly = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ReadOnly")).InnerText;
                    }

                    RemoveAllControls(objXMLForm, objXMLlstFields);
                    objXMLTitle = objXMLForm.SelectSingleNode("/form") as XmlElement;
                    sKeyName = objXMLTitle.GetAttribute("name");
                    if (strDictResourceValues != null)
                    {
                        strDictResourceValues.TryGetValue(sKeyName, out sFormTitle);
                    }
                    else
                    {
                        sFormTitle = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format(@"SELECT DISTINCT LR.RESOURCE_VALUE FROM LOCAL_RESOURCE LR
                                    INNER JOIN PAGE_INFO PI ON PI.PAGE_ID = LR.PAGE_ID 
                                    INNER JOIN NET_VIEWS NV ON NV.LANGUAGE_CODE=LR.LANGUAGE_ID
                                    WHERE PI.PAGE_NAME = '{0}' AND LR.RESOURCE_KEY='{1}' ", sKeyName + ".aspx", sKeyName)));
                    }
                    if (!string.IsNullOrEmpty(sFormTitle))
                    {
                        if (objXMLTitle != null)
                        {
                            objXMLTitle.SetAttribute("title", sFormTitle);
                        }
                    }
                    objXMLFormEle = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);

                    bool isReadonly = objXMLFormEle.GetAttribute("readonly") == "true";
                    if (isReadonly)
                        bReadOnly = isReadonly;
                    else if (p_objXMLDocument.SelectSingleNode("//ReadOnlyForm").InnerText == "1" || p_objXMLDocument.SelectSingleNode("//ReadOnlyForm").InnerText.ToLower() == "true")//sachin jira 18481 ends
                    {
                        objXMLFormEle.SetAttribute("readonly", "true");
                        bReadOnly = true;
                    }
                    else
                    {
                        objXMLFormEle.SetAttribute("readonly", "false");
                        bReadOnly = false;
                    }

                    if (!string.IsNullOrEmpty(sViewId))
                    {
                        objXMLFormEle.SetAttribute("viewid", sViewId);
                    }

                    if (p_objXMLDocument.SelectSingleNode("//AdmTracGoButton") != null)
                    {
                        if (p_objXMLDocument.SelectSingleNode("//AdmTracGoButton").InnerText == "1" || p_objXMLDocument.SelectSingleNode("//AdmTracGoButton").InnerText.ToLower() == "true")
                        {
                            objXMLFormEle.SetAttribute("goto", "1");
                        }
                        else
                        {
                            objXMLFormEle.SetAttribute("goto", "0");
                        }
                    }

                    if (p_objXMLDocument.SelectSingleNode("//FormRequiredTabs") != null && objXMLFormEle.SelectSingleNode("//internal[@name='txtRequiredTabs']") != null)
                    {
                        (objXMLFormEle.SelectSingleNode("//internal[@name='txtRequiredTabs']") as XmlElement).SetAttribute("value", p_objXMLDocument.SelectSingleNode("//FormRequiredTabs").InnerText);
                    }

                    List<string> controlList = sSelectedFields.Split('|').ToList();
                    List<Tuple<string, List<List<string>>>> groupLayout = this.GetCurrentViewLayout(viewXML, controlList);

                    arrFields = sSelectedFields.Split('|');
                    arrCaptions = sSelectedFieldCaptions.Split('|');
                    arrHelps = sSelectedFieldHelp.Split('|');
                    if (sSelectedFieldReadOnly != null)
                        arrReadOnly = sSelectedFieldReadOnly.Split('|');
                    objXMLParentEle = objXMLFormEle;
                    int index = default(int);
                    string helpText = string.Empty;
                    string powerViewReadOnly = string.Empty;
                    foreach (Tuple<string, List<List<string>>> group in groupLayout)
                    {
                        sGroupName = group.Item1;
                        index = Array.IndexOf(arrFields, sGroupName);
                        sGroupTitle = arrCaptions[index];
                        objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//group[@name='" + sGroupName + "']");
                        if (objXMLControlEle != null)
                        {
                            objXMLControlEle.SetAttribute("name", sGroupName);
                            objXMLControlEle.SetAttribute("title", ModifyGroupTitle(sGroupTitle));
                            objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);
                        }
                        else
                        {
                            objXMLEle = objXMLForm.CreateElement("group");
                            objXMLEle.SetAttribute("name", sGroupName);
                            objXMLEle.SetAttribute("title", ModifyGroupTitle(sGroupTitle));
                        }
                        if (objXMLForm.SelectNodes("//group").Count == 0)
                        {
                            objXMLEle.SetAttribute("selected", "1");
                            if (bAdminTracking)
                                objXMLFormEle.AppendChild(objXMLEle);
                            else
                                objXMLFormEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//toolbar"));
                        }
                        else
                        {
                            objXMLFormEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//group")[objXMLForm.SelectNodes("//group").Count - 1]);
                        }

                        objXMLParentEle = objXMLEle;
                        foreach (List<string> displayColumn in group.Item2)
                        {
                            objXMLEle = objXMLForm.CreateElement("displaycolumn");
                            objXMLParentEle.AppendChild(objXMLEle);
                            objXMLParentEle = objXMLEle;
                            foreach (string control in displayColumn)
                            {
                                index = Array.IndexOf(arrFields, control);
                                string caption = arrCaptions[index];
                                bool skipControl = false;
                                if (caption.Length > 4 && (caption.Substring(0, 5).Equals("[LB* ") || caption.Substring(0, 5).Equals("[HS* ")))
                                {
                                    skipControl = true;
                                }

                                if (!skipControl)
                                {
                                    if (caption.Length > 4 && caption.Substring(0, 5).Equals("[MS* "))
                                    {
                                        objXMLEle = objXMLForm.CreateElement("control");
                                        objXMLEle.SetAttribute("name", control);
                                        objXMLEle.SetAttribute("type", "message");
                                        objXMLEle.SetAttribute("title", caption.Substring(5, caption.Length - 10));
                                        objXMLParentEle.AppendChild(objXMLEle);
                                    }
                                    else
                                    {
                                        objXMLEle = CopyXMLElement((XmlElement)objXMLlstFields.SelectSingleNode("//control[@name='" + control + "']"), objXMLForm);
                                        if (object.ReferenceEquals(objXMLEle, null) && control.StartsWith("singlerow"))
                                        {
                                            objXMLEle = CopyXMLElement((XmlElement)objViewXML.SelectSingleNode("//control[@name='" + control + "']"), objXMLForm);
                                        }

                                        if (!object.ReferenceEquals(objXMLEle, null))
                                        {
                                            this.UpdateControl(objXMLEle, arrFields, arrCaptions, arrHelps, arrReadOnly, control);
                                            objXMLParentEle.AppendChild(objXMLEle);
                                            if (controlGroups.ContainsKey(control))
                                            {
                                                objXMLParentEle = objXMLEle;
                                                foreach (string controlGroup in controlGroups[control])
                                                {
                                                    objXMLEle = CopyXMLElement((XmlElement)objXMLlstFields.SelectSingleNode("//control[@name='" + controlGroup + "']"), objXMLForm);
                                                    this.UpdateControl(objXMLEle, arrFields, arrCaptions, arrHelps, arrReadOnly, controlGroup);
                                                    objXMLParentEle.AppendChild(objXMLEle);
                                                }
                                                objXMLParentEle = objXMLParentEle.ParentNode as XmlElement;
                                            }
                                        }

                                    }
                                }
                            }
                            objXMLParentEle = objXMLParentEle.ParentNode as XmlElement;
                        }
                    }

                    // Copy the Controls of Type Id from base xml to the view xml
                    XmlElement objElemForm = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                    XmlNodeList objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='id']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='hidden']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    objXmlNodeList = objXMLlstFields.SelectNodes("//control[@type='javascript']");

                    if (objXmlNodeList != null)
                    {
                        foreach (XmlNode objXMLNode in objXmlNodeList)
                        {
                            objElemForm.AppendChild(objXMLForm.ImportNode(objXMLNode, true));
                        }
                    }

                    if (sFormName.StartsWith("admintracking"))
                    {
                        if (objXMLForm.SelectNodes("//control[@name='btnGoTo']").Count == 2)
                        {
                            XmlNode objCtrl = objXMLForm.SelectSingleNode("/form/control[@name='btnGoTo']");
                            if (objCtrl != null)
                            {
                                objCtrl.ParentNode.RemoveChild(objCtrl);
                            }
                            objCtrl = objXMLForm.SelectSingleNode("/form/control[@name='recordid']");
                            if (objCtrl != null)
                            {
                                objCtrl.ParentNode.RemoveChild(objCtrl);
                            }
                        }
                    }

                    //Getting the selected buttons
                    sSelectedButtons = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Buttons")).InnerText;
                    sSelectedButtonCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ButtonCaptions")).InnerText;

                    arrFields = sSelectedButtons.Split('|');
                    arrCaptions = sSelectedButtonCaption.Split('|');
                    if (arrFields.Length > 0 && arrCaptions.Length > 0)
                    {
                        objXMLParentEle = (XmlElement)objXMLForm.GetElementsByTagName("form").Item(0);
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//button[@name='" + arrFields[i] + "']");

                            if (objXMLControlEle == null)
                            {
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//buttonscript[@name='" + arrFields[i] + "']");
                                buttonScript = true;
                            }

                            if (objXMLControlEle != null)
                            {
                                objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);

                                if (!buttonScript)
                                {
                                    if (objXMLForm.SelectNodes("//button").Count == 0 && objXMLForm.SelectNodes("//buttonscript").Count == 0)
                                    {
                                        objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//section"));
                                    }
                                    else
                                    {
                                        if (isPrevbuttonScript)
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//buttonscript")[objXMLForm.SelectNodes("//buttonscript").Count - 1]);
                                        }
                                        else
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//button")[objXMLForm.SelectNodes("//button").Count - 1]);
                                        }
                                    }
                                    isPrevbuttonScript = false;
                                }
                                else 
                                {

                                    if (objXMLForm.SelectNodes("//buttonscript").Count == 0 && objXMLForm.SelectNodes("//button").Count == 0)
                                    {
                                        objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectSingleNode("//section"));
                                    }
                                    else
                                    {
                                        if (isPrevbuttonScript)
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//buttonscript")[objXMLForm.SelectNodes("//buttonscript").Count - 1]);
                                        }
                                        else
                                        {
                                            objXMLParentEle.InsertAfter(objXMLEle, objXMLForm.SelectNodes("//button")[objXMLForm.SelectNodes("//button").Count - 1]);
                                        }

                                    }
                                    isPrevbuttonScript = true;
                                }

                                objXMLEle.SetAttribute("title", arrCaptions[i].ToString());
                            }
                            buttonScript = false;
                        }
                    }

                    sSelectedToolBar = ((XmlElement)p_objXMLDocument.SelectSingleNode("//Toolbar")).InnerText;
                    sSelectedToolBarCaption = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ToolbarCaptions")).InnerText;

                    arrFields = sSelectedToolBar.Split('|');
                    arrCaptions = sSelectedToolBarCaption.Split('|');

                    StringBuilder sbCustomButtonList = new StringBuilder();
                    XmlNodeList xCustomButtons = objXMLlstFields.SelectNodes("//toolbar/button[@type='customButton']");
                    foreach (XmlNode xCustomButton in xCustomButtons)
                    {
                        if (xCustomButton.Attributes["name"] != null && !string.IsNullOrEmpty(xCustomButton.Attributes["name"].Value))
                        {
                            sbCustomButtonList.Append(xCustomButton.Attributes["name"].Value).Append("|");
                        }
                    }

                    if (arrFields.Length > 0 && arrCaptions.Length > 0)
                    {
                        objXMLParentEle = (XmlElement)objXMLForm.GetElementsByTagName("toolbar").Item(0);
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            if (sbCustomButtonList.ToString().Contains(arrFields[i] + "|") && !string.IsNullOrEmpty(arrFields[i].ToString()))
                            {
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//toolbar/button[@name='" + arrFields[i] + "']");
                            }
                            else
                            {                         
                                objXMLControlEle = (XmlElement)objXMLlstFields.SelectSingleNode("//toolbar/button[@type='" + arrFields[i].ToString() + "']");
                            }

                            if (objXMLControlEle != null)
                            {                              
                                objXMLEle = CopyXMLElement(objXMLControlEle, objXMLForm);
                                objXMLParentEle.AppendChild(objXMLEle);
                                objXMLEle.SetAttribute("title", arrCaptions[i].ToString());
                            }
                        }
                    }

                    if (Conversion.ConvertStrToInteger(((XmlElement)objXMLForm.SelectSingleNode("//form")).GetAttribute("viewid")) == 0)
                    {
                        ((XmlElement)objXMLForm.SelectSingleNode("//form")).SetAttribute("viewid", sViewId.ToString());
                    }

                    if (!object.ReferenceEquals(objXMLForm.SelectSingleNode("//form"), null))
                    {
                        ((XmlElement)objXMLForm.SelectSingleNode("//form")).SetAttribute("modifiedinux", "true");
                    }


                    bool rightChildNvg = Conversion.ConvertStrToBool(((XmlElement)objViewXML.SelectSingleNode("//form")).GetAttribute("rightchildnvg"));
                    if (rightChildNvg)
                    {
                        ((XmlElement)objXMLForm.SelectSingleNode("//form")).SetAttribute("rightchildnvg", rightChildNvg.ToString());
                    };                                                              

                    objXMLForm = UpdateColRowSpan<XmlDocument>(objXMLForm);
                    sViewXML = objXMLForm.OuterXml;
                    objDbConnection = DbFactory.GetDbConnection(m_netViewFormsConnString);
                    objDbConnection.Open();
                    sbSql.Remove(0, sbSql.Length);
                    objCmd = objDbConnection.CreateCommand();
                    DbParameter uxView = objCmd.CreateParameter();
                    uxView.Direction = ParameterDirection.Input;
                    uxView.Value = sViewXML;
                    uxView.ParameterName = "UX_VIEW";
                    uxView.SourceColumn = "UX_VIEW_XML";
                    objCmd.Parameters.Add(uxView);

                    sbSql.AppendFormat("UPDATE NET_VIEW_FORMS SET LAST_UPDATED = '{0}', UX_VIEW_XML=~UX_VIEW~ WHERE DATA_SOURCE_ID = {1} AND VIEW_ID={2} AND LOWER(FORM_NAME) = '{3}'"
                        , System.DateTime.Now.ToString("yyyyMMddHHmmss")
                        , s_DataSourceId
                        , sViewId
                        , (sFormName + sExt).ToLower());

                    objCmd.CommandText = sbSql.ToString();
                    objCmd.ExecuteNonQuery();
                    if (objDbConnection != null)
                    {
                        objDbConnection.Dispose();
                    }
                }
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVFormEdit.Save.Error", m_iClientId), p_objEx); 
            }
            finally
            {
                sbSql = null;
                objCmd = null;
                if (objReader != null)
                {
                    if (!(objReader.IsClosed))
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }
                if (objDbConnection != null)
                {
                    if (objDbConnection.State == ConnectionState.Open)
                    {
                        objDbConnection.Close();
                    }
                    objDbConnection.Dispose();
                }
                objXMLControlEle = null;
                objXMLParentEle = null;
                objXMLForm = null;
                objXMLEle = null;
                objXMLlstFields = null;
                objSelectElement = null;
            }
        }

        private void UpdateControl(XmlElement objXMLEle, string[] arrFields, string[] arrCaptions, string[] arrHelps, string[] arrReadOnly, string controlName)
        {
            int index = Array.IndexOf(arrFields, controlName);
            string caption = index > 0 ? arrCaptions[index] : string.Empty;
            string controlType = objXMLEle.GetAttribute("type");
            if (controlType == "controlgroup")
            {
                return;
            }
            else if (controlType == "labelonly" && (objXMLEle.GetAttribute("name") == "labelonly1" || objXMLEle.GetAttribute("name") == "labelonly2" || objXMLEle.GetAttribute("name") == "labelonly3"))
            {
                objXMLEle.SetAttribute("title", string.Empty);
                return;
            }
            else if (string.Compare(objXMLEle.GetAttribute("type"), "gridandbuttons", true) == 0 || string.Compare(objXMLEle.GetAttribute("type"), "Grid", true) == 0)
            {
                caption = caption.Replace("-", "");
                if (!string.IsNullOrEmpty(caption))
                {
                    objXMLEle.SetAttribute("gridtitle", caption);
                    objXMLEle.SetAttribute("pvtitle", caption);
                }
                else
                {
                    objXMLEle.SetAttribute("pvtitle", objXMLEle.GetAttribute("gridtitle"));
                }
            }
            else if (controlType == "radio")
            {
                objXMLEle.SetAttribute("label", caption.Replace("-", ""));
            }
            else if (controlType == "textlabel")
            {
                objXMLEle.InnerText = caption;
            }
            else if (controlType.Equals("phonetype"))
            {
                objXMLEle.SetAttribute("ignorelabel", "true");
            }
            else if (!string.IsNullOrEmpty(caption))
            {
                if (caption.IndexOf("+") == 0)
                {
                    if (object.ReferenceEquals(objXMLEle.GetAttributeNode("pvtitle"), null))
                    {
                        objXMLEle.SetAttribute("title", caption.Replace("+", string.Empty));
                    }

                    if (objXMLEle.GetAttribute("required").Equals("yes"))
                    {
                        objXMLEle.SetAttribute("required", "yes");
                    }
                }
                else
                {
                    objXMLEle.SetAttribute("title", caption);
                }

                if (caption.Length > 2 && caption.Substring(0, 2).Equals("- "))
                {
                    caption = caption.Substring(2);
                    if (objXMLEle.GetAttribute("required") != "yes")
                    {
                        objXMLEle.SetAttribute("required", "yes");
                    }
                    objXMLEle.SetAttribute("title", caption);
                }
            }

            string powerViewReadOnly = index > 0 ? arrReadOnly[index] : string.Empty;
            if (powerViewReadOnly.Equals("true", StringComparison.InvariantCultureIgnoreCase))
            {
                objXMLEle.SetAttribute("PowerViewReadOnly", "true");
            }

            string helpText = index > 0 ? arrHelps[index] : string.Empty;
            if (!string.IsNullOrEmpty(helpText))
            {
                objXMLEle.SetAttribute("helpmsg", helpText);
            }
        }

        /// <summary>
        /// Gets the current view layout.
        /// </summary>
        /// <param name="viewXML">The view XML.</param>
        /// <param name="missingControlList">The missing control list.</param>
        /// <returns>
        /// current view layout
        /// </returns>
        private List<Tuple<string, List<List<string>>>> GetCurrentViewLayout(string viewXML, List<string> missingControlList)
        {
            List<Tuple<string, List<List<string>>>> groups = new List<Tuple<string, List<List<string>>>>();
            if (string.IsNullOrEmpty(viewXML))
            {
                return groups;
            }

            missingControlList = missingControlList.Where(x => !string.IsNullOrEmpty(x)).ToList(); 
            XDocument viewXMLDocument = XDocument.Parse(viewXML);
            XElement root = viewXMLDocument.Document.Root;
            List<string> toolBarButtons = !object.ReferenceEquals(root.Element("toolbar"), null) ? root.Element("toolbar").Elements("button").Select(x => x.Attribute("type").Value).ToList() : new List<string>();
            List<string> rightSideList = root.Elements("button").Count() > 0 ? viewXMLDocument.Document.Elements("button").Select(x => x.Attribute("name").Value).ToList() : new List<string>();
            Tuple<string, List<List<string>>> group = null;
            root.Elements("group").ToList().ForEach
                (x =>
               {
                   if (!object.ReferenceEquals(x.Attribute("name"), null) && missingControlList.Contains(x.Attribute("name").Value))
                   {
                       List<List<string>> displayColumns = new List<List<string>>();
                       x.Elements("displaycolumn").ToList().ForEach(
                           displayColumn =>
                           {
                               List<string> controlList = displayColumn.Elements("control").Where(control => !object.ReferenceEquals(control.Attribute("name"), null)).Select(control => control.Attribute("name").Value).ToList();
                               List<string> hiddenControls = controlList.FindAll(control => !missingControlList.Contains(control));
                               hiddenControls.ForEach(control => { controlList.Remove(control); });
                               controlList.ForEach(control => { missingControlList.Remove(control); });
                               displayColumns.Add(controlList);
                           }
                           );
                       missingControlList.Remove(x.Attribute("name").Value);
                       group = Tuple.Create(x.Attribute("name").Value, displayColumns);
                       groups.Add(group);
                   }
               }
                );

            root.Descendants("control").Where(control => !object.ReferenceEquals(control.Attribute("type"), null) && control.Attribute("type").Value.Equals("controlgroup")).ToList().ForEach(
                controlGroup =>
                {
                    List<string> controlList = controlGroup.Elements("control").Where(control => !object.ReferenceEquals(control.Attribute("name"), null)).Select(control => control.Attribute("name").Value).ToList();
                    List<string> hiddenControls = controlList.FindAll(control => !missingControlList.Contains(control));
                    hiddenControls.ForEach(control => { controlList.Remove(control); });
                    controlList.ForEach(control => { missingControlList.Remove(control); });
                    controlGroups.Add(controlGroup.Attribute("name").Value, controlList);
                }
                );

            if (missingControlList.Count > 0)
            {
                Tuple<string, List<List<string>>> lastGroup = groups.LastOrDefault();
                if (!object.ReferenceEquals(lastGroup, null))
                {
                    for (int i = 0; i <= missingControlList.Count / 4; i++)
                    {
                        List<string> controlList = missingControlList.Skip(i * 4).Take(4).ToList();
                        lastGroup.Item2.Add(controlList);
                    }
                }
            }

            return groups;
        }

        private string AddSuppToUXExplicitView(string viewXml, string uxViewXml)
        {
            if (string.IsNullOrEmpty(viewXml))
            {
                return uxViewXml;
            }

            XmlDocument dom = new XmlDocument();
            dom.LoadXml(viewXml);
            XmlNodeList xNodeList = dom.SelectNodes("//form//control[starts-with(@name,'supp_')]");

            XmlDocument objUpdXml = new XmlDocument();
            objUpdXml.LoadXml(uxViewXml);

            if (!object.ReferenceEquals(dom.SelectSingleNode("//form//group[@name='suppgroup']"), null))
            {
                XmlElement xElement = dom.CreateElement("group");

                foreach (XmlAttribute xAttr in dom.SelectSingleNode("//form//group[@name='suppgroup']").Attributes)
                {
                    xElement.SetAttribute(xAttr.Name, xAttr.Value);
                }

                XmlNode xDispNode = dom.CreateNode(XmlNodeType.Element, "displaycolumn", string.Empty);
                xElement.AppendChild(xDispNode);

                foreach (System.Xml.XmlNode xNode in xNodeList)
                {
                    xDispNode.AppendChild(xNode);
                }

                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(TransformView(xElement.OuterXml));
                xElement.InnerXml = xdoc.SelectSingleNode("//group").InnerXml;
                XmlNode finalNode = objUpdXml.ImportNode(xElement, true);
                objUpdXml.DocumentElement.AppendChild(finalNode);
            }

            return objUpdXml.OuterXml;
        }

        /// <summary>
        /// Transforms the view.
        /// </summary>
        /// <param name="viewXml">The view XML.</param>
        /// <returns></returns>
        private string TransformView(string viewXml)
        {
            string transformedView = string.Empty;
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            XElement element = new XElement("form");
            XElement group = XElement.Parse(viewXml);
            element.Add(group);
             
            UXXsltTransform.Transform(element.CreateReader(), xslArg, sw);
            group = XElement.Parse(sw.ToString());
            if (!object.ReferenceEquals(group, null) && !object.ReferenceEquals(group.Descendants("group"), null) && group.Descendants("group").Count() > 0)
            {
                transformedView = group.Descendants("group").FirstOrDefault().ToString();
            }

            return transformedView;
        }

        /// <summary>
        /// Updates the ux view.
        /// </summary>
        /// <param name="p_objXMLDocument">The p object XML document.</param>
        /// <param name="uxFormXML">The ux form XML.</param>
        /// <returns>The updated UX powerview.</returns>
        private XDocument UpdateUXView(XmlDocument p_objXMLDocument, string uxFormXML, string viewXml)
        {
            string[] arrFields = default(string[]);
            string[] arrCaptions = default(string[]);
            string[] arrHelps = default(string[]);
            string[] arrReadOnly = default(string[]);
            string[] arrToolBar = default(string[]);
            string[] arrToolBarCaption = default(string[]);

            string[] arrNavigationBtns = default(string[]);
            string[] arrNavigationBtnCaption = default(string[]);
            string sKeyName = string.Empty;
            string sFormTitle = string.Empty;
            string viewId = string.Empty;

            XmlNode node = default(XmlNode);
            XElement element = default(XElement);

            uxFormXML = AddSuppToUXExplicitView(viewXml, uxFormXML);

            XDocument uxView = XDocument.Parse(uxFormXML);
            element = (from x in uxView.Descendants("form") select x).FirstOrDefault() as XElement;
            sKeyName = element.Attribute("name").Value;

            XmlElement objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//RowId");
            viewId = objSelectElement.InnerText;

            if (strDictResourceValues != null)
            {
                strDictResourceValues.TryGetValue(sKeyName, out sFormTitle);
            }
            else
            {
                sFormTitle = Convert.ToString(DbFactory.ExecuteScalar(m_netViewFormsConnString, string.Format(@"SELECT DISTINCT LR.RESOURCE_VALUE FROM LOCAL_RESOURCE LR
                                    INNER JOIN PAGE_INFO PI ON PI.PAGE_ID = LR.PAGE_ID 
                                    INNER JOIN NET_VIEWS NV ON NV.LANGUAGE_CODE=LR.LANGUAGE_ID
                                    WHERE PI.PAGE_NAME = '{0}' AND LR.RESOURCE_KEY='{1}' ", sKeyName + ".aspx", sKeyName)));
            }
            if (!string.IsNullOrEmpty(sFormTitle))
            {
                if (element != null)
                {
                   element.SetAttributeValue("title", sFormTitle);
                }
            }

            if (!string.IsNullOrEmpty(viewId))
            {
                if (element != null)
                {
                    element.SetAttributeValue("viewid", viewId);
                }
            }

            node = p_objXMLDocument.SelectSingleNode("//Fields");
            if (!object.ReferenceEquals(node, null))
            {
                arrFields = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//Captions");
            if (!object.ReferenceEquals(node, null))
            {
                arrCaptions = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//Helps");
            if (!object.ReferenceEquals(node, null))
            {
                arrHelps = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//ReadOnly");
            if (!object.ReferenceEquals(node, null))
            {
                arrReadOnly = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//Toolbar");
            if (!object.ReferenceEquals(node, null))
            {
                arrToolBar = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//ToolbarCaptions");
            if (!object.ReferenceEquals(node, null))
            {
                arrToolBarCaption = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//ButtonCaptions");
            if (!object.ReferenceEquals(node, null))
            {
                arrNavigationBtnCaption = node.InnerText.Split('|');
            }

            node = p_objXMLDocument.SelectSingleNode("//Buttons");
            if (!object.ReferenceEquals(node, null))
            {
                arrNavigationBtns = node.InnerText.Split('|');
            }

            for (int i = 0; i < arrFields.Length; i++)
            {
                if (arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0, 5).Equals("[*** "))
                {
                    element = uxView.Descendants("group").Where(x => !object.ReferenceEquals(x.Attribute("name"), null) && x.Attribute("name").Value.Equals(arrFields[i])).FirstOrDefault();
                    if (!object.ReferenceEquals(element, null))
                    {
                        element.SetAttributeValue("title", ModifyGroupTitle(arrCaptions[i]));
                    }
                }
                else if (arrCaptions[i].ToString().Length > 4 && arrCaptions[i].ToString().Substring(0, 5).Equals("[MS* "))
                {
                    element = uxView.Descendants("control").Where(x => !object.ReferenceEquals(x.Attribute("name"), null) && x.Attribute("name").Value.Equals(arrFields[i])).FirstOrDefault();
                    if (!object.ReferenceEquals(element, null))
                    {
                        element.SetAttributeValue("title", arrCaptions[i].ToString().Substring(5, arrCaptions[i].ToString().Length - 10));
                    }
                }
                else
                {
                    element = uxView.Descendants("control").Where(x => !object.ReferenceEquals(x.Attribute("name"), null) && x.Attribute("name").Value.Equals(arrFields[i])).FirstOrDefault();
                    if (!object.ReferenceEquals(element, null))
                    {
                        element.SetAttributeValue("title", arrCaptions[i].Replace("-", ""));

                        if(arrCaptions[i].Length > 2 && arrCaptions[i].Substring(0, 2).Equals("- ")){
                            element.SetAttributeValue("required", "yes");
                        }
                        
                        if (!object.ReferenceEquals(arrHelps, null) && !string.IsNullOrEmpty(arrHelps[i]))
                        {
                            element.SetAttributeValue("helpmsg", arrHelps[i]);
                        }

                        if (arrReadOnly != null && arrReadOnly.Length == arrCaptions.Length && arrReadOnly[i].Equals("true", StringComparison.InvariantCultureIgnoreCase))
                        {
                            element.SetAttributeValue("PowerViewReadOnly", "true");
                        }
                    }
                    element = uxView.Descendants("button").Where(x => !object.ReferenceEquals(x.Attribute("parentcontrolfield"), null) && x.Attribute("parentcontrolfield").Value.Equals(arrFields[i])).FirstOrDefault();
                    if (!object.ReferenceEquals(element, null) && !string.IsNullOrEmpty(arrCaptions[i]))
                    {
                        element.SetAttributeValue("title", arrCaptions[i]);
                    }
                }
            }

            for (int i = 0; i < arrToolBar.Length; i++)
            {
                XElement toolBar = uxView.Descendants("toolbar").FirstOrDefault();

                element = toolBar.Descendants("button").Where(x => !object.ReferenceEquals(x.Attribute("type"), null) && x.Attribute("type").Value.Equals(arrToolBar[i])).FirstOrDefault();

                if (!object.ReferenceEquals(element, null) && !string.IsNullOrEmpty(arrToolBarCaption[i]))
                {
                    element.SetAttributeValue("title", arrToolBarCaption[i]);
                }
                else
                {
                    element = uxView.Descendants("button").Where(x => !object.ReferenceEquals(x.Attribute("parentcontrolfield"), null) && x.Attribute("parentcontrolfield").Value.Equals(arrToolBar[i])).FirstOrDefault();
                    if (!object.ReferenceEquals(element, null) && !string.IsNullOrEmpty(arrToolBarCaption[i]))
                    {
                        element.SetAttributeValue("title", arrToolBarCaption[i]);
                    }
                }
            }

            for (int i = 0; i < arrNavigationBtns.Length; i++)
            {

                 element = uxView.Descendants("button").Where(x => !object.ReferenceEquals(x.Attribute("name"), null) && x.Attribute("name").Value.Equals(arrNavigationBtns[i])).FirstOrDefault();
                if (!object.ReferenceEquals(element, null) && !string.IsNullOrEmpty(arrNavigationBtnCaption[i]))
                {
                    element.SetAttributeValue("title", arrNavigationBtnCaption[i]);
                }

            }

            return uxView;
        }

        internal XmlDocument GetDefaultAdmView(string p_sAdm)
		{
            XmlNode objNod = null;
            XmlNode objGrpNod = null;
            XmlNode objNewDisp = null;
            XmlElement objNewElm = null;
			DbReader objReader=null;
			XmlDocument objGrp=new XmlDocument(); 
			XmlDocument objXMLFormDoc = new XmlDocument();
			string sAdm="";
			string sViewXML="";
            string queryString = string.Empty;
            string url = string.Empty;
            try
            {
                string[] arr = p_sAdm.Split('%');
                if (arr.Length == 1)
                    arr = p_sAdm.Split('|');

                if (arr.Length <= 1)
                    return null;
                if (arr[1].EndsWith(".xml"))
                    sAdm = arr[1].Substring(0, arr[1].Length - 4);
                else
                    sAdm = arr[1];

                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, "SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                if (objReader != null)
                {
                    if (objReader.Read())
                        sViewXML = objReader["VIEW_XML"].ToString();
                    objReader.Dispose();
                }
                objXMLFormDoc.LoadXml(sViewXML);
                
                queryString = "conStr=" + m_sConnString + "&clientId=" + m_iClientId + "&tableName=" + sAdm;
                url = "riskmasterapi/datamodel/admdata?" + queryString;
                var admXml = UTILITY.GetDatamodel(configKeys.GetValue<string>("BaseUrl") + url);

                objGrp.LoadXml(admXml.ToString());
                XmlElement newGrp = objXMLFormDoc.CreateElement("group");
                foreach (XmlAttribute atr in ((XmlElement)objGrp.SelectSingleNode("//group")).Attributes)
                    newGrp.SetAttribute(atr.Name, atr.Value);

                objXMLFormDoc.SelectSingleNode("//form").AppendChild(newGrp);
                newGrp.InnerXml = objGrp.SelectSingleNode("//group").InnerXml;
                objGrpNod = objXMLFormDoc.SelectSingleNode("/form/group[@name='admgroup']");
                objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='recordid']");
                if (objNod != null)
                {
                    objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                    objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                    objNewDisp.AppendChild(objNewElm);
                    objGrpNod.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                    objNod.ParentNode.RemoveChild(objNod);
                }
                objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='btnGoTo']");
                if (objNod != null)
                {
                    objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                    objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                    objNewDisp.AppendChild(objNewElm);
                    objGrpNod.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                    objNod.ParentNode.RemoveChild(objNod);
                }
                return objXMLFormDoc;
            }
            finally
            {
                if (objReader != null)
                {
                    if (!(objReader.IsClosed))
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }

            }
		}

        internal XmlDocument GetDefaultAdmUXView(string p_sAdm)
        {
            XmlNode objNod = null;
            XmlNode objGrpNod = null;
            XmlNode objNewDisp = null;
            XmlElement objNewElm = null;
            DbReader objReader = null;
            XmlDocument objGrp = new XmlDocument();
            XmlDocument objXMLFormDoc = new XmlDocument();
            string sAdm = "";
            string sViewXML = "";
            string queryString = string.Empty;
            string url = string.Empty;
            try
            {
               
                string[] arr = p_sAdm.Split('%');
                if (arr.Length == 1)
                    arr = p_sAdm.Split('|');

                if (arr.Length <= 1)
                    return null;
                if (arr[1].EndsWith(".xml"))
                    sAdm = arr[1].Substring(0, arr[1].Length - 4);
                else
                    sAdm = arr[1];

                objReader = DbFactory.GetDbReader(m_netViewFormsConnString, "SELECT UX_VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME='admintracking.xml' AND DATA_SOURCE_ID='" + s_DataSourceId + "'");
                if (objReader != null)
                {
                    if (objReader.Read())
                        sViewXML = objReader["UX_VIEW_XML"].ToString();
                    objReader.Dispose();
                }
                objXMLFormDoc.LoadXml(sViewXML);

                queryString = "conStr=" + m_sConnString + "&clientId=" + m_iClientId + "&tableName=" + sAdm;
                url = "riskmasterapi/datamodel/admdata?" + queryString;
                var admXml = UTILITY.GetDatamodel(configKeys.GetValue<string>("BaseUrl") + url);
                objGrp.LoadXml(admXml.ToString());
                XmlElement newGrp = objXMLFormDoc.CreateElement("group");
                foreach (XmlAttribute atr in ((XmlElement)objGrp.SelectSingleNode("//group")).Attributes)
                    newGrp.SetAttribute(atr.Name, atr.Value);

                objXMLFormDoc.SelectSingleNode("//form").AppendChild(newGrp);
                newGrp.InnerXml = objGrp.SelectSingleNode("//group").InnerXml;
                objGrpNod = objXMLFormDoc.SelectSingleNode("/form/group[@name='admgroup']");
                objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='recordid']");
                if (objNod != null)
                {
                    objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                    objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                    objNewDisp.AppendChild(objNewElm);
                    objGrpNod.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                    objNod.ParentNode.RemoveChild(objNod);
                }
                objNod = objXMLFormDoc.SelectSingleNode("//form/control[@name='btnGoTo']");
                if (objNod != null)
                {
                    objNewElm = CopyXMLElement((XmlElement)objNod, objXMLFormDoc);
                    objNewDisp = objXMLFormDoc.CreateElement("displaycolumn");
                    objNewDisp.AppendChild(objNewElm);
                    objGrpNod.InsertBefore(objNewDisp, objGrpNod.FirstChild);
                    objNod.ParentNode.RemoveChild(objNod);
                }
                return objXMLFormDoc;
            }
            finally
            {
                if (objReader != null)
                {
                    if (!(objReader.IsClosed))
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                }

            }
        }

        private string ModifyGroupTitle(string p_sTitle)
		{
			return p_sTitle.Replace("[***","").Replace("***]","").Trim();  
		}

       
        /// <summary>
        /// Getrequireds the tabs.
        /// </summary>
        /// <param name="p_objXmlOut">The p_obj XML out.</param>
        public void GetrequiredTabs(ref XmlDocument p_objXmlOut)
        {
            StringBuilder sbSql = new StringBuilder();
            XmlElement objSelectElement = (XmlElement)p_objXmlOut.SelectSingleNode("//PVList/RowId");
            string sViewId = objSelectElement.InnerText;
            string sXml = string.Empty;

            objSelectElement = (XmlElement)p_objXmlOut.SelectSingleNode("//PVFormEdit/FormName");
            string sFormName = objSelectElement.InnerText.Replace("%", "|").Replace(".xml", string.Empty) + "d.xml";

            sbSql.Append("SELECT VIEW_XML FROM NET_VIEW_FORMS WHERE VIEW_ID ="
                    + sViewId
                    + " AND LOWER(FORM_NAME)='"
                    + sFormName.ToLower()
                    + "' AND DATA_SOURCE_ID='"
                    + s_DataSourceId
                    + "'");
            using (DbReader objReader = DbFactory.GetDbReader(m_netViewFormsConnString, sbSql.ToString()))
            {
                if (objReader.Read())
                {
                    sXml = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_XML"));
                }
            }

            if (!string.IsNullOrEmpty(sXml))
            {
                XmlDocument objXMLForm = new XmlDocument();
                objXMLForm.LoadXml(sXml);
                objSelectElement = objXMLForm.SelectSingleNode("//form/internal[@name='txtRequiredTabs']") as XmlElement;
                if (objSelectElement != null)
                {
                    XmlElement objXMLTempEle = p_objXmlOut.SelectSingleNode("//form/group/FormRequiredTabs") as XmlElement;
                    objXMLTempEle.InnerText = objSelectElement.GetAttribute("value");
                }
            }
        }
        
        #endregion
    }
}
