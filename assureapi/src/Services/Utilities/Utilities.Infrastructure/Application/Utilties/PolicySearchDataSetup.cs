using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Db;
using Claims.Models;
using System.Text;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Policy Search Data Setup List Form 
    /// </summary>
    public class PolicySearchDataSetup : UtilitiesUIBase
    {
        private readonly int m_iClientId = 0;

        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private readonly string[,] arrFields = {
            {"RowId","ROW_ID"},
            {"PolSys","POLICY_SYSTEM_ID"},
            {"AgentCode","AGENT_CODE"},
            {"MCO","MCO_CODE"},
            {"PCO","PCO_CODE"},
            {"BusUnit","BUS_UNIT_CODE"},
            {"BusSeg","BUS_SEGMENT_CODE"},
            {"SecGroup","GROUP_ID"}
        };

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public PolicySearchDataSetup(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "TPA_POLICY_PARMS";
            KeyField = "ROW_ID";
            base.InitFields(arrFields);
            base.Initialize();
        }

        /// <summary>
        /// Get the structure for a new record
        /// </summary>
        /// <param name="p_objXMLDocument">XML Doc</param>
        /// <returns>Xmldocument with structure</returns>
        public XmlDocument New(XmlDocument p_objXMLDocument)
        {
            try
            {
                return p_objXMLDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.New.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            try
            {
                XMLDoc = p_objXmlDocument;
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElm != null)
                {
                    base.WhereClause = "ROW_ID=" + objElm.InnerText;
                }

                base.Get();
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }

        }

        /// <summary>
        /// Deletes a particular record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document</param>
        /// <returns>next record if any</returns>
        public XmlDocument Delete(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            try
            {
                XMLDoc = p_objXmlDocument;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElm != null)
                {
                    base.WhereClause = "ROW_ID=" + objElm.InnerText;
                }
                base.Delete();
                return XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Delete.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data to save it</param>
        /// <returns>Saved data along with its xml structure</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            string sRowId = "";
            int sPolSys = 0;
            string sAgentCode = "";
            string sMCO = "";
            string sPCO = "";
            string sBusUnit = "";
            string sBusSeg = "";
            int sSecGroup = 0;
            XmlElement objElm = null;
            Dictionary<string, object> dictParams = null;
			
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objElm != null)
                    sRowId = Convert.ToString(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PolSys']");
                if (objElm != null)
                    sPolSys = Convert.ToInt32(objElm.InnerText);

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AgentCode']");
                if (objElm != null)
                    sAgentCode = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='MCO']");
                if (objElm != null)
                    sMCO = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PCO']");
                if (objElm != null)
                    sPCO = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BusUnit']");
                if (objElm != null)
                    sBusUnit = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BusSeg']");
                if (objElm != null)
                    sBusSeg = objElm.InnerText;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SecGroup']");
                if (objElm != null)
                    sSecGroup = Convert.ToInt32(objElm.InnerText);

                using (DbConnection objConn = DbFactory.GetDbConnection(ConnectString))
                {
                    objConn.Open();
                    dictParams.Add("POLICY_SYSTEM_ID", sPolSys);
                    dictParams.Add("AGENT_CODE", sAgentCode);
                    dictParams.Add("MCO_CODE", sMCO);
                    dictParams.Add("PCO_CODE", sPCO);
                    dictParams.Add("BUS_UNIT_CODE", sBusUnit);
                    dictParams.Add("BUS_SEGMENT_CODE", sBusSeg);
                    dictParams.Add("GROUP_ID", sSecGroup);
                    dictParams.Add("ROW_ID", sRowId);

                    SaveSqlOutput(objConn, dictParams , sRowId);
                }
                return XMLDoc;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                objElm = null;
            }
        }


        /// <summary>
        /// Get record By GroupID and SystemId
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="PolicySystemId"></param>
        /// <returns></returns>
        public string GetByPolicySystemAndGroupName(int groupId, int PolicySystemId)
        {
            string sSQL = "";

            System.Data.DataSet objDsTPAPolicy = null;
            string sValue = "";

            try
            {

                sSQL = "select * from TPA_POLICY_PARMS where POLICY_SYSTEM_ID = " + PolicySystemId + " and GROUP_ID = " + groupId;

                objDsTPAPolicy = DbFactory.GetDataSet(ConnectString, sSQL, m_iClientId);
                if (objDsTPAPolicy.Tables.Count > 0 && objDsTPAPolicy.Tables[0].Rows.Count > 0)
                {
                    int counter = 0;
                    string sMCO_Code = "";
                    string sPCO_Code = "";
                    string sAgent_Code = "";
                    string sBS_Code = "";
                    string sBU_Code = "";

                    while (counter < objDsTPAPolicy.Tables[0].Rows.Count)
                    {
                        sMCO_Code += getValue(Convert.ToString(objDsTPAPolicy.Tables[0].Rows[counter]["MCO_CODE"]), 2, "0");
                        sPCO_Code += getValue(Convert.ToString(objDsTPAPolicy.Tables[0].Rows[counter]["PCO_CODE"]), 2, "0");
                        sAgent_Code += getValue(Convert.ToString(objDsTPAPolicy.Tables[0].Rows[counter]["AGENT_CODE"]), 7, "0");
                        sBS_Code += getValue(Convert.ToString(objDsTPAPolicy.Tables[0].Rows[counter]["BUS_SEGMENT_CODE"]), 8, " ");
                        sBU_Code += getValue(Convert.ToString(objDsTPAPolicy.Tables[0].Rows[counter]["BUS_UNIT_CODE"]), 10, " ");

                        counter++;
                    }

                    sValue = sMCO_Code + "|" + sPCO_Code + "|" + sAgent_Code + "|" + sBS_Code + "|" + sBU_Code + "|";
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objDsTPAPolicy = null;
            }

            return sValue;

        }

        /// <summary>
        /// Used to add "0" if not having MaxCount
        /// </summary>
        /// <param name="fieldValue"></param>
        /// <param name="maxCount"></param>
        /// <param name="fieldname"></param>
        /// <returns></returns>
        public string getValue(string fieldValue, int maxCount, string Prefix)
        {
            string tempFieldValue = "";
            int lengthOfFieldValue = fieldValue.Length;
            if (lengthOfFieldValue < maxCount)
            {
                int checkCount = 0;
                while (checkCount < (maxCount - lengthOfFieldValue))
                {
                    tempFieldValue += Prefix;
                    checkCount++;
                }
            }
            fieldValue = tempFieldValue + fieldValue;
            return fieldValue;
        }

        private void SaveSqlOutput(DbConnection objConn , Dictionary<string, object> dictParams , string sRowId)
        {
            StringBuilder sbSQL = new StringBuilder();
            int iCounter = 0;

            try
            {
                if (sRowId == "")
                {
                    sbSQL.Append("SELECT COUNT(ROW_ID) as count FROM TPA_POLICY_PARMS WHERE POLICY_SYSTEM_ID = ~POLICY_SYSTEM_ID~ AND AGENT_CODE = ~AGENT_CODE~ AND MCO_CODE = ~MCO_CODE~ AND PCO_CODE = ~PCO_CODE~ AND BUS_UNIT_CODE =- ~BUS_UNIT_CODE~ AND BUS_SEGMENT_CODE = ~BUS_SEGMENT_CODE~ AND GROUP_ID = ~GROUP_ID~");
                    int recordCountOfTPA = Convert.ToInt32(objConn.ExecuteReader(sbSQL.ToString(), dictParams));
                    if (recordCountOfTPA > 0)
                    {
                        iCounter = 1;
                    }
                    sbSQL.Append("SELECT COUNT(ROW_ID) as count from TPA_POLICY_PARMS WHERE POLICY_SYSTEM_ID = ~POLICY_SYSTEM_ID~ AND GROUP_ID = ~GROUP_ID~");
                    int recordCount = Convert.ToInt32(objConn.ExecuteReader(sbSQL.ToString(), dictParams));
                    if (recordCount > 10)
                    {
                        iCounter = 2;
                    }
                    sRowId = Convert.ToString(Claims.Common.Utilities.GetNextUID(ConnectString, "TPA_POLICY_PARMS", m_iClientId));
                    if (sRowId == "")
                    {
                        iCounter = 0;
                    }
                    sbSQL.Append("INSERT INTO TPA_POLICY_PARMS VALUES(~ROW_ID~, ~GROUP_ID~, ~AGENT_CODE~, ~MCO_CODE~, ~PCO_CODE~, ~BUS_UNIT_CODE~,~BUS_SEGMENT_CODE~,~POLICY_SYSTEM_ID~");
                }
                else
                {
                    sbSQL.Append("UPDATE TPA_POLICY_PARMS SET GROUP_ID = ~GROUP_ID~ ,AGENT_CODE = ~AGENT_CODE~,MCO_CODE = ~MCO_CODE~ , PCO_CODE = ~PCO_CODE~, BUS_UNIT_CODE = ~BUS_UNIT_CODE~ , BUS_SEGMENT_CODE = ~BUS_SEGMENT_CODE~ ,POLICY_SYSTEM_ID = ~POLICY_SYSTEM_ID~ WHERE  ROW_ID = ~ROW_ID~");
                }
                DbFactory.ExecuteNonQuery(ConnectString, sbSQL.ToString(), dictParams);
            }
            catch (Exception p_objEx)
            {
                if (iCounter == 1)
                {
                    throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Record.Exist", m_iClientId), p_objEx);
                }
                else if (iCounter == 2)
                {
                    throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Record.Limit", m_iClientId), p_objEx);
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("PolicySearchDataSetup.Save.Err", m_iClientId), p_objEx);
                }
            }
        }

    }
}