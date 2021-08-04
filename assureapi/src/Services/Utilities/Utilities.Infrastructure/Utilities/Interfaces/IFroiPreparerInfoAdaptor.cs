
namespace Utilities.Infrastructure.Interfaces
{
	using System.Xml;
	using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Infrastructure.Common;

    public interface IFroiPreparerInfoAdaptor
    {
		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.Interfaces.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		///	The structure of the output XML document would be as in SupplementalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>	
		/// <param name="userLogin">the userlogin.</param>
		/// <returns>True/False for success or failure of the function</returns>
		public XmlDocument Get(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin);

		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.Interfaces.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		///	The structure of the output XML document would be as in SupplementalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Save(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);
	}
}
