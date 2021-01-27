// <copyright file="CodeRelationshipsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Common;
    using Claims.Models;
    using Claims.UtilitiesAPI.Models;
    using Claims.UtilitiesAPI.Models.CodeRelationship;

    /// <summary>
        /// Helper class for CodeRelationships.
        /// </summary>
    public class CodeRelationshipsHelper
    {
        /// <summary>
        /// Loads CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        /// <param name="sreturnValue">sreturn Value.</param>
        internal void LoadCodeRelationships(CodeRelationships objCodeRelationships, LocalCache objCache, string sreturnValue)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            objCodeRelationships.RelatedLossComponentsList = new List<Codes>();
            XmlDocument xml = new XmlDocument();
            xml.LoadXml(sreturnValue);
            AdaptorResponse adaptorResponse = xml.OuterXml.DeserializeXML<AdaptorResponse>();
            var options = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstComponentsCode").ToList().SelectMany(x => x.Label).ToList();
            var clmTypeCodes = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstClaimType").ToList().SelectMany(x => x.Label).ToList();

            if (!string.IsNullOrEmpty(objCodeRelationships.RelatedLossComponentsIds))
            {
                Codes code;
                string[] sourceCodeArray = objCodeRelationships.RelatedLossComponentsIds.Split(',');
                foreach (string codeId in sourceCodeArray)
                {
                    if (!string.IsNullOrEmpty(codeId.Trim()))
                    {
                        code = new Codes();
                        code.Id = Conversion.ConvertStrToInteger(codeId);
                        code.Desc = options.Any(x => x.Value == code.Id.ToString()) ? options.First(x => x.Value == code.Id.ToString()).Text : "";
                        if (!string.IsNullOrEmpty(code.Desc))
                        {
                            objCodeRelationships.RelatedLossComponentsList.Add(code);
                            objCodeRelationships.RelatedLossComponentsList = objCodeRelationships.RelatedLossComponentsList.OrderBy(x => x.Desc).ToList();
                        }
                    }
                }
            }

            this.RenameControls(objCodeRelationships.RelationshipSubTypeList, objCodeRelationships.RelationshipSubType, ref objCodeRelationships);

            if (!object.ReferenceEquals(objCodeRelationships.ComponentsCodeList, null))
            {
                foreach (Codes code in objCodeRelationships.ComponentsCodeList)
                {
                    objHelper.SetCodeInfo(code, objCache);
                }

                List<Codes> newAvailComponents = new List<Codes>();
                foreach (var x in options)
                {
                    if (!string.IsNullOrEmpty(x.Text))
                    {
                        newAvailComponents.Add(new Codes() { Id = Conversion.ConvertStrToInteger(x.Value), Desc = x.Text });
                    }
                }

                objCodeRelationships.AvailableLossComponentsList = newAvailComponents;
                objCodeRelationships.AvailableLossComponentsList.RemoveAll(x => objCodeRelationships.RelatedLossComponentsList.Any(y => y.Id == x.Id));
                var record = new Dictionary<string, object>();
                record.Add("value", 0);
                record.Add("label", "-- Please Select --");
                objCodeRelationships.ClaimTypeCodeList.Insert(0, record);
                if (!string.IsNullOrEmpty(objCodeRelationships.RemoveComponents))
                {
                    List<int> removeIds = objCodeRelationships.RemoveComponents.Split(',').Select(int.Parse).ToList();
                    foreach (var item in removeIds)
                    {
                        objCodeRelationships.AvailableLossComponentsList.RemoveAll(x => x.Id == item);
                    }
                }
            }
        }

        /// <summary>
        /// PreSave Check for CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships instance.</param>
        internal void PreSaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            objCodeRelationships.RelatedLossComponentsIds = string.Empty;
            foreach (Codes code in objCodeRelationships.RelatedLossComponentsList)
            {
                objCodeRelationships.RelatedLossComponentsIds += code.Id + ",";
            }
        }

        /// <summary>
        /// RenameControls.
        /// </summary>
        /// <param name="relationshipSubTypeList">relationshipSubTypeList.</param>
        /// <param name="relationshipSubType">relationshipSubType.</param>
        /// <param name="objCodeRelationships">objCodeRelationships.</param>
        private void RenameControls(List<Dictionary<string, object>> relationshipSubTypeList, int relationshipSubType, ref CodeRelationships objCodeRelationships)
        {
            string strLabel = string.Empty;
            string mappingTo = string.Empty;
            string mappingWith = string.Empty;
            foreach (var item in relationshipSubTypeList)
            {
                if (item.Values != null && Convert.ToInt32(item.Values.FirstOrDefault()) == relationshipSubType)
                {
                    strLabel = item.Values.LastOrDefault().ToString();
                    break;
                }
            }

            if (!string.IsNullOrEmpty(strLabel))
            {
                switch (strLabel.ToString().ToUpper())
                {
                    case "ROLE COMBINATION EXCLUSION":
                        objCodeRelationships.MappingTo = "Role";
                        objCodeRelationships.MappingWith = "Included Role";
                        break;
                    default:
                        objCodeRelationships.MappingTo = strLabel.Substring(0, strLabel.LastIndexOf("To") - 1);
                        objCodeRelationships.MappingWith = strLabel.Substring(strLabel.LastIndexOf("To") + 3);
                        break;
                }
            }
        }
    }
}
