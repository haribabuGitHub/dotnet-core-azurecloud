namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface IIvans
    {
        /// <summary>
        /// Saves Ivans Job.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="ivans">ivans.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns></returns>
        public bool SaveIvans(int scheduleId, Ivans ivans, UserLogin userLogin);

        /// <summary>
        /// Get Ivans Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns></returns>
        public Ivans GetIvansData(int optionsetId, UserLogin userLogin);
    }
}
