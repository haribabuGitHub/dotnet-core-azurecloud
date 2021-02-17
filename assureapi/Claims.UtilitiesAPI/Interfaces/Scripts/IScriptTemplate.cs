namespace Claims.UtilitiesAPI.Scripts.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Security;

    /// <summary>
    /// Script Template Contract.
    /// </summary>
    public interface IScriptTemplate
    {
        /// <summary>
        /// Get Script Template Contract.
        /// </summary>
        /// <param name="userLogin"></param>
        /// <returns></returns>
        List<Models.Scripts.ScriptTemplate> GetScriptTemplates(UserLogin userLogin);
    }
}
