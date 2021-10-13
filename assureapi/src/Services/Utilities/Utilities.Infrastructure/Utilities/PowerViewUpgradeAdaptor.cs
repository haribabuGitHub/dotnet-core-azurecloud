namespace Claims.BusinessAdaptor
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;

    public class PowerViewUpgradeAdaptor : BusinessAdaptorBase
    {
        public PowerViewUpgradeAdaptor() { }
        public bool UpgradeXmlTagToAspxForm(WCPowerViewUpgrade request , out WCPowerViewUpgrade objReturn, ref BusinessAdaptorErrors p_objErrOut)
		{
            PowerViewUpgrade objPowerViewUpgrade = null;
            objReturn = new WCPowerViewUpgrade();
            string convertedAspx = "";
            StringBuilder ConvertedAspx = new StringBuilder(convertedAspx);
            XmlDocument ViewXml = new XmlDocument();
            string viewXml = request.ViewXml;
            bool bReadOnly = request.IsReadOnly;
            bool bTopDown = request.IsTopDown;
            string divName = request.DivName;
            ViewXml.LoadXml(viewXml);
			try
			{

                objPowerViewUpgrade = new PowerViewUpgrade(base.ClientId, configKeys, connectionStringKeys);
                objPowerViewUpgrade.UpgradeXmlTagToAspxForm(bReadOnly,bTopDown,ViewXml,divName,out ConvertedAspx);
                convertedAspx = ConvertedAspx.ToString();
                objReturn.ConvertedAspx = convertedAspx;
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{			
				p_objErrOut.Add(p_objException,Globalization.GetString("AssignLayoutsAdaptor.Get.Error",base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
                objPowerViewUpgrade = null;
			}
		}

        public bool FetchJurisdictionalData(WCPowerViewUpgrade request, out WCPowerViewUpgrade objReturn, ref BusinessAdaptorErrors p_objErrOut)
        {
            string jurisdictionalAspx = "";
            int stateID = request.StateId;
            objReturn = new WCPowerViewUpgrade();
            try
            {
                PowerViewUpgrade.FetchJurisdictionalData(stateID, DSNID, out jurisdictionalAspx, base.ClientId, configKeys, connectionStringKeys);
                objReturn.JurisdictionalAspx = jurisdictionalAspx;
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, "Error while fetching jurisdictional data.", BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                
            }
        }
    }
}
