//-----------------------------------------------------------------------
// <copyright file="OrgHierarchyElement.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// OrgHierarchyElement class.
    /// </summary>
    public class OrgHierarchyElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyElement"/> class.
        /// </summary>
        public OrgHierarchyElement()
        {
            this.Links = new ChildLink();
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier.
        /// </summary>
        /// <value>
        /// The parent identifier.
        /// </value>
        [JsonIgnore]
        public long ParentId { get; set; }

        /// <summary>
        /// Gets or sets the entity table identifier.
        /// </summary>
        /// <value>
        /// The entity table identifier.
        /// </value>
        [JsonIgnore]
        public int EntityTableId { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        [JsonIgnore]
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the name of the system table.
        /// </summary>
        /// <value>
        /// The name of the system table.
        /// </value>
        [JsonIgnore]
        public string SystemTableName { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public NodeState State { get; set; }

        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public dynamic Children { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonPropertyName("_links")]
        public ChildLink Links { get; set; }
    }

    /// <summary>
    /// ChildLink class.
    /// </summary>
    public class ChildLink
    {
        public LinkInfo Children { get; set; }
    }

    /// <summary>
    /// LinkInfo class.
    /// </summary>
    public class LinkInfo
    {
        public string Href { get; set; }
    }
}
