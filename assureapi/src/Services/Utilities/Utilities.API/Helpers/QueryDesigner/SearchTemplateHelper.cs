// <copyright file="SearchTemplateHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.QueryDesigner
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models.QueryDesigner;

    /// <summary>
    /// SearchTemplateHelper.
    /// </summary>
    public static class SearchTemplateHelper
    {
        /// <summary>
        /// Load Search Template.
        /// </summary>
        /// <param name="pageId">The PageId.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="pageSize">Records Per page.</param>
        /// <param name="start">Start.</param>
        /// <param name="viewType">View Type.</param>
        /// <param name="catId">CatId.</param>
        /// <returns>Load the search template.</returns>
        internal static XmlDocument LoadSearchTemplate(string pageId, string languageCode, int pageSize = 0, int start = 0, string viewType = "", string catId = "0")
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XmlElement objElement;
            XElement templateObject = XElement.Parse($@" 
                                                    <Document>
                        <form>
                            <group>
                                <ViewID/>
                                <SearchView/> 
                                <LangId></LangId>  
                                <PageId></PageId>
                                <PageSize>{pageSize}</PageSize>
                                <PageNo>{start}</PageNo>
                                <ViewType>{viewType}</ViewType>
                                <CatId>{catId}</CatId>
                            </group>
                        </form>
                      </Document>
                                                   ");

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            objElement = GetInnerText(xmlNodeDoc, "Document/form/group/PageId");
            objElement.InnerXml = pageId;

            objElement = GetInnerText(xmlNodeDoc, "Document/form/group/LangId");
            objElement.InnerXml = languageCode;

            return xmlNodeDoc;
        }

        /// <summary>
        /// Load Search list.
        /// </summary>
        /// <param name="xmlString">The xml string.</param>
        /// <returns>Load the Search list.</returns>
        internal static QuerySearchListResponse LoadSearchlistResponse(string xmlString)
        {
            QuerySearchListResponse querySearchListResponse = new QuerySearchListResponse();
            SearchView menu = new SearchView();
            List<SearchItem> menuItems = new List<SearchItem>();
            XDocument xmlDocument = XDocument.Parse(xmlString);
            List<XNode> element = xmlDocument.Descendants("SearchView").DescendantNodes().Distinct().ToList();

            if (element != null)
            {
                SearchItem lastMenuItem = new SearchItem();
                foreach (XNode x in element)
                {
                    SearchItem item = new SearchItem();
                    XElement xItem = (XElement)x;
                    item.CatName = xItem.Attribute("CatName")?.Value;
                    item.CatTitle = xItem.Attribute("CatTitle")?.Value;
                    item.CatId = xItem.Attribute("CatId")?.Value;
                    item.SearchId = xItem.Attribute("SearchId")?.Value;
                    item.SearchName = xItem.Attribute("SearchName")?.Value;

                    if (!string.IsNullOrEmpty(item.CatName))
                    {
                        item.SearchCategoryList = new List<SearchItem>();
                        lastMenuItem = item;
                        menuItems.Add(item);
                    }

                    lastMenuItem.SearchCategoryList.Add(item);
                }

                menu.SearchCategory = menuItems.Where(x => x.SearchCategoryList.Count > 0).ToList();
            }

            querySearchListResponse.Embedded = menu;
            return querySearchListResponse;
        }

        /// <summary>
        /// FillAdminTrackingStep.
        /// </summary>
        /// <param name="xmlNodeDoc">The xml document.</param>
        /// <param name="searchStepInput">The Searchstepinput.</param>
        internal static void FillAdminTrackingStep(ref XmlDocument xmlNodeDoc, SearchStepInput searchStepInput)
        {
            XmlElement objElement;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/AdmTableSelectedId");
            objElement.InnerXml = searchStepInput.SelectedAdminTable;
        }

        /// <summary>
        /// Step 2.
        /// </summary>
        /// <param name="xmlNodeDoc">The Xml Document.</param>
        /// <param name="searchStepInput">The SearchStep Input.</param>
        internal static void FillStep2(ref XmlDocument xmlNodeDoc, SearchStepInput searchStepInput)
        {
            XmlElement objElement;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/Label2");
            objElement.InnerXml = searchStepInput.SelectedSearchType.ToString();

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/OriginalType");
            objElement.InnerXml = searchStepInput.SelectedSearchType.ToString();

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/SelectedSearchTypeId");
            objElement.InnerXml = searchStepInput.SelectedSearchType.ToString();

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/SearchName");
            objElement.InnerXml = searchStepInput.SearchName;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/SearchDesc");
            objElement.InnerXml = searchStepInput.SearchDescription;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/DefaultChkboxValue");
            objElement.InnerXml = searchStepInput.IsVoidFlagEnabled ? "True" : "False";

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/ChkDynamicSearch");
            objElement.InnerXml = searchStepInput.IsDynamicSearch ? "True" : "False";
        }

        /// <summary>
        /// Step 3.
        /// </summary>
        /// <param name="xmlNodeDoc">The Xml Document.</param>
        /// <param name="searchStepInput">The Search Step Input.</param>
        internal static void FillStep3(ref XmlDocument xmlNodeDoc, SearchStepInput searchStepInput)
        {
            XmlElement objElement;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/FldsAvlSrch");
            objElement.InnerXml = searchStepInput.SelectedSearchCategory;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/FldsToSrch");
            objElement.InnerXml = searchStepInput.SelectedFieldstoSearch;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/SrchList");
            objElement.InnerXml = searchStepInput.SelectedFieldstoSearch;
        }

        /// <summary>
        /// Step 4.
        /// </summary>
        /// <param name="xmlNodeDoc">The Xml Document.</param>
        /// <param name="searchStepInput">The Search Step Input.</param>
        internal static void FillStep4(ref XmlDocument xmlNodeDoc, SearchStepInput searchStepInput)
        {
            XmlElement objElement;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/FldsAvlDisp");
            objElement.InnerXml = searchStepInput.SelectedDisplayCategory;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/FldsToDisp");
            objElement.InnerXml = searchStepInput.SelectedFieldstoSearch;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/DispList");
            objElement.InnerXml = searchStepInput.SelectedFieldstoDisplay;
        }

        /// <summary>
        /// Step 5.
        /// </summary>
        /// <param name="xmlNodeDoc">The Xml Document.</param>
        /// <param name="searchStepInput">The Search Step Input.</param>
        internal static void FillStep5(ref XmlDocument xmlNodeDoc, SearchStepInput searchStepInput)
        {
            XmlElement objElement;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/AllUsers");
            objElement.InnerXml = searchStepInput.AllowAllUsers ? "AllUsers" : "SelectUsers";

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/AllUsersSelected");
            objElement.InnerXml = searchStepInput.AllowAllUsers ? "1" : "0";

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/SelectUsersSelected");
            objElement.InnerXml = searchStepInput.AllowAllUsers ? "0" : "1";

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/UserGroupList");
            objElement.InnerXml = searchStepInput.SelectedUserGroups;
        }

        /// <summary>
        /// Load SearchWizard Template.
        /// </summary>
        /// <param name="searchPageId">The Search PageId.</param>
        /// <param name="languageCode">The Language Code.</param>
        /// <param name="viewId">The ViewId.</param>
        /// <returns>Load the Search Wizard Template.</returns>
        internal static XmlDocument LoadSearchWizardTemplate(string searchPageId, string languageCode, string viewId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XmlElement objElement;
            XElement templateObject = XElement.Parse(@" 
                                                   <Document>
                          <SearchWizard>
                                <ViewID></ViewID> 
                                <SearchName></SearchName> 
                                <SearchDesc></SearchDesc>
                                <DefaultChkboxValue></DefaultChkboxValue>
                                <ChkDynamicSearch></ChkDynamicSearch>
                                <AdmTable sysname=''></AdmTable> 
                                <AdmTableSelectedId></AdmTableSelectedId>
                                <Label3></Label3>         
                                <SearchType></SearchType> 
                                <SelectedSearchTypeId></SelectedSearchTypeId> 
                                    <OriginalType></OriginalType>
                                    <Label2></Label2> 
                                    <ChkDisplay>False</ChkDisplay> 
                                    <FldsAvlSrch></FldsAvlSrch> 
                                    <FldsAvlDisp></FldsAvlDisp> 
                                        <FldsToSrch></FldsToSrch> 
                                        <SrchList></SrchList> 
                                        <FldsToDisp></FldsToDisp> 
                                    <DispList></DispList> 
                                    <AllUsersSelected></AllUsersSelected> 
                                    <AllUsers></AllUsers>
                                    <SelectUsersSelected></SelectUsersSelected>
                                    <Users><listrow /></Users> 
                                    <Groups><listrow /></Groups>
                                    <UsersPermitted><listrow /></UsersPermitted>
                                    <GroupsPermitted><listrow /></GroupsPermitted>
                                    <UserGroupList></UserGroupList>
                                <Step2FirstAccess>true</Step2FirstAccess>
                                <Step3FirstAccess>true</Step3FirstAccess>
                                <Step4FirstAccess>true</Step4FirstAccess>
                                <Step5FirstAccess>true</Step5FirstAccess>
                                <LangId></LangId>  
                                <PageId></PageId>                              
                          </SearchWizard>
                      </Document>
                                                   ");

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/ViewID");
            objElement.InnerXml = viewId;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/PageId");
            objElement.InnerXml = searchPageId;

            objElement = GetInnerText(xmlNodeDoc, "Document/SearchWizard/LangId");
            objElement.InnerXml = languageCode;

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get inner text.
        /// </summary>
        /// <param name="xmlNodeDoc">The xml document.</param>
        /// <param name="path">The xml path.</param>
        /// <returns>The innertext object.</returns>
        private static XmlElement GetInnerText(XmlDocument xmlNodeDoc, string path)
        {
            return (XmlElement)xmlNodeDoc.SelectSingleNode(path);
        }
    }
}