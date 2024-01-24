// <copyright file="IDetailSummary.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API
{
    using Claims.Security;
    using System.Xml;
    using Utilities.Application.Models.DetailSummary;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// DetailSummary Interface.
    /// </summary>
    public interface IDetailSummary
    {
        public bool GetSummary(QueryParameterModel paramModel, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
    }
}