namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using System;
    using System.Xml;
    public class PolicySearchConfig : UtilityFormBase
    {
        #region private variables

        private readonly int m_clientId = 0;

        #endregion

        #region public variables

        public int DsnId { get; set; }

        #endregion

        #region Constructor

        public PolicySearchConfig(UserLogin objUserLogin)
            : base(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId)
        {
            try
            {
                m_ConnectionString = objUserLogin.objRiskmasterDatabase.ConnectionString;
                DsnId = objUserLogin.objRiskmasterDatabase.DataSourceId;
                m_clientId = objUserLogin.ClientId;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.Constructor.Error", m_clientId), p_objEx);
            }
        }
        #endregion

        #region Variable Declaration

        /// <summary>
        /// Private variable to store connection string
        /// </summary>
        private readonly string m_ConnectionString;
        /// <summary>
        /// Object to store Policy Search Screen Fields configuration
        /// </summary>
        private PolicySrchConfig m_PolicySearchConfig;

        private readonly int m_iClientId = 0;//rkaur27

        internal struct PolicySrchConfig
        {
            internal bool SysName { get; set; }
            internal bool PolSym { get; set; }
            internal bool Module { get; set; }
            internal bool Lob { get; set; }
            internal bool PolNum { get; set; }
            internal bool PolState { get; set; }
            internal bool LocCmpny { get; set; }
            internal bool LossDate { get; set; }
            internal bool AgntNum { get; set; }
            internal bool InsrdZip { get; set; }
            internal bool CustNum { get; set; }
            internal bool MstrCmpny { get; set; }
            internal bool InsrdCity { get; set; }
            internal bool InsrdSSN { get; set; }
            internal bool GrpNum { get; set; }
            internal bool InsrdLastName { get; set; }
            internal bool InsrdFirstName { get; set; }
            internal bool InsrdName { get; set; }
            internal string SysNameText { get; set; }
            internal string PolSymText { get; set; }
            internal string ModuleText { get; set; }
            internal string LobText { get; set; }
            internal string PolNumText { get; set; }
            internal string PolStateText { get; set; }
            internal string LocCmpnyText { get; set; }
            internal string LossDateText { get; set; }
            internal string AgntNumText { get; set; }
            internal string InsrdZipText { get; set; }
            internal string CustNumText { get; set; }
            internal string MstrCmpnyText { get; set; }
            internal string InsrdCityText { get; set; }
            internal string InsrdSSNText { get; set; }
            internal string GrpNumText { get; set; }
            internal string InsrdLastNameText { get; set; }
            internal string InsrdFirstNameText { get; set; }
            internal string InsrdNameText { get; set; }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets Policy search config settings
        /// </summary>
        /// <param name="DsnId"></param>
        /// <returns></returns>
        public XmlDocument GetPolicySearchConfig()
        {
            XmlDocument objRetDoc;
            XmlDocument objPrevDoc;
            XmlNode objNode;
            XmlElement objRootNode;
            string sConfigXml = string.Empty;
            string sSQL;
            bool bExists = false;

            try
            {
                objRetDoc = new XmlDocument();

                sSQL = "SELECT CONFIG_XML FROM POLICY_SRCH_CONFIG WHERE DSN_ID = " + DsnId;

                using DbReader objReader = DbFactory.GetDbReader(m_ConnectionString, sSQL);
                if (objReader.Read())
                    sConfigXml = Convert.ToString(objReader.GetValue("CONFIG_XML"));

                sConfigXml = sConfigXml.Trim();
                objPrevDoc = new XmlDocument();

                if (sConfigXml != string.Empty)
                {
                    objPrevDoc.LoadXml(sConfigXml);
                    bExists = true;
                }

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/SysName/@selected");

                m_PolicySearchConfig.SysName = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolSym/@selected");

                m_PolicySearchConfig.PolSym = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/Module/@selected");

                m_PolicySearchConfig.Module = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/Lob/@selected");

                m_PolicySearchConfig.Lob = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolNum/@selected");

                m_PolicySearchConfig.PolNum = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolState/@selected");

                m_PolicySearchConfig.PolState = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/LocCmpny/@selected");

                m_PolicySearchConfig.LocCmpny = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/LossDate/@selected");

                m_PolicySearchConfig.LossDate = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/AgntNum/@selected");

                m_PolicySearchConfig.AgntNum = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdZip/@selected");

                m_PolicySearchConfig.InsrdZip = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/CustNum/@selected");

                m_PolicySearchConfig.CustNum = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/MstrCmpny/@selected");

                m_PolicySearchConfig.MstrCmpny = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdCity/@selected");

                m_PolicySearchConfig.InsrdCity = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdSSN/@selected");

                m_PolicySearchConfig.InsrdSSN = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/GrpNum/@selected");

                m_PolicySearchConfig.GrpNum = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdLastName/@selected");

                m_PolicySearchConfig.InsrdLastName = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdFirstName/@selected");

                m_PolicySearchConfig.InsrdFirstName = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdName/@selected");

                m_PolicySearchConfig.InsrdName = GetBooleanNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/SysNameText/@value");

                m_PolicySearchConfig.SysNameText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolSymText/@value");

                m_PolicySearchConfig.PolSymText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/ModuleText/@value");

                m_PolicySearchConfig.ModuleText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/LobText/@value");

                m_PolicySearchConfig.LobText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolNumText/@value");

                m_PolicySearchConfig.PolNumText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/PolStateText/@value");

                m_PolicySearchConfig.PolStateText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/LocCmpnyText/@value");

                m_PolicySearchConfig.LocCmpnyText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/LossDateText/@value");

                m_PolicySearchConfig.LossDateText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/AgntNumText/@value");

                m_PolicySearchConfig.AgntNumText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdZipText/@value");

                m_PolicySearchConfig.InsrdZipText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/CustNumText/@value");

                m_PolicySearchConfig.CustNumText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/MstrCmpnyText/@value");

                m_PolicySearchConfig.MstrCmpnyText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdCityText/@value");

                m_PolicySearchConfig.InsrdCityText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdSSNText/@value");

                m_PolicySearchConfig.InsrdSSNText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/GrpNumText/@value");

                m_PolicySearchConfig.GrpNumText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdLastNameText/@value");

                m_PolicySearchConfig.InsrdLastNameText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdFirstNameText/@value");

                m_PolicySearchConfig.InsrdFirstNameText = GetNodeValue(objNode);

                objNode = objPrevDoc.SelectSingleNode("//setting/PolicySearchConfig/InsrdNameText/@value");

                m_PolicySearchConfig.InsrdNameText = GetNodeValue(objNode);


                if (bExists)
                {
                    objRootNode = objRetDoc.CreateElement("PolicySearchConfig");
                    objRetDoc.AppendChild(objRootNode);
                    this.CreateAndSetElement(objRootNode, "SysName", m_PolicySearchConfig.SysName.ToString());
                    this.CreateAndSetElement(objRootNode, "PolSym", m_PolicySearchConfig.PolSym.ToString());
                    this.CreateAndSetElement(objRootNode, "Module", m_PolicySearchConfig.Module.ToString());
                    this.CreateAndSetElement(objRootNode, "Lob", m_PolicySearchConfig.Lob.ToString());
                    this.CreateAndSetElement(objRootNode, "PolNum", m_PolicySearchConfig.PolNum.ToString());
                    this.CreateAndSetElement(objRootNode, "PolState", m_PolicySearchConfig.PolState.ToString());
                    this.CreateAndSetElement(objRootNode, "LocCmpny", m_PolicySearchConfig.LocCmpny.ToString());
                    this.CreateAndSetElement(objRootNode, "LossDate", m_PolicySearchConfig.LossDate.ToString());
                    this.CreateAndSetElement(objRootNode, "AgntNum", m_PolicySearchConfig.AgntNum.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdZip", m_PolicySearchConfig.InsrdZip.ToString());
                    this.CreateAndSetElement(objRootNode, "CustNum", m_PolicySearchConfig.CustNum.ToString());
                    this.CreateAndSetElement(objRootNode, "MstrCmpny", m_PolicySearchConfig.MstrCmpny.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdCity", m_PolicySearchConfig.InsrdCity.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdSSN", m_PolicySearchConfig.InsrdSSN.ToString());
                    this.CreateAndSetElement(objRootNode, "GrpNum", m_PolicySearchConfig.GrpNum.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdLastName", m_PolicySearchConfig.InsrdLastName.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdFirstName", m_PolicySearchConfig.InsrdFirstName.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdName", m_PolicySearchConfig.InsrdName.ToString());
                    this.CreateAndSetElement(objRootNode, "SysNameText", m_PolicySearchConfig.SysNameText.ToString());
                    this.CreateAndSetElement(objRootNode, "PolSymText", m_PolicySearchConfig.PolSymText.ToString());
                    this.CreateAndSetElement(objRootNode, "ModuleText", m_PolicySearchConfig.ModuleText.ToString());
                    this.CreateAndSetElement(objRootNode, "LobText", m_PolicySearchConfig.LobText.ToString());
                    this.CreateAndSetElement(objRootNode, "PolNumText", m_PolicySearchConfig.PolNumText.ToString());
                    this.CreateAndSetElement(objRootNode, "PolStateText", m_PolicySearchConfig.PolStateText.ToString());
                    this.CreateAndSetElement(objRootNode, "LocCmpnyText", m_PolicySearchConfig.LocCmpnyText.ToString());
                    this.CreateAndSetElement(objRootNode, "LossDateText", m_PolicySearchConfig.LossDateText.ToString());
                    this.CreateAndSetElement(objRootNode, "AgntNumText", m_PolicySearchConfig.AgntNumText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdZipText", m_PolicySearchConfig.InsrdZipText.ToString());
                    this.CreateAndSetElement(objRootNode, "CustNumText", m_PolicySearchConfig.CustNumText.ToString());
                    this.CreateAndSetElement(objRootNode, "MstrCmpnyText", m_PolicySearchConfig.MstrCmpnyText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdCityText", m_PolicySearchConfig.InsrdCityText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdSSNText", m_PolicySearchConfig.InsrdSSNText.ToString());
                    this.CreateAndSetElement(objRootNode, "GrpNumText", m_PolicySearchConfig.GrpNumText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdLastNameText", m_PolicySearchConfig.InsrdLastNameText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdFirstNameText", m_PolicySearchConfig.InsrdFirstNameText.ToString());
                    this.CreateAndSetElement(objRootNode, "InsrdNameText", m_PolicySearchConfig.InsrdNameText.ToString());
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.GetPolicySearchConfig.Err", m_iClientId), p_objException);//rkaur27
            }
            return objRetDoc;
        }

        // make a method pass objNode and return string

        /// <summary>
        /// Saves the configuration settings of Policy Search screen
        /// </summary>
        /// <param name="p_objInputDoc"></param>
        public void SavePolicySrchConfig(XmlDocument p_objInputDoc)
        {
            XmlDocument objPrevXml;
            XmlNode objNode;
            string sPrevXml = string.Empty;
            string sSql;

            try
            {
                m_PolicySearchConfig.SysName = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/SysName"), out bool bSuccess);
                m_PolicySearchConfig.PolSym = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/PolSym"), out bSuccess);
                m_PolicySearchConfig.Module = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/Module"), out bSuccess);
                m_PolicySearchConfig.Lob = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/Lob"), out bSuccess);
                m_PolicySearchConfig.PolNum = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/PolNum"), out bSuccess);
                m_PolicySearchConfig.PolState = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/PolState"), out bSuccess);
                m_PolicySearchConfig.LocCmpny = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/LocCmpny"), out bSuccess);
                m_PolicySearchConfig.LossDate = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/LossDate"), out bSuccess);
                m_PolicySearchConfig.AgntNum = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/AgntNum"), out bSuccess);
                m_PolicySearchConfig.InsrdZip = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdZip"), out bSuccess);
                m_PolicySearchConfig.CustNum = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/CustNum"), out bSuccess);
                m_PolicySearchConfig.MstrCmpny = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/MstrCmpny"), out bSuccess);
                m_PolicySearchConfig.InsrdCity = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdCity"), out bSuccess);
                m_PolicySearchConfig.InsrdSSN = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdSSN"), out bSuccess);
                m_PolicySearchConfig.GrpNum = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/GrpNum"), out bSuccess);
                m_PolicySearchConfig.InsrdLastName = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdLastName"), out bSuccess);
                m_PolicySearchConfig.InsrdFirstName = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdFirstName"), out bSuccess);
                m_PolicySearchConfig.InsrdName = Conversion.CastToType<bool>(this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdName"), out bSuccess);
                m_PolicySearchConfig.SysNameText = this.GetValue(p_objInputDoc, "PolicySearchConfig/SysNameText");
                m_PolicySearchConfig.PolSymText = this.GetValue(p_objInputDoc, "PolicySearchConfig/PolSymText");
                m_PolicySearchConfig.ModuleText = this.GetValue(p_objInputDoc, "PolicySearchConfig/ModuleText");
                m_PolicySearchConfig.LobText = this.GetValue(p_objInputDoc, "PolicySearchConfig/LobText");
                m_PolicySearchConfig.PolNumText = this.GetValue(p_objInputDoc, "PolicySearchConfig/PolNumText");
                m_PolicySearchConfig.PolStateText = this.GetValue(p_objInputDoc, "PolicySearchConfig/PolStateText");
                m_PolicySearchConfig.LocCmpnyText = this.GetValue(p_objInputDoc, "PolicySearchConfig/LocCmpnyText");
                m_PolicySearchConfig.LossDateText = this.GetValue(p_objInputDoc, "PolicySearchConfig/LossDateText");
                m_PolicySearchConfig.AgntNumText = this.GetValue(p_objInputDoc, "PolicySearchConfig/AgntNumText");
                m_PolicySearchConfig.InsrdZipText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdZipText");
                m_PolicySearchConfig.CustNumText = this.GetValue(p_objInputDoc, "PolicySearchConfig/CustNumText");
                m_PolicySearchConfig.MstrCmpnyText = this.GetValue(p_objInputDoc, "PolicySearchConfig/MstrCmpnyText");
                m_PolicySearchConfig.InsrdCityText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdCityText");
                m_PolicySearchConfig.InsrdSSNText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdSSNText");
                m_PolicySearchConfig.GrpNumText = this.GetValue(p_objInputDoc, "PolicySearchConfig/GrpNumText");
                m_PolicySearchConfig.InsrdLastNameText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdLastNameText");
                m_PolicySearchConfig.InsrdFirstNameText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdFirstNameText");
                m_PolicySearchConfig.InsrdNameText = this.GetValue(p_objInputDoc, "PolicySearchConfig/InsrdNameText");

                sSql = "SELECT CONFIG_XML FROM POLICY_SRCH_CONFIG WHERE DSN_ID = " + DsnId;
                using DbReader objReader = DbFactory.GetDbReader(m_ConnectionString, sSql);
                if (objReader.Read())
                {
                    sPrevXml = Convert.ToString(objReader.GetValue("CONFIG_XML"));
                }
               
                sPrevXml = sPrevXml.Trim();
                objPrevXml = new XmlDocument();

                if (sPrevXml != string.Empty)
                {
                    objPrevXml.LoadXml(sPrevXml);
                }

                CreateDefaultXML(objPrevXml);

                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/SysName/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.SysName);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolSym/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.PolSym);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/Module/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.Module);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/Lob/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.Lob);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolNum/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.PolNum);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolState/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.PolState);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/LocCmpny/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.LocCmpny);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/LossDate/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.LossDate);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/AgntNum/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.AgntNum);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdZip/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdZip);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/CustNum/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.CustNum);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/MstrCmpny/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.MstrCmpny);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdCity/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdCity);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdSSN/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdSSN);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/GrpNum/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.GrpNum);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdLastName/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdLastName);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdFirstName/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdFirstName);
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdName/@selected");
                objNode.Value = AppendNodeValueSave(m_PolicySearchConfig.InsrdName);

                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/SysNameText/@value");
                objNode.Value = m_PolicySearchConfig.SysNameText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolSymText/@value");
                objNode.Value = m_PolicySearchConfig.PolSymText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/ModuleText/@value");
                objNode.Value = m_PolicySearchConfig.ModuleText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/LobText/@value");
                objNode.Value = m_PolicySearchConfig.LobText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolNumText/@value");
                objNode.Value = m_PolicySearchConfig.PolNumText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/PolStateText/@value");
                objNode.Value = m_PolicySearchConfig.PolStateText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/LocCmpnyText/@value");
                objNode.Value = m_PolicySearchConfig.LocCmpnyText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/LossDateText/@value");
                objNode.Value = m_PolicySearchConfig.LossDateText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/AgntNumText/@value");
                objNode.Value = m_PolicySearchConfig.AgntNumText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdZipText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdZipText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/CustNumText/@value");
                objNode.Value = m_PolicySearchConfig.CustNumText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/MstrCmpnyText/@value");
                objNode.Value = m_PolicySearchConfig.MstrCmpnyText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdCityText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdCityText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdSSNText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdSSNText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/GrpNumText/@value");
                objNode.Value = m_PolicySearchConfig.GrpNumText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdLastNameText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdLastNameText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdFirstNameText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdFirstNameText;
                objNode = objPrevXml.SelectSingleNode("//setting/PolicySearchConfig/InsrdNameText/@value");
                objNode.Value = m_PolicySearchConfig.InsrdNameText;

                this.SaveXmlToDb(objPrevXml.OuterXml);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.SavePolicySrchConfig.Err", m_iClientId), p_objException);//rkaur27
            }
        }

        #endregion

        #region Private Methods


        private string AppendNodeValueSave(bool property)
        {
            return property ? "1" : "0";
        }

        private string GetNodeValue(XmlNode objNode)
        {
            return objNode?.Value?.ToString() ?? string.Empty;
        }

        private bool GetBooleanNodeValue(XmlNode objNode)
        {
            return objNode?.Value?.ToString().Equals("1") ?? false;
        }

        /// <summary>
        /// Create and Set the Text of the New Node.
        /// </summary>
        /// <param name="p_objParentNode">Parent node</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <param name="p_sText">Inner Text.</param>
        private void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText)
        {
            try
            {
                XmlElement objChildNode = null;
                this.CreateAndSetElement(p_objParentNode, p_sNodeName, p_sText, ref objChildNode);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.CreateAndSetElement.Err", m_iClientId), p_objEx);//rkaur27
            }
        }

        /// <summary>
        /// Create and Set the Text of the New Node.
        /// </summary>
        /// <param name="p_objParentNode">Parent node</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <param name="p_sText">Inner Text.</param>
        /// <param name="p_objChildNode">Child Node Refrence</param>
        private void CreateAndSetElement(XmlElement p_objParentNode, string p_sNodeName, string p_sText, ref XmlElement p_objChildNode)
        {
            try
            {
                CreateElement(p_objParentNode, p_sNodeName, ref p_objChildNode);
                p_objChildNode.InnerText = p_sText;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.CreateAndSetElement.Err", m_iClientId), p_objEx);//rkaur27
            }
        }

        ///// <summary>
        ///// Create new Element in the Xml Document.
        ///// </summary>
        ///// <param name="p_objParentNode">Parent node</param>
        ///// <param name="p_sNodeName">Node Name</param>
        ///// <param name="p_objChildNode">Refrence to the New Node Created.</param>
        private void CreateElement(XmlElement p_objParentNode, string p_sNodeName, ref XmlElement p_objChildNode)
        {
            try
            {
                p_objChildNode = p_objParentNode.OwnerDocument.CreateElement(p_sNodeName);
                p_objParentNode.AppendChild(p_objChildNode);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.CreateElement.Err", m_iClientId), p_objEx);//rkaur27
            }
        }

        /// <summary>
        /// Get Value of the Node.
        /// </summary>
        /// <param name="p_objDocument">Input document.</param>
        /// <param name="p_sNodeName">Node Name</param>
        /// <returns>Node Inner Text.</returns>
        private string GetValue(XmlDocument p_objDocument, string p_sNodeName)
        {
            XmlElement objNode;
            string sValue = string.Empty;

            try
            {
                objNode = (XmlElement)p_objDocument.SelectSingleNode("//" + p_sNodeName);

                if (objNode != null)
                    sValue = objNode.InnerText;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("ExecutiveSummary.GetValue.Err", m_iClientId), p_objEx);//rkaur27
            }
            return (sValue);
        }

        /// <summary>
        /// Creates default XML template for Policy search default configuration values
        /// </summary>
        /// <param name="p_objPrevXML"></param>
        private void CreateDefaultXML(XmlDocument p_objPrevXML)
        {
            XmlElement objTempNode;
            XmlElement objParentNode = null;
            try
            {
                if (p_objPrevXML == null)
                {
                    p_objPrevXML = new XmlDocument();
                }
                // Create setting node if Not present.
                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("/setting");
                if (objTempNode == null)
                {
                    objTempNode = p_objPrevXML.CreateElement("setting");
                    p_objPrevXML.AppendChild(objTempNode);
                }

                // Create PolicySearchConfig node if Not present.
                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "/setting", "PolicySearchConfig", "selected");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/SysName");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "SysName", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolSym");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolSym", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/Module");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "Module", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/Lob");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "Lob", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolNum");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolNum", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolState");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolState", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/LocCmpny");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "LocCmpny", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/LossDate");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "LossDate", "selected");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/AgntNum");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "AgntNum", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdZip");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdZip", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/CustNum");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "CustNum", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/MstrCmpny");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "MstrCmpny", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdCity");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdCity", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdSSN");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdSSN", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/GrpNum");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "GrpNum", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdLastName");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdLastName", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdFirstName");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdFirstName", "selected");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdName");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdName", "selected");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/SysNameText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "SysNameText", "value");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolSymText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolSymText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/ModuleText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "ModuleText", "value");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/LobText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "LobText", "value");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolNumText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolNumText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/PolStateText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "PolStateText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/LocCmpnyText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "LocCmpnyText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/LossDateText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "LossDateText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/AgntNumText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "AgntNumText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdZipText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdZipText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/CustNumText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "CustNumText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/MstrCmpnyText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "MstrCmpnyText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdCityText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdCityText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdSSNText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdSSNText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/GrpNumText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "GrpNumText", "value");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdLastNameText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdLastNameText", "value");

                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdFirstNameText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdFirstNameText", "value");


                objTempNode = (XmlElement)p_objPrevXML.SelectSingleNode("//PolicySearchConfig/InsrdNameText");

                objParentNode = GetDefaultXml(objParentNode, objTempNode, p_objPrevXML, "//PolicySearchConfig", "InsrdNameText", "value");
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.CreateDefaultXML.Err", m_iClientId), p_objException);//rkaur27
            }

        }

        private XmlElement GetDefaultXml(XmlElement objParentNode, XmlElement objTempNode, XmlDocument objprexmlnode, string selectproperty, string createproperty, string attribute)
        {
            string value = "";
            if (objTempNode == null)
            {
                objParentNode = (XmlElement)objprexmlnode.SelectSingleNode(selectproperty);
                objTempNode = objprexmlnode.CreateElement(createproperty);
                objTempNode.SetAttribute(attribute, value);
                objParentNode.AppendChild(objTempNode);
            }

            return objParentNode;
        }

        /// <summary>
        /// Save Policy search configuration xml to database
        /// </summary>
        /// <param name="p_sConfigXml"></param>

        private void SaveXmlToDb(string p_sConfigXml)
        {
            DbWriter objWriter;
            string sSQL;

            try
            {
                sSQL = "DELETE FROM POLICY_SRCH_CONFIG WHERE DSN_ID = " + DsnId;
                using DbConnection objConn = DbFactory.GetDbConnection(m_ConnectionString);
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objConn.Close();

                objWriter = DbFactory.GetDbWriter(m_ConnectionString);
                objWriter.Tables.Add("POLICY_SRCH_CONFIG");
                objWriter.Fields.Add("DSN_ID", DsnId);
                objWriter.Fields.Add("CONFIG_XML", p_sConfigXml);
                objWriter.Execute();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("PolicySearchConfig.SaveXmlToDb.Err", m_iClientId), p_objException);//rkaur27
            }
        }
        #endregion
    }
}