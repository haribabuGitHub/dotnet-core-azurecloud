// <copyright file="CodeRelationships.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    /// Purpose :   Contains the methods for Code Relationships.
    /// </summary>
    public class CodeRelationships : UtilitiesBase
    {
        private string dboUserId = string.Empty;
        private int langCode = 0;
        private int clientId = 0;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private IConfiguration localConfig;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRelationships"/> class.
        /// </summary>
        /// <param name="p_connString">Main Connection String.</param>
        /// <param name="p_clientId">ClientId.</param>
        /// <param name="configJson">appseting configurations.</param>
        /// <param name="connectionStringKeys">Connection String List.</param>
        public CodeRelationships(string p_connString, int p_clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
            : base(p_connString, p_clientId, configJson, connectionStringKeys)
        {
            this.localConfig = configJson;
            this.ConnectString = p_connString;
            this.clientId = p_clientId;
            this.connectionStrings = connectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRelationships"/> class.
        /// </summary>
        /// <param name="p_connString">Main Connection String.</param>
        /// <param name="p_userName">User Name.</param>
        /// <param name="p_clientId">ClientId.</param>
        /// <param name="configJson">appseting configurations.</param>
        /// <param name="connectionStringKeys">Connection String List.</param>
        public CodeRelationships(string p_connString, string p_userName, int p_clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
            : base(p_connString, p_userName, p_clientId, configJson, connectionStringKeys)
        {
            this.localConfig = configJson;
            this.ConnectString = p_connString;
            this.clientId = p_clientId;
            this.connectionStrings = connectionStringKeys;
            this.dboUserId = p_userName;
            this.Initialize();
        }

        private enum TableIDs
        {
            ROLE = 1,
            COMPONENT = 2,
            ROLE_TO_EXCLUDE = 3,
        }

        /// <summary>
        /// Gets or sets languageCode.
        /// </summary>
        public int LanguageCode
        {
            get
            {
                return this.langCode;
            }

            set
            {
                this.langCode = value;
            }
        }

        /// <summary>
        /// Gets the data for code Realtionship Load screen.
        /// </summary>
        /// <param name="p_objDoc">XmlDocument Instance.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument Get(XmlDocument p_objDoc)
        {
            XmlNode objNode = null;
            int tableId1 = 0;
            int tableId2 = 0;
            XmlDocument objXmlDocument = null;
            string relationshipId = string.Empty;
            int subTableId = 0;
            int notDet = 0;
            int dedTypeTable = 0;
            bool coverageToReserve = false;
            SysSettings objsettings = null;
            string codeIdList = string.Empty;
            try
            {
                objsettings = new SysSettings(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings);
                using (DbConnection objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    using (LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings))
                    {
                        dedTypeTable = objCache.GetTableId("DEDUCTIBLE_TYPE");
                        notDet = objCache.GetCodeId("None", "DEDUCTIBLE_TYPE");
                        int iStateTableId = objCache.GetTableId("STATES");
                        objXmlDocument = new XmlDocument();
                        objXmlDocument = p_objDoc;

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToRsvTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString();
                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToTransTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString();
                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']");
                        relationshipId = objNode.InnerText;

                        this.LoadRelationShipType(objXmlDocument, objsettings, objCache);

                        if (string.Equals(relationshipId, "0") || string.Equals(relationshipId, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString();
                            tableId1 = objCache.GetTableId("CLAIM_TYPE");
                            tableId2 = objCache.GetTableId("LOSS_COMPONENT");
                            subTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("CLAIM_TYPE");
                            tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("CLAIM_TYPE");
                            tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase) || string.Equals(relationshipId, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = (int)TableIDs.COMPONENT;
                            tableId2 = (int)TableIDs.ROLE;
                            subTableId = objCache.GetTableId("ROL_AND_COMP");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                            tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_RSV_TYPE");
                            coverageToReserve = true;
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                            tableId2 = objCache.GetTableId("TRANS_TYPES");
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("DECTOROLE", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("DECEASED");
                            tableId2 = (int)TableIDs.ROLE;
                            subTableId = objCache.GetTableId("DECEASED_AND_ROLE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("DOTODAN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("DOCUMENT_CODE");
                            tableId2 = objCache.GetTableId("DOCUMENT_ACTION_CODE");
                            subTableId = objCache.GetTableId("DO_AND_DAN");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("FOTOFAN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("FORMS_CODE");
                            tableId2 = objCache.GetTableId("FORM_ACTION_CODE");
                            subTableId = objCache.GetTableId("FO_AND_FAN");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("WFTOFO", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("WORKFLOW_CODE");
                            tableId2 = objCache.GetTableId("FORMS_CODE");
                            subTableId = objCache.GetTableId("WF_AND_FM");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = (int)TableIDs.ROLE;
                            tableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                            subTableId = objCache.GetTableId("ROL_AND_EXC");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            tableId2 = objCache.GetTableId("POLICY_TYPES");
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                        }
                        else if (string.Compare(relationshipId, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            tableId1 = objCache.GetTableId("DEDUCTIBLE_TYPE");
                            tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            subTableId = objCache.GetTableId("DED_TYPE_AND_COV_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("AIA_CODE_12");
                            tableId2 = objCache.GetTableId("STATES");
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("AIA_CODE_34");
                            tableId2 = objCache.GetTableId("STATES");
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("AIA_CODE_56");
                            tableId2 = objCache.GetTableId("STATES");
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            tableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                            subTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                            tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            subTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                            tableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                            subTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");
                        }

                        this.LoadRelationShipSubType(objXmlDocument, subTableId);

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']");
                        if (objNode.InnerText == "0")
                        {
                            XmlNode objNode1 = objXmlDocument.SelectSingleNode("//control[@name='lstRelationshipSubType']");
                            if (objNode1.HasChildNodes)
                            {
                                objNode.InnerText = objNode1.FirstChild.Attributes["value"].Value;
                            }
                        }

                        this.GetComponentCodeList(objXmlDocument, tableId1, iStateTableId, coverageToReserve, objCache, false);
                        this.GetComponentCodeList(objXmlDocument, tableId2, iStateTableId, coverageToReserve, objCache, true);
                        objCon.Close();
                    }
                }

                return objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.Get.Error", this.clientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the Relationship Sub Data for code Realtionship screen.
        /// </summary>
        /// <param name="p_objDoc">XmlDocument instance.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetSubData(XmlDocument p_objDoc)
        {
            XmlNode objNode = null;
            int tableId1 = 0;
            int tableId2 = 0;
            XmlDocument objXmlDocument = null;
            string relationshipId = string.Empty;
            string subRelationShipId = string.Empty;
            int subTableId = 0;
            string codeIdList = string.Empty;
            bool coverageToReserve = false;
            try
            {
                using (DbConnection objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    using (LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings))
                    {
                        int iStateTableId = objCache.GetTableId("STATES");
                        objXmlDocument = new XmlDocument();
                        objXmlDocument = p_objDoc;

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToRsvTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString();
                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToTransTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString();
                        }

                        SysSettings objsettings = new SysSettings(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings);
                        this.LoadRelationShipType(objXmlDocument, objsettings, objCache);

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']");
                        relationshipId = objNode.InnerText;

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']");
                        subRelationShipId = objNode.InnerText;

                        if (string.Equals(relationshipId, "0"))
                        {
                            tableId1 = objCache.GetTableId("CLAIM_TYPE");
                            tableId2 = objCache.GetTableId("LOSS_COMPONENT");
                            subTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("CTTOLC", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("LOSS_COMPONENT");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("LOSS_COMPONENT");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("POLTOCT", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase) || string.Equals(relationshipId, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("ROL_AND_COMP");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.ROLE;
                                tableId2 = (int)TableIDs.COMPONENT;
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.COMPONENT;
                                tableId2 = (int)TableIDs.ROLE;
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_RSV_TYPE");
                            coverageToReserve = true;
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("CLTORL", "CVG_TYPE_AND_RSV_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("RLTOCL", "CVG_TYPE_AND_RSV_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                            tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                            tableId2 = objCache.GetTableId("TRANS_TYPES");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("DECTOROLE", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("DECEASED_AND_ROLE");
                            tableId1 = objCache.GetTableId("DECEASED");
                            tableId2 = (int)TableIDs.ROLE;
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = (int)TableIDs.ROLE;
                            tableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                            subTableId = objCache.GetTableId("ROL_AND_EXC");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("POLTOPT", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("POLICY_TYPES");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_TYPES");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                            }
                        }
                        else if (string.Compare(relationshipId, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            subTableId = objCache.GetTableId("DED_TYPE_AND_COV_TYPE");
                            tableId1 = objCache.GetTableId("DEDUCTIBLE_TYPE");
                            tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("JDTOAIA12", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_12");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_12");
                                tableId2 = objCache.GetTableId("STATES");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("JDTOAIA34", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_34");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_34");
                                tableId2 = objCache.GetTableId("STATES");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("JDTOAIA56", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_56");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_56");
                                tableId2 = objCache.GetTableId("STATES");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("RLTOLL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("LIMIT_TYPE_CODE");
                            }
                            else if (string.Equals(subRelationShipId, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                                subTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                            }
                        }
                        else if (string.Equals(relationshipId, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (string.Equals(subRelationShipId, objCache.GetCodeId("RETOF", "RULE_ENGINE_FUNCTIONALITY").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                                tableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                                subTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");
                            }
                        }

                        this.LoadRelationShipSubType(objXmlDocument, subTableId);
                        this.GetComponentCodeList(objXmlDocument, tableId1, iStateTableId, coverageToReserve, objCache, false);
                        this.GetComponentCodeList(objXmlDocument, tableId2, iStateTableId, coverageToReserve, objCache, true);
                        objCon.Close();
                    }
                }

                return objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.GetSubData.Error", this.clientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the data on the selection of Code1.
        /// </summary>
        /// <param name="p_objDoc">XmlDocument instance.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument GetRelatedLossComponents(XmlDocument p_objDoc)
        {
            XmlNode objNode = null;
            string selectedCode = string.Empty;
            string tempVal = string.Empty;
            DataSet objDS = null;
            StringBuilder sbSql = null;
            XmlDocument objXmlDocument = null;
            string relationshipCode = null;
            string pageType = null;
            string subRelationShipType = null;
            int tableId1 = 0;
            int tableId2 = 0;
            int subTableId = 0;
            bool coverageToReserve = false;
            bool isOneToMany = false;
            XmlNode toRemove = null;
            DbReader objReader = null;
            XmlNode toAdd = null;
            try
            {
                using (DbConnection objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    using (LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings))
                    {
                        objXmlDocument = new XmlDocument();
                        objXmlDocument = p_objDoc;

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToRsvTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString();
                        }

                        objNode = objXmlDocument.SelectSingleNode("//control[@name='cvgToTransTypeShortId']");
                        if (objNode != null)
                        {
                            objNode.InnerText = objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString();
                        }

                        SysSettings objsettings = new SysSettings(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings);
                        this.LoadRelationShipType(objXmlDocument, objsettings, objCache);

                        relationshipCode = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']").InnerText;
                        subRelationShipType = objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']").InnerText;

                        if (string.Equals(relationshipCode, "0") || string.Equals(relationshipCode, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("CTTOLC", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("LOSS_COMPONENT");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                pageType = "O";
                                tableId1 = objCache.GetTableId("LOSS_COMPONENT");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase) || string.Equals(relationshipCode, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("ROL_AND_COMP");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.ROLE;
                                tableId2 = (int)TableIDs.COMPONENT;
                                pageType = "O";
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.COMPONENT;
                                tableId2 = (int)TableIDs.ROLE;
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = (int)TableIDs.ROLE;
                            tableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                            subTableId = objCache.GetTableId("ROL_AND_EXC");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTEX", "ROL_AND_EXC").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                pageType = "U";
                                toRemove = objXmlDocument.SelectSingleNode("//control[@name='txtRemoveComponents']");
                                if (toRemove != null)
                                {
                                    toRemove.InnerText = string.Empty;
                                    toRemove.InnerText = objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("POLTOCT", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                pageType = "O";
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("POLTOPT", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("POLICY_TYPES");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_TYPES");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                pageType = "O";
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            tableId1 = objCache.GetTableId("DEDUCTIBLE_TYPE");
                            tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            subTableId = objCache.GetTableId("DED_TYPE_AND_COV_TYPE");
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("DEDTOCOVT", "DED_TYPE_AND_COV_TYPE").ToString(), true) == 0)
                            {
                                pageType = string.Empty;
                                isOneToMany = true;
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA12", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_12");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_12");
                                tableId2 = objCache.GetTableId("STATES");
                                pageType = "O";
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA34", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_34");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_34");
                                tableId2 = objCache.GetTableId("STATES");
                                pageType = "O";
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA56", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_56");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_56");
                                tableId2 = objCache.GetTableId("STATES");
                                pageType = "O";
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("RESERVE_TYPE");
                            subTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTOLL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("LIMIT_TYPE_CODE");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                                pageType = "O";
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            tableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                            tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            subTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), true) == 0)
                            {
                                pageType = string.Empty;
                                isOneToMany = true;
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            coverageToReserve = true;
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_RSV_TYPE");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("CLTORL", "CVG_TYPE_AND_RSV_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTOCL", "CVG_TYPE_AND_RSV_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                            tableId2 = objCache.GetTableId("TRANS_TYPES");
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("DECTOROLE", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("DECEASED");
                            tableId2 = (int)TableIDs.ROLE;
                            subTableId = objCache.GetTableId("DECEASED_AND_ROLE");
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                            tableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                            subTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");
                        }

                        this.LoadRelationShipSubType(objXmlDocument, subTableId);

                        selectedCode = objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                        objNode = objXmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']");
                        sbSql = new StringBuilder();

                        if (pageType == "O")
                        {
                            sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                            sbSql.Append(" WHERE CODE2 = " + selectedCode);
                            sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                            sbSql.Append(" AND  DELETED_FLAG = 0 ");
                        }
                        else
                        {
                            sbSql.Append(" SELECT CODE2 AS CODE FROM CODE_X_CODE ");
                            sbSql.Append(" WHERE CODE1 = " + selectedCode);
                            sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                            sbSql.Append(" AND  DELETED_FLAG = 0 ");
                            if (string.Equals(pageType, "U"))
                            {
                                sbSql.Append(" UNION ");
                                sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                                sbSql.Append(" WHERE CODE2 = " + selectedCode);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                sbSql.Append(" AND  DELETED_FLAG = 0 ");
                            }
                        }

                        using (objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId))
                        {
                            foreach (DataRow dr in objDS.Tables[0].Rows)
                            {
                                if (tempVal == string.Empty)
                                {
                                    tempVal = dr["CODE"].ToString();
                                }
                                else
                                {
                                    tempVal = tempVal + "," + dr["CODE"];
                                }
                            }
                        }
                        if (isOneToMany)
                        {
                            toRemove = objXmlDocument.SelectSingleNode("//control[@name='txtRemoveComponents']");
                            toAdd = objXmlDocument.SelectSingleNode("//control[@name='txtAddComponents']");

                            if (toRemove != null && toAdd != null)
                            {
                                toAdd.InnerText = toRemove.InnerText;
                                toRemove.InnerText = string.Empty;

                                sbSql.Remove(0, sbSql.Length);
                                if (string.Compare(pageType, "O", StringComparison.InvariantCultureIgnoreCase) == 0)
                                {
                                    sbSql.Append(" SELECT CODE1 AS CODE FROM CODE_X_CODE ");
                                    sbSql.Append(" WHERE CODE2 <> ").Append(selectedCode);
                                }
                                else
                                {
                                    sbSql.Append(" SELECT CODE2 AS CODE FROM CODE_X_CODE ");
                                    sbSql.Append(" WHERE CODE1 <> ").Append(selectedCode);
                                }

                                sbSql.Append(" AND REL_TYPE_CODE =").Append(relationshipCode);
                                sbSql.Append(" AND  DELETED_FLAG = 0 ");

                                using (objReader = objCon.ExecuteReader(sbSql.ToString()))
                                {
                                    while (objReader.Read())
                                    {
                                        toRemove.InnerText = string.IsNullOrEmpty(toRemove.InnerText) ? objReader["CODE"].ToString()
                                           : string.Concat(toRemove.InnerText, ",", objReader["CODE"].ToString());
                                    }
                                }
                            }
                        }

                        objNode.InnerText = tempVal;
                        this.GetComponentCodeList(objXmlDocument, tableId1, objCache.GetTableId("STATES"), coverageToReserve, objCache, false);
                        this.GetComponentCodeList(objXmlDocument, tableId2, objCache.GetTableId("STATES"), coverageToReserve, objCache, true);
                        objCon.Close();
                    }
                }

                return objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.GetRelatedLossComponents.Error", this.clientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves the relationship Into Database.
        /// </summary>
        /// <param name="p_objXmlDocument">XmlDocument instance.</param>
        /// <returns>XmlDocument.</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            int rowID = 0;
            string[] codeList;
            string code1 = null;
            string code2 = null;
            StringBuilder sbSql = null;
            DataSet objDS = null;
            string updateList = null;
            ArrayList insertList = new ArrayList();
            bool isPresent = true;
            string relationshipCode = null;
            string subRelationShipType = null;
            int tableId1 = 0;
            int tableId2 = 0;
            int subTableId = 0;
            bool coverageToReserve = false;
            try
            {
                using (DbConnection objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    using (LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings))
                    {
                        this.XMLDoc = p_objXmlDocument;

                        objElm = (XmlElement)this.XMLDoc.SelectSingleNode("//control[@name='cvgToRsvTypeShortId']");
                        if (objElm != null)
                        {
                            objElm.InnerText = objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString();
                        }

                        objElm = (XmlElement)this.XMLDoc.SelectSingleNode("//control[@name='cvgToTransTypeShortId']");
                        if (objElm != null)
                        {
                            objElm.InnerText = objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString();
                        }

                        SysSettings objsettings = new SysSettings(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings);
                        this.LoadRelationShipType(this.XMLDoc, objsettings, objCache);

                        relationshipCode = p_objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipType']").InnerText;
                        subRelationShipType = p_objXmlDocument.SelectSingleNode("//control[@name='cboRelationshipSubType']").InnerText;

                        if (relationshipCode.EndsWith("-O"))
                        {
                            relationshipCode = relationshipCode.Remove(relationshipCode.Length - 2, 2);
                        }

                        if (string.Equals(relationshipCode, "0") || string.Equals(relationshipCode, objCache.GetCodeId("CTTOLC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("CLAIM_AND_LOSS_COMPONENT");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("CTTOLC", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("LOSS_COMPONENT");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("LCTOCT", "CLAIM_AND_LOSS_COMPONENT").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("LOSS_COMPONENT");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RCCRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase) || string.Equals(relationshipCode, objCache.GetCodeId("RCCRTN", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']") != null)
                            {
                                p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']").InnerText = "-1";
                            }

                            subTableId = objCache.GetTableId("ROL_AND_COMP");
                            if (string.Equals(subRelationShipType, objCache.GetCodeId("COTRL", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.COMPONENT;
                                tableId2 = (int)TableIDs.ROLE;
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTCO", "ROL_AND_COMP").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = (int)TableIDs.ROLE;
                                tableId2 = (int)TableIDs.COMPONENT;
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RECRT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']") != null)
                            {
                                p_objXmlDocument.SelectSingleNode("//control[@name='ClearPICache']").InnerText = "-1";
                            }

                            tableId1 = (int)TableIDs.ROLE;
                            tableId2 = (int)TableIDs.ROLE_TO_EXCLUDE;
                            subTableId = objCache.GetTableId("ROL_AND_EXC");
                            if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                            {
                                code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_CLAIM_TYPE");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("POLTOCT", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("CLAIM_TYPE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("CTTOPOL", "POLICY_LOB_AND_CLAIM_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("CLAIM_TYPE");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("POLTOPT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("POLICY_LOB_AND_POLICY_TYPE");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("POLTOPT", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                tableId2 = objCache.GetTableId("POLICY_TYPES");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("PTTOPOL", "POLICY_LOB_AND_POLICY_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("POLICY_TYPES");
                                tableId2 = objCache.GetTableId("POLICY_CLAIM_LOB");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("DEDTOCOVT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            tableId1 = objCache.GetTableId("DEDUCTIBLE_TYPE");
                            tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            subTableId = objCache.GetTableId("DED_TYPE_AND_COV_TYPE");
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("DEDTOCOVT", "DED_TYPE_AND_COV_TYPE").ToString(), true) == 0)
                            {
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("DECTOROLE", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            subTableId = objCache.GetTableId("DECEASED_AND_ROLE");
                            tableId1 = objCache.GetTableId("DECEASED");
                            tableId2 = (int)TableIDs.ROLE;
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("DECTOROLE", "DECEASED_AND_ROLE").ToString(), true) == 0)
                            {
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("CTTORT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            coverageToReserve = true;
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_RSV_TYPE");
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("CLTORL", "CVG_TYPE_AND_RSV_TYPE").ToString(), true) == 0)
                            {
                                tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("RLTOCL", "CVG_TYPE_AND_RSV_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("COVERAGE_TYPE");
                            }
                        }
                        else if (string.Compare(relationshipCode, objCache.GetCodeId("CTTOTT", "CODE_REL_TYPE").ToString(), true) == 0)
                        {
                            tableId1 = objCache.GetTableId("COVERAGE_TYPE");
                            tableId2 = objCache.GetTableId("TRANS_TYPES");
                            subTableId = objCache.GetTableId("CVG_TYPE_AND_TRANS_TYPE");
                            if (string.Compare(subRelationShipType, objCache.GetCodeId("CLTOTL", "CVG_TYPE_AND_TRANS_TYPE").ToString(), true) == 0)
                            {
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_12");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA12", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_12");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA12TOJD", "STATES_AND_AIA_CODE_12").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_12");
                                tableId2 = objCache.GetTableId("STATES");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_34");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA34", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_34");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA34TOJD", "STATES_AND_AIA_CODE_34").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_34");
                                tableId2 = objCache.GetTableId("STATES");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("STATES_AND_AIA_CODE_56");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("JDTOAIA56", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("STATES");
                                tableId2 = objCache.GetTableId("AIA_CODE_56");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("AIA56TOJD", "STATES_AND_AIA_CODE_56").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("AIA_CODE_56");
                                tableId2 = objCache.GetTableId("STATES");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RTTOLT", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("RSV_TYPE_AND_LIMIT_TYPE");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("RLTOLL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("RESERVE_TYPE");
                                tableId2 = objCache.GetTableId("LIMIT_TYPE_CODE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                            else if (string.Equals(subRelationShipType, objCache.GetCodeId("LLTORL", "RSV_TYPE_AND_LIMIT_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("LIMIT_TYPE_CODE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code2 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RTTODC", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            subTableId = objCache.GetTableId("RESERVE_TYP_AND_DAYS_CAL_METH");
                            if (string.IsNullOrEmpty(subRelationShipType) || string.Equals(subRelationShipType, objCache.GetCodeId("DCTORT", "RESERVE_TYP_AND_DAYS_CAL_METH").ToString(), StringComparison.InvariantCultureIgnoreCase))
                            {
                                tableId1 = objCache.GetTableId("DAYS_CALC_METHOD_CODE");
                                tableId2 = objCache.GetTableId("RESERVE_TYPE");
                                if (p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']") != null)
                                {
                                    code1 = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaimType']").InnerText;
                                }
                            }
                        }
                        else if (string.Equals(relationshipCode, objCache.GetCodeId("RETOFM", "CODE_REL_TYPE").ToString(), StringComparison.InvariantCultureIgnoreCase))
                        {
                            tableId1 = objCache.GetTableId("RULE_ENGINE_TYPE");
                            tableId2 = objCache.GetTableId("BUSSINESS_FUNCTIONS");
                            subTableId = objCache.GetTableId("RULE_ENGINE_FUNCTIONALITY");
                        }

                        this.LoadRelationShipSubType(this.XMLDoc, subTableId);

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='txtRelatedComponents']");
                        objElm.InnerText = objElm.InnerText.Trim();
                        codeList = objElm.InnerText.Split(',');

                        if (code1 != null)
                        {
                            sbSql = new StringBuilder();
                            updateList = string.Empty;
                            insertList.Clear();
                            sbSql.Append(" SELECT CODE2 FROM CODE_X_CODE");
                            sbSql.Append(" WHERE CODE1 =" + code1);
                            sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                            using (objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId))
                            {
                                foreach (string sCodeEid in codeList)
                                {
                                    isPresent = true;
                                    foreach (DataRow dr in objDS.Tables[0].Rows)
                                    {
                                        if (dr["CODE2"].ToString() == sCodeEid)
                                        {
                                            updateList = updateList + dr["CODE2"] + ",";
                                            isPresent = false;
                                            break;
                                        }
                                    }

                                    if (isPresent)
                                    {
                                        insertList.Add(sCodeEid);
                                    }
                                }
                            }

                            sbSql = null;
                            if (updateList.Length > 1)
                            {
                                sbSql = new StringBuilder();
                                updateList = updateList.Remove(updateList.Length - 1);
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE2 NOT IN (" + updateList + ")");
                                sbSql.Append(" AND CODE1 =" + code1);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());
                                sbSql = new StringBuilder();
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = 0, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE2 IN (" + updateList + ")");
                                sbSql.Append(" AND CODE1 =" + code1);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());
                            }
                            else
                            {
                                sbSql = new StringBuilder();
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE1 =" + code1);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());
                            }

                            sbSql = null;
                            if ((insertList != null) && insertList.Count > 0)
                            {
                                foreach (string sCodeEid in insertList)
                                {
                                    if (sCodeEid != string.Empty)
                                    {
                                        sbSql = new StringBuilder();
                                        rowID = Claims.Common.Utilities.GetNextUID(this.ConnectString, "CODE_X_CODE", this.clientId);
                                        sbSql.Append(" INSERT INTO CODE_X_CODE(ROW_ID,CODE1,CODE2,REL_TYPE_CODE,DELETED_FLAG,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD) VALUES ");
                                        sbSql.Append("(" + rowID + "," + code1 + "," + sCodeEid + "," + relationshipCode + ",0,'" + this.dboUserId + "',NULL," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ",NULL)");
                                        objCon.ExecuteNonQuery(sbSql.ToString());
                                    }
                                }
                            }
                        }

                        if (code2 != null)
                        {
                            sbSql = new StringBuilder();
                            updateList = string.Empty;
                            insertList.Clear();
                            sbSql.Append(" SELECT CODE1 FROM CODE_X_CODE");
                            sbSql.Append(" WHERE CODE2 =" + code2);
                            sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                            using (objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId))
                            {
                                foreach (string sCodeEid in codeList)
                                {
                                    isPresent = true;
                                    foreach (DataRow dr in objDS.Tables[0].Rows)
                                    {
                                        if (dr["CODE1"].ToString() == sCodeEid)
                                        {
                                            updateList = updateList + dr["CODE1"] + ",";
                                            isPresent = false;
                                            break;
                                        }
                                    }

                                    if (isPresent)
                                    {
                                        insertList.Add(sCodeEid);
                                    }
                                }
                            }

                            if ((updateList != null) && updateList.Length > 1)
                            {
                                sbSql = new StringBuilder();
                                updateList = updateList.Remove(updateList.Length - 1);
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE1 NOT IN (" + updateList + ")");
                                sbSql.Append(" AND CODE2 =" + code2);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());

                                sbSql = new StringBuilder();
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = 0, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE1 IN (" + updateList + ")");
                                sbSql.Append(" AND CODE2 =" + code2);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());
                            }
                            else
                            {
                                sbSql = new StringBuilder();
                                sbSql.Append(" UPDATE CODE_X_CODE SET DELETED_FLAG = -1, UPDATED_BY_USER='" + this.dboUserId + "',DTTM_RCD_LAST_UPD=" + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()));
                                sbSql.Append(" WHERE CODE2 =" + code2);
                                sbSql.Append(" AND REL_TYPE_CODE =" + relationshipCode);
                                objCon.ExecuteNonQuery(sbSql.ToString());
                            }

                            if ((insertList != null) && insertList.Count > 0)
                            {
                                foreach (string sCodeEid in insertList)
                                {
                                    if (sCodeEid != string.Empty)
                                    {
                                        sbSql = new StringBuilder();
                                        rowID = Claims.Common.Utilities.GetNextUID(this.ConnectString, "CODE_X_CODE", this.clientId);
                                        sbSql.Append(" INSERT INTO CODE_X_CODE(ROW_ID,CODE1,CODE2,REL_TYPE_CODE,DELETED_FLAG,ADDED_BY_USER,UPDATED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD) VALUES ");
                                        sbSql.Append("(" + rowID + "," + sCodeEid + "," + code2 + "," + relationshipCode + ",0,'" + this.dboUserId + "',NULL," + Claims.Common.Conversion.GetDateTime(DateTime.Now.ToString()) + ",NULL)");
                                        objCon.ExecuteNonQuery(sbSql.ToString());
                                    }
                                }
                            }
                        }

                        this.GetComponentCodeList(this.XMLDoc, tableId1, objCache.GetTableId("STATES"), coverageToReserve, objCache, false);
                        this.GetComponentCodeList(this.XMLDoc, tableId2, objCache.GetTableId("STATES"), coverageToReserve, objCache, true);
                    }
                }

                return this.XMLDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CodeRelationships.Save.Error", this.clientId), p_objEx);
            }
        }

        private void SetRoleRelation(XmlNode objNode, XmlDocument objXmlDocument, string sConditions)
        {
            StringBuilder sbSql = new StringBuilder();
            XmlElement objElement = null;
            SysSettings objsettings = new SysSettings(this.ConnectString, this.clientId, this.localConfig, this.connectionStrings);
            sbSql.Append("SELECT G.TABLE_ID, GT.TABLE_NAME ");
            sbSql.Append(" FROM GLOSSARY G ");
            sbSql.Append(" INNER JOIN GLOSSARY_TEXT GT ON GT.TABLE_ID = G.TABLE_ID ");
            if (string.Equals(sConditions, TableIDs.ROLE.ToString()) || string.Equals(sConditions, TableIDs.ROLE_TO_EXCLUDE.ToString()))
            {
                sbSql.Append(" WHERE G.GLOSSARY_TYPE_CODE IN (4,5,7) ");
            }
            else if (string.Equals(sConditions, TableIDs.COMPONENT.ToString()))
            {
                if (objsettings.UsePolicyInterface)
                {
                    sbSql.Append(" WHERE G.SYSTEM_TABLE_NAME IN ('EVENT','CLAIM', 'POLICY', 'CLAIM_X_LITIGATION') ");
                }
                else
                {
                    sbSql.Append(" WHERE G.SYSTEM_TABLE_NAME IN ('EVENT','CLAIM', 'CLAIM_X_LITIGATION') ");
                }
            }

            sbSql.Append(" ORDER BY GT.TABLE_NAME ");
            using DataSet objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId);
            foreach (DataRow dr in objDS.Tables[0].Rows)
            {
                objElement = objXmlDocument.CreateElement("label");
                objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["TABLE_ID"]));
                objElement.InnerText = Conversion.ConvertObjToStr(dr["TABLE_NAME"]).ToUpper().Trim();
                objNode.AppendChild(objElement);
            }
        }

        private void GetComponentCodeList(XmlDocument objXmlDocument, int iTableId2, int iStateTableId, bool bCoverageToReserve, LocalCache objCache, bool isComponent)
        {
            StringBuilder sbSql = new StringBuilder();
            DataSet objDS;
            XmlNode objNode;
            XmlElement objElement = null;

            if (isComponent)
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='lstComponentsCode']");
            }
            else
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='lstClaimType']");
            }

            while (objNode.HasChildNodes)
            {
                objNode.RemoveChild(objNode.FirstChild);
            }

            if (iTableId2 == iStateTableId)
            {
                sbSql.Append("SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0 AND STATE_NAME IS NOT NULL");
                sbSql.Append(" UNION SELECT STATE_ROW_ID,STATE_ID,STATE_NAME FROM STATES WHERE DELETED_FLAG = 0");
                sbSql.Append(" AND STATE_ID NOT IN (SELECT STATE_ID FROM STATES) ORDER BY STATE_ID ASC");
                objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId);
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    objElement = objXmlDocument.CreateElement("label");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["STATE_ROW_ID"]));
                    objElement.InnerText = Conversion.ConvertObjToStr(dr["STATE_ID"]).Trim() + " - "
                        + Conversion.ConvertObjToStr(dr["STATE_NAME"]).Trim();
                    objNode.AppendChild(objElement);
                }
            }
            else if (iTableId2 == (int)TableIDs.ROLE)
            {
                this.SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE.ToString());
            }
            else if (iTableId2 == (int)TableIDs.COMPONENT)
            {
                this.SetRoleRelation(objNode, objXmlDocument, TableIDs.COMPONENT.ToString());
            }
            else if (iTableId2 == (int)TableIDs.ROLE_TO_EXCLUDE)
            {
                this.SetRoleRelation(objNode, objXmlDocument, TableIDs.ROLE_TO_EXCLUDE.ToString());
            }
            else
            {
                sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + iTableId2);
                sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");
                if (isComponent && iTableId2 == objCache.GetTableId("RESERVE_TYPE") && bCoverageToReserve)
                {
                    sbSql.Append(" AND RELATED_CODE_ID NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')");
                }
                else if (iTableId2 == objCache.GetTableId("RULE_ENGINE_TYPE"))
                {
                    sbSql.Append(" AND CODES.SHORT_CODE NOT IN ('RMA','SCRIPT-EDITOR')");
                }
                sbSql.Append(" ORDER BY CODES.SHORT_CODE");

                sbSql = CommonFunctions.PrepareMultilingualQuery(sbSql.ToString(), objCache.GetTableName(iTableId2), this.LanguageCode, this.localConfig);
                objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId);
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    objElement = objXmlDocument.CreateElement("label");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objElement.InnerText = Conversion.ConvertObjToStr(dr["CODE1"]).Trim() + " - "
                        + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                    objNode.AppendChild(objElement);
                }
            }
        }

        private void LoadRelationShipType(XmlDocument objXmlDocument, SysSettings objsettings, LocalCache objCache)
        {
            XmlElement objElement = null;
            StringBuilder sbSql = new StringBuilder();
            XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name='lstRelationshipType']");
            while (objNode.HasChildNodes)
            {
                objNode.RemoveChild(objNode.FirstChild);
            }

            sbSql.Append(" SELECT CODES.CODE_ID,CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + objCache.GetTableId("CODE_REL_TYPE"));
            if (!objsettings.UseEntityRole)
            {
                sbSql.Append(" AND CODES.SHORT_CODE NOT IN('RECRT','NCCTOST') ");
            }
            else
            {
                sbSql.Append(" AND CODES.SHORT_CODE NOT IN('NCCTOST') ");
            }

            sbSql.Append(" ORDER BY CODES_TEXT.CODE_DESC");
            using (DataSet objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId))
            {
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    objElement = objXmlDocument.CreateElement("label");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objElement.InnerText = Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                    objNode.AppendChild(objElement);
                }
            }
        }

        private void LoadRelationShipSubType(XmlDocument objXmlDocument, int subTableId)
        {
            XmlElement objElement = null;
            StringBuilder sbSql = new StringBuilder();
            XmlNode objNode = objXmlDocument.SelectSingleNode("//control[@name='lstRelationshipSubType']");
            while (objNode.HasChildNodes)
            {
                objNode.RemoveChild(objNode.FirstChild);
            }

            sbSql.Append(" SELECT CODES.CODE_ID,CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND DELETED_FLAG = 0 AND CODES.TABLE_ID =" + subTableId);
            sbSql.Append(" ORDER BY CODES_TEXT.CODE_DESC");
            using (DataSet objDS = DbFactory.GetDataSet(this.ConnectString, sbSql.ToString(), this.clientId))
            {
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    objElement = objXmlDocument.CreateElement("label");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objElement.InnerText = Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                    objNode.AppendChild(objElement);
                }
            }
        }
    }
}