// <copyright file="UtilitySearchHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Hosting;
    using Utilities.Application.Models;

    /// <summary>
    /// UtilitySearchHelper Helper.
    /// </summary>
    public class UtilitySearchHelper : IUtilitySearch
    {
        /// <summary>
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new ();

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private IWebHostEnvironment hostingEnv;

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// Method will be used to get section list.
        /// </summary>
        /// <param name="key">key.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>section.</returns>
        public SectionList GetSectionList(string key, UserLogin userLogin)
        {
            StringBuilder query = new ();
            Dictionary<string, object> dictParams = new ();
            try
            {
                if (userLogin.objRiskmasterDatabase.DbType == Claims.Db.eDatabaseType.DBMS_IS_ORACLE)
                {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME  FROM LOCAL_RESOURCE")
                            .Append($" WHERE (LANGUAGE_ID = {userLogin.objUser.NlsCode} OR LANGUAGE_ID = 1033) AND DATA_SOURCE_ID = 0  AND RESOURCE_TYPE = 0 AND SECTION_NAME IS NOT NULL AND SUBSECTION_NAME IS NOT NULL")
                            .Append(" AND UPPER(RESOURCE_VALUE) LIKE ~key~");
                        dictParams.Add("key", $"%{key.ToUpper()}%");
                }
                else
                {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME FROM LOCAL_RESOURCE")
                        .Append($" WHERE (LANGUAGE_ID = {userLogin.objUser.NlsCode} OR LANGUAGE_ID = 1033) AND DATA_SOURCE_ID = 0 AND RESOURCE_TYPE = 0 AND SECTION_NAME IS NOT NULL AND SUBSECTION_NAME IS NOT NULL")
                        .Append(" AND RESOURCE_VALUE LIKE ~key~");
                        dictParams.Add("key", $"%{key}%");
                }

                SectionList sectionList = this.SectionList(userLogin, query.ToString(), dictParams);
                return sectionList;
            }
            catch (RMAppException)
            {
                throw new RMAppException(Globalization.GetString("GlobalSearch.Get.Error", userLogin.ClientId));
            }
        }

        private static void AddSectionDetails(int pageidentifier, SectionList secList, DbReader oDBReader, List<XNode> elements, SysSettings sysSettings, UserLogin userLogin)
        {
            XElement element = elements[0] as XElement;
            string sysModuleName = element.Attribute("sysModuleName").Value;
            if (!MenuHelper.IsAllowed(sysModuleName, sysSettings, userLogin))
            {
                return;
            }

            SectionDetails sectionDetails = new ()
            {
                Href = element.Attribute("href").Value,
                Title = element.Attribute("title").Value,
                PageId = pageidentifier,
                Name = oDBReader.GetString("RESOURCE_VALUE"),
                Value = oDBReader.GetString("RESOURCE_VALUE"),
                Section = oDBReader.GetString("SECTION_NAME").ToLower(),
                SubSection = oDBReader.GetString("SUBSECTION_NAME").ToLower(),
                ResourceKey = oDBReader.GetString("RESOURCE_KEY"),
                LanguageId = oDBReader.GetInt("LANGUAGE_ID"),
            };
            secList.List.Add(sectionDetails);
        }

        private static void FormatSectionResult(UserLogin userLogin, SectionList secList)
        {
            LocalCache localCache = new (userLogin.ConnectionStrings.ViewDataSource, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            secList.List.ForEach(sec =>
            {
                SearchSectionResult(sec, userLogin, localCache);
            });
        }

        private static string GetSection(SectionDetails objSectionDetails, UserLogin userLogin, LocalCache localCache)
        {
            return localCache.GetSectionValue(objSectionDetails.Section.ToLower(), userLogin.objUser.NlsCode, objSectionDetails.PageId);
        }

        private static string GetSubSection(SectionDetails objSectionDetails, UserLogin userLogin, LocalCache localCache)
        {
            return localCache.GetLocalResourceValue(objSectionDetails.SubSection.ToLower(), userLogin.objUser.NlsCode, objSectionDetails.PageId);
        }

        private static SectionList GroupNameExists(int pageidentifier, SectionList objSectionList, List<XNode> elements, DbReader oDBReader, UserLogin userLogin, SysSettings sysSettings)
        {
            foreach (XNode element in elements)
            {
                XElement xItem = element as XElement;
                string sysModuleName = xItem.Attribute("sysModuleName").Value;
                if (!MenuHelper.IsAllowed(sysModuleName, sysSettings, userLogin))
                {
                    continue;
                }

                SectionDetails objSectionDetails = new ()
                {
                    Href = xItem.Attribute("href").Value,
                    Title = xItem.Attribute("title").Value,
                    GroupName = xItem.Attribute("groupname").Value,
                    PageId = pageidentifier,
                    Value = oDBReader.GetString("RESOURCE_VALUE"),
                    Section = oDBReader.GetString("SECTION_NAME").ToLower(),
                    SubSection = oDBReader.GetString("SUBSECTION_NAME").ToLower(),
                    ResourceKey = oDBReader.GetString("RESOURCE_KEY").ToLower(),
                    LanguageId = oDBReader.GetInt("LANGUAGE_ID"),
                    IsGroup = true,
                };
                objSectionList.List.Add(objSectionDetails);
            }

            return objSectionList;
        }

        private static void SearchSectionResult(SectionDetails objSectionDetails, UserLogin userLogin, LocalCache localCache)
        {
            string tabsection = GetSection(objSectionDetails, userLogin, localCache);
            string listsection = GetSubSection(objSectionDetails, userLogin, localCache);
            if (objSectionDetails.IsGroup)
            {
                objSectionDetails.Name = objSectionDetails.ResourceKey.ToLower() == objSectionDetails.SubSection.ToLower()
                    ? $"{tabsection}->{objSectionDetails.Value} (LOB-{objSectionDetails.Title})"
                    : $"{tabsection}->{listsection}->{objSectionDetails.Value} (LOB-{objSectionDetails.Title})";
            }
            else if (!string.IsNullOrEmpty(tabsection) && !string.IsNullOrEmpty(listsection))
            {
                objSectionDetails.Name = objSectionDetails.ResourceKey.Equals(objSectionDetails.SubSection, StringComparison.InvariantCultureIgnoreCase)
                    ? $"{tabsection}->{objSectionDetails.Name}"
                    : $"{tabsection}->{listsection}->{objSectionDetails.Name}";
            }// screens having only mat-tab
            else if (!string.IsNullOrEmpty(tabsection))
            {
                objSectionDetails.Name = $"{tabsection}->{objSectionDetails.Name}";
            } // screens having only claims-list
            else if (!string.IsNullOrEmpty(listsection))
            {
                objSectionDetails.Name = $"{listsection}->{objSectionDetails.Name}";
            }
            else
            {
                objSectionDetails.Name = objSectionDetails.Value;
            }
        }

        /// <summary>
        /// Gets Utility Menu.
        /// </summary>
        private XDocument GetUtilitiesMenuDoc()
        {
            lock (LockObject)
            {
                this.xDoc ??= XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "UXMDIMenu.xml")));
                return this.xDoc;
            }
        }

        private SectionList SectionList(UserLogin userLogin, string query, Dictionary<string, object> dictParams)
        {
            int pageidentifier = 0;
            SectionList secList = new ();
            SysSettings sysSettings = new (userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            using (DbReader oDBReader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.ViewDataSource, query, dictParams))
            {
                this.hostingEnv = userLogin.HostEnvironment;
                while (oDBReader.Read())
                {
                    pageidentifier = oDBReader.GetInt32("PAGE_ID");
                    List<XNode> elements = this.GetUtilitiesMenuDoc().Descendants("item").Where(e => e.Attribute("pageid") != null &&
                                            string.Equals(e.Attribute("pageid").Value, Convert.ToString(pageidentifier), StringComparison.InvariantCultureIgnoreCase)).DescendantNodesAndSelf().Distinct().ToList();
                    if (elements != null && elements.Count > 0)
                    {
                        string groupName = ((XElement)new List<XNode>(elements)[0]).Attribute("groupname") != null ? ((XElement)new List<XNode>(elements)[0]).Attribute("groupname").Value : string.Empty;
                        if (!string.IsNullOrEmpty(groupName))
                        {
                            secList = GroupNameExists(pageidentifier, secList, elements, oDBReader, userLogin, sysSettings);
                        }
                        else
                        {
                            AddSectionDetails(pageidentifier, secList, oDBReader, elements, sysSettings, userLogin);
                        }
                    }
                }
            }

            List<SectionDetails> details = secList.List.FindAll(x => x.LanguageId == userLogin.objUser.NlsCode);
            IEnumerable<SectionDetails> itemsToBeRemoved = secList.List.Where(x => details.Exists(y => y.ResourceKey == x.ResourceKey && y.PageId == x.PageId && x.LanguageId != userLogin.objUser.NlsCode));
            secList.List = secList.List.FindAll(x => !itemsToBeRemoved.Contains(x));
            FormatSectionResult(userLogin, secList);

            return secList;
        }
    }
}