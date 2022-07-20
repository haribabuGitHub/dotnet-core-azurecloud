using Claims.Models;
using Claims.Security;

namespace Utilities.Infrastructure.Security
{
    public class DataSources : RiskmasterDatabase
    {
        /// <summary>
        /// DataSources constructor.
        /// </summary>
        public DataSources(int p_iDsnId, bool p_bFindDBType, int p_iClientId, ConnectionStrings connectionStringKeys) : base(p_iDsnId, p_bFindDBType,p_iClientId, connectionStringKeys)
        {
            base.EnforceCheckSum = false;               
            base.FindDBType = p_bFindDBType;           
            this.Load(p_iDsnId);

        }
    }
}
