// <copyright file="PolicySystems.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using Utilities.Application.Models.Common;

namespace Utilities.Application.Models
{
    public class PolicySystemsModel : ViewModel
    {
        public PolicySystemsModel()
        {
            PolicySystems = new List<ComboItems>();
        }
        public List<ComboItems> PolicySystems { get; set; }
        public string DefaultPolicySystemValue { get; set; }
    }
}
