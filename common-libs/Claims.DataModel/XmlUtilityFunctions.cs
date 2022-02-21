using Claims.Common;
using System;
using System.Xml;

namespace Claims.DataModel
{

    internal static class XmlUtilityFunctions
    {
        /// <summary>
        /// Extracts instance information from the XmlDocument
        /// </summary>
        /// <param name="propertyStore"></param>
        /// <param name="rootTagName"></param>
        internal static void ExtractInstanceInfo(ref XmlDocument propertyStore, string rootTagName)
        {
            propertyStore = Utilities.XPointerDoc(String.Format("/Instance/{0}", rootTagName), propertyStore);
        }
    }
}
