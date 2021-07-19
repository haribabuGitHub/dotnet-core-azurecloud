namespace Utilities.Infrastructure
{
    using System;    
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;    
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;        
    using Microsoft.Extensions.Configuration;    

    public  class MaintenanceModeAdaptor : BusinessAdaptorBase, IMaintenanceModeAdaptor
    {
        public bool SaveMaintenanceStatus(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            MaintenanceMode objMaintMode = null;
            bool blnSuccess = false;

            try
            {
                objMaintMode = new MaintenanceMode(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                if (objMaintMode.SaveMaintModeDetails(p_objXmlIn))
                {
                    blnSuccess = true;
                }
            }
            catch (InvalidValueException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MaintenanceModeAdaptor.SaveMaintenanceStatus.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            finally
            {
                if (objMaintMode != null)
                {
                    objMaintMode.DisposeMaintenanceMode();                   
                }
            }
            return blnSuccess;
        }

        public bool GetMaintenanceStatus(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            bool blnSuccess = false;
            MaintenanceMode objMaintMode = null;

            try
            {
                objMaintMode = new MaintenanceMode(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);

                if (objMaintMode.GetMaintenanceStatus(p_objXmlIn, ref p_objXmlOut))
                {
                    blnSuccess = true;
                }
            }
            catch (InvalidValueException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MaintenanceModeAdaptor.GetMaintenanceStatus.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                blnSuccess = false;
            }
            finally
            {
                if (objMaintMode != null)
                {
                    objMaintMode.DisposeMaintenanceMode();                    
                }
            }
            return blnSuccess;
        }
    }
}
