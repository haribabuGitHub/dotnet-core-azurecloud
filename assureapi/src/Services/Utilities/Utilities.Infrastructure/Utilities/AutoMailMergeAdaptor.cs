// <copyright file="AutoMailMergeAdaptor.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Claims.Security;
    using Claims.ExceptionTypes;
    using Claims.Common;
    using Utilities.Infrastructure.Interfaces;
    using Utilities.Application.Models.AutoMailMerge;
    using Utilities.Application.MailMerge;
    using Microsoft.AspNetCore.Hosting;

    /// <summary>	
    ///	This class is used to call the application layer component for Mail Merge which 
    ///	contains methods to generate merged documents.	
    /// </summary>
    public class AutoMailMergeAdaptor : BusinessAdaptorBase, IAutoMailMergeAdaptor
    {
        /// <summary>
        /// Default Constructor
        /// </summary>
        public AutoMailMergeAdaptor() { }

        /// <summary>
        ///		This method returns available auto mail merge definitions .		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiary.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetMergeDefList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IWebHostEnvironment hosting)
        {
            AutoMailMerge objAuto;
            try
            {
                objAuto = new AutoMailMerge(userLogin);
                p_objXmlOut = objAuto.GetMergeDefList(p_objXmlIn, hosting);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.GetMergeDefList.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Gets the filter data.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        /// Status.
        /// </returns>
        public bool GetFilterData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto;
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                p_objXmlOut = objAuto.GetFilterData(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.GetFilterData.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// This function will bring all the People Involved Details .
        /// </summary>
        /// <param name="objXmlIn">Input XML which contains the information</param>
        /// <param name="objXmlOut">Output XML which will take the Person Involved to the UI layer</param>
        /// <param name="objErrOut">XML which will contain the Error.</param>
        /// <returns>Returns true or false depending upon the success.</returns>
        public bool GetPeopleInvolved(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto;//Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin);
                p_objXmlOut = objAuto.GetPeopleInvolved(p_objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                p_objErrOut.Add(objException, BusinessAdaptorErrorType.PopupMessage);
                return false;
            }
            catch (Exception objException)
            {
                p_objErrOut.Add(objException, Globalization.GetString("AutoMailMergeAdaptor.GetPeopleInvolved.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Gets the additional filter data.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Return Status.
        /// </returns>
        public bool GetAdditionalFilterData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                p_objXmlOut = objAuto.GetAdditionalFilterData(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.GetAdditionalFilterData.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Gets the entity role list.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Return Status.
        /// </returns>
        public bool GetEntityRoleList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                p_objXmlOut = objAuto.GetEntityRoleList(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.GetEntityRoleList.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Gets the people involved list.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Status.
        /// </returns>
        public bool GetPeopleInvolvedList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                p_objXmlOut = objAuto.GetPeopleInvolvedList(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.GetPeopleInvolvedList.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Saves the specified automatic mail merge wizard.
        /// </summary>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Status.
        /// </returns>
        public bool Save(AutoMailMergeSetup autoMailMergeWizard, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                bool returnStatus = objAuto.Save(autoMailMergeWizard);
                return returnStatus;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Gets the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Return Status.
        /// </returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                p_objXmlOut = objAuto.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        /// <summary>
        /// Deletes the specified p object XML in.
        /// </summary>
        /// <param name="p_objXmlIn">The p object XML in.</param>
        /// <param name="p_objXmlOut">The p object XML out.</param>
        /// <param name="p_objErrOut">The p object error out.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionstring">The connectionstring.</param>
        /// <returns>
        /// Return Status.
        /// </returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AutoMailMerge objAuto; //Application layer component
            try
            {
                objAuto = new AutoMailMerge(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                objAuto.Delete(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoMailMergeAdaptor.Delete.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}
