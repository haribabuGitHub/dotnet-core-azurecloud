// <copyright file="AutoMailMergeHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models.AutoMailMerge;
    using Utilities.Application.Models.Common;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoMailMergeHelper Class.
    /// </summary>
    public static class AutoMailMergeHelper
    {
        /// <summary>
        /// DisplayCategoryType enum.
        /// </summary>
        private enum DisplayCategoryType
        {
            Litigation,
            Subrogation,
            Liability,
            Treatment,
            Property,
            Claimant,
            Defendant,
            Default,
        }

        /// <summary>Gets the mail merge steps.</summary>
        /// <param name="request">The request.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="autoMailMergeId">The automatic mail merge identifier.</param>
        /// <param name="authToken">The authentication token.</param>
        /// <param name="hosting">The hosting environment.</param>
        /// <returns>
        ///  Mail merge steps.
        /// </returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Exception.</exception>
        internal static AutoMailMergeSetup GetMailMergeSteps(HttpRequest request, UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, string autoMailMergeId, string authToken, IWebHostEnvironment hosting)
        {
            AutoMailMergeSetup autoMailMergeSetup = new AutoMailMergeSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            string autiMailMergeTemplateString = InputDocForWizardTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autiMailMergeTemplateString);
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/DefId").InnerText = autoMailMergeId.Equals("0") ? string.Empty : autoMailMergeId;
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/TemplateTypeID").InnerText = requestParams.TryGetValue("TemplateTypeID", out string value) ? value : string.Empty;

            autoMailMergeAdaptor.GetMergeDefList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, hosting);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                if (xmlDocumentOut.SelectSingleNode("AutoMailMergeWizard/AutoMailMergeTemplate").Attributes["selectedid"].Value == string.Empty)
                {
                    xmlDocumentOut.SelectSingleNode("AutoMailMergeWizard/AutoMailMergeTemplate").Attributes["selectedid"].Value = "0";
                }

                AutoMailMergeWizard autoMailMergeWizard = xmlDocumentOut.OuterXml.DeserializeXML<AutoMailMergeWizard>();
                IEnumerable<object> resourceData = LoadResourceData(autoMailMergeSetup, objUserLogin, authToken);
                autoMailMergeSetup = FormatAutoMailMergeSetup(autoMailMergeWizard, resourceData);
            }

            return autoMailMergeSetup;
        }

        /// <summary>
        /// Gets the automatic mail merge list.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">ViewType.</param>
        /// <returns>AutoMailMergeList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Get Exception.</exception>
        internal static AutoMailMergeListResponse GetAutoMailMergeList(UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, int pageSize, int start, string viewType)
        {
            AutoMailMergeList autoMailMergeList = new AutoMailMergeList();
            AutoMailMergeListResponse autoMailMergeListResponse;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = InputDocForAutoMailMergeListTemplate(pageSize, start, viewType);
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            autoMailMergeAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                autoMailMergeList = xmlDocumentOut.OuterXml.DeserializeXML<AutoMailMergeList>();
            }

            autoMailMergeListResponse = new AutoMailMergeListResponse()
            {
                Listrow = autoMailMergeList,
            };

            return autoMailMergeListResponse;
        }

        /// <summary>
        /// Deletes the mail merge.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="autoMailMergeId">The automatic mail merge identifier.</param>
        /// <returns>Return status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Delete Exception.</exception>
        internal static bool DeleteMailMerge(UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, string autoMailMergeId)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = InputDocForDeleteTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("AutoMailMergeId").InnerText = autoMailMergeId;

            autoMailMergeAdaptor.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// Saves the automatic mail merge.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        /// <returns>return status.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Save exception.</exception>
        internal static bool SaveAutoMailMerge(UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, AutoMailMergeSetup autoMailMergeWizard)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            bool returnStatus = autoMailMergeAdaptor.Save(autoMailMergeWizard, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return returnStatus;
        }

        /// <summary>
        /// Gets the entity role list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="autoMailMergeId">The automatic mail merge identifier.</param>
        /// <returns>Entity Role List.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Get exception.</exception>
        internal static AutoMailMergeSetup GetEntityRoleList(HttpRequest request, UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, string autoMailMergeId)
        {
            AutoMailMergeSetup autoMailMergeSetup = new AutoMailMergeSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = AutoMailMergeHelper.InputDocForWizardTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/DefId").InnerText = autoMailMergeId;
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/ExpertWitnessValues").InnerText = requestParams.TryGetValue("ExpertWitnessValues", out string expertWitnessValues) ? expertWitnessValues : string.Empty;
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/DefendantValues").InnerText = requestParams.TryGetValue("DefendantValues", out string defendantValues) ? defendantValues : string.Empty;
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/ClaimantValues").InnerText = requestParams.TryGetValue("ClaimantValues", out string claimantValues) ? claimantValues : string.Empty;
            autoMailMergeAdaptor.GetEntityRoleList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AutoMailMergeWizard autoMailMergeWizard = xmlDocumentOut.OuterXml.DeserializeXML<AutoMailMergeWizard>();
                autoMailMergeSetup.Step6Details = new Step6Details()
                {
                    ClaimaintList = LoadCodesList(autoMailMergeWizard.ClaimantList.Option),
                    ExpertWitnessList = LoadCodesList(autoMailMergeWizard.ExpertWitnessList.Option),
                    DefendantList = LoadCodesList(autoMailMergeWizard.DefendantList.Option),
                };
            }

            return autoMailMergeSetup;
        }

        /// <summary>
        /// Gets the people involved list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <param name="autoMailMergeId">The automatic mail merge identifier.</param>
        /// <returns>People Involved List.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">get exception.</exception>
        internal static AutoMailMergeSetup GetPeopleInvolvedList(HttpRequest request, UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor, string autoMailMergeId)
        {
            AutoMailMergeSetup autoMailMergeSetup = new AutoMailMergeSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = AutoMailMergeHelper.InputDocForWizardTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/DefId").InnerText = autoMailMergeId;
            xmlTemplate.SelectSingleNode("AutoMailMergeWizard/PersonInvolvedValues").InnerText = requestParams.TryGetValue("PersonInvolvedValues", out string value) ? value : string.Empty;
            autoMailMergeAdaptor.GetPeopleInvolvedList(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                AutoMailMergeWizard autoMailMergeWizard = xmlDocumentOut.OuterXml.DeserializeXML<AutoMailMergeWizard>();
                autoMailMergeSetup.Step6Details = new Step6Details
                {
                    PersonInvolvedList = LoadPersonsList(autoMailMergeWizard.SelectedPersonInvoluedList.PersonList),
                };
            }

            return autoMailMergeSetup;
        }

        /// <summary>
        /// Gets the mail merge filter data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <returns>Filter Data Step2.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Get exception.</exception>
        internal static WpaAutoMailMergeFilterSetup GetMailMergeFilterData(HttpRequest request, UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor)
        {
            WpaAutoMailMergeFilterSetup filterData = new WpaAutoMailMergeFilterSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = InputDocForFilterTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/templateid").InnerText = requestParams.TryGetValue("templateid", out string templateid) ? templateid : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/id").InnerText = requestParams.TryGetValue("id", out string id) ? id : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/FilterType").InnerText = requestParams.TryGetValue("FilterType", out string filterType) ? filterType : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/data").InnerText = requestParams.TryGetValue("data", out string data) ? data : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/filtername").InnerText = requestParams.TryGetValue("filtername", out string filtername) ? filtername : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/mode").InnerText = requestParams.TryGetValue("mode", out string mode) ? mode : string.Empty;

            autoMailMergeAdaptor.GetFilterData(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                filterData = xmlDocumentOut.OuterXml.DeserializeXML<WpaAutoMailMergeFilterSetup>();
            }

            return filterData;
        }

        /// <summary>
        /// Gets the people involved.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <returns>PersonInvolvedList.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Get exception.</exception>
        internal static PersonInvolvedList GetPeopleInvolved(UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor)
        {
            Document peopleInvolved = new Document();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = InputDocForPeopleInvolvedTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            autoMailMergeAdaptor.GetPeopleInvolved(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                peopleInvolved = xmlDocumentOut.OuterXml.DeserializeXML<Document>();
            }

            PersonInvolvedList personInvolvedList = new PersonInvolvedList();
            foreach (Person personList in peopleInvolved.GetPersonInvolvedList.PersonList)
            {
                personInvolvedList.Embedded.Codes.Add(new Codes { Id = personList.ID, Desc = personList.Name });
            }

            return personInvolvedList;
        }

        /// <summary>
        /// Gets the mail merge additional filter data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="objUserLogin">The object user login.</param>
        /// <param name="autoMailMergeAdaptor">The automatic mail merge adaptor.</param>
        /// <returns>Filer Data Step5.</returns>
        /// <exception cref="Claims.ExceptionTypes.RMAppException">Get Exception.</exception>
        internal static WpaAutoMailMergeAdditionalFilterSetup GetMailMergeAdditionalFilterData(HttpRequest request, UserLogin objUserLogin, IAutoMailMergeAdaptor autoMailMergeAdaptor)
        {
            WpaAutoMailMergeAdditionalFilterSetup filterData = new WpaAutoMailMergeAdditionalFilterSetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            XmlDocument xmlDocumentOut = new XmlDocument();
            string autoDiaryTemplateString = InputDocForAdditionalFilterTemplate();
            XmlDocument xmlTemplate = new XmlDocument();
            xmlTemplate.LoadXml(autoDiaryTemplateString);
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/templateid").InnerText = requestParams.TryGetValue("templateid", out string templateid) ? templateid : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/selectedformtemplateid").InnerText = requestParams.TryGetValue("selectedformtemplateid", out string selectedformtemplateid) ? selectedformtemplateid : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/filterID").InnerText = requestParams.TryGetValue("filterID", out string filterID) ? filterID : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/filtername").InnerText = requestParams.TryGetValue("filtername", out string filtername) ? filtername : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/mode").InnerText = requestParams.TryGetValue("mode", out string mode) ? mode : string.Empty;
            xmlTemplate.SelectSingleNode("WPAAutoMailMergeFilterSetup/data").InnerText = requestParams.TryGetValue("data", out string data) ? data : string.Empty;

            autoMailMergeAdaptor.GetAdditionalFilterData(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                filterData = xmlDocumentOut.OuterXml.DeserializeXML<WpaAutoMailMergeAdditionalFilterSetup>();
            }

            filterData.AvlBodyParts.Option?.RemoveAll(item => filterData.SelBodyParts.Option.Any(item2 => item.CategoryID == item2.CategoryID));
            return filterData;
        }

        /// <summary>
        /// Inputs the document for wizard template.
        /// </summary>
        /// <returns>Template.</returns>
        internal static string InputDocForWizardTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
         <AutoMailMergeWizard name='AutoMailMergeSetup'>
	         <DefId/>
	         <FollowUpId/>
	         <AutoMailMergeTemplate selectedid='' selectedname=''>
             </AutoMailMergeTemplate>
	         <AutoMailMergeName/>
	         <SendCalendarInvite/>
	         <AutoMailMergeDate/>
	         <Filters>
		     <AvlFilters/>
		     <SelectedFilters/>
	         </Filters>
	         <FollowUpCriteria>
		     <SendFollowupLetters/>
		     <AutoMailMergeSelFollowupTemplate/>
		     <DefaultUser selectedid='' selectedname=''/>
		     <SendDefaultFollowup/>
		     <DefaultXdays/>
		     <DefaultTemplateForFollowup selectedid='' selectedname=''/>
	         </FollowUpCriteria>
	         <TemplateTypeID/>
	         <TemplateFormID/>
	         <SelTempMergeList/>
	         <AvailableTemplateList/>
	         <SelectedTemplateList/>
	         <AutoMailMergeSelFormTemplate selectedid='' selectedname=''/>
	         <AvailableCategory>
		     <AvailableCategoryID/>
		     <AvailableCategoryName/>
	         </AvailableCategory>
	         <TempSpec>
		     <TempSpecFilterLevelList/>
		     <TempSpecFilterIDList/>
		     <TempSpecFilterNameList/>
	         </TempSpec>
	         <SelectedPersonInvoluedList/>
	         <DefendantValues/>
	         <ClaimantValues/>
	         <ExpertWitnessValues/>
	         <PersonInvolvedValues/>
	         <AdjusterValue/>
	         <CaseManagerValue/>
	         <createpdf/>
	         <PrinterName/>
	         <PaperBin/>
         </AutoMailMergeWizard>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Inputs the document for delete template.
        /// </summary>
        /// <returns>Template.</returns>
        internal static string InputDocForDeleteTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
               <AutoMailMergeId></AutoMailMergeId>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Inputs the document for automatic mail merge list template.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">view Type.</param>
        /// <returns>Template.</returns>
        internal static string InputDocForAutoMailMergeListTemplate(int pageSize, int start, string viewType)
        {
            XElement oTemplate = XElement.Parse($@"
               <AutoMailMergeList>
               <PageSize>{pageSize}</PageSize>
               <PageNo>{start}</PageNo>
               <ViewType>{viewType}</ViewType>
               </AutoMailMergeList>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Inputs the document for filter template.
        /// </summary>
        /// <returns>Template.</returns>
        internal static string InputDocForFilterTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
             <WPAAutoMailMergeFilterSetup>

             <AvlBodyParts/>

             <SelBodyParts/>

             <templateid/>

             <id/>

             <reviewtype></reviewtype>

             <filtername/>

             <SQLFill/>

             <FilterType/>

             <DefValue/>

             <data/>

             <mode/>

             <Database/>

             <AvailableTemplateList/>

             </WPAAutoMailMergeFilterSetup>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Inputs the document for additional filter template.
        /// </summary>
        /// <returns>Template.</returns>
        internal static string InputDocForAdditionalFilterTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
             <WPAAutoMailMergeFilterSetup>
	         <AvlBodyParts/>
	         <SelBodyParts/>
	         <templateid>1</templateid>
	         <selectedformtemplateid></selectedformtemplateid>
	         <filterID></filterID>
	         <filtername></filtername>
	         <mode></mode>
	         <data/>
             </WPAAutoMailMergeFilterSetup>
                    ");
            return oTemplate.ToString();
        }

        /// <summary>
        /// Inputs the document for people involved template.
        /// </summary>
        /// <returns>Template.</returns>
        internal static string InputDocForPeopleInvolvedTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
             <Document>
             <GetPersonInvolvedList/>
             <PageCount/>
             </Document>
                    ");
            return oTemplate.ToString();
        }

        private static IEnumerable<object> LoadResourceData(AutoMailMergeSetup autoMailMergeSetup, UserLogin objUserLogin, string authToken)
        {
            JObject jobject = null;
            using (var httpClient = new HttpClient())
            {
                ResourceData(objUserLogin, authToken, httpClient);
                var response = httpClient.GetAsync("pages/662/resources?format=all");
                GetResponseObject(autoMailMergeSetup, objUserLogin, ref jobject, response);
            }

            var resourceData = jobject["_embedded"].ToObject<Dictionary<string, object>>().Select(x => x.Value).Where(x => x != null);
            return resourceData;
        }

        private static string LoadResourceText(string key, IEnumerable<object> resourceData)
        {
            string returnText = string.Empty;
            var filteredResoureItem = ((JToken)resourceData.First()).ToObject<IDictionary<string, object>>().Where(x => x.Key.Contains(key)).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in filteredResoureItem)
            {
                returnText = ((JContainer)((JObject)item.Value).First).First.ToString();
            }

            return returnText;
        }

        private static void ResourceData(UserLogin objUserLogin, string authToken, HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri(objUserLogin.Configuration.GetValue<string>("ResourceAPIBaseUrl"));
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
            if (objUserLogin.Configuration.GetValue<bool>("CloudDeployed"))
            {
                httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(objUserLogin.ClientId.ToString()));
            }
        }

        /// <summary>
        /// Get Response Object.
        /// </summary>
        /// <param name="autoMailMergeWizard">The autoMailMergeWizard Object.</param>
        /// <param name="objUserLogin">The Userlogin Object.</param>
        /// <param name="jobject">The Json Object.</param>
        /// <param name="response">The respons of object.</param>
        private static void GetResponseObject(AutoMailMergeSetup autoMailMergeWizard, UserLogin objUserLogin, ref JObject jobject, System.Threading.Tasks.Task<HttpResponseMessage> response)
        {
            if (response.Result.IsSuccessStatusCode)
            {
                jobject = JsonConvert.DeserializeObject<JObject>(response.Result.Content.ReadAsStringAsync().Result);
            }
            else
            {
                ApiMessage objApiMessage = new ApiMessage
                {
                    Message = string.IsNullOrEmpty(response.Result.Content.ReadAsStringAsync().Result) ? Globalization.GetString("ResourceAPI.Get", objUserLogin.ClientId, objUserLogin.objUser.NlsCode.ToString()) + " - " + response.Result.ReasonPhrase : response.Result.Content.ReadAsStringAsync().Result,
                    Type = MessageType.ERROR,
                };
                autoMailMergeWizard.Errors.Add(objApiMessage);
            }
        }

        /// <summary>Formats the automatic mail merge setup.</summary>
        /// <param name="autoMailMergeWizard">The auto mail merge wizard data. </param>
        /// <returns>Formatted mail merge step data.</returns>
        private static AutoMailMergeSetup FormatAutoMailMergeSetup(AutoMailMergeWizard autoMailMergeWizard, IEnumerable<object> resourceData)
        {
            AutoMailMergeSetup autoMailMergeSetup = new AutoMailMergeSetup
            {
                AutoMailMergeId = autoMailMergeWizard.DefId,
                AutoMailMergeName = autoMailMergeWizard.AutoMailMergeName,
                FollowUpId = autoMailMergeWizard.FollowUpId,
                SelectedAutoMailMergeTemplateId = autoMailMergeWizard.AutoMailMergeTemplate.Selectedid,
                CaseManagerValue = autoMailMergeWizard.CaseManagerValue,
                AdjusterValue = autoMailMergeWizard.AdjusterValue,
                AvailableAutoMailMergeFormTemplateList = LoadAvailableTemplateListFiters(ref autoMailMergeWizard, resourceData),
                SendFollowUpLettersOption = LoadSendFollowUpLettersOption(resourceData),
            };
            LoadStep1Details(ref autoMailMergeSetup, autoMailMergeWizard);
            LoadStep2Details(ref autoMailMergeSetup, autoMailMergeWizard);
            LoadStep3Details(ref autoMailMergeSetup, autoMailMergeWizard);
            LoadStep4Details(ref autoMailMergeSetup, autoMailMergeWizard);
            LoadStep5Details(ref autoMailMergeSetup, autoMailMergeWizard);
            LoadStep6Details(ref autoMailMergeSetup, autoMailMergeWizard);
            return autoMailMergeSetup;
        }

        /// <summary>Loads the send follow up letters option.</summary>
        /// <returns>Follow Up Letters Option.</returns>
        private static List<ComboItems> LoadSendFollowUpLettersOption(IEnumerable<object> resourceData)
        {
            List<ComboItems> sendFollowUpLettersOptions = new List<ComboItems>
            {
                new ComboItems() { Label = LoadResourceText("lblYes", resourceData), Value = "1" },
                new ComboItems() { Label = LoadResourceText("lblNo", resourceData), Value = "0" },
            };
            return sendFollowUpLettersOptions;
        }

        /// <summary>
        /// Loads the step6 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep6Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step6Details = new Step6Details
            {
                PersonInvolvedValues = autoMailMergeWizard.PersonInvolvedValues,
                ClaimaintValues = autoMailMergeWizard.ClaimantValues,
                ExpertWitnessValues = autoMailMergeWizard.ExpertWitnessValues,
                DefendantValues = autoMailMergeWizard.DefendantValues,
            };
        }

        /// <summary>
        /// Loads the step5 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep5Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step5Details = new Step5Details
            {
                SelectedAutoMailMergeFormTemplateId = autoMailMergeWizard.AutoMailMergeSelFormTemplate.Selectedid,
                SendCalendarInvite = autoMailMergeWizard.SendCalendarInvite != "0",
            };
        }

        /// <summary>
        /// Loads the step4 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep4Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step4Details = new Step4Details
            {
                SendDefaultFollowUpLetters = autoMailMergeWizard.FollowUpCriteria.SendDefaultFollowupString,
                DefaultDays = autoMailMergeWizard.FollowUpCriteria.DefaultXdaysString,
                DefaultTemplateForFollowUpId = autoMailMergeWizard.FollowUpCriteria.DefaultTemplateForFollowup.Selectedid,
            };
        }

        /// <summary>
        /// Loads the step3 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep3Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step3Details = new Step3Details
            {
                SendFollowUpLetters = autoMailMergeWizard.FollowUpCriteria.SendFollowupLetters,
                DefaultUser = string.IsNullOrEmpty(autoMailMergeWizard.FollowUpCriteria.DefaultUser.Selectedid) ? null : new Claims.Models.Users() { Id = Conversion.ConvertStrToInteger(autoMailMergeWizard.FollowUpCriteria.DefaultUser.Selectedid), Name = autoMailMergeWizard.FollowUpCriteria.DefaultUser.Selectedname },
            };
            List<GridLevel> gridList = new List<GridLevel>();
            int count = 1;
            autoMailMergeWizard.FollowUpCriteria.AutoMailMergeSelFollowupTemplate.Level.ForEach(level => gridList.Add(new GridLevel { RowId = count++, FollowUpTemplateDays = Conversion.ConvertStrToInteger(level.Followupdays), FollowUpTemplateValue = level.Selectedid, FollowUpTemplateName = level.Selectedname }));
            autoMailMergeSetup.Step3Details.Embedded.Level = gridList;
        }

        /// <summary>
        /// Loads the step2 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep2Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step2Details = new Step2Details
            {
                AvailableFilters = autoMailMergeWizard.Filters.AvlFilters.Level,
                SelectedFlters = autoMailMergeWizard.Filters.SelectedFilters.Level,
            };
        }

        /// <summary>
        /// Loads the step1 details.
        /// </summary>
        /// <param name="autoMailMergeSetup">The automatic mail merge setup.</param>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        private static void LoadStep1Details(ref AutoMailMergeSetup autoMailMergeSetup, AutoMailMergeWizard autoMailMergeWizard)
        {
            autoMailMergeSetup.Step1Details = new Step1Details
            {
                AutoMailMergeDate = Conversion.GetDate(autoMailMergeWizard.AutoMailMergeDate),
            };
            List<ComboItems> list = new List<ComboItems>();
            autoMailMergeWizard.AutoMailMergeTemplate.Level.ForEach(code => list.Add(new ComboItems { Label = code.Name, Value = code.Value }));
            autoMailMergeSetup.Step1Details.AutoMailMergeTemplate = list;
        }

        /// <summary>
        /// Loads the codes list.
        /// </summary>
        /// <param name="entityCodes">The entity codes.</param>
        /// <returns> Formatted entityCodes.</returns>
        private static List<Codes> LoadCodesList(List<Option2> entityCodes)
        {
            List<Codes> codes = new List<Codes>();
            if (entityCodes.Count > 0)
            {
                entityCodes.ForEach(code => codes.Add(new Codes { Id = code.ID, Desc = code.Description, ShortCode = code.ShortCode }));
            }

            return codes;
        }

        /// <summary>
        /// Loads the persons list.
        /// </summary>
        /// <param name="entityCodes">The entity codes.</param>
        /// <returns>Formatted PersonsList.</returns>
        private static List<Codes> LoadPersonsList(List<Person> entityCodes)
        {
            List<Codes> codes = new List<Codes>();
            if (entityCodes.Count > 0)
            {
                entityCodes.ForEach(code => codes.Add(new Codes { Id = code.ID, Desc = code.Name }));
            }

            return codes;
        }

        /// <summary>
        /// Loads the available template list fiters.
        /// </summary>
        /// <param name="autoMailMergeWizard">The automatic mail merge wizard.</param>
        /// <returns>AvailableTemplateListFiters.</returns>
        private static List<Template> LoadAvailableTemplateListFiters(ref AutoMailMergeWizard autoMailMergeWizard, IEnumerable<object> resourceData)
        {
            if (autoMailMergeWizard.AvailableTemplateList.Template.Count > 0)
            {
                string[] displayCategory;
                string sDisplayCategoryValue = string.Empty;
                foreach (Template template in autoMailMergeWizard.AvailableTemplateList.Template)
                {
                    sDisplayCategoryValue = template.DisplayCategory;
                    displayCategory = sDisplayCategoryValue.Split(',');
                    foreach (string sDisplayName in displayCategory)
                    {
                        List<Option1> templatefilterList = AddTemplateFilterForDisplayName(sDisplayName, template.AvlTemplateFilterList, resourceData);
                        template.AvlTemplateFilterList.AddRange(templatefilterList);
                        template.EnableRoles = LoadEnableRoles(template);
                    }
                }
            }

            if (!string.IsNullOrEmpty(autoMailMergeWizard.AutoMailMergeSelFormTemplate.Selectedid))
            {
                string tempId = autoMailMergeWizard.AutoMailMergeSelFormTemplate.Selectedid;
                Template template = autoMailMergeWizard.AvailableTemplateList.Template.Find(x => x.TemplateId.Equals(tempId));
                autoMailMergeWizard.AvailableTemplateList.Template.Remove(template);

                foreach (Template template1 in autoMailMergeWizard.SelectedTemplateList.Template)
                {
                    Option1 option = template.AvlTemplateFilterList.Find(x => x.Value.Equals(Conversion.ConvertStrToInteger(template1.SelectedFilterID)));
                    if (option != null)
                    {
                        template.SelTemplateFilterList.Add(new Option1 { Data = template1.Data, Text = option.Text, Value = option.Value });
                        template.AvlTemplateFilterList.Remove(option);
                    }
                }

                autoMailMergeWizard.AvailableTemplateList.Template.Add(template);
            }

            return autoMailMergeWizard.AvailableTemplateList.Template.Where(template => template != null).ToList();
        }

        /// <summary>
        /// Loads the enable roles.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <returns>EnableRoles value.</returns>
        private static EnableRoles LoadEnableRoles(Template template)
        {
            string[] displayCategory = template.DisplayCategory.Split(',');
            EnableRoles enableRoles = new EnableRoles();
            foreach (string displayName in displayCategory)
            {
                if (displayName.Contains("Person Involved"))
                {
                    enableRoles.PersonInvolved = true;
                }
                else if (displayName.Contains("Claimant") || displayName.Contains("Claimant Supplemental"))
                {
                    enableRoles.Claimaint = true;
                }
                else if (displayName.Contains("Case Manager") || displayName.Contains("Case Manager Notes"))
                {
                    enableRoles.CaseManager = true;
                }
                else if (displayName.Contains("Adjuster") || displayName.Contains("Adjuster Text"))
                {
                    enableRoles.Adjuster = true;
                }
                else if (displayName.Contains("Defendant") || displayName.Contains("Defendant Supplemental"))
                {
                    enableRoles.Defendant = true;
                }
                else if (displayName.Contains("Expert"))
                {
                    enableRoles.ExpertWitness = true;
                }
            }

            return enableRoles;
        }

        /// <summary>Sets the display type of the category.</summary>
        /// <param name="sDisplayName">Display name of template.</param>
        /// <returns>Display category type.</returns>
        private static DisplayCategoryType SetDisplayCategoryType(string sDisplayName)
        {
            DisplayCategoryType displayCategoryType;
            if (sDisplayName.Contains("Litigation") || sDisplayName.Contains("Litigation Supplemental"))
            {
                displayCategoryType = DisplayCategoryType.Litigation;
            }
            else if (sDisplayName.Contains("Subrogation Supplemental") || sDisplayName.Contains("Subrogation Info") || sDisplayName.Contains("Subrogation Financial"))
            {
                displayCategoryType = DisplayCategoryType.Subrogation;
            }
            else if (sDisplayName.Contains("Liability Info") || sDisplayName.Contains("Liability Damage Type") || sDisplayName.Contains("Liability Supplemental"))
            {
                displayCategoryType = DisplayCategoryType.Liability;
            }
            else if (sDisplayName.Contains("Treatment Plan"))
            {
                displayCategoryType = DisplayCategoryType.Treatment;
            }
            else if (sDisplayName.Contains("Property Information") || sDisplayName.Contains("Property Salvage Info") || sDisplayName.Contains("Property Info") || sDisplayName.Contains("Property Supplemental"))
            {
                displayCategoryType = DisplayCategoryType.Property;
            }
            else if (sDisplayName.Contains("Claimant") || sDisplayName.Contains("Claimant Supplementals"))
            {
                displayCategoryType = DisplayCategoryType.Claimant;
            }
            else if (sDisplayName.Contains("Defendant") || sDisplayName.Contains("Defendant Supplementals"))
            {
                displayCategoryType = DisplayCategoryType.Defendant;
            }
            else
            {
                displayCategoryType = DisplayCategoryType.Default;
            }

            return displayCategoryType;
        }

        /// <summary>
        /// Adds the display name of the template filter for.
        /// </summary>
        /// <param name="sDisplayName">Display name of the s.</param>
        /// <param name="templateFilterList">The template filter list.</param>
        /// <returns>Filer List for a template.</returns>
        private static List<Option1> AddTemplateFilterForDisplayName(string sDisplayName, List<Option1> templateFilterList, IEnumerable<object> resourceData)
        {
            List<Option1> list = new List<Option1>();
            DisplayCategoryType displayCategoryType = SetDisplayCategoryType(sDisplayName);
            switch (displayCategoryType)
            {
                case DisplayCategoryType.Litigation:
                    if (!templateFilterList.Exists(x => x.Value.Equals(1)))
                    {
                    Option1 item = new Option1
                    {
                        Text = LoadResourceText("litType", resourceData),
                        Value = 1,
                    };
                    list.Add(item);
                    Option1 item2 = new Option1
                    {
                        Text = LoadResourceText("litStatus", resourceData),
                        Value = 2,
                    };
                    list.Add(item2);
                    }

                    break;
                case DisplayCategoryType.Subrogation:
                    if (!templateFilterList.Exists(x => x.Value.Equals(3)))
                    {
                    Option1 item = new Option1
                    {
                        Text = LoadResourceText("subType", resourceData),
                        Value = 3,
                    };
                    list.Add(item);
                    Option1 item2 = new Option1
                    {
                        Text = LoadResourceText("subStatus", resourceData),
                        Value = 4,
                    };
                    list.Add(item2);
                    Option1 item3 = new Option1
                    {
                        Text = LoadResourceText("subDesc", resourceData),
                        Value = 5,
                    };
                    list.Add(item3);
                    }

                    break;
                case DisplayCategoryType.Liability:
                    if (!templateFilterList.Exists(x => x.Value.Equals(6)))
                    {
                    Option1 item = new Option1
                    {
                        Text = LoadResourceText("liaTypes", resourceData),
                        Value = 6,
                    };
                    list.Add(item);
                    }

                    break;
                case DisplayCategoryType.Treatment:
                    if (!templateFilterList.Exists(x => x.Value.Equals(7)))
                    {
                    Option1 item = new Option1
                    {
                        Text = LoadResourceText("planStatus", resourceData),
                        Value = 7,
                    };
                    list.Add(item);
                    }

                    break;
                case DisplayCategoryType.Property:
                    if (!templateFilterList.Exists(x => x.Value.Equals(8)))
                    {
                        Option1 item = new Option1 { Text = LoadResourceText("propType", resourceData), Value = 8, };
                        list.Add(item);
                    }

                    break;
                case DisplayCategoryType.Claimant:
                    if (!templateFilterList.Exists(x => x.Value.Equals(9)))
                    {
                        Option1 item = new Option1 { Text = LoadResourceText("claimType", resourceData), Value = 9, };
                        list.Add(item);
                    }

                    break;
                case DisplayCategoryType.Defendant:
                    if (!templateFilterList.Exists(x => x.Value.Equals(10)))
                    {
                        Option1 item = new Option1 { Text = LoadResourceText("defType", resourceData), Value = 10, };
                        list.Add(item);
                    }

                    break;
            }

            return list;
        }
    }
}
