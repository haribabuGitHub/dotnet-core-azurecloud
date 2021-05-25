using Claims.BusinessAdaptor.RMUtilities.Intefaces.ThirdPartySetup;
using Claims.Common;
using Claims.ExceptionTypes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Utilities.Infrastructure.Common;
using Utilities.Infrastructure.UtilitiesAdaptor;

namespace Utilities.Infrastructure
{
    public class TPSProcessCodeMappingAdaptor : BusinessAdaptorBase, ITPSProcessCodeMappingAdaptor
    {
        public bool GetProcessName(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            TPAProcessCodeMapping objTPACodeMapping = null;
            try
            {
                objTPACodeMapping = new TPAProcessCodeMapping(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTPACodeMapping.GetProcessName(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TPACodeMappingAdaptor.GetProcessName.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTPACodeMapping = null;
            }
        }

        public bool GetTableDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            TPAProcessCodeMapping objTPACodeMapping = null;
            try
            {
                objTPACodeMapping = new TPAProcessCodeMapping(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTPACodeMapping.GetTableDetails(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TPACodeMappingAdaptor.GetTableDetails.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTPACodeMapping = null;
            }
        }

        public bool GetTableMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            TPAProcessCodeMapping objTPACodeMapping = null;
            try
            {
                objTPACodeMapping = new TPAProcessCodeMapping(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTPACodeMapping.GetTableMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TPACodeMappingAdaptor.GetTPA.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTPACodeMapping = null;
            }
        }

        public bool AddNewTableMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            TPAProcessCodeMapping objTPACodeMapping = null;
            string sError = string.Empty;

            try
            {
                objTPACodeMapping = new TPAProcessCodeMapping(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objTPACodeMapping.AddNewTableMapping(p_objXmlIn, out sError);
                if (sError != string.Empty)
                {
                    p_objErrOut.Add("TPACodeMappingAdaptorTPAAlreadyExist", Globalization.GetString("TPACodeMappingAdaptorTPAAlreadyExist", base.ClientId), BusinessAdaptorErrorType.Error);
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
                p_objErrOut.Add(p_objException, Globalization.GetString("TPACodeMappingAdaptor.TPAAddTable.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTPACodeMapping = null;
            }
        }

        public bool DeleteTableMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            TPAProcessCodeMapping objTPACodeMapping = null;
            try
            {
                objTPACodeMapping = new TPAProcessCodeMapping(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objTPACodeMapping.DeleteTableMapping(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("TPACodeMappingAdaptor.DeleteTableMapping.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTPACodeMapping = null;
            }
        }
    }
}
