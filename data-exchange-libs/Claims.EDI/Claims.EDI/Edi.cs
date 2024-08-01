using Claims.ExtractTool.Models;
using Claims.Common;
using Claims.Security;
using Claims.Cache;
using Claims.EDI.Factories;
using Claims.EDI.Interfaces;
using Claims.EDI.Helpers;

namespace Claims.EDI
{
    /// <param name="RuleEngine">RuleEngine.</param>
    /// <param name="Globals">Globals.</param>
    public class Edi(RuleEngine RuleEngine, Globals Globals)
    {
        private readonly RuleEngine ruleEngine = RuleEngine;
        public readonly Globals Globals = Globals;

        public RuleEngine Execute()
        {
            UserLogin userLogin = new UserLogin(Globals.UserName, Globals.DSN, Conversion.ConvertStrToInteger(Globals.ClientId), Globals.Configuration, Globals.ConnectionStrings);
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            RuleEngine objRuleEngine = ruleEngine;
            int p_clientId = Conversion.ConvertStrToInteger(Globals.ClientId);

            ProcessData(objRuleEngine, userLogin, objCache, p_clientId);

            return objRuleEngine;

        }

        private void ProcessData(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache, int p_clientId)
        {
            string countryShortCode = Helpers.Common.GetVariableCodeValue(Globals.Module, 1);
            IEdi ediObject = EdiFactory.CreateEDIObject(countryShortCode);
            ediObject.ProcessEdi(objRuleEngine, userLogin, objCache, p_clientId);
        }
    }
}
