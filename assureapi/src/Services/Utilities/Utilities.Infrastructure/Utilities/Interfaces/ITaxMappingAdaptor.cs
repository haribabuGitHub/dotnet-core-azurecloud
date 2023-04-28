using Claims.Security;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Tax Mapping.
	/// </summary>
	public interface ITaxMappingAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.SaveFederalTaxInfo() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveFederalTaxInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.SaveStateTaxInfo() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveStateTaxInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.SaveOffsets() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveOffsets(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.DeleteStateTaxInfo() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.TaxMapping.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool DeleteStateTaxInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);


	}
}