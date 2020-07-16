// <copyright file="CodeRelationshipsHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.UtilitiesAPI.Models;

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
        internal void LoadCodeRelationships(CodeRelationships objCodeRelationships, LocalCache objCache)
        {
            UtilitiesHelper objHelper = new UtilitiesHelper();
            objCodeRelationships.RelatedLossComponentsList = new List<Codes>();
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
                        code.Desc = objCache.GetCodeDesc(code.Id);
                        code.ShortCode = objCache.GetShortCode(code.Id);
                        objCodeRelationships.RelatedLossComponentsList.Add(code);
                    }
                }
            }

            if (!object.ReferenceEquals(objCodeRelationships.ClaimTypeCodeList, null))
            {
                foreach (Codes code in objCodeRelationships.ClaimTypeCodeList)
                {
                    objHelper.SetCodeInfo(code, objCache);
                }
            }

            if (!object.ReferenceEquals(objCodeRelationships.ComponentsCodeList, null))
            {
                foreach (Codes code in objCodeRelationships.ComponentsCodeList)
                {
                    objHelper.SetCodeInfo(code, objCache);
                }

                objCodeRelationships.AvailableLossComponentsList = new List<Codes>(objCodeRelationships.ComponentsCodeList);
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
