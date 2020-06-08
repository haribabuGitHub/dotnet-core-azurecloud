using System;
using System.Text;
using System.Xml;
using System.IO;
using System.Security;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.Common; 

namespace Claims.BusinessAdaptor.RMUtilities
{
	
	/// <summary>	
	///	This class is used to call the application layer component for LOCParms class  
	/// </summary>
	public class LOBParmsAdaptor:BusinessAdaptorBase
	{
		#region Constructor
		public LOBParmsAdaptor(){}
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
		public bool Get(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LOCParms objParms=null;	
			try
			{
				objParms=new LOCParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objParms.LanguageCode = base.userLogin.objUser.NlsCode;
				p_objXmlOut=objParms.Get(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("LOBParmsAdaptor.Get.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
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
		public bool Save(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LOCParms objParms=null;	
			try
			{
                objParms = new LOCParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
                bool bValidate = false;

                bValidate = Validate(p_objXmlIn, ref p_objErrOut);
                
                if (bValidate)                
                {
                    objParms.Save(p_objXmlIn,userLogin.objRiskmasterDatabase.DataSourceName);
                }
                return bValidate;
            }
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("LOBParmsAdaptor.Save.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
			}
		}
        /// <summary>
        /// Added by Nitin goel, MITS 30910,01/28/2013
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
                if (objNode != null)
                {
                    if (string.Compare(objNode.InnerText.ToString(), "true", true) == 0)
                    {
                        objNode = p_objXmlIn.SelectSingleNode("//LineOfBusiness");
                        if (objNode != null)
                        {
                            sLobCode = objNode.InnerText;
                        }

                        objNode = p_objXmlIn.SelectSingleNode("//DedRecoveryIdentifierChar");
                        if (objNode != null)
                        {
                            if (objNode.InnerText.Trim().Length == 0)
                            {
                                bValidateFail = true;
                                switch (sLobCode)
                                {
                                    case "241":
                                    case "243":
                                    case "847":
                                        p_objErrOut.Add(new RMAppException(Globalization.GetString("LOBParmsAdaptor.DedRecoveryIdentifierChar.Error", base.ClientId)), BusinessAdaptorErrorType.Error);
                                        break;
                                }
                            }
                        }

                        objNode = p_objXmlIn.SelectSingleNode("//ManualDedRecoveryIdentifierChar");
                        if (objNode != null)
                        {
                            if (objNode.InnerText.Trim().Length == 0)
                            {
                                bValidateFail = true;
                                switch (sLobCode)
                                {
                                    case "241":
                                    case "243":
                                    case "847":
                                        p_objErrOut.Add(new RMAppException(Globalization.GetString("LOBParmsAdaptor.ManualDedRecoveryIdentifierChar.Error", base.ClientId)), BusinessAdaptorErrorType.Error);
                                        break;
                                }
                            }
                        }


                    }

                }
                return !bValidateFail;
            }
            catch (RMAppException p_objException)
            {
                throw p_objException;
            }
            finally
            {
                objNode = null;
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
		public bool UpdateSysClaimTypeReserve(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LOCParms objParms=null;	
			try
			{
                objParms = new LOCParms(connectionString,userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
				objParms.UpdateSysClaimTypeReserve(p_objXmlIn);
				return true;
			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("LOBParmsAdaptor.UpdateSysClaimTypeReserve.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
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
		public bool SaveDupNoOfDays(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LOCParms objParms=null;	
			try
			{
                objParms = new LOCParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut=objParms.SaveDupNoOfDays(p_objXmlIn);
				return true;
			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("LOBParmsAdaptor.SaveDupNoOfDays.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
			}
		}
        //RMA-12047
        /// <summary>
        /// SaveDupPolNoOfDays
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool SaveDupPolNoOfDays(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LOCParms objParms = null;
            try
            {
                objParms = new LOCParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
                bool bReturnStatus = objParms.SaveDupPolNoOfDays(p_objXmlIn);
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
            finally
            {
                objParms = null;
            }
        }
        //RMA-12047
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
		public bool GetReserveType(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LOCParms objParms=null;	
			try
			{
				objParms=new LOCParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut=objParms.GetReserveType(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("LOBParmsAdaptor.GetReserveType.Error", base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
			}
		}
        public bool SaveDedReserveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {            
            LOCParms objDedReserveMapping = null;

            try
            {                
                objDedReserveMapping = new LOCParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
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
            finally
            {
                objDedReserveMapping = null;
            }
        }

        public bool DeleteDedReserveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
         
            LOCParms objDedReserveMapping = null;		
            try
            {
                objDedReserveMapping = new LOCParms(connectionString, userLogin.LoginName, base.ClientId, configKeys, connectionStringKeys);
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
            finally
            {
                objDedReserveMapping = null;
            }
        }

        public bool GetDedResMappingDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LOCParms objParms = null;
            string sLobCode = "";
            try
            {
                sLobCode = p_objXmlIn.SelectSingleNode("//LineOfBusiness").InnerText;
                objParms = new LOCParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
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
            finally
            {
                objParms = null;
            }
        }

        public bool GetDedReserveType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LOCParms objParms = null;
            try
            {
                objParms = new LOCParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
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
            finally
            {
                objParms = null;
            }
        }
        
		#endregion
	}
}
