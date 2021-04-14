namespace Claims.UtilitiesAPI.Interfaces
{
    using System.Collections.Generic;
    using Claims.Models;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// IDataVerificationHelper interface.
    /// </summary>
    public interface IDataVerificationHelper
    {
        /// <summary>
        /// Get errored records on basis of job id from mongodb.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="importType">Import type.</param>
        /// /// <param name="jobid">Job Id.</param>
        /// <returns>List of records.</returns>
        public ImportToolList<ImportTool> GetErroredRecords(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, string importType, int jobid);

        /// <summary>
        /// Get unique errored records list from mongodb.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="importType">Import type.</param>
        /// <returns>List of records.</returns>
        public ImportToolList<ImportToolJob> GetErroredRecordList(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, string importType);


        /// <summary>
        /// Update records in mongodb.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="records">records.</param>
        /// <returns>boolean.</returns>
        public bool UpdateRecords(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, List<ImportTool> records);

        /// <summary>
        /// Delete record on basis of record/job id from mongodb.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="importType">Import type.</param>
        /// <param name="record">record id.</param>
        /// <returns>Number of records deleted.</returns>
        public long DeleteRecord(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, string importType, string record);
    }
}
