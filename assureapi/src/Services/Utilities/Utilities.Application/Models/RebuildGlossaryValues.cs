// <copyright file="RebuildGlossaryValues.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>


using System.Collections.Generic;

namespace Utilities.Application.Models
{

	public class RebuildGlossaryValues
	{
		/// <summary>
		/// Gets or sets the Rebuild Glossary Table Values Flag.
		/// </summary>
		/// <value>
		/// The RebuildGlossaryValues Flag.
		/// </value>
		public bool RebuildGlossaryValuesFlag { get; set; }

		/// <summary>
		/// Gets or sets the Rebuild Glossary Corrected Table Values.
		/// </summary>
		/// <value>
		/// The Rebuild Glossary Corrected Table Values.
		/// </value>
		public List<string> CorrectedTables { get; set; }
	
    }
}