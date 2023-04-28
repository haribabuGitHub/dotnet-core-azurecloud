// <copyright file="FroiOptionList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


namespace Utilities.Application.Models.FroiOptions
{
    using System.Collections.Generic;
    using Utilities.Application.Models.JurisOptions;

    public class FroiOptionList
    {
        public List<FroiFormsList> FroiFormsList { get; set; }

        public List<FroiOption> FroiOptionsList { get; set; }

        public List<JurisOption> JurisOptionsList { get; set; }    
        
        public List<FroiHistory> FroiHistoryList { get; set; }

    }
}
