// <copyright file="CommonHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using Claims.Security.Encryption;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using System.Xml.Serialization;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// CommonHelper.
    /// </summary>
    public static class CommonHelper
    {
        /// <summary>
        /// DeserializeXML.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="xmlString"></param>
        /// <returns></returns>
        public static T DeserializeXML<T>(this string xmlString)
        {
            T returnValue = default;
            XmlSerializer serial = new XmlSerializer(typeof(T));
            using (StringReader reader = new StringReader(xmlString))
            {
                object result = serial.Deserialize(reader);

                if (result is T t)
                {
                    returnValue = t;
                }
            }
            return returnValue;
        }

        /// <summary>
        /// DictionaryToObject.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static T DictionaryToObject<T>(IDictionary<string, string> dict)
            where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    continue;
                }

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(item.Value, newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }

            return t;
        }

        public static async Task<HttpResponseMessage> GetResourceRequestResponse(IConfiguration configKeys, int clientId, string authToken, string baseAddressKey, string url)
        {
            HttpResponseMessage httpResponseMessage = null;
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>(baseAddressKey));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty, StringComparison.InvariantCultureIgnoreCase));
                if (configKeys.GetValue<bool>("CloudDeployed"))
                {
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(clientId.ToString()));
                }

                httpResponseMessage = await httpClient.GetAsync(url);
            }

            return httpResponseMessage;
        }

    }
}
