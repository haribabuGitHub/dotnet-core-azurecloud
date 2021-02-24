namespace Claims.UtilitiesAPI.Scripts.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models.Scripts;

    /// <summary>
    /// Script Template Contract.
    /// </summary>
    public interface IScriptTemplate
    {
        /// <summary>
        /// Get Script Template Contract.
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <returns>GetScriptTemplates.</returns>
        ScriptTemplateList GetScriptTemplates(UserLogin userLogin);
    }
}
