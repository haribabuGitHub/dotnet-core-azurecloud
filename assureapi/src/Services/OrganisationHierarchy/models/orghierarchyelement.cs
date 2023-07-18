    //-----------------------------------------------------------------------
// <copyright file="orghierarchyelement.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System.Dynamic;
    using Newtonsoft.Json;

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
            this.Embedded = new OrganisationHierarchyDataChildren();
        }

        /// <summary>
        /// Shoulds the serialize embedded.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeEmbedded()
        {
            return !ReferenceEquals(this.Format, null) && this.Format.Equals(DataFormat.TREE.ToString());
        }

        /// <summary>
        /// Shoulds the serialize children.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeChildren()
        {
            return !ReferenceEquals(this.Format, null) && this.Format.Equals(DataFormat.UX.ToString());
        }

        /// <summary>
        /// Gets or sets the format.
        /// </summary>
        /// <value>
        /// The format.
        /// </value>
        [Newtonsoft.Json.JsonIgnore]
        public string Format { get; set; }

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
        /// Gets or sets the abbreviation.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Abbreviation { get; set; }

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
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [Newtonsoft.Json.JsonProperty("_embedded")]
        public OrganisationHierarchyDataChildren Embedded { get; set; }

        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public dynamic Children { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [Newtonsoft.Json.JsonProperty("_links")]
        public ChildLink Links { get; set; }
    }

    /// <summary>
    /// Data Format Enum.
    /// </summary>
    public enum DataFormat
    {
        /// <summary>
        /// The ux.
        /// </summary>
        UX,

        /// <summary>
        /// The tree.
        /// </summary>
        TREE,

        /// <summary>
        /// The list.
        /// </summary>
        LIST
    }

    /// <summary>
    /// OrganisationHierarchyDataChildren model class.
    /// </summary>
    public class OrganisationHierarchyDataChildren
    {
        public OrganisationHierarchyDataChildren()
        {
            this.Items = new ExpandoObject();
        }

        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public dynamic Items { get; set; }
    }

    /// <summary>
    /// ChildLink class.
    /// </summary>
    public class ChildLink
    {
        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public LinkInfo Children { get; set; }
    }

    /// <summary>
    /// LinkInfo class.
    /// </summary>
    public class LinkInfo
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
