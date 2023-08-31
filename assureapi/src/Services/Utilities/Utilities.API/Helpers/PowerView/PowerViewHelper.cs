// <copyright file="PowerViewHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.PowerView
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Hosting;
    using Utilities.Application.Models.PowerView;
    using Utilities.Infrastructure.PowerView;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>
    /// Power View Helper.
    /// </summary>
    public class PowerViewHelper : IPowerView
    {
        /// <summary>
        /// Gets the views list.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Views list.</returns>
        public Views GetViewsList(UserLogin userLogin)
        {
            StringBuilder sql;
            Views views = new Views();
            SysSettings objSysSettings;

            objSysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            sql = new StringBuilder();
            sql.Append("SELECT * FROM NET_VIEWS WHERE DATA_SOURCE_ID='" + userLogin.objRiskmasterDatabase.DataSourceId.ToString() + "'");
            if (objSysSettings.UseIncidentCollection == 0)
            {
                sql.Append(" AND INCIDENT_COLLECTION_FLAG = 0");
            }

            using (DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, sql.ToString()))
            {
                while (objReader.Read())
                {
                    View view = new View
                    {
                        Id = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_ID")),
                        Name = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_NAME")),
                        Description = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_DESC")),
                        HomePageURL = Conversion.ConvertObjToStr(objReader.GetValue("HOME_PAGE")),
                        PageMenu = Conversion.ConvertObjToStr(objReader.GetValue("PAGE_MENU")),
                        IsIncidentCollection = Conversion.ConvertObjToBool(objReader.GetValue("INCIDENT_COLLECTION_FLAG"), userLogin.ClientId),
                    };

                    Language language = new Language
                    {
                        Id = Conversion.ConvertObjToStr(objReader.GetValue("LANGUAGE_CODE")),
                        Name = Conversion.ConvertObjToStr(objReader.GetValue("LANGUAGE_CODE").ToString()),
                    };

                    HomePage homePage = new HomePage
                    {
                        Id = Conversion.ConvertObjToStr(objReader.GetValue("HOME_PAGE")),
                        Name = Conversion.ConvertObjToStr(objReader.GetValue("HOME_PAGE")),
                        HomePageViews = new HomePageView
                        {
                            HomeSysName = Conversion.ConvertObjToStr(objReader.GetValue("HOME_PAGE")),
                            PageMenu = string.Empty,
                            Value = Conversion.ConvertObjToStr(objReader.GetValue("HOME_URL")),
                            Text = Conversion.ConvertObjToStr(objReader.GetValue("HOME_TITLE")),
                        },
                    };

                    Template templates = new Template
                    {
                        Id = 0,
                        Name = string.Empty,
                        FormName = string.Empty,
                        FormType = string.Empty,
                    };
                    view.DataCollectionTemplate = templates;
                    view.HomePage = homePage;
                    view.Language = language;
                    views.Embedded?.PowerViewList?.Add(view);
                }
            }

            return views;
        }

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <param name="securityConnString">The security connectionstring.</param>
        /// <returns>Language dropdown list.</returns>
        /// <exception cref="RMAppException">Error while getting available languages.</exception>
        public List<Language> GetLanguage(string securityConnString)
        {
            StringBuilder sql;
            List<Language> lstPVLanguage;
            Language viewLanguage;

            lstPVLanguage = new List<Language>();
            sql = new StringBuilder();
            sql = sql.Append("SELECT LANG_ID,LANGUAGE_NAME FROM SYS_LANGUAGES WHERE SUPPORTED_FLAG = -1 ORDER BY LANGUAGE_NAME");

            using (DbReader objReader = DbFactory.GetDbReader(securityConnString, sql.ToString()))
            {
                while (objReader.Read())
                {
                    viewLanguage = new Language()
                    {
                        Id = Conversion.ConvertObjToStr(objReader.GetValue("LANG_ID")),
                        Name = objReader.GetString("LANGUAGE_NAME"),
                    };
                    lstPVLanguage.Add(viewLanguage);
                }
            }

            return lstPVLanguage;
        }

        /// <summary>
        /// Get the data collection templates.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Data Collection Templates.</returns>
        public List<Template> GetTemplates(UserLogin userLogin)
        {
            string sql = string.Empty;
            List<Template> templateList = new List<Template>();

            List<string> licencedFormNames = GetLicencedTemplates(userLogin);

            if (licencedFormNames.Count > 0)
            {
                sql = $"Select TEMPLATEID, NAME, TYPE, UNIQUENAME , FORMTYPE FROM INCIDENT_TEMPLATE WHERE UNIQUENAME IN ({string.Join(",", licencedFormNames.Select(x => $"'{x}'"))}) or UNIQUENAME IN ('event','claimgc') ORDER BY TEMPLATEID";
            }
            else
            {
                sql = $"Select TEMPLATEID, NAME, TYPE, UNIQUENAME , FORMTYPE FROM INCIDENT_TEMPLATE WHERE UNIQUENAME IN ('event','claimgc') ORDER BY TEMPLATEID";
            }

            using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql))
            {
                while (reader.Read())
                {
                    templateList.Add(new Template
                    {
                        Id = Conversion.ConvertObjToInt(reader.GetValue("TEMPLATEID"), userLogin.ClientId),
                        Name = Conversion.ConvertObjToStr(reader.GetValue("NAME")),
                        TemplateType = Conversion.ConvertObjToStr(reader.GetValue("TYPE")),
                        FormName = Conversion.ConvertObjToStr(reader.GetValue("UNIQUENAME")),
                        FormType = Conversion.ConvertObjToStr(reader.GetValue("FORMTYPE")),
                    });
                }
            }

            return templateList;
        }

        /// <summary>
        /// Gets the view name.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewConnString">The view connection string.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>ViewName.</returns>
        /// <exception cref="RMAppException">Error while saving the form.</exception>
        public PowerViewFormEdit GetViewName(UserLogin userLogin, string viewConnString, int viewId)
        {
            StringBuilder stringSql;
            PowerViewFormEdit powerviewFormEdit;
            try
            {
                powerviewFormEdit = new PowerViewFormEdit();
                stringSql = new StringBuilder();
                stringSql = stringSql.AppendFormat("SELECT VIEW_NAME, INCIDENT_COLLECTION_FLAG FROM NET_VIEWS WHERE VIEW_ID={0} AND DATA_SOURCE_ID={1}", viewId, userLogin.objRiskmasterDatabase.DataSourceId);
                using (DbReader objReader = DbFactory.GetDbReader(viewConnString, stringSql.ToString()))
                {
                    if (objReader.Read())
                    {
                        powerviewFormEdit.CurViewName = Conversion.ConvertObjToStr(objReader.GetValue("VIEW_NAME"));
                        powerviewFormEdit.IsIncidentFlag = Conversion.ConvertObjToBool(objReader.GetValue("INCIDENT_COLLECTION_FLAG"), userLogin.ClientId);
                    }
                }

                return powerviewFormEdit;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVFormEdit.Get.Error", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the view definition.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="viewConnString">The view connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="authToken">The authToken.</param>
        /// <param name="hosting">The hosting.</param>
        /// <returns>View definition.</returns>
        /// <exception cref="RMAppException"> Error while getting view definition.
        /// </exception>
        public PVDefinition GetPVDefinition(int viewId, UserLogin userLogin, string viewConnString, int clientId, string authToken, IWebHostEnvironment hosting)
        {
            StringBuilder sql;
            Hashtable objHashForms;
            Hashtable objHashUsers;
            SysSettings objSysSettings;
            objSysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin.Configuration, userLogin.ConnectionStrings);
            AvailableForms availableForms = null;
            FormList frmList = null;
            PVDefinition viewDefinition;
            PVGroup group = null;
            bool incidentcollectionview;
            XmlDocument objXMLDocFormList;

            try
            {
                sql = new StringBuilder();
                objHashForms = new Hashtable();
                objHashUsers = new Hashtable();

                if (viewId == 0)
                {
                    throw new RMAppException(Globalization.GetString("PVDefination.ViewNotFound.Error", clientId));
                }

                incidentcollectionview = IsIncidentCollectionView(viewId, userLogin, viewConnString, clientId);
                objXMLDocFormList = GetFormDefinitionList(userLogin, clientId, incidentcollectionview, hosting);
                if (objSysSettings.UseEntityRole && objXMLDocFormList?.SelectSingleNode("forms/form[@file='people.xml']") != null)
                {
                    XmlNode remNode = objXMLDocFormList?.SelectSingleNode("forms/form[@file='people.xml']");
                    remNode?.ParentNode?.RemoveChild(remNode);
                }

                viewDefinition = new PVDefinition()
                {
                    Client = new List<PVGroup>(),
                    AvailForms = new List<AvailableForms>(),
                    AvailUsers = new List<AvailableUsers>(),
                    FormList = new List<FormList>(),
                    IsIncidentCollection = incidentcollectionview,
                };

                var childNodes = objXMLDocFormList?.SelectSingleNode("//forms")?.ChildNodes;

                if (childNodes != null)
                {
                    foreach (XmlElement objADmTEle in childNodes)
                    {
                        if (incidentcollectionview && objADmTEle.Name == "group" && string.Equals(objADmTEle.GetAttribute("name"), "AdminTrackingTables"))
                        {
                            continue;
                        }

                        CheckingPVGroup(ref availableForms, ref group, objADmTEle, ref viewDefinition, ref objHashForms);
                    }
               }

                GetFormList(userLogin, ref frmList, viewId, incidentcollectionview, ref viewDefinition, hosting, ref objHashForms);
                IncludeCheckedForChildNode(viewDefinition);
                return viewDefinition;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PVDefinition.Get.Error", clientId), p_objEx);
            }
        }

        /// <summary>
        /// Get Is Incident Collection View.
        /// </summary>
        /// <param name="viewId"> viewId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="viewConnString">viewConnString.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>Incident Collection View.</returns>
        internal static bool IsIncidentCollectionView(int viewId, UserLogin userLogin, string viewConnString, int clientId)
        {
            bool incidentcollectionview = false;
            string sql;
            Dictionary<string, int> dictParams = new Dictionary<string, int>();

            using (DbConnection objDbConn = DbFactory.GetDbConnection(userLogin.ConnectionStrings.RMXSecurity))
            {
                sql = "select INCIDENT_COLLECTION_FLAG from NET_VIEWS where view_id = ~viewid~ AND DATA_SOURCE_ID = ~dsnid~";
                dictParams.Add("viewid", viewId);
                dictParams.Add("dsnid", userLogin.objRiskmasterDatabase.DataSourceId);

                using DbReader objReader = DbFactory.ExecuteReader(viewConnString, sql, dictParams);
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        incidentcollectionview = Conversion.ConvertObjToBool(objReader["INCIDENT_COLLECTION_FLAG"], clientId);
                    }
                }
            }

            return incidentcollectionview;
        }

        /// <summary>
        /// Determines whether [is power view form] [the specified P_S form].
        /// </summary>
        /// <param name="p_sForm">The P_S form.</param>
        /// <param name="isIncidentCollectionView">The incident collection view.</param>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="hosting">The hosting.</param>
        /// <returns>True, if form present in form list.</returns>
        /// <exception cref="RMAppException">RMA Exception.</exception>
        internal static bool IsPvForm(string p_sForm, bool isIncidentCollectionView, UserLogin userLogin, IWebHostEnvironment hosting)
        {
            bool viewForm = false;
            string fileName;
            XmlDocument objXMLDocFormList;
            string xmlFilePath = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "PV"));
            objXMLDocFormList = new XmlDocument();
            if (string.IsNullOrEmpty(objXMLDocFormList.InnerXml))
            {
                if (isIncidentCollectionView)
                {
                    string xmlFilePathIC = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "incidentcollection"));
                    string formListFile = "formlistIncidentCollection.xml";
                    fileName = Path.Combine(xmlFilePathIC, formListFile);
                }
                else
                {
                    string formListFile = UTILITY.GetConfigUtilitySettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.objUser.NlsCode, userLogin.AuthToken)["PV_FormListFile"];
                    fileName = Path.Combine(xmlFilePath, formListFile);
                }

                if (!string.IsNullOrEmpty(fileName))
                {
                    if (System.IO.File.Exists(fileName))
                    {
                        objXMLDocFormList.Load(fileName);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", userLogin.ClientId));
                    }
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", userLogin.ClientId));
                }
            }

            if (objXMLDocFormList.SelectSingleNode("//form[@file='" + p_sForm + "']") != null || p_sForm.Contains("admintracking"))
            {
                viewForm = true;
            }

            return viewForm;
        }

        /// <summary>
        /// Gets the form definition list.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="incidentcollectionview">The incidentcollection view.</param>
        /// <param name="hosting">The hosting env.</param>
        /// <returns>Form definition list.</returns>
        /// <exception cref="RMAppException">Error while getting form definition list.
        /// </exception>
        private static XmlDocument GetFormDefinitionList(UserLogin userLogin, int clientId, bool incidentcollectionview, IWebHostEnvironment hosting)
        {
            string fileName;
            XmlElement objSelectElement;
            XmlElement objRowTxt = null;
            XmlElement objRowTxt1;
            AdmTableList objAdmLst;
            ArrayList arrAdm;
            string formListFile;
            XmlDocument objXMLDocFormList;
            string xmlFilePath = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "PV"));

            objXMLDocFormList = new XmlDocument();
            if (incidentcollectionview)
            {
                formListFile = "formlistIncidentCollection.xml";
                xmlFilePath = Path.Combine(hosting.ContentRootPath, Path.Combine("App_Data", "incidentcollection"));
            }
            else
            {
                formListFile = "formlist2.xml";
            }

            fileName = Path.Combine(xmlFilePath, formListFile);

            if (!string.IsNullOrEmpty(fileName))
            {
                if (System.IO.File.Exists(fileName))
                {
                    objXMLDocFormList.LoadXml(UTILITY.GetXMLFromFile(fileName));
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", clientId));
                }
            }
            else
            {
                throw new RMAppException(Globalization.GetString("PVDefination.GetFormList.FormListNotFound", clientId));
            }

            objSelectElement = (XmlElement)objXMLDocFormList.SelectSingleNode("//forms");

            using DataModelFactory dataModelFactory = new DataModelFactory(userLogin, clientId);
            objAdmLst = (AdmTableList)dataModelFactory.GetDataModelObject("AdmTableList", false);
            arrAdm = objAdmLst.TableUserNames();

            if (arrAdm.Count > 0)
            {
                objRowTxt = objXMLDocFormList.CreateElement("group");
                objRowTxt.SetAttribute("name", "Admin Tracking");
                objSelectElement?.AppendChild((XmlNode)objRowTxt);
            }

            foreach (string[] arrItem in arrAdm)
            {
                objRowTxt1 = objXMLDocFormList.CreateElement("form");
                objRowTxt1.SetAttribute("name", arrItem[1]);
                objRowTxt1.SetAttribute("file", "admintracking" + "%" + arrItem[0] + ".xml");
                objRowTxt1.SetAttribute("toplevel", "1");
                objRowTxt?.AppendChild(objRowTxt1);
            }

            return objXMLDocFormList;
        }

        private static void IncludeParentNode(XmlElement obj, ref AvailableForms availableForms, bool isParentNodeExist, ref PVGroup group, ref bool innerParent, ref Hashtable objHashForms)
        {
            if (obj.GetAttribute("name").Equals("Event") && obj.GetAttribute("toplevel") == "1")
            {
                availableForms = new AvailableForms()
                {
                    Value = obj.GetAttribute("file"),
                    Text = obj.GetAttribute("name"),
                    Icon = "material-icons mdi mdi-account-details",
                    State = new TreeNodeState()
                    {
                        Opened = true,
                    },
                };
                objHashForms.Add(obj.GetAttribute("file"), new { availableForms.Text, UXPending = obj.GetAttribute("uxpending") });
                if (!isParentNodeExist)
                {
                    innerParent = true;
                }

                group?.Children?.Add(availableForms);
            }
            else if (obj.GetAttribute("name").Equals("Event") && obj.GetAttribute("toplevel") == "0")
            {
                ChildrenNode childrenNode = new ChildrenNode()
                {
                    Value = obj.GetAttribute("file"),
                    Text = obj.GetAttribute("name"),
                    Icon = "material-icons mdi mdi-account-details",
                    State = new TreeNodeState()
                    {
                        Opened = true,
                    },
                };

                objHashForms.Add(obj.GetAttribute("file"), new { availableForms.Text, UXPending = obj.GetAttribute("uxpending") });

                availableForms.Children ??= new List<ChildrenNode>();

                availableForms.Children.Add(childrenNode);
            }
        }

        private static void IncludeChildNode(XmlElement obj, ref AvailableForms availableForms, bool innerParent, ref PVGroup group, ref Hashtable objHashForms)
        {
            if (innerParent)
            {
                ChildrenNode childrenNode = new ChildrenNode()
                {
                    Value = obj.GetAttribute("file"),
                    Text = obj.GetAttribute("name"),
                    State = new TreeNodeState()
                    {
                        Opened = true,
                    },
                };
                objHashForms.Add(obj.GetAttribute("file"), new { availableForms.Text, UXPending = obj.GetAttribute("uxpending") });
                availableForms.Children ??= new List<ChildrenNode>();

                availableForms?.Children.Add(childrenNode);
            }
            else
            {
                availableForms = new AvailableForms()
                {
                    Value = obj.GetAttribute("file"),
                    Text = obj.GetAttribute("name"),
                    State = new TreeNodeState()
                    {
                        Opened = true,
                    },
                };
                objHashForms.Add(obj.GetAttribute("file"), new { availableForms.Text, UXPending = obj.GetAttribute("uxpending") });
                if (availableForms.Equals("Event"))
                {
                    group?.Children?.Add(availableForms);
                }
            }
        }

        private static void CheckingPVGroup(ref AvailableForms availableForms, ref PVGroup group, XmlElement objADmTEle, ref PVDefinition viewDefinition, ref Hashtable objHashForms)
        {
            if (objADmTEle.Name == "group")
            {
                group = new PVGroup();
                availableForms = new AvailableForms();
                group.Children = new List<AvailableForms>();
                group.Text = objADmTEle.GetAttribute("name");
                group.Icon = "material-icons mdi mdi-account-details";
                group.State = new TreeNodeState()
                {
                    Opened = true,
                };

                bool isParentNodeExist = objADmTEle.ChildNodes[0]?.Attributes?["toplevel"]?.Value == "1";
                bool innerParent = false;
                if (group.Text.Equals("Event"))
                {
                    foreach (XmlElement obj in objADmTEle.ChildNodes)
                    {
                        if (obj.GetAttribute("name").Equals("Event") && (obj.GetAttribute("toplevel") == "1" || isParentNodeExist))
                        {
                            IncludeParentNode(obj, ref availableForms, isParentNodeExist, ref group, ref innerParent, ref objHashForms);
                        }
                        else
                        {
                            IncludeChildNode(obj, ref availableForms, innerParent, ref group, ref objHashForms);
                        }
                    }

                    viewDefinition?.Client?.Add(group);
                }
            }
        }

        private static List<string> GetLicencedTemplates(UserLogin userLogin)
        {
            SysSettings settings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            string sql;
            int licencedModuleNumber;
            string encryptedModuleNumber;

            encryptedModuleNumber = settings.DatacollectionTemplateModulenumber;

            licencedModuleNumber = Conversion.ConvertStrToInteger(RMCryptography.DecryptString(encryptedModuleNumber));

            List<string> licencedForms = new List<string>();

            List<string> allForms = new List<string>();

            sql = "SELECT UNIQUENAME FROM INCIDENT_TEMPLATE WHERE TYPE = 1";

            using (DbReader objRdr = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql))
            {
                while (objRdr.Read())
                {
                    allForms.Add(Conversion.ConvertObjToStr(objRdr["UNIQUENAME"]));
                }
            }

            if (licencedModuleNumber == -1)
            {
                for (int i = 0; i < allForms.ToArray().Length; i++)
                {
                    licencedForms.Add(allForms[i]);
                }
            }
            else
            {
                string binaryIndex = Convert.ToString(licencedModuleNumber, 2);
                char[] binaryLicense = binaryIndex.ToCharArray().Reverse().ToArray();
                for (int i = 0; i < binaryLicense.Length; i++)
                {
                    if (binaryLicense[i] == '1')
                    {
                        licencedForms.Add(allForms[i]);
                    }
                }
            }

            return licencedForms;
        }

        private static void GetFormList(UserLogin userLogin, ref FormList frmList, int viewId, bool incidentcollectionview, ref PVDefinition viewDefinition, IWebHostEnvironment hosting, ref Hashtable objHashForms)
        {
            StringBuilder stringSql = new StringBuilder
            {
                Length = 0,
            };
            stringSql.AppendFormat("SELECT FORM_NAME FROM NET_VIEW_FORMS WHERE VIEW_ID={0}AND DATA_SOURCE_ID = {1}", viewId, userLogin.objRiskmasterDatabase.DataSourceId);

            using DbReader objReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.ViewDataSource, stringSql.ToString());
            if (objReader != null)
            {
                while (objReader.Read())
                {
                    frmList = new FormList();
                    if (IsPvForm(objReader["FORM_NAME"].ToString(), incidentcollectionview, userLogin, hosting) || objReader["FORM_NAME"].ToString().Contains("admintracking|"))
                    {
                        frmList.Value = objReader["FORM_NAME"].ToString().Replace("|", "%");
                        if (objHashForms.ContainsKey(objReader["FORM_NAME"].ToString().Replace("|", "%")))
                        {
                            frmList.Text = ((dynamic)objHashForms[objReader["FORM_NAME"].ToString().Replace("|", "%")]).Text.ToString();
                            frmList.UXPending = ((dynamic)objHashForms[objReader["FORM_NAME"].ToString().Replace("|", "%")]).UXPending.ToString();
                        }
                        else
                        {
                            continue;
                        }

                        viewDefinition.FormList.Add(frmList);
                    }
                }
            }
        }

        private static void IncludeCheckedForChildNode(PVDefinition viewDefinition)
        {
            foreach (var item in viewDefinition.Client[0].Children)
            {
                if (viewDefinition.FormList != null)
                {
                    var matchingChild = viewDefinition.FormList.FirstOrDefault(child =>
                        child.Value.Equals(item.Value, StringComparison.InvariantCultureIgnoreCase));

                    if (matchingChild != null)
                    {
                        item.Checked = true;
                    }
                }
            }
        }
    }
}