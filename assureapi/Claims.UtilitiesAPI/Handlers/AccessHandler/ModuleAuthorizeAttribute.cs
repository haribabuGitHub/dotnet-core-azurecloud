// <copyright file="ModuleAuthorizeAttribute.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Handlers.AccessHandler
{
    using Microsoft.AspNetCore.Authorization;

    // This attribute derives from the [Authorize] attribute, adding
    // the ability for a user to specify an 'age' paratmer. Since authorization
    // policies are looked up from the policy provider only by string, this
    // authorization attribute creates is policy name based on a constant prefix
    // and the user-supplied age parameter. A custom authorization policy provider
    // (`MinimumAgePolicyProvider`) can then produce an authorization policy with.
    // the necessary requirements based on this policy name.

    /// <summary>
    /// MinimumAgeAuthorizeAttribute.
    /// </summary>
    public class ModuleAuthorizeAttribute : AuthorizeAttribute
    {
        private const string POLICYPREFIX = "AccessType";

        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleAuthorizeAttribute"/> class.
        /// </summary>
        /// <param name="permissionType">Permission Type.</param>
        /// <param name="defautlTableName">Defautl TableName.</param>
        /// <param name="tableName">TableName.</param>
        /// <param name="recordId">RecordId.</param>
        /// <param name="overrideControllerName">overrideControllerName.</param>
        public ModuleAuthorizeAttribute(string permissionType = "", string defautlTableName = "DefaultTableName", string tableName = "TableName", string recordId = "RecordId", string overrideControllerName = "")
        {
            this.PermissionType = permissionType;
            this.DefautlTableName = defautlTableName;
            this.TableName = tableName;
            this.RecordId = recordId;
            this.OverrideControllerName = overrideControllerName;
        }

        /// <summary>
        /// Gets or sets age.
        /// </summary>
        public string PermissionType
        {
            get
            {
                return this.Policy.Substring(POLICYPREFIX.Length);
            }

            set
            {
                this.Policy = $"{POLICYPREFIX}{value.ToString()}";
            }
        }

        /// <summary>
        /// Gets or sets DefautlTableName.
        /// </summary>
        public string DefautlTableName { get; set; }

        /// <summary>
        /// Gets or sets TableName.
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Gets or sets RecordId.
        /// </summary>
        public string RecordId { get; set; }

        /// <summary>
        /// Gets or sets Override Controller Name.
        /// </summary>
        public string OverrideControllerName { get; set; }
    }
}