// <copyright file="IPositivePay.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Interfaces
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.TaskManager;

    public interface IPositivePay
    {

        /// <summary>
        /// Save PPY Data
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="ppy">ppy.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <returns>returns true or false.</returns>
        public bool SavePositivePay(int scheduleId, PositivePay ppy, UserLogin userLogin, IConfiguration configKeys);


        /// <summary>
        /// GetPPYData.
        /// </summary>
        /// <param name="optionsetId">optionsetId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="subTaskType">subtasktype.</param>
        /// <param name="configName">configName.</param>
        /// <returns>return PPY object.</returns>
        public PositivePay GetPositivePayData(int optionsetId, UserLogin userLogin, string subTaskType, string configName);
    }
}

