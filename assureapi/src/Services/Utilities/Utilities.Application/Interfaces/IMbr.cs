namespace Utilities.Application.Interfaces
{    
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface IMbr
    {
        /// <summary>
        /// save MBR.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <param name="userLogin">userlogin.</param>
        /// <param name="configKeys">config keys./</param>
        /// <returns></returns>
        public bool SaveMBR(Mbr mbr, UserLogin userLogin, IConfiguration configKeys);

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
