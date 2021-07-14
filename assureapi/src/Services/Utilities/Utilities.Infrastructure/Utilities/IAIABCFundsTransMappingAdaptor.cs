namespace Utilities.Infrastructure
{
    using System;
    using System.IO;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

	
	/// <summary>	
	///	This class is used to call the application layer component for IAIABCFundsTransMapping class
	/// </summary>
	public class IAIABCFundsTransMappingAdaptor:BusinessAdaptorBase
	{
		#region Constructor
		public IAIABCFundsTransMappingAdaptor(){}
		#endregion

		#region Public Function
		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named IAIABCFundsTransMapping.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Get(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			IaiabcFundsTransMapping objTransMapping =null;	
			try
			{
				objTransMapping=new IaiabcFundsTransMapping(userLogin.LoginName,connectionString,base.ClientId, configKeys, connectionStringKeys);		
				p_objXmlOut=objTransMapping.Get(p_objXmlIn,base.userLogin);
				return true;
			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("IAIABCFundsTransMappingAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objTransMapping=null;
			}
		}
		/// <summary>
		/// This function Saves acord and claim type setup data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	See Xml file named IAIABCFundsTransMapping.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteBenefitsMapping(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			IaiabcFundsTransMapping objTransMapping =null;				
			try
			{

                objTransMapping = new IaiabcFundsTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);			
				objTransMapping.DeleteBenefitsMapping(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("IAIABCFundsTransMappingAdaptor.DeleteBenefitsMapping.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objTransMapping=null;
			}
		}
		/// <summary>
		/// This function Saves acord and claim type setup data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	See Xml file named IAIABCFundsTransMapping.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeletePaidToDateMapping(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			IaiabcFundsTransMapping objTransMapping =null;				
			try
			{
			
				objTransMapping=new IaiabcFundsTransMapping(userLogin.LoginName,connectionString,base.ClientId, configKeys, connectionStringKeys);			
				objTransMapping.DeletePaidToDateMapping(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("IAIABCFundsTransMappingAdaptor.DeletePaidToDateMapping.Error",base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objTransMapping=null;
			}
		}
		/// <summary>
		/// This function saves paid to date mapping data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	See Xml file named IAIABCFundsTransMapping.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool SavePaidToDate(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			IaiabcFundsTransMapping objTransMapping =null;				
			try
			{

                objTransMapping = new IaiabcFundsTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);			
				objTransMapping.SavePaidToDate(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("IAIABCFundsTransMappingAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objTransMapping=null;
			}
		}
		/// <summary>
		/// This function benefits mapping data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	See Xml file named IAIABCFundsTransMapping.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool SaveBenefits(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			IaiabcFundsTransMapping objTransMapping =null;				
			try
			{

                objTransMapping = new IaiabcFundsTransMapping(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);			
				objTransMapping.SaveBenefits(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("IAIABCFundsTransMappingAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objTransMapping=null;
			}
		}
		#endregion
	}
}
