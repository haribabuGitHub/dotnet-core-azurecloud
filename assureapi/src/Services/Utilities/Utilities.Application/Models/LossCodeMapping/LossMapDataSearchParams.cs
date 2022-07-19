// <copyright file="LossMapDataSearchParams.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models
{
    /// <summary>
    /// Mapping search model. 
    /// </summary>
    public class LossMapDataSearchParams : ViewModel
    {
        [FromQuery(Name = "policyLob")]
        [Mapping(rmARef = "/Document/LossCodeMappingAdaptor/AddCode/PolLob")]
        public string PolicyLob { get; set; } = string.Empty;

        [FromQuery(Name = "policySystemID")]
        [Mapping(rmARef = "/Document/LossCodeMappingAdaptor/AddCode/PolicySystemID")]
        public string PolicySystemID { get; set; } = string.Empty;

        [FromQuery(Name = "codeID")]
        [Mapping(rmARef = "/Document/LossCodeMappingAdaptor/AddCode/CodeID")]
        public string CodeID { get; set; } = string.Empty;

        [FromQuery(Name = "cvgTypeCodeID")]
        [Mapping(rmARef = "/Document/LossCodeMappingAdaptor/AddCode/CvgTypeCodeID")]
        public string CvgTypeCodeID { get; set; } = string.Empty;

        [FromQuery(Name = "policySystemTypeID")]
        [Mapping(rmARef = "/Document/LossCodeMappingAdaptor/AddCode/policySystemTypeID")]
        public string PolicySystemTypeID { get; set; } = string.Empty;
    }
}
