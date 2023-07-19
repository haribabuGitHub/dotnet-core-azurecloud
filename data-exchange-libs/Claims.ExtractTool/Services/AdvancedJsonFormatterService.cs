using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace Claims.ExtractTool.Services
{

    class AdvancedJsonFormatterService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly ModificationProfile _profile;
        private readonly List<string> _headers = null;
        internal readonly IFileService _fileService;       
        private readonly RootNode _root;
        Dictionary<string, object> currentSearchResultRow;
        readonly IDictionary<string, dynamic> JData;
        DisplayField  currentDisplayField;
        private readonly Globals _globals;
        public AdvancedJsonFormatterService(Mapping mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, RootNode root, Globals globals)
        {
            JData = new ExpandoObject();
            _mapping = mapping;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;
            _headers = new List<string>();
            _root = root;
            _globals = globals;
        }

        public void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord, ExtractRecord ExtractRecordMapping)
        {
            currentSearchResultRow = obj;
            List<string> missingValues = new List<string>();
            bool addRow = this.GenerateRowForExtract(obj, missingValues, JData, ExtractRecordMapping);
            addRow = addRow && IsValidRecord;
            IsValidRecord = addRow;
        }

        public bool GenerateRowForExtract(Dictionary<string, object> obj, List<string> missingValues, IDictionary<string, dynamic> RowObj, ExtractRecord ExtractRecordMapping)
        {
            bool addRow = true;
            bool addValue = true;
            bool isValidRecord = true;
            ExtractRecordMapping.DisplayFields.ForEach(x =>
            {
                currentDisplayField = x;
                addValue = true;
                Profile profile = null;
                var value = "";
                                
                profile = GetProfileAndPropertyValue(x, obj, ref value);
                addRow = _helper.CheckForRequiredField(x, value, missingValues);

                addValue = ShouldAddValue(addRow, profile, ref value);
                
                if (addValue && addRow)
                {
                    string HeaderText = GetHeaderText(x, profile);
                    
                    if (string.IsNullOrEmpty(x.ParentProperty))
                    {
                        if (!RowObj.ContainsKey(HeaderText))
                        {
                            (RowObj).Add(HeaderText, value);
                        }
                    }
                    else
                    {
                        this.AddChildProperty(RowObj as ExpandoObject, x.JsonPropertyName, x.ParentProperty, value, x.IsList, -1);
                    }

                    _headers.Add(HeaderText);
                }
            });
            isValidRecord = _helper.IsValidRecord(obj);
            _helper.ShouldAddRow(missingValues, ref addRow, isValidRecord);

            return addRow;
        }

        private void GetChildProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, int NodeDepth)//, bool isParentList)
        {
            if (sparentPropertyName.Contains('.'))
            {
                NodeDepth++;
                if (sparentPropertyName.Split('.').Length > 1)
                {
                    string stempPropertyName = sparentPropertyName.Substring(sparentPropertyName.IndexOf('.') + 1);
                    dynamic tempexpando = new ExpandoObject();
                    bool bproperExists = false;

                    if (expandoDict.ContainsKey(sparentPropertyName.Split('.')[0]))
                    {
                        bproperExists = true;
                        tempexpando = GetParentExpandoObject(expandoDict, NodeDepth, sparentPropertyName);                        
                    }
                    AddChildProperty(tempexpando, propertyName, stempPropertyName, propertyValue, islist, NodeDepth);
                    if (!bproperExists)
                    {
                        AddParentToExpando(tempexpando, sparentPropertyName, NodeDepth, expandoDict);                        
                    }
                }
            }
            else
            {
                NodeDepth++;
                AddToExpandolist(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, NodeDepth);
            }
        }

        /// <summary>
        /// Add Child property to object 
        /// </summary>        
        private void AddChildProperty(ExpandoObject expando, string propertyName, string sparentPropertyName, object propertyValue, bool islist, int NodeDepth)//, bool isParentList)
        {
            var expandoDict = expando as IDictionary<string, object>;
            GetChildProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, NodeDepth);
        }

        private void AddToExpandolist(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, int NodeDepth)//, bool isParentList)
        {
            if (Convert.ToBoolean(islist))
            {
                List<dynamic> objList;
                if (expandoDict.TryGetValue(sparentPropertyName, out object parentPropertyName))
                {
                    List<dynamic> objlistDic = parentPropertyName as List<dynamic>;
                    objlistDic.Add(propertyValue);
                }
                else
                {
                    if (!string.IsNullOrEmpty(propertyName))
                    {
                        objList = new List<dynamic>();
                        objList.Add(propertyValue);
                        expandoDict.Add(sparentPropertyName, objList);
                    }
                    else
                        expandoDict.Add(sparentPropertyName, propertyValue);
                }
            }
            else
            {
                CheckForParentProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, NodeDepth);
            }
        }

        private void CheckForParentProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, int NodeDepth)//, bool isParentList)
        {
            if (!string.IsNullOrEmpty(sparentPropertyName))
            {

                if (expandoDict.ContainsKey(sparentPropertyName))
                {
                    CheckParentAndAddToFinalExpando(expandoDict, propertyName, propertyValue, islist, sparentPropertyName, NodeDepth);
                }
                else
                {
                    CheckParentAndAddToFinalExpando(expandoDict, propertyName, propertyValue, sparentPropertyName, NodeDepth);                    
                }
            }
            else
            {
                if (expandoDict.ContainsKey(propertyName))
                    expandoDict[propertyName] = propertyValue;
                else
                    expandoDict.Add(propertyName, propertyValue);
            }
        }

        private IDictionary<string, object> GetNodeFromList(IDictionary<string, object> expandoDict, string nodeName, JsonConfigDetails parentConfig)
        {
            dynamic tmpexpando = null;

            if (expandoDict.TryGetValue(nodeName ,out object NodeName))
            {
                List<dynamic> list = (List<dynamic>)NodeName;

                string uniqueRowIdentifierSearchProp = parentConfig.ArrayRowIdentifierProperties[0].SearchPropertyName;
                
                string uniqueRowIdentifierJsonProp = parentConfig.ArrayRowIdentifierProperties[0].JsonPropertyName;
                if (string.IsNullOrEmpty(uniqueRowIdentifierJsonProp))
                {
                    uniqueRowIdentifierJsonProp = uniqueRowIdentifierSearchProp;
                }
                else
                {
                    uniqueRowIdentifierJsonProp = parentConfig.ArrayRowIdentifierProperties[0].JsonPropertyName;
                }

                foreach (dynamic obj in list)
                {
                    string valueFromExpando = GetValueFromList(obj as ExpandoObject, uniqueRowIdentifierJsonProp); //get value from Expando
                    string valueFromSearchRow = currentSearchResultRow.TryGetValue(uniqueRowIdentifierSearchProp, out object UniqueRowIdentifierSearchProp) ? UniqueRowIdentifierSearchProp.ToString() : string.Empty;
                    
                    if (valueFromExpando == valueFromSearchRow)
                    {
                        tmpexpando = obj;
                        break;
                    }
                }
            }

            return tmpexpando as ExpandoObject;
        }

        private string GetValueFromList(ExpandoObject obj, string uniqueRowIdentifierPath)
        {
            try
            {
                if (uniqueRowIdentifierPath.Contains('.'))
                {
                    var tempexpandodict = obj as IDictionary<string, object>;
                    string currentKey = uniqueRowIdentifierPath.Split(".")[0];
                    string stempPropertyName = uniqueRowIdentifierPath.Substring(uniqueRowIdentifierPath.IndexOf('.') + 1);
                    if (tempexpandodict.TryGetValue(currentKey, out object Currentkey))
                    {
                        return GetValueFromList(Currentkey as ExpandoObject, stempPropertyName);
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    var dobj = obj as IDictionary<string, object>;
                    if (dobj.TryGetValue(uniqueRowIdentifierPath, out object UniqueRowIdentifierPath))
                    {
                        return UniqueRowIdentifierPath.ToString();
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        //        private bool IsParentList(string NodeName, string ParentNode)
        private bool IsParentList(string NodeName, int NodeDepth)
        {
            JsonConfigDetails parentNode = GetParentConfig(NodeName, NodeDepth);
            if (parentNode != null)
                return parentNode.IsList;
            else
                return false;
            
        }        

        public JsonConfigDetails GetParentConfig(string NodeName, int NodeDepth)
        {
            List<JsonConfigDetails> Children = _root.RootChildren;
            List<JsonConfigDetails> objChildren = Children.Where(x => x.Parent == "rootnode").ToList();
            return GetParent(NodeName, NodeDepth, "rootnode", 0, objChildren);
        }
        public JsonConfigDetails GetParent(string NodeName, int NodeDepth, string ParentNode, int currentNodeDepth, List<JsonConfigDetails> Children)
        {
            List<JsonConfigDetails> objChildren = new List<JsonConfigDetails>();
            JsonConfigDetails nodefound = null;
            string stemParentNode = string.Empty;

            //double check for not getting into infinite recurssion
            if (currentNodeDepth > currentDisplayField.ParentProperty.Split(".").Length)
            {                
                return nodefound;
            }

            if (NodeDepth == currentNodeDepth)
            {
                nodefound = Children.FirstOrDefault(x => x.NodeName.ToLower() == NodeName.ToLower());
            }
            else
            {
                if (ParentNode == "rootnode")
                {
                    ParentNode = currentDisplayField.ParentProperty;
                }
                if (ParentNode.Contains('.') && ParentNode.Split(".").Length > 1)
                {
                    stemParentNode = ParentNode.Substring(ParentNode.IndexOf('.') + 1);
                    ParentNode = ParentNode.Split(".")[0];
                    var childObjs = Children.FirstOrDefault(x => x.NodeName.ToLower() == ParentNode.ToLower());
                    if (childObjs != null)
                    {
                        objChildren = childObjs.Children;
                    }
                    currentNodeDepth++;
                    nodefound = GetParent(NodeName, NodeDepth, stemParentNode, currentNodeDepth, objChildren);
                }
                
            }
            return nodefound;
        }

        public void WriteDocument(ExportDetails exportDetails)
        {
            string content = JsonConvert.SerializeObject(JData);
            if (_globals.IsAPIExport)
            {
                if (_globals.APIResponse.TryGetValue(_globals.Module, out ExtractToolResponse globalsModule))
                {
                    globalsModule.Response = content;
                }
                else
                {
                    ExtractToolResponse modelresponse = new ExtractToolResponse();
                    modelresponse.Response = content;
                    _globals.APIResponse.Add(_globals.Module, modelresponse);
                }
            }
            else
            {
                _fileService.WriteFile(content, exportDetails);
            }
        }

        public void FormatTrailer(JArray List, dynamic ChildList, bool IsGroupTrailor)
        {
            // Implementation not required
        }

        public void FormatHeader(JArray List, dynamic ChildList, bool IsGroupHeader)
        {
            // Implementation not required
        }       

        public void MergeAllStrings()
        {
            // Implementation not required
        }

        public void MergeStaticHeadersWithGroupedData()
        {
            // Implementation not required
        }

        public void MergeStaticTrailorsWithGroupedData()
        {
            // Implementation not required
        }

        private Profile GetProfileAndPropertyValue(DisplayField x, Dictionary<string, object> obj, ref string value)
        {
            Profile profile = new Profile();
            if (string.IsNullOrEmpty(x.Profile))
            {
                profile = new Profile();
                value = _helper.GetPropertryValue(obj, x, profile);
                profile.Length = value.Length;
            }
            else if (_profile.Profiles.ContainsKey(x.Profile))
            {
                profile = _profile.Profiles[x.Profile];
                value = _helper.GetPropertryValue(obj, x, profile);
            }
            return profile;
        }

        private string GetHeaderText(DisplayField x, Profile profile)
        {
            string HeaderText = string.Empty;
            if (_mapping.ApplyHeadingProfile)
            {
                HeaderText = _helper.ProcessHeaderProfile(_headers, x.Text, profile, _mapping.ApplyHeadingProfile);
            }
            else
            {
                HeaderText = _helper.ReplaceBlankWithSpace(x.Text);
            }
            return HeaderText;
        }

        private bool ShouldAddValue(bool addRow, Profile profile, ref string value)
        {
            bool addValue = true;
            if (addRow && profile != null)
            {
                addValue = !profile.IgnoreInExtract;
                var pvalue = _helper.ProcessProfile(profile, value);
                value = string.IsNullOrEmpty(pvalue) ? value : pvalue;
            }
            return addValue;
        }

        private ExpandoObject GetParentExpandoObject(IDictionary<string, object> expandoDict, int NodeDepth, string sparentPropertyName)
        {
            dynamic tempexpando;
            JsonConfigDetails parentConfig = GetParentConfig(sparentPropertyName.Split('.')[0], NodeDepth);
            if (parentConfig.IsList)
            {
                List<dynamic> tempList = (List<dynamic>)expandoDict[sparentPropertyName.Split('.')[0]];
                try
                {
                    tempexpando = GetNodeFromList( expandoDict, sparentPropertyName.Split('.')[0], parentConfig);
                    if (tempexpando == null)
                    {
                        tempexpando = new ExpandoObject();
                        tempList.Add(tempexpando);
                    }

                }
                catch (Exception)
                {
                    tempexpando = tempList[0];
                }
            }
            else
            {
                tempexpando = expandoDict[sparentPropertyName.Split('.')[0]];
            }
            return tempexpando;
        }

        private void AddParentToExpando(ExpandoObject tempexpando, string sparentPropertyName, int NodeDepth, IDictionary<string, object> expandoDict)
        {
            bool isParList = this.IsParentList(sparentPropertyName.Split('.')[0], NodeDepth);

            if (isParList)
            {
                List<dynamic> objList = new List<dynamic>();
                objList.Add(tempexpando);
                expandoDict.Add(sparentPropertyName.Split('.')[0], objList);
            }
            else
            {
                expandoDict.Add(sparentPropertyName.Split('.')[0], tempexpando);
            }
        }

        private void CheckParentAndAddToFinalExpando(IDictionary<string, object> expandoDict, string propertyName, object propertyValue, bool islist, string sparentPropertyName, int NodeDepth)
        {
            JsonConfigDetails parentConfig = GetParentConfig(sparentPropertyName.Split('.')[0], NodeDepth);
            dynamic tempexpando;
            if (parentConfig.IsList)
            {
                tempexpando = GetNodeFromList(expandoDict, sparentPropertyName.Split('.')[0], parentConfig);
                if (tempexpando == null)
                {
                    List<dynamic> tempList = (List<dynamic>)expandoDict[sparentPropertyName.Split('.')[0]];
                    tempexpando = new ExpandoObject();
                    tempList.Add(tempexpando);
                }

                AddChildProperty(tempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, islist, NodeDepth);
            }
            else
            {
                dynamic objtempexpando = expandoDict[sparentPropertyName];
                AddChildProperty(objtempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, islist, NodeDepth);
            }
        }

        private void CheckParentAndAddToFinalExpando(IDictionary<string, object> expandoDict, string propertyName, object propertyValue, string sparentPropertyName, int NodeDepth)
        {
            dynamic tempexpando = new ExpandoObject();
            var tempexpandodict = tempexpando as IDictionary<string, object>;
            tempexpandodict.Add(propertyName, propertyValue);

            //if (IsParentList(sparentPropertyName, GrandParent))
            if (IsParentList(sparentPropertyName, NodeDepth))
            {
                List<dynamic> objList = new List<dynamic>();
                objList.Add(tempexpando);
                expandoDict.Add(sparentPropertyName, objList);
            }
            else
            {
                expandoDict.Add(sparentPropertyName, tempexpando);
            }
        }        
    }
}
