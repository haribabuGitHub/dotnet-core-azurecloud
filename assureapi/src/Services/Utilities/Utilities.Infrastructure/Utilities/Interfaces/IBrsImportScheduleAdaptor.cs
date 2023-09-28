using Claims.Security;
using System.Xml;
using Utilities.Application.Models.ImportFeeSchedule;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
    /// <summary>
    /// IBrsImportScheduleAdaptor.
    /// </summary>
    public interface IBrsImportScheduleAdaptor
    {
        /// <summary>
        /// UploadFeeScheduleFile.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
		public bool UploadFeeScheduleFile(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// DeleteFiles.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool DeleteFiles(UserLogin objUserLogin, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// Used to transfer BRS fee schedule files.
        /// </summary>
        /// <param name="p_objDocument">p_objDocument.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="p_objErrors">p_objErrors.</param>
        /// <returns>bool.</returns>
        public bool UploadBRSFeeScheuldeFile(ImportFilesModel p_objDocument, UserLogin userLogin, ref BusinessAdaptorErrors p_objErrors);

	}
}
