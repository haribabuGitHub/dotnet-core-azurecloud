// <copyright file="IAutoMailMergeAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure.Interfaces   
{
    using System.Xml;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Utilities.Application.Models.AutoMailMerge;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// IAutoMailMergeAdaptor class.
    /// </summary>
    public interface IAutoMailMergeAdaptor
    {
        /// <summary>Deletes the specified p object XML in.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Return Status.</returns>
        bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
        
        /// <summary>Gets the specified p object XML in.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Return Status.</returns>
        bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>Gets the additional filter data.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Return Status.</returns>
        bool GetAdditionalFilterData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>Gets the entity role list.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Return Status.</returns>
        bool GetEntityRoleList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
        
        /// <summary>Gets the filter data.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Status.</returns>
        bool GetFilterData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>Gets the merge definition list.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>Status.</returns>
        bool GetMergeDefList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IWebHostEnvironment hosting);

        /// <summary>Gets the people involved.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Status.</returns>
        bool GetPeopleInvolved(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>Gets the people involved list.</summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Status.</returns>
        bool GetPeopleInvolvedList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>Saves the specified automatic mail merge wizard.</summary>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Status.</returns>
        bool Save(AutoMailMergeSetup autoMailMergeWizard, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
    }
}