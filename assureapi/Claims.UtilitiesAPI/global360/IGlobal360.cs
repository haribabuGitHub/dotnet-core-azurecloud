// <copyright file="IGlobal360.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.UtilitiesAPI.Global360
{
    using System.Collections.Generic;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models;

    /// <summary>
    /// IGlobal360.
    /// </summary>
    public interface IGlobal360
    {
        /// <summary>
        /// Create Meeting.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="externalid">Assure Claims claim number.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        public string CreateMeeting(SysSettings sysSettings, string externalid, string meetinghref);

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <param name="dummymeeting">Dummy meeting id.</param>
        /// <param name="meetinghref">Meeting Link.</param>
        /// <returns>List of templates.</returns>
        public string Get360Template(SysSettings sysSettings, string dummymeeting, string meetinghref);

        /// <summary>
        /// Get360Brands.
        /// </summary>
        /// <param name="sysSettings">Assure Claims Settings.</param>
        /// <returns>Brand list.</returns>
        public BrandResponse Get360Brands(SysSettings sysSettings);

        /// <summary>
        /// Get 360 template list.
        /// </summary>
        /// <param name="templateStepsRequest">Request object to get steps.</param>
        /// <param name="sysSettings">Assure Claims Settings object.</param>
        /// <returns>List of templates.</returns>
        public string Get360TemplateSteps(TemplateStepsRequest templateStepsRequest, SysSettings sysSettings);

        /// <summary>
        /// Get List of Templates configured in Assure Claims.
        /// </summary>
        /// <returns>List of Templates.</returns>
        public List<Template> GetTemplateList();

        /// <summary>
        /// Get template information for specific template id.
        /// </summary>
        /// <param name="templateid">Assure claims template id.</param>
        /// <returns>Template object.</returns>
        public Template GetTemplate(int templateid);
    }
}
