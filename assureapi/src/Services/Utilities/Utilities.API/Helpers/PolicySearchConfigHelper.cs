// <copyright file="PolicySearchConfigHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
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
            XElement templateObject = XElement.Parse(@"
                  <PolicySearchConfig>
                   <SysName></SysName>
                   <PolSym></PolSym>
                   <Module></Module>
                   <Lob></Lob>
                   <PolNum></PolNum>
                   <PolState></PolState>
                   <LocCmpny></LocCmpny>
                   <LossDate></LossDate>
                   <AgntNum></AgntNum>
                   <InsrdZip></InsrdZip>
                   <CustNum></CustNum>
                   <MstrCmpny></MstrCmpny>
                   <InsrdCity></InsrdCity>
                   <InsrdSSN></InsrdSSN>
                   <GrpNum></GrpNum>
                   <InsrdLastName></InsrdLastName>
                   <InsrdFirstName></InsrdFirstName>
                   <InsrdName></InsrdName>
                   <SysNameText></SysNameText>
                   <PolSymText></PolSymText>
                   <ModuleText></ModuleText>
                   <LobText></LobText>
                   <PolNumText></PolNumText>
                   <PolStateText></PolStateText>
                   <LocCmpnyText></LocCmpnyText>
                   <LossDateText></LossDateText>
                   <AgntNumText></AgntNumText>
                   <InsrdZipText></InsrdZipText>
                   <CustNumText></CustNumText>
                   <MstrCmpnyText></MstrCmpnyText>
                   <InsrdCityText></InsrdCityText>
                   <InsrdSSNText></InsrdSSNText>
                   <GrpNumText></GrpNumText>
                   <InsrdLastNameText></InsrdLastNameText>
                   <InsrdFirstNameText></InsrdFirstNameText>
                   <InsrdNameText></InsrdNameText>
                   </PolicySearchConfig>
                ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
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
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>GetPolicySearchConfigSetup list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="policysearchconfigAdaptor">The supplementalgridAdaptor.</param>
        /// <returns>GetPolicySearchConfigSetup list.</returns>
        internal static PolicySearchMapping GetPolicySearchConfigSetup(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IPolicySearchConfigAdaptor policysearchconfigAdaptor)
        {
            PolicySearchMapping objPolicySearchMapping = new PolicySearchMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocPolicySearchConfig();
            policysearchconfigAdaptor.GetSavedPolicySrchConfig(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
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

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return objPolicySearchMapping;
        }

        /// <summary>SavePolicySearchConfigSetup.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="configKeys">The configKeys.</param>
        /// <param name="connectionStringKeys">The connectionStringKeys.</param>
        /// <param name="policysearchconfigAdaptor">The policysearchconfigAdaptor.</param>
        /// <param name="inputpolicysearchparams">The inputpolicysearchparams.</param>
        /// <returns>Save PolicySearchConfigsetup. </returns>
        internal static PolicySearch SavePolicySearchConfigSetup(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, IPolicySearchConfigAdaptor policysearchconfigAdaptor, PolicySearch inputpolicysearchparams)
        {
            PolicySearch policysearchresponse = new PolicySearch();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = SaveTemplate(inputpolicysearchparams);
            policysearchconfigAdaptor.SavePolicySrchConfig(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId, configKeys, connectionStringKeys);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return policysearchresponse;
        }

        private static bool PolicySearchConfigSetting(XmlNode node)
        {
            if (node != null && node.InnerText != null)
            {
                return node.InnerText.ToLower() == "true";
            }
            else
            {
                return false;
            }
        }
    }
}