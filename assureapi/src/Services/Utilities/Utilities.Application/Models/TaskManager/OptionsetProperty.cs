// <copyright file="OptionsetProperty.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;

namespace Utilities.Application.Models.TaskManager
{
    public class OptionsetPropertyAttribute: Attribute
    {
    }

    //sbose34 changes for RMA-100727
    [AttributeUsage(AttributeTargets.All)]
    public class ImportOptionsetPropertyAttribute : Attribute
    {
        public string JsonProertyName { get { return m_name; } }
        private  readonly string m_name;
        public ImportOptionsetPropertyAttribute()
        {

        }
        public ImportOptionsetPropertyAttribute(string name)
        {
            m_name = name;
        }
    }
}
