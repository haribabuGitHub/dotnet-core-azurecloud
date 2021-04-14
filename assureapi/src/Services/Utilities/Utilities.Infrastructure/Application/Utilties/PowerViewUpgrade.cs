using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Text;
using System.Xml.Xsl;
using System.IO;
using Claims.Common;
using Claims.Db;
using System.Xml.Linq;
using System.Xml.XPath;
using Claims.ExceptionTypes;
using System.Collections;
using System.Collections.Generic;
using Claims.Models;
using Claims.Security;
using Claims.Cache;
using RMConfigurator = Claims.Common.RMConfigurator;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    #region PowerViewUpgrade XSL transformations
    public partial class PowerViewUpgrade
    {
        private static XslCompiledTransform xctFileTab = null;
        private static XslCompiledTransform xctFileTopDown = null;
        private static XslCompiledTransform xctFileTabReadOnly = null;
        private static XslCompiledTransform xctFileTopDownReadOnly = null;
        private static XslCompiledTransform xctControls = null;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Gets the XCT file tab.
        /// </summary>
        private XslCompiledTransform XctFileTab
        {
            get
            {
                if (PowerViewUpgrade.xctFileTab == null)
                {
                    PowerViewUpgrade.xctFileTab = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\form2Tab.xslt");
                    PowerViewUpgrade.xctFileTab.Load(sPath, sets, resolver);
                    //PowerViewUpgrade.xctFileTab.Load(typeof(form2Tab));
                }

                return PowerViewUpgrade.xctFileTab;
            }
        }

        /// <summary>
        /// Gets the XCT file top down.
        /// </summary>
        private XslCompiledTransform XctFileTopDown
        {
            get
            {
                if (PowerViewUpgrade.xctFileTopDown == null)
                {
                    PowerViewUpgrade.xctFileTopDown = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\form2.xslt");
                    PowerViewUpgrade.xctFileTopDown.Load(sPath, sets, resolver);
                    //PowerViewUpgrade.xctFileTopDown.Load(typeof(form2));
                }

                return PowerViewUpgrade.xctFileTopDown;
            }
        }

        /// <summary>
        /// Gets the XCT file tab read only.
        /// </summary>
        private XslCompiledTransform XctFileTabReadOnly
        {
            get
            {
                if (PowerViewUpgrade.xctFileTabReadOnly == null)
                {
                    PowerViewUpgrade.xctFileTabReadOnly = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\form2Tabreadonly.xslt");
                    PowerViewUpgrade.xctFileTabReadOnly.Load(sPath, sets, resolver);
                    //PowerViewUpgrade.xctFileTabReadOnly.Load(typeof(form2Tabreadonly));
                }
                return PowerViewUpgrade.xctFileTabReadOnly;
            }
        }

        /// <summary>
        /// Gets the XCT file top down read only.
        /// </summary>
        private XslCompiledTransform XctFileTopDownReadOnly
        {
            get
            {
                if (PowerViewUpgrade.xctFileTopDownReadOnly == null)
                {
                    PowerViewUpgrade.xctFileTopDownReadOnly = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\form2readonly.xslt");
                    PowerViewUpgrade.xctFileTopDownReadOnly.Load(sPath, sets, resolver);
                    //PowerViewUpgrade.xctFileTopDownReadOnly.Load(typeof(form2readonly));
                }
                return PowerViewUpgrade.xctFileTopDownReadOnly;
            }
        }

        /// <summary>
        /// Gets the XCT controls.
        /// </summary>
        private XslCompiledTransform XctControls
        {
            get
            {
                if (PowerViewUpgrade.xctControls == null)
                {
                    PowerViewUpgrade.xctControls = new XslCompiledTransform();
                    RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                    XsltSettings sets = new XsltSettings(true, true);
                    var resolver = new XmlUrlResolver();
                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\controls.xsl");
                    PowerViewUpgrade.xctControls.Load(sPath, sets, resolver);
                    //PowerViewUpgrade.xctControls.Load(typeof(controls));
                }
                return PowerViewUpgrade.xctControls;
            }
        }

        private string GroupAssocMapping = @"RMSUPPGA.XML";
        private string m_ViewConnString = string.Empty;
        private const char m_GAFieldValueDelimiter = ':';
        private const char m_GAServerControlNameDelimiter = ',';
        private const string m_GAFieldDelimiter = ";";
        private int m_iClientId = 0;
        private List<string> FormList = new List<string>();

        public PowerViewUpgrade(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            m_ViewConnString = ConnectionStringKeys.ViewDataSource;
        }

        public bool UpgradeXmlToAspx(bool bReadOnly, bool bTopDown, XmlDocument viewXml, string pageName, out StringBuilder convertedAspx, string connectString = "")
        {
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            string[] aspxPageName = new string[2];
            string sHtml = "";
            try
            {
                XmlDocument objDom = viewXml;
                XmlNode objNode = objDom.SelectSingleNode("//form");
                if (objNode.Attributes["formtype"] != null)
                {
                    if (objNode.Attributes["formtype"].Value.ToLower() == "gridpopup")
                    {
                        if (!bTopDown && !bReadOnly)
                        {
                            xslArg.AddParam("divClass", "", "full");
                        }
                        else if (!bTopDown && bReadOnly)
                        {
                            xslArg.AddParam("divClass", "", "full");
                        }
                        else if (bTopDown && !bReadOnly)
                        {
                            xslArg.AddParam("divClass", "", "full");
                        }
                        else if (bTopDown && bReadOnly)
                        {
                            xslArg.AddParam("divClass", "", "full");
                        }
                    }
                }

                else if (pageName.IndexOf("sentinel") > -1 && !bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "sentinel");
                }
                else if (pageName.IndexOf("sentinel") > -1 && bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "sentinel");
                }



                else if (pageName.IndexOf("admintracking") > -1 && !bReadOnly)
                {

                    xslArg.AddParam("divClass", "", "full");
                }
                else if (pageName.IndexOf("admintracking") > -1 && bReadOnly)
                {

                    xslArg.AddParam("divClass", "", "full");
                }

                else if (bTopDown && !bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "full");

                }
                else if (!bTopDown && !bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "half");

                }
                else if (bTopDown && bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "full");

                }
                else if (!bTopDown && bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "half");

                }

                // Call the function to remove the special characters from the XML
                ProcessXml(ref viewXml);

                // Get tab names and put into a hidden field
                GetTabNames(ref viewXml);

                // replace group association control field with actual field name
                GetGroupAssocFieldNames(ref viewXml);

                // get transformed results
                if (!bTopDown && !bReadOnly)
                {
                    XctFileTab.Transform(viewXml, xslArg, sw);
                }
                else if (!bTopDown && bReadOnly)
                {
                    XctFileTabReadOnly.Transform(viewXml, xslArg, sw);
                }
                else if (bTopDown && !bReadOnly)
                {

                    XctFileTopDown.Transform(viewXml, xslArg, sw);
                }
                else if (bTopDown && bReadOnly)
                {
                    XctFileTopDownReadOnly.Transform(viewXml, xslArg, sw);
                }
                aspxPageName = pageName.Split('.');
                convertedAspx = new StringBuilder("");
                convertedAspx.Append("<%@ Page Language=\"C#\" AutoEventWireup=\"true\" CodeBehind=\"");
                if (pageName.IndexOf("admintracking") > -1)
                {
                    convertedAspx.Append("admintracking");
                }
                else
                {
                    convertedAspx.Append(aspxPageName[0]);
                }
                convertedAspx.Append(".aspx.cs");
                if (pageName.IndexOf("admintracking") > -1)
                {
                    convertedAspx.Append("\"  Inherits=\"Riskmaster.UI.FDM.Admintracking"
                        + "\" ValidateRequest=\"false\" %>");
                }
                else
                {
                    convertedAspx.Append("\"  Inherits=\"Riskmaster.UI.FDM."
                        + aspxPageName[0].Substring(0, 1).ToUpper()
                        + aspxPageName[0].Substring(1)
                        + "\" ValidateRequest=\"false\" %>");
                }
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/CodeLookUp.ascx\" tagname=\"CodeLookUp\" tagprefix=\"uc\" %>");
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/UserControlDataGrid.ascx\" tagname=\"UserControlDataGrid\" tagprefix=\"dg\" %>");
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/MultiCodeLookup.ascx\" tagname=\"MultiCode\" tagprefix=\"uc\" %>");
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/PleaseWaitDialog.ascx\" tagname=\"PleaseWaitDialog\" tagprefix=\"uc\" %>");
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/SystemUsers.ascx\" tagname=\"SystemUsers\" tagprefix=\"cul\" %>");
                convertedAspx.Append("<%@ Register Assembly=\"MultiCurrencyCustomControl\" Namespace=\"MultiCurrencyCustomControl\"  TagPrefix=\"mc\" %>");
                convertedAspx.Append("<%@ Register src=\"~/UI/Shared/Controls/MultiSystemUsers.ascx\" tagname=\"MultiSystemUsers\" tagprefix=\"msu\" %>");
                convertedAspx.Append("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">");
                sHtml = sw.ToString().Replace("&amp;", "&");
                if (bTopDown)
                {
                    sHtml = sHtml.Replace("class=\"half\"", FindClass2Replace(aspxPageName[0] + ".xml"));
                }
                convertedAspx.Append(sHtml);
                sw.Close();
                return true;

            }

            catch (FileLoadException e)
            {
                throw new FileLoadException("A File Load exception has occured in upgrading the screen " + pageName + e.Message, e);

            }

            catch (FileNotFoundException e)
            {
                throw new FileNotFoundException("File not found has occured in upgrading the screen " + pageName + e.Message, e);

            }
            catch (IOException e)
            {
                throw new IOException("An IO exception has occured in upgrading the screen " + pageName + e.Message, e);

            }
            catch (Exception e)
            {
                throw new Exception("An exception has occured in upgrading the screen " + pageName + e.Message, e);

            }
            finally
            {
                if (sw != null)
                {
                    sw.Dispose();
                }
            }
        }
        /// <summary>
        /// Function for converting any xml tag in form of Aspx controls
        /// created by- Parijat, for dynamic Controls.
        /// </summary>
        /// <param name="bReadOnly">If the converted should be in form of read only.</param>
        /// <param name="bTopDown">If it has to be in form of top down layout.</param>
        /// <param name="viewXml">Xml document which needs to be converted.</param>
        /// <param name="divName">Any name Of div tag which is being converted</param>
        /// <param name="convertedAspx">The converted result in the form of ASPX controls.</param>
        /// <returns>bool</returns>
        public bool UpgradeXmlTagToAspxForm(bool bReadOnly, bool bTopDown, XmlDocument viewXml, string divName, out StringBuilder convertedAspx)
        {
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            string[] aspxPageName = new string[2];
            string sHtml = "";
            try
            {

                if (bTopDown && !bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "full");
                }
                else if (!bTopDown && !bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "half");
                }
                else if (bTopDown && bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "full");
                }
                else if (!bTopDown && bReadOnly)
                {
                    xslArg.AddParam("divClass", "", "half");

                }

                // Call the function to remove the special characters from the XML
                ProcessXml(ref viewXml);

                if (!bTopDown && !bReadOnly)
                {
                    XctFileTab.Transform(viewXml, xslArg, sw);
                }
                else if (!bTopDown && bReadOnly)
                {
                     
                    XctFileTabReadOnly.Transform(viewXml, xslArg, sw);
                }
                else if (bTopDown && !bReadOnly)
                {
                    XctFileTopDown.Transform(viewXml, xslArg, sw);
                }
                else if (bTopDown && bReadOnly)
                {
                   XctFileTopDownReadOnly.Transform(viewXml, xslArg, sw);
                }
                convertedAspx = new StringBuilder("");
                sHtml = sw.ToString().Replace("&amp;", "&");
                convertedAspx.Append(sHtml);
                sw.Close();
                return true;

            }

            catch (FileLoadException e)
            {
                throw new FileLoadException("A File Load exception has occured in upgrading the division " + divName + e.Message, e);

            }

            catch (FileNotFoundException e)
            {
                throw new FileNotFoundException("File not found has occured in upgrading the division " + divName + e.Message, e);

            }
            catch (IOException e)
            {
                throw new IOException("An IO exception has occured in upgrading the division " + divName + e.Message, e);

            }
            catch (Exception e)
            {
                throw new Exception("An exception has occured in upgrading the division " + divName + e.Message, e);

            }
            finally
            {
                if (sw != null)
                {
                    sw.Dispose();
                }
            }
        }
        /// <summary>
        /// Function for fetching of Jurisdictional data in form of Aspx stored in the database
        /// </summary>
        /// <param name="stateID"></param>
        /// <param name="jurisdictionalAspx"></param>
        /// <returns></returns>
        public static bool FetchJurisdictionalData(int stateID, int p_iDsnid, out string jurisdictionalAspx, int p_iClientId, IConfiguration appConfigKeys, ConnectionStrings conStr)
        {
            StringBuilder sbSql = null;
            DbReader objReader = null;
            string sViewConnString = String.Empty;
            try
            {
                sbSql = new StringBuilder();
                sViewConnString = conStr.ViewDataSource;
                jurisdictionalAspx = String.Empty;
                sbSql.Append("SELECT PAGE_CONTENT FROM JURIS_VIEWS WHERE STATE_ID =" + stateID.ToString() + " AND DATA_SOURCE_ID = " + p_iDsnid.ToString());
                using (objReader = DbFactory.GetDbReader(sViewConnString, sbSql.ToString()))
                {
                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            jurisdictionalAspx = objReader["PAGE_CONTENT"].ToString();
                        }
                    }
                }

                return true;

            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException("An error occured while fetching jurisdictional data.", p_objEx);
            }
            finally
            {

                sbSql = null;
                if (objReader != null)
                    objReader.Dispose();
            }
        }

        public bool UpgradeXmlTagToAspxFormJuris(bool bReadOnly, bool bTopDown, XmlDocument viewXml, string divName, out StringBuilder convertedAspx)
        {
            string strJuris = string.Empty;
            string strFinal = string.Empty;
            XmlDocument xmldoc = viewXml;
            XmlNodeList xnodelist = xmldoc.SelectNodes("//group/displaycolumn/control[@required='yes']");
            foreach (XmlNode xnode in xnodelist)
            {
                strJuris = xnode.SelectSingleNode("@name").Value;
                if (xnode.Attributes["type"].Value == "code")
                {
                    strJuris = strJuris + "_codelookup";
                }
                strFinal = strFinal + "|" + strJuris;
            }
            if (strFinal != "")
            {
                strFinal = strFinal.Remove(0, 1);
            }
            XmlElement objElemTemp = null;
            objElemTemp = xmldoc.CreateElement("internal");
            objElemTemp.SetAttribute("type", "hidden");
            objElemTemp.SetAttribute("name", "sysRequied_juris");
            objElemTemp.SetAttribute("value", strFinal);
            xmldoc.FirstChild.AppendChild(objElemTemp);
            XsltArgumentList xslArg = new XsltArgumentList();
            StringWriter sw = new StringWriter();
            string[] aspxPageName = new string[2];
            string sHtml = "";

            try
            {

                xslArg.AddParam("divClass", "", "completrow");

                // Call the function to remove the special characters from the XML
                ProcessXml(ref viewXml);

                XctControls.Transform(viewXml, xslArg, sw);
                convertedAspx = new StringBuilder("");
                sHtml = sw.ToString().Replace("&amp;", "&");
                convertedAspx.Append(sHtml);
                sw.Close();
                return true;
            }
            catch (FileLoadException e)
            {
                throw new FileLoadException("A File Load exception has occured in upgrading the division " + divName + e.Message, e);
            }
            catch (FileNotFoundException e)
            {
                throw new FileNotFoundException("File not found during has occured in upgrading the division " + divName + e.Message, e);
            }
            catch (IOException e)
            {
                throw new IOException("An IO exception has occured in upgrading the division " + divName + e.Message, e);
            }
            catch (Exception e)
            {
                throw new Exception("An exception has occured in upgrading the division " + divName + e.Message, e);
            }
            finally
            {
                if (sw != null)
                {
                    sw.Dispose();
                }
            }
        }

        /// <summary>
        ///  Pages like Reserve Current has all the controls with popuprow
        ///  We need to update the csupplementals with same class
        /// </summary>
        /// <returns></returns>
        public string FindClass2Replace(string sFormName)
        {
            string sClass2Replace = "class=\"completerow\"";

            if (FormsWithPopupRow().Contains(sFormName))
                sClass2Replace = "class=\"popuprow\"";

            return sClass2Replace;
        }
        private List<string> FormsWithPopupRow()
        {
            FormList.Add("reservecurrent.xml");

            return FormList;
        }
    }
    #endregion

    #region PowerViewUpgrade View Definition Upgrades
    public partial class PowerViewUpgrade
    {

        /// <summary>
        /// Adds the suppliments information to the xml from net_view_forms
        /// </summary>
        /// <returns>XmlDocument containing form detials</returns>
        public static void UpgradeSupplementalFields(string p_sConnString, XmlDocument p_objXMLDocument, XmlDocument p_objXMLJuris, PowerViewMode CurrentMode, string sJurisTableName, UpgradeSection CurrentUpgrade, int p_iClientId, IConfiguration appConfigKeys, ConnectionStrings conStr)
        {
            string suppObject = string.Empty;
            string adminObject = string.Empty;
            XmlElement objSuppGrp = null;
            XmlDocument objSuppDoc = null;
            string queryString = string.Empty;
            string url = string.Empty;
            string sTableName = string.Empty, sLOBForPowerView = string.Empty;
            try
            {
                objSuppDoc = new XmlDocument();

                //We do not want to execute this if the function is called from Jurisdictional
                // As we do not have to update the claimwc.xml we do not have p_objXMLDocument in that case
                if (CurrentMode != PowerViewMode.JURIS)
                {
                    sTableName = ((XmlElement)p_objXMLDocument.GetElementsByTagName("form")[0]).GetAttribute("supp");
                    sLOBForPowerView = ((XmlElement)p_objXMLDocument.GetElementsByTagName("form")[0]).GetAttribute("name");

                    if (sTableName == null)
                        return;
                    if (sTableName.Trim() == "")
                        return;



                    foreach (XmlNode objSection in p_objXMLDocument.SelectNodes("//section"))
                    {
                        switch (((XmlElement)objSection).GetAttribute("name"))
                        {

                            case "suppdata":
                                if ((CurrentMode == PowerViewMode.ALL || CurrentMode == PowerViewMode.SUPP) && (CurrentUpgrade == UpgradeSection.ALL || CurrentUpgrade == UpgradeSection.ONLYSUPP))
                                {
                                    queryString = "conStr=" + p_sConnString + "&clientId=" + p_iClientId + "&lob=" + sLOBForPowerView + "&tableName=" + sTableName;
                                    url = "riskmasterapi/datamodel/supplemental?" + queryString;
                                    var suppXml = UTILITY.GetDatamodel(appConfigKeys.GetValue<string>("BaseUrl") + url);
                                    suppObject = suppXml.ToString();
                                }

                                break;
                            case "jurisdata":
                                if (CurrentMode == PowerViewMode.ALL && (CurrentUpgrade == UpgradeSection.ALL || CurrentUpgrade == UpgradeSection.ONLYJURIS))
                                {
                                    queryString = "conStr=" + p_sConnString + "&clientId=" + p_iClientId + "&tableName=" + "&jurisXml=" + p_objXMLJuris.OuterXml;
                                    url = "riskmasterapi/datamodel/jurisdata?" + queryString;
                                    var suppXml = UTILITY.GetDatamodel(appConfigKeys.GetValue<string>("BaseUrl") + url);
                                    suppObject = suppXml.ToString();
                                }
                                break;
                            case "acorddata":
                                queryString = "conStr=" + p_sConnString + "&clientId=" + p_iClientId;
                                url = "riskmasterapi/datamodel/accord?" + queryString;
                                var accordXml = UTILITY.GetDatamodel(appConfigKeys.GetValue<string>("BaseUrl") + url);
                                suppObject = accordXml.ToString();
                                break;
                            case "admdata":
                                queryString = "conStr=" + p_sConnString + "&clientId=" + p_iClientId + "&tableName=" + sTableName;
                                url = "riskmasterapi/datamodel/admdata?" + queryString;
                                var admXml = UTILITY.GetDatamodel(appConfigKeys.GetValue<string>("BaseUrl") + url);
                                adminObject = admXml.ToString();
                                break;

                        }
                        if (!string.IsNullOrEmpty(adminObject))
                        {
                            objSuppDoc.LoadXml(adminObject);
                            objSuppGrp = p_objXMLDocument.CreateElement("group");
                            foreach (XmlAttribute attr in objSuppDoc.SelectSingleNode("//group").Attributes)
                            {
                                if (attr.Value == "jurisgroup")
                                {
                                    attr.Value = "pvjurisgroup";
                                }

                                objSuppGrp.SetAttribute(attr.Name, attr.Value);
                            }
                            objSuppGrp.InnerXml = objSuppDoc.SelectSingleNode("//group").InnerXml;
                            p_objXMLDocument.SelectSingleNode("//form").InsertAfter(objSuppGrp, p_objXMLDocument.SelectSingleNode("//form/group[last()]"));
                        }
                        if (!string.IsNullOrEmpty(suppObject))
                        {
                            objSuppDoc.LoadXml(suppObject);
                            objSuppGrp = p_objXMLDocument.CreateElement("group");
                            foreach (XmlAttribute attr in objSuppDoc.SelectSingleNode("//group").Attributes)
                            {

                                if (attr.Value == "jurisgroup")
                                {
                                    attr.Value = "pvjurisgroup";
                                }

                                objSuppGrp.SetAttribute(attr.Name, attr.Value);
                            }
                            if (sTableName == "FUNDS_TRANS_SPLIT_SUPP" && !string.IsNullOrEmpty(objSuppDoc.SelectSingleNode("//group").InnerXml))
                            {
                                string sTempInnerXML = objSuppDoc.SelectSingleNode("//group").InnerXml;
                                sTempInnerXML = sTempInnerXML.Replace("/Instance/*/Supplementals", "/option/Supplementals");
                                objSuppGrp.InnerXml = sTempInnerXML;
                            }
                            else
                            {
                                objSuppGrp.InnerXml = objSuppDoc.SelectSingleNode("//group").InnerXml;
                            }
                            p_objXMLDocument.SelectSingleNode("//form").InsertBefore(objSuppGrp, p_objXMLDocument.SelectSingleNode("//form/section[last()]"));
                        }
                    }
                }
                else
                {
                    queryString = "conStr=" + p_sConnString + "&clientId=" + p_iClientId + "&tableName=" + sJurisTableName + "&jurisXml=" + p_objXMLJuris.OuterXml;
                    url = "riskmasterapi/datamodel/jurisdata?" + queryString;
                    var suppXml = UTILITY.GetDatamodel(appConfigKeys.GetValue<string>("BaseUrl") + url);
                    suppObject = suppXml.ToString();
                }
            }
            finally
            {
                objSuppDoc = null;
                objSuppGrp = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static ArrayList GetAdminTables(string p_userName, string p_dsnName, string p_sConnString, int p_iClientId, IConfiguration appConfigKeys, ConnectionStrings connectionStrings)
        {
            ArrayList retAdminTables = new ArrayList();
            UserLogin objUserLogin = new UserLogin(p_userName, p_dsnName, p_iClientId, appConfigKeys, connectionStrings);
            using (LocalCache objCache = new LocalCache(p_sConnString, p_iClientId, appConfigKeys, connectionStrings))
                retAdminTables = UTILITY.TableUserNames(p_sConnString, objUserLogin, objCache);
            return retAdminTables;
        }

        /// <summary>
        /// This function removes the Special Characters (#,@ etc) from the name attribute of the Controls 
        /// </summary>
        /// <param name="p_objInputXml">The Xml From which the special characters has to be removed</param>
        private void ProcessXml(ref XmlDocument p_objInputXml)
        {
            string[] arrSpecialChar = new string[] { "#", "@" };

            string sSpecialCharCondition = string.Empty;
            string sReplaceChar = string.Empty;
            bool bFirstTime = true;
            foreach (string strChar in arrSpecialChar)
            {
                if (bFirstTime)
                {
                    sSpecialCharCondition += " and";
                }
                else
                {
                    sSpecialCharCondition += " or";
                }
                sSpecialCharCondition += " contains(.,'" + strChar + "')";
                sReplaceChar += "(" + strChar + ")|";
                bFirstTime = false;
            }

            if (sReplaceChar.Length > 1)
                sReplaceChar = sReplaceChar.Substring(0, sReplaceChar.Length - 1);
            XmlNodeList objControlNameColl = p_objInputXml.SelectNodes("//control/@name[contains(.,'supp_')" + sSpecialCharCondition + "]");

            foreach (XmlNode objControl in objControlNameColl)
            {
                objControl.InnerText = System.Text.RegularExpressions.Regex.Replace(objControl.InnerText, sReplaceChar, "_");
            }
        }

        /// <summary>
        /// get all the tab names (group element name) and put into a hidden field.
        /// It can speed up the page load and avoid searching for tab names in the 
        /// Javascript code.
        /// </summary>
        /// <param name="p_objInputXml">View Xml Document</param>
        private void GetTabNames(ref XmlDocument p_objInputXml)
        {
            XmlNode oTabNames = p_objInputXml.SelectSingleNode("//internal[@name='TabNameList']");
            if (oTabNames != null)
            {
                StringBuilder oSBGroupNames = new StringBuilder();
                XmlNodeList oGroupList = p_objInputXml.SelectNodes("//group");
                foreach (XmlNode oGroup in oGroupList)
                {
                    if (oGroup.Attributes["name"] != null)
                    {
                        if (oSBGroupNames.Length > 0)
                            oSBGroupNames.Append("|");
                        oSBGroupNames.Append("TABS" + oGroup.Attributes["name"].Value);
                    }
                }
                oTabNames.Attributes["value"].Value = oSBGroupNames.ToString();
            }
        }

        /// <summary>
        /// 1. Get the group association supp field names and put to a hidden field
        /// 2. Replace control field with actual control name
        /// </summary>
        /// <param name="p_objInputXml"></param>
        private void GetGroupAssocFieldNames(ref XmlDocument p_objInputXml)
        {
            //Get the form name
            XmlNode oFormNode = p_objInputXml.SelectSingleNode("//form");
            if (oFormNode == null)
                return;

            //If there is no supp table, return
            if (oFormNode.Attributes["supp"] == null)
                return;

            string sSuppTableName = oFormNode.Attributes["supp"].Value;

            //Load the field mapping from XML
            RMConfigurator objRMConfig = new RMConfigurator(this.configKeys);
            string sGAMappingFilePath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, "TableMaintenance");

            XmlNode oGAFieldNames = p_objInputXml.SelectSingleNode("//internal[@name='GroupAssocFieldList']");
            if (oGAFieldNames != null)
            {
                if (oFormNode.Attributes["name"] != null && !string.IsNullOrEmpty(oFormNode.Attributes["name"].Value) && oFormNode.Attributes["name"].Value.IndexOf("admintracking") > -1)
                {
                    StringBuilder oSBGroupAssocNames = new StringBuilder();
                    XmlNodeList oGroupAssocNodeList = p_objInputXml.SelectNodes("//control[@GroupAssoc and starts-with(@name, 'supp_')]");

                    foreach (XmlNode oGAField in oGroupAssocNodeList)
                    {
                        if (oGAField.Attributes["GroupAssoc"] != null)
                        {
                            string sGroupAssoc = oGAField.Attributes["GroupAssoc"].Value;
                            if (string.IsNullOrEmpty(sGroupAssoc))
                                continue;

                            if (oSBGroupAssocNames.Length > 0)
                                oSBGroupAssocNames.Append("|");
                            oSBGroupAssocNames.Append(oGAField.Attributes["name"].Value);

                            //replace attribute GroupAssoc with the control name
                            string[] arGA = sGroupAssoc.Split(m_GAFieldValueDelimiter);
                            string sFieldName = arGA[0].ToLower();
                            string sServerControlNames = sFieldName;
                            string[] arServerControlNames = sServerControlNames.Split(m_GAServerControlNameDelimiter);
                            string sGroupAssocValues = string.Empty;
                            foreach (string sServerControlName in arServerControlNames)
                            {
                                if (!string.IsNullOrEmpty(sGroupAssocValues))
                                    sGroupAssocValues += m_GAFieldDelimiter;
                                sGroupAssocValues += sServerControlName + m_GAFieldValueDelimiter + arGA[1];
                            }
                            oGAField.Attributes["GroupAssoc"].Value = sGroupAssocValues;
                        }
                    }
                    oGAFieldNames.Attributes["value"].Value = oSBGroupAssocNames.ToString();
                }
                else
                {
                XElement oSuppGA = XElement.Load(sGAMappingFilePath + "\\" + GroupAssocMapping);
                XElement oFormGA = oSuppGA.XPathSelectElement(string.Format("//page[@supptablename='{0}']", sSuppTableName));
                if (oFormGA == null)
                    return;

                StringBuilder oSBGroupAssocNames = new StringBuilder();
                XmlNodeList oGroupAssocNodeList = p_objInputXml.SelectNodes("//control[@GroupAssoc and starts-with(@name, 'supp_')]");
                foreach (XmlNode oGAField in oGroupAssocNodeList)
                {
                    if (oGAField.Attributes["GroupAssoc"] != null)
                    {
                        string sGroupAssoc = oGAField.Attributes["GroupAssoc"].Value;
                        if (string.IsNullOrEmpty(sGroupAssoc))
                            continue;

                        if (oSBGroupAssocNames.Length > 0)
                            oSBGroupAssocNames.Append("|");
                        oSBGroupAssocNames.Append(oGAField.Attributes["name"].Value);

                        //replace attribute GroupAssoc with the control name
                        string[] arGA = sGroupAssoc.Split(m_GAFieldValueDelimiter);
                        string sFieldName = arGA[0];

                        XElement oFieldElement = oFormGA.XPathSelectElement(string.Format("//page[@supptablename='{0}']/field[@name='{1}']", sSuppTableName, sFieldName));
                        if (oFieldElement != null)
                        {

                            string sServerControlNames = oFieldElement.Attribute("servercontrolname").Value;
                            string[] arServerControlNames = sServerControlNames.Split(m_GAServerControlNameDelimiter);
                            string sGroupAssocValues = string.Empty;
                            foreach (string sServerControlName in arServerControlNames)
                            {
                                if (!string.IsNullOrEmpty(sGroupAssocValues))
                                    sGroupAssocValues += m_GAFieldDelimiter;
                                sGroupAssocValues += sServerControlName + m_GAFieldValueDelimiter + arGA[1];
                            }
                            oGAField.Attributes["GroupAssoc"].Value = sGroupAssocValues;
                        }
                    }
                }
                oGAFieldNames.Attributes["value"].Value = oSBGroupAssocNames.ToString();
            }
        }

        }

    }
    #endregion
}
