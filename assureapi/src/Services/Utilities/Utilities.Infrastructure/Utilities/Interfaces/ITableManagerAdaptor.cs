using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Claims.BusinessAdaptor.RMUtilities.Intefaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Administrative Tracking.
	/// </summary>
	public interface ITableManagerAdaptor
	{
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableManager.CreateTable() method.
		///		Creates table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool CreateTable(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableManager.DeleteTable() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool DeleteTable(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.Get() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetFieldList(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
        /// <summary>
		///	This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Get() method.
		///	deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Save() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
		///		This method is a wrapper SaveFields in Powerview.
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SaveFieldPowerview(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, string authToken);
        
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.GetAddIndex() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetAddIndex(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.CreateIndex() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool CreateIndex(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Get() method.
		///		deletes table in the Database
		/// </summary>
		/// <param name="objXmlIn">XML containing the input parameters needed
		///		The structure of input XML document would be:
		/// </param>
		/// <param name="objXmlOut">Null</param>
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool SwapField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		/// Added by Shivendu for Supplemental Grid.
		/// Gets Max Min Rows,Grid Columns in edit mode
		/// </summary>
		/// <param name="objXmlIn">Input XML</param>
		/// <param name="objXmlOut">Output XML</param>
		/// <param name="objErrOut">true/false for success/failure</param>
		/// <returns></returns>
		public bool GetGridInformation(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		/// Update all fields as Fas reportable.
		/// </summary>
		/// <param name="objXmlIn">Input XML</param>
		/// <param name="objXmlOut">Output XML</param>
		/// <param name="objErrOut">true/false for success/failure</param>
		/// <returns></returns>
		public bool UpdateAllFASFields(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
        
	}
}