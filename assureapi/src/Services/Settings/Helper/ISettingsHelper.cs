namespace SettingsAPI.Helper
{
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Collections;

    public interface ISettingsHelper
    {
        public string GetAppkeys(string keyname,UserLogin UserLogin, int ClientId, IConfiguration configKeys);
        public bool ClearCachedKeys(int ClientId, IConfiguration configKeys);
        public Hashtable GetNameValueKeys(string sectionname, UserLogin UserLogin, int ClientId, IConfiguration configKeys);
    }
}
