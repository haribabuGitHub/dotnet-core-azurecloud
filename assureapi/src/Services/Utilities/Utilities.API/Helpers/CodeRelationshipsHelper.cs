// <copyright file="CodeRelationshipsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Application.Models.CodeRelationship;

    /// <summary>
        /// Helper class for CodeRelationships.
        /// </summary>
    public static class CodeRelationshipsHelper
    {
        /// <summary>
        /// RemovePIMenuConfiguration from Riskmaster.
        /// </summary>
        /// <param name="sreturnValue">Input xml string.</param>
        /// <param name="clientId">The clientId.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="request">The Request.</param>
        /// <returns>Nothing.</returns>
        internal static async Task ClearPICache(string sreturnValue, int clientId, IConfiguration configKeys, HttpRequest request)
        {
            XmlDocument doc = new ();
            doc.LoadXml(sreturnValue);
            if (doc.SelectSingleNode("//control[@name='ClearPICache']") != null && Conversion.ConvertStrToBool(doc.SelectSingleNode("//control[@name='ClearPICache']").InnerText))
            {
                using HttpClient client = new ();
                string uri = configKeys.GetValue<string>("BaseUrl") + "RiskmasterAPI/menuconfiguration/configurations/personinvolved";
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", request.Headers["Authorization"].ToString());
                client.DefaultRequestHeaders.Add("ClientId", RMCryptography.EncryptString(clientId.ToString()));
                _ = await client.DeleteAsync(uri);
            }
        }

        /// <summary>
        /// PreSave Check for CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships instance.</param>
        internal static void PreSaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            objCodeRelationships.RelatedLossComponentsIds = string.Empty;
            StringBuilder strBuild = new ();
            foreach (Codes code in objCodeRelationships.RelatedLossComponentsList)
            {
                strBuild.Append($"{code.Id},");
            }

            objCodeRelationships.RelatedLossComponentsIds = strBuild.ToString();
        }

        /// <summary>
        /// SetCodeRelationInput.
        /// </summary>
        /// <param name="objCodeRelationships">objCodeRelationships.</param>
        /// <returns>objCodeRelationshipsInput.</returns>
        internal static CodeRelationships SetCodeRelationInput(CodeRelationships objCodeRelationships)
        {
            var objCodeRelationshipsInput = new CodeRelationships()
            {
                RelationshipType = objCodeRelationships.RelationshipType,
                RelationshipSubType = objCodeRelationships.RelationshipSubType,
                SelectedClaimTypeCode = objCodeRelationships.SelectedClaimTypeCode,
            };
            return objCodeRelationshipsInput;
        }

        /// <summary>
        /// Loads CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        /// <param name="sreturnValue">sreturn Value.</param>
        internal static void LoadCodeRelationships(CodeRelationships objCodeRelationships, LocalCache objCache, string sreturnValue)
        {
            UtilitiesHelper objHelper = new ();
            objCodeRelationships.RelatedLossComponentsList = new List<Codes>();
            XmlDocument xml = new ();
            xml.LoadXml(sreturnValue);
            AdaptorResponse adaptorResponse = xml.OuterXml.DeserializeXML<AdaptorResponse>();
            var options = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstComponentsCode").SelectMany(x => x.Label).ToList();
            var clmTypeCodes = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstClaimType").SelectMany(x => x.Label).OrderBy(x => x.Text).ToList();

            AddRelatedLossComponentsList(objCodeRelationships.RelatedLossComponentsIds, options, ref objCodeRelationships);
            RenameControls(objCodeRelationships.RelationshipSubTypeList, objCodeRelationships.RelationshipSubType, ref objCodeRelationships);

            if (objCodeRelationships.ComponentsCodeList is not null)
            {
                foreach (Codes code in objCodeRelationships.ComponentsCodeList)
                {
                    objHelper.SetCodeInfo(code, objCache);
                }

                List<Codes> newAvailComponents = new ();
                foreach (var x in options)
                {
                    if (!string.IsNullOrEmpty(x.Text))
                    {
                        newAvailComponents.Add(new Codes() { Id = Conversion.ConvertStrToInteger(x.Value), Desc = x.Text });
                    }
                }

                objCodeRelationships.AvailableLossComponentsList = newAvailComponents.OrderBy(x => x.Desc).ToList();
                objCodeRelationships.AvailableLossComponentsList.RemoveAll(x => objCodeRelationships.RelatedLossComponentsList.Exists(y => y.Id == x.Id));
                objCodeRelationships.ClaimTypeCodeList = new List<Dictionary<string, object>>();
                var record = new Dictionary<string, object>
                {
                    { "value", 0 },
                    { "label", "-- Please Select --" },
                };
                objCodeRelationships.ClaimTypeCodeList.Insert(0, record);
                foreach (var item in clmTypeCodes)
                {
                    record = new Dictionary<string, object>
                    {
                        { "value", Convert.ToInt32(item.Value) },
                        { "label", item.Text },
                    };
                    objCodeRelationships.ClaimTypeCodeList.Add(record);
                }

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

        private static void AddRelatedLossComponentsList(string relatedLossComponentsIds, List<Label> options, ref CodeRelationships objCodeRelationships)
        {
            if (!string.IsNullOrEmpty(relatedLossComponentsIds))
            {
                Codes code;
                string[] sourceCodeArray = relatedLossComponentsIds.Split(',');
                foreach (string codeId in sourceCodeArray)
                {
                    if (!string.IsNullOrEmpty(codeId.Trim()))
                    {
                        code = new Codes
                        {
                            Id = Conversion.ConvertStrToInteger(codeId),
                        };
                        code.Desc = options.Exists(x => x.Value == code.Id.ToString()) ? options.First(x => x.Value == code.Id.ToString()).Text : string.Empty;
                        if (!string.IsNullOrEmpty(code.Desc))
                        {
                            objCodeRelationships.RelatedLossComponentsList.Add(code);
                            objCodeRelationships.RelatedLossComponentsList = objCodeRelationships.RelatedLossComponentsList.OrderBy(x => x.Desc).ToList();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// RenameControls.
        /// </summary>
        /// <param name="relationshipSubTypeList">relationshipSubTypeList.</param>
        /// <param name="relationshipSubType">relationshipSubType.</param>
        /// <param name="objCodeRelationships">objCodeRelationships.</param>
        private static void RenameControls(List<Dictionary<string, object>> relationshipSubTypeList, int relationshipSubType, ref CodeRelationships objCodeRelationships)
        {
            string strLabel = string.Empty;
            var item = relationshipSubTypeList.Find(x => x.Values is not null && Convert.ToInt32(x.Values.FirstOrDefault()) == relationshipSubType);

            if (item != null)
            {
                strLabel = item.Values.LastOrDefault()?.ToString();
            }

            if (!string.IsNullOrEmpty(strLabel) && strLabel != "0")
            {
                switch (strLabel.ToString().ToUpper())
                {
                    case "ROLE COMBINATION EXCLUSION":
                        objCodeRelationships.MappingTo = "Role";
                        objCodeRelationships.MappingWith = "Included Role";
                        break;

                    default:
                        objCodeRelationships.MappingTo = strLabel[.. (strLabel.LastIndexOf("To") - 1)];
                        objCodeRelationships.MappingWith = strLabel[(strLabel.LastIndexOf("To") + 3) ..];
                        break;
                }
            }
        }
    }
}