namespace Claims.UtilitiesAPI.Scripts.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models.Scripts;

    /// <summary>
    /// Script Edtor.
    /// </summary>
    public interface IScript
    {
        /// <summary>
        /// Get Script List.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <returns>List of Scripts.</returns>
        List<Script> GetScripts(UserLogin userLogin);

        /// <summary>
        /// Create Script.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Saved Script.</returns>
        Script CreateScript(Script script, UserLogin userLogin);

        /// <summary>
        /// Get Script.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <param name="scriptType">Script Type.</param>
        /// <param name="scriptModel">Script Model.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Get the Script record.</returns>
        Script GetScript(int scriptId, int scriptType, string scriptModel, UserLogin userLogin);

        /// <summary>
        /// Update the Script.
        /// </summary>
        /// <param name="script">Script Message.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <returns>Returns Updated Script.</returns>
        Script UpdateScript(Script script, UserLogin userLogin);

        /// <summary>
        /// Delete the Script.
        /// </summary>
        /// <param name="scriptId">Script Id.</param>
        /// <param name="userLogin">User Login Object.</param>
        void DeleteScript(int scriptId, UserLogin userLogin);

        /// <summary>
        /// Save the script.
        /// </summary>
        /// <param name="script">Script Mesasage.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <param name="authenticationToken">Auth Token.</param>
        /// <returns>Returns the saved script.</returns>
         Task<Script> SaveScript(Script script, UserLogin userLogin, string authenticationToken);
    }
}
