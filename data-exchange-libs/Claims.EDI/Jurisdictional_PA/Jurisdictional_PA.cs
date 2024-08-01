// <copyright file="JurisdictionalPA.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.EDI.JurisdictionalPA
{
    using Claims.Security;
    using System.Collections.Generic;
    using Claims.EDI.Shared.Interfaces;

    public class JurisdictionalPA : IJurisdiction
    {
        public object ProcessJurisValidations(Dictionary<string, dynamic> InputParams, UserLogin userLogin, List<string> ErrorList)
        {
            InputParams.TryGetValue("parentObj", out dynamic parentObj);
            InputParams.TryGetValue("childObj", out dynamic childObj);

            if (ErrorList.Count > 0)
            {
                parentObj["IsValidRecord"] = false;
            }
            else
            {
                childObj["IsValidRecord"] = true;
            }

            return parentObj;
        }
    }
}
