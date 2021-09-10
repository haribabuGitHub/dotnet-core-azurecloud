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
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Utilities.Application.Models;
    using Utilities.Application.Models.CodeRelationship;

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
            var options = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstComponentsCode").SelectMany(x => x.Label).ToList();
            var clmTypeCodes = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstClaimType").SelectMany(x => x.Label).OrderBy(x => x.Text).ToList();

            this.AddRelatedLossComponentsList(objCodeRelationships.RelatedLossComponentsIds, options, ref objCodeRelationships);
            this.RenameControls(objCodeRelationships.RelationshipSubTypeList, objCodeRelationships.RelationshipSubType, ref objCodeRelationships);

            if (objCodeRelationships.ComponentsCodeList is object)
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

                objCodeRelationships.AvailableLossComponentsList = newAvailComponents.OrderBy(x => x.Desc).ToList();
                objCodeRelationships.AvailableLossComponentsList.RemoveAll(x => objCodeRelationships.RelatedLossComponentsList.Any(y => y.Id == x.Id));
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

        /// <summary>
        /// PreSave Check for CodeRelationships.
        /// </summary>
        /// <param name="objCodeRelationships">CodeRelationships instance.</param>
        internal void PreSaveCodeRelationships(CodeRelationships objCodeRelationships)
        {
            objCodeRelationships.RelatedLossComponentsIds = string.Empty;
            StringBuilder strBuild = new StringBuilder();
            foreach (Codes code in objCodeRelationships.RelatedLossComponentsList)
            {
                strBuild.Append($"{code.Id},");
            }

            objCodeRelationships.RelatedLossComponentsIds = strBuild.ToString();
        }

        /// <summary>
        /// RemovePIMenuConfiguration from Riskmaster.
        /// </summary>
        /// <param name="sreturnValue">Input xml string.</param>
        /// <param name="clientId">The clientId.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="request">The Request.</param>
        /// <param name="logger">The logger.</param>
        internal void ClearPICache(string sreturnValue, int clientId, IConfiguration configKeys, HttpRequest request, ILogger logger)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(sreturnValue);
                if (doc.SelectSingleNode("//control[@name='ClearPICache']") != null && Conversion.ConvertStrToBool(doc.SelectSingleNode("//control[@name='ClearPICache']").InnerText))
                {
                    using HttpClient client = new HttpClient();
                    string uri = configKeys.GetValue<string>("BaseUrl") + "RiskmasterAPI/menuconfiguration/configurations/personinvolved";
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("Authorization", request.Headers["Authorization"].ToString());
                    client.DefaultRequestHeaders.Add("ClientId", RMCryptography.EncryptString(clientId.ToString()));
                    client.DeleteAsync(uri);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
        }

        /// <summary>
        /// SetCodeRelationInput.
        /// </summary>
        /// <param name="objCodeRelationships">objCodeRelationships.</param>
        /// <returns>objCodeRelationshipsInput.</returns>
        internal CodeRelationships SetCodeRelationInput(CodeRelationships objCodeRelationships)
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
        /// RenameControls.
        /// </summary>
        /// <param name="relationshipSubTypeList">relationshipSubTypeList.</param>
        /// <param name="relationshipSubType">relationshipSubType.</param>
        /// <param name="objCodeRelationships">objCodeRelationships.</param>
        private void RenameControls(List<Dictionary<string, object>> relationshipSubTypeList, int relationshipSubType, ref CodeRelationships objCodeRelationships)
        {
            string strLabel = string.Empty;
            foreach (var item in relationshipSubTypeList)
            {
                if (item.Values != null && Convert.ToInt32(item.Values.FirstOrDefault()) == relationshipSubType)
                {
                    strLabel = item.Values.LastOrDefault().ToString();
                    break;
                }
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
                        objCodeRelationships.MappingTo = strLabel.Substring(0, strLabel.LastIndexOf("To") - 1);
                        objCodeRelationships.MappingWith = strLabel[(strLabel.LastIndexOf("To") + 3) ..];
                        break;
                }
            }
        }

        private void AddRelatedLossComponentsList(string relatedLossComponentsIds, List<Label> options, ref CodeRelationships objCodeRelationships)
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
                        code.Desc = options.Any(x => x.Value == code.Id.ToString()) ? options.First(x => x.Value == code.Id.ToString()).Text : string.Empty;
                        if (!string.IsNullOrEmpty(code.Desc))
                        {
                            objCodeRelationships.RelatedLossComponentsList.Add(code);
                            objCodeRelationships.RelatedLossComponentsList = objCodeRelationships.RelatedLossComponentsList.OrderBy(x => x.Desc).ToList();
                        }
                    }
                }
            }
        }
    }
}
