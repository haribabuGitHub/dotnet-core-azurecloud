namespace Utilities.Infrastructure
{
    using System;
    using System.IO;
    using System.Security;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

	
	/// <summary>	
	///	This class is used to call the application layer component for BillingRule class  
	/// </summary>
	public class BillingRuleAdaptor:BusinessAdaptorBase
	{
		#region Constructor
		public BillingRuleAdaptor(){}
		#endregion

		#region Public Function
		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	<BillingRule><RowId></RowId></BillingRule>
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Get(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			BillingRule objBillingRule=null;	
			try
			{
                objBillingRule = new BillingRule(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut=objBillingRule.Get(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("BillingRuleAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objBillingRule=null;
			}
		}
		/// <summary>
		/// Deletes the Billing Rule information
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named BillingRule.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Save(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			BillingRule objBillingRule=null;
            XmlNode objXmlNode = null;
			try
			{
                objBillingRule = new BillingRule(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
				objBillingRule.Save(p_objXmlIn);
				p_objXmlIn.SelectSingleNode("//control[@name='RowId']").InnerText=objBillingRule.KeyFieldValue;
                objXmlNode = p_objXmlIn.SelectSingleNode("//SaveMessage");
                if (objXmlNode != null)
                    objXmlNode.InnerText = "Saved";
				p_objXmlOut=p_objXmlIn;
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("BillingRuleAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objBillingRule=null;
			}
		}
		/// <summary>
		/// Deletes the Billing Rule information
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named BRPayPlan.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Delete(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			BillingRule objBillingRule=null;	
			try
			{
                objBillingRule = new BillingRule(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
				objBillingRule.Delete(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("BillingRuleAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objBillingRule=null;
			}
		}
		#endregion
	}
}
