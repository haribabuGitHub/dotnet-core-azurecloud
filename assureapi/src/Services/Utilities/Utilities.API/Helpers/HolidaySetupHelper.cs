// <copyright file="HolidaySetupHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models.HolidaySetup;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// HolidaySetupHelper.
    /// </summary>
    public static class HolidaySetupHelper
    {
        /// <summary>SaveTemplate .</summary>
        /// <param name="inputHolidaySetup">The inputHolidaySetup object.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument SaveTemplate(HolidaySetup inputHolidaySetup)
        {
            string hierarchycodes = string.Join('|', inputHolidaySetup.OrgHierarchyList.Select(c => c.Id));
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Holidays>");
            sXml.Append("<control type='date' name='Date'>");
            sXml.Append(inputHolidaySetup.Date);
            sXml.Append("</control>");
            sXml.Append("<control type='text' name='Desc'>");
            sXml.Append(inputHolidaySetup.Description);
            sXml.Append("</control>");
            sXml.Append("<control type='hidden' name='Org_orglist'>");
            sXml.Append(hierarchycodes);
            sXml.Append("</control>");
            sXml.Append("</Holidays>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>UpdateTemplate .</summary>
        /// <param name="inputHolidaySetup">The inputHolidaySetup object.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument UpdateTemplate(HolidaySetup inputHolidaySetup)
        {
            string hierarchycodes = string.Join('|', inputHolidaySetup.OrgHierarchyList.Select(c => c.Id));
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder("<Holidays>");
            sXml.Append("<control type='id' name='RowId'>");
            sXml.Append(inputHolidaySetup.InitialDate);
            sXml.Append("</control>");
            sXml.Append("<control type='date' name='Date'>");
            sXml.Append(inputHolidaySetup.Date);
            sXml.Append("</control>");
            sXml.Append("<control type='text' name='Desc'>");
            sXml.Append(inputHolidaySetup.Description);
            sXml.Append("</control>");
            sXml.Append("<control type='orglist' name = 'Org' orgid ='" + hierarchycodes + @"' currentid ='" + inputHolidaySetup.InitialOrgId + @"'></control>");
            sXml.Append("<control type='hidden' name='Org_orglist'>");
            sXml.Append(hierarchycodes);
            sXml.Append("</control>");
            sXml.Append("<control name='Initialorgid'>");
            sXml.Append(inputHolidaySetup.InitialOrgId);
            sXml.Append("</control>");
            sXml.Append("</Holidays>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>InputTemplate For Get .</summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocHolidaySetup()
        {
            XElement templateObject = XElement.Parse(@"
               <HolidaysList>
                  <listhead>
                    <Date type='date'>Date</Date>
                    <Desc>Description</Desc>
                    <OrgId>Org. Hierarchy</OrgId>
                    <RowId>RowId</RowId>
                   </listhead>
               </HolidaysList> 
                ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// Get message template for delete.
        /// </summary>
        /// <param name="date">The unique identifier date.</param>
        /// <param name="orgId">The unique identifier orgId.</param>
        /// <returns>Message Template.</returns>
        internal static XmlDocument GetMessageTemplateforDelete(string date, string orgId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append("<Holidays>");
            sXml.Append("<control name = 'Date' codeid ='" + date + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'Org'>" + orgId + "</control>");
            sXml.Append("</Holidays>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>GetHolidaySetup list .</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="holidaysSetupAdaptor">The holidaysSetupAdaptor.</param>
        /// <returns>objholidayMapping.</returns>
        internal static HolidaySetupMapping GetHolidaySetup(UserLogin objUserLogin, IHolidaysSetupAdaptor holidaysSetupAdaptor)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            HolidaySetupMapping objholidayMapping = new HolidaySetupMapping();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            holidaysSetupAdaptor.Get(InputDocHolidaySetup(), ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId);

            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                HolidaysList holidaysList = xmlDocumentOut.OuterXml.DeserializeXML<HolidaysList>();
                List<HolidaySetup> holidaylist = new List<HolidaySetup>();
                int count = 0;
                foreach (Listrow item in holidaysList.Listrow)
                {
                    HolidaySetup holidaySetup = new HolidaySetup();
                    HolidaySetup holiday = holidaySetup;
                    holiday.RowUniqueIdentifier = ++count;
                    holiday.Date = item.RowId.Split("|")[0];
                    holiday.InitialDate = item.RowId.Split("|")[0];
                    holiday.Description = item.Desc;
                    holiday.OrgId = item.RowId.Split("|")[1];
                    holiday.InitialOrgId = item.RowId.Split("|")[1];
                    holiday.OrganisationName = item.OrgId;
                    Codes orgcodes = new Codes() { Id = Conversion.ConvertStrToInteger(holiday.OrgId), Desc = holiday.OrganisationName };
                    holiday.OrgHierarchyList.Add(orgcodes);
                    holidaylist.Add(holiday);
                }

                objholidayMapping.Embedded = new HolidaySetupList() { HolidaySetup = holidaylist };
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return objholidayMapping;
        }

        /// <summary>SaveHolidaySetup.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="holidaySetupAdaptor">The holidaySetupAdaptor.</param>
        /// <param name="holidaysetups">The holidaysetups.</param>
        /// <returns>holidaylistResponse.</returns>
        internal static HolidaySetup SaveHolidaySetup(UserLogin objUserLogin, IHolidaySetupAdaptor holidaySetupAdaptor, HolidaySetup holidaysetups)
        {
            HolidaySetup holidaylistResponse = new HolidaySetup();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();

            holidaySetupAdaptor.Save(SaveTemplate(holidaysetups), ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return holidaylistResponse;
        }

        /// <summary>
        /// Deletes HolidaySetup.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="holidaySetupAdaptor">holidaySetupAdaptor.</param>
        /// <param name="date">date.</param>
        /// <param name="orgId">The unique identifier orgId.</param>
        /// <returns>Success response.</returns>
        internal static bool DeleteHolidaySetup(UserLogin objUserLogin, IHolidaySetupAdaptor holidaySetupAdaptor, string date, string orgId)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateforDelete(date, orgId);
            success = holidaySetupAdaptor.Delete(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>EditHolidaySetup.</summary>
        /// <param name="objUserLogin">The UserLogin.</param>
        /// <param name="holidaySetupAdaptor">The holidaySetupAdaptor.</param>
        /// <param name="holidaysetups">The holidaysetups.</param>
        /// <returns>Success response.</returns>
        internal static bool EditHolidaySetup(UserLogin objUserLogin, IHolidaySetupAdaptor holidaySetupAdaptor, HolidaySetup holidaysetups)
        {
            bool success;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            success = holidaySetupAdaptor.Save(UpdateTemplate(holidaysetups), ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, objUserLogin.ClientId);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return success;
        }
    }
}