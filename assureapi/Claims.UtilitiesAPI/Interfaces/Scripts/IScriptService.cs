namespace Claims.UtilitiesAPI.Scripts.Interfaces
{
    using Claims.UtilitiesAPI.Models.Scripts;
    using System.Collections.Generic;

    /// <summary>
    /// Script Service Contract.
    /// </summary>
    public interface IScriptService
    {
        /// <summary>
        /// Script Service List.
        /// </summary>
        /// <returns>ScriptServiceList.</returns>
        List<ScriptServiceModel> ScriptServiceList();
    }
}
