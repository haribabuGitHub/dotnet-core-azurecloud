// <copyright file="LoadInfoDefParams.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml;

    /// <summary>
    /// LoadInfoDefParams  Struct.
    /// </summary>
    public struct LoadInfoDefParams
    {
        /// <summary>
        /// Instantiates LoadInfoDefParams Class.
        /// </summary>
        public LoadInfoDefParams()
        {
            Value = string.Empty;
            TempValue = string.Empty;
            KeyWord = string.Empty;
            Pointer = 0;
            InfoNumber = 0;
            NumFilters = 0;
            FilterNumber = -1;
            DbType = 0;
            IsEnd = false;
            NewTmplate = null;
            Template = null;
            MailTemp = null;
            AvlFltrs= null;
        }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets TempValue.
        /// </summary>
        public string TempValue { get; set; }

        /// <summary>
        /// Gets or sets Pointer.
        /// </summary>
        public int Pointer { get; set; }

        /// <summary>
        /// Gets or sets InfoNumber.
        /// </summary>
        public int InfoNumber { get; set; }

        /// <summary>
        /// Gets or sets FilterNumber.
        /// </summary>
        public int FilterNumber { get; set; }

        /// <summary>
        /// Gets or sets NumFilters.
        /// </summary>
        public int NumFilters { get; set; }

        /// <summary>
        /// Gets or sets DbType.
        /// </summary>
        public int DbType { get; set; }

        /// <summary>
        /// Gets or sets IsEnd.
        /// </summary>
        public bool IsEnd { get; set; }

        /// <summary>
        /// Gets or sets KeyWord.
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// Gets or sets NewTmplate.
        /// </summary>
        public XmlElement NewTmplate { get; set; }

        /// <summary>
        /// Gets or sets Template.
        /// </summary>
        public XmlElement Template { get; set; }

        /// <summary>
        /// Gets or sets MailTemp.
        /// </summary>
        public XmlElement MailTemp { get; set; }

        /// <summary>
        /// Gets or sets AvlFltrs.
        /// </summary>
        public XmlElement AvlFltrs { get; set; }

    }
}
