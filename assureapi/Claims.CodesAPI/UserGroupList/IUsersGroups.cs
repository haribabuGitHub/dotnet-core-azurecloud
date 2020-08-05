// <copyright file="IUsersGroups.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.UserGroupList
{
    using System.Collections.Generic;
    using Claims.CodesAPI.Models;
    using Claims.Security;
    using Claims.Settings;

    /// <summary>
    /// IUsersGroups.
    /// </summary>
    public interface IUsersGroups
    {
        /// <summary>
        /// Get User List.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SystemUserList.</returns>
        public SystemUserList<List<UserList>> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);

        /// <summary>
        /// GetGroupList.
        /// </summary>
        /// <param name="p_objRequest">p_objRequest</param>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SystemGroupList.</returns>
        public SystemUserList<List<Group>> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);

        /// <summary>
        /// SetUserFavourate.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="sysSettings">sysSettings.</param>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>Boolean.</returns>
        public bool SetUserFavoriteFlag(UserLogin userLogin, SysSettings sysSettings, SystemUserRequest p_objRequest, int clientId);

        /// <summary>
        /// DeleteCustomUser.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="sysSettings">sysSettings.</param>
        /// <param name="p_objRequest">p_objRequest.</param>
        /// <param name="clientId">clientId.</param>
        /// <returns>Boolean.</returns>
        public bool DeleteCustomUser(UserLogin userLogin, SysSettings sysSettings, SystemUserRequest p_objRequest, int clientId);
    }
}
