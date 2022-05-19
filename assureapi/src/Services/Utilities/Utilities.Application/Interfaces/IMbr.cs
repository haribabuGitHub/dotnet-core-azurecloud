namespace Utilities.Application.Interfaces
{    
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface IMbr
    {
        /// <summary>
        /// Saves MBR Job.
        /// </summary>
        /// <param name="scheduleId">ScheduleId.</param>
        /// <param name="mbr">MBR model.</param>
        /// <param name="userLogin">user login.</param>
        /// <param name="configKeys">config keys.</param>
        /// <returns>return true or false.</returns>
        public bool SaveMBR(int scheduleId, Mbr mbr, UserLogin userLogin, IConfiguration configKeys);

        /// <summary>
        /// Get MBR Data.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>oject of MBR class.</returns>
        public Mbr GetMBRData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}
