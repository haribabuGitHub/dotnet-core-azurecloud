using System;
using System.Xml;
using Claims.ExceptionTypes;
using Claims.Db;
using System.Data;
using Claims.Common;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   WPA Auto Filter Setup form
    /// </summary>
    public class WPAAutoDiaryFilterSetup
    {
        /// <summary>
        /// Private connection string variable
        /// </summary>
        private string m_sConnStr = "";
        private int m_iClientId = 0;
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConStr">Connection String</param>
        public WPAAutoDiaryFilterSetup(string p_sConStr, int p_iClientId)
        {
            m_iClientId = p_iClientId;
            m_sConnStr = p_sConStr;
        }


        /// <summary>
        /// Gets the xml structure with data for the first step of the wizard
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document structure</param>
        /// <returns>Xml document with data and its structure for UI</returns>
        public XmlDocument Get(XmlDocument p_objXmlDoc)
        {
            string sId = "";
            string sSQL = "";
            string sFilterType = "";
            string sDefVal = "";
            string sData = "";
            XmlElement objElm = null;
            DataTable objTbl = null;
            XmlElement objSelLst = null;
            XmlElement objAvlLst = null;
            XmlElement objNewElm = null;
            var SelectedNodeSql = string.Empty;
            string templateId = string.Empty;
            try
            {
                objAvlLst = (XmlElement)p_objXmlDoc.SelectSingleNode("//AvlBodyParts");

                objSelLst = (XmlElement)p_objXmlDoc.SelectSingleNode("//SelBodyParts");

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//id");
                sId = objElm != null ? objElm.InnerText : sId;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//templateid");
                templateId = objElm != null ? objElm.InnerText : templateId;

                SelectedNodeSql = (WpaAutoDiarySetup.XFilters != null && WpaAutoDiarySetup.XFilters.ContainsKey(templateId) && WpaAutoDiarySetup.XFilters[templateId].ContainsKey(sId)) ?
                WpaAutoDiarySetup.XFilters[templateId][sId] : SelectedNodeSql;


                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//SQLFill");
                sSQL = objElm != null ? SelectedNodeSql : sSQL;

                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//FilterType");

                sFilterType = objElm != null ? objElm.InnerText : sFilterType;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//DefValue");
                sDefVal = objElm != null ? objElm.InnerText : sDefVal;
                objElm = (XmlElement)p_objXmlDoc.SelectSingleNode("//data");

                sData = objElm != null ? objElm.InnerText : sData;

                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnStr, sSQL))
                {
                    objTbl = objRdr.GetSchemaTable();
                    while (objRdr.Read())
                    {
                        string sName = "";
                        for (int iCtr = 0; iCtr < objRdr.FieldCount - 1; iCtr++)
                        {
                            sName += objRdr.GetString(iCtr) + " ";
                        }

                        p_objXmlDoc=GetAppendElement(p_objXmlDoc, sData, objRdr, objNewElm, sName, objSelLst, objAvlLst);
                    }
                }

                return p_objXmlDoc;
            }
            catch (RMAppException )
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAutoDiaryFilterSetup.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                if (objTbl != null)
                {
                    objTbl.Dispose();
                }
            }
        }

        public XmlDocument GetAppendElement(XmlDocument p_objXmlDoc, string sData, DbReader objRdr, XmlElement objNewElm, string sName, XmlElement objSelLst, XmlElement objAvlLst)
        {
            if (sData.IndexOf("," + objRdr[objRdr.FieldCount - 1].ToString() + ",") != -1)
            {
                objNewElm = p_objXmlDoc.CreateElement("option");
                objNewElm.SetAttribute("value", objRdr[objRdr.FieldCount - 1].ToString());

                objNewElm.InnerText = sName;
                objSelLst.AppendChild(objNewElm);
            }
            else
            {
                objNewElm = p_objXmlDoc.CreateElement("option");

                objNewElm.SetAttribute("value", objRdr[objRdr.FieldCount - 1].ToString());

                objNewElm.InnerText = sName;
                objAvlLst.AppendChild(objNewElm);
            }
            return p_objXmlDoc;
        }
    }
}

