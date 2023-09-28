namespace Utilities.Infrastructure
{
    using System;
    using System.IO; 
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using System.Configuration;
    using Utilities.Application.Models.ImportFeeSchedule;

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of BRS Import Schedule.
    /// </summary>
    public class BrsImportScheduleAdaptor :  BusinessAdaptorBase , IBrsImportScheduleAdaptor
	{
		#region Public Methods
		
        public bool UploadFeeScheduleFile(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
            {
                BrsImportSchedule objBRSImp = new BrsImportSchedule(connectionString, p_objXmlIn, base.userLogin);
                p_objXmlOut = objBRSImp.UploadFeeScheduleFile();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSImportScheduleAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// DeleteFiles
        /// abisht MITS 10623 11/15/2007
        /// </summary>
        public bool DeleteFiles(UserLogin objUserLogin, ref BusinessAdaptorErrors p_objErrOut)
        {
            try
			{
                BrsImportSchedule objBRSImp = new BrsImportSchedule(objUserLogin.objRiskmasterDatabase.ConnectionString, null, objUserLogin);
                objBRSImp.DeleteFiles();
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("BRSImportScheduleAdaptor.DeleteFiles.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Used to transfer BRS fee schedule files
        /// </summary>
        /// <param name="p_objDocument"></param>
        /// <param name="p_objErrors"></param>
        /// <returns></returns>
        public bool UploadBRSFeeScheuldeFile(ImportFilesModel p_objDocument, UserLogin userLogin, ref BusinessAdaptorErrors p_objErrors)
        {
            bool bReturnValue;
            string sFileName;

            try
            {
                // Changed by pdhall4 for RMA Cloud Assignment(RMA - 35685) on 23 Mar 2017
                bool bCloudDeployed = false;
                bCloudDeployed = Conversion.CastToType<bool>(ConfigurationManager.AppSettings["CloudDeployed"], out bool bIsSucess);
                if (bCloudDeployed)
                {
                    string sExt = string.Empty;
                    sFileName = p_objDocument.FileName;
                    sExt = sFileName.Substring(sFileName.LastIndexOf("."));
                    sFileName = sFileName.Substring(0, sFileName.LastIndexOf("."));
                    sFileName = sFileName + "_" + base.ClientId + sExt;
                }
                else
                {
                    sFileName = p_objDocument.FileName;
                }
                RMConfigurator objRMConfig = new RMConfigurator(userLogin.Configuration);
                string sBRSSourcePath = RMConfigurator.CombineFilePath(objRMConfig.UserDataPath, "BRSSourceFolder");
                string sBRSSourceFile =  Path.Combine(sBRSSourcePath, sFileName);

                BinaryWriter objBinaryWriter = null;
                const int BufferLen = 4096;
               

                using (FileStream targetStream = new FileStream(sBRSSourceFile, FileMode.Create))
                {
                    objBinaryWriter = new BinaryWriter(targetStream);
                    var bytes = Convert.FromBase64String(p_objDocument.FileStream);
                    var contents = new MemoryStream(bytes);
                    Stream sourceStream = contents;
                    byte[] buffer = new byte[BufferLen];
                    int count = 0;
                    while ((count = sourceStream.Read(buffer, 0, BufferLen)) > 0)
                    {
                        objBinaryWriter.Write(buffer, 0, count);
                        objBinaryWriter.Flush();
                    }
                }
                bReturnValue = true;
            }
            catch (Exception p_objException)
            {
                bReturnValue = false;
                p_objErrors.Add(p_objException,
                    Globalization.GetString("DocumentManagementAdaptor.UploadBRSFeeScheduleFile.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return bReturnValue;
            }
            return bReturnValue;

        }
		#endregion
	}
}