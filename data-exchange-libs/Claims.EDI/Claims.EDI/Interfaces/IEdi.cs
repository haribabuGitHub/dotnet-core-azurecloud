using Claims.Cache;
using Claims.ExtractTool.Models;
using Claims.Security;

namespace Claims.EDI.Interfaces
{
    public interface IEdi
    {
        public void ProcessEdi(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache, int p_clientId);
    }
}
