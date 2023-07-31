using Claims.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Claims.Application
{
    public class UXImpl
    {
        /// <summary>
        /// The context
        /// </summary>
        private readonly XDocument context = null;

        /// <summary>
        /// is Temp Access
        /// </summary>
        private bool isTempAccess = default(bool);

        /// <summary>
        /// Expanded child nodes
        /// </summary>
        private string objExpandedRightChildNodes = null;

        /// <summary>
        /// The object read only lookup button nodes
        /// </summary>
        private List<string> objLookUpButtonReadOnlyNodes = null;

        /// <summary>
        /// The object read only lookup input field nodes
        /// </summary>
        private List<string> objLookUpInputFieldReadOnlyNodes = null;

        /// <summary>
        /// The object make control mandatory
        /// </summary>
        private List<string> objMakeControlMandatory = null;

        /// <summary>
        /// The object make control non mandatory
        /// </summary>
        private List<string> objMakeControlNonMandatory = null;

        /// <summary>
        /// The object read only field mark node
        /// </summary>
        private List<string> objReadOnlyFieldMarkNode = null;

        /// <summary>
        /// The object read only nodes
        /// </summary>
        private List<string> objReadOnlyNodes = null;

        /// <summary>
        /// The object read write nodes
        /// </summary>
        private List<string> objReadWriteNodes = null;
        /// <summary>
        /// show financial summary.
        /// </summary>
        private bool objShowFinSummary = default(bool);

        /// <summary>
        /// Show Maximize.
        /// </summary>
        private string objShowMaximize = null;
        /// <summary>
        /// The right child list
        /// </summary>
        private List<string> rightChildList = new List<string>();

        /// <summary>
        /// show Temporary Access
        /// </summary>
        private bool showTemporaryAccess = default(bool);
        /// <summary>
        /// Initializes a new instance of the <see cref="UXImpl" /> class.
        /// </summary>
        /// <param name="doc">The document.</param>
        public UXImpl(XDocument doc)
        {
            context = doc;
        }

        /// <summary>
        /// Gets or sets expanded right child nodes
        /// </summary>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public string ExpandedRightChildNodes
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objExpandedRightChildNodes;

            set => objExpandedRightChildNodes = value;
        }

        /// <summary>
        /// Gets or sets is icon view
        /// </summary>
        public string IsIconView { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [favorite claim].
        /// </summary>
        /// <value>
        /// <c>true</c>
        /// </value>
        public bool IsImportantClaim { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Important Event].
        /// </summary>
        /// <value>
        /// <c>true</c>
        /// </value>
        public bool IsImportantEvent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [node exist].
        /// </summary>
        /// <value>
        /// <c>true</c>
        /// </value>
        public bool IsNodeExist { get; set; }

        /// <summary>
        /// Gets or sets the read only lookup button nodes.
        /// </summary>
        /// <value>
        /// The read only lookup button nodes.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> LookUpButtonReadOnlyNodes
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objLookUpButtonReadOnlyNodes;

            set => objLookUpButtonReadOnlyNodes = value;
        }

        /// <summary>
        /// Gets or sets the read only lookup input field nodes.
        /// </summary>
        /// <value>
        /// The read only lookup input field nodes.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> LookUpInputFieldReadOnlyNodes
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objLookUpInputFieldReadOnlyNodes;

            set => objLookUpInputFieldReadOnlyNodes = value;
        }

        /// <summary>
        /// Gets or sets the make control mandatory list.
        /// </summary>
        /// <value>
        /// The make control non mandatory list.
        /// </value>
        public List<string> MakeControlMandatoryList
        {
            get => objMakeControlMandatory ?? new List<string>();

            set => objMakeControlMandatory = value;
        }

        /// <summary>
        /// Gets or sets the make control non mandatory list.
        /// </summary>
        /// <value>
        /// The make control non mandatory list.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> MakeControlNonMandatoryList
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objMakeControlNonMandatory;

            set => objMakeControlNonMandatory = value;
        }

        /// <summary>
        /// Gets or sets the read only field mark node.
        /// </summary>
        /// <value>
        /// The read only field mark node.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> ReadOnlyFieldMarkNode
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objReadOnlyFieldMarkNode;

            set => objReadOnlyFieldMarkNode = value;
        }

        /// <summary>
        /// Gets or sets the read only nodes.
        /// </summary>
        /// <value>
        /// The read only nodes.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> ReadOnlyNodes
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objReadOnlyNodes;

            set => objReadOnlyNodes = value;
        }

        /// <summary>
        /// Gets or sets the read write nodes.
        /// </summary>
        /// <value>
        /// The read write nodes.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> ReadWriteNodes
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objReadWriteNodes;

            set => objReadWriteNodes = value;
        }
        /// <summary>
        /// Gets or sets the required for navigation.
        /// </summary>
        /// <value>
        /// The required for navigation.
        /// </value>
        public List<string> RequiredForNavigation { get; set; }

        /// <summary>
        /// Gets or sets the right child list.
        /// </summary>
        /// <value>
        /// The right child list.
        /// </value>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public List<string> RightChildList
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => rightChildList;

            set => rightChildList = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether [show financial summary].
        /// </summary>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public bool ShowFinSummary
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objShowFinSummary;

            set => objShowFinSummary = value;
        }

        /// <summary>
        /// Gets or sets Show Maximize for financial summary.
        /// </summary>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public string ShowMaximize
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => objShowMaximize;

            set => objShowMaximize = value;
        }
        /// <summary>
        /// Gets or sets a value indicating whether financial summary visible or not.
        /// </summary>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public bool ShowTempAccess
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => showTemporaryAccess;

            set => showTemporaryAccess = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether temporary access is true or not
        /// </summary>
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public bool TempAccess
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get => isTempAccess;

            set => isTempAccess = value;
        }
        /// <summary>
        /// Generates the item reference.
        /// </summary>
        /// <param name="refPath">The reference path.</param>
        /// <returns>the item set ref</returns>
        public string GenerateItemRef(string refPath)
        {
#pragma warning disable S2692 // "IndexOf" checks should not be for positive numbers
            if (refPath.LastIndexOf("/option") > 0)
            {
                refPath = refPath.Substring(0, refPath.LastIndexOf("/option"));
            }
#pragma warning restore S2692 // "IndexOf" checks should not be for positive numbers

            refPath = refPath.Substring(refPath.LastIndexOf("/") + 1);
            refPath = ToCamelCase(refPath);
            return refPath;
        }

        /// <summary>
        /// Gets the Ref
        /// </summary>
        /// <param name="refPath">The reference path.</param>
        /// <param name="formName">Name of the form.</param>
        /// <param name="nodeName">Node Name.</param>
        /// <returns>The node reference</returns>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public string GenerateRef(string refPath, string formName, string nodeName)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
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

#pragma warning disable S6608 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"
            string firstRef = refPath.Split('|').First();
#pragma warning restore S6608 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"

            if (firstRef.LastIndexOf("/@") > -1)
            {
                firstRef = firstRef.Substring(0, firstRef.LastIndexOf("/@"));
            }

            formName = UpdateFormName(formName);

            if (nodeName == "parentControl")
            {
                return ToCamelCaseRef(firstRef);
            }
            else
            {
#pragma warning disable SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
                Match match = Regex.Match(firstRef, @"SysExData/([A-Za-z0-9\-]+)/Instance", RegexOptions.IgnoreCase);
#pragma warning restore SYSLIB1045 // Convert to 'GeneratedRegexAttribute'.
                Match matchOne = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
                Match matchThree = Regex.Match(firstRef, @"SysExData/" + formName + @"/([A-Za-z0-9\-]+)/([A-Za-z0-9\-]+)", RegexOptions.IgnoreCase);
                if (firstRef.ToLower().Contains("sysexdata"))
                {
                    if (firstRef.ToLower().Contains("parent/instance"))
                    {
                        string[] list = firstRef.Split('/');
#pragma warning disable CA1829 // Use Length/Count property instead of Count() when available
                        int count = firstRef.Split('/').Count();
#pragma warning restore CA1829 // Use Length/Count property instead of Count() when available
                        for (int i = 0; i < count; i++)
                        {
                            if (list[i].ToLower() == "parent" && list[i + 1].ToLower() == "instance")
                            {
                                return $"sysExData.{ToCamelCase(list[i + 2])}";
                            }
                        }
                    }
                    else if (match.Success)
                    {
                        string[] list = firstRef.Split('/');
#pragma warning disable CA1829 // Use Length/Count property instead of Count() when available
                        int count = firstRef.Split('/').Count();
#pragma warning restore CA1829 // Use Length/Count property instead of Count() when available
                        for (int i = 0; i < count; i++)
                        {
                            if (list[i].ToLower() == "sysexdata" && list[i + 2].ToLower() == "instance")
                            {
                                return $"sysExData.{ToCamelCase(list[i + 1])}.{ToCamelCase(list[i + 3])}";
                            }
                        }
                    }
                    else if (matchThree.Success)
                    {
                        string[] list = firstRef.Split('/');
#pragma warning disable CA1829 // Use Length/Count property instead of Count() when available
                        int count = firstRef.Split('/').Count();
#pragma warning restore CA1829 // Use Length/Count property instead of Count() when available
                        for (int i = 0; i < count; i++)
                        {
                            if (list[i].ToLower() == "sysexdata")
                            {
                                return $"sysExData.{ToCamelCase(formName)}.{ToCamelCase(list[i + 2])}";
                            }
                        }
                    }
                    else if (matchOne.Success)
                    {
                        string[] list = firstRef.Split('/');
#pragma warning disable CA1829 // Use Length/Count property instead of Count() when available
                        int count = firstRef.Split('/').Count();
#pragma warning restore CA1829 // Use Length/Count property instead of Count() when available
                        for (int i = 0; i < count; i++)
                        {
                            if (list[i].ToLower() == "sysexdata")
                            {
                                return $"sysExData.{ToCamelCase(formName)}";
                            }
                        }
                    }
                    else
                    {
                        returnValue = "sysExData";
                    }
                }
                else
                {
                    List<string> refList = firstRef.Split('/').SkipWhile<string>(x => !x.Equals(formName, System.StringComparison.InvariantCultureIgnoreCase)).ToList();
                    if (refList.Count > 0)
                    {
                        refList.RemoveAt(0);

                        if (refList.Count.Equals(1))
                        {
                            returnValue = "=";
                        }
                        else if (refList.Count > 0)
                        {
                            refList.RemoveAt(refList.Count - 1);
                            List<string> camelCaseRef = new List<string>();
                            refList.ForEach(x => { camelCaseRef.Add(ToCamelCase(x)); });
                            returnValue = string.Join(".", camelCaseRef);
                        }
                    }
                }
            }

            return returnValue;
        }

        /// <summary>
        /// get child expanded attributes
        /// </summary>
        /// <param name="childNodeName">name of child node</param>
        /// <returns>Returns true or false</returns>
        public bool GetExpandedChildAttribute(string childNodeName)
        {
            bool result = false;
            if (childNodeName.Equals("enhancednotes", System.StringComparison.CurrentCultureIgnoreCase))
            {
                childNodeName = "notes";
            }

            if (!string.IsNullOrEmpty(ExpandedRightChildNodes))
            {
                if (ExpandedRightChildNodes.ToLower().Split('|').Length > 0)
                {
                    result = ExpandedRightChildNodes.Contains(childNodeName.ToLower());
                }
            }
            else if (!IsNodeExist)
            {
                result = true;
            }

            return result;
        }

        /// <summary>
        /// Get important claim attribute
        /// </summary>
        /// <returns>return true or false in string format</returns>
        public bool GetImportantClaim()
        {
            return IsImportantClaim;
        }

        /// <summary>
        /// Get important event attribute
        /// </summary>
        /// <returns>return true or false in string format</returns>
        public bool GetImportantEvent()
        {
            return IsImportantEvent;
        }

        /// <summary>
        /// Get icon view attribute
        /// </summary>
        /// <returns>return true or false in string format</returns>
        public string GetIsIconView()
        {
            return IsIconView;
        }

        /// <summary>
        /// Get Show Maximize for financial summary.
        /// </summary>
        /// <returns>true or false</returns>
        public bool GetShowMaximize()
        {
            return ShowMaximize == "true";
        }

        /// <summary>
        /// Gets the unique identifier.
        /// </summary>
        /// <returns>
        /// The unique identifier.
        /// </returns>
        public string GetUniqueId()
        {
            string propName = string.Empty;
            XElement node = context.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("SysFormIdName", System.StringComparison.InvariantCultureIgnoreCase));
            if (node != null)
            {
                string formIdName = node.Attribute("value").Value;
                XElement nodeFormId = context.Descendants("control").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(formIdName, System.StringComparison.InvariantCultureIgnoreCase));
                if (nodeFormId == null)
                {
                    nodeFormId = context.Descendants("internal").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(formIdName, System.StringComparison.InvariantCultureIgnoreCase));
                }

                if (nodeFormId != null)
                {
                    propName = ToCamelCase(nodeFormId.Attribute("ref").Value);
                }
            }

            return propName ?? string.Empty;
        }

        /// <summary>
        /// Check if control is in read only list
        /// </summary>
        /// <param name="ctlName">Name of the control.</param>
        /// <param name="isReadOnlyInXml">The is read only in XML.</param>
        /// <param name="button">Button of a Lookup control.</param>
        /// <param name="inputField">Input of a Lookup control.</param>
        /// <returns>
        ///   <c>true</c> if [is read only field] [the specified s control name]; otherwise, <c>false</c>.
        /// </returns>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public bool IsReadOnlyField(string ctlName, string isReadOnlyInXml, string button, string inputField)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool returnValue = Conversion.CastToType<bool>(isReadOnlyInXml, out bool success);
            bool isLookupButton = Conversion.CastToType<bool>(button, out success);
            bool isLookupInputField = Conversion.CastToType<bool>(inputField, out success);
            RequiredForNavigation ??= new List<string>();

            if (RequiredForNavigation.Contains(ctlName))
            {
                return false;
            }

            if (((LookUpButtonReadOnlyNodes is not null && isLookupButton) || (LookUpInputFieldReadOnlyNodes is not null && isLookupInputField)) && ReadOnlyNodes.Contains("readOnlyPage"))
            {
                return true;
            }
            else if (((LookUpButtonReadOnlyNodes is not null && isLookupButton) || (LookUpInputFieldReadOnlyNodes is not null && isLookupInputField)) && ReadOnlyNodes.Contains("readOnlyPageExceptSupp"))
            {
                if (!ctlName.StartsWith("supp_"))
                {
                    return true;
                }
            }
            else if (((LookUpButtonReadOnlyNodes is not null && isLookupButton) || (LookUpInputFieldReadOnlyNodes is not null && isLookupInputField)) && ReadOnlyNodes.Contains("readOnlyPageForSupp") && ctlName.StartsWith("supp_"))
            {
                return true;
            }

            if (isLookupButton)
            {
                if (LookUpButtonReadOnlyNodes is not null && LookUpButtonReadOnlyNodes.Contains(ctlName))
                {
                    returnValue = true;
                }
            }
            else if (isLookupInputField && LookUpInputFieldReadOnlyNodes is not null && LookUpInputFieldReadOnlyNodes.Contains(ctlName))
            {
                returnValue = true;
            }

            if (!object.ReferenceEquals(ReadOnlyNodes, null) && ReadOnlyNodes.Contains("readOnlyPage"))
            {
                return true;
            }
            else if (!object.ReferenceEquals(ReadOnlyNodes, null) && ReadOnlyNodes.Contains("readOnlyPageExceptSupp"))
            {
                if (!ctlName.StartsWith("supp_"))
                {
                    return true;
                }
            }
            else if (ReadOnlyNodes is not null && ReadOnlyNodes.Contains("readOnlyPageForSupp") && ctlName.StartsWith("supp_"))
            {
                return true;
            }

            if (!object.ReferenceEquals(ReadWriteNodes, null) && ReadWriteNodes.Contains(ctlName))
            {
                return false;
            }

            if (!object.ReferenceEquals(ReadOnlyNodes, null) && ReadOnlyNodes.Contains(ctlName) && !isLookupButton && !isLookupInputField)
            {
                returnValue = true;
            }

#pragma warning disable S6605 // Collection-specific "Exists" method should be used instead of the "Any" extension
            if (ReadOnlyFieldMarkNode is not null && !isLookupButton && !isLookupInputField && ReadOnlyFieldMarkNode.Any(x => ctlName.StartsWith(x)))
            {
                returnValue = true;
            }
#pragma warning restore S6605 // Collection-specific "Exists" method should be used instead of the "Any" extension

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
        /// required attribute value
        /// </returns>
        public string MakeControlMandatory(string rmaRef, string ctlName, string formName, string isrequiredinxml)
        {
            string returnValue = isrequiredinxml;
            string propName = ToCamelCase(rmaRef);
            string actualRefPath = GenerateRef(rmaRef, formName, "ref");
            if (!string.IsNullOrEmpty(actualRefPath))
            {
                actualRefPath = actualRefPath != "=" ? actualRefPath + "." + propName : propName;
            }

            if (MakeControlMandatoryList != null)
            {
                XElement internalNode = context.Descendants("control").FirstOrDefault(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals(ctlName, System.StringComparison.InvariantCultureIgnoreCase));
                string tabName = string.Empty;

                if (internalNode?.Parent.Parent.Name.LocalName == "group")
                {
                    tabName = internalNode.Parent.Parent.Attribute("name").Value;
                }

                if (MakeControlMandatoryList.Contains(ctlName))
                {
                    returnValue = "yes";
                    MakeControlMandatoryList.Remove(ctlName);
                    MakeControlMandatoryList.Add($"{actualRefPath}|{ctlName}|{tabName}");
                }

                if (isrequiredinxml == "yes" && !MakeControlMandatoryList.Contains($"{actualRefPath}|{ctlName}|{tabName}"))
                {
                    MakeControlMandatoryList.Add($"{actualRefPath}|{ctlName}|{tabName}");
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Make Control Non Mandatory list
        /// </summary>
        /// <param name="formName">Name of the form.</param>
        public void MakeControlNonMandatory(string formName)
        {
#pragma warning disable S2971 // "IEnumerable" LINQs should be simplified
            XElement internalNode = context.Descendants("internal").Where(x => x.Attribute("name") != null && x.Attribute("name").Value.Equals("SysNotReqNew", System.StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
#pragma warning restore S2971 // "IEnumerable" LINQs should be simplified
            string sysNotReqViewlist = !object.ReferenceEquals(internalNode, null) ? internalNode.Attribute("value").Value : string.Empty;
            if (MakeControlNonMandatoryList != null)
            {
                sysNotReqViewlist = sysNotReqViewlist + "|" + string.Join("|", objMakeControlNonMandatory.ToArray());
                objMakeControlNonMandatory.Clear();
                IEnumerable<XElement> elements = context.Descendants("control").Where(x => x.Attribute("name") != null && sysNotReqViewlist.Contains(x.Attribute("name").Value));
                foreach (XElement node in elements)
                {
                    string ctlName = node.Attribute("name").Value;
                    objMakeControlNonMandatory.Add(ctlName);
                }
            }
        }

        /// <summary>
        /// Removes the special characters.
        /// </summary>
        /// <param name="title">The title</param>
        /// <returns>the title after changes.</returns>
#pragma warning disable CA1822 // Mark members as static
        public string RemoveSpecialCharacters(string title)
#pragma warning restore CA1822 // Mark members as static
        {
            title = title.Replace(@"\", @"\\").Replace("\"", "\\\"");
            return title;
        }

        /// <summary>
        /// used to show Financial Summary Chart by form name.
        /// </summary>
        /// <param name="formName">the form name</param>
        /// <returns>true or false</returns>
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

            if (TempAccess)
            {
                showFinancialSummaryChart = false;
            }

            if (showFinancialSummaryChart && ShowFinSummary)
            {
                success = true;
            }

            return success;
        }

        /// <summary>
        /// Get important claim attribute
        /// </summary>
        /// <param name="formName">form name</param>
        /// <returns>return true or false in string format</returns>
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
                default:
                    break;
            }

            if (ShowTempAccess && showForForms)
            {
                success = true;
            }

            return success;
        }

        /// <summary>
        /// To the camel case.
        /// </summary>
        /// <param name="referencePath">The reference path.</param>
        /// <returns>The node reference in camel case.</returns>
#pragma warning disable CA1822 // Mark members as static
        public string ToCamelCase(string referencePath)
#pragma warning restore CA1822 // Mark members as static
        {
            bool isSupplementals = false;

#pragma warning disable S6608 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"
            string firstRef = referencePath.Split('|').First();
#pragma warning restore S6608 // Prefer indexing instead of "Enumerable" methods on types implementing "IList"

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

            firstRef = firstRef.Substring(firstRef.LastIndexOf("/") + 1);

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
        /// Updates the right list.
        /// </summary>
        /// <param name="buttonName">Name of the button.</param>
        /// <param name="formViewId">The formViewId.</param>
        /// <param name="rightChildNvg">The right Child.</param>
        /// <returns>Attribute Name</returns>
        public string UpdateRightList(string buttonName, string formViewId, string rightChildNvg)
        {
            bool isRightChildNvg = Conversion.ConvertStrToBool(rightChildNvg);
            int viewId = Conversion.ConvertStrToInteger(formViewId);

            if (viewId > 0 && isRightChildNvg)
            {
                RightChildList.Add(string.Format("associated-{0}", buttonName));
            }

            return buttonName;
        }

        private string ToCamelCaseRef(string firstRef)
        {
            string[] list = firstRef.Split('/');
            List<string> camelCaseStrings = new List<string>();
            foreach (string item in list)
            {
                camelCaseStrings.Add(ToCamelCase(item));
            }

            return string.Join('.', camelCaseStrings);
        }

#pragma warning disable CA1822 // Mark members as static
        private string UpdateFormName(string formName)
#pragma warning restore CA1822 // Mark members as static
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
                default:
                    break;
            }

            return formName;
        }
    }
}