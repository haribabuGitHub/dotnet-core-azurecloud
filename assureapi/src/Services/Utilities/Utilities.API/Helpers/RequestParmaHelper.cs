// <copyright file="RequestParmaHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Supplements;
    using Ganss.XSS;
    using Microsoft.AspNetCore.Http;


    /// <summary>
    /// RequestParmaHelper.
    /// </summary>
    public static class RequestParmaHelper
    {
        /// <summary>
        /// GetQueryStrings.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="includeHtmlFragment">includeHtmlFragment.</param>
        /// <returns>Dictionary.</returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.Cast<string>().ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() : objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// InputDocForSupplementalField.
        /// </summary>
        /// <returns></returns>
        internal static XmlDocument InputDocForSupplementalField()
        {
            XElement oTemplate = XElement.Parse(@"
      <SupplementalList>
         <listhead>
            <UserTableName>Table Name</UserTableName>
            <SysTableName>System Table Name</SysTableName>
            <RowId>RowId</RowId>
         </listhead>
      </SupplementalList>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputAdminTraking.
        /// </summary>
        /// <param name="isSystemTable">isSystemTable.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputAdminTraking(string isSystemTable)
        {
            XElement oTemplate = XElement.Parse(string.Format(
                @"
                   <AdminTrackingList>
                   <listhead>
                   <UserTableName>Table Name</UserTableName> 
                   <SysTableName>System Table Name</SysTableName>
                   <RowId>RowId</RowId>  
                   </listhead>
                    <IsSystemTable>{0}</IsSystemTable>
                   </AdminTrackingList> 
            ", isSystemTable));
            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputForJurisdictional.
        /// </summary>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForJurisdictional()
        {
            XElement oTemplate = XElement.Parse(@"
                   <JurisdictionalList>
                   <listhead>
                   <UserTableName>Table Name</UserTableName> 
                   <SysTableName>System Table Name</SysTableName>
                   <RowId>RowId</RowId> 
                   </listhead>
                   </JurisdictionalList> 
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForAccommodationSupplemental.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="tableType">tableType.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocForAccommodationSupplemental(SuppDataFieldsParams requestParams, string tableType)
        {
            string sysTableName = string.Empty;
            string userTableName = string.Empty;
            if (!string.IsNullOrEmpty(requestParams.QueryString))
            {
                string[] strSplit = requestParams.QueryString.Split(new char[] { '|' });
                if (strSplit.Length > 1)
                {
                    userTableName = strSplit[0];
                    sysTableName = strSplit[1];
                }
            }

            if (!string.IsNullOrEmpty(tableType))
            {
                if (tableType == "9")
                {
                }
            }

            XElement oTemplate = XElement.Parse(@"
              <PassToWebService>
                  <SysTableName>" + sysTableName + @"</SysTableName> 
                  <UserTableName>" + userTableName + @"</UserTableName> 
                  <TableType>" + tableType + @"</TableType> 
                  <FieldList>
                   <listhead>
                      <DisplaySeq>#</DisplaySeq> 
                      <SysFieldName>System Field Name</SysFieldName> 
                      <UserPrompt>User Prompt</UserPrompt> 
                      <FieldType>Field Type</FieldType> 
                      <CodeFileId /> 
                      <Size>Size</Size> 
                      <Required type='bool'>Req.?</Required> 
                      <LookUp type='bool'>Lookup.?</LookUp> 
                      <Delete type='bool'>Del.?</Delete> 
                      <FASReportable type='bool'>FAS rep.?</FASReportable> 
                      <Pattern>Pattern</Pattern> 
                      <GrpAssoFlag /> 
                      <AssoField /> 
                      <GroupAssocs>Group Association</GroupAssocs> 
                      <IsPattern /> 
                      <SeqNo />
                      <RowId>Row Id</RowId> 
                   </listhead>
                   </FieldList>
                  <IndexList>
                   <listhead>
                      <IndexName>Index Names</IndexName> 
                      <IndexField>Index Fields</IndexField> 
                      <Unique>Unique?</Unique> 
                      <RowId>Row Id</RowId> 
                   </listhead>
                  </IndexList>
              </PassToWebService>

            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputForAddEditSupplemental.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="tablename">tablename.</param>
        /// <param name="tableId">tableId.</param>
        /// <param name="suppmentalsFieldsInput">suppmentalsFieldsInput.</param>
        /// <param name="filePath">filePath.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForAddEditSupplemental(SuppDataFieldsParams requestParams, string tablename, string tableId, SuppmentalsFieldsInput suppmentalsFieldsInput, string filePath)
        {
            suppmentalsFieldsInput.TableName = tablename;
            suppmentalsFieldsInput.TableType = tablename;
            bool isEditMode = false;
            switch (tableId)
            {
                case "6":
                    XmlDocument xmlNodeDoc = new XmlDocument();
                    xmlNodeDoc.Load(filePath);
                    XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SystemTableNameMapping/SystemTable[@name ='" + tablename + "']");
                    suppmentalsFieldsInput.FormName = objXmlSourceElement.InnerXml;
                    break;
                case "8":
                    suppmentalsFieldsInput.FormName = "admintracking.xml";
                    break;
                case "9":
                    suppmentalsFieldsInput.FormName = string.Empty;
                    break;
            }

            if (!string.IsNullOrEmpty(requestParams.Selectedid))
            {
                suppmentalsFieldsInput.RowId = Conversion.ConvertStrToInteger(requestParams.Selectedid);
                isEditMode = true;
            }

            XmlDocument xmlDocument = InputDocForTableField(suppmentalsFieldsInput, isEditMode);

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForTableField.
        /// </summary>
        /// <param name="suppmentalsFieldsInput">suppmentalsFieldsInput.</param>
        /// <param name="isEditMode">isEditMode.</param>
        /// <returns>XmlDocument.</returns>
        private static XmlDocument InputDocForTableField(SuppmentalsFieldsInput suppmentalsFieldsInput, bool isEditMode)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XmlElement objNewElm = null;
            XmlNode objectXmlNode = null;
            string strAssocField = string.Empty;
            XElement oTemplate = XElement.Parse(@"             
                <form name='TableField' supp='' title=''>
                <group name='TableField' selected='1' title='Add Field'>
                <displaycolumn>
                 <control name='RowId' type='id' /> 
                 <control name='FieldType' required='yes' value='' type='combobox'></control>
                 <control name='DeleteFlag' title='Deleted' >" + suppmentalsFieldsInput.DeleteFlag.ToString() + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='UserPrompt' required='yes' title='User Prompt' type='text' >" + HttpUtility.HtmlEncode(suppmentalsFieldsInput.UserPrompt) + @"</control> 
                 <control name='SysFieldName' required='yes' title='System Field Name' type='text' >" + suppmentalsFieldsInput.SysFieldName + @"</control> 
                 </displaycolumn>
                 <displaycolumn>
                 <control name='LineOfBusinessSuppGrid' value='' type='combobox'></control>
                 <control name='DisplayLOB' value=''></control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='CodeFileId' type='combobox' title='Code File' value='' ></control> 
                 <control name='chkBoxSearchable' type='checkbox' title='Is Searchable' >" + suppmentalsFieldsInput.Searchable.ToString() + @"</control> 
                 <control name='MultiSelect' type='checkbox' title='MultiSelect' >" + suppmentalsFieldsInput.MultiSelect.ToString() + @"</control> 
                  <control name='ddUsersGroups' type='combobox' title='' value='" + suppmentalsFieldsInput.UsersGroups + @"'>
                 <option value='Users'>Users</option> 
                 <option value='Groups'>Groups</option>
                 </control>
                <control name='chkhtmltextconfig' type='checkbox' title='chkhtmltextconfig' >" + suppmentalsFieldsInput.HtmlTextConfig.ToString() + @"</control> 
                 <control name='ModifyGrid' type='button'  title='Modify Grid' /> 
                 //psetia2 JIRA-19729 for admin tracking start
				 <control name='AdminTrackTableName' type='combobox' title='Admin Table' value='' ></control> 
                 <control name='AdminTrackDisplayFld' type='combobox' title='Display Field' value='' ></control> 
				 ////psetia2 JIRA-19729 for admin tracking end
                 </displaycolumn>
                 <displaycolumn>
                 <control name='RequiredFlag' type='checkbox' title='Required Field' >" + suppmentalsFieldsInput.Required.ToString() + @"</control> 
                 <control name='FASReportableflag' type='checkbox' title='FAS Reportable Field' >" + suppmentalsFieldsInput.FASReporTable.ToString() + @"</control> 
                 <control name='LookupFlag' type='checkbox' title='Lookup Field' >" + suppmentalsFieldsInput.LookupFlag.ToString() + @"</control>  
                 </displaycolumn>
                 <displaycolumn>
                 <control name='lblInput' title='Input Format'  /> 
                 <control id='free-form' type='radio' label='Free-Form' name='IsPatternRad' value='" + suppmentalsFieldsInput.FreeForm + @"' /> 
                 <control name='IsPattern' >0</control> 
                 <control type='controlgroup'>
                 <control id='patterned' type='radio' label=' Patterned' name='IsPatternRad'  value='" + suppmentalsFieldsInput.Patterned + @"' /> 
                 <control name='Pattern' type='combobox' title='' value='" + suppmentalsFieldsInput.Pattern + @"'>
                 <option value='' /> 
                 <option value='(###) ###-#### Ext. #####'>(###) ###-#### Ext. #####</option> 
                 <option value='(###) ###-####'>(###) ###-####</option> 
                 <option value='###-##-####'>###-##-####</option> 
                 <option value='#####-####'>#####-####</option>
                 </control>
                 </control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='FieldSize' type='numeric' title='Field Size'>" + suppmentalsFieldsInput.FieldSize + @"</control> 
                 </displaycolumn>
                 <displaycolumn>
                 <control id='GrpAssocia' name='lblGroup' sectiontitle='Group Association' /> 
                 <control name='SourceField' type='combobox' title='Source Field' value=''>
                 <option value=''>None</option> 
                 </control>
                 <control codeid='' type='codelist' codetable='' name='GAList' title='Codes/Entities' value='' /> 
                 <control name='GAListHidden' title='' value='" + suppmentalsFieldsInput.GAListHidden + "'>" + suppmentalsFieldsInput.GAListHidden + @"</control> 
                 <control name='ListType' title=''  /> 
                 <control name='JuridictionHidden' title='' value='' /> 
                 <control name='bPatterned' title='' value='' >" + suppmentalsFieldsInput.Patterned + @"</control> 
                 </displaycolumn>
                 <displaycolumn>
                 <control name='AssoField' title='' /> 
                 <control name='GrpAssoFlag' title='' value='" + suppmentalsFieldsInput.GrpAssoFlag + @"'>" + suppmentalsFieldsInput.GrpAssoFlag + @"</control> 
                 <control name='SeqNo' title=''/> 
                 <control name='SuppTblName' title='' /> 
                 <control name='HelpContext' title='' >" + suppmentalsFieldsInput.HelpContext + @"</control> 
                 <control name='hdnCodeFile' title='' >" + suppmentalsFieldsInput.CodeFile + @"</control> 
                 <control name='GroupAssoList' title=''/> 
                 <control name='ControlChanged' title='' >" + suppmentalsFieldsInput.ControlChanged + @"</control> 
                 <control name='Columns' title='' >" + suppmentalsFieldsInput.Columns + @"</control> 
                 <control name='ColCount' title='' >" + suppmentalsFieldsInput.ColCount + @"</control> 
                 <control name='GridXML' title='' >" + suppmentalsFieldsInput.GridXml + @"</control> 
                 <control name='GridProperty' title='' /> 
                 </displaycolumn>
                 <displaycolumn>
                 <control name='FormMode' title=''  /> 
                 <control name='hdnFieldType' title=''>" + suppmentalsFieldsInput.FieldTypeValue + @"</control>
                 </displaycolumn>
                 </group>
                 <control name='TableType' >" + suppmentalsFieldsInput.TableType + @"</control> 
                 <control name='SysTableName' >" + suppmentalsFieldsInput.TableName + @"</control> 
                 <control name='XmlFormToUpgrade' >" + suppmentalsFieldsInput.FormName + @"</control>
                 <control name='hdnHistoryTracking' >" + suppmentalsFieldsInput.HistTrack + @"</control>
                 <internal name='sys_formidname' value='RowId' /> 
                 <internal name='sys_formpidname' value='RowId' /> 
                 <internal name='sys_formpform' value='TableField' /> 
                 <internal name='hdnAction' title='' /> 
                 <internal name='EnhPolFlag'>" + 0 + @"</internal> 
                     <internal name='UseMultiCurrency'>" + false + @"</internal> 
                 <internal name='UseIncidentCollection'>" + 0 + @"</internal> 
                 <internal name='TrackPolFlag'>" + 0 + @"</internal> 
                 <internal name='Duplicate_Flag'>No</internal>
                 <internal name='DttmLastUpdtd'>" + suppmentalsFieldsInput.DttmLastUpdtd + @"</internal>     
               </form>
            ");

            try
            {
                using (XmlReader reader = oTemplate.CreateReader())
                {
                    xmlNodeDoc.Load(reader);
                }

                string strListType = "";
                for (int count = 0; count < suppmentalsFieldsInput.SourceField.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']");

                    objNewElm = xmlNodeDoc.CreateElement("option");
                    string[] strSplit = suppmentalsFieldsInput.SourceField[count].Value.Split(new char[] { ',' });
                    objNewElm.SetAttribute("value", strSplit[0].Trim());
                    objNewElm.SetAttribute("fieldname", strSplit[1].Trim());
                    objNewElm.InnerText = suppmentalsFieldsInput.SourceField[count].Text;
                    objXmlNode.AppendChild(objNewElm);
                }

                XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']");
                if (!string.IsNullOrEmpty(suppmentalsFieldsInput.SourceFieldValue) && suppmentalsFieldsInput.SourceFieldValue.Length > 1)
                {
                    string[] strSplit = suppmentalsFieldsInput.SourceFieldValue.Split(new char[] { ',' });
                    objXmlSourceElement.SetAttribute("value", strSplit[0].Trim());
                    if (strSplit[0].Trim() != "0")
                    {
                        strListType = strSplit[0].Trim();
                    }
                    else
                    {
                        strListType = "";
                    }

                    strAssocField = strSplit[1].Trim();
                }
                else
                {
                    objXmlSourceElement.SetAttribute("value", "");
                    strAssocField = "";
                }

                objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ListType']");
                objectXmlNode.InnerXml = strListType;

                if (string.Equals(suppmentalsFieldsInput.TableName, "EVENT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "CLAIM_SUPP")
                    || string.Equals(suppmentalsFieldsInput.TableName, "PROPERTY_UNIT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "VEHICLE_SUPP") || string.Equals(suppmentalsFieldsInput.TableType, "8"))
                {
                    ListItem item = new ListItem();
                    item.Text = "Attachment (for Data Collection)";
                    item.Value = "35";
                    if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "35"))
                    {
                        suppmentalsFieldsInput.FieldType.Add(item);
                    }

                    if (string.Equals(suppmentalsFieldsInput.TableName, "EVENT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "CLAIM_SUPP"))
                    {
                        item = new ListItem();
                        item.Text = "Mulit-Entity (for Data Collection)";
                        item.Value = "36";
                        if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "36"))
                        {
                            suppmentalsFieldsInput.FieldType.Add(item);
                        }

                        item = new ListItem();
                        item.Text = "Enhance Note (for Data Collection)";
                        item.Value = "40";
                        if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "40"))
                        {
                            suppmentalsFieldsInput.FieldType.Add(item);
                        }
                    }
                }

                for (int count = 0; count < suppmentalsFieldsInput.FieldType.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");

                    objNewElm = xmlNodeDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", suppmentalsFieldsInput.FieldType[count].Value);
                    objNewElm.InnerText = suppmentalsFieldsInput.FieldType[count].Text;
                    objXmlNode.AppendChild(objNewElm);
                }

                objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");
                if (suppmentalsFieldsInput.FieldTypeValue != "")
                {
                    objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.FieldTypeValue);
                }
                else
                {
                    objXmlSourceElement.SetAttribute("value", "");
                }

                for (int count = 0; count < suppmentalsFieldsInput.CodeFileId.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");

                    objNewElm = xmlNodeDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", suppmentalsFieldsInput.CodeFileId[count].Value);
                    objNewElm.InnerText = suppmentalsFieldsInput.CodeFileId[count].Text;
                    objXmlNode.AppendChild(objNewElm);
                }

                objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");
                if (suppmentalsFieldsInput.CodeFileId.Count != 0 && suppmentalsFieldsInput.CodeFileId[suppmentalsFieldsInput.CodeFileIdValue].Value.Length >= 1)
                {
                    objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.CodeFileId[suppmentalsFieldsInput.CodeFileIdValue].Value);
                }
                else
                {
                    objXmlSourceElement.SetAttribute("value", "");
                }

                if (suppmentalsFieldsInput.RowId > 0)
                {
                    objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='RowId']");
                    objXmlSourceElement.InnerXml = suppmentalsFieldsInput.RowId.ToString();
                }

                for (int count = 0; count < suppmentalsFieldsInput.LineOfBusinessSuppGrid.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");

                    objNewElm = xmlNodeDoc.CreateElement("option");
                    objNewElm.SetAttribute("value", suppmentalsFieldsInput.LineOfBusinessSuppGrid[count].Value);
                    objNewElm.InnerText = suppmentalsFieldsInput.LineOfBusinessSuppGrid[count].Text;
                    objXmlNode.AppendChild(objNewElm);
                }

                objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");
                if (suppmentalsFieldsInput.LineOfBusinessSuppGridValue != "")
                {
                    objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.LineOfBusinessSuppGridValue);
                }
                else
                {
                    objXmlSourceElement.SetAttribute("value", "");
                }

                objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='IsPattern']");
                if (suppmentalsFieldsInput.FreeForm)
                {
                    objXmlSourceElement.InnerXml = "0";
                }
                else
                {
                    if (suppmentalsFieldsInput.Patterned)
                    {
                        objXmlSourceElement.InnerXml = "-1";
                    }
                    else
                    {
                        objXmlSourceElement.InnerXml = "";
                    }
                }

                objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='AssoField']");
                objectXmlNode.InnerXml = strAssocField;
                objectXmlNode = xmlNodeDoc.SelectSingleNode("//control[@name='AdminTrackTableName']");
                if (objectXmlNode != null)
                {
                    objectXmlNode.InnerText = suppmentalsFieldsInput.AdminTablesValue.Split('~')[0];
                }
                objectXmlNode = xmlNodeDoc.SelectSingleNode("//control[@name='AdminTrackDisplayFld']");
                if (objectXmlNode != null)
                {
                    objectXmlNode.InnerText = suppmentalsFieldsInput.AdminTablesValue;
                }

                if (isEditMode)
                {
                    objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RowId']");
                    objectXmlNode.InnerXml = suppmentalsFieldsInput.RowId.ToString();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// InputForSupplementalIndex.
        /// </summary>
        /// <param name="supplementalsIndexParams">supplementalsIndexParams.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForSupplementalIndex(SupplementalsIndexParams supplementalsIndexParams)
        {
            XElement oTemplate = XElement.Parse(@"<form>
      <group>
        <displaycolumn>
          <control name='IndexName' type='text'>" + supplementalsIndexParams.IndexName + @"</control>
          <control name='FormMode' type='hidden'>" + supplementalsIndexParams.Mode + @"</control>
          <control name='AvlFieldsList' type='listbox'></control>
          <control name='SelFieldsList' type='listbox'></control>
          <control name='SelectedFieldList' type='hidden'>" + supplementalsIndexParams.SelectedFieldList + @"</control>
          <control name='SysTableName' type='hidden'>" + supplementalsIndexParams.SysTableName + @"</control>
        </displaycolumn>
      </group>
    </form>");

            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }
            return xmlDocument;
        }

        /// <summary>
        /// InputForSwapSupplementalIndex.
        /// </summary>
        /// <param name="supplementalsSwap">supplementalsSwap.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForSwapSupplementalIndex(SupplementalsSwap supplementalsSwap)
        {
            string strForm = "<form name='FieldList'><group name='FieldList'>";
            string field1 = "<control name='Field1'>" + supplementalsSwap.Field1.ToString() + "</control>";
            string field2 = "<control name='Field2'>" + supplementalsSwap.Field2.ToString() + "</control>";
            string seqNo1 = "<control name='SeqNo1'>" + supplementalsSwap.SeqNo1.ToString() + "</control>";
            string seqNo2 = "<control name='SeqNo2'>" + supplementalsSwap.SeqNo1.ToString() + "</control>";
            strForm = strForm + field1 + field2 + seqNo1 + seqNo2 + "</group></form>";
            XElement oTemplate = XElement.Parse(strForm);

            var xmlDocument = new XmlDocument();
            using (var xmlReader = oTemplate.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputForPVUpgradeSupplementals.
        /// </summary>
        /// <param name="sysTableName">sysTableName.</param>
        /// <param name="tableType">tableType.</param>
        /// <param name="filePath">filePath.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForPVUpgradeSupplementals(string sysTableName, string tableType, string filePath)
        {
            string sXmlFormName = string.Empty;
            bool isPowerviewable = true;
            bool isSuccess = false;
            try
            {
                switch (tableType)
                {
                    case "6":
                        XmlDocument xmlNodeDoc = new XmlDocument();
                        xmlNodeDoc.Load(filePath);
                        XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SystemTableNameMapping/SystemTable[@name ='" + sysTableName + "']");
                        sXmlFormName = objXmlSourceElement.InnerXml;
                        if (objXmlSourceElement.Attributes["NonPowerviewable"] != null && Conversion.CastToType<bool>(objXmlSourceElement.Attributes["NonPowerviewable"].Value, out isSuccess) == true)
                        {
                            isPowerviewable = false;
                        }

                        break;
                    case "8":
                        sXmlFormName = "admintracking.xml";
                        break;
                    case "9":
                        sXmlFormName = string.Empty;
                        break;
                }

                XElement oTemplate = XElement.Parse(@"
                            <PassToWebService>
                                  <control name='XmlFormToUpgrade' >" + sXmlFormName + @"</control>
                                  <control name='TableType' >" + tableType + @"</control>
                                  <control name='SysTableName' >" + sysTableName + @"</control>
                                  <control name='Powerviewable' >" + isPowerviewable + @"</control>
                            </PassToWebService>
                    ");
                XmlDocument xmlInputDoc = new XmlDocument();
                using (XmlReader reader = oTemplate.CreateReader())
                {
                    xmlInputDoc.Load(reader);
                }

                return xmlInputDoc;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// InputForNewTable.
        /// </summary>
        /// <param name="tableParams">tableParams.</param>
        /// <param name="tableId">tableId.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForNewTable(AdminTrackingParams tableParams, string tableId)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement oTemplate = XElement.Parse(@"
                 <form>
                   <group name='NewTable' selected='1' title='New Table'>
                        <displaycolumn>
                          <control name='RowId' type='id' /> 
                          <control name='UserTableName' required='yes' title='User Table Name' type='text'>" + tableParams.UserTableName + @"</control> 
                          </displaycolumn>
                        <displaycolumn>
                          <control name='SysTableName' required='yes' title='System Table Name' type='text'>" + tableParams.SysTableName + @"</control> 
                          </displaycolumn>
                           <displaycolumn>
                          <control name='AllowSoftDelete' required='' title='Allow Soft Delete' type='checkbox'>" + tableParams.AllowSoftDelete + @"</control> 
                          </displaycolumn>
                        <displaycolumn>
                          <control name='TableType' title='' type='hidden'>" + tableId + @"</control> 
                          <control name='Org_orglist' type='hidden' /> 
                          </displaycolumn>
                  </group>
                </form> 
            ");

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// InputForRemoveTable.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="systableName">systableName.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForRemoveTable(string tableName, string systableName)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement oTemplate = XElement.Parse(@"<form name='NewTable'>
                                    <group name='NewTable' selected='1' title='New Table'>
                                    <displaycolumn>
                                    <control name='UserTableName' title='User Table Name:' type='text'>" + tableName + @"</control> 
                                    </displaycolumn>
                                    <displaycolumn>
                                    <control name='SysTableName' title='System Table Name:' type='text'>" + systableName + @"</control> 
                                    <control name='TableType' title='Table type 8 for AdminTracking tables' >8</control> 
                                    </displaycolumn>
                                    </group>
                                    </form> 
            ");

            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}