// <copyright file="ActivityLogList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ActivityLogs
{
    using System.Collections.Generic;
    public class ActivityLogList
    {
        /// <summary>Gets or sets the claims activity logs.</summary>
        /// <value>The claims activity logs.</value>
        public List<ActivityLogModel> ActivityLogs { get; set; }
    }
}
