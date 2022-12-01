namespace Claims.Security
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Microsoft.Extensions.Configuration;
    using System;  

    public class SmsPermissions
    {
        private const int SMS_USER_ENABLED = 1;
        private const int UPS_ACCESS_ENABLED = -1;       
        public int CtrEnhPolEnabled4LOBs { get; set; }
        public bool IsGLPolEnhEnabled { get; set; }
        public bool IsHCPolEnhEnabled { get; set; }
        public bool IsALPolEnhEnabled { get; set; }
        public bool IsWCPolEnhEnabled { get; set; }
        public bool IsPCPolEnhEnabled { get; set; }

        public bool IsSMSAndUPSPermittedUser(int p_iUserID, out bool blnIsSMSPermitted, int m_iClientId, string securityString)
        {
            bool blnIsUPSPermitted = false;
            blnIsSMSPermitted = false;           
            DbReader objReader;
            using (objReader = DbFactory.GetDbReader(securityString, String.Format("SELECT ut.IS_USRPVG_ACCESS,ut.IS_SMS_USER FROM USER_TABLE ut where ut.USER_ID = {0}", p_iUserID.ToString())))
            {
                if (objReader != null && objReader.Read())
                {
                    if (objReader.GetInt16(0).Equals(UPS_ACCESS_ENABLED))
                    {
                        blnIsUPSPermitted = true;
                    }
                  
                    if (objReader.GetInt16(1).Equals(SMS_USER_ENABLED))
                    {
                        blnIsSMSPermitted = true;
                    }
                }
            }
            if (objReader != null)
            {
                objReader.Close();                
            }
            return blnIsUPSPermitted;

        }

        public bool IsHistTrackEnabled(IConfiguration configuration)
        {
            return Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configuration, "IsHistTrackInstalled"));
        }

        public bool IsPwdPolEnabled(IConfiguration configuration)
        { 
            return Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configuration, "PasswordPolicy"));
        }
        public bool IsSMDesignerEnabled(IConfiguration configuration)
        {
            return Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configuration, "SMDesigner"));
        }
      
        public bool IsSMReportEnabled(IConfiguration configuration)//RMA-57212
        {
            return Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configuration, "SMReport"));

        }

        //----------------------MITS 8974-Start-------------------------
        /// Name		: IsEnhPolEnabled
        /// Author		: Divya
        /// Date Created	: 03/21/2007		
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended   *   Amendment   *    Author
        /// 11/23/2009     *   MITS#18227  *    Mridul
        ///                *               *
        /// ************************************************************
        /// <summary>
        /// Function will check whether the Billing System is enabled or not.
        /// </summary>
        /// <returns></returns>
        public bool IsEnhPolEnabled(string p_sConnectionString, int p_iClientId)
        {
            bool bRetVal = false;
            DbConnection objConn = null;
            DbReader objReader = null;
            string sQuery = string.Empty;
            bool blnSuccess = false;
            try
            {                
                sQuery = "SELECT COUNT(USE_ENH_POL_FLAG) FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE <> 844 AND USE_ENH_POL_FLAG = -1";
                using (objConn = DbFactory.GetDbConnection(p_sConnectionString))
                {
                    objConn.Open();
                    CtrEnhPolEnabled4LOBs = Conversion.CastToType<int>(objConn.ExecuteScalar(sQuery).ToString(), out blnSuccess);
                    if (CtrEnhPolEnabled4LOBs > 0)
                        bRetVal = true;
                   
                    using (objReader = objConn.ExecuteReader("SELECT LINE_OF_BUS_CODE, USE_ENH_POL_FLAG FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE <> 844"))
                    {
                        while (objReader.Read())
                        {
                            switch (objReader[0].ToString())
                            {
                                case "241":
                                    IsGLPolEnhEnabled = this.CheckWhetherValueNotValid(objReader[1].ToString(), "-1");
                                    break;
                                case "242":
                                    IsALPolEnhEnabled = this.CheckWhetherValueNotValid(objReader[1].ToString(), "-1");
                                    break;
                                case "243":
                                    IsWCPolEnhEnabled = this.CheckWhetherValueNotValid(objReader[1].ToString(), "-1");
                                    break;
                                case "845":
                                    IsPCPolEnhEnabled = this.CheckWhetherValueNotValid(objReader[1].ToString(), "-1");
                                    break;                              
                                case "847":
                                    IsHCPolEnhEnabled = this.CheckWhetherValueNotValid(objReader[1].ToString(), "-1");
                                    break;                                
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {              
                throw new DataModelException(Globalization.GetString("RMWinSecurity.IsEnhPolEnabled.IsEnhPolicySysEnabledError", p_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();                   
                }                
            }
            return bRetVal;
        }

        /// Name		: IsBillingSysEnabled
		/// Author		: Shruti Choudhary
		/// Date Created	: 03/20/2007		
		/// ************************************************************
		/// Amendment History
		/// ************************************************************
		/// Date Amended   *   Amendment   *    Author
		///                *               *
		///                *               *
		/// ************************************************************
		/// <summary>
		/// Function will check whether the Billing System is enabled or not.
		/// </summary>
		/// <returns></returns>
		public bool IsBillingSysEnabled(string p_sConnectionString, int p_iClientId)
        {
            bool bRetVal = false;
            DbConnection objConn = null;
            DbReader objReader = null;
            string sQuery;
            try
            {
                sQuery = "SELECT USE_BILLING_FLAG FROM SYS_PARMS";

                objConn = DbFactory.GetDbConnection(p_sConnectionString);
                objConn.Open();
                objReader = objConn.ExecuteReader(sQuery);
                if (objReader.Read())
                {
                    bRetVal = Conversion.ConvertObjToBool(objReader.GetValue(0), p_iClientId);
                }

            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("RMWinSecurity.IsBillingSysEnabled.IsBillingSysEnabledError", p_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
                if (objConn != null)
                {                    
                    objConn.Dispose();                    
                }
            }
            return bRetVal;
        }

        public bool IsDomainAuthenticationEnabled()
        {
            return false;
        }

        /// Name		: IsScriptEditorEnabled
        /// Author		: Nitesh Deedwania
        /// Date Created	: 06 Oct 2006		
        /// ************************************************************
        /// Amendment History
        /// ************************************************************
        /// Date Amended   *   Amendment   *    Author
        ///                *               *
        ///                *               *
        /// ************************************************************
        /// <summary>
        /// Function will check whether the Script Editor is enabled or not.
        /// </summary>
        /// <returns></returns>
        public bool IsScriptEditorEnabled(string p_sConnectionString, int p_iClientId)
        {
            bool bRetVal = false;
            DbConnection objConn = null;
            DbReader objReader = null;
            string sQuery;
            try
            {
                sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SCRPT_EDI_FLAG'";

                objConn = DbFactory.GetDbConnection(p_sConnectionString);
                objConn.Open();
                objReader = objConn.ExecuteReader(sQuery);
                if (objReader.Read())
                {
                    string sValue = objReader.GetString(0);
                    bRetVal = Conversion.ConvertStrToBool(sValue);

                }

            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("RMWinSecurity.IsScriptEditorEnabled.IsScriptEditorEnabledError", p_iClientId), p_objException);
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
                if (objConn != null)
                {                   
                    objConn.Dispose();                  
                }
            }
            return bRetVal;
        }

        private bool CheckWhetherValueNotValid(string value, string compareValue)
        {
            if (value != null && value.Equals(compareValue))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
