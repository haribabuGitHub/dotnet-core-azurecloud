// <copyright file="PolicySearchConfigHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.PolicySearch;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// PolicySearchConfigHelper.
    /// </summary>
    public static class PolicySearchConfigHelper
    {
        /// <summary>InputTemplate For Get .</summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocPolicySearchConfig()
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<PolicySearchConfig> ");
            sXml.Append("<SysName></SysName>");
            sXml.Append("<PolSym></PolSym>");
            sXml.Append("<Module></Module>");
            sXml.Append("<Lob></Lob>");
            sXml.Append("<PolNum></PolNum>");
            sXml.Append("<PolState></PolState>");
            sXml.Append("<LocCmpny></LocCmpny>");
            sXml.Append("<LossDate></LossDate>");
            sXml.Append("<AgntNum></AgntNum>");
            sXml.Append("<InsrdZip></InsrdZip>");
            sXml.Append("<CustNum></CustNum>");
            sXml.Append("<MstrCmpny></MstrCmpny>");
            sXml.Append("<InsrdCity></InsrdCity>");
            sXml.Append("<InsrdSSN></InsrdSSN>");
            sXml.Append("<GrpNum></GrpNum>");
            sXml.Append("<InsrdLastName></InsrdLastName>");
            sXml.Append("<InsrdFirstName></InsrdFirstName>");
            sXml.Append("<InsrdName></InsrdName>");
            sXml.Append("<SysNameText></SysNameText>");
            sXml.Append("<PolSymText></PolSymText>-");
            sXml.Append("<ModuleText></ModuleText>");
            sXml.Append("<LobText></LobText>");
            sXml.Append("<PolNumText></PolNumText>");
            sXml.Append("<PolStateText></PolStateText>");
            sXml.Append("<LocCmpnyText></LocCmpnyText>");
            sXml.Append("<LossDateText></LossDateText>");
            sXml.Append("<AgntNumText></AgntNumText>  ");
            sXml.Append("<InsrdZipText></InsrdZipText>");
            sXml.Append("<CustNumText></CustNumText>");
            sXml.Append("<MstrCmpnyText></MstrCmpnyText>");
            sXml.Append("<InsrdCityText></InsrdCityText>");
            sXml.Append("<InsrdSSNText></InsrdSSNText>");
            sXml.Append("<GrpNumText></GrpNumText>");
            sXml.Append("<InsrdLastNameText></InsrdLastNameText>");
            sXml.Append("<InsrdFirstNameText></InsrdFirstNameText>");
            sXml.Append("<InsrdNameText></InsrdNameText>");
            sXml.Append("</PolicySearchConfig>");

            xmlNodeDoc.LoadXml(sXml.ToString());

            return xmlNodeDoc;
        }

        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="inputpolicysearchparams">The PolicySearch.</param>
        /// <returns>Message Template for Save.</returns>
        internal static XmlDocument SaveTemplate(PolicySearch inputpolicysearchparams)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<PolicySearchConfig> ");
            sXml.Append("<SysName>" + inputpolicysearchparams.SysName + "</SysName>");
            sXml.Append("<PolSym>" + inputpolicysearchparams.PolSym + "</PolSym>");
            sXml.Append("<Module>" + inputpolicysearchparams.Module + "</Module>");
            sXml.Append("<Lob>" + inputpolicysearchparams.Lob + "</Lob>");
            sXml.Append("<PolNum>" + inputpolicysearchparams.PolNum + "</PolNum>");
            sXml.Append("<PolState>" + inputpolicysearchparams.PolState + "</PolState>");
            sXml.Append("<LocCmpny>" + inputpolicysearchparams.LocCmpny + "</LocCmpny>");
            sXml.Append("<LossDate>" + inputpolicysearchparams.LossDate + "</LossDate>");
            sXml.Append("<AgntNum>" + inputpolicysearchparams.AgntNum + "</AgntNum>");
            sXml.Append("<InsrdZip>" + inputpolicysearchparams.InsrdZip + "</InsrdZip>");
            sXml.Append("<CustNum>" + inputpolicysearchparams.CustNum + "</CustNum>");
            sXml.Append("<MstrCmpny>" + inputpolicysearchparams.MstrCmpny + "</MstrCmpny>");
            sXml.Append("<InsrdCity>" + inputpolicysearchparams.InsrdCity + "</InsrdCity>");
            sXml.Append("<InsrdSSN>" + inputpolicysearchparams.InsrdSSN + "</InsrdSSN>");
            sXml.Append("<GrpNum>" + inputpolicysearchparams.GrpNum + "</GrpNum>");
            sXml.Append("<InsrdLastName>" + inputpolicysearchparams.InsrdLastName + "</InsrdLastName>");
            sXml.Append("<InsrdFirstName>" + inputpolicysearchparams.InsrdLastName + "</InsrdFirstName>");
            sXml.Append("<InsrdName>" + inputpolicysearchparams.InsrdName + "</InsrdName>");
            sXml.Append("<SysNameText>" + inputpolicysearchparams.SysNameText + "</SysNameText>");
            sXml.Append("<PolSymText>" + inputpolicysearchparams.PolSymText + "</PolSymText>");
            sXml.Append("<ModuleText>" + inputpolicysearchparams.ModuleText + "</ModuleText>");
            sXml.Append("<LobText>" + inputpolicysearchparams.LobText + "</LobText>");
            sXml.Append("<PolNumText>" + inputpolicysearchparams.PolNumText + "</PolNumText>");
            sXml.Append("<PolStateText>" + inputpolicysearchparams.PolStateText + "</PolStateText>");
            sXml.Append("<LocCmpnyText>" + inputpolicysearchparams.LocCmpnyText + "</LocCmpnyText>");
            sXml.Append("<LossDateText>" + inputpolicysearchparams.LossDateText + "</LossDateText>");
            sXml.Append("<AgntNumText>" + inputpolicysearchparams.AgntNumText + "</AgntNumText>");
            sXml.Append("<InsrdZipText>" + inputpolicysearchparams.InsrdZipText + "</InsrdZipText>");
            sXml.Append("<CustNumText>" + inputpolicysearchparams.CustNumText + "</CustNumText>");
            sXml.Append("<MstrCmpnyText>" + inputpolicysearchparams.MstrCmpnyText + "</MstrCmpnyText>");
            sXml.Append("<InsrdCityText>" + inputpolicysearchparams.InsrdCityText + "</InsrdCityText>");
            sXml.Append("<InsrdSSNText>" + inputpolicysearchparams.InsrdSSNText + "</InsrdSSNText>");
            sXml.Append("<GrpNumText>" + inputpolicysearchparams.GrpNumText + "</GrpNumText>");
            sXml.Append("<InsrdLastNameText>" + inputpolicysearchparams.InsrdLastNameText + "</InsrdLastNameText>");
            sXml.Append("<InsrdFirstNameText>" + inputpolicysearchparams.InsrdFirstNameText + "</InsrdFirstNameText>");
            sXml.Append("<InsrdNameText>" + inputpolicysearchparams.InsrdNameText + "</InsrdNameText>");
            sXml.Append("</PolicySearchConfig> ");
            xmlNodeDoc.LoadXml(sXml.ToString());

            return xmlNodeDoc;
        }

        /// <summary>GetPolicySearchConfigSetup list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="policysearchconfigAdaptor">The supplementalgridAdaptor.</param>
        /// <returns>GetPolicySearchConfigSetup list.</returns>
        internal static PolicySearchMapping GetPolicySearchConfigSetup(UserLogin objUserLogin, IPolicySearchConfigAdaptor policysearchconfigAdaptor)
        {
            PolicySearchMapping objPolicySearchMapping = new PolicySearchMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocPolicySearchConfig();
            policysearchconfigAdaptor.GetSavedPolicySrchConfig(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<PolicySearch> policysearchlist = new List<PolicySearch>();

                foreach (XmlNode objListHead in xmlServiceDoc.SelectNodes("/PolicySearchConfig"))
                {
                    XmlNode sysname = objListHead.SelectSingleNode("./SysName");
                    XmlNode polsym = objListHead.SelectSingleNode("./PolSym");
                    XmlNode module = objListHead.SelectSingleNode("./Module");
                    XmlNode lob = objListHead.SelectSingleNode("./Lob");
                    XmlNode polnum = objListHead.SelectSingleNode("./PolNum");
                    XmlNode polstate = objListHead.SelectSingleNode("./PolState");
                    XmlNode loccmpny = objListHead.SelectSingleNode("./LocCmpny");
                    XmlNode lossdate = objListHead.SelectSingleNode("./LossDate");
                    XmlNode agntnum = objListHead.SelectSingleNode("./AgntNum");
                    XmlNode insrdzip = objListHead.SelectSingleNode("./InsrdZip");
                    XmlNode custnum = objListHead.SelectSingleNode("./CustNum");
                    XmlNode mstrcmpny = objListHead.SelectSingleNode("./MstrCmpny");
                    XmlNode insrdcity = objListHead.SelectSingleNode("./InsrdCity");
                    XmlNode insrdssn = objListHead.SelectSingleNode("./InsrdSSN");
                    XmlNode grpnum = objListHead.SelectSingleNode("./GrpNum");
                    XmlNode insrdlastname = objListHead.SelectSingleNode("./InsrdLastName");
                    XmlNode insrdfirstname = objListHead.SelectSingleNode("./InsrdFirstName");
                    XmlNode insrdname = objListHead.SelectSingleNode("./InsrdName");
                    XmlNode sysnametext = objListHead.SelectSingleNode("./SysNameText");
                    XmlNode polsymtext = objListHead.SelectSingleNode("./PolSymText");
                    XmlNode moduletext = objListHead.SelectSingleNode("./ModuleText");
                    XmlNode lobtext = objListHead.SelectSingleNode("./LobText");
                    XmlNode polnumtext = objListHead.SelectSingleNode("./PolNumText");
                    XmlNode polstatetext = objListHead.SelectSingleNode("./PolStateText");
                    XmlNode loccmpnytext = objListHead.SelectSingleNode("./LocCmpnyText");
                    XmlNode lossdatetext = objListHead.SelectSingleNode("./LossDateText");
                    XmlNode agntnumtext = objListHead.SelectSingleNode("./AgntNumText");
                    XmlNode insrdziptext = objListHead.SelectSingleNode("./InsrdZipText");
                    XmlNode custnumtext = objListHead.SelectSingleNode("./CustNumText");
                    XmlNode mstrcmpnytext = objListHead.SelectSingleNode("./MstrCmpnyText");
                    XmlNode insrdcitytext = objListHead.SelectSingleNode("./InsrdCityText");
                    XmlNode insrdssntext = objListHead.SelectSingleNode("./InsrdSSNText");
                    XmlNode grpnumtext = objListHead.SelectSingleNode("./GrpNumText");
                    XmlNode insrdlastnametext = objListHead.SelectSingleNode("./InsrdLastNameText");
                    XmlNode insrdfirstnametext = objListHead.SelectSingleNode("./InsrdFirstNameText");
                    XmlNode insrdnametext = objListHead.SelectSingleNode("./InsrdNameText");
                    PolicySearch listItem = new PolicySearch()
                    {
                        SysName = PolicySearchConfigSetting(sysname),
                        PolSym = PolicySearchConfigSetting(polsym),
                        Module = PolicySearchConfigSetting(module),
                        Lob = PolicySearchConfigSetting(lob),
                        PolNum = PolicySearchConfigSetting(polnum),
                        PolState = PolicySearchConfigSetting(polstate),
                        LocCmpny = PolicySearchConfigSetting(loccmpny),
                        LossDate = PolicySearchConfigSetting(lossdate),
                        AgntNum = PolicySearchConfigSetting(agntnum),
                        InsrdZip = PolicySearchConfigSetting(insrdzip),
                        CustNum = PolicySearchConfigSetting(custnum),
                        MstrCmpny = PolicySearchConfigSetting(mstrcmpny),
                        InsrdCity = PolicySearchConfigSetting(insrdcity),
                        InsrdSSN = PolicySearchConfigSetting(insrdssn),
                        GrpNum = PolicySearchConfigSetting(grpnum),
                        InsrdLastName = PolicySearchConfigSetting(insrdlastname),
                        InsrdFirstName = PolicySearchConfigSetting(insrdfirstname),
                        InsrdName = PolicySearchConfigSetting(insrdname),
                        SysNameText = sysnametext.InnerText,
                        PolSymText = polsymtext.InnerText,
                        ModuleText = moduletext.InnerText,
                        LobText = lobtext.InnerText,
                        PolNumText = polnumtext.InnerText,
                        PolStateText = polstatetext.InnerText,
                        LocCmpnyText = loccmpnytext.InnerText,
                        LossDateText = lossdatetext.InnerText,
                        AgntNumText = agntnumtext.InnerText,
                        InsrdZipText = insrdziptext.InnerText,
                        CustNumText = custnumtext.InnerText,
                        MstrCmpnyText = mstrcmpnytext.InnerText,
                        InsrdCityText = insrdcitytext.InnerText,
                        InsrdSSNText = insrdssntext.InnerText,
                        GrpNumText = grpnumtext.InnerText,
                        InsrdLastNameText = insrdlastnametext.InnerText,
                        InsrdFirstNameText = insrdfirstnametext.InnerText,
                        InsrdNameText = insrdnametext.InnerText,
                    };
                    policysearchlist.Add(listItem);
                }

                objPolicySearchMapping.Embedded = new PolicySearchMappingList() { PolicySearchs = policysearchlist };
            }

            return objPolicySearchMapping;
        }

        /// <summary>SavePolicySearchConfigSetup.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="policysearchconfigAdaptor">The policysearchconfigAdaptor.</param>
        /// <param name="inputpolicysearchparams">The inputpolicysearchparams.</param>
        /// <returns>Save PolicySearchConfigsetup. </returns>
        internal static PolicySearch SavePolicySearchConfigSetup(UserLogin objUserLogin, IPolicySearchConfigAdaptor policysearchconfigAdaptor, PolicySearch inputpolicysearchparams)
        {
            PolicySearch policysearchresponse = new PolicySearch();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = SaveTemplate(inputpolicysearchparams);
            policysearchconfigAdaptor.SavePolicySrchConfig(xmlTemplate, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return policysearchresponse;
        }

        private static bool PolicySearchConfigSetting(XmlNode node)
        {
            return node?.InnerText?.ToLower().Equals("true") ?? false;
        }
    }
}