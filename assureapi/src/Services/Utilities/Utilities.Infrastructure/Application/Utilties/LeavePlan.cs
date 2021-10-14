namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;

    public class LeavePlan : UtilitiesUIListBase
    {
        #region "Member Variables"

        private bool _isDisposed = false;
        private readonly int clientId;

        /// <summary>
        /// Contains the table name.
        /// </summary>
        private const string m_sTableName = "LEAVE_PLAN";

        #region Properties Declaration
        /// <summary>
        /// Leave Plan Row Id.
        /// </summary>
        public int LPRowId { get; set; } = 0;
        /// <summary>
        /// Leave Plan name.
        /// </summary>
        public string LeavePlanName { get; set; } = "";
        /// <summary>
        /// Leave Plan Code.
        /// </summary>
        public string LeavePlanCode { get; set; } = "";
        /// <summary>
        /// Leave Plan Type Code.
        /// </summary>
        public int LPTypeCode { get; set; } = 0;
        /// <summary>
        /// Leave Plan Description.
        /// </summary>
        public string LeavePlanDesc { get; set; } = "";
        /// <summary>
        /// Leave Plan Status Code.
        /// </summary>
        public int LPStatusCode { get; set; } = 0;

        /// <summary>
        /// Flag to determine whether it is a default plan and applicable to all
        /// entities.
        /// </summary>
		public int DefaultFlag { get; set; } = 0;

        /// <summary>
        /// Allowed number of leaves. It is used in conjunction with m_AllowedPeriodType.
        /// </summary>
		public int AllowedNumber { get; set; } = 0;
        /// <summary>
        /// Determines the allowed period type like days,weeks or months.
        /// </summary>
		public int AllowedPeriodType { get; set; } = 0;
        /// <summary>
        /// Determines the time frame start date based on the end date.
        /// It is used in conjunction with m_iPerPeriodType.
        /// </summary>
		public int PerNumber { get; set; } = 0;
        /// <summary>
        /// Determines the per period type like days,weeks or months.
        /// </summary>
		public int PerPeriodType { get; set; } = 0;
        /// <summary>
        /// Hours per week for the employee under this plan.
        /// </summary>
		public double HoursPerWeek { get; set; } = 0.0;
        /// <summary>
        /// Determines the number of days/weeks/months after which the employee
        /// becomes eligible for this plan.
        /// </summary>
		public int EligBeneNumber { get; set; } = 0;
        /// <summary>
        /// Determines the benefit period type like days,weeks or months.
        /// </summary>
		public int BenePeriodType { get; set; } = 0;
        /// <summary>
        /// Benefit flag.
        /// </summary>
		public int BeneFirstFlag { get; set; } = 0;
        /// <summary>
        /// Hours employee must have worked in order to become eligible for
        /// this plan.
        /// </summary>
		public double EligHours { get; set; } = 0.0;
        /// <summary>
        /// Plan effective date.
        /// </summary>
		public string EffectiveDate { get; set; } = "";
        /// <summary>
        /// Plan expiration date.
        /// </summary>
		public string ExpirationDate { get; set; } = "";
        /// <summary>
        /// Use Existing Leaves to Update Leave History?
        /// </summary>
		public int UseLeavesFlag { get; set; } = 0;

        #endregion

        #endregion

        #region Constructor/Destructor

        public LeavePlan(string p_sConnString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, p_UserLogin, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            clientId = p_iClientId;
        }

        ~LeavePlan()
        {
            this.DisposeLeavePlan();
        }

        public void DisposeLeavePlan()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
            }
        }

        #endregion

        #region Public Methods


        /// <summary>
        /// Loads leave plan data based on plan id.
        /// </summary>
        /// <param name="p_iPlanId"></param>
        /// <returns></returns>
        public bool LoadData(int p_iPlanId)
        {
            bool bRetVal = false;
            DbConnection objConn = null;
            DbReader objReader = null;
            try
            {
                string sSQL = "SELECT * FROM " + m_sTableName;
                sSQL = sSQL + " WHERE LP_ROW_ID=" + p_iPlanId;

                objConn = DbFactory.GetDbConnection(ConnectString);
                objConn.Open();

                using (objReader = objConn.ExecuteReader(sSQL))
                {
                    while (objReader.Read())
                    {
                        LPRowId = objReader.GetInt32("LP_ROW_ID");
                        LeavePlanName = objReader.GetString("LEAVE_PLAN_NAME");
                        LeavePlanCode = objReader.GetString("LEAVE_PLAN_CODE");
                        LPTypeCode = objReader.GetInt32("LEAVE_PLAN_TYPE");
                        LeavePlanDesc = objReader.GetString("LEAVE_PLAN_DESC");
                        LPStatusCode = objReader.GetInt32("LP_STATUS_CODE");
                        DefaultFlag = objReader.GetInt16("DEFAULT_FLAG");
                        AllowedNumber = objReader.GetInt32("ALLOWED_NUMBER");
                        AllowedPeriodType = objReader.GetInt32("ALLOWED_PRD_TYPE");
                        PerNumber = objReader.GetInt32("PER_NUMBER");
                        PerPeriodType = objReader.GetInt32("PER_PRD_TYPE");
                        HoursPerWeek = objReader.GetDouble("HOURS_PER_WEEK");
                        EligBeneNumber = objReader.GetInt32("ELIG_BENE_NUMBER");
                        BenePeriodType = objReader.GetInt32("BENE_PRD_TYPE");
                        BeneFirstFlag = objReader.GetInt16("BENE_FIRST_FLAG");
                        EligHours = objReader.GetDouble("ELIG_HOURS");
                        EffectiveDate = objReader.GetString("EFFECTIVE_DATE");
                        ExpirationDate = objReader.GetString("EXPIRATION_DATE");
                        UseLeavesFlag = objReader.GetInt16("USE_LEAVES_FLAG");

                        bRetVal = true;
                    }
                }
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeavePlan.LoadData.Err", clientId), p_objEx);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
            return bRetVal;
        }

        /// <summary>
        /// Used to load leave plans for utilities.Called directly from 
        /// LeavePlanAdaptor.
        /// </summary>
        /// <param name="p_objLeavePlan"></param>
        /// <returns></returns>
        //public XmlDocument LoadLeavePlans(XmlDocument p_objLeavePlan)
        public XmlDocument LoadLeavePlans()
        {
            XmlDocument objXmlDocument;
            try
            {
                objXmlDocument = new XmlDocument();

                XmlElement objElement = objXmlDocument.CreateElement("LeavePlans");
                objXmlDocument.AppendChild(objElement);

                XmlNode objNode = objXmlDocument.ImportNode(GetData("leaveplan").SelectSingleNode("//leaveplan"), true);
                objXmlDocument.FirstChild.AppendChild(objNode);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeavePlan.LoadData.Err", clientId), p_objEx);
            }

            return objXmlDocument;
        }

        #endregion

        #region Private Methods       

        /// <summary>
        /// Called from LoadLeavePlans function.
        /// </summary>
        /// <param name="p_sDataType"></param>
        /// <returns></returns>
        private XmlDocument GetData(string p_sDataType)
        {
            XmlDocument objType = new XmlDocument();
            try
            {
                XmlElement objTmpElement = objType.CreateElement(p_sDataType);
                objType.AppendChild(objTmpElement);

                string sSQL = "SELECT LP_ROW_ID, LEAVE_PLAN_NAME, LEAVE_PLAN_CODE FROM LEAVE_PLAN";


                DbReader objReader;
                using (objReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objReader.Read())
                    {
                        objTmpElement = objType.CreateElement("option");
                        string sCode = objReader.GetString("LEAVE_PLAN_CODE");
                        string sName = objReader.GetString("LEAVE_PLAN_NAME");
                        objTmpElement.InnerText = sCode + " " + sName;
                        objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        objType.FirstChild.AppendChild(objTmpElement);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LeavePlan.LoadData.Err", clientId), p_objEx);
            }

            return objType;
        }
        #endregion        
    }
}
