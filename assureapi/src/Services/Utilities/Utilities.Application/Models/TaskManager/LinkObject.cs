// <copyright file="LinkObject.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    public class LinkObject
    {
        public LinkObject(string href)
        {
            this.Href = href;
        }
        public string Href { get; set; }
    }
}
