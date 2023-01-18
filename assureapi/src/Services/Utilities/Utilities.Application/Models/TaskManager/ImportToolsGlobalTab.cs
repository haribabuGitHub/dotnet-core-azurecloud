// <copyright file="ImportToolsGlobalTab.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    public class ImportToolsGlobalTab
    {
        public string FileName { get; set; }
        public bool BypassScriptEditor { get; set; }
        public bool AllowCreationOfNewEntities { get; set; }
        public bool EntityMatchByName { get; set; }
        public bool EntityMatchByTaxId { get; set; }
        public bool UseFirstEntity { get; set; }
        public bool UseSuffixCode { get; set; }
        public bool UseZipForPayee { get; set; }        
        public bool PerformDataVerification { get; set; }
        public bool BypassActivityLogs { get; set; }
        public bool DiaryNotificationToAdj { get; set; }
        public bool DiaryNotification { get; set; }
    }
}
