// <copyright file="InfoSetting.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// InfoSetting Class.
    /// </summary>
    public class InfoSetting
    {
        public InfoSetting()
        {
            FollowUpList = new FollowUpCriteria[100];
            FilterSet = new FilterSetting[100];
            TemplateFilterSet = new TemplateFilterSetting[100];
        }
        public string Name { get; set; }
        public string DefName { get; set; }
        public int Index { get; set; }
        public string ProcessDate { get; set; }
        public int TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string PrinterName { get; set; }
        public string PaperBin { get; set; }
        public int NumFilters { get; set; }
        public int TempNumFilters { get; set; }
        public string PersonInvolvedValue { get; set; }
        public string AdjusterValue { get; set; }
        public string CasemanagerValue { get; set; }
        public string DefendantValue { get; set; }
        public string ClaimantValue { get; set; }
        public string ExpertWitnessValue { get; set; }
        public int CreatePDF { get; set; }
        public int SendCalendarInvite { get; set; }
        public int SendFollowupLetters { get; set; }
        public int FollowUpId { get; set; }
        public int DefaultUserId { get; set; }
        public string DefaultUserName { get; set; }
        public int SendDefaultFollowup { get; set; }
        public int DefaultXdays { get; set; }
        public int DefaultTemplateIdForFollowup { get; set; }
        public string DefaultTemplateNameForFollowup { get; set; }
        public int IFollowUpCount { get; set; }
        public FollowUpCriteria[] FollowUpList { get; set; }
        public FilterSetting[] FilterSet { get; set; }
        public TemplateFilterSetting[] TemplateFilterSet { get; set; }

    }
}
