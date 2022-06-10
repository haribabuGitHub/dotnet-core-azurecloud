using Claims.ExtractTool.Models;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Claims.ExtractTool.Interfaces
{
    public interface IHelperService
    {
        void DeepCopy(object src, object dest);
        object ProcessProfile(Profile profile, JToken token);
        string ProcessProfile(Profile profile, string value);
        void UpdateJsonProperty(JProperty property, object value);
        string GetOutputFileExtension();
        public void AddLog(List<string> missingValues, string primaryFieldHeader, string primaryFieldValue);
        public string GetPrimaryFieldValue(JObject obj, string primaryFieldHeader);
        public string GetPrimaryFieldValue(Dictionary<string, object> obj, string primaryFieldHeader);
        public string GetPropertryValue(JObject objProperty, string PropertyName, Profile profile);        
        public string GetValueFromSource(string Source, string FieldLink, string ValueFn, JArray List, Dictionary<string, object> RuleEngineObject);
        public string GetHeaderTrailerValuesForRow(HeaderTrailerFields _field, ModificationProfile _profile, JArray _list, Dictionary<string,object> RuleEngineObject);
        public bool GenerateRowForExtract(Dictionary<string, object> obj, ModificationProfile _profile, List<string> _headers, List<string> missingValues, List<string> values);
        public Dictionary<string, object> CallRuleEngineForTrailer(TrailerRecords trailer, JArray List);
        public Dictionary<string, object> CallRuleEngineForHeader(HeaderRecords header, JArray List);
        public string GetValueFromAdditionalSettingsForSelf(string FieldLink);
        public string ReplaceSpecialCharacterToWords(string strReplace);
        public string GetCommaSeparatedString(List<string> list);
        public string ReplaceBlankWithSpace(string text);
        public void DeepCopyJObjects(Dictionary<string, object> srcObj, JObject destObj);
    }
}
