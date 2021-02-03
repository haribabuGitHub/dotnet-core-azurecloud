// <copyright file="CommonHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Xml.Serialization;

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
            T returnValue = default(T);
            XmlSerializer serial = new XmlSerializer(typeof(T));
            using (StringReader reader = new StringReader(xmlString))
            {
                object result = serial.Deserialize(reader);

                if (result != null && result is T)
                {
                    returnValue = (T)result;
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

    }
}
