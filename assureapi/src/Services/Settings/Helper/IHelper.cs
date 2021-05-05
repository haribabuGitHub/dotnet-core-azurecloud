using Claims.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Settings.API.Helper
{
    public interface IHelper
    {
        public string GetAppkeys(string keyname,UserLogin UserLogin, int ClientId, IConfiguration configKeys);
        public bool ClearCachedKeys(int ClientId, IConfiguration configKeys);
        public Hashtable GetNameValueKeys(string sectionname, UserLogin UserLogin, int ClientId, IConfiguration configKeys);
    }
}
