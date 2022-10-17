// <copyright file="ImportToolsMainTab.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;

    public class ImportToolsMainTab
    {        
        public string OptionsetName { get; set; }
        public Codes ImportTaskType { get; set; }
        public string Mode { get; set; }
        public Codes FileFormat { get; set; }
        public Codes ImportType { get; set; }
        public bool AllowParallelProcessing { get; set; }
        public bool MigrationImport { get; set; } = true;
        public string RREId { get; set; }
        public List<IDictionary<string, object>> ModeList { get; set; }
    }
}
