namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;


    /// <summary>	
    ///	This class is used to call the application layer component for LOCParms class  
    /// </summary>
    public class LOBParmsAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        public LOBParmsAdaptor() { }
        #endregion

        #region Public Function
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named LOCParms.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
			LocParms objParms=null;	
            try
            {
				objParms=new LocParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objParms.LanguageCode = base.userLogin.objUser.NlsCode;
                p_objXmlOut = objParms.Get(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// Saves the LOB information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named LOCParms.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
			LocParms objParms;	
            try
            {
                objParms = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                bool bValidate = false;

                bValidate = Validate(p_objXmlIn, ref p_objErrOut);

                if (bValidate)
                {
                    p_objXmlOut = objParms.Save(p_objXmlIn, userLogin.objRiskmasterDatabase.DataSourceName);
                }
                return bValidate;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// ValidateSwitch
        /// </summary>
        /// <param name="objNode"></param>
        /// <param name="sLobCode"></param>
        /// <param name="flag"></param>
        /// <param name="p_objErrOut"></param>
        /// <param name="bValidateFail"></param>
        private void ValidateSwitch(XmlNode objNode, string sLobCode, int flag, ref BusinessAdaptorErrors p_objErrOut, ref bool bValidateFail)
        {
            if (objNode != null && objNode.InnerText.Trim().Length == 0)
            {
                bValidateFail = true;
                switch (sLobCode)
                {
                    case "241":
                    case "243":
                    case "847":
                        if (flag == 1)
                        {
                            p_objErrOut.Add(new RMAppException(Globalization.GetString("LOBParmsAdaptor.DedRecoveryIdentifierChar.Error", base.ClientId)), BusinessAdaptorErrorType.Error);

                        }
                        if (flag == 2)
                        {
                            p_objErrOut.Add(new RMAppException(Globalization.GetString("LOBParmsAdaptor.ManualDedRecoveryIdentifierChar.Error", base.ClientId)), BusinessAdaptorErrorType.Error);

                        }
                        break;

                }
            }
        }

        /// <summary>
        /// Pre Validation for Save
        /// </summary>
        /// <param name="p_objXmlIn"></param>        
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        private bool Validate(XmlDocument p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut)
        {
            string sLobCode = string.Empty;
            XmlNode objNode = null;
            bool bValidateFail = false;
            try
            {

                objNode = p_objXmlIn.SelectSingleNode(".//AllowToApplyDedPayments");

                if (objNode != null && string.Compare(objNode.InnerText.ToString(), "true", true) == 0)
                {
                    objNode = p_objXmlIn.SelectSingleNode("//SelectedLineOfBusiness");
                    if (objNode != null)
                    {
                        sLobCode = objNode.InnerText;
                    }

                    objNode = p_objXmlIn.SelectSingleNode("//DedRecoveryIdentifierChar");
                    ValidateSwitch(objNode, sLobCode, 1, ref p_objErrOut, ref bValidateFail);


                    objNode = p_objXmlIn.SelectSingleNode("//ManualDedRecoveryIdentifierChar");
                    ValidateSwitch(objNode, sLobCode, 2, ref p_objErrOut, ref bValidateFail);
                }


                return !bValidateFail;
            }
            catch (RMAppException)
            {
                throw;
            }
        }
        /// <summary>
        /// Saves the Claim Type Reserve information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named LOCParms.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool UpdateSysClaimTypeReserve(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
			LocParms objParms=null;	
            try
            {
                objParms = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                objParms.UpdateSysClaimTypeReserve(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.UpdateSysClaimTypeReserve.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        /// <summary>
        /// Saves the LOB information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named LOCParms.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool SaveDupNoOfDays(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
			LocParms objParms=null;	
            try
            {
                objParms = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                p_objXmlOut = objParms.SaveDupNoOfDays(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.SaveDupNoOfDays.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// SaveDupPolNoOfDays
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool SaveDupPolNoOfDays(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LocParms objParms = null;
            bool bReturnStatus;
            try
            {
                objParms = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                 bReturnStatus = objParms.SaveDupPolNoOfDays(p_objXmlIn);
                return bReturnStatus;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.SaveDupNoOfDays.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Retrieves the LOB information
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	See Xml file named LOCParms.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool GetReserveType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
			LocParms objParms=null;	
            try
            {
				objParms=new LocParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut=objParms.GetClaimReserveType(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.GetReserveType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        public bool SaveDedReserveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LocParms objDedReserveMapping = null;

            try
            {
                objDedReserveMapping = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                objDedReserveMapping.SaveDedReserveMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool DeleteDedReserveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {

            LocParms objDedReserveMapping = null;		
            try
            {
                objDedReserveMapping = new LocParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys, userLogin);
                p_objXmlOut = objDedReserveMapping.DeleteDedReserveMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetDedResMappingDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LocParms objParms = null;
            string sLobCode = "";
            try
            {
                sLobCode = p_objXmlIn.SelectSingleNode("//LineOfBusiness").InnerText;
                objParms = new LocParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objParms.GetDedResMappingDetails(sLobCode);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.GetReserveType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetDedReserveType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LocParms objParms = null;
            try
            {
                objParms = new LocParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objParms.GetDedReserveType(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LOBParmsAdaptor.GetReserveType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
        #endregion
    }
}
