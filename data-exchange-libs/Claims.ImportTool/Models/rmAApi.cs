using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text.RegularExpressions;

namespace ImportTools.Models
{
    //sbose34 changes the static class to non static
    public class RmAApi
    {
        public RmAApi()
        {

        }
        //sbose34 added a parameter of Globals class object
        public static string GetAPIUrl(dynamic inputobject, Globals Globals)
        {

            string pattern = @"[^{}]+(?=})";

            foreach (Match match in Regex.Matches(Globals.Metadata.sURL, pattern))
            {

                if (((IDictionary<string, object>)inputobject).TryGetValue(match.ToString(), out object matchValue))
                {
                    Globals.Metadata.sURL = Globals.Metadata.sURL.Replace("{" + match.ToString() + "}", (Convert.ToString(matchValue)));
                }
            }

            return Globals.Metadata.sURL;
        }

        public static string PreImportApiCall(dynamic inputobject, Globals Globals)//Pranav
        {
            string pattern = @"[^{}]+(?=})";

            foreach (Match match in Regex.Matches(Globals.Metadata.PreImportApiCallUrl, pattern))
            {

                if (((IDictionary<string, object>)inputobject).TryGetValue(match.ToString(), out object matchValue))
                {
                    Globals.Metadata.PreImportApiCallUrl = Globals.Metadata.PreImportApiCallUrl.Replace("{" + match.ToString() + "}", (Convert.ToString(matchValue)));
                }
            }

            return Globals.Metadata.PreImportApiCallUrl;
        }

        //sbose34 added for HTTP Method Identification
        public static string HTTPMethods(dynamic inputobject, Globals Globals)
        {
            string pattern = @"[^{}]+(?=})";
            foreach (Match match in Regex.Matches(Globals.Metadata.HTTPMethods, pattern))
            {
                if (((IDictionary<string, object>)inputobject).TryGetValue(match.ToString(), out object matchValue))
                {
                    Globals.Metadata.HTTPMethods = Globals.Metadata.HTTPMethods.Replace("{" + match.ToString() + "}", (Convert.ToString(matchValue)));
                }
            }
            return Globals.Metadata.HTTPMethods;

        }
        //sbose34 added for PPY
        public static object GetMatchingValue(dynamic obj, string name)
        {

            foreach (var item in obj)
            {
                if (item.PropertyName == name)
                {
                    return item.Value;
                }
            }
            return null;
        }

        public object GetPropertyValue(dynamic obj, string name)
        {
            if (obj == null) return false;
            if (obj.GetType() == typeof(IDictionary<string, object>))
            {
                if( obj.ContainsKey(name))
                {
                    return ((IDictionary<string, object>)obj)[name];
                }
            }
         else   if (obj.GetType() == typeof(ExpandoObject))
            {
                if( ((IDictionary<string, object>)obj).ContainsKey(name))
                {
                   return ((IDictionary<string, object>)obj)[name];
                }
            }
                else if (obj.GetType() == typeof(List<MappingConfigField>)) 
                {

                return GetMatchingValue(obj, name);
                }
            else if (obj.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
            {
                
                if (((Newtonsoft.Json.Linq.JObject) obj).ContainsKey(name))
                {
                    return ((Newtonsoft.Json.Linq.JObject)obj)[name];
                }
            }

            else if (obj.GetType().GetProperty("ClaimsRefId") !=null)  //vini new
            {
                return obj.ClaimsRefId;
            }
            return  null;
        }

        //sbose34 added a parameter of Globals class object
        public static string GetSourceErrorField(Globals Globals)
        {
            return Globals.Metadata.SourceErrorField;
        }

        //sbose34 added a parameter of Globals class object
        public static dynamic CreateOptionSet(Globals Globals)
        {
            dynamic optionset;
            optionset = Globals.ImportToolsOptionset;
            optionset.JobId = Globals.JobId;
            return optionset;
        }

    }
}
