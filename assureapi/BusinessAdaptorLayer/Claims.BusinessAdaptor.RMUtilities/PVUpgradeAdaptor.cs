using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.IO;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.Common;
using Claims.Models;

namespace Claims.BusinessAdaptor
{
    public class PVUpgradeAdaptor : BusinessAdaptorBase
    {
        public PVUpgradeAdaptor() { }
        public bool UpgradeXmlTagToAspxForm(PVUpgradeData request, out PVUpgradeData objReturn, ref BusinessAdaptorErrors p_objErrOut)
		{
            PowerViewUpgrade objPowerViewUpgrade = null;
            objReturn = new PVUpgradeData();
            string convertedAspx = "";
            StringBuilder ConvertedAspx = new StringBuilder(convertedAspx);
            XmlDocument ViewXml = new XmlDocument();
            string viewXml = request.viewXml;
            bool bReadOnly = request.breadonly;
            bool bTopDown = request.bTopDown;
            string divName = request.divName;
            ViewXml.LoadXml(viewXml);
			try
			{

                objPowerViewUpgrade = new PowerViewUpgrade(base.ClientId, configKeys, connectionStringKeys);
                objPowerViewUpgrade.UpgradeXmlTagToAspxForm(bReadOnly,bTopDown,ViewXml,divName,out ConvertedAspx);
                convertedAspx = ConvertedAspx.ToString();
                objReturn.convertedAspx = convertedAspx;
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("AssignLayoutsAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
                objPowerViewUpgrade = null;
			}
		}

        public bool FetchJurisdictionalData(PVUpgradeData request, out PVUpgradeData objReturn, ref BusinessAdaptorErrors p_objErrOut)
        {
            string jurisdictionalAspx = "";
            int stateID = request.stateID;
            objReturn = new PVUpgradeData();
            try
            {
                PowerViewUpgrade.FetchJurisdictionalData(stateID, DSNID, out jurisdictionalAspx, base.ClientId, configKeys, connectionStringKeys);
                objReturn.jurisdictionalAspx = jurisdictionalAspx;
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
        }
    }
}
