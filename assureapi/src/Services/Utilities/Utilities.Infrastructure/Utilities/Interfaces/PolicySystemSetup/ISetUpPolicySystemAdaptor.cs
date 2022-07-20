using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Application.Models;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.PolicySystemSetup
{
    /// <summary>
    /// ISetUpPolicySystemAdaptor
    /// </summary>
    public interface ISetUpPolicySystemAdaptor
    {
        /// <summary>
        /// GetPolicySystemList
        /// </summary>
        /// <param name="connectionString">connectionString.</param>     
        /// <param name="policySystemId">policySystemId.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="ConnectionStringKeys">ConnectionStringKeys.</param>
        ///  /// <param name="pageSize">pageSize.</param>
        /// <param name="pageNumber">pageNumber.</param>
        /// <returns>PolicySystemList.</returns>
        public PolicySystemList GetPolicySystemList(int policySystemId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int pageSize, int pageNumber);

        /// <summary>
        /// RefreshPolicySystems
        /// </summary>
        /// <param name="connectionString">connectionString.</param>       
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="ConnectionStringKeys">ConnectionStringKeys.</param>
        /// <returns>bool.</returns>
        public bool RefreshPolicySystems(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        /// Delete Policy System Setup
        /// </summary>
        /// <param name="connectionString">connectionString.</param>   
        /// <param name="policySysId">policySysId.</param>    
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="ConnectionStringKeys">ConnectionStringKeys.</param>
        /// <returns>bool.</returns>
        public bool Delete(int policySysId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        /// Save Policy System Setup
        /// </summary>
        /// <param name="connectionString">connectionString.</param>   
        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc.</param>    
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="ConnectionStringKeys">ConnectionStringKeys.</param>
        /// <returns>bool.</returns>
        public bool Save( ref int policySystemId,  XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        public bool ScheduleTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        public bool DeleteTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        public bool UpdatePassword(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        bool ValidatePolicyDSN(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        public bool GetDsnDetailById(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        public bool GetVersionInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
    }
}
