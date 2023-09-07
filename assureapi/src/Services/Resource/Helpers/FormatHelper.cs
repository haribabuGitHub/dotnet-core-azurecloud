// <copyright file="FormatHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.ResourceAPI.Models.Formats;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Resource.API.Models.Formats;

    /// <summary>
    /// ResourceProvider class.
    /// </summary>
    public class FormatHelper : IFormats
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormatHelper"/> class.
        /// </summary>
        public FormatHelper()
        {
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="request">The request.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns>
        /// the object of GlobalResourcesHalModel class.
        /// </returns>
        public Formats GetFormats(string connectionString, IConfiguration configuration, HttpRequest request, IHttpContextAccessor httpContextAccessor, UserLogin userLogin, ConnectionStrings connectionStringKeys)
        {
            Formats formatHalModel = new Formats();
            Settings setting = this.GetSettings(connectionString, userLogin, configuration, connectionStringKeys);
            formatHalModel.Settings = setting;

            return formatHalModel;
        }

        /// <summary>
        /// Gets the Settings.
        /// </summary>
        /// <param name="connectionString">The connectionString.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <returns>Settings object.</returns>
        public Settings GetSettings(string connectionString, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStringKeys)
        {
            Settings settings = new Settings();

            DbReader objReader;
            string toasterDisplayTime = configuration.GetValue<string>("toasterDisplayTime");
            if (!string.IsNullOrEmpty(toasterDisplayTime))
            {
                settings.ToasterDisplayTime = toasterDisplayTime;
            }

            settings.IsListView = Conversion.ConvertObjToBool(RMConfigurationManager.GetAppSetting(userLogin.Configuration, "UseListView", userLogin.ClientId, userLogin.objUser.NlsCode, userLogin.AuthToken), userLogin.ClientId);
            settings.TaskRefreshDuration = configuration.GetValue<int>("TaskRefreshDuration").Equals(default) ? 120000 : configuration.GetValue<int>("TaskRefreshDuration");
            using (objReader = DbFactory.ExecuteReader(connectionString, "SELECT DTG_PRODUCT, DTG_VERSION, RELEASE_NUMBER, PRODUCT_BUILD from SYS_PARMS"))
            {
                while (objReader.Read())
                {
                    string verNumber = Conversion.ConvertObjToStr(objReader.GetValue("RELEASE_NUMBER"));
                    string patchSet = objReader.GetString("PRODUCT_BUILD");
                    settings.BuildVersion = string.Format("{2}-{0}{3}-{1}", Conversion.ConvertObjToStr(objReader.GetValue("DTG_VERSION")), verNumber.Length > 9 ? verNumber.Substring(0, 9) : verNumber, objReader.GetString("DTG_PRODUCT"), string.IsNullOrEmpty(patchSet) ? string.Empty : string.Format(" {0}", patchSet));
                }
            }

            using (objReader = DbFactory.ExecuteReader(connectionStringKeys.RMXSecurity, "SELECT L.LANG_ID,L.DATEFORMAT,L.LANGUAGE_NAME,L.CULTURE FROM SYS_LANGUAGES L INNER JOIN USER_TABLE U ON L.LANG_ID=U.NLS_CODE WHERE U.USER_ID=" + userLogin.UserId))
            {
                Userlocal userlocal = new Userlocal();
                while (objReader.Read())
                {
                    userlocal.LanguageId = Convert.ToString(objReader["LANG_ID"]);
                    userlocal.DateFormat = Convert.ToString(objReader["DATEFORMAT"]);
                    userlocal.LanguageName = Convert.ToString(objReader["LANGUAGE_NAME"]);
                    userlocal.Culture = Convert.ToString(objReader["CULTURE"]);
                }

                settings.Userlocal = userlocal;
            }

            using (objReader = DbFactory.ExecuteReader(connectionString, "SELECT PARM_NAME, STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME IN ('TYPEAHEAD_OTHERS', 'TYPEAHEAD_ENTITY', 'THEME_COLOR', 'USE_THEME_DARK_MODE', 'USE_TRANSPARENT_MODE', 'TRANSPARENT_MODE_ID' ) "))
            {
                while (objReader.Read())
                {
                    switch (Conversion.ConvertObjToStr(objReader["PARM_NAME"]).ToLower())
                    {
                        case "typeahead_others":
                            settings.TypeaheadOthers = Conversion.ConvertObjToStr(objReader["STR_PARM_VALUE"]);
                            break;
                        case "typeahead_entity":
                            settings.TypeaheadEntity = Conversion.ConvertObjToStr(objReader["STR_PARM_VALUE"]);
                            break;
                        case "theme_color":
                            settings.ThemeColor = GetThemeColor(Conversion.ConvertObjToStr(objReader["STR_PARM_VALUE"]));
                            break;
                        case "use_theme_dark_mode":
                            settings.IsDarkMode = Conversion.ConvertObjToBool(objReader["STR_PARM_VALUE"], userLogin.ClientId);
                            break;
                        case "use_transparent_mode":
                            settings.IsTransparent = Conversion.ConvertObjToBool(objReader["STR_PARM_VALUE"], userLogin.ClientId);
                            break;
                        case "transparent_mode_id":
                            settings.BackgroundId = Conversion.ConvertObjToStr(objReader["STR_PARM_VALUE"]);
                            break;
                    }
                }
            }

            using (objReader = DbFactory.ExecuteReader(connectionString, "SELECT CT.CODE_ID,CT.SHORT_CODE,CT.CODE_DESC FROM PARMS_NAME_VALUE P INNER JOIN CODES_TEXT CT ON P.STR_PARM_VALUE = CT.CODE_ID WHERE PARM_NAME = 'BASE_CURRENCY_CODE'"))
            {
                CurrencyFormat baseCurrency = new CurrencyFormat();
                while (objReader.Read())
                {
                    baseCurrency.ShortCode = Convert.ToString(objReader["SHORT_CODE"]);
                    baseCurrency.CodeId = Convert.ToInt32(objReader["CODE_ID"]);
                    baseCurrency.Description = Convert.ToString(objReader["CODE_DESC"]);
                    string culture = CommonFunctions.GetCulture(0, NavFormType.None, connectionString);
                    baseCurrency.CurrencySymbol = CultureInfo.CreateSpecificCulture(culture).NumberFormat.CurrencySymbol;
                }

                settings.BaseCurrency = baseCurrency;
            }

            using (objReader = DbFactory.ExecuteReader(connectionString, "select STR_PARM_VALUE from PARMS_NAME_VALUE where PARM_NAME='USE_ENTITY_ROLE' "))
            {
                GlobalSetting globalsetting = new GlobalSetting();
                while (objReader.Read())
                {
                    globalsetting.IsEntityRoleOn = Conversion.ConvertObjToBool(objReader["STR_PARM_VALUE"], userLogin.ClientId);
                }

                settings.GlobalSetting = globalsetting;
            }

            using (objReader = DbFactory.ExecuteReader(connectionString, "SELECT VALUE FROM CONFIG_KEYS WHERE NAME = 'GlobalSearchMinChar'"))
            {
                if (objReader.Read())
                {
                    settings.GlobalSearchMinChar = Conversion.ConvertObjToInt(objReader["VALUE"], userLogin.ClientId);
                }
            }

            return settings;
        }

        /// <summary>
        /// Get Theme Color.
        /// </summary>
        /// <param name="themeColor">Theme Color.</param>
        private static ThemeColor GetThemeColor(string themeColor)
        {
            ThemeColor theme;
            try
            {
                var colors = new Dictionary<string, string>()
                {
                    { "#a970e8", "#5F249F" },
                    { "#008ecc", "#00A3E1" },
                    { "#788192", "#969696" },
                    { "#009688", "#00968f" },
                    { "#ed7117", "#ED9B33" },
                };
                theme = JsonConvert.DeserializeObject<ThemeColor>(themeColor);
                string existingColor = string.Empty;
                colors.TryGetValue(theme.Primary, out existingColor);

                if (!string.IsNullOrEmpty(existingColor))
                {
                    theme.Primary = existingColor;
                }
            }
            catch (Exception)
            {
                theme = JsonConvert.DeserializeObject<ThemeColor>("{'primary': '', 'effect': '','custom': false}");
            }

            return theme;
        }
    }
}