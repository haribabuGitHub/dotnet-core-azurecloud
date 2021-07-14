using System;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Common;
using System.Text;
using Claims.Settings;
using System.Collections.Generic;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Selected Discount List.
    /// </summary>
    public class SelectedDisc : UtilitiesUIBase
    {
        private readonly string m_sUserName = "";

        /// <summary>
        /// String array for database fields mapping
        /// </summary>
        private readonly string[,] arrFields = {
            {"RowId", "SEL_DISC_ROWID"},
            {"DiscountName", "DISCOUNT_ROWID"},
            {"AddedByUser", "ADDED_BY_USER"},
            {"DttmRcdAdded", "DTTM_RCD_ADDED"},
            {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
            {"UpdatedByUser", "UPDATED_BY_USER"},
            {"UseDiscTier", "IN_USE_FLAG"},
            {"Override", "OVERRIDE_FLAG"},
            {"LOBcode", "LINE_OF_BUSINESS"},
            {"Statecode", "STATE"},
            {"ParentLevel", "PARENT_LEVEL"},
            {"ISRateSetup", "IS_RATE_SETUP"}
                                      };

        private readonly string m_sConnectionString;

        private XmlDocument m_objXMLDocument = null;
        private readonly int m_iClientId = 0;

        /// <summary>
        /// IConfiguration Service
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public SelectedDisc(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_sConnectionString = p_sConnString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Overloaded Constructor
        /// </summary>
        /// <param name="p_sUserName">User Name</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDatabaseName">Database Name</param>
        public SelectedDisc(string p_sLoginName, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnectionString, p_iClientId, configJson, ConnectionStringKeys)
        {
            m_sUserName = p_sLoginName;
            m_sConnectionString = p_sConnectionString;
            ConnectString = m_sConnectionString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initialize
        /// </summary>
        new private void Initialize()
        {
            TableName = "SYS_POL_SEL_DISC";
            KeyField = "SEL_DISC_ROWID";
            base.InitFields(arrFields);
            base.Initialize();
        }
        private void SetElementData(StringBuilder sSQL, Dictionary<string, string> strDictParams, string sISRateSetup, string sDiscountRowId, ref XmlElement objElement, ref XmlDocument p_objXmlDocument)
        {


            if (sISRateSetup == "1")
            {
                sSQL.Append("SELECT CODES_TEXT.CODE_DESC AS COVERAGE_NAME FROM SYS_POL_EXP_RATES,SYS_POL_SEL_DISC,CODES_TEXT");
                sSQL.Append(" WHERE SYS_POL_EXP_RATES.EXP_RATE_ROWID=SYS_POL_SEL_DISC.DISCOUNT_ROWID");
                sSQL.Append(" AND SYS_POL_EXP_RATES.EXPOSURE_ID=CODES_TEXT.CODE_ID");
                sSQL.AppendFormat(" AND SYS_POL_SEL_DISC.IS_RATE_SETUP=1 AND SYS_POL_SEL_DISC.DISCOUNT_ROWID = {0}", sDiscountRowId);
            }
            else
            {
                sSQL.AppendFormat("SELECT DISCOUNT_NAME,USE_VOLUME_DISCOUNT FROM SYS_POL_DISCOUNTS WHERE DISCOUNT_ROWID = {0}", sDiscountRowId);
            }
            using (DbReader objDBReader = DbFactory.ExecuteReader(m_sConnectionString, sSQL.ToString(), strDictParams))
            {
                if (objDBReader.Read())
                {
                    if (sISRateSetup == "1")
                    {
                        objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiscountName']");
                        objElement.InnerText = objDBReader["COVERAGE_NAME"].ToString();
                        objElement.SetAttribute("codeid", sDiscountRowId);
                    }
                    else
                    {
                        objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiscountName']");
                        objElement.InnerText = objDBReader["DISCOUNT_NAME"].ToString();
                        objElement.SetAttribute("codeid", sDiscountRowId);

                        objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseVolumeDiscount']");
                        objElement.InnerText = objDBReader["USE_VOLUME_DISCOUNT"].ToString();
                    }
                }
                else
                {
                    objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiscountName']");
                    objElement.InnerText = "";
                }
            }


        }
        /// <summary>
        /// Gets the details of Selected Discount
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with xml Structure</param>
        /// <returns>Returns the data with the xml structure</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            StringBuilder sSQL = new StringBuilder();
            string sDiscountRowId = string.Empty;
            string sParentLavel = string.Empty;


            XmlElement objElement = null;
            string sISRateSetup = string.Empty;
            Dictionary<string, string> strDictParams = new Dictionary<string, string>();
            try
            {

                XMLDoc = p_objXmlDocument;
                base.Get();

                sDiscountRowId = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiscountName']")).InnerText;
                sISRateSetup = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ISRateSetup']")).InnerText;
                if (!string.IsNullOrEmpty(sDiscountRowId) || sDiscountRowId != "0")
                {
                    if (!strDictParams.ContainsKey("DiscountRowId"))
                        strDictParams.Add("DiscountRowId", sDiscountRowId);


                    SetElementData(sSQL, strDictParams, sISRateSetup, sDiscountRowId, ref objElement, ref p_objXmlDocument);
                }

                sParentLavel = ((XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ParentLevel']")).InnerText;
                if (sParentLavel != "" || sParentLavel != "0")
                {
                    if (!strDictParams.ContainsKey("ParentLavel"))
                        strDictParams.Add("ParentLavel", sParentLavel);
                    sSQL.Length = 0;
                    sSQL.AppendFormat("SELECT TIER_NAME FROM SYS_POL_DISC_TIER WHERE DISC_TIER_ROWID ={0}", sParentLavel);

                    using (DbReader objDBReader = DbFactory.ExecuteReader(m_sConnectionString, sSQL.ToString(), strDictParams))
                    {
                        if (objDBReader.Read())
                        {
                            objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ParentLevel']");
                            objElement.InnerText = objDBReader["TIER_NAME"].ToString();
                            objElement.SetAttribute("codeid", sParentLavel);
                        }
                    }


                }

                objElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='FormTitle']");
                objElement.InnerText = (sISRateSetup == "1") ? "RateSetup" : "SelectedDisc";

                return p_objXmlDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SelectedDisc.Get.Err", m_iClientId), p_objEx);
            }
            finally
            {

                objElement = null;
                strDictParams = null;
            }
        }

        /// <summary>
        /// Saves Selected Discount Data
        /// </summary>
        /// <param name="p_objXmlDocument">XML Doc containing fomr data</param>
        /// <returns>XMl Doc</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            try
            {
                XMLDoc = p_objXmlDocument;
                m_objXMLDocument = p_objXmlDocument;
                if (ValidateXMLData())
                {
                    FillXML();
                    UpdateLevelAndDisountName();
                    base.Save();
                }
                return XMLDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SelectedDisc.Save.Err", m_iClientId), p_objEx);
            }
        }

        private void UpdateLevelAndDisountName()
        {
            XmlElement objElement = null;

            objElement = (XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='ParentLevel']");
            objElement.InnerText = objElement.Attributes["codeid"].Value;

            objElement = (XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='DiscountName']");
            objElement.InnerText = objElement.Attributes["codeid"].Value;
        }


        /// <summary>
        /// Deletes Selected Disc record
        /// </summary>
        /// <param name="p_iDiscountRowid">Selected Disc ID</param>
        /// <returns>True for sucess and false for failure</returns>
        /// p_iISRATESETUP added By Tushar for MITS 18231
        internal bool Delete(int p_iDiscountRowid, int p_iISRATESETUP)
        {
            StringBuilder sSQL = new StringBuilder();
            DbConnection objCon = null;

            try
            {
                if (p_iDiscountRowid != 0)
                {
                    sSQL.AppendFormat("DELETE FROM SYS_POL_SEL_DISC WHERE SEL_DISC_ROWID = {0} AND IS_RATE_SETUP = {1}", p_iDiscountRowid, p_iISRATESETUP);
                    objCon = DbFactory.GetDbConnection(m_sConnectionString);
                    objCon.Open();
                    objCon.ExecuteNonQuery(sSQL.ToString());

                }

                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("SelectedDisc.Delete.Error", m_iClientId), p_objExp);
            }
            finally
            {
                if (objCon != null)
                    objCon.Dispose();
            }
        }
        private void FillXML()
        {
            string sThresholdRowId = string.Empty;
            XmlNodeList objNodeList = null;
            string sNodename = string.Empty;

            string sSQL = string.Empty;
            DbReader objDbReader = null;
            string sAddedByUser = string.Empty;
            string sDateTimeAdded = string.Empty;
            sThresholdRowId = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='RowId']")).InnerText;

            if (sThresholdRowId != "")
            {
                sSQL = "SELECT ADDED_BY_USER, DTTM_RCD_ADDED FROM SYS_POL_SEL_DISC WHERE SEL_DISC_ROWID = " + sThresholdRowId;
                using (objDbReader = DbFactory.GetDbReader(m_sConnectionString, sSQL))
                {
                    if (objDbReader != null && objDbReader.Read())
                    {

                        sAddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        sDateTimeAdded = objDbReader["DTTM_RCD_ADDED"].ToString();

                    }
                }


            }
            objNodeList = m_objXMLDocument.GetElementsByTagName("control");

            foreach (XmlElement objXMLElement in objNodeList)
            {
                sNodename = objXMLElement.GetAttribute("name");
                switch (sNodename)
                {
                    case "AddedByUser":
                        if (sThresholdRowId == "")
                            objXMLElement.InnerText = m_sUserName;
                        else
                            objXMLElement.InnerText = sAddedByUser;
                        break;
                    case "DttmRcdAdded":
                        if (sThresholdRowId == "")
                            objXMLElement.InnerText = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                        else
                            objXMLElement.InnerText = sDateTimeAdded;
                        break;
                    case "DttmRcdLastUpd":
                        objXMLElement.InnerText = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                        break;
                    case "UpdatedByUser":
                        objXMLElement.InnerText = m_sUserName;
                        break;
                }
            }
        }
        private void ValidationError(Dictionary<string, string> strDictParams, string sLOBCode, string sStateCode)
        {
            string sLOB = string.Empty;
            string sSQL = string.Empty;
            string sState = string.Empty;


            sSQL = "SELECT * FROM SYS_POL_DISC_TIER WHERE DISC_TIER_ROWID = ~ParentLevel~";
            using (DbReader objDBReader = DbFactory.ExecuteReader(m_sConnectionString, sSQL, strDictParams))
            {

                if (objDBReader.Read())
                {
                    sState = objDBReader["STATE"].ToString();
                    sLOB = objDBReader["LINE_OF_BUSINESS"].ToString();

                    if (sLOB.Trim() != string.Empty)
                    {
                        if (sLOBCode.Trim() == string.Empty)
                            throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.IncorrectLOB", m_iClientId));
                        else if (sLOBCode.Trim() != sLOB.Trim())
                            throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.InvalidLOB", m_iClientId));
                    }
                    if (sState.Trim() != string.Empty)
                    {
                        if (sStateCode.Trim() == string.Empty)
                            throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.IncorrectState", m_iClientId));
                        else if (sStateCode.Trim() != sState.Trim())
                            throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.StateMatchError", m_iClientId));
                    }
                }
            }


        }
        private int GetStateCount(string sSQL, string sStateCode, string sDiscountRowId)
        {
            bool bUse = false;
            string sRowID = string.Empty;
            string sState = string.Empty;
            int iCount = 0;

            using (DbReader objDBReader = DbFactory.GetDbReader(m_sConnectionString, sSQL))
            {

                while (objDBReader.Read())
                {
                    sState = objDBReader["STATE"].ToString();
                    sRowID = objDBReader["DISCOUNT_ROWID"].ToString();
                    bUse = Conversion.ConvertStrToBool(objDBReader["IN_USE_FLAG"].ToString());

                    if (sState.Trim() == sStateCode.Trim() || sState == string.Empty && bUse)
                    {

                        if (sRowID == sDiscountRowId)
                            throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.AlreadyInUse", m_iClientId));
                        iCount++;

                    }
                }

            }
            return iCount;

        }
        private bool ValidateXMLData()
        {

            string sParentLevel = string.Empty;
            string sSQL = string.Empty;
            string sSelDiscRowId = string.Empty;
            string sDiscountRowId = string.Empty;
            string sLOBCode = string.Empty;
            string sStateCode = string.Empty;
            bool blnSuccess = false;
            int iCount = 0;
            int iIsRateSetup = 0;
            SysSettings objSettings = null;
            Dictionary<string, string> strDictParams = new Dictionary<string, string>();//mgarg31:RMA-49377

            try
            {
                sSelDiscRowId = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='RowId']")).InnerText;
                sDiscountRowId = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='DiscountName']")).Attributes["codeid"].Value;
                sLOBCode = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='LOBcode']")).Attributes["codeid"].Value;
                sStateCode = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='Statecode']")).Attributes["codeid"].Value;
                sParentLevel = ((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='ParentLevel']")).Attributes["codeid"].Value;
                iIsRateSetup = Conversion.CastToType<Int32>(((XmlElement)m_objXMLDocument.SelectSingleNode("//control[@name='ISRateSetup']")).InnerText, out blnSuccess);
                objSettings = new SysSettings(m_sConnectionString, m_iClientId, configKeys, connectionStrings);

                if (sParentLevel.Trim() == "")
                    throw new RMAppException(Globalization.GetString("SelectedDisc.ValidateXMLData.ApplLevelMissing", m_iClientId));
                else
                {
                    if (!strDictParams.ContainsKey("ParentLevel"))
                        strDictParams.Add("ParentLevel", sParentLevel);

                    ValidationError(strDictParams, sLOBCode, sStateCode);
                    if (iIsRateSetup == 0 && (sSelDiscRowId == "0" || string.IsNullOrEmpty(sSelDiscRowId)))
                    {
                        sSQL = "SELECT * FROM SYS_POL_SEL_DISC WHERE ( LINE_OF_BUSINESS = " + sLOBCode + " OR LINE_OF_BUSINESS = 0 ) AND IS_RATE_SETUP = 0";
                        iCount = GetStateCount(sSQL, sStateCode, sDiscountRowId);
                        if (iCount >= objSettings.MaxDiscounts)
                            throw new RMAppException(string.Format(Globalization.GetString("SelectedDisc.ValidateXMLData.DiscLimitCrossed", m_iClientId), objSettings.MaxDiscounts));

                    }
                }
                return true;
            }
            finally
            {


                if (objSettings != null)
                    objSettings = null;
                strDictParams = null;
            }
        }
    }

    /// <summary>
    /// Summary description for SelectedDiscount.
    /// </summary>
    public class SelectedDiscount
    {
        public SelectedDiscount()
        {
        }

        /// <summary>
        /// Stores the SelDiscRowId value
        /// </summary>
        private int m_iSelDiscRowId = 0;

        /// <summary>
        /// Stores the Use value
        /// </summary>
        private bool m_bUse = false;

        /// <summary>
        /// Stores the Override value
        /// </summary>
        private bool m_bOverride = false;

        /// <summary>
        /// Stores the DiscountRowid value
        /// </summary>
        private int m_iDiscountRowid = 0;

        /// <summary>
        /// Stores the LOB value
        /// </summary>
        private int m_iLOB = 0;

        /// <summary>
        /// Stores the State value
        /// </summary>
        private int m_iState = 0;

        /// <summary>
        /// Stores the ParentLevel value
        /// </summary>
        private string m_sParentLevel = string.Empty;

        /// <summary>
        /// Stores the EffectiveDate value
        /// </summary>
        private string m_sEffectiveDate = string.Empty;

        /// <summary>
        /// Stores the ExpirationDate value
        /// </summary>
        private string m_sExpirationDate = string.Empty;

        /// <summary>
        /// Stores the AddedByUser value
        /// </summary>
        private string m_sAddedByUser = string.Empty;

        /// <summary>
        /// Stores the DttmRcdAdded value
        /// </summary>
        private string m_sDttmRcdAdded = string.Empty;

        /// <summary>
        /// Stores the UpdatedByUser value
        /// </summary>
        private string m_sUpdatedByUser = string.Empty;

        /// <summary>
        /// Stores the DttmRcdLastUpd value
        /// </summary>
        private string m_sDttmRcdLastUpd = string.Empty;

        /// <summary>
        /// Stores the DataChanged value
        /// </summary>
        private bool m_bDataChanged = false;

        /// <summary>
        /// Read/Write property for SelDiscRowId
        /// </summary>
        internal int SelDiscRowId
        {
            get
            {
                return m_iSelDiscRowId;
            }
            set
            {
                m_iSelDiscRowId = value;
            }
        }

        /// <summary>
        /// Read/Write property for Use
        /// </summary>
        internal bool Use
        {
            get
            {
                return m_bUse;
            }
            set
            {
                m_bUse = value;
            }
        }

        /// <summary>
        /// Read/Write property for Override
        /// </summary>
        internal bool Override
        {
            get
            {
                return m_bOverride;
            }
            set
            {
                m_bOverride = value;
            }
        }

        /// <summary>
        /// Read/Write property for DiscountRowid
        /// </summary>
        internal int DiscountRowid
        {
            get
            {
                return m_iDiscountRowid;
            }
            set
            {
                m_iDiscountRowid = value;
            }
        }

        /// <summary>
        /// Read/Write property for ISrateSetup
        /// Added By Tushar for MITS 18231
        /// </summary>
        internal bool ISRateSetUp
        {
            get;
            set;
        }


        /// <summary>
        /// Read/Write property for LOB
        /// </summary>
        internal int LOB
        {
            get
            {
                return m_iLOB;
            }
            set
            {
                m_iLOB = value;
            }
        }

        /// <summary>
        /// Read/Write property for State
        /// </summary>
        internal int State
        {
            get
            {
                return m_iState;
            }
            set
            {
                m_iState = value;
            }
        }

        /// <summary>
        /// Read/Write property for ParentLevel
        /// </summary>
        internal string ParentLevel
        {
            get
            {
                return m_sParentLevel;
            }
            set
            {
                m_sParentLevel = value;
            }
        }

        /// <summary>
        /// Read/Write property for EffectiveDate
        /// </summary>
        internal string EffectiveDate
        {
            get
            {
                return m_sEffectiveDate;
            }
            set
            {
                m_sEffectiveDate = value;
            }
        }

        /// <summary>
        /// Read/Write property for ExpirationDate
        /// </summary>
        internal string ExpirationDate
        {
            get
            {
                return m_sExpirationDate;
            }
            set
            {
                m_sExpirationDate = value;
            }
        }

        /// <summary>
        /// Read/Write property for AddedByUser
        /// </summary>
        internal string AddedByUser
        {
            get
            {
                return m_sAddedByUser;
            }
            set
            {
                m_sAddedByUser = value;
            }
        }

        /// <summary>
        /// Read/Write property for DttmRcdAdded
        /// </summary>
        internal string DttmRcdAdded
        {
            get
            {
                return m_sDttmRcdAdded;
            }
            set
            {
                m_sDttmRcdAdded = value;
            }
        }

        /// <summary>
        /// Read/Write property for UpdatedByUser
        /// </summary>
        internal string UpdatedByUser
        {
            get
            {
                return m_sUpdatedByUser;
            }
            set
            {
                m_sUpdatedByUser = value;
            }
        }

        /// <summary>
        /// Read/Write property for DttmRcdLastUpd
        /// </summary>
        internal string DttmRcdLastUpd
        {
            get
            {
                return m_sDttmRcdLastUpd;
            }
            set
            {
                m_sDttmRcdLastUpd = value;
            }
        }

        /// <summary>
        /// Read/Write property for DataChanged
        /// </summary>
        internal bool DataChanged
        {
            get
            {
                return m_bDataChanged;
            }
            set
            {
                m_bDataChanged = value;
            }
        }
    }
}
