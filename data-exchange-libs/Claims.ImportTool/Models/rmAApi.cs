using System.Collections.Generic;
using System.Dynamic;

namespace ImportTools.Models
{
    //sbose34 changes the static class to non static
    public class RmAApi
    {
        public RmAApi()
        {

        }
        //sbose34 added a parameter of Globals class object
        public string GetAPIUrl(dynamic inputobject, Globals Globals)
        {
            switch(Globals.ImportType.ToUpper())
            {
                
                case "FUNDS":
                    return "claim" + inputobject.sysExData.claimlob + "/" + inputobject.claimId + "/transaction";
                default:
                    return APIUrl(inputobject, Globals); // sbose34 changes for RMA-99900
            }
        }
        //sbose34 added for API URL Manipulation
        public string APIUrl(dynamic inputobject, Globals Globals)
        {
            if ((((IDictionary<string, object>)inputobject).ContainsKey("parentformName")) && (((IDictionary<string, object>)inputobject).ContainsKey("formId")) && (((IDictionary<string, object>)inputobject).ContainsKey("parentId")))
            {
                string url = Globals.Metadata.sURL.Replace("{formName}", inputobject.parentformName).Replace("{formId}", inputobject.formId).Replace("{parentId}", inputobject.parentId);
                Globals.Metadata.sURL = url;
            }
            else if (((IDictionary<string, object>)inputobject).ContainsKey("rowId"))
            {
                string url = Globals.Metadata.sURL.Replace("{rowId}", inputobject.rowId);
                Globals.Metadata.sURL = url;
            }

            return Globals.Metadata.sURL;
        }
        //sbose34 added for HTTP Method Identification
        public string HTTPMethods(dynamic inputobject, Globals Globals)
        {
            //sbose34 changes for RMA-100680-start

            if ((((IDictionary<string, object>)inputobject).ContainsKey("httpMethod")) && (Globals.Metadata.HTTPMethods == "{HTTPMethod}"))
            {
                Globals.Metadata.HTTPMethods = Globals.Metadata.HTTPMethods.Replace("{HTTPMethod}", inputobject.httpMethod);
            }
            else if (((IDictionary<string, object>)inputobject).ContainsKey("httpMethod"))
            {
                Globals.Metadata.HTTPMethods = inputobject.httpMethod;
            }
            //sbose34 changes for RMA-100680 -end

            return Globals.Metadata.HTTPMethods;
        }
        //sbose34 added for PPY
        public object GetMatchingValue(dynamic obj, string name)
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
        public string GetDisplayErrorField(Globals Globals)
        {
            switch (Globals.ImportType.ToUpper())
            {

                case "FUNDS":
                    return "ctlNumber";
                default:
                    return string.Empty;
            }
        }
        //sbose34 added a parameter of Globals class object
        public string GetSourceErrorField(Globals Globals)
        {
            return Globals.Metadata.SourceErrorField;
        }
        //sbose34 added a parameter of Globals class object
        public string GetKeyPropertyName(Globals Globals)
        {
            switch (Globals.ImportType.ToUpper())
            {
                case "FUNDS":
                    return "ctlNumber";  //vini new
                default:
                    return string.Empty;
            }
        }
        //sbose34 added a parameter of Globals class object
        public dynamic CreateOptionSet(Globals Globals)
        {
            dynamic optionset;
            optionset = Globals.ImportToolsOptionset;
            optionset.JobId = Globals.JobId;
            return optionset;
        }

    }
}
