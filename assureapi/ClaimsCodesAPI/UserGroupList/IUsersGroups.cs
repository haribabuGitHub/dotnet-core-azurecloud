// <copyright file="IUsersGroups.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace ClaimsCodesAPI.UserGroupList
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Security;
    using ClaimsCodesAPI.Models;

    /// <summary>
    /// IUsersGroups.
    /// </summary>
    public interface IUsersGroups
    {
        public Task<SystemUserList<List<UserList>>> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);

        public Task<SystemUserList<List<Group>>> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);
    }
}
