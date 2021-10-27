// <copyright file="Digital360Model.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Global360
{
    using System.Dynamic;

    public class Digital360Model
    {
        public ExpandoObject InputObject { get; set; }

        public MeetingResponse MeetingObject { get; set; }

        public string MeetingID { get; set; }
		
        public string ObjectType { get; set; }

        public string RecordIdentifier { get; set; }

    }
}
