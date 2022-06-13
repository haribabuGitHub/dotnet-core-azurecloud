// <copyright file="SupplementalGridParameterHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models.SupplementalGridParameterSetup;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// SupplementalGridParameterHelper.
    /// </summary>
    public static class SupplementalGridParameterHelper
    {
        /// <summary>InputTemplate For Get .</summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocSupplementalGridSetup()
        {
            XmlDocument xmlDocument = new XmlDocument();
            string xml = "<GridParameters><MinRows></MinRows><MaxRows></MaxRows><MinCols></MinCols><MaxCols></MaxCols></GridParameters>";
            xmlDocument.LoadXml(xml);
            return xmlDocument;
        }

        /// <summary>
        /// Get message template for save.
        /// </summary>
        /// <param name="supplementalGridParameter">The SupplementalGridParameters.</param>
        /// <returns>Message Template for Save.</returns>
        internal static XmlDocument SaveTemplate(SupplementalGridParameter supplementalGridParameter)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<GridParameters> ");
            sXml.Append("<MinRows>" + supplementalGridParameter.MinRows + "</MinRows>");
            sXml.Append("<MaxRows>" + supplementalGridParameter.MaxRows + "</MaxRows>");
            sXml.Append("<MinCols>" + supplementalGridParameter.MinCols + "</MinCols>");
            sXml.Append("<MaxCols>" + supplementalGridParameter.MaxCols + "</MaxCols>");
            sXml.Append("</GridParameters> ");
            xmlNodeDoc.LoadXml(sXml.ToString());
            return xmlNodeDoc;
        }

        /// <summary>GetSupplementalGridSetup list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="supplementalgridAdaptor">The supplementalgridAdaptor.</param>
        /// <returns>GetSupplementalGridSetup list.</returns>
        internal static SupplementalGridParameterMapping GetSupplementalGridSetup(UserLogin objUserLogin, ISupplementalGridParameterAdaptor supplementalgridAdaptor)
        {
            SupplementalGridParameterMapping objSupplementalMapping = new SupplementalGridParameterMapping();

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = InputDocSupplementalGridSetup();
            supplementalgridAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlDocument xmlServiceDoc = new XmlDocument();
                xmlServiceDoc.LoadXml(xmlDocumentOut.OuterXml);
                List<SupplementalGridParameter> supplementallist = new List<SupplementalGridParameter>();
                XmlNode minrows = xmlServiceDoc.SelectSingleNode("//MinRows");
                XmlNode maxrows = xmlServiceDoc.SelectSingleNode("//MaxRows");
                XmlNode mincols = xmlServiceDoc.SelectSingleNode("//MinCols");
                XmlNode maxcols = xmlServiceDoc.SelectSingleNode("//MaxCols");
                SupplementalGridParameter listItem = new SupplementalGridParameter()
                {
                    MinRows = Conversion.ConvertStrToInteger(minrows.InnerText),
                    MaxRows = Conversion.ConvertStrToInteger(maxrows.InnerText),
                    MinCols = Conversion.ConvertStrToInteger(mincols.InnerText),
                    MaxCols = Conversion.ConvertStrToInteger(maxcols.InnerText),
                };
                supplementallist.Add(listItem);
                objSupplementalMapping.Embedded = new SupplementalGridParameterMappingList() { SupplementalGridParameters = supplementallist };
            }

            return objSupplementalMapping;
        }

        /// <summary>SaveSupplementalGridSetup.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="supplementalgridAdaptor">The supplementalgridAdaptor.</param>
        /// <param name="inputsupplements">The inputsupplements.</param>
        /// <returns>Save Supplementalgridsetup. </returns>
        internal static SupplementalGridParameter SaveSupplementalGridSetup(UserLogin objUserLogin, ISupplementalGridParameterAdaptor supplementalgridAdaptor, SupplementalGridParameter inputsupplements)
        {
            SupplementalGridParameter supplementalgridresponse = new SupplementalGridParameter();
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlTemplate = SaveTemplate(inputsupplements);
            supplementalgridAdaptor.Save(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return supplementalgridresponse;
        }
    }
}