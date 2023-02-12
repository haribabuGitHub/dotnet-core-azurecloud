namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System.Xml;
    using Claims.Security.Encryption;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Edits the bes.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDocument">The object temporary XML document.</param>
        /// <returns></returns>
        private void EditBES(XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objXmlElement, XmlDocument tempXmlDocument)
        {
            XmlElement objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='user' and @role='admin']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminLogin");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                if (objXmlElement.InnerText.Contains("-au"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='password' and @role='admin']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminPassword");
                objXmlElement.InnerText = RMCryptography.DecryptString(objTmpArgElement.InnerText);
                if (objXmlElement.InnerText.Contains("-ap"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='AfterUpgrade']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("chkFirstTimeExecuteAfterUpgrade");
                objXmlElement.InnerText = objTmpArgElement.InnerText.Contains("-FU") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
        }

        /// <summary>
        /// Edits the bes.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDocument">The object temporary XML document.</param>
        /// <returns></returns>
        private void EditHistTrack(XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objXmlElement, XmlDocument tempXmlDocument)
        {
            XmlElement objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='user' and @role='admin']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminLogin");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                if (objXmlElement.InnerText.Contains("-au"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='password' and @role='admin']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminPassword");
                objXmlElement.InnerText = RMCryptography.DecryptString(objTmpArgElement.InnerText);
                if (objXmlElement.InnerText.Contains("-ap"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='subtasktype']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = (XmlElement)objTmpElement.SelectSingleNode("//SubTaskValue") ?? xmlDoc.CreateElement("SubTaskValue");

                objXmlElement.InnerText = objTmpArgElement.InnerText;
                if (objXmlElement.InnerText.Contains("-st"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }
        }

        /// <summary>
        /// Updates the financial history.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="objTmpArgElement">The object temporary argument element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        /// <param name="CLAIM_BASED_FIN_HIST">The claim based fin hist.</param>
        private void UpdateFinancialHistory(XmlDocument objXmlDocument, XmlElement objTmpElement, out XmlElement objTmp, out XmlElement objTmpArgElement, XmlDocument objTmpXmlDoc, string CLAIM_BASED_FIN_HIST)
        {
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='userparameter']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("zerobasedfinhist"))
            {
                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHist");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);

                this.SetClaimBasedFinHist(objXmlDocument, objTmpArgElement, objTmpElement, CLAIM_BASED_FIN_HIST);
                
                objTmp = objXmlDocument.CreateElement("RecreateFinHist");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-full") ? "True" : "False";
                objTmpElement.AppendChild(objTmp);

                if (objTmpArgElement.InnerText.Contains("-log"))
                {
                    objTmp = objXmlDocument.CreateElement("CreateLog");
                    objTmp.InnerText = "True";
                    objTmpElement.AppendChild(objTmp);
                }
            }
            else if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("-full"))
            {
                objTmp = objXmlDocument.CreateElement("RecreateFinHist");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHist");
                objTmp.InnerText = "False";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHistOptionValue");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);

                if (objTmpArgElement.InnerText.Contains("-log"))
                {
                    objTmp = objXmlDocument.CreateElement("CreateLog");
                    objTmp.InnerText = "True";
                    objTmpElement.AppendChild(objTmp);
                }
            }
            else if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("-log"))
            {
                objTmp = objXmlDocument.CreateElement("CreateLog");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);
            }
            else
            {
                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHistOptionValue");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHist");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDocument.CreateElement("RecreateFinHist");
                objTmp.InnerText = string.Empty;
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetClaimBasedFinHist(XmlDocument objXmlDocument, XmlElement objTmpArgElement, XmlElement objTmpElement, string CLAIM_BASED_FIN_HIST)
        {
            XmlElement objTmp;
            if (objTmpArgElement.InnerText.ToLower().Contains(CLAIM_BASED_FIN_HIST))
            {
                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHistOptionValue");
                objTmp.InnerText = "1";
                objTmpElement.AppendChild(objTmp);
            }
            else
            {
                objTmp = objXmlDocument.CreateElement("ZeroBasedFinHistOptionValue");
                objTmp.InnerText = "2";
                objTmpElement.AppendChild(objTmp);
            }
        }
        /// <summary>
        /// Edits the EditClaimBalancing.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmp">The object temporary.</param>
        /// <param name="tempXmlDocument">The object temporary XML document.</param>
        /// <returns></returns>
        private void BindClaimBalDataForAdminDetails(XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objXmlElement, XmlDocument tempXmlDocument)
        {
            XmlElement objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='user' and @role='admin']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminLogin");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                if (objXmlElement.InnerText.Contains("-au"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }

            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='password' and @role='admin']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdminPassword");
                objXmlElement.InnerText = RMCryptography.DecryptString(objTmpArgElement.InnerText);
                if (objXmlElement.InnerText.Contains("-ap"))
                {
                    objXmlElement.InnerText = objXmlElement.InnerText.Remove(0, 3);
                }

                objTmpElement.AppendChild(objXmlElement);
            }
        }
        private void BindClaimBalDataForAdditionalParameter(XmlDocument xmlDoc, XmlElement objTmpElement, ref XmlElement objXmlElement, XmlDocument tempXmlDocument)
        {
            XmlElement objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='additionalEmailId']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("AdditionalEmailId");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='rowsPerSheet']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("RowsPerSheet");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='showClosedClaimsInGrey']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("ShowClosedClaimsInGrey");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='onlyOOBSheetNoPull']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("OnlyOOBSheetNoPull");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='excludeMasterCo']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("ExcludeMasterCo");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
            objTmpArgElement = (XmlElement)tempXmlDocument.SelectSingleNode("//arg[@type='batchSize']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objXmlElement = xmlDoc.CreateElement("BatchSize");
                objXmlElement.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objXmlElement);
            }
        }
        }
    }