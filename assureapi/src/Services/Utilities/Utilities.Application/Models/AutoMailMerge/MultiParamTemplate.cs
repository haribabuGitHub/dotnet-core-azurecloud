// <copyright file="MultiParamTemplate.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// MultiParamTemplate Struct.
    /// </summary>
    public struct MultiParamTemplate
    {
        /// <summary>
        /// Instantiates MultiParamTemplate.
        /// </summary>
        public MultiParamTemplate()
        {
            RowId = 0;
            ProcDate= string.Empty;
            AutoName = string.Empty;
            DefName = string.Empty;
            DefIndex = 0;
            TemplateID = 0;
            TemplateName = string.Empty;
            PrinterName = string.Empty;
            PaperBin = 0;
            ClaimaintType = string.Empty;
            PersonInvolved = string.Empty;
            DefendantType = string.Empty;
            ExpertWitnessType = string.Empty;
            AdjusterType = string.Empty;
            CasemanagerType = string.Empty;
            SendFollowupLetters = string.Empty;
            FollowUpXDays = string.Empty;
            SendDefaultFollowup = 0;
            DefaultXdays = 0;
            DefaultTemplateId = 0;
            DefaultTemplateName = string.Empty;
            FollowId = 0;
            FollowUpTemplateName = string.Empty;
            DefaultUserId = 0;
            DefaultUserName = string.Empty;
            CreatePDF = 0;
            Calendarinvite = "0";
        }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets ProcDate.
        /// </summary>
        public string ProcDate { get; set; }

        /// <summary>
        /// Gets or sets AutoName.
        /// </summary>
        public string AutoName { get; set; }

        /// <summary>
        /// Gets or sets DefName.
        /// </summary>
        public string DefName { get; set; }

        /// <summary>
        /// Gets or sets DefIndex.
        /// </summary>
        public int DefIndex { get; set; }

        /// <summary>
        /// Gets or sets TemplateID.
        /// </summary>
        public int TemplateID { get; set; }

        /// <summary>
        /// Gets or sets TemplateName.
        /// </summary>
        public string TemplateName { get; set; }

        /// <summary>
        /// Gets or sets PrinterName.
        /// </summary>
        public string PrinterName { get; set; }

        /// <summary>
        /// Gets or sets PaperBin.
        /// </summary>
        public int PaperBin { get; set; }

        /// <summary>
        /// Gets or sets ClaimaintType.
        /// </summary>
        public string ClaimaintType { get; set; }

        /// <summary>
        /// Gets or sets PersonInvolved.
        /// </summary>
        public string PersonInvolved { get; set; }

        /// <summary>
        /// Gets or sets DefendantType.
        /// </summary>
        public string DefendantType { get; set; }

        /// <summary>
        /// Gets or sets ExpertWitnessType.
        /// </summary>
        public string ExpertWitnessType { get; set; }

        /// <summary>
        /// Gets or sets AdjusterType.
        /// </summary>
        public string AdjusterType { get; set; }

        /// <summary>
        /// Gets or sets CasemanagerType.
        /// </summary>
        public string CasemanagerType { get; set; }

        /// <summary>
        /// Gets or sets SendFollowupLetters.
        /// </summary>
        public string SendFollowupLetters { get; set; }

        /// <summary>
        /// Gets or sets FollowUpXDays.
        /// </summary>
        public string FollowUpXDays { get; set; }

        /// <summary>
        /// Gets or sets SendDefaultFollowup.
        /// </summary>
        public int SendDefaultFollowup { get; set; }

        /// <summary>
        /// Gets or sets DefaultXdays.
        /// </summary>
        public int DefaultXdays { get; set; }

        /// <summary>
        /// Gets or sets DefaultTemplateId.
        /// </summary>
        public int DefaultTemplateId { get; set; }

        /// <summary>
        /// Gets or sets DefaultTemplateName.
        /// </summary>
        public string DefaultTemplateName { get; set; }

        /// <summary>
        /// Gets or sets FollowId.
        /// </summary>
        public int FollowId { get; set; }

        /// <summary>
        /// Gets or sets FollowUpTemplateName.
        /// </summary>
        public string FollowUpTemplateName { get; set; }

        /// <summary>
        /// Gets or sets DefaultUserId.
        /// </summary>
        public int DefaultUserId { get; set; }

        /// <summary>
        /// Gets or sets DefaultUserName.
        /// </summary>
        public string DefaultUserName { get; set; }

        /// <summary>
        /// Gets or sets CreatePDF.
        /// </summary>
        public int CreatePDF { get; set; }

        /// <summary>
        /// Gets or sets Calendarinvite.
        /// </summary>
        public string Calendarinvite { get; set; }
    }
}
