// <copyright file="LossCodes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Xml.Serialization;
    using Utilities.Application.Models.Common;

	/// <summary>
	/// Contains either policy system loss codes or claim loss codes used for response data.
	/// </summary>
    [XmlRoot(ElementName = "LossCodeMapping")]
	public class LossCodes : ViewModel
	{
		private LossTypes _lossTypes;

		public LossCodes()
        {
			this.LossTypes = new LossTypes();
			this.PolSysLossTypCodes = new List<ComboItems>();
			this.ClaimLossCodeList = new List<ComboItems>();
			this.PolSysLossCodeList = new Dictionary<string, string>();
		}

		[XmlElement(ElementName = "IsWorkersComp")]
		public bool IsWorkersComp { get; set; }

		[XmlElement(ElementName = "LossTypes")]
		public LossTypes LossTypes 
		{ get 
			{ 
				return _lossTypes;	
			}
			set 
			{
				_lossTypes = value ?? new LossTypes();
				_lossTypes.Option.Insert(0, new LossCodeOptions { OptionText = string.Empty, Value = -1, });
			} 
		}

		public Dictionary<string, string> PolSysLossCodeList { get; set; }

		// Following lists for the app crudgrid pop-up.
		public List<ComboItems> PolSysLossTypCodes { get; set; }
		public List<ComboItems> ClaimLossCodeList { get; set; }
	}
}
