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
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="Ivans">Ivans model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveIvans(int scheduleId, Ivans ivans, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get Ivans Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of Ivans class.</returns>
        public Ivans GetIvansData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
