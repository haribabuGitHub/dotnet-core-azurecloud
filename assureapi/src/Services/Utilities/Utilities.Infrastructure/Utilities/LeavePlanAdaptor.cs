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
    using LeavePlanModel =Utilities.Application.Models.LeavePlan;

    public  class LeavePlanAdaptor : BusinessAdaptorBase, ILeavePlanAdaptor
    {
        /// <summary>
        /// Loads all the leave plans while updating leave history and leave
        /// records from utilities.
        /// </summary>
        /// <param name="objXmlOut">objXmlOut.</param>       
        /// <param name="objErrOut">objErrOut.</param>
        /// <returns></returns>        
        public bool LoadLeavePlans(ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            LeavePlan objLeavePlan;
            try
            {
                objLeavePlan = new LeavePlan(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                objXmlOut = objLeavePlan.LoadLeavePlans();
                return true;

            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("LeavePlanAdaptor.LoadLeavePlans.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }            
        }

        /// <summary>
        /// Updates the leave history from utilities.
        /// </summary>
        /// <param name="planId">planId.</param>
        /// <param name="objXmlOut">objXmlOut.</param>
        /// <param name="objErrOut">objErrOut.</param>
        /// <returns></returns>
		public bool UpdateLeaveHistory(int planId, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            int iEmpEid = 0;
            double dHoursWorked = 0.0;
            try
            {
                UpdateLeaveHistory objUpdtLeaveHist = new UpdateLeaveHistory(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);

                string sEligDate = Conversion.GetDate(Conversion.GetOverRideDate(userLogin.ClientId, configJson, ConnectionStringKeys).ToString());
                objUpdtLeaveHist.UpdateLeaveHist(sEligDate, planId, iEmpEid, dHoursWorked);

                return true;

            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("LeavePlanAdaptor.UpdateLeaveHistory.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }            
        }
        /// <summary>
        /// Updates leave records from utilities.
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="objXmlOut">objXmlOut.</param>
        /// <param name="objErrOut">objErrOut.</param>
        /// <returns></returns>
        public bool UpdateLeaveRecords(int planId, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            UpdateLeaveRecords objUpdtLeaveRec;
            try
            {
                objUpdtLeaveRec = new UpdateLeaveRecords(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);//rkaur27			

                bool bResult = objUpdtLeaveRec.Update(planId);
                return bResult;

            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("LeavePlanAdaptor.UpdateLeaveRecords.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }           
        }
    }    
}

