namespace Utilities.Application
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.LocalizationSetup;

    /// <summary>
    ///  Localization Interface.
    /// </summary>
    public interface ILocalization
    {
        /// <summary>
        /// interface Loads Localization Settings.
        /// </summary>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Localization Settings.</returns>
        LocalizationResource LoadLocalizationSettings(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);

        /// <summary>
        /// Loads Global Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="searchNode">Search Node.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Global Resource List.</returns>
        List<IDictionary<string, object>> LoadGlobalResources(int langId, int resourceType, string searchNode, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Loads Multi Lingual Pages.
        /// </summary>
        /// <param name="viewConStr">View connection string.</param>
        /// <returns>Multi Lingual Page List.</returns>
        List<IDictionary<string, object>> LoadMLPages(string viewConStr);

        /// <summary>
        /// Get the list of scheduler tasks.
        /// </summary>
        /// <param name="viewConStr">The view connection string.</param>
        /// <returns></returns>
        List<IDictionary<string, object>> GetTasks(string connectionString);

        /// <summary>
        /// Loads Local Resources.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="pageId">Page Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Global Resource List.</returns>
        List<IDictionary<string, object>> LoadLocalResources(int langId, int resourceType, int pageId, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);

        /// <summary>
        /// Loads UX MDI Menu Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>UX MDI Menu List.</returns>
        List<IDictionary<string, object>> LoadUXMDIResources(int langId, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Loads UX MDI Menu Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>UX MDI Menu List.</returns>
        string LoadMenuResources(int langId, int resourceType, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Loads Task Xml.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="taskId">Resource Type.</param>
        /// <param name="subTaskId">Sub Task Id.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Task Xml.</returns>
        public string LoadTaskXml(int langId, int taskId, int subTaskId, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Loads Search Category List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category List.</returns>
        List<IDictionary<string, object>> LoadSearchCategories(int langId, int resourceType, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);
        
        List<IDictionary<string, object>> GetTaskResources(int taskId, int resourceType, int languageCode, ConnectionStrings connectionStrings, IConfiguration configuration);

        /// <summary>
        /// Loads Search Category Group or Field Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="categoryId">Category Id.</param>
        /// <param name="displayCategory">Group Name.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category Group or Field Resource List.</returns>
        List<IDictionary<string, object>> LoadSearchCategoryResource(int langId, int resourceType, int categoryId, string displayCategory, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);

        /// <summary>
        /// Loads Search Category Group or Field Resource List.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="resourceType">Resource Type Id.</param>
        /// <param name="admTableId">Admin tracking table Id.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Search Category Group or Field Resource List.</returns>
        List<IDictionary<string, object>> LoadAdmTableResource(int langId, int resourceType, int admTableId, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);

        /// <summary>
        /// Get Globalization Language Formats.
        /// </summary>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Globalization Language Formats.</returns>
        List<RegionalFormat> LoadRegionalFormats(UserLogin objUserLogin, IConfiguration configKeys, string authToken);

        /// <summary>
        /// Get Globalization Language Formats.
        /// </summary>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="authToken">Authentication token.</param>
        /// <returns>Globalization Language Formats.</returns>
        GlobalFormat GetGlobalFormatsList(UserLogin objUserLogin, IConfiguration configKeys, string authToken);

        /// <summary>
        /// Pre Save Validation.
        /// </summary>
        /// <param name="objRegionalFormat">RegionalFormat instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        void PreSaveValidation(RegionalFormat objRegionalFormat, UserLogin objUserLogin);

        /// <summary>
        /// Save Global Configuration Settings.
        /// </summary>
        /// <param name="objLocalizationResource">GlobalizationResource Instance.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <param name="configKeys">app setting keys.</param>
        /// <param name="connectionStringKeys">connection String Keys.</param>
        /// <returns>Global Configuration Settings.</returns>
        LocalizationResource SaveGlobalConfigSettings(LocalizationResource objLocalizationResource, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys);

        /// <summary>
        /// Saves Localization resources.
        /// </summary>
        /// <param name="resourceItemId">Selected resource item id.</param>
        /// <param name="resourceTypeId">Selected resource type id.</param>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">App setting keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
		/// <param name="authToken">Authorization Token.</param>
        /// <returns>Saves Localization Resources.</returns>
        ResourceOption SaveLocalResource(int resourceItemId, int resourceTypeId, ResourceOption objResourceItem, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, string authToken);

        /// <summary>
        /// Saves Task Xml.
        /// </summary>
        /// <param name="langId">Language Id.</param>
        /// <param name="taskId">Task id.</param>
        /// <param name="objResourceItem">ResourceItem instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">App setting keys.</param>
        /// <param name="connectionStringKeys">connectionString Keys.</param>
        /// <param name="authToken">Authorization Token.</param>
        /// <returns>Save TaskXml .</returns>
        ResourceOption SaveSchedulerTasks(int langId, int taskId, ResourceOption objResourceItem, UserLogin objUserLogin, string authToken);

        /// <summary>
        /// Get the scheduler sub tasks.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        /// <param name="taskId">Task Id.</param>
        /// <returns>The list of scheduler sub tasks.</returns>
        List<IDictionary<string, object>> GetSubTasks(string connectionString, int taskId);
    }
}
