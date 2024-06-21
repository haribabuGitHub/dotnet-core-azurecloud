
using Claims.Security;
using DataAnalytics.Application.Models;

namespace DataAnalytics.Infrastructure.Interface
{
    public interface IImportExtractPrerequisiteHelper
    {
        /// <summary>
        /// Get Prerequisite.
        /// </summary>
        /// <param name="moduleName">moduleName.</param>
        /// <param name="UserLogin">UserLogin.</param>
        /// <returns></returns>
        public ImportExtractPrerequisite GetImportExtractPrerequisite(string moduleName, UserLogin UserLogin);
    }
}
