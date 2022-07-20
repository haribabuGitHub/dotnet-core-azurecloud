namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;
    using Utilities.Infrastructure.PolicySystem;

    public class PolicyCodeMappingAdaptor:BusinessAdaptorBase, IPolicyCodeMappingAdaptor
    {
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            PolicyCodeMapping objPolicyCodeMapping;
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin.objRiskmasterDatabase.ConnectionString, configKeys, connectionstring);
                p_objXmlOut = objPolicyCodeMapping.Get(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetCodeDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            PolicyCodeMapping objPolicyCodeMapping;
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin.objRiskmasterDatabase.ConnectionString, configKeys, connectionstring);
                p_objXmlOut = objPolicyCodeMapping.GetCodeDetails(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool SavePolicyCodeInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            XmlElement objElement;
            PolicyCodeMapping objPolicyCodeMapping;

            try
            {
                //check existence of RMCode which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//RMCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorRMCodeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.RMCodeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                //check existence of PolSysCode which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolSysCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorPolSysCodeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.PolSysCodeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                //check existence of CodeType which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//CodeType");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorCodeTypeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.CodeTypeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                //check existence of PolicySystemId which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySystemId");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorPolicySystemIdMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.PolicySystemIdMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                objPolicyCodeMapping = new PolicyCodeMapping(userLogin.objRiskmasterDatabase.ConnectionString, configKeys, connectionstring);
                bool result = objPolicyCodeMapping.SavePolicyCodeInfo(p_objXmlIn);

                //check for duplicate record
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySystemId");
                if (!result)
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorPolicySystemIdMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.DuplicateMapping", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool DeleteCodeMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            PolicyCodeMapping objPolicyCodeMapping; 			
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin.objRiskmasterDatabase.ConnectionString, configKeys, connectionstring);
                p_objXmlOut = objPolicyCodeMapping.DeleteCodeMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Delete.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetClaimTypes(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            PolicyCodeMapping objPolicyCodeMapping; 			
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin.objRiskmasterDatabase.ConnectionString, configKeys, connectionstring);
                p_objXmlOut = objPolicyCodeMapping.GetClaimTypes(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.GetClaimType.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool GetPolicySystemList(ref int defaultPolicyId, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring)
        {
            try
            {
                PolicySystemInterface objPolicyCodeMapping = new PolicySystemInterface(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionstring);
                p_objXmlOut = objPolicyCodeMapping.GetPolicySystemList(ref defaultPolicyId);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicySystemInterface.GetPolicySystemList.PolicySysFetchingError", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}

