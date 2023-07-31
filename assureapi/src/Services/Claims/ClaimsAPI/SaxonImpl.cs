#pragma warning disable S125//To be done later
//namespace Claims.API
//{
//    using Claims.Common;
//    using Claims.Security;
//    using System.Xml;
//    using System.Linq;

//    public class SaxonImpl
//    {
//        /// <summary>
//        /// Source XML document.
//        /// </summary>
//        private XmlDocument context;

//        /// <summary>
//        /// Current user.
//        /// </summary>
//        private readonly UserLogin loggedinuser;

//        /// <summary>
//        /// Current client's id
//        /// </summary>
//        private readonly int currentclientid;

//        /// <summary>
//        /// Counter for control count.
//        /// </summary>
//        private int counter = 0;

//        /// <summary>
//        /// Initializes a new instance of the <see cref="SaxonImpl" /> class.
//        /// </summary>
//        /// <param name="doc">View XML</param>
//        /// <param name="user">Logged in user</param>
//        /// <param name="clientid">Current client's id</param>
//        public SaxonImpl(XmlDocument doc, UserLogin user, int clientid)
//        {
//            this.context = doc;
//            this.loggedinuser = user;
//            this.currentclientid = clientid;
//        }

//        /// <summary>
//        /// Finalizes an instance of the <see cref="SaxonImpl" /> class.
//        /// </summary>
//        ~SaxonImpl()
//        {
//            this.context = null;
//        }

//        /// <summary>
//        /// Increments and gets the value of control counter.
//        /// </summary>
//        /// <returns>returns the modulus value.</returns>
//        public int Counter()
//        {
//            ++this.counter;
//            return this.counter % 2;
//        }

//        /// <summary>
//        /// Gets the value of control counter.
//        /// </summary>
//        /// <returns>returns the modulus value.</returns>
//        public int ReturnCounter()
//        {
//            return this.counter % 2;
//        }

//        /// <summary>
//        /// Resets the value of control counter.
//        /// </summary>
//        /// <returns>returns the actual value.</returns>
//        public int ResetCounter()
//        {
//            int returnvalue = this.counter;
//            this.counter = 0;
//            return returnvalue;
//        }

//        /// <summary>
//        /// Returns substring of string separated by delimiter.
//        /// </summary>
//        /// <param name="data">Delimited string</param>
//        /// <param name="delim">Delimiter used</param>
//        /// <returns>Part of string</returns>
//        public string GetSubString(string data, string delim)
//        {
//            string value = data.Contains("|") ? data.Substring(0, data.IndexOf('|')) : data;
//            return value;
//        }

//        /// <summary>
//        /// Function will concatenate two input strings.
//        /// </summary>
//        /// <param name="s1">string 1</param>
//        /// <param name="s2">string 2</param>
//        /// <returns>return string value.</returns>
//        public string Concat(string s1, string s2)
//        {
//            return string.Concat(s1, s2);
//        }

//        /// <summary>
//        /// Evaluate node from source XML.
//        /// </summary>
//        /// <param name="expression">node path.</param>
//        /// <returns>Returns the fetched XML node.</returns>
//        public XmlNode Evaluate(string expression)
//        {
//            XmlNode node = this.context.SelectSingleNode("//BlankNode");
//            if (!string.IsNullOrEmpty(expression))
//            {
//                node = this.context.SelectSingleNode(expression);

//                if (node == null || string.IsNullOrEmpty(node?.InnerText.Trim()))
//                {
//                    node = this.context.SelectSingleNode("//BlankNode");
//                }
//            }

//            return node;
//        }

//        /// <summary>
//        /// Set multi code lookup data without error code.
//        /// </summary>
//        /// <param name="expression">Provides the path of code value.</param>
//        /// <returns>Returns the fetched node.</returns>
//        public XmlNode EvaluateCodes(string expression)
//        {
//            XmlNode node = this.context.SelectSingleNode("//BlankNode");
//            if (!string.IsNullOrEmpty(expression))
//            {
//                string innertext = string.Empty;
//                node = this.context.SelectSingleNode(expression);
//                if (node == null)
//                {
//                    node = this.context.SelectSingleNode("//BlankNode");
//                }
//                else
//                {
//                    foreach (XmlNode xnode in node)
//                    {
//                        innertext = string.IsNullOrEmpty(innertext)
//                            ? xnode.InnerText
//                            : string.Concat(innertext, ", ", xnode.InnerText);
//                    }

//                    node.InnerText = innertext;
//                }
//            }

//            return node;
//        }

//        /// <summary>
//        /// Show entity list lookup data without error code.
//        /// </summary>
//        /// <param name="expression">Path for XML node.</param>
//        /// <returns>Return string value of node.</returns>
//        public string GetValue(string expression)
//        {
//            string nodeText = string.Empty;
//            if (!string.IsNullOrEmpty(expression))
//            {
//                XmlNode node = this.context.SelectSingleNode(expression);
//                node = node ?? this.context.SelectSingleNode("//BlankNode");
//                nodeText = node.InnerText;
//            }

//            return nodeText;
//        }

//        /// <summary>
//        /// Show multi code lookup data in CSV format.
//        /// </summary>
//        /// <param name="expression">Node path.</param>
//        /// <returns>Returns CSV formatted text.</returns>
//        public string ToCsv(string expression)
//        {
//            expression += "/Item";
//            string concat = string.Empty;
//            XmlNodeList nodes;
//            if (!string.IsNullOrEmpty(expression))
//            {
//                nodes = this.context.SelectNodes(expression);
//                if (nodes?.Count > 0)
//                {
//                    concat = string.Join(',', nodes.Cast<XmlNode>().Select(x => x.InnerText));
//                }
//            }

//            return concat;
//        }

//        /// <summary>
//        /// Format time.
//        /// </summary>
//        /// <param name="p_sDataValue">Time as string.</param>
//        /// <returns>Returns time value in string.</returns>
//        public string FormatTime(string p_sDataValue)
//        {
//            XmlNode node = this.context.SelectSingleNode(p_sDataValue);
//            if (node == null)
//            {
//                return "-";
//            }

//            p_sDataValue = node.InnerText;
//            if (string.IsNullOrEmpty(p_sDataValue))
//            {
//                p_sDataValue = "-";
//            }
//            else
//            {
//                p_sDataValue = Conversion.GetDBTimeFormat(p_sDataValue, "t");
//            }

//            return p_sDataValue;
//        }

//        /// <summary>
//        /// Format date time.
//        /// </summary>
//        /// <param name="p_sDataValue">Date as string.</param>
//        /// <returns>Returns formatted date time.</returns>
//        public string FormatDateTime(string p_sDataValue)
//        {
//            string returnstring = Conversion.GetDBDTTMFormat(p_sDataValue, "d", "t");
//            if (string.IsNullOrEmpty(returnstring))
//            {
//                returnstring = "-";
//            }

//            return returnstring;
//        }

//        /// <summary>
//        /// Format currency.
//        /// </summary>
//        /// <param name="p_sDataValue">currency value</param>
//        /// <returns>Returns currency as string.</returns>
//        public string FormatCurrency(string p_sDataValue)
//        {
//            string culture = CommonFunctions.GetCulture(0, CommonFunctions.NavFormType.None, this.loggedinuser.objRiskmasterDatabase.ConnectionString);
//            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
//            double amt = Conversion.ConvertStrToDouble(p_sDataValue);
//            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(culture);
//            return amt.ToString("c");
//        }
//    }
//}
#pragma warning restore S125
