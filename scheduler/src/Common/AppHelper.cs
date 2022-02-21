using Claims.Cache;
using Claims.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.ServiceModel;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace Common
{
    /// <summary>
    /// Class created to call the Rest services from the Exe
    /// </summary>
    public class AppHelper
    {
        public enum HttpVerb
        {
            GET,
            POST,
            PUT,
            DELETE
        }
        /// <summary>
        /// Created By Deb
        /// Content Type
        /// </summary>
        public const string APPLICATION_JSON = "application/json";
        public const string APPLICATION_XML = "application/xml";
        /// <summary>
        /// Created By Naresh for calling REST service 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="uri"></param>
        /// <param name="oMethod"></param>
        /// <param name="ContentType"></param>
        /// <param name="oData"></param>
        /// <returns></returns>
        public static T GetResponse<T>(string uri, HttpVerb oMethod, string ContentType, object oData)
        {
            WebXClient client = null;
            string data = string.Empty;
            string responseString = string.Empty;
            try
            {
                client = new WebXClient(CommonFunctions.RetrieveTimeOut());
                uri = uri.Trim('/');

                uri = CommonFunctions.RetrieveBaseURL() + uri;

                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.ContentType] = ContentType; // working
                if (oMethod == HttpVerb.GET)
                {
                    responseString = client.DownloadString(uri);
                }
                else
                {
                    data = "{\"o" + oData.GetType().Name + "\": " + JSONSerializeDeserialize.Serialize(oData) + "}";
                    responseString = client.UploadString(uri, oMethod.ToString(), data);
                }
                //string data = AppHelper.ConvertCharToHTML("{\"o" + oData.GetType().Name + "\": " + Newtonsoft.Json.JsonConvert.SerializeObject(oData) + "}");
                //return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(responseString);
                return JSONSerializeDeserialize.DeserializeJSon<T>(responseString);
            }
            catch (WebException wex)
            {
                string exMessage = string.Empty;
                if (wex.Response != null)
                {
                    using (StreamReader r = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        exMessage = r.ReadToEnd();
                    }
                    // the fault xml 
                    if (!string.IsNullOrEmpty(exMessage))
                    {
                        XElement oXFault = XElement.Parse(exMessage);
                        XNamespace ns = oXFault.Name.Namespace.NamespaceName;
                        var namespaceManager = new XmlNamespaceManager(new NameTable());
                        namespaceManager.AddNamespace("rmaprefix", oXFault.Name.Namespace.NamespaceName);
                        XElement oReason = oXFault.XPathSelectElement(".//rmaprefix:Reason/rmaprefix:Text", namespaceManager);
                        RMException theFault = new RMException();
                        try
                        {
                            XElement oXFaultReason = XElement.Parse(oReason.Value);
                            theFault.Errors = oReason.Value;
                            throw new FaultException<RMException>(theFault, new FaultReason(theFault.Errors), new FaultCode("Sender"));
                        }
                        catch
                        {
                            throw new FaultException<RMException>(theFault, new FaultReason(oReason.Value), new FaultCode("Sender"));
                        }
                    }
                    else
                    {
                        RMException theFault = new RMException();
                        throw new FaultException<RMException>(theFault, new FaultReason(wex.Message), new FaultCode("Sender"));
                    }
                }
                return default(T);
            }
            catch (Exception ex)
            {
                return default(T);
            }
            finally
            {
                if (client != null)
                {
                    client = null;
                }
            }
        }
        /// <summary>
        /// GetAsyncResponse
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="oMethod"></param>
        /// <param name="ContentType"></param>
        /// <param name="oData"></param>
        public static void GetAsyncResponse(string uri, HttpVerb oMethod, string ContentType, object oData)
        {
            WebXClient client = null;
            string data = string.Empty;
            string responseString = string.Empty;
            try
            {
                client = new WebXClient(CacheCommonFunctions.RetreiveValueFromCache<int>("TimeOut", 0));
                uri = uri.Trim('/');
                uri = CommonFunctions.RetrieveBaseURL() + uri;
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.ContentType] = ContentType; // working
                if (oMethod == HttpVerb.GET)
                {
                    responseString = client.DownloadString(uri);
                }
                else
                {
                    data = "{\"o" + oData.GetType().Name + "\": " + JSONSerializeDeserialize.Serialize(oData) + "}";
                    client.UploadStringAsync((new Uri(uri)), oMethod.ToString(), data);
                }
            }
            catch (WebException wex)
            {
                string exMessage = string.Empty;
                if (wex.Response != null)
                {
                    using (StreamReader r = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        exMessage = r.ReadToEnd();
                    }
                    // the fault xml 
                    if (!string.IsNullOrEmpty(exMessage))
                    {
                        XElement oXFault = XElement.Parse(exMessage);
                        XNamespace ns = oXFault.Name.Namespace.NamespaceName;
                        var namespaceManager = new XmlNamespaceManager(new NameTable());
                        namespaceManager.AddNamespace("rmaprefix", oXFault.Name.Namespace.NamespaceName);
                        XElement oReason = oXFault.XPathSelectElement(".//rmaprefix:Reason/rmaprefix:Text", namespaceManager);
                        RMException theFault = new RMException();
                        try
                        {
                            XElement oXFaultReason = XElement.Parse(oReason.Value);
                            theFault.Errors = oReason.Value;
                            throw new FaultException<RMException>(theFault, new FaultReason(theFault.Errors), new FaultCode("Sender"));
                        }
                        catch
                        {
                            throw new FaultException<RMException>(theFault, new FaultReason(oReason.Value), new FaultCode("Sender"));
                        }
                    }
                    else
                    {
                        RMException theFault = new RMException();
                        throw new FaultException<RMException>(theFault, new FaultReason(wex.Message), new FaultCode("Sender"));
                    }
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (client != null)
                {
                    client = null;
                }
            }
        }
        /// <summary>
        /// GetResponse
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="oMethod"></param>
        /// <param name="ContentType"></param>
        /// <param name="oData"></param>
        public static void GetResponse(string uri, HttpVerb oMethod, string ContentType, object oData)
        {
            WebXClient client = null;
            string data = string.Empty;
            string responseString = string.Empty;
            try
            {
                client = new WebXClient(CommonFunctions.RetrieveTimeOut());
                uri = uri.Trim('/');
                uri = CommonFunctions.RetrieveBaseURL() + uri;
                client.Encoding = Encoding.UTF8;
                client.Headers[HttpRequestHeader.ContentType] = ContentType; // working
                if (oMethod == HttpVerb.GET)
                {
                    responseString = client.DownloadString(uri);
                }
                else
                {
                    data = "{\"o" + oData.GetType().Name + "\": " + JSONSerializeDeserialize.Serialize(oData) + "}";
                    responseString = client.UploadString(uri, oMethod.ToString(), data);
                }
            }
            catch (WebException wex)
            {
                string exMessage = string.Empty;
                if (wex.Response != null)
                {
                    using (StreamReader r = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        exMessage = r.ReadToEnd();
                    }
                    // the fault xml 
                    if (!string.IsNullOrEmpty(exMessage))
                    {
                        XElement oXFault = XElement.Parse(exMessage);
                        XNamespace ns = oXFault.Name.Namespace.NamespaceName;
                        var namespaceManager = new XmlNamespaceManager(new NameTable());
                        namespaceManager.AddNamespace("rmaprefix", oXFault.Name.Namespace.NamespaceName);
                        XElement oReason = oXFault.XPathSelectElement(".//rmaprefix:Reason/rmaprefix:Text", namespaceManager);
                        RMException theFault = new RMException();
                        try
                        {
                            XElement oXFaultReason = XElement.Parse(oReason.Value);
                            theFault.Errors = oReason.Value;
                            throw new FaultException<RMException>(theFault, new FaultReason(theFault.Errors), new FaultCode("Sender"));
                        }
                        catch
                        {
                            throw new FaultException<RMException>(theFault, new FaultReason(oReason.Value), new FaultCode("Sender"));
                        }
                    }
                    else
                    {
                        RMException theFault = new RMException();
                        throw new FaultException<RMException>(theFault, new FaultReason(wex.Message), new FaultCode("Sender"));
                    }
                }
            }
            catch (Exception ex)
            {
                RMException theFault = new RMException();
                throw new FaultException<RMException>(theFault, new FaultReason(ex.Message), new FaultCode("Sender"));
            }
            finally
            {
                if (client != null)
                {
                    client = null;
                }
            }
        }
    }
    /// <summary>
    /// Created by Deb for JSON implementation
    /// </summary>
    public class JSONSerializeDeserialize
    {
        /// <summary>
        /// Serialize the object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string Serialize<T>(T obj)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            MemoryStream ms = new MemoryStream();
            serializer.WriteObject(ms, obj);
            string retVal = Encoding.UTF8.GetString(ms.ToArray());
            ms.Close();
            return retVal;
        }
        /// <summary>
        /// Deserialize the object with property exposed
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="json"></param>
        /// <returns></returns>
        public static T Deserialize<T>(string json)
        {
            T obj1 = Activator.CreateInstance<T>();
            MemoryStream ms = new MemoryStream(Encoding.Unicode.GetBytes(json));
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj1.GetType());
            if (json.Length > 0 && json.Substring(0, 1) == "{")
            {
                obj1 = (T)serializer.ReadObject(ms);
            }
            ms.Close();
            return obj1;
        }
        /// <summary>
        /// Deserialize the return json
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static T DeserializeJSon<T>(string jsonString)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(T));
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonString));
            if (stream.Length == 0) return default(T);
            T obj = (T)ser.ReadObject(stream);
            stream.Close();
            return obj;
        }
    }
    /// <summary>
    /// Class to override/set the timeout for any request 
    /// </summary>
    public class WebXClient : WebClient
    {
        private int _timeout;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_timeout"></param>
        public WebXClient(int p_timeout)
        {
            this._timeout = p_timeout;
        }
        /// <summary>
        /// GetWebRequest
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        protected override WebRequest GetWebRequest(Uri address)
        {
            var request = base.GetWebRequest(address);
            request.Timeout = this._timeout;
            return request;
        }
    }
}
