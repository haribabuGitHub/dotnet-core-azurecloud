namespace Claims.BusinessAdaptor
{
	using Claims.Common;
	using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System;
	using System.Xml;
	using Utilities.Infrastructure;
	using Utilities.Infrastructure.Common;
	using Utilities.Infrastructure.Security;

	public class SecurityAdaptor : BusinessAdaptorBase , ISecurityAdaptor
    {
		public bool GetDriverList(XmlDocument p_objDocIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			Security objSecurity;
			try
			{				
				objSecurity = new Security(objUserLogin.ClientId, ConnectionStringKeys);
				SetIds(ref p_objDocIn, ref objSecurity);
				p_objXmlOut = p_objDocIn;
				objSecurity.GetXmlData(p_objDocIn.SelectSingleNode("//" + "form").Attributes["name"].InnerText, ref p_objXmlOut);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("OSHALibAdapter.RunReport.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;

			}			
		}
		
		/// <summary>
		/// This is a common function for setting ID and DSN ID.
		/// </summary>
		/// <param name="p_objXmlDoc">Document containing ID and DSN ID.</param>
		/// <param name="p_objSecurity">Security object.</param>
		private void SetIds(ref XmlDocument p_objXmlDoc, ref Security p_objSecurity)
		{
			try
			{
				if (p_objXmlDoc.SelectSingleNode("//control[@name='userid']") != null)
					p_objSecurity.ID = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//control[@name='userid']").InnerText);

				if (p_objXmlDoc.SelectSingleNode("//control[@name='dsnid']") != null)
					p_objSecurity.DSNID = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//control[@name='dsnid']").InnerText);
			}
			catch (Exception p_objException)
			{
				throw new RMAppException("SecurityAdaptor.SetIds.Error", p_objException);				

			}			
		}
	}
}
