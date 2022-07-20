using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
    public interface ISecurityAdaptor
    {
        public bool GetDriverList(XmlDocument p_objDocIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
    }
}
