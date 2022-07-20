namespace Utilities.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Settings;
    using Conversion = Claims.Common.Conversion;

    public class LossCodeMappingAdaptor : BusinessAdaptorBase
    {
        public bool GetCodeType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.GetCodeType(p_objXmlIn, base.userLogin);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.GetCodeType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }
        public bool GetMultiCurrencySetting(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SysSettings objSettings = null;
            LocalCache objCache = null;
            try
            {
                objSettings = new SysSettings(base.connectionString, base.ClientId, configKeys, connectionStringKeys);
                objCache = new LocalCache(base.connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlIn.SelectSingleNode("//UseMultiCurrency").InnerText = Conversion.ConvertStrToBool(objSettings.UseMultiCurrency.ToString()).ToString();
                p_objXmlIn.SelectSingleNode("//Basecurrency").InnerText = objCache.GetCodeDesc(objSettings.BaseCurrencyType, m_userLogin.objUser.NlsCode);

                p_objXmlOut = p_objXmlIn;
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.GetCodeType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }

        }

        public bool GetLossType(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.GetLossType(p_objXmlIn, base.userLogin);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.GetCodeType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool AddNewMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            XmlElement objElement = null;
            LossCodeMapping objLossCodeMapping = null;

            try
            {
                //check existence of Policy_LOB which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PolLob");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("LossCodeMappingAdaptorPolLobCodeMissing", Globalization.GetString("LossCodeMappingAdaptor.AddNewMapping.PolLobCodeMissing", base.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                //check existence of Coverage_Type_Code which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//CvgTypeCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("LossCodeMappingAdaptorCvgTypeCodeMissing", Globalization.GetString("LossCodeMappingAdaptor.AddNewMapping.CvgTypeCodeMissing", base.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }

                //check existence of Loss_Code which is required
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//LossCode");
                if (objElement != null && (objElement.InnerText == string.Empty || objElement.InnerText == "0"))
                {
                    p_objErrOut.Add("LossCodeMappingAdaptorLossCodeMissing", Globalization.GetString("LossCodeMappingAdaptor.AddNewMapping.LossCodeMissing", base.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }


                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                objLossCodeMapping.AddNewMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.Add.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool GetAllMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.GetAllMapping(p_objXmlIn, base.userLogin);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("PolicyCodeMappingAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool DeleteCodeMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                objLossCodeMapping.DeleteCodeMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }




        public bool AddReserveNewMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            XmlElement objElement = null;
            LossCodeMapping objLossCodeMapping = null;
            string sError = string.Empty;

            try
            {
                // remove '$' from reserve amount
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//ReserveAmount");
                if (objElement != null && !string.IsNullOrEmpty(objElement.InnerText))
                {
                    //objElement.InnerText = objElement.InnerText.Substring(1);
                    objElement.InnerText = objElement.InnerText.Replace(",", "");
                }

                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                objLossCodeMapping.AddReserveNewMapping(p_objXmlIn, out sError);
                if (sError != string.Empty)
                {
                    p_objErrOut.Add("LossCodeMappingAdaptorReserveAlreadyExist", Globalization.GetString("LossCodeMappingAdaptorReserveAlreadyExist", base.ClientId), BusinessAdaptorErrorType.Error);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.Add.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool GetReserveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.GetReserveMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LossCodeMappingAdaptor.GetReserve.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool ExportMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)

        {
            LossCodeMapping objLossCodeMapping = null;
            int iPolicySystemId = 0;
            string sFileContent = string.Empty;

            try
            {
                XmlElement objElm = null;
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySystemId");
                if (objElm != null)
                    iPolicySystemId = Conversion.ConvertObjToInt(objElm.InnerText, this.ClientId);
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.ExportMapping(iPolicySystemId, base.userID.ToString());
                return true;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }
        public bool ImportMappingFromFile(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMappingFileContent objRequest = new LossCodeMappingFileContent();
            LossCodeMapping objLossCodeMapping = null;
            string sFileContent = string.Empty;
            try
            {
                XmlElement objElm = null;
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//FileContent");
                if (objElm != null)
                    objRequest.FileContent = objElm.InnerText;

                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//PolicySystemIds");
                if (objElm != null)
                    objRequest.PolicySystemIds = objElm.InnerText;

                objLossCodeMapping = new LossCodeMapping(connectionString, m_loginName, m_userLogin.objRiskmasterDatabase.DataSourceName, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.ImportMapping(objRequest.FileContent, objRequest.PolicySystemIds);

                return true;
            }
            catch (Exception e)
            {
                p_objErrOut.Add(e, BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }

        }
        public bool ReplicateMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LossCodeMapping objLossCodeMapping = null;
            ReplicateLossCodeMapping objRequest = new ReplicateLossCodeMapping();
            string sFileName = string.Empty;
            string sFileContent = string.Empty;

            try
            {
                objLossCodeMapping = new LossCodeMapping(connectionString, m_loginName, m_userLogin.objRiskmasterDatabase.DataSourceName, configKeys, connectionStringKeys, this.userLogin.ClientId);
                XmlElement objElm = null;
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//SourcePolicySystemId");
                if (objElm != null)
                    objRequest.ReplicateFromPolicySystemId = objElm.InnerText;

                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//DestinationPolicySystemIds");
                if (objElm != null)
                    objRequest.ReplicateToPolicySystemIds = objElm.InnerText;
                p_objXmlOut = objLossCodeMapping.ReplicateMapping(Conversion.ConvertStrToInteger(objRequest.ReplicateFromPolicySystemId), objRequest.ReplicateToPolicySystemIds);

                return true;
            }
            catch (Exception e)
            {
                p_objErrOut.Add(e, BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

        public bool PolicySystems(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)

        {
            LossCodeMapping objLossCodeMapping = null;
            LocalCache objCache = null;
            bool includeInternalPolicy = false;
            string sFileContent = string.Empty;

            try
            {                
                objCache = new LocalCache(base.connectionString, base.ClientId, configKeys, connectionStringKeys);
                XmlElement objElm = null;
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//IncludeInternalPolicySystems");
                if (objElm != null)
                    includeInternalPolicy = Conversion.ConvertStrToBool(objElm.InnerText);
                objLossCodeMapping = new LossCodeMapping(connectionString, configKeys, connectionStringKeys, this.userLogin.ClientId);
                p_objXmlOut = objLossCodeMapping.GetPolicySystems(this.userLogin, objCache, includeInternalPolicy);
                return true;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLossCodeMapping = null;
            }
        }

    }
}
