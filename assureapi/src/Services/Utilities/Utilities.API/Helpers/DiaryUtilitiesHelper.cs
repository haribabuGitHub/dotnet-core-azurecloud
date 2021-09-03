// <copyright file="DiaryUtilitiesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Application.Models;

    /// <summary>
        /// Helper class for DiaryUtilitiesHelper.
        /// </summary>
    public class DiaryUtilitiesHelper
    {
        /// <summary>
        /// Loads Message Template.
        /// </summary>
        /// <returns>Template.</returns>
        public string GetMessageTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                        <Message>
                          <Authorization></Authorization>
                          <Call>
                            <Function></Function>
                          </Call>
                          <Document>
                          </Document>
                        </Message>
                    ");

            return oTemplate.ToString();
        }

        /// <summary>
        /// Loads Document To Transfer Diary.
        /// </summary>
        /// <param name="transferDiaryUtilities">transferDiaryUtilities.</param>
        /// <returns>XmlNode.</returns>
        public XmlNode GetInputDocToTransferDiary(TransferDiaryDto transferDiaryUtilities)
        {
            XmlDocument messageDoc = null;
            string messageTemplageString = string.Empty;

            messageTemplageString = this.GetTransferDiaryTemplate();
            messageDoc = new XmlDocument();
            messageDoc.LoadXml(messageTemplageString);

            if (transferDiaryUtilities.FromUser != null)
            {
                messageDoc.SelectSingleNode("//FromUser").InnerText = transferDiaryUtilities.FromUser;
            }

            if (transferDiaryUtilities.ToUser != null)
            {
                messageDoc.SelectSingleNode("//ToUser").InnerText = transferDiaryUtilities.ToUser;
            }

            if (transferDiaryUtilities.Open)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Open").InnerText = "True";
            }

            if (transferDiaryUtilities.Close)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Close").InnerText = "True";
            }

            messageDoc.SelectSingleNode("//Dates//From").InnerText = transferDiaryUtilities.From;

            messageDoc.SelectSingleNode("//Dates//To").InnerText = transferDiaryUtilities.To;

            return messageDoc.SelectSingleNode("/");
        }

        /// <summary>
        /// Loads Document To Purge Diary.
        /// </summary>
        /// <param name="purgeDiaryUtilities">purgeDiaryUtilities.</param>
        /// <returns>XmlNode.</returns>
        public XmlNode GetInputDocToPurgeDiary(PurgeDiaryDto purgeDiaryUtilities)
        {
            XmlDocument messageDoc = null;
            string messageTemplageString = string.Empty;

            messageTemplageString = this.GetPurgeDiaryTemplate();

            messageDoc = new XmlDocument();
            messageDoc.LoadXml(messageTemplageString);

            messageDoc.SelectSingleNode("//User").InnerText = purgeDiaryUtilities.purgediary.ToString().Trim();

            if (purgeDiaryUtilities.purgeOpenDiary)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Open").InnerText = "True";
            }

            if (purgeDiaryUtilities.purgeCloseDiary)
            {
                messageDoc.SelectSingleNode("//DiaryStatus//Close").InnerText = "True";
            }

            messageDoc.SelectSingleNode("//Dates//From").InnerText = purgeDiaryUtilities.purgeFromDate;

            messageDoc.SelectSingleNode("//Dates//To").InnerText = purgeDiaryUtilities.purgeToDate;

            return messageDoc.SelectSingleNode("/");
        }

        private string GetTransferDiaryTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                   <WPAUtil>
                      <Transfer>
                        <FromUser></FromUser>
                        <ToUser></ToUser>
                        <DiaryStatus>
                          <Open></Open>
                          <Close></Close>
                        </DiaryStatus>
                         <Dates>
                          <From></From>
                          <To></To>
                        </Dates>
                      </Transfer>   
                    </WPAUtil>
                 ");
            return oTemplate.ToString();
        }

        private string GetPurgeDiaryTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
                    <WPAUtil>
                        <Purge>
                            <User />
                            <DiaryStatus>
                                <Open></Open>
                                <Close />
                            </DiaryStatus>
                            <Dates>
                                <From />
                                <To />
                            </Dates>
                        </Purge>
                    </WPAUtil>
                 ");

            return oTemplate.ToString();
        }
    }
}
