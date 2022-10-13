namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface IMmsea
    {
        /// <summary>
        /// Saves MMSEA Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="mmsea">MMSEA model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMMSEA(int scheduleId, Mmsea mmsea, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get MMSEA Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of MMSEA class.</returns>
        public Mmsea GetMMSEAData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
