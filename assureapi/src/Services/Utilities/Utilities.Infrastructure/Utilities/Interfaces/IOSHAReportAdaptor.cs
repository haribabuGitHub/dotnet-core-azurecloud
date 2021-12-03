using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Utilities.Application.Models;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
    /// <summary>	
    ///	This class is used to call the application layer component of OSHA Reports
    ///	which implements the functionality of OSHA Reports related operations.
    /// </summary>
    public interface IOshaReportAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Riskmaster.Application.Sortmaster.GetJobDetails() method.</summary>
		/// <param name="objXmlIn">Input XML document.</param>
		/// <param name="objXmlOut">JSON containing the results The structure of the output XML document would be as in Sortmaster.GetJobDetails xml.
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		
		public List<Job> GetJobDetails(XElement p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys);

		public bool DeleteJobs(XElement p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys);

		public bool DownloadOshaReportQueue(XElement p_objXmlIn, ref OshaReport p_objOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys);

		public string GetOutputPathByJobID(int jobId, UserLogin userLogin, ConnectionStrings connectionstring, IConfiguration configKeys);
	}
}