using System.Collections.Generic;
using System.Dynamic;

namespace ImportTools.Models
{
    //sbose34 changes the static class to non static
    public class RmAApi
    {
        public RmAApi()
        {

        }
        //sbose34 added a parameter of Globals class object
        public string GetAPIUrl(dynamic inputobject, Globals Globals)
        {
            switch(Globals.ImportType.ToUpper())
            {
                
                case "FUNDS":
                    return "claim" + inputobject.sysExData.claimlob + "/" + inputobject.claimId + "/transaction";

                //sbose34 added for ppy
                case "CLEARCHECK":
                    return APIUrl(inputobject, Globals);
                //sbose34 added for BEAKON
                case "CLAIMSGC":
                    return APIUrl(inputobject, Globals);
                //sbose34 added for MMSEA
                case "CLAIMANTMMSEA":
                    return APIUrl(inputobject, Globals);

                default:
                    return string.Empty;
            }
        }
        //sbose34 added for API URL Manipulation
        public string APIUrl(dynamic inputobject, Globals Globals)
        {
            if ((((IDictionary<string, object>)inputobject).ContainsKey("parentformName")) && (((IDictionary<string, object>)inputobject).ContainsKey("formId")) && (((IDictionary<string, object>)inputobject).ContainsKey("parentId")))
            {
                string url = Globals.Metadata.sURL.Replace("{formName}", inputobject.parentformName).Replace("{formId}", inputobject.formId).Replace("{parentId}", inputobject.parentId);
                Globals.Metadata.sURL = url;
            }

            if ((!string.IsNullOrEmpty(Globals.Metadata.SecondURL)) && ((IDictionary<string, object>)inputobject).ContainsKey("tableid"))
            {
                string surl = Globals.Metadata.SecondURL.Replace("{tableid}", inputobject.tableid);
                Globals.Metadata.SecondURL = surl;
            }

            return Globals.Metadata.sURL;
        }
        //sbose34 added for HTTP Method Identification
        public string HTTPMethods(dynamic inputobject, Globals Globals)
        {
            if (((IDictionary<string, object>)inputobject).ContainsKey("httpMethod"))
            {
                string HTTPMethod = Globals.Metadata.HTTPMethods.Replace("{HTTPMethod}", inputobject.httpMethod);
                Globals.Metadata.HTTPMethods = HTTPMethod;
            }

            return Globals.Metadata.HTTPMethods;
        }
        //sbose34 added for PPY
        public object GetMatchingValue(dynamic obj, string name)
        {

            foreach (var item in obj)
            {
                if (item.PropertyName == name)
                {
                    return item.Value;
                }
            }
            return null;
        }

        public object GetPropertyValue(dynamic obj, string name)
        {
            if (obj == null) return false;
            if (obj.GetType() == typeof(IDictionary<string, object>))
            {
                if( obj.ContainsKey(name))
                {
                    return ((IDictionary<string, object>)obj)[name];
                }
            }
         else   if (obj.GetType() == typeof(ExpandoObject))
            {
                if( ((IDictionary<string, object>)obj).ContainsKey(name))
                {
                   return ((IDictionary<string, object>)obj)[name];
                }
            }
                else if (obj.GetType() == typeof(List<MappingConfigField>)) 
                {

                return GetMatchingValue(obj, name);
                }
            else if (obj.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
            {
                
                if (((Newtonsoft.Json.Linq.JObject) obj).ContainsKey(name))
                {
                    return ((Newtonsoft.Json.Linq.JObject)obj)[name];
                }
            }

            else if (obj.GetType().GetProperty("ClaimsRefId") !=null)  //vini new
            {
                return obj.ClaimsRefId;
            }
            return  null;
        }
        //sbose34 added a parameter of Globals class object
        public string GetDisplayErrorField(Globals Globals)
        {
            switch (Globals.ImportType.ToUpper())
            {

                case "FUNDS":
                    return "ctlNumber";

                //sbose34 added for BEAKON
                case "CLAIMSGC":
                    return Globals.Metadata.Keyname;
                default:
                    return string.Empty;
            }
        }
        //sbose34 added a parameter of Globals class object
        public string GetSourceErrorField(Globals Globals)
        {
            return Globals.Metadata.SourceErrorField;
        }
        //sbose34 added a parameter of Globals class object
        public string GetKeyPropertyName(Globals Globals)
        {
            switch (Globals.ImportType.ToUpper())
            {
                case "FUNDS":
                    return "ctlNumber";  //vini new

                //sbose34 added for BEAKON
                case "CLAIMSGC":
                    return Globals.Metadata.Keyname;
                default:
                    return string.Empty;
            }
        }
        //sbose34 added a parameter of Globals class object
        public dynamic CreateOptionSet(Globals Globals)
        {
            dynamic optionset = new ExpandoObject();
            optionset.ByPassScriptEditor = Globals.ImportToolsOptionset.GlobalTab.BypassScriptEditor;
            optionset.AllowCreationOfNewEntities = Globals.ImportToolsOptionset.GlobalTab.AllowCreationOfNewEntities;
            optionset.EntityMatchByName = Globals.ImportToolsOptionset.GlobalTab.EntityMatchByName;
            optionset.EntityMatchByTaxId = Globals.ImportToolsOptionset.GlobalTab.EntityMatchByTaxId;
            optionset.UseFirstEntity = Globals.ImportToolsOptionset.GlobalTab.UseFirstEntity;
            optionset.UseSuffixCode = Globals.ImportToolsOptionset.GlobalTab.UseSuffixCode;
            optionset.UseZipForPayee = Globals.ImportToolsOptionset.GlobalTab.UseZipForPayee;
            optionset.MigrationImport = Globals.ImportToolsOptionset.MainTab.MigrationImport;
            optionset.BypassActivityLogs = Globals.ImportToolsOptionset.GlobalTab.BypassActivityLogs;
            switch (Globals.ImportType.ToUpper())
            {

                case "FUNDS":

                    optionset.ByPassSupervisoryApproval = Globals.ImportToolsOptionset.PaymentTab.BypassSupervisoryApproval;
                    optionset.AllowDuplicatePayments = Globals.ImportToolsOptionset.PaymentTab.AllowDuplicatePayments;
                    optionset.AddnewReserve = Globals.ImportToolsOptionset.PaymentTab.NewReserve;
                    optionset.UseImportPayeeInfoForPayment = Globals.ImportToolsOptionset.PaymentTab.UseImportPayeeInfoForPayment;
                    optionset.ImportReason = Globals.ImportToolsOptionset.PaymentTab.ImportReason;
                    optionset.ImportMedicalData = Globals.ImportToolsOptionset.PaymentTab.ImportMedicalData;
                    optionset.ImportPrintedChecks = Globals.ImportToolsOptionset.PaymentTab.ImportPrintedChecks;
                    optionset.ImportProviderInvNumber = Globals.ImportToolsOptionset.PaymentTab.ImportProviderInvNumber;
                    optionset.QueuedPayments = Globals.ImportToolsOptionset.PaymentTab.QueuedPayments;
                    optionset.UseFeePayments = Globals.ImportToolsOptionset.PaymentTab.UseFeePayments;
                    optionset.SetEnclosureFlagforFeePayments = Globals.ImportToolsOptionset.PaymentTab.SetEnclosureFlagforFeePayments;
                    optionset.MedTransactionType = Globals.ImportToolsOptionset.PaymentTab.MedTransactionType;
                    optionset.MedPaymentDate = Globals.ImportToolsOptionset.PaymentTab.MedPaymentDate;
                    optionset.MedIdentifier = Globals.ImportToolsOptionset.PaymentTab.MedIdentifier;
                    optionset.MedPrintedStatus = Globals.ImportToolsOptionset.PaymentTab.MedPrintedStatus;
                    optionset.OthTransactionType = Globals.ImportToolsOptionset.PaymentTab.OthTransactionType;
                    optionset.OthPaymentDate = Globals.ImportToolsOptionset.PaymentTab.OthPaymentDate;
                    optionset.OthIdentifier = Globals.ImportToolsOptionset.PaymentTab.OthIdentifier;
                    optionset.OthPrintedStatus = Globals.ImportToolsOptionset.PaymentTab.OthPrintedStatus;
                    optionset.DistributionTypeCode = Globals.ImportToolsOptionset.PaymentTab.DistributionTypeCode;
                    optionset.JurisdictionalMedicalReserve = Globals.ImportToolsOptionset.PaymentTab.JurisdictionalMedicalReserve;
                    optionset.JurisdictionalOtherReserve = Globals.ImportToolsOptionset.PaymentTab.JurisdictionalOtherReserve;
                    if (string.Equals(Globals.ImportToolsOptionset.PaymentTab.MatchClaimantBy, "SUFFIX", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        optionset.oMatchClmntBySuffix = true;
                    }
                    else
                    {
                        optionset.oMatchClmntBySuffix = false;
                    }
                    break;
                //sbose34 added for PPY
                case "CLEARCHECK":

                    break;
                //sbose34 added for BEAKON
                case "CLAIMSGC":

                    break;
                //sbose34 added for MMSEA
                case "CLAIMANTMMSEA":
                    optionset.RREID = Globals.ImportToolsOptionset.MainTab.RREID;
                    break;

                default:
                    return string.Empty;
            }
            return optionset;
        }

    }
}
