// <copyright file="UserList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Xml.Serialization;

namespace Utilities.Application.Models.ReportAccessRights
{
    /// <summary>
    /// ListItem.
    /// </summary>
    [XmlRoot(ElementName = "UserList")]
    public class UserList
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlAttribute(AttributeName = "Type")]
        public string Type { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlAttribute(AttributeName = "UserId")]
        public int UserId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlText]
        public string Name { get; set; }
    }
}
