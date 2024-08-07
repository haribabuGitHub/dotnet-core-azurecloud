using Claims.ExtractTool.Models;
using Claims.Common;
using Claims.Security;
using Claims.Cache;
using Claims.EDI.Factories;
using Claims.EDI.Interfaces;
using System;

namespace Claims.EDI
{
    /// <param name="RuleEngine">RuleEngine.</param>
    /// <param name="Globals">Globals.</param>
    /// <param name="ProcessEvent">ProcessEvent.</param>
    public class Edi(RuleEngine RuleEngine, Globals Globals, Enum ProcessEvent)
    {
        private readonly RuleEngine ruleEngine = RuleEngine;
        public readonly Globals Globals = Globals;
        private readonly Enum processEvent = ProcessEvent;

        public RuleEngine Execute()
        {
            UserLogin userLogin = new UserLogin(Globals.UserName, Globals.DSN, Conversion.ConvertStrToInteger(Globals.ClientId), Globals.Configuration, Globals.ConnectionStrings);
            LocalCache objCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            RuleEngine objRuleEngine = ruleEngine;
            int p_clientId = Conversion.ConvertStrToInteger(Globals.ClientId);

            switch (processEvent)
            {
                case Enums.InHouseValidationExtractEvents.PREEXTRACT:
                    ProcessPreExtractData(objRuleEngine, userLogin, objCache, p_clientId);
                    break;
                case Enums.InHouseValidationExtractEvents.POSTEXTRACT:
                    ProcessPostExtractData(objRuleEngine, userLogin, objCache);
                    break;

            }

            return objRuleEngine;

        }

        private void ProcessPreExtractData(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache, int p_clientId)
        {
            string countryShortCode = Helpers.Common.GetVariableCodeValue(Globals.Module, 1);
            IEdi ediObject = EdiFactory.CreateEDIObject(countryShortCode);
            ediObject.ProcessEdiPreExtract(objRuleEngine, userLogin, objCache, p_clientId);
        }

        private void ProcessPostExtractData(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache)
        {
            string countryShortCode = Helpers.Common.GetVariableCodeValue(Globals.Module, 1);
            IEdi ediObject = EdiFactory.CreateEDIObject(countryShortCode);
            ediObject.ProcessEdiPostExtract(objRuleEngine, userLogin, objCache);
        }
    }
}
