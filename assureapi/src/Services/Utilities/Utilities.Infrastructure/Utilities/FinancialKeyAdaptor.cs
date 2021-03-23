namespace Utilities.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Settings;

    class FinancialKeyAdaptor : BusinessAdaptorBase
    {
        public bool SaveFinancialKey(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

                objFinancialKeySetUp.SaveFinancialKey(p_objXmlIn);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("FinancialKeyAdaptor.SaveFinancialKey.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }
        public bool SaveSetting(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

                objFinancialKeySetUp.SaveSetting(p_objXmlIn.SelectSingleNode("//SaveSetting").InnerText);
              p_objXmlOut=  p_objXmlIn;
             
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("FinancialKeyAdaptor.SaveFinancialKey.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }

        public bool LoadFinancialKey(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

                objFinancialKeySetUp.LanguageCode = m_userLogin.objUser.NlsCode;
                objFinancialKeySetUp.GetFinancialKey(p_objXmlIn);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("FinancialKeyAdaptor.LoadFinancialKey.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }
        public bool GetData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
            SysSettings objsettings = null;
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

                objsettings = new SysSettings(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objFinancialKeySetUp.LanguageCode = m_userLogin.objUser.NlsCode;

                if (objFinancialKeySetUp.GetFinancialKeyFilter())
                {
                    objFinancialKeySetUp.GetPolicyLOB(p_objXmlIn, 0, Conversion.ConvertStrToInteger(p_objXmlIn.SelectSingleNode("//SelectedLOB").InnerText));  
                }
                else
                {
                    objFinancialKeySetUp.GetClaimType(p_objXmlIn, 0, Conversion.ConvertStrToInteger(p_objXmlIn.SelectSingleNode("//SelectedLOB").InnerText));
                  
                  
                }

                p_objXmlIn.SelectSingleNode("//UsePolicyLOBFilter").InnerText = objFinancialKeySetUp.GetFinancialKeyFilter().ToString();
                p_objXmlIn.SelectSingleNode("//DefaultKeyDefined").InnerText = objFinancialKeySetUp.IsDefaultKeyDefined(Conversion.ConvertStrToInteger( p_objXmlIn.SelectSingleNode("//SelectedLOB").InnerText)).ToString();
                p_objXmlIn.SelectSingleNode("//UsePSI").InnerText = objsettings.UsePolicyInterface.ToString();
                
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
                p_objErrOut.Add(p_objException, Globalization.GetString("FinancialKeyAdaptor.GetFinancialKey.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }

        public bool GetLOB(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
        
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

               
                objFinancialKeySetUp.LanguageCode = m_userLogin.objUser.NlsCode;

               
                    objFinancialKeySetUp.GetLOB(p_objXmlIn, 0);

               

              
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
                p_objErrOut.Add(p_objException, Globalization.GetString("FinancialKeyAdaptor.GetFinancialKey.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }


        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
            int iRowId = 0;
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);
                p_objXmlOut = p_objXmlIn;
                iRowId = Conversion.ConvertStrToInteger(p_objXmlIn.SelectSingleNode("//DeletionId").InnerText);
                objFinancialKeySetUp.Delete(iRowId);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }


        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            FinancialKeySetUp objFinancialKeySetUp = null;
          
            try
            {
                objFinancialKeySetUp = new FinancialKeySetUp(connectionString, base.ClientId, userLogin.LoginName, configKeys, connectionStringKeys);

                objFinancialKeySetUp.LangCode = userLogin.objUser.NlsCode;
                p_objXmlOut = objFinancialKeySetUp.LoadData();
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SetUpPolicySystemAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objFinancialKeySetUp = null;
            }
        }
    }
}
