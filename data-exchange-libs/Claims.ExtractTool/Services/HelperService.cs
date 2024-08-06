using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Claims.ImportExtract.Models;
using Claims.Models;

namespace Claims.ExtractTool.Services
{
    partial class HelperService : IHelperService
    {
        private readonly IAssureClaimsService _claimsService;
        private readonly Globals _globals;
        private readonly LogService LogService;
        private readonly ICommon _common;
        public HelperService(IAssureClaimsService claimsService, LogService logService, Globals globals, ICommon common)
        {
            _claimsService = claimsService;
            _globals = globals;
            LogService = logService;
            _common = common;

        }

        public void DeepCopy(object src, object dest)
        {
            var srcprops = src.GetType().GetProperties();
            foreach (var prop in srcprops)
            {
                var destprop = dest.GetType().GetProperties().FirstOrDefault(x => x.Name == prop.Name);
                if (destprop != null)
                {
                    destprop.SetValue(dest, prop.GetValue(src));
                }
            }
        }

        public object ProcessProfile(Profile profile, JToken token)
        {
            switch (token.Type)
            {
                case JTokenType.String:
                    {
                        return ProcessStringProfile(profile, token.ToString());
                    }
                default:
                    {
                        return null;
                    }
            }
        }

        public string ProcessProfile(Profile profile, string value)
        {
            profile.DataType = string.IsNullOrEmpty(profile.DataType) ? string.Empty : profile.DataType;
            switch (profile.DataType.ToLower())
            {
                case "number":
                    {
                        return ProcessNumberProfile(profile, value);
                    }
                default:
                    {
                        return ProcessStringProfile(profile, value);
                    }
            }
        }

        public string GetPrimaryFieldValue(JObject obj, string primaryFieldHeader)
        {
            var property = obj.Property(ReplaceSpecialCharacterToWords(primaryFieldHeader));
            var value = property == null ? string.Empty : property.Value.ToString();
            return value;
        }

        public string GetPrimaryFieldValue(Dictionary<string, object> obj, string primaryFieldHeader)
        {
            string key = ReplaceSpecialCharacterToWords(primaryFieldHeader);
            return obj.TryGetValue(key, out object Key) ? Convert.ToString(Key) : string.Empty;
        }

        public void AddValidationLogForMissingValues(List<string> missingValues, Dictionary<string, string> PrimaryKeyValues)
        {
            if (missingValues.Count > 0)
            {
                string baseMessage = Globalization.GetString("Claims.Scheduler.ExtractTool.ValidationFailed", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode);
                List<string> LstPrimaryKeyMsg = new List<string>();
                List<string> LstPrimaryValues = new List<string>();
                foreach (KeyValuePair<string, string> primaryValues in PrimaryKeyValues)
                {
                    LstPrimaryKeyMsg.Add(primaryValues.Key + ": " + primaryValues.Value);
                    LstPrimaryValues.Add(primaryValues.Value);
                }

                string PrimaryKeyMsg = string.Join(",", LstPrimaryKeyMsg);
                string CommaSepartedPrimaryKeyValues = string.Join(",", LstPrimaryValues);
                string message = string.Format(baseMessage, PrimaryKeyMsg, GetCommaSeparatedString(missingValues));
                LogService.AddValidationLog(message, CommaSepartedPrimaryKeyValues);

            }
        }

        public void AddCustomLog(Dictionary<string, object> row, string primaryFieldValue)
        {
            string PropertyName = "CustomValidationMessage";
            string message = GetPropertryValueByName(row, PropertyName);
            if (!string.IsNullOrEmpty(message))
            {
                LogService.AddValidationLog(message, primaryFieldValue);
            }
        }

        public void UpdateJsonProperty(JProperty property, object value)
        {
            switch (property.Value.Type)
            {
                case JTokenType.String:
                    {
                        property.Value = (string)value;
                        break;
                    }
            }
        }
        public string GetPropertryValue(JObject objProperty, string PropertyName, Profile profile)
        {
            var property = objProperty.Property(ReplaceSpecialCharacterToWords(PropertyName));
            string value = property == null ? string.Empty : property.Value.ToString();
            if (profile != null && string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(profile.FallBackPropertyName))
            {
                var fallbackProperty = objProperty.Property(ReplaceSpecialCharacterToWords(profile.FallBackPropertyName));
                value = fallbackProperty == null ? string.Empty : fallbackProperty.Value.ToString();
            }
            return value;
        }

        public string GetPropertryValue(Dictionary<string, object> objProperty, DisplayField field, Profile profile)
        {
            string PropertyName = field.Text;
            string Source = string.IsNullOrEmpty(field.Source) ? string.Empty : field.Source;
            switch (Source.ToLower())
            {
                case "optionset.additionalsettings":
                    return GetValueFromOptionSetAddSettingsSource(field.FieldLink, field.ValueFn);
                default:
                    string key = ReplaceSpecialCharacterToWords(PropertyName);
                    var value = objProperty.TryGetValue(key,out object Keys) ? Convert.ToString(Keys) : string.Empty;

                    if (profile != null && string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(profile.FallBackPropertyName))
                    {
                        key = ReplaceSpecialCharacterToWords(profile.FallBackPropertyName);
                        value = objProperty.TryGetValue(key,out object KEYS) ? Convert.ToString(KEYS) : string.Empty;
                    }
                    return value;
            }
        }
        public string GetPropertryValueByName(Dictionary<string, object> row, string PropertyName)
        {
            string PropValue = string.Empty;
            if (row.TryGetValue(PropertyName, out object propertyName))
            {
                PropValue = propertyName.ToString();
            }
            return PropValue;
        }

        public bool IsValidRecord(Dictionary<string, object> row)
        {
            if (string.IsNullOrEmpty(GetPropertryValueByName(row, "IsValidRecord")))
            {
                return true;
            }
            else
            {
                return Convert.ToBoolean(GetPropertryValueByName(row, "IsValidRecord"));
            }
        }

        public string GetValueFromSource(string Source, string FieldLink, string ValueFn, JArray List, dynamic ChildList, Dictionary<string, object> RuleEngineObject)
        {
            Source = string.IsNullOrEmpty(Source) ? string.Empty : Source;
            switch (Source.ToLower())
            {
                case "extractlist":
                    return GetValueFromExtractListSource(FieldLink, ValueFn, List, ChildList);
                case "system":
                    return GetValueFromSystemSource(ValueFn);
                case "optionset.additionalsettings":
                    return GetValueFromOptionSetAddSettingsSource(FieldLink, ValueFn);
                case "ruleengine":
                    return GetValueFromRuleEngineSource(FieldLink, ValueFn, RuleEngineObject);
                default:
                    return string.Empty;
            }
        }

        public string GetValueFromExtractListSource(string FieldLink, string ValueFn, JArray List, dynamic ChildList)
        {
            try
            {
                ValueFn = string.IsNullOrEmpty(ValueFn) ? string.Empty : ValueFn;
                switch (ValueFn.ToLower())
                {
                    case "self":
                        return GetValueFromExtractListForSelf(FieldLink, List);
                    case "sum":
                        return GetValueFromExtractListForSum(FieldLink, List).ToString();
                    case "count":
                        return GetValueFromExtractListForTotalCount(List, ChildList).ToString();
                    case "parentcount":
                        return GetValueFromExtractListForParentCount(List).ToString();
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                string message = string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorFromExtractListSource", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, FieldLink, ValueFn);
                LogService.AddProcessLog(message, (int)LogType.Error);
            }
            return string.Empty;
        }

        public string GetValueFromSystemSource(string ValueFn)
        {
            try
            {
                ValueFn = string.IsNullOrEmpty(ValueFn) ? string.Empty : ValueFn;
                switch (ValueFn.ToLower())
                {
                    case "currentdate":
                        return GetCurrentDate();
                    case "currenttime":
                        return GetCurrentTime();
                    case "totalrows":
                        return (_globals.TotalRows + 1).ToString();
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                string message = string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorFromSystemSource", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, ValueFn);
                LogService.AddProcessLog(message, (int)LogType.Error);
            }
            return string.Empty;
        }

        public string GetValueFromOptionSetAddSettingsSource(string FieldLink, string ValueFn)
        {
            try
            {
                ValueFn = string.IsNullOrEmpty(ValueFn) ? string.Empty : ValueFn;
                switch (ValueFn.ToLower())
                {
                    case "self":
                        return GetValueFromAdditionalSettingsForSelf(FieldLink);
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                string message = string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorFromOptionSetAdditionalSettings", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, FieldLink, ValueFn);
                LogService.AddProcessLog(message, (int)LogType.Error);
            }
            return string.Empty;
        }

        public string GetValueFromRuleEngineSource(string FieldLink, string ValueFn, Dictionary<string, object> RuleEngineObject)
        {
            try
            {
                ValueFn = string.IsNullOrEmpty(ValueFn) ? string.Empty : ValueFn;
                switch (ValueFn.ToLower())
                {
                    case "self":
                        return GetValueFromRuleEngineForSelf(FieldLink, RuleEngineObject);
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                string message = string.Format(Globalization.GetString("Claims.Scheduler.ExtractTool.ErrorFromRuleEngine", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, FieldLink, ValueFn);
                LogService.AddProcessLog(message, (int)LogType.Error);
            }
            return string.Empty;
        }
        public static double GetValueFromExtractListForSum(string FieldLink, JArray List)
        {
            return List.Where(x => x["IsValidRecord"].ToString().ToLower() == bool.TrueString.ToLower()).Sum(x => Convert.ToDouble(x[FieldLink].ToString().Trim()));
        }
        public int GetValueFromExtractListForTotalCount(JArray List, dynamic ChildList)
        {
            int parentCnt = 0;
            int childCnt = 0;
            
            if (List != null && List.Count > 0)
            {
                parentCnt = List.Count(x => x["IsValidRecord"].ToString().ToLower() == bool.TrueString.ToLower());
                if (ChildList != null)
                {
                    foreach (var eachChildList in ChildList)
                    {
                        ExtractRecord childExtractMapping = _globals.CurrentMappingObject.ExtractRecordsDetails.FirstOrDefault(x => x.ExtractIdentifier == eachChildList.Key);
                        JArray _childArr = (JArray)eachChildList.Value;
                        if (childExtractMapping != null && _childArr.Count > 0)
                        {
                            var childRecord = _childArr.Where(x => x["IsValidRecord"].ToString().ToLower() == bool.TrueString.ToLower()).ToList();
                            childCnt = childCnt + childRecord.Count;
                        }
                    }
                }
            }

            return parentCnt + childCnt;
        }
        public string GetHeaderTrailerValuesForRow(HeaderTrailerFields _field, ModificationProfile _profile, JArray _list, dynamic ChildList, Dictionary<string, object> RuleEngineObject)
        {
            Profile profile = null;
            if (_profile.Profiles.ContainsKey(_field.Profile))
            {
                profile = _profile.Profiles[_field.Profile];
            }
            var value = GetValueFromSource(_field.Source, _field.FieldLink, _field.ValueFn, _list, ChildList, RuleEngineObject);
            var pvalue = ProcessProfile(profile, value);
            value = string.IsNullOrEmpty(pvalue) ? value : pvalue;
            return value.ToString();
        }
        public Dictionary<string, object> CallRuleEngineForTrailer(TrailerRecords trailer, JArray List)
        {
            bool ruleEngineSource = false;
            Dictionary<string, object> TrailerObject = new Dictionary<string, object>();
            trailer.TrailerFields.ForEach(field =>
            {

                TrailerObject.Add(field.Key, string.Empty);
                if (!string.IsNullOrEmpty(field.Source) && field.Source.ToLower().Trim() == "ruleengine")
                {
                    ruleEngineSource = true;
                }
            });
            if (ruleEngineSource)
            {
                var ruleEngine = new RuleEngine
                {
                    TrailerObject = TrailerObject,
                    ResultList = List,
                    OptionSet = _globals.OptionSet,
                    Errors = new Dictionary<string, List<string>>()
                };
                var reResponse = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttooltrailermanipulation", HttpMethod.Post, ruleEngine).Result;

                if (reResponse != null && reResponse.TrailerObject != null)
                {
                    JObject json = (JObject)JsonConvert.DeserializeObject(reResponse.TrailerObject.ToString());
                    TrailerObject = new Dictionary<string, object>(json.ToObject<IDictionary<string, object>>(), StringComparer.CurrentCultureIgnoreCase);
                }
            }

            return TrailerObject;
        }
        public Dictionary<string, object> CallRuleEngineForHeader(HeaderRecords header, JArray List)
        {
            Dictionary<string, object> HeaderObject = new Dictionary<string, object>();
            bool ruleEngineSource = false;
            header.HeaderFields.ForEach(field =>
            {

                HeaderObject.Add(field.Key, string.Empty);
                if (!string.IsNullOrEmpty(field.Source) && field.Source.ToLower().Trim() == "ruleengine")
                {
                    ruleEngineSource = true;
                }
            });
            if (ruleEngineSource)
            {
                var ruleEngine = new RuleEngine
                {
                    HeaderObject = HeaderObject,
                    ResultList = List,
                    OptionSet = _globals.OptionSet,
                    Errors = new Dictionary<string, List<string>>()
                };
                var reResponse = _claimsService.CallRiskmasterAPI<RuleEngine>("/extracttoolheadermanipulation", HttpMethod.Post, ruleEngine).Result;

                if (reResponse != null && reResponse.HeaderObject != null)
                {
                    JObject json = (JObject)JsonConvert.DeserializeObject(reResponse.HeaderObject.ToString());
                    HeaderObject = new Dictionary<string, object>(json.ToObject<IDictionary<string, object>>(), StringComparer.CurrentCultureIgnoreCase);
                }
            }
            return HeaderObject;
        }
        public string ProcessHeaderProfile(List<string> _headers, string Text, Profile profile, bool ApplyHeadingProfile)
        {
            Text = ReplaceBlankWithSpace(Text);
            if (ApplyHeadingProfile)
            {
                Text = ProcessHeadingProfile(profile, Text);
            }
            if (_headers != null && _headers.IndexOf(Text) == -1)
            {
                _headers.Add(Text);
            }
            return Text;
        }
        public bool CheckForRequiredField(DisplayField x, string value, List<string> missingValues)
        {
            if (x.IsRequiredField && x.Profile != Globals.IgnoreFieldInExtract && string.IsNullOrEmpty(value))
            {
                missingValues.Add(x.Text);
                return false;
            }
            return true;
        }
        public string GetValueFromAdditionalSettingsForSelf(string FieldLink)
        {
            string value = string.Empty;
            _globals.OptionSet.optionSetExtractRecordsDetails.ForEach(extractRecord =>
            {
                extractRecord.FilterCriteria.ForEach(criteria =>
                {
                    var Setting = criteria.AdditionalSettings.FirstOrDefault(x => x.Key == FieldLink);
                    if (Setting != null)
                    {
                        value = Setting.Value.ToString();
                    }
                });
            });          

            return value;
        }
        public string ReplaceBlankWithSpace(string text)
        {
            return text.Replace("SBLANK", " ");
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns>strRepalceString.</returns>
        public string ReplaceSpecialCharacterToWords(string strReplace)
        {
            if (!string.IsNullOrEmpty(strReplace))
            {
                string strRepalceString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH")
                        .Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD")
                        .Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP")
                        .Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE")
                        .Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace("?", "SQUES").Replace(".", "SDOTS");
                return strRepalceString;
            }
            else
            {
                return string.Empty;
            }
        }

        public string GetCommaSeparatedString(List<string> list)
        {
            StringBuilder commaSeparatedString = new StringBuilder();
            foreach (string value in list)
            {
                if (commaSeparatedString.Length == 0)
                {
                    commaSeparatedString.Append(value);
                }
                else
                {
                    commaSeparatedString.Append(", ");
                    commaSeparatedString.Append(value);
                }
            }
            return commaSeparatedString.ToString();
        }
        public void DeepCopyJObjects(Dictionary<string, object> srcObj, JObject destObj)
        {
            foreach (var destKey in ((IEnumerable<KeyValuePair<string, JToken>>)destObj).Select(destKey => destKey.Key))
            {
                var srcKey = srcObj.FirstOrDefault(x => x.Key.ToLower() == destKey.ToLower());
                if (!string.IsNullOrEmpty(srcKey.Key))
                {
                    destObj[destKey] = Convert.ToString(srcKey.Value);
                }
            }
        }
        public void ShouldAddRow(List<string> missingValues, ref bool addRow, bool isValidRecord)
        {
            if (missingValues.Count > 0 || !isValidRecord)
            {
                addRow = false;
            }
        }
        private string ProcessStringProfile(Profile profile, string value)
        {
            if (profile.IgnoreInExtract)
                return string.Empty;
            StringBuilder sb = new StringBuilder();

            value = ProcessReplaceString(profile, value);
            value = ProcessWrapWithConditionalString(profile,value);
            value = ProcessShortCodeProfile(profile, value);
            value = ProcessCodeDescProfile(profile, value);
            value = ProcessDeptAbbrivationProfile(profile, value);
            value = ProcessDefaultValue(profile, value);
            value = ProcessDateFormat(profile, value);
            value = ProcessDateTimeFormat(profile, value);
            value = ProcessUpperString(profile, value);

            sb.Append(value);

            if (profile.Length == sb.Length)
            {
                return ProcessWrapStringCharacter(profile, sb.ToString());
            }

            if (sb.Length < profile.Length && profile.Position != null)
            {
                while (sb.Length != profile.Length)
                {
                    if (profile.Position.ToLower() == "prepend")
                    {
                        sb.Insert(0, profile.CharToAppend);
                    }
                    else
                    {
                        sb.Append(profile.CharToAppend);
                    }
                }

                return ProcessWrapStringCharacter(profile, sb.ToString());
            }
            else if (profile.Length > 0 && sb.Length > profile.Length)
            {
                int StartIndex = 0;
                if (profile.LeftTrim)
                {
                    StartIndex = sb.Length - profile.Length;
                }
                string result = sb.ToString().Substring(StartIndex, profile.Length);
                return ProcessWrapStringCharacter(profile, result);
            }
            else
            {
                return ProcessWrapStringCharacter(profile, sb.ToString());
            }
        }
        private string ProcessHeadingProfile(Profile profile, string value)
        {
            if (profile.IgnoreInExtract)
                return string.Empty;
            StringBuilder sb = new StringBuilder();

            value = ProcessReplaceString(profile, value);
            sb.Append(value);

            if (profile.Length == sb.Length)
            {
                return ProcessWrapStringCharacter(profile, sb.ToString());
            }

            if (sb.Length < profile.Length && profile.Position != null)
            {
                while (sb.Length != profile.Length)
                {
                    if (profile.Position.ToLower() == "prepend")
                    {
                        sb.Insert(0, profile.CharToAppend);
                    }
                    else
                    {
                        sb.Append(profile.CharToAppend);
                    }
                }

                return ProcessWrapStringCharacter(profile, sb.ToString());
            }
            else if (sb.Length > profile.Length)
            {
                int StartIndex = 0;
                if (profile.LeftTrim)
                {
                    StartIndex = sb.Length - profile.Length;
                }
                string result = sb.ToString().Substring(StartIndex, profile.Length);
                return ProcessWrapStringCharacter(profile, result);
            }
            else
            {
                return ProcessWrapStringCharacter(profile, sb.ToString());
            }
        }
        private static string ProcessDeptAbbrivationProfile(Profile profile, string value)
        {
            if (profile.DeptAbbrivationOnly)
            {
                string[] arr = value.Split("-");
                if (arr.Length == 2)
                {
                    return arr[0].Trim();
                }
                else if (arr.Length > 2)
                {
                    string abbr = string.Empty;
                    for (int i = 0; i < arr.Length - 1; i++)
                    {
                        abbr = string.IsNullOrEmpty(abbr) ? arr[i] : abbr + "-" + arr[i];
                    }
                    value = abbr;
                }
            }
            return value;
        }
        private static string ProcessShortCodeProfile(Profile profile, string value)
        {
            if (profile.DisplayShortcodeOnly)
            {
                string[] arr = value.Split("-");
                if (arr.Length >= 1)
                {
                    return arr[0].Trim();
                }
            }
            return value;
        }

        private static string ProcessUpperString(Profile profile, string value)
        {
            if (profile.DisplayUpperChar && !string.IsNullOrEmpty(value))
            {
                return value.ToUpper();
            }
            return value;
        }

        private static string ProcessCodeDescProfile(Profile profile, string value)
        {
            if (profile.DisplayCodeDescOnly && !string.IsNullOrEmpty(value))
            {
                string[] arr = value.Split("-");
                if (arr.Length >= 1)
                {
                    return arr[1].Trim();
                }
            }
            return value;
        }

        private static string ProcessReplaceString(Profile profile, string value)
        {
            if (profile.Replace != null)
            {
                profile.Replace.ForEach(r =>
                {
                    if (!string.IsNullOrEmpty(r.ReplaceWhat) && r.ReplaceWith != null)
                    {
                        value = value.Replace(r.ReplaceWhat, r.ReplaceWith);
                    }
                });
            }
            return value;
        }
        private static string ProcessWrapWithConditionalString(Profile profile, string value)
        {
            if (profile.WrapWithCondition != null)
            {

                profile.WrapWithCondition.ForEach(w =>
                {
                    if (!string.IsNullOrEmpty(w.IfFound) && !string.IsNullOrEmpty(w.WrapFormat) && value.Contains(w.IfFound))
                    {
                        value = w.WrapFormat + value + w.WrapFormat;
                    }
                });
            }
            return value;
        }

        private static string ProcessDefaultValue(Profile profile, string value)
        {
            if (!string.IsNullOrEmpty(profile.DefaultValue) && string.IsNullOrEmpty(value))
            {
                value = profile.DefaultValue;
            }
            return value;
        }

        private string ProcessNumberProfile(Profile profile, string value)
        {
            value = ProcessDecimalProfile(profile, value);
            value = ModifyNumberValue(profile, value);
            value = ProcessStringProfile(profile, value);
            return value;
        }

        private string ProcessDecimalProfile(Profile profile, string value)
        {
            int Length = string.IsNullOrEmpty(profile.Length.ToString()) ? 0 : profile.Length;
            int WholeNumberLength = string.IsNullOrEmpty(profile.WholeNumberLength.ToString()) ? 0 : profile.WholeNumberLength;
            int FractionLength = string.IsNullOrEmpty(profile.FractionLength.ToString()) ? 0 : profile.FractionLength;
            string returnVal = value;

            if (Length > 0 && WholeNumberLength > 0 && FractionLength > 0 && !string.IsNullOrEmpty(value))
            {
                CalculateValue(profile, WholeNumberLength, FractionLength, value, Length, ref returnVal);

            }
            return returnVal;
        }

        private static string ModifyNumberValue(Profile profile, string value)
        {
            if (profile.MultiplyWith != 0 && !string.IsNullOrEmpty(value))
            {
                value = Convert.ToInt64(Convert.ToDouble(value) * profile.MultiplyWith).ToString();
            }

            return value;
        }

        private void CalculateValue(Profile profile, int WholeNumberLength, int FractionLength, string value, int Length, ref string returnVal)
        {
            int MaxLength = string.IsNullOrEmpty(profile.MaxLength.ToString()) ? 0 : profile.MaxLength;
            string processedFractionNumberValue = string.Empty;
            string processedWholeNumberValue = string.Empty;
            double roundedOffVal;
            if (!string.IsNullOrEmpty(value))
            {
                roundedOffVal = Math.Round(Convert.ToDouble(value), 2);
                value = roundedOffVal.ToString();
            }
            else
            {
                value = string.Empty;
            }

            value = string.IsNullOrEmpty(value) ? string.Empty : value;
            string fractionNumber = string.Empty;
            string wholeNumber = value;

            string[] arr = value.Split(".");
            if (arr.Length > 1)
            {
                wholeNumber = arr[0];
                fractionNumber = arr[1];
            }
            int TotalLength = fractionNumber.Length > 0 ? wholeNumber.Length + fractionNumber.Length : wholeNumber.Length + FractionLength;
            if ((TotalLength > Length || MaxLength > 0 && TotalLength > MaxLength) && !string.IsNullOrEmpty(profile.InvalidNumberFormat))
            {
                returnVal = profile.InvalidNumberFormat;
            }
            else if (WholeNumberLength > 0 && FractionLength > 0)
            {
                Profile newProfile = new Profile();
                DeepCopy(profile, newProfile);
               
                newProfile.Length = WholeNumberLength;
                processedWholeNumberValue = ProcessStringProfile(newProfile, wholeNumber);
              
                newProfile.Length = FractionLength;
                newProfile.Position = "append";
                SetFractionValue(newProfile);
                processedFractionNumberValue = ProcessStringProfile(newProfile, fractionNumber);
                returnVal = processedWholeNumberValue + processedFractionNumberValue;
                if (wholeNumber.StartsWith("-") && profile.DisplayNegativeSign)
                {
                    returnVal= returnVal.Replace("-", "");
                    returnVal = "-" + returnVal;
                }
            }
        }
        private static void SetFractionValue(Profile profile)
        {
            if (profile.CharToAppendForFraction != '\0')
            {
                profile.CharToAppend = profile.CharToAppendForFraction;
            }
        }

        private static string ProcessDateFormat(Profile profile, string value)
        {
            if (!string.IsNullOrEmpty(profile.DateFormat) && !string.IsNullOrEmpty(value) && value != "00000000")
            {
                if (value.Length > 8)//to Process only "yyyyMMdd" formate, excluding time part
                {
                    value = value.Substring(0, 8);
                }
                DateTime dtValue = DateTime.ParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture);
                value = dtValue.ToString(profile.DateFormat, CultureInfo.InvariantCulture);
            }
            return value;
        }

        private static string ProcessDateTimeFormat(Profile profile, string value)
        {
            if (!string.IsNullOrEmpty(profile.DateTimeFormat) && !string.IsNullOrEmpty(value))
            {
                DateTime dtValue = DateTime.ParseExact(value, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                value = dtValue.ToString(profile.DateTimeFormat);
            }
            return value;
        }

        private string ProcessWrapStringCharacter(Profile profile, string value)
        {
            if (!string.IsNullOrEmpty(profile.WrapFormat))
            {
                string OptionSetValue = GetProfilePropertyFromOptionSet("WrapFormat" + _globals.CurrentExportFormat);
                string WrapFormat = string.IsNullOrEmpty(OptionSetValue) ? profile.WrapFormat : OptionSetValue;
                if (WrapFormat.ToUpper() == "NONE")
                {
                    WrapFormat = string.Empty;
                }
                if (!string.IsNullOrEmpty(WrapFormat))
                {
                    value = WrapFormat + value + WrapFormat;
                }
            }
            return value;
        }

        private static string GetCurrentDate()
        {
            return DateTime.Now.ToString("yyyyMMdd");
        }

        private static string GetCurrentTime()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private string GetValueFromExtractListForSelf(string FieldLink, JArray List)
        {
            return Convert.ToString(List.Where(x => Convert.ToString(x["IsValidRecord"]).ToLower() == bool.TrueString.ToLower()).Select(x => x[FieldLink]).FirstOrDefault());
        }

        private static string GetValueFromRuleEngineForSelf(string FieldLink, Dictionary<string, object> RuleEngineObject)
        {
            string value = string.Empty;
            if (RuleEngineObject != null)
            {
                value = RuleEngineObject.TryGetValue(FieldLink, out object fieldLink) ? fieldLink.ToString() : string.Empty;
            }
            return value;
        }

        public void UpdateProfilePropertyFromOptionSet(Profile profile)
        {
            foreach (PropertyInfo prop in profile.GetType().GetProperties())
            {
                string ProfileProp = GetValueFromAdditionalSettingsForSelf(prop.Name);
                if (!string.IsNullOrEmpty(ProfileProp))
                {
                    prop.SetValue(prop.Name, ProfileProp);
                }
            }
        }
        public string GetProfilePropertyFromOptionSet(string ProfilePropertyName)
        {
            return GetValueFromAdditionalSettingsForSelf(ProfilePropertyName);
        }

        public void CreateDiary(Dictionary<string, object> CurrentInputObject)
        {
            List<LookupAssignedUser> users = new List<LookupAssignedUser>();
            bool isValidRecord = Convert.ToBoolean(GetPropertryValueByName(CurrentInputObject, "IsValidRecord"));
            if (!isValidRecord && _globals.OptionSet.DiarySettings != null)
            {
                string AttatchTable = _globals.CurrentMappingObject.ExportToolDiaryDetails.AttatchTable;
                string DiaryName = _globals.CurrentMappingObject.ExportToolDiaryDetails.DiaryName;
                ReplacePropertyWithDynamicValue(ref DiaryName, CurrentInputObject);
                string AttachRecordId = GetPropertryValueByName(CurrentInputObject, _globals.CurrentMappingObject.ExportToolDiaryDetails.AttatchRecordProperty);
                string DiaryNotes = string.Join(", ", LogService.GetValidationLogs(GetUniqueIdentifierValueForValidationLog(CurrentInputObject)));
                string WorkActDesc = _globals.CurrentMappingObject.ExportToolDiaryDetails.WorkActivity;
                string diaryAssignedToProperty = _globals.CurrentMappingObject.ExportToolDiaryDetails.DiaryAssignToProperty;
                AttachRecordId = string.IsNullOrEmpty(AttachRecordId) ? "0" : AttachRecordId;
                string rmUserId;
                rmUserId = GetUserIdForDiary(diaryAssignedToProperty, CurrentInputObject);
                rmUserId = string.IsNullOrEmpty(rmUserId) ? "0" : rmUserId;
                SetDiaryUsers(users, rmUserId);
                if (users.Count > 0)
                {
                    SendDairy(DiaryNotes, AttatchTable, int.Parse(AttachRecordId), DiaryName, WorkActDesc, users);
                }
            }
        }

        private void SetDiaryUsers(List<LookupAssignedUser> users, string rmUserId)
        {
            if (_globals.OptionSet.DiarySettings.SendDiaryCurrentAdj && (rmUserId != "0"))
            {
                List<LookupAssignedUser> adjusers = GetAdjusterUserList(rmUserId);
                if (adjusers != null && adjusers.Count > 0)
                {
                    users.AddRange(adjusers);
                }
            }
            if (_globals.OptionSet.DiarySettings.DiaryNotificationToUser && _globals.OptionSet.DiarySettings.DiaryUser != null && _globals.OptionSet.DiarySettings.DiaryUser.Count > 0)
            {
                List<LookupAssignedUser> additionalusers = GetUserList();
                if (additionalusers != null && additionalusers.Count > 0)
                {
                    users.AddRange(additionalusers);
                }
            }
        }

        private string GetUserIdForDiary(string property, Dictionary<string, object> currentExtractRow)
        {
            string userId = string.Empty;
            string ValueSource = property.Substring(0, property.LastIndexOf("."));            
            string Key = property.Substring(property.LastIndexOf(".") + 1);            
            switch (ValueSource.ToLower())
            {
                case "optionset.additionalsettings":
                    userId = GetValueFromAdditionalSettingsForSelf(Key);
                    break;
                case "extractlist":
                    userId = GetPropertryValueByName(currentExtractRow, Key);
                    break;
                case "globals":
                    userId = _globals.UserId;
                    break;
            }
            return userId;
        }
        private void SendDairy(string sdiarynotes, string table, int recordId, string entryName, string WorkActDesc, List<LookupAssignedUser> users)
        {
            SysExData sysExData = new SysExData
            {
                AttachTable = table,
                AttachRecordid = recordId,
            };
            sysExData.AssignedUserList = users;
            sysExData.ActivityList = new List<LookupValue>();
            LookupValue lookupWorkActivity = new LookupValue();

            lookupWorkActivity.Id = "0";
            lookupWorkActivity.Desc = WorkActDesc;
            sysExData.ActivityList.Add(lookupWorkActivity);
            sysExData.CalledBy = "creatediary";

            WpaDiaryEntry wpaDiaryEntry = new WpaDiaryEntry
            {
                EntryName = entryName,
                EntryNotes = sdiarynotes,
                CreateDate = DateTime.Now.ToShortDateString(),
                CompleteDate = DateTime.Now.ToShortDateString(),
                CompleteTime = DateTime.Now.ToShortTimeString(),
                Priority = 1,
                StatusOpen = true,
                AutoConfirm = false,
                AssigningUser = _globals.OptionSet.Module + " " + "Extract Tool",
                IsAttached = true,
                AttachTable = table,
                AttachRecordid = recordId,
                Regarding = _globals.OptionSet.Module.Replace("-", " ") + " " + " Extract Tool job",
                TeTracked = false,
                AttFormCode = 0,
                AttSecRecId = 0,
                AttParentCode = 0,
                DiaryVoid = false,
                DiaryDeleted = false,
                AttFormScrty = 0,
                AutoId = 0,
                RouteFlag = false,
                NotifyFlag = false,
                sysExData = sysExData

            };
            string sURL = "DiaryEntry/diaryrecord";
            _common.CallAPI(sURL, "POST", wpaDiaryEntry);
        }

        public void ReplacePropertyWithDynamicValue(ref string str, Dictionary<string, object> CurrentInputObject)
        {
            Regex regex = MyRegex();
            var matches = regex.Matches(str);
            foreach (Match mt in matches)
            {
                str = str.Replace(mt.Value, GetPropertryValueByName(CurrentInputObject, mt.Groups[1].Value));
            }
        }

        public void ReplacePropertyWithDynamicValue(ref string StringToReplace)
        {
            Regex regex = MyRegex();
            var matches = regex.Matches(StringToReplace);
            foreach (Match mt in matches)
            {
                string ValueSource = mt.Value.ToLower().Substring(0, mt.Value.LastIndexOf("."));
                ValueSource = ValueSource.Replace("{", "");
                ValueSource = ValueSource.Replace("}", "");
                string Key = mt.Value.Substring(mt.Value.LastIndexOf(".") + 1);
                Key = Key.Replace("{", "");
                Key = Key.Replace("}", "");
                switch (ValueSource)
                {
                    case "optionset.additionalsettings":
                        StringToReplace = StringToReplace.Replace(mt.Value, GetValueFromAdditionalSettingsForSelf(Key));
                        break;
                }
            }
        }

        public string GetUniqueIdentifierValueForValidationLog(Dictionary<string, object> CurrentInputObject)
        {
            List<string> lstPrimaryFieldValues = new List<string>();
            string CommaSepartedPrimaryKeyValues = string.Empty;
            foreach (string primarykey in _globals.CurrentMappingObject.PrimaryFields)
            {
                lstPrimaryFieldValues.Add(GetPrimaryFieldValue(CurrentInputObject, primarykey));
                CommaSepartedPrimaryKeyValues = string.Join(",", lstPrimaryFieldValues);
            }
            return CommaSepartedPrimaryKeyValues;
        }
        
        [GeneratedRegex("{(.*?)}")]
        private static partial Regex MyRegex();

        private  List<LookupAssignedUser> GetUserList()
        {
            List<LookupAssignedUser> AssignedUserList = new List<LookupAssignedUser>();
            foreach (UserGroup user in _globals.OptionSet.DiarySettings.DiaryUser)
            {
                LookupAssignedUser objuser = new LookupAssignedUser();
                if (user.Type == "user")
                {
                    objuser.UserID = user.Id.ToString();
                    objuser.Type = "U";
                }
                else
                {
                    objuser.GroupID = user.Id.ToString();
                    objuser.Type = "G";
                }

                AssignedUserList.Add(objuser);
            }
            return AssignedUserList;
        }

        private static List<LookupAssignedUser> GetAdjusterUserList(string AssignedUserId)
        {
            List<LookupAssignedUser> AssignedUserList = new List<LookupAssignedUser>();
            LookupAssignedUser objuser = new LookupAssignedUser();
            objuser.UserID = AssignedUserId;
            objuser.Type = "U";
            AssignedUserList.Add(objuser);

            return AssignedUserList;
        }

        private static int GetValueFromExtractListForParentCount(JArray List)
        {
            int parentCnt = 0;
            if (List != null && List.Count > 0)
            {
                parentCnt = List.Count(x => x["IsValidRecord"].ToString().Equals(bool.TrueString, StringComparison.CurrentCultureIgnoreCase));
            }

            return parentCnt;
        }

        public void ExtractRecordsDetailsProcessLogs(JArray List)
        {
            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.RecordsProcessed", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + List.Count, (int)LogType.Information);

            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.RecordsFailed", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + List.Count(item => item["IsValidRecord"].ToString().Equals(bool.FalseString, StringComparison.CurrentCultureIgnoreCase)), (int)LogType.Information);

            LogService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.RecordsExtracted", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + List.Count(item => item["IsValidRecord"].ToString().Equals(bool.TrueString, StringComparison.CurrentCultureIgnoreCase)), (int)LogType.Information);
        }
    }

}
