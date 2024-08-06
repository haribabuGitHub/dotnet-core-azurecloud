namespace Claims.EDI.Services
{
    using System.Collections.Generic;
    using Claims.ExtractTool.Models;
    using Newtonsoft.Json.Linq;
    using Claims.Security;
    using Claims.Cache;
    using System.Linq;
    using Claims.EDI.Interfaces;
    using Claims.EDI.Shared.Interfaces;
    using Claims.EDI.Helpers;

    public class EdiUS : IEdi
    {
        public void ProcessEdiPreExtract(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache, int p_clientId)
        {
            string parentKey = objRuleEngine.Mapping.ExtractPattern.RelationKey;
            string parentKeyValue = string.Empty;
            string connectionString = userLogin.objRiskmasterDatabase.ConnectionString;

            foreach (JObject parentField in objRuleEngine.ResultList)// For parent object array
            {
                List<string> ErrorList = new List<string>();
                parentKeyValue = parentField[parentKey].ToString();

                foreach (var childObject in objRuleEngine.ChildResultList)
                {
                    Mapping mapping = objRuleEngine.Mapping;
                    ExtractRecord childExtractMapping = mapping.ExtractRecordsDetails.Find(x => x.ExtractIdentifier == childObject.Key);
                    if (childExtractMapping != null)
                    {
                        JArray list = (JArray)childObject.Value;
                        var ChildRows = list.Where(x => x[parentKey].ToString() == parentKeyValue).ToList();
                        foreach (var e in ChildRows)
                        {
                            JObject singleChild = (JObject)e;
                            

                            Dictionary<string, dynamic> InputParams = new Dictionary<string, dynamic>()
                            {
                                {"parentObj", parentField},
                                {"childObj", singleChild}
                            };

                            Helpers.DataManipulation dataManipulation = new Helpers.DataManipulation(connectionString, objCache, p_clientId);
                            dataManipulation.ParentChildManipulations(InputParams, ErrorList);

                            IJurisdiction jurisObject = JurisdictionalFactory.CreateJurisdictionObject("US", parentField["JurisdictionCode"].ToString().Substring(0, 2));
                            jurisObject.ProcessJurisValidations(InputParams, userLogin, ErrorList);
                        }
                    }
                }
            }
        }

        public void ProcessEdiPostExtract(RuleEngine objRuleEngine, UserLogin userLogin, LocalCache objCache)
        {
            string parentKey = objRuleEngine.Mapping.ExtractPattern.RelationKey;
            string parentKeyValue = string.Empty;
            string connectionString = userLogin.objRiskmasterDatabase.ConnectionString;

            foreach (JObject parentField in objRuleEngine.ResultList) //For parent object array
            {
                List<string> ErrorList = new List<string>();
                parentKeyValue = parentField[parentKey].ToString();

                foreach (var childObject in objRuleEngine.ChildResultList)
                {
                    Mapping mapping = objRuleEngine.Mapping;
                    ExtractRecord childExtractMapping = mapping.ExtractRecordsDetails.Find(x => x.ExtractIdentifier == childObject.Key);
                    if (childExtractMapping != null)
                    {
                        JArray list = (JArray)childObject.Value;
                        var ChildRows = list.Where(x => x[parentKey].ToString() == parentKeyValue).ToList();
                        foreach (var e in ChildRows)
                        {
                            JObject singleChild = (JObject)e;


                            Dictionary<string, dynamic> InputParams = new Dictionary<string, dynamic>()
                            {
                                {"parentObj", parentField},
                                {"childObj", singleChild}
                            };

                            PostExtract postExtract = new PostExtract(connectionString, objCache);
                            postExtract.PostExtractOperations(InputParams);
                        }
                    }
                }
            }
        }
    }
}
