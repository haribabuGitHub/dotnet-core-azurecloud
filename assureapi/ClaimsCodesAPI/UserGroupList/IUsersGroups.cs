using Claims.Security;
using ClaimsCodesAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ClaimsCodesAPI.UserGroupList
{
    public interface IUsersGroups
    {
        public Task<SystemUserList<List<UserList>>> GetUserList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);
        public Task<SystemUserList<List<Group>>> GetGroupList(SystemUserRequest p_objRequest, Dictionary<string, string> requestParams, UserLogin objUserLogin);

    }
}
