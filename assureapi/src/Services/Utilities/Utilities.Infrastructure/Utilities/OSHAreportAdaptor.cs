namespace Claims.BusinessAdaptor
{
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>	
    ///	This class is used to call the application layer component for AssignLayouts class
    /// </summary>
    public class OshaReportAdaptor : BusinessAdaptorBase,IOshaReportAdaptor
    {
        public OshaReportAdaptor()
        {
            
        }

        /// <summary>
        /// gets OSHA reports in queue
        /// </summary>
        /// <param name="p_objXmlIn">input XML.</param>
        /// <param name="p_objXmlOut">Output JSon.</param>
        /// <param name="p_objErrOut">Error Object.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="connectionstrings">connectionstrings.</param>
        /// <returns></returns>
        public List<Job> GetJobDetails(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys)
        {
            Utilities.Infrastructure.UtilitiesAdaptor.OshaReport objSM = new Utilities.Infrastructure.UtilitiesAdaptor.OshaReport(userLogin, connectionstring, base.ClientId, configKeys);
            XmlDocument docReq = new XmlDocument();
            List<Job> p_objXmlOut =null;
            docReq.LoadXml(p_objXmlIn.ToString());
            objSM.GetJobDetails(docReq, ref p_objXmlOut);
            return p_objXmlOut;
        }

        public bool DeleteJobs(XElement p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys)
        {
            Utilities.Infrastructure.UtilitiesAdaptor.OshaReport objSM = new Utilities.Infrastructure.UtilitiesAdaptor.OshaReport(userLogin, connectionstring, base.ClientId, configKeys);
            XmlDocument docReq = new XmlDocument();
            docReq.LoadXml(p_objXmlIn.ToString());
            bool sValue = objSM.DeleteJobs(docReq);
            return sValue;
        }

        public bool DownloadOshaReportQueue(XElement p_objXmlIn, ref Utilities.Application.Models.OshaReport p_objOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys)
        {
            try
            {
                Utilities.Infrastructure.UtilitiesAdaptor.OshaReport objSM = new Utilities.Infrastructure.UtilitiesAdaptor.OshaReport(userLogin, connectionstring, base.ClientId, configKeys);
                XmlDocument docReq = new XmlDocument();
                docReq.LoadXml(p_objXmlIn.ToString());
                bool sValue = objSM.GetReportsDatabyJobID(docReq, ref p_objOut);
                return sValue;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Claims.Common.Globalization.GetString("FileStorageManager.GetFileSize.FileNotExist", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        public string GetOutputPathByJobID(int jobId, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys)
        {
            Utilities.Infrastructure.UtilitiesAdaptor.OshaReport objSM = new Utilities.Infrastructure.UtilitiesAdaptor.OshaReport(userLogin, connectionstring, base.ClientId, configKeys);
            string outputPath = objSM.GetOutputPathByJobID(jobId);
            return outputPath;
        }
    }
}
