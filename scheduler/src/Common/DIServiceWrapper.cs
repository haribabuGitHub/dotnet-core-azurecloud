namespace Claims.Schduler.DaLegacyCommon
{
    using System;
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;
    using DI_Services;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Wrapper to call the DA service
    /// </summary>
    public class DIServiceWrapper
    {
        /// <summary>
        /// It will call the DA Job with appropriate parameters. 
        /// </summary>
        /// <param name="p_sSoapRequest">The Parameters required by the job</param>
        /// <param name="p_sActionName">The Job name to be called</param>
        /// <param name="currentJob">The Response of the Job could differ by Job Type. </param>
        /// <returns>The Response returned by the Job from DA server</returns>
        public static BatchJobResponse CallService(string p_sSoapRequest, string p_sActionName, JobTypes currentJob, IConfiguration configuration)
        {
            HttpWebRequest request = null;
            string sResult = string.Empty;
            try
            {
                CreateRequest(p_sActionName, configuration, ref request);
                if (request != null)
                {

                    GetResponseString(p_sSoapRequest, request, ref sResult);

                    return ParseResponse(sResult, currentJob);
                }
            }
            catch (Exception ex)
            {
                //DIBase.ErrorMessage = "Failed to call DA Job. (" + ex.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(ex);
                //DIBase.ExitCode = JobStatus.JOB_FAILED;
            }
            return null;
        }

        /// <summary>
        /// Create the Server endpoint from the config value and associate the user name and password with request proxy
        /// </summary>
        /// <param name="p_sActionName">The Job name to be  called</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="request">The Request object properly instantiated with DA server endpoint and any proxy if required</param>
        private static void CreateRequest(string p_sActionName, IConfiguration configuration, ref HttpWebRequest request)
        {
            try
            {
                string sEndPoint = configuration.GetValue<string>("DAServiceEndpoint");
                bool bUseProxy = false;
                string sProxyAddress = configuration.GetValue<string>("ProxyAddress");
                bUseProxy = configuration.GetValue<string>("useDefaultWebProxy").ToLower() == "true";
                string sProxyPort = configuration.GetValue<string>("ProxyPort");
                string sNCUserName = configuration.GetValue<string>("UserName");
                string sNCPassword = configuration.GetValue<string>("Password");
                string sNCDomain = configuration.GetValue<string>("Domain");
                request = (HttpWebRequest)WebRequest.Create(sEndPoint);
                request.Headers.Add("SOAPAction", "job=" + p_sActionName);
                request.ContentType = "text/xml";
                request.Method = "POST";
                request.KeepAlive = true;

                if (bUseProxy && !string.IsNullOrEmpty(sProxyAddress))
                {
                    if (!string.IsNullOrEmpty(sProxyPort))
                        sProxyAddress += string.Format(":{0}", sProxyPort);
                    WebProxy wproxy = new WebProxy(sProxyAddress, true);
                    wproxy.Credentials = !string.IsNullOrEmpty(sNCDomain)
                        ? new NetworkCredential(sNCUserName, sNCPassword, sNCDomain)
                        : new NetworkCredential(sNCUserName, sNCPassword);
                    request.Proxy = wproxy;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message + " \n\n\n" + Environment.ExitCode);
                //DIBase.ErrorMessage = "Failed to call DA Job. (" + ex.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(ex);
                //DIBase.ExitCode = JobStatus.JOB_FAILED;
            }
        }

        /// <summary>
        /// Calls the proper Job with request created and recieves the Soap output from the DA server
        /// </summary>
        /// <param name="p_sSoapRequest">The Soap request passed as parameter to the Job</param>
        /// <param name="request">The Request object properly instantiated with DA server endpoint and any proxy if required </param>
        /// <param name="sResult">The Soap output from the DA Server</param>
        private static void GetResponseString(string p_sSoapRequest, HttpWebRequest request, ref string sResult)
        {
            try
            {
                HttpWebResponse response = null;
                byte[] byteArray = null;
                byteArray = Encoding.UTF8.GetBytes(p_sSoapRequest);
                request.ContentLength = byteArray.Length;
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(byteArray, 0, byteArray.Length);
                }
                try
                {
                    response = (HttpWebResponse)request.GetResponse();
                }
                catch (WebException ex)
                {
                    response = (HttpWebResponse)ex.Response;
                }
                using Stream responseStream = response.GetResponseStream();
                using StreamReader reader = new StreamReader(responseStream);
                sResult = reader.ReadToEnd();
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message + " \n\n\n" + Environment.ExitCode);
                //DIBase.ErrorMessage = "Failed to call DA Job. (" + ex.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(ex);
                //DIBase.ExitCode = JobStatus.SETUP_FAILED;
            }
        }

        /// <summary>
        /// Parses the Soap Output sent by DA server as per the Job Type
        /// </summary>
        /// <param name="sResult">The Result sent by DA server in SOAP format</param>
        /// <param name="currentJob">The JOB Type being executed like ISO, MMSEA etc</param>
        /// <returns>The JobResponse encapsulated in BatchJobResponse object</returns>
        private static BatchJobResponse ParseResponse(string sResult, JobTypes currentJob)
        {
            BatchJobResponse objBatchJobResponse = null;
            XmlDocument objDoc = null;
            XmlNode objNode = null;
            XmlNode objErrorNode = null;
            string sFilteredString2Deserialize = string.Empty;
            XmlSerializer deSerializer;
            try
            {
                objBatchJobResponse = new BatchJobResponse();
                objDoc = new XmlDocument();
                deSerializer = new XmlSerializer(typeof(BatchJobResponse));

                string sString2Deserialize = sResult.Replace("localtypes:", "");
                objDoc.LoadXml(sString2Deserialize);

                objErrorNode = objDoc.SelectSingleNode("//faultstring");
                if (objErrorNode != null)
                {
                    //akumar523
                    //DIBase.ErrorMessage = "Failed to parses the Soap Output sent by DA server as per the Job Type." + "Functions name :" + "ParseResponse";

                    //DIBase.ExitCode = JobStatus.JOB_FAILED;

                    objBatchJobResponse.errorMessage = objErrorNode.InnerText;
                    throw new Exception(objErrorNode.InnerText);
                }

                objNode = objDoc.SelectSingleNode(@"//BatchJobResponse");
                sFilteredString2Deserialize = objNode.OuterXml;

                using (var reader = new StringReader(sFilteredString2Deserialize))
                {
                    using (var xmlReader = XmlReader.Create(reader))
                    {
                        objBatchJobResponse = (BatchJobResponse)deSerializer.Deserialize(xmlReader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message + " \n\n\n" + Environment.ExitCode);
                //akumar523
                //DIBase.ErrorMessage = "Failed to parses the Soap Output sent by DA server as per the Job Type. (" + ex.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(ex);
                //DIBase.ExitCode = JobStatus.SETUP_FAILED;
            }
            return objBatchJobResponse;
        }
    }

    /// <summary>
    /// Various types of Jobs of DA
    /// </summary>
    public enum JobTypes
    {
        ISO,
        MMSEA,
        DDS,
        DIS,
        PP,
        PSO,
        MBR,
        CE,
        Ten99,
        EDI,
        SICS,
        HR_INTERFACE, //Kapil for HR_interface
        PUS,			//nkhetan PUS migration
        ACH, // For ACH Change
        Claim_Export,  //nkhetan MITS-38041 cloud compatible changes
        WIMS, //Sdalvi3 WIMS
        CLUE  //ddhupar CLUE
    }
}