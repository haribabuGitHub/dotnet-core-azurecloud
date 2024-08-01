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
        public void AddValidationLogForMissingValues(List<string> missingValues, Dictionary<string, string> PrimaryKeyValues);

        public string GetPrimaryFieldValue(JObject obj, string primaryFieldHeader);
        public string GetPrimaryFieldValue(Dictionary<string, object> obj, string primaryFieldHeader);
        public string GetPropertryValue(JObject objProperty, string PropertyName, Profile profile);
        public string GetPropertryValue(Dictionary<string, object> objProperty, DisplayField field, Profile profile);
        public string GetValueFromSource(string Source, string FieldLink, string ValueFn, JArray List, dynamic ChildList, Dictionary<string, object> RuleEngineObject);
        public string GetHeaderTrailerValuesForRow(HeaderTrailerFields _field, ModificationProfile _profile, JArray _list, dynamic ChildList, Dictionary<string,object> RuleEngineObject);
        public Dictionary<string, object> CallRuleEngineForTrailer(TrailerRecords trailer, JArray List);
        public Dictionary<string, object> CallRuleEngineForHeader(HeaderRecords header, JArray List);
        public string GetValueFromAdditionalSettingsForSelf(string FieldLink);
        public string ReplaceSpecialCharacterToWords(string strReplace);
        public string GetCommaSeparatedString(List<string> list);
        public string ReplaceBlankWithSpace(string text);
        public void DeepCopyJObjects(Dictionary<string, object> srcObj, JObject destObj);
        public bool CheckForRequiredField(DisplayField x, string value, List<string> missingValues);
        public string ProcessHeaderProfile(List<string> _headers, string Text, Profile profile, bool ApplyHeadingProfile);
        public string GetPropertryValueByName(Dictionary<string, object> row, string PropertyName);
        public void AddCustomLog(Dictionary<string, object> row, string primaryFieldValue);
        void ShouldAddRow(List<string> missingValues, ref bool addRow, bool isValidRecord);
        bool IsValidRecord(Dictionary<string, object> row);
        public void CreateDiary(Dictionary<string, object> CurrentInputObject);
        public void ReplacePropertyWithDynamicValue(ref string StringToReplace);
        public void ExtractRecordsDetailsProcessLogs(JArray List);
    }
}
