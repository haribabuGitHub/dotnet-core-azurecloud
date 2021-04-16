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

   public class LimitTrackingSetupAdaptor : BusinessAdaptorBase 
    {
       public bool LoadData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            LimitTrackingSetup objLimitTrackingSetup = null;
            try
            {
                objLimitTrackingSetup = new LimitTrackingSetup(connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objLimitTrackingSetup.LoadData(p_objXmlIn);  
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LimitTrackingSetupAdaptor.LoadData", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objLimitTrackingSetup = null;
            }
        }
       public bool SaveData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
       {
           LimitTrackingSetup objLimitTrackingSetup = null;
           try
           {
               objLimitTrackingSetup = new LimitTrackingSetup(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objLimitTrackingSetup.SaveData(p_objXmlIn);  
               return true;

           }
           catch (RMAppException p_objException)
           {
               p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
               return false;
           }
           catch (Exception p_objException)
           {
               p_objErrOut.Add(p_objException, Globalization.GetString("LimitTrackingSetupAdaptor.SaveData", base.ClientId), BusinessAdaptorErrorType.Error);
               return false;
           }
           finally
           {
               objLimitTrackingSetup = null;
           }
       }
    }
}
