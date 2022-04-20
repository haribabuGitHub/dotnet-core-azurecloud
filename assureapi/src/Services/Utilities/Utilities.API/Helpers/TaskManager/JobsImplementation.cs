// <copyright file="JobsImplementation.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers.TaskManager
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Xml.Linq;
    using Claims.Common;

    /// <summary>
    /// Jobs implementation class.
    /// </summary>
    public class JobsImplementation
    {
        /// <summary>
        /// The context.
        /// </summary>
        private readonly XDocument context = null;

        /// <summary>
        /// The object make control mandatory.
        /// </summary>
        private List<string> objMakeControlMandatory = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsImplementation"/> class.
        /// </summary>
        /// <param name="doc">The document.</param>
        public JobsImplementation(XDocument doc)
        {
            this.context = doc;
        }

        /// <summary>
        /// Gets or sets the read write nodes.
        /// </summary>
        /// <value>
        /// The read write nodes.
        /// </value>
        public List<string> ReadWriteNodes { get; set; } = null;

        /// <summary>
        /// Gets or sets the read only nodes.
        /// </summary>
        /// <value>
        /// The read only nodes.
        /// </value>
        public List<string> ReadOnlyNodes { get; set; } = null;

        /// <summary>
        /// Gets or sets the read only lookup button nodes.
        /// </summary>
        /// <value>
        /// The read only lookup button nodes.
        /// </value>
        public List<string> LookUpButtonReadOnlyNodes { get; set; } = null;

        /// <summary>
        /// Gets or sets the read only lookup input field nodes.
        /// </summary>
        /// <value>
        /// The read only lookup input field nodes.
        /// </value>
        public List<string> LookUpInputFieldReadOnlyNodes { get; set; } = null;

        /// <summary>
        /// Gets or sets is icon view.
        /// </summary>
        public string IsIconView { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [favorite claim].
        /// </summary>
        /// <value>
        /// <c>true</c>.
        /// </value>
        public bool IsImportantClaim { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Important Event].
        /// </summary>
        /// <value>
        /// <c>true</c>.
        /// </value>
        public bool IsImportantEvent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [node exist].
        /// </summary>
        /// <value>
        /// <c>true</c>.
        /// </value>
        public bool IsNodeExist { get; set; }

        /// <summary>
        /// Gets or sets expanded right child nodes.
        /// </summary>
        public string ExpandedRightChildNodes { get; set; } = null;

        /// <summary>
        /// Gets or sets Show Maximize for financial summary.
        /// </summary>
        public string ShowMaximize { get; set; } = null;

        /// <summary>
        /// Gets or sets a value indicating whether [show financial summary].
        /// </summary>
        public bool ShowFinSummary { get; set; } = default;

        /// <summary>
        /// Gets or sets a value indicating whether financial summary visible or not.
        /// </summary>
        public bool ShowTempAccess { get; set; } = default;

        /// <summary>
        /// Gets or sets a value indicating whether temporary access is true or not.
        /// </summary>
        public bool TempAccess { get; set; } = default;

        /// <summary>
        /// Gets or sets the read only field mark node.
        /// </summary>
        /// <value>
        /// The read only field mark node.
        /// </value>
        public List<string> ReadOnlyFieldMarkNode { get; set; } = null;

        /// <summary>
        /// Gets or sets the make control mandatory list.
        /// </summary>
        /// <value>
        /// The make control non mandatory list.
        /// </value>
        public List<string> MakeControlMandatoryList
        {
            get
            {
                return this.objMakeControlMandatory ?? new List<string>();
            }

            set
            {
                this.objMakeControlMandatory = value;
            }
        }

        /// <summary>
        /// Gets or sets the make control non mandatory list.
        /// </summary>
        /// <value>
        /// The make control non mandatory list.
        /// </value>
        public List<string> MakeControlNonMandatoryList { get; set; } = null;

        /// <summary>
        /// Gets or sets the required for navigation.
        /// </summary>
        /// <value>
        /// The required for navigation.
        /// </value>
        public List<string> RequiredForNavigation { get; set; }

        /// <summary>
        /// Make Control Non Mandatory list.
        /// </summary>
        /// <param name="formName">Name of the form.</param>
        public void MakeControlNonMandatory()
        {
            XElement internalNode = this.context.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("SysNotReqNew", System.StringComparison.InvariantCultureIgnoreCase));
            var sysNotReqViewlist = !object.ReferenceEquals(internalNode, null) ? internalNode.Attribute("value").Value : string.Empty;
            if (this.MakeControlNonMandatoryList != null)
            {
                sysNotReqViewlist = sysNotReqViewlist + "|" + string.Join("|", this.MakeControlNonMandatoryList.ToArray());
                this.MakeControlNonMandatoryList.Clear();
                IEnumerable<XElement> elements = this.context.Descendants("control").Where(x => x.Attribute("name") != null && sysNotReqViewlist.Contains(x.Attribute("name").Value));
                foreach (XElement node in elements)
                {
                    var ctlName = node.Attribute("name").Value;
                    this.MakeControlNonMandatoryList.Add(ctlName);
                }
            }
        }

        /// <summary>
        /// Check if control is in read only list.
        /// </summary>
        /// <param name="ctlName">Name of the control.</param>
        /// <param name="isReadOnlyInXml">The is read only in XML.</param>
        /// <param name="button">Button of a Lookup control.</param>
        /// <param name="inputField">Input of a Lookup control.</param>
        /// <returns>
        ///   <c>true</c> if [is read only field] [the specified s control name]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsReadOnlyField(string ctlName, string isReadOnlyInXml, string button, string inputField)
        {
            bool isLookupButton = Conversion.CastToType<bool>(button, out _);
            bool isLookupInputField = Conversion.CastToType<bool>(inputField, out _);

            if (object.ReferenceEquals(this.RequiredForNavigation, null))
            {
                this.RequiredForNavigation = new List<string>();
            }

            if (this.RequiredForNavigation.Contains(ctlName))
            {
                return false;
            }

            bool isReadOnly = this.SetReadOnly(isLookupButton, isLookupInputField);
            bool readOnlyPageExceptSupp = this.SetReadOnlyPageExceptSupp(isLookupButton, isLookupInputField);
            bool readOnlyPageForSupp = this.SetreadOnlyPageForSupp(ctlName, isLookupButton, isLookupInputField);
            bool returnValue = Conversion.CastToType<bool>(isReadOnlyInXml, out _);
            if (this.GetReadOnlyPageExceptSupp(ctlName, isReadOnly, readOnlyPageExceptSupp, readOnlyPageForSupp))
            {
                return true;
            }

            this.GetLookUpButton(ctlName, isLookupButton, isLookupInputField, ref returnValue);
            if (this.GetReadOnlyPageForSupp(ctlName))
            {
                return true;
            }

            if (!object.ReferenceEquals(this.ReadWriteNodes, null) && this.ReadWriteNodes.Contains(ctlName))
            {
                return false;
            }

            if (!object.ReferenceEquals(this.ReadOnlyNodes, null) && this.ReadOnlyNodes.Contains(ctlName) && !isLookupButton && !isLookupInputField)
            {
                returnValue = true;
            }

            if (!object.ReferenceEquals(this.ReadOnlyFieldMarkNode, null) && !isLookupButton && !isLookupInputField)
            {
                foreach (string fieldMark in this.ReadOnlyFieldMarkNode)
                {
                    if (ctlName.StartsWith(fieldMark))
                    {
                        returnValue = true;
                        break;
                    }
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Makes the control non mandatory.
        /// </summary>
        /// <param name="rmaRef">Reference of the s control.</param>
        /// <param name="ctlName">Name of the s control.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="isrequiredinxml">required attribute of xml.</param>
        /// <returns>
        /// required attribute value.
        /// </returns>
        public bool MakeControlMandatory(string rmaRef, string ctlName, string formName, string isrequiredinxml)
        {
            bool returnValue = isrequiredinxml == "yes";
            var propName = this.ToCamelCase(rmaRef);
            var actualRefPath = this.GenerateRef(rmaRef, formName, "ref");
            if (!string.IsNullOrEmpty(actualRefPath))
            {
                if (actualRefPath != "=")
                {
                    actualRefPath = actualRefPath + "." + propName;
                }
                else
                {
                    actualRefPath = propName;
                }
            }

            if (this.MakeControlMandatoryList != null)
            {
                XElement internalNode = this.context.Descendants("control").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(ctlName, System.StringComparison.InvariantCultureIgnoreCase));
                var tabName = string.Empty;

                if (internalNode.Parent.Parent.Name.LocalName == "group")
                {
                    tabName = internalNode.Parent.Parent.Attribute("name").Value;
                }

                if (this.MakeControlMandatoryList.Contains(ctlName))
                {
                    returnValue = true;
                    this.MakeControlMandatoryList.Remove(ctlName);
                    this.MakeControlMandatoryList.Add(actualRefPath + "|" + ctlName + "|" + tabName);
                }

                if (isrequiredinxml == "yes" && !this.MakeControlMandatoryList.Contains(actualRefPath + "|" + ctlName + "|" + tabName))
                {
                    this.MakeControlMandatoryList.Add(actualRefPath + "|" + ctlName + "|" + tabName);
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the Refkds.
        /// </summary>
        /// <param name="refPath">The reference path.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="nodeName">Node Name.</param>
        /// <returns>The node reference.</returns>
        public string GenerateRef(string refPath, string formName, string nodeName)
        {
            string returnValue = "=";

            if (refPath.ToLower().Contains("jurisdictionals"))
            {
                return "jurisdictionals";
            }
            else if (refPath.ToLower().Contains("supplementals"))
            {
                return "supplementals";
            }
            else if (refPath.IndexOf("/Acord/") != -1 && refPath.Length > 18)
            {
                return "acord";
            }
            else if (refPath.ToLower().Contains("admtable"))
            {
                return "supplementals";
            }
            else if (refPath.ToLower().Contains("customparameter"))
            {
                return "customParameter";
            }

            string firstRef = refPath.Split('|').First();

            if (firstRef.LastIndexOf("/@") > -1)
            {
                firstRef = firstRef.Substring(0, firstRef.LastIndexOf("/@"));
            }

            formName = this.SetFormName(formName);

            if (nodeName == "parentControl")
            {
                string[] list = firstRef.Split('/');
                switch (list.Count())
                {
                    case 1:
                        return this.ToCamelCase(list[0]);
                    case 2:
                        return this.ToCamelCase(list[0]) + "." + this.ToCamelCase(list[1]);
                    case 3:
                        return this.ToCamelCase(list[0]) + "." + this.ToCamelCase(list[1]) + "." + this.ToCamelCase(list[2]);
                    case 4:
                        return this.ToCamelCase(list[0]) + "." + this.ToCamelCase(list[1]) + "." + this.ToCamelCase(list[2]) + "." + this.ToCamelCase(list[3]);
                }
            }
            else
            {
                returnValue = this.GetReturnValue(firstRef, formName);
            }

            return returnValue;
        }

        /// <summary>
        /// Gets the unique identifier.
        /// </summary>
        /// <returns>
        /// The unique identifier.
        /// </returns>
        public string GetUniqueId()
        {
            var propName = string.Empty;
            XElement node = this.context.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("SysFormIdName", System.StringComparison.InvariantCultureIgnoreCase));
            if (node != null)
            {
                var formIdName = node.Attribute("value").Value;
                XElement nodeFormId = this.context.Descendants("control").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(formIdName, System.StringComparison.InvariantCultureIgnoreCase));
                if (nodeFormId == null)
                {
                    nodeFormId = this.context.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(formIdName, System.StringComparison.InvariantCultureIgnoreCase));
                }

                if (nodeFormId != null)
                {
                    propName = this.ToCamelCase(nodeFormId.Attribute("ref").Value);
                }
            }

            return !object.ReferenceEquals(propName, null) ? propName : string.Empty;
        }

        /// <summary>
        /// Generates the item reference.
        /// </summary>
        /// <param name="refPath">The reference path.</param>
        /// <returns>the item set ref.</returns>
        public string GenerateItemRef(string refPath)
        {
            if (refPath.LastIndexOf("/option") > -1)
            {
                refPath = refPath.Substring(0, refPath.LastIndexOf("/option"));
            }

            refPath = refPath[(refPath.LastIndexOf("/") + 1) ..];
            refPath = this.ToCamelCase(refPath);
            return refPath;
        }

        /// <summary>
        /// Removes the special characters.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <returns>the title after changes.</returns>
        public string RemoveSpecialCharacters(string title)
        {
            title = title.Replace(@"\", @"\\").Replace("\"", "\\\"");
            return title;
        }

        /// <summary>
        /// get child expanded attributes.
        /// </summary>
        /// <param name="childNodeName">name of child node.</param>
        /// <returns>Returns true or false.</returns>
        public bool GetExpandedChildAttribute(string childNodeName)
        {
            bool result = false;
            if (childNodeName.Equals("enhancednotes", System.StringComparison.CurrentCultureIgnoreCase))
            {
                childNodeName = "notes";
            }

            if (!string.IsNullOrEmpty(this.ExpandedRightChildNodes))
            {
                if (this.ExpandedRightChildNodes.ToLower().Split('|').Length > 0)
                {
                    result = this.ExpandedRightChildNodes.Contains(childNodeName.ToLower());
                }
            }
            else if (!this.IsNodeExist)
            {
                result = true;
            }

            return result;
        }

        /// <summary>
        /// Get Show Maximize for financial summary.
        /// </summary>
        /// <returns>true or false.</returns>
        public bool GetShowMaximize()
        {
            bool result = this.ShowMaximize == "true";
            return result;
        }

        /// <summary>
        /// Get icon view attribute.
        /// </summary>
        /// <returns>return true or false in string format.</returns>
        public string GetIsIconView()
        {
            return this.IsIconView;
        }

        /// <summary>
        /// Get important claim attribute.
        /// </summary>
        /// <returns>return true or false in string format.</returns>
        public bool GetImportantClaim()
        {
            return this.IsImportantClaim;
        }

        /// <summary>
        /// Get important event attribute.
        /// </summary>
        /// <returns>return true or false in string format.</returns>
        public bool GetImportantEvent()
        {
            return this.IsImportantEvent;
        }

        /// <summary>
        /// To the camel case.
        /// </summary>
        /// <param name="referencePath">The reference path.</param>
        /// <returns>The node reference in camel case.</returns>
        public string ToCamelCase(string referencePath)
        {
            bool isSupplementals = false;

            string firstRef = referencePath.Split('|').First();

            if (firstRef.LastIndexOf("/@") > -1)
            {
                firstRef = firstRef.Substring(0, firstRef.LastIndexOf("/@"));
            }

            if (firstRef.Contains("Supplementals") || firstRef.Contains("Jurisdictionals") || (firstRef.IndexOf("/Acord/") != -1 && firstRef.Length > 18) || firstRef.Contains("ADMTable"))
            {
                isSupplementals = true;
            }

            if (firstRef.LastIndexOf("/@") > -1)
            {
                firstRef = firstRef.Substring(0, firstRef.LastIndexOf("/@"));
            }

            firstRef = firstRef[(firstRef.LastIndexOf("/") + 1) ..];

            if (string.IsNullOrEmpty(firstRef) || !char.IsUpper(firstRef[0]) || isSupplementals)
            {
                return firstRef;
            }

            char[] chars = firstRef.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                if (i == 1 && !char.IsUpper(chars[i]) && i == chars.Length)
                {
                    break;
                }

                bool hasNext = i + 1 < chars.Length;
                if (i > 0 && hasNext && !char.IsUpper(chars[i + 1]))
                {
                    break;
                }

                char c;
#if HAVE_CHAR_TO_STRING_WITH_CULTURE
                c = char.ToLower(chars[i], CultureInfo.InvariantCulture);
#else
                c = char.ToLowerInvariant(chars[i]);
#endif
                chars[i] = c;
            }

            return new string(chars);
        }

        /// <summary>
        /// used to show Financial Summary Chart by form name.
        /// </summary>
        /// <param name="formName">the form name.</param>
        /// <returns>true or false.</returns>
        public bool ShowFinancialSummaryChart(string formName)
        {
            bool success = false;
            bool showFinancialSummaryChart = false;
            switch (formName)
            {
                case "claimwc":
                case "claimgc":
                case "claimpc":
                case "claimdi":
                case "claimva":
                case "claimhc":
                case "claimlc":
                    showFinancialSummaryChart = true;
                    break;
            }

            if (this.TempAccess)
            {
                showFinancialSummaryChart = false;
            }

            if (showFinancialSummaryChart && this.ShowFinSummary)
            {
                success = true;
            }

            return success;
        }

        /// <summary>
        /// Get important claim attribute.
        /// </summary>
        /// <param name="formName">form name.</param>
        /// <returns>return true or false in string format.</returns>
        public bool ShowTemporaryAccess(string formName)
        {
            bool success = false;
            bool showForForms = true;
            switch (formName)
            {
                case "reserve":
                case "autotransactions":
                case "diarydetails":
                case "funds":
                case "reservecurrent":
                case "createDiary":
                case "attachdiary":
                case "Timeandexpensedetails":
                case "TimeExpenseInvoice":
                case "autoclaimchecks":
                case "nonocc":
                case "futurepayments":
                case "bankaccount":
                case "deposit":
                case "bankinginfo":
                case "withholding":
                case "combinedpayment":
                    showForForms = false;
                    break;
            }

            if (this.ShowTempAccess && showForForms)
            {
                success = true;
            }

            return success;
        }

        private bool SetreadOnlyPageForSupp(string ctlName, bool isLookupButton, bool isLookupInputField)
        {
            return ((!object.ReferenceEquals(this.LookUpButtonReadOnlyNodes, null) && isLookupButton) || (!object.ReferenceEquals(this.LookUpInputFieldReadOnlyNodes, null) && isLookupInputField)) && this.ReadOnlyNodes.Contains("readOnlyPageForSupp") && ctlName.StartsWith("supp_");
        }

        private bool SetReadOnlyPageExceptSupp(bool isLookupButton, bool isLookupInputField)
        {
            return ((!object.ReferenceEquals(this.LookUpButtonReadOnlyNodes, null) && isLookupButton) || (!object.ReferenceEquals(this.LookUpInputFieldReadOnlyNodes, null) && isLookupInputField)) && this.ReadOnlyNodes.Contains("readOnlyPageExceptSupp");
        }

        private bool SetReadOnly(bool isLookupButton, bool isLookupInputField)
        {
            return ((!object.ReferenceEquals(this.LookUpButtonReadOnlyNodes, null) && isLookupButton) || (!object.ReferenceEquals(this.LookUpInputFieldReadOnlyNodes, null) && isLookupInputField)) && this.ReadOnlyNodes.Contains("readOnlyPage");
        }

        private string GetParentInstanceValue(string firstRef)
        {
            string[] list = firstRef.Split('/');
            int count = firstRef.Split('/').Count();
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "parent" && list[i + 1].ToLower() == "instance")
                {
                    return "sysExData." + this.ToCamelCase(list[i + 2]);
                }
            }

            return string.Empty;
        }

        private string GetInstanceValue(string firstRef)
        {
            string[] list = firstRef.Split('/');
            int count = firstRef.Split('/').Count();
            for (int i = 0; i < count; i++)
            {
                if (list[i].ToLower() == "sysexdata" && list[i + 2].ToLower() == "instance")
                {
                    return "sysExData." + this.ToCamelCase(list[i + 1]) + "." + this.ToCamelCase(list[i + 3]);
                }
            }

            return string.Empty;
        }

        private string GetReturnNodeValue(string firstRef, string formName)
        {
            string returnValue = string.Empty;
            Match match = Regex.Match(firstRef, @"SysExData/([A-Za-z0-9\-]+)/Instance", RegexOptions.IgnoreCase);
            Match matchOne = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
            Match matchThree = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
            if (firstRef.ToLower().Contains("parent/instance"))
            {
                returnValue = this.GetParentInstanceValue(firstRef);
            }
            else if (match.Success)
            {
                returnValue = this.GetInstanceValue(firstRef);
            }
            else if (matchThree.Success)
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Count();
                for (int i = 0; i < count; i++)
                {
                    if (list[i].ToLower() == "sysexdata")
                    {
                        return "sysExData." + this.ToCamelCase(formName) + "." + this.ToCamelCase(list[i + 2]);
                    }
                }
            }
            else if (matchOne.Success)
            {
                string[] list = firstRef.Split('/');
                int count = firstRef.Split('/').Count();
                for (int i = 0; i < count; i++)
                {
                    if (list[i].ToLower() == "sysexdata")
                    {
                        return "sysExData." + this.ToCamelCase(formName);
                    }
                }
            }
            else
            {
                return "sysExData";
            }

            return returnValue;
        }

        private string GetReturnValue(string firstRef, string formName)
        {
            string returnValue = string.Empty;
            if (firstRef.ToLower().Contains("sysexdata"))
            {
                returnValue = this.GetReturnNodeValue(firstRef, formName);
            }
            else
            {
                List<string> refList = firstRef.Split('/').SkipWhile<string>(x => !x.Equals(formName, System.StringComparison.InvariantCultureIgnoreCase)).ToList();
                if (refList.Count > 0)
                {
                    refList.RemoveAt(0);

                    if (refList.Count.Equals(1))
                    {
                        return "=";
                    }
                    else if (refList.Count > 0)
                    {
                        refList.RemoveAt(refList.Count - 1);
                        List<string> camelCaseRef = new List<string>();
                        refList.ForEach(x => { camelCaseRef.Add(this.ToCamelCase(x)); });
                        return string.Join(".", camelCaseRef);
                    }
                }
            }

            return returnValue;
        }

        private string SetFormName(string formName)
        {
            switch (formName)
            {
                case "claimwc":
                case "claimgc":
                case "claimpc":
                case "claimdi":
                case "claimva":
                case "claimhc":
                case "claimlc":
                    formName = "claim";
                    break;
                case "Splits":
                    formName = "FundsTransSplit";
                    break;
                case "futurepayments":
                case "thirdpartypayments":
                    formName = "FundsAutoSplit";
                    break;
                case "adjuster":
                    formName = "ClaimAdjuster";
                    break;
                case "vehiclequotation":
                case "propertylossquotation":
                    formName = "ClaimXQuotation";
                    break;
                case "pidependent":
                    formName = "PiXDependent";
                    break;
                case "unit":
                    formName = "UnitXClaim";
                    break;
                case "propertyloss":
                    formName = "ClaimXPropertyLoss";
                    break;
                case "pimedstaff":
                    formName = "PiMedicalStaff";
                    break;
                case "litigation":
                    formName = "ClaimXLitigation";
                    break;
                case "autoclaimchecks":
                    formName = "FundsAuto";
                    break;
                case "medwatch":
                    formName = "EventMedwatch";
                    break;
                case "policyinsurer":
                    formName = "PolicyXInsurer";
                    break;
                case "policyreinsurer":
                    formName = "PolicyXReInsurer";
                    break;
                case "staff":
                    formName = "MedicalStaff";
                    break;
                case "bankaccount":
                    formName = "Account";
                    break;
                case "orghierarchymaint":
                    formName = "OrgHierarchy";
                    break;
                case "dependent":
                    formName = "EmpXDependent";
                    break;
                case "TimeExpenseInvoice":
                    formName = "AcctRec";
                    break;
                case "Timeandexpensedetails":
                    formName = "AcctRecDetail";
                    break;
                case "insuredloss":
                    formName = "ClaimXInsuredUnit";
                    break;
                case "policycoverage":
                    formName = "PolicyXCvgType";
                    break;
            }

            return formName;
        }

        private bool GetReadOnlyPageExceptSupp(string ctlName, bool isReadOnly, bool readOnlyPageExceptSupp, bool readOnlyPageForSupp)
        {
            if (isReadOnly)
            {
                return true;
            }
            else if (readOnlyPageExceptSupp)
            {
                if (!ctlName.StartsWith("supp_"))
                {
                    return true;
                }
            }
            else if (readOnlyPageForSupp)
            {
                return true;
            }

            return false;
        }

        private void GetLookUpButton(string ctlName, bool isLookupButton, bool isLookupInputField, ref bool returnValue)
        {
            if (isLookupButton)
            {
                if (!object.ReferenceEquals(this.LookUpButtonReadOnlyNodes, null) && this.LookUpButtonReadOnlyNodes.Contains(ctlName))
                {
                    returnValue = true;
                }
            }
            else if (isLookupInputField && !object.ReferenceEquals(this.LookUpInputFieldReadOnlyNodes, null) && this.LookUpInputFieldReadOnlyNodes.Contains(ctlName))
            {
                returnValue = true;
            }
        }

        private bool GetReadOnlyPageForSupp(string ctlName)
        {
            if (!object.ReferenceEquals(this.ReadOnlyNodes, null) && this.ReadOnlyNodes.Contains("readOnlyPage"))
            {
                return true;
            }
            else if (!object.ReferenceEquals(this.ReadOnlyNodes, null) && this.ReadOnlyNodes.Contains("readOnlyPageExceptSupp"))
            {
                if (!ctlName.StartsWith("supp_"))
                {
                    return true;
                }
            }
            else if (!object.ReferenceEquals(this.ReadOnlyNodes, null) && this.ReadOnlyNodes.Contains("readOnlyPageForSupp") && ctlName.StartsWith("supp_"))
            {
                return true;
            }

            return false;
        }
    }
}
