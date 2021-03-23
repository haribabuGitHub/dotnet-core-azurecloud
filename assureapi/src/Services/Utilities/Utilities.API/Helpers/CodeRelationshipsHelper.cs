// <copyright file="CodeRelationshipsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Models;
    using Utilities.Application.Models;
    using Utilities.Application.Models.CodeRelationship;
    using Conversion = Claims.Common.Conversion;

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
            var options = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstComponentsCode").ToList().SelectMany(x => x.Option).ToList();
            var clmTypeCodes = adaptorResponse.Document.CodeRelationships.Control.Where(x => x.Name == "lstClaimType").ToList().SelectMany(x => x.Option).ToList();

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
                        objCodeRelationships.RelatedLossComponentsList.Add(code);
                    }
                }
            }

            if (!object.ReferenceEquals(objCodeRelationships.ClaimTypeCodeList, null))
            {
                foreach (Codes code in objCodeRelationships.ClaimTypeCodeList)
                {
                    code.Desc = clmTypeCodes.Any(x => x.Value == code.Id.ToString()) ? clmTypeCodes.First(x => x.Value == code.Id.ToString()).Text : "";
                }
            }

            if (!object.ReferenceEquals(objCodeRelationships.ComponentsCodeList, null))
            {
                foreach (Codes code in objCodeRelationships.ComponentsCodeList)
                {
                    objHelper.SetCodeInfo(code, objCache);
                }

                List<Codes> newAvailComponents = new List<Codes>();
                foreach (var x in options)
                {
                    newAvailComponents.Add(new Codes() { Id = Conversion.ConvertStrToInteger(x.Value), Desc = x.Text });
                }

                objCodeRelationships.AvailableLossComponentsList = newAvailComponents;
                objCodeRelationships.AvailableLossComponentsList.RemoveAll(x => objCodeRelationships.RelatedLossComponentsList.Any(y => y.Id == x.Id));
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
    }
}