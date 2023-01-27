// <copyright file="ClaimLetterSetupMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimLetterSetup
{
    using System.Collections.Generic;
    public class ClaimLetterSetupSave
    {
        public List<Option> IncAdjustersList { get; set; }

        public string XClaimTypes { get; set; }

        public string ClaimStatus { get; set; }

        public string ACKTemplates { get; set; }

        public string CLTemplates { get; set; }
    }
}