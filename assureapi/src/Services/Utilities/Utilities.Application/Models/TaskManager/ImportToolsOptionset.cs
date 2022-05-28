// <copyright file="ImportToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    public class ImportToolsOptionset
    {
        public string TMData { get; set; }
        public ImportToolsMainTab MainTab { get; set; }
        public ImportToolsGlobalTab GlobalTab { get; set; }
        public ImportToolsPaymentTab PaymentTab { get; set; }
    }
}
