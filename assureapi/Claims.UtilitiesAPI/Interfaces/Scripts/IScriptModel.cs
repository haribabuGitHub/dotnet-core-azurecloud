namespace Claims.UtilitiesAPI.Scripts.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Security;
    using System.Threading.Tasks;
    using Claims.UtilitiesAPI.Models.Scripts;

    public interface IScriptModel
    {
        /// <summary>
        /// Model Table keys.
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="authToken">authToken</param>
        /// <returns>GetModelKeys.</returns>
        Task<ScriptEditorModelList> GetModelKeys(UserLogin userLogin, string authToken);

        /// <summary>
        /// Get Model Help.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="authToken">authToken.</param>
        /// <param name="type">type.</param>
        /// <returns>GetModelHelp.</returns>
        ScriptEditorModelHelpDetailList GetModelHelp(UserLogin userLogin, string authToken, int type);

        /// <summary>
        /// Get Model Help List.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="authToken">authToken.</param>
        /// <returns>GetModelHelpList.</returns>
        ScriptEditorModelHelpList GetModelHelpList(UserLogin userLogin, string authToken);

        /// <summary>
        /// Get Model Key.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="authToken">authToken.</param>
        /// <returns>GetModelKey.</returns>
        Task<ScriptEditorModel> GetModelKey(string tableName, UserLogin userLogin, string authToken);

        /// <summary>
        /// Get Model Discover.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="authToken">authToken.</param>
        /// <returns>GetModelDiscover.</returns>
        Task<List<Property>> GetModelDiscover(string tableName, UserLogin userLogin, string authToken);
    }
}
