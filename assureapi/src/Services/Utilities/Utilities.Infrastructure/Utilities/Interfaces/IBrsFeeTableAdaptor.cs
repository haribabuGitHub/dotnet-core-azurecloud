using Claims.Security;
using System.Xml;
using Utilities.Application.Models.FeeSchedule;
using Utilities.Application.Models.ImportFeeSchedule;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
	/// <summary>
	/// IBrsFeeTableAdaptor
	/// </summary>
	public interface IBrsFeeTableAdaptor
    {
        /// <summary>
        /// This method is a wrapper to Riskmaster.Application.RMUtilities.BRSFeeTable.Get() method.
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document</param>
        /// <param name="feeScheduleList">feeScheduleList</param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>
        /// <param name="objUserLogin"> User Login</param>
        /// <param name="lookupSearchFilter"> lookupSearchFilter</param>
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref FeeScheduleList feeScheduleList, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, string lookupSearchFilter);

        /// <summary>
        /// This method is a wrapper to BRSFeeTable.GetMdbList() method.
        /// </summary>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>
        /// <param name="objUserLogin">objUserLogin</param>
        /// <param name="lookupSearchFilter">lookupSearchFilter</param>
        /// <returns>True/False for success or failure of the function</returns>
        public MdbFilesList GetMdbList(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, string lookupSearchFilter);

		/// <summary>
		/// This method is a wrapper to Riskmaster.Application.RMUtilities.BRSFeeTable.Delete() method.
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document</param>
		/// <param name="p_objXmlOut">XML containing the results.The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.BRSFeeTable.xml</param>
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>
		/// <param name="objUserLogin"> User Login</param>
		/// <returns>True/False for success or failure of the function</returns>
		public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        /// CheckAllFeeScheduleStatusCompleted.
        /// </summary>
        /// <param name="p_objErrOut"></param>
        /// <param name="objUserLogin"></param>
        /// <returns>bool.</returns>
        public bool CheckAllFeeScheduleStatusCompleted(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        /// ScheduleTask
        /// </summary>
        /// <param name="objUserLogin"></param>
        /// <param name="importFeeScheduleModel"></param>
        /// <param name="p_objErrOut"></param>
        /// <param name="isValidToken"></param>
        /// <returns></returns>
        public bool ScheduleTask(UserLogin objUserLogin, ImportFeeScheduleModel importFeeScheduleModel, ref BusinessAdaptorErrors p_objErrOut, bool isValidToken);
    }
}
