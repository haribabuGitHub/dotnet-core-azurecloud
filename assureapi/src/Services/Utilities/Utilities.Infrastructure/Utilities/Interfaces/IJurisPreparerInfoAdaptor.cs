// <copyright file="IJurisPreparerInfoAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Infrastructure.Interfaces
{
	using System.Xml;
	using Claims.Models;
	using Claims.Security;
	using Microsoft.Extensions.Configuration;
	using Utilities.Infrastructure.Common;

	public interface IJurisPreparerInfoAdaptor
    {
		/// <summary>
		///	This method is a wrapper to Application.RMUtilities.SupplementalData.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SupplementalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public XmlDocument Get(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys);

		/// <summary>
		///	This method will be used to save Juris Preparer Info..		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		///	The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SupplementalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Save(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin);
	}
}
