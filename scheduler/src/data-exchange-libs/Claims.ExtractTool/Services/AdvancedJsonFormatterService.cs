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
        public AdvancedJsonFormatterService(Mapping mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, RootNode root)
        {
            JData = new ExpandoObject();
            _mapping = mapping;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;
            _headers = new List<string>();
            _root = root;
        }

        public void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord)
        {
            currentSearchResultRow = obj;
            List<string> missingValues = new List<string>();
            bool addRow = this.GenerateRowForExtract(obj, missingValues, JData);
            IsValidRecord = addRow;
        }

        public bool GenerateRowForExtract(Dictionary<string, object> obj, List<string> missingValues, IDictionary<string, dynamic> RowObj)
        {
            bool addRow = true;
            bool addValue = true;
            bool isValidRecord = true;
            _mapping.DisplayFields.ForEach(x =>
            {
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
                        (RowObj).Add(HeaderText, value);
                    }
                    else
                    {
                        this.AddChildProperty(RowObj as ExpandoObject, HeaderText, x.ParentProperty, value, x.IsList, string.Empty);
                    }

                    _headers.Add(HeaderText);
                }
            });
            isValidRecord = _helper.IsValidRecord(obj);
            _helper.ShouldAddRow(missingValues, ref addRow, isValidRecord);

            return addRow;
        }

        private void GetChildProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, string GrandParent)//, bool isParentList)
        {
            if (sparentPropertyName.Contains('.'))
            {
                if (sparentPropertyName.Split('.').Length > 1)
                {
                    string stempPropertyName = sparentPropertyName.Substring(sparentPropertyName.IndexOf('.') + 1);
                    dynamic tempexpando = new ExpandoObject();
                    bool bproperExists = false;

                    if (expandoDict.ContainsKey(sparentPropertyName.Split('.')[0]))
                    {
                        bproperExists = true;
                        tempexpando = GetParentExpandoObject(expandoDict, GrandParent, sparentPropertyName);                        
                    }
                    AddChildProperty(tempexpando, propertyName, stempPropertyName, propertyValue, islist, sparentPropertyName.Split('.')[0]);
                    if (!bproperExists)
                    {
                        AddParentToExpando(tempexpando, sparentPropertyName, GrandParent, expandoDict);                        
                    }
                }
            }
            else
            {
                AddToExpandolist(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, GrandParent);
            }
        }

        /// <summary>
        /// Add Child property to object 
        /// </summary>        
        private void AddChildProperty(ExpandoObject expando, string propertyName, string sparentPropertyName, object propertyValue, bool islist, string GrandParent)//, bool isParentList)
        {
            var expandoDict = expando as IDictionary<string, object>;
            GetChildProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, GrandParent);
        }

        private void AddToExpandolist(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, string GrandParent)//, bool isParentList)
        {
            if (Convert.ToBoolean(islist))
            {
                List<dynamic> objList;
                if (expandoDict.ContainsKey(sparentPropertyName))
                {
                    List<dynamic> objlistDic = expandoDict[sparentPropertyName] as List<dynamic>;
                    objlistDic.Add(propertyName);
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
                CheckForParentProperty(expandoDict, propertyName, sparentPropertyName, propertyValue, islist, GrandParent);
            }
        }

        private void CheckForParentProperty(IDictionary<string, object> expandoDict, string propertyName, string sparentPropertyName, object propertyValue, bool islist, string GrandParent)//, bool isParentList)
        {
            if (!string.IsNullOrEmpty(sparentPropertyName))
            {

                if (expandoDict.ContainsKey(sparentPropertyName))
                {
                    CheckParentAndAddToFinalExpando(expandoDict, propertyName, propertyValue, islist, sparentPropertyName, GrandParent);
                }
                else
                {
                    CheckParentAndAddToFinalExpando(expandoDict, propertyName, propertyValue, sparentPropertyName, GrandParent);                    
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

            if (expandoDict.ContainsKey(nodeName))
            {
                List<dynamic> list = (List<dynamic>)expandoDict[nodeName];
                string uniqueRowIdentifier = parentConfig.ArrayRowIdentifierProperties[0].PropertyName;

                var uniqueRowIdentifierPathQuery = _mapping.DisplayFields.FirstOrDefault(x => x.Text == uniqueRowIdentifier);
                string uniqueRowIdentifierPath = string.Empty;
                if (uniqueRowIdentifierPathQuery != null)
                {
                    uniqueRowIdentifierPath = uniqueRowIdentifierPathQuery.ParentProperty.ToString();
                }

                // remove node name from path                                
                uniqueRowIdentifierPath = uniqueRowIdentifierPath.Substring(uniqueRowIdentifierPath.IndexOf(nodeName) + nodeName.Length);
                if (uniqueRowIdentifierPath.EndsWith("."))
                {
                    uniqueRowIdentifierPath = uniqueRowIdentifierPath.Remove(uniqueRowIdentifierPath.Length - 1);
                }
                if (uniqueRowIdentifierPath.StartsWith("."))
                {
                    uniqueRowIdentifierPath = uniqueRowIdentifierPath.Remove(0, 1);
                }
                if (!string.IsNullOrEmpty(uniqueRowIdentifierPath))
                {
                    uniqueRowIdentifierPath = uniqueRowIdentifierPath + "." + uniqueRowIdentifier;
                }
                else
                {
                    uniqueRowIdentifierPath = uniqueRowIdentifier;
                }

                foreach (dynamic obj in list)
                {
                    string value = GetValueFromList(obj as ExpandoObject, uniqueRowIdentifierPath);
                    if (value == currentSearchResultRow[uniqueRowIdentifier].ToString())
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
                if (uniqueRowIdentifierPath.Contains("."))
                {
                    var tempexpandodict = obj as IDictionary<string, object>;
                    string currentKey = uniqueRowIdentifierPath.Split(".")[0];
                    string stempPropertyName = uniqueRowIdentifierPath.Substring(uniqueRowIdentifierPath.IndexOf('.') + 1);
                    if (tempexpandodict.ContainsKey(currentKey))
                    {
                        return GetValueFromList(tempexpandodict[currentKey] as ExpandoObject, stempPropertyName);
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    var dobj = obj as IDictionary<string, object>;
                    if (dobj.ContainsKey(uniqueRowIdentifierPath))
                    {
                        return dobj[uniqueRowIdentifierPath].ToString();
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

        private bool IsParentList(string NodeName, string ParentNode)
        {
            JsonConfigDetails parentNode = GetParent(NodeName, ParentNode, null);
            if (parentNode != null)
                return parentNode.IsList;
            else
                return false;
        }

        private JsonConfigDetails GetParent(string NodeName, string ParentNode, List<JsonConfigDetails> Children)
        {            
            List<JsonConfigDetails> objChildren;
            JsonConfigDetails nodefound;

            if (Children == null)
            {
                Children = _root.RootChildren;
                objChildren = Children.Where(x => x.Parent == "rootnode").ToList();
                nodefound = objChildren.FirstOrDefault(x => x.Parent == "rootnode" && x.NodeName == NodeName);
            }
            else
            {
                objChildren = Children.Where(x => x.Parent == ParentNode).ToList();
                nodefound = objChildren.FirstOrDefault(x => x.Parent == ParentNode && x.NodeName == NodeName);
            }
            if (nodefound != null)
            {
                return nodefound;
            }
            else
            {
                return LoopChildrenAndGetParentConfig(objChildren, NodeName);                
            }            
        }

        public void WriteDocument(ExportDetails exportDetails)
        {
            string content = JsonConvert.SerializeObject(JData);
            _fileService.WriteFile(content, exportDetails);
        }

        public void FormatTrailer(JArray List, bool IsGroupTrailor)
        {
            // Implementation not required
        }

        public void FormatHeader(JArray List, bool IsGroupHeader)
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

        private ExpandoObject GetParentExpandoObject(IDictionary<string, object> expandoDict, string GrandParent, string sparentPropertyName)
        {            
            dynamic tempexpando = new ExpandoObject();
            JsonConfigDetails parentConfig = GetParent(sparentPropertyName.Split('.')[0], GrandParent, null);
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

        private void AddParentToExpando(ExpandoObject tempexpando, string sparentPropertyName, string GrandParent, IDictionary<string, object> expandoDict)
        {
            bool isParList = this.IsParentList(sparentPropertyName.Split('.')[0], GrandParent);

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

        private void CheckParentAndAddToFinalExpando(IDictionary<string, object> expandoDict, string propertyName, object propertyValue, bool islist, string sparentPropertyName, string GrandParent)
        {
            JsonConfigDetails parentConfig = GetParent(sparentPropertyName.Split('.')[0], GrandParent, null);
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

                AddChildProperty(tempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, islist, GrandParent);
            }
            else
            {
                dynamic objtempexpando = expandoDict[sparentPropertyName];
                AddChildProperty(objtempexpando as ExpandoObject, propertyName, string.Empty, propertyValue, islist, GrandParent);
            }
        }

        private void CheckParentAndAddToFinalExpando(IDictionary<string, object> expandoDict, string propertyName, object propertyValue, string sparentPropertyName, string GrandParent)
        {
            dynamic tempexpando = new ExpandoObject();
            var tempexpandodict = tempexpando as IDictionary<string, object>;
            tempexpandodict.Add(propertyName, propertyValue);

            if (IsParentList(sparentPropertyName, GrandParent))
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

        private JsonConfigDetails LoopChildrenAndGetParentConfig(List<JsonConfigDetails> objChildren, string NodeName)
        {
            JsonConfigDetails Jconfig;
            foreach (JsonConfigDetails child in objChildren)
            {
                if (child.HasChildren)
                {
                    Jconfig = GetParent(NodeName, child.NodeName, child.Children);
                    if (Jconfig != null)
                    {
                        return Jconfig;
                    }
                }
            }
            return null;
        }

    }
}
