// <copyright file="ImportToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;


    /// <summary>
    /// ImportToolsGlobalTab.
    /// </summary>
    public class ImportToolsGlobalTab
    {
        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [bypass script editor].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [bypass script editor]; otherwise, <c>false</c>.
        /// </value>
        public bool BypassScriptEditor { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [allow creation of new entities].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [allow creation of new entities]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowCreationOfNewEntities { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [entity match by name].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [entity match by name]; otherwise, <c>false</c>.
        /// </value>
        public bool EntityMatchByName { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether [entity match by tax identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [entity match by tax identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool EntityMatchByTaxId { get; set; }
    }
}