namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System.Xml;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Edits the bill.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private void EditBill(XmlDocument xmlDocument, XmlElement objTmpElement, ref XmlElement objTmp, XmlDocument tempXmlDoc)
        {
            XmlElement xmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='user']");
            if (xmlElement != null && xmlElement.InnerText != string.Empty)
            {
                objTmp = xmlDocument.CreateElement("BillingOption");
                objTmp.InnerText = xmlElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// Edits the print batch froi.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditPrintBatchFROI(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objTmp;
            string isFroiBatch = tempXmlDoc.SelectNodes("//arg")[3].InnerText;
            objTmp = xmlDocument.CreateElement("IsFroiBatch");
            objTmp.InnerXml = isFroiBatch;
            objTmpElement.AppendChild(objTmp);

            string isAcordBatch = tempXmlDoc.SelectNodes("//arg")[4].InnerText;
            objTmp = xmlDocument.CreateElement("IsAcordBatch");
            objTmp.InnerXml = isAcordBatch;
            objTmpElement.AppendChild(objTmp);
            return objTmp;
        }

        /// <summary>
        /// Edits the document to RTF.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditDocToRTF(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objXmlElement = xmlDocument.CreateElement("Serverlist");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[4].InnerText.Trim()[3..].Replace("\"", string.Empty);
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDocument.CreateElement("SourceFileLocation");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[5].InnerText.Replace(@"\\", @"\").Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDocument.CreateElement("DestFileLocation");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[6].InnerText.Replace(@"\\", @"\").Trim()[3..];
            objTmpElement.AppendChild(objXmlElement);
            objXmlElement = xmlDocument.CreateElement("DbServer");
            objXmlElement.InnerText = tempXmlDoc.SelectNodes("//arg")[7].InnerText.Trim()[3..].Replace("\"", string.Empty);
            objTmpElement.AppendChild(objXmlElement);
            return objXmlElement;
        }

        /// <summary>
        /// Edits the recent events.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="tempXmlDoc">The temporary XML document.</param>
        /// <returns></returns>
        private XmlElement EditRecentEvents(XmlDocument xmlDocument, XmlElement objTmpElement, XmlDocument tempXmlDoc)
        {
            XmlElement objTmp = xmlDocument.CreateElement("UserId");
            objTmp.InnerText = tempXmlDoc.SelectNodes("//arg")[4].InnerText;
            objTmpElement.AppendChild(objTmp);
            objTmp = xmlDocument.CreateElement("RecordId");
            objTmp.InnerText = tempXmlDoc.SelectNodes("//arg")[5].InnerText;
            objTmpElement.AppendChild(objTmp);
            return objTmp;
        }
    }
}