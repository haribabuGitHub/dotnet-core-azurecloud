namespace Utilities.Application
{
   
    using Claims.Security;
    using Utilities.Application.Models.Scripts;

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
