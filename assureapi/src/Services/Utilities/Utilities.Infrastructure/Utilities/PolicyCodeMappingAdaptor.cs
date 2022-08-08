namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Infrastructure.PolicySystem;

    public class PolicyCodeMappingAdaptor:BusinessAdaptorBase, IPolicyCodeMappingAdaptor
    {
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            PolicyCodeMapping objPolicyCodeMapping;
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin);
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

        public bool GetCodeDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            PolicyCodeMapping objPolicyCodeMapping;
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin);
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

        public bool SavePolicyCodeInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            XmlElement objElement;
            PolicyCodeMapping objPolicyCodeMapping;

            try
            {
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//RMCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorRMCodeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.RMCodeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolSysCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorPolSysCodeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.PolSysCodeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//CodeType");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorCodeTypeMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.CodeTypeMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySystemId");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("PolicyCodeMappingAdaptorPolicySystemIdMissing", Globalization.GetString("PolicyCodeMappingAdaptor.SavePolicyCodeInfo.PolicySystemIdMissing", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                objPolicyCodeMapping = new PolicyCodeMapping(userLogin);
                bool result = objPolicyCodeMapping.SavePolicyCodeInfo(p_objXmlIn);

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

        public bool DeleteCodeMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            PolicyCodeMapping objPolicyCodeMapping; 			
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin);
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

        public bool GetClaimTypes(ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            PolicyCodeMapping objPolicyCodeMapping; 			
            try
            {
                objPolicyCodeMapping = new PolicyCodeMapping(userLogin);
                p_objXmlOut = objPolicyCodeMapping.GetClaimTypes();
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

        public bool GetPolicySystemList(ref int defaultPolicyId, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                PolicySystemInterface objPolicyCodeMapping = new PolicySystemInterface(userLogin);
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

