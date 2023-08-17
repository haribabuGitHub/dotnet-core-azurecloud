// <copyright file="UtilitySearchHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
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
        private static readonly object LockObject = new object();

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
        /// <param name="hosting">hosting.</param>
        /// <param name="viewDataSource">viewDataSource.</param>
        /// <param name="key">key.</param>
        /// <param name="pageId">pageId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>section.</returns>
        public SectionList GetSectionList(IWebHostEnvironment hosting, string viewDataSource, string key, int pageId, UserLogin userLogin)
        {
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                if (userLogin.objRiskmasterDatabase.DbType == Claims.Db.eDatabaseType.DBMS_IS_ORACLE)
                {
                    if (pageId > 0)
                    {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME  FROM LOCAL_RESOURCE")
                        .Append(" WHERE PAGE_ID = " + pageId + "AND LANGUAGE_ID = 1033 AND DATA_SOURCE_ID = 0  AND RESOURCE_TYPE = 0 AND SECTION_NAME <> 'NULL' AND SUBSECTION_NAME != 'NULL'")
                        .Append(" AND UPPER(RESOURCE_VALUE) LIKE ~key~");
                        dictParams.Add("key", $"%{key.ToUpper()}%");
                    }
                    else
                    {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME  FROM LOCAL_RESOURCE")
                            .Append(" WHERE LANGUAGE_ID = 1033 AND DATA_SOURCE_ID = 0  AND RESOURCE_TYPE = 0 AND SECTION_NAME <> 'NULL' AND SUBSECTION_NAME != 'NULL'")
                            .Append(" AND UPPER(RESOURCE_VALUE) LIKE ~key~");
                        dictParams.Add("key", $"%{key.ToUpper()}%");
                    }
                }
                else
                {
                    if (pageId > 0)
                    {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME FROM LOCAL_RESOURCE")
                        .Append(" WHERE PAGE_ID = " + pageId + " AND LANGUAGE_ID = 1033 AND DATA_SOURCE_ID = 0 AND RESOURCE_TYPE = 0 AND SECTION_NAME <> 'NULL' AND SUBSECTION_NAME != 'NULL'")
                        .Append(" AND RESOURCE_VALUE LIKE ~key~");
                        dictParams.Add("key", $"%{key}%");
                    }
                    else
                    {
                        query.Append("SELECT PAGE_ID, DATA_SOURCE_ID, LANGUAGE_ID , RESOURCE_KEY, RESOURCE_TYPE , RESOURCE_VALUE, SECTION_NAME, KEYWORDS, SUBSECTION_NAME FROM LOCAL_RESOURCE")
                        .Append(" WHERE LANGUAGE_ID = 1033 AND DATA_SOURCE_ID = 0 AND RESOURCE_TYPE = 0 AND SECTION_NAME <> 'NULL' AND SUBSECTION_NAME != 'NULL'")
                        .Append(" AND RESOURCE_VALUE LIKE ~key~");
                        dictParams.Add("key", $"%{key}%");
                    }
                }

                SectionList sectionList = this.SectionList(hosting, viewDataSource, query.ToString(), dictParams, pageId);
                return sectionList;
            }
            catch (RMAppException)
            {
                throw new RMAppException(Globalization.GetString("GlobalSearch.Get.Error", userLogin.ClientId));
            }
        }

        private SectionList SectionList(IWebHostEnvironment hosting, string viewDataSource,string query, Dictionary<string, object> dictParams,int pageId)
        {
            int pageidentifier = 0;
            SectionList secList = new SectionList();
            using (DbReader oDBReader = DbFactory.ExecuteReader(viewDataSource, query, dictParams))
            {
                this.hostingEnv = hosting;
                while (oDBReader.Read())
                {
                    pageidentifier = oDBReader.GetInt32("PAGE_ID");
                    List<XNode> element = this.GetUtilitiesMenuDoc().Descendants("item").Where(e => e.Attribute("pageid") != null &&
                                            string.Equals(e.Attribute("pageid").Value, Convert.ToString(pageidentifier), StringComparison.InvariantCultureIgnoreCase)).DescendantNodesAndSelf().Distinct().ToList();
                    if (element != null)
                    {
                        string groupName = ((XElement)new List<XNode>(element)[0]).Attribute("groupname") != null ? ((XElement)new List<XNode>(element)[0]).Attribute("groupname").Value : string.Empty;
                        if (pageId <= 0 && !string.IsNullOrEmpty(groupName))
                        {
                            secList = GroupNameExists(pageidentifier, secList, element, oDBReader, viewDataSource);
                        }
                        else
                        {
                            SectionDetails sectionDetails = new SectionDetails();
                            sectionDetails.Href = ((XElement)new List<XNode>(element)[0]).Attribute("href").Value;
                            sectionDetails.Title = ((XElement)new List<XNode>(element)[0]).Attribute("title").Value;
                            sectionDetails.PageId = pageidentifier;
                            sectionDetails.Name = oDBReader.GetString("RESOURCE_VALUE");
                            sectionDetails.Value = oDBReader.GetString("RESOURCE_VALUE");
                            sectionDetails.Section = oDBReader.GetString("SECTION_NAME").ToLower();
                            sectionDetails.SubSection = oDBReader.GetString("SUBSECTION_NAME").ToLower();
                            SearchSectionResult(ref sectionDetails, viewDataSource, oDBReader);
                            secList.List.Add(sectionDetails);
                        }
                    }
                }
            }

            return secList;
        }

        private static void SearchSectionResult(ref SectionDetails objSectionDetails, string viewDataSource, DbReader oDBReader)
        {
            string listsection = string.Empty;
            string tabsection = string.Empty;
            tabsection = "SELECT RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE LOWER(SECTION_NAME) = '" + objSectionDetails.Section.ToLower() + "' AND KEYWORDS LIKE 'IsTab'";
            tabsection = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(viewDataSource, tabsection));
            listsection = "SELECT RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE LOWER(RESOURCE_KEY) = '" + objSectionDetails.SubSection.ToLower() + "'";
            listsection = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(viewDataSource, listsection));
            if (tabsection != string.Empty && listsection != string.Empty) // screens having mat-tab and claims-list.
            {
                if (oDBReader.GetString("RESOURCE_KEY") == objSectionDetails.SubSection)
                {
                    objSectionDetails.Name = string.Format("{0}->{1}", tabsection, objSectionDetails.Name);
                }
                else
                {
                    objSectionDetails.Name = string.Format("{0}->{1}->{2}", tabsection, listsection, objSectionDetails.Name);
                }
            }
            else if (tabsection != string.Empty && listsection == string.Empty) // screens having only mat-tab
            {
                objSectionDetails.Name = string.Format("{0}->{1}", tabsection, objSectionDetails.Name);
            }
            else if (tabsection == string.Empty && listsection != string.Empty) // screens having only claims-list
            {
                objSectionDetails.Name = string.Format("{0}->{1}", listsection, objSectionDetails.Name);
            }
            else
            {
                objSectionDetails.Name = objSectionDetails.Value;
            }
        }

        private static SectionList GroupNameExists(int pageidentifier, SectionList objSectionList, List<XNode> element, DbReader oDBReader, string viewDataSource)
        {
            foreach (XNode x in element)
            {
                SectionDetails objSectionDetails = new SectionDetails();
                XElement xItem = (XElement)x;
                objSectionDetails.Href = xItem.Attribute("href").Value;
                objSectionDetails.Title = xItem.Attribute("title").Value;
                objSectionDetails.GroupName = xItem.Attribute("groupname").Value;
                objSectionDetails.PageId = pageidentifier;
                objSectionDetails.Value = oDBReader.GetString("RESOURCE_VALUE");
                objSectionDetails.Section = oDBReader.GetString("SECTION_NAME").ToLower();
                objSectionDetails.SubSection = oDBReader.GetString("SUBSECTION_NAME").ToLower();
                string tabsection = "SELECT RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE LOWER(SECTION_NAME) = '" + objSectionDetails.Section.ToLower() + "' AND KEYWORDS LIKE 'IsTab'";
                tabsection = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(viewDataSource, tabsection));
                string listsection = "SELECT RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE LOWER(RESOURCE_KEY) = '" + objSectionDetails.SubSection.ToLower() + "'";
                listsection = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(viewDataSource, listsection));
                objSectionDetails.Name = $"{tabsection}->{listsection}->{objSectionDetails.Value} (LOB-{objSectionDetails.Title})";
                if (oDBReader.GetString("RESOURCE_KEY").ToLower() == objSectionDetails.SubSection.ToLower())
                {
                    objSectionDetails.Name = $"{tabsection}->{listsection} (LOB-{objSectionDetails.Title})";
                }

                objSectionList.List.Add(objSectionDetails);
            }

            return objSectionList;
        }

        /// <summary>
        /// Gets Utility Menu.
        /// </summary>
        private XDocument GetUtilitiesMenuDoc()
        {
            lock (LockObject)
            {
                if (object.ReferenceEquals(this.xDoc, null))
                {
                    this.xDoc = XDocument.Load(System.IO.Path.Combine(this.hostingEnv.ContentRootPath, "App_Data\\UXMDIMenu.xml"));
                }

                return this.xDoc;
            }
        }
    }
}