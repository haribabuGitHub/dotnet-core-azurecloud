// <copyright file="ICheckStubTextAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces
{
	using Claims.Security;
	using Microsoft.Extensions.Configuration;
	using System.Xml;
	using Utilities.Infrastructure.Common;

	/// <summary>
	/// The interface for AutoAssignAdjusterCustomization.
	/// </summary>
	public interface IAutoAssignAdjusterCustomization
	{
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.AutoAssignAdjusterCustomization.GetCustomization() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in Riskmaster.Application.RMUtilitiesAutoAssignAdjusterCustomizationxml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetCustomization(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, string connectionStringKeys);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.AutoAssignAdjusterCustomization.SaveCustomization() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in Riskmaster.Application.RMUtilitiesAutoAssignAdjusterCustomizationxml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveCustomization(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, string connectionStringKeys);
	}
}