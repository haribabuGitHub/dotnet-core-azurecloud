// <copyright file="AutoMailMergeSetup.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// AutoMailMergeSetup Class.
    /// </summary>
    /// <seealso cref="Utilities.Application.Models.ViewModel" />
    public class AutoMailMergeSetup : ViewModel
    {
        /// <summary>
        /// Gets or sets the automatic mail merge identifier.
        /// </summary>
        /// <value>
        /// The automatic mail merge identifier.
        /// </value>
        public string AutoMailMergeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the automatic mail merge.
        /// </summary>
        /// <value>
        /// The name of the automatic mail merge.
        /// </value>
        public string AutoMailMergeName { get; set; }

        /// <summary>
        /// Gets or sets the follow up identifier.
        /// </summary>
        /// <value>
        /// The follow up identifier.
        /// </value>
        public string FollowUpId { get; set; }

        /// <summary>
        /// Gets or sets the case manager value.
        /// </summary>
        /// <value>
        /// The case manager value.
        /// </value>
        public string CaseManagerValue { get; set; }

        /// <summary>
        /// Gets or sets the adjuster value.
        /// </summary>
        /// <value>
        /// The adjuster value.
        /// </value>
        public string AdjusterValue { get; set; }

        /// <summary>
        /// Gets or sets the selected automatic mail merge template identifier.
        /// </summary>
        /// <value>
        /// The selected automatic mail merge template identifier.
        /// </value>
        public string SelectedAutoMailMergeTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the send follow up letters option.
        /// </summary>
        /// <value>
        /// The send follow up letters option.
        /// </value>
        public List<ComboItems> SendFollowUpLettersOption { get; set; }

        /// <summary>
        /// Gets or sets the available automatic mail merge form template list.
        /// </summary>
        /// <value>
        /// The available automatic mail merge form template list.
        /// </value>
        public List<Template> AvailableAutoMailMergeFormTemplateList { get; set; }

        /// <summary>
        /// Gets or sets the step1 details.
        /// </summary>
        /// <value>
        /// The step1 details.
        /// </value>
        public Step1Details Step1Details { get; set; }

        /// <summary>
        /// Gets or sets the step2 details.
        /// </summary>
        /// <value>
        /// The step2 details.
        /// </value>
        public Step2Details Step2Details { get; set; }

        /// <summary>
        /// Gets or sets the step3 details.
        /// </summary>
        /// <value>
        /// The step3 details.
        /// </value>
        public Step3Details Step3Details { get; set; }

        /// <summary>
        /// Gets or sets the step4 details.
        /// </summary>
        /// <value>
        /// The step4 details.
        /// </value>
        public Step4Details Step4Details { get; set; }

        /// <summary>
        /// Gets or sets the step5 details.
        /// </summary>
        /// <value>
        /// The step5 details.
        /// </value>
        public Step5Details Step5Details { get; set; }

        /// <summary>
        /// Gets or sets the step6 details.
        /// </summary>
        /// <value>
        /// The step6 details.
        /// </value>
        public Step6Details Step6Details { get; set; }

    }
}
