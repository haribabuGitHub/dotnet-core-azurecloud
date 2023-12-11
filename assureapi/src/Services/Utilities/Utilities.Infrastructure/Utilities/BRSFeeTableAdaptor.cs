namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.FeeSchedule;
    using Utilities.Application.Models.ImportFeeSchedule;

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of BRS Fee Table.
    /// </summary>
    public class BrsFeeTableAdaptor :  BusinessAdaptorBase , IBrsFeeTableAdaptor
	{
		#region Public Methods

		/// <summary>
		/// This method is a wrapper to Riskmaster.Application.RMUtilities.BRSFeeTable.Get() method.
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document</param>
		/// <param name="feeScheduleList">feeScheduleList</param>
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument p_objXmlIn, ref FeeScheduleList feeScheduleList, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, string lookupSearchFilter)
		{
			try
			{
				BrsFeeTable objBRSFee = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
				feeScheduleList = objBRSFee.Get(p_objXmlIn, objUserLogin, lookupSearchFilter);
				return true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSFeeTableAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

        /// <summary>
        /// This method is a wrapper to BRSFeeTable.GetMdbList() method.
        /// </summary>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>
        /// <param name="objUserLogin">objUserLogin</param>
        /// <param name="lookupSearchFilter">lookupSearchFilter</param>
        /// <returns>True/False for success or failure of the function</returns>
        public MdbFilesList GetMdbList(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, string lookupSearchFilter)
		{
			MdbFilesList mdbFilesList = null;
			try
			{
				BrsFeeTable objBRSFee = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
			    mdbFilesList = objBRSFee.GetMdbList(lookupSearchFilter);
				return mdbFilesList;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return mdbFilesList;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("BRSFeeTableAdaptor.GetMdbList.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return mdbFilesList;
			}
		}

		/// <summary>
		/// This method is a wrapper to Riskmaster.Application.RMUtilities.BRSFeeTable.Delete() method.
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document</param>
		/// <param name="p_objXmlOut">XML containing the results.The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.BRSFeeTable.xml</param>
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>
		/// <returns>True/False for success or failure of the function</returns>
		public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin)
		{
			try
			{
				BrsFeeTable objBRSFee = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
				
				p_objXmlOut=objBRSFee.Delete(p_objXmlIn);
				return true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSFeeTableAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
            }
        }

        public bool CheckAllFeeScheduleStatusCompleted( ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin)
        {
            try
            {
                BrsFeeTable objBRSFee = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin, objUserLogin.Configuration, objUserLogin.ConnectionStrings);
                return objBRSFee.CheckAllFeeScheduleStatusCompleted();
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSFeeTableAdaptor.CheckAllFeeScheduleStatusCompleted.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public bool ScheduleTask(UserLogin objUserLogin, ImportFeeScheduleModel importFeeScheduleModel, ref BusinessAdaptorErrors p_objErrOut, bool isValidToken)
        {
            try
            {
                return BrsFeeTable.ScheduleTask(objUserLogin, importFeeScheduleModel, isValidToken);
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSFeeTableAdaptor.ScheduleTask.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
    }
}