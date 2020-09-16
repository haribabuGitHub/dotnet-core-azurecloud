// <copyright file="SystemUserList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SystemUserList.
    /// </summary>
    /// <typeparam name="T">T.</typeparam>
    public class SystemUserList<T>
    {
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public T List { get; set; }

        /// <summary>
        /// Gets or sets the Total Records.
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Gets or sets the Page Records.
        /// </summary>
        public int Count { get; set; }
    }

    /// <summary>
    /// User List.
    /// </summary>
    public class UserList
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the login.
        /// </summary>
        /// <value>
        /// The name of the login.
        /// </value>
        public string LoginName { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the type of the user.
        /// </summary>
        /// <value>
        /// The type of the user.
        /// </value>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        /// <value>
        /// The group identifier.
        /// </value>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the Favorite User.
        /// </summary>
        /// <value>
        /// The Favorite User.
        /// </value>
        public bool IsFavorite { get; set; }

        /// <summary>
        /// Gets or sets user or group type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets Options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }

    /// <summary>
    /// System User Request.
    /// </summary>
    public class SystemUserRequest
    {
        /// <summary>
        /// Gets or sets the lookup string.
        /// </summary>
        /// <value>
        /// The lookup string.
        /// </value>
        public string LookupString { get; set; }

        /// <summary>
        /// Gets or sets the lookup string.
        /// </summary>
        public string Lookupmode { get; set; }

        /// <summary>
        /// Gets or sets the UserId.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        public string IsFavorite { get; set; }

        /// <summary>
        /// Gets or sets view.
        /// </summary>
        public string View { get; set; }

        /// <summary>
        /// Gets or sets start page number.
        /// </summary>
        public string Start { get; set; }

        /// <summary>
        /// Gets or sets the caller.
        /// </summary>
        /// <value>
        /// The caller.
        /// </value>
        public string Caller { get; set; }

        /// <summary>
        /// Gets or sets the parent form.
        /// </summary>
        /// <value>
        /// The parent form.
        /// </value>
        public string ParentForm { get; set; }

        /// <summary>
        /// Gets or sets the option flag.
        /// </summary>
        /// <value>
        /// The option flag.
        /// </value>
        public string OptionFlag { get; set; }

        /// <summary>
        /// Gets or sets the Group Name string.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the Sort.
        /// </summary>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or set AscSortOrder.
        /// </summary>
        public bool AscSortOrder { get; set; }
    }

    /// <summary>
    /// SystemUserRequestParams.
    /// </summary>
    public class SystemUserRequestParams
    {
        [JsonProperty("lookupstring")]
        /// <summary>
        /// Gets or sets the lookup string.
        /// </summary>
        /// <value>
        /// The lookup string.
        /// </value>
        public string LookupString { get; set; }

        [JsonProperty("view")]
        /// <summary>
        /// Gets or sets view.
        /// </summary>
        public string View { get; set; }

        [JsonProperty("loginname")]
        /// <summary>
        /// Gets or sets the option flag.
        /// </summary>
        /// <value>
        /// The LoginName.
        /// </value>
        public string LoginName { get; set; }

        [JsonProperty("name")]
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        /// <value>
        /// The Name.
        /// </value>
        public string Name { get; set; }

        [JsonProperty("lastname")]
        /// <summary>
        /// Gets or sets the LastName.
        /// </summary>
        /// <value>
        /// The LastName.
        /// </value>
        public string LastName { get; set; }

        [JsonProperty("firstname")]
        /// <summary>
        /// Gets or sets the FirstName.
        /// </summary>
        /// <value>
        /// The FirstName.
        /// </value>
        public string FirstName { get; set; }

        [JsonProperty("usertype")]
        /// <summary>
        /// Gets or sets the UserType.
        /// </summary>
        /// <value>
        /// The UserType.
        /// </value>
        public string UserType { get; set; }

        /// <summary>
        /// Gets or sets the Sort.
        /// </summary>
        [JsonProperty("_sort")]
        public string Sort { get; set; }

        [JsonProperty("_num")]
        public int Num { get; set; }

        [JsonProperty("_start")]
        public int Start { get; set; }
    }

    /// <summary>
    /// SystemGroupsRequestParams.
    /// </summary>
    public class SystemGroupsRequestParams
    {
        [JsonProperty("groupname")]
        /// <summary>
        /// Gets or sets the Group Name string.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the Sort.
        /// </summary>
        [JsonProperty("_sort")]
        public string Sort { get; set; }

        [JsonProperty("_num")]
        public int Num { get; set; }

        [JsonProperty("_start")]
        public int Start { get; set; }
    }
}