// <copyright file="RequestParmaHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Serialization;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Ganss.Xss;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Utilities.Application.Models.Supplements;

    /// <summary>
    /// RequestParmaHelper.
    /// </summary>
    public static class RequestParmaHelper
    {
        /// <summary>
        /// ChangeTypetoSuppFieldInput.
        /// </summary>
        /// <param name="supplementalsDataFieldsIn">supplementalsDataFieldsIn.</param>
        /// <param name="isEditMode">isEditMode.</param>
        /// <returns>SuppmentalsFieldsInput.</returns>
        internal static SuppmentalsFieldsInput ChangeTypetoSuppFieldInput(SupplementalsDataFieldsResponse supplementalsDataFieldsIn, bool isEditMode = false)
        {
            SuppmentalsFieldsInput suppmentalsFieldsInput = new SuppmentalsFieldsInput();
            if (supplementalsDataFieldsIn.Group == null || isEditMode)
            {
                SuppmentalsFieldsInput suppmentalsFieldsInputInitial = new SuppmentalsFieldsInput()
                {
                    FieldType = GetFieldTypes(),
                    LineOfBusinessSuppGrid = supplementalsDataFieldsIn.LineOfBusinessSuppGrid,
                    CodeFileId = supplementalsDataFieldsIn.CodeFileId,
                    FreeForm = 0,
                    PatternedValue = string.Empty,
                };

                return suppmentalsFieldsInputInitial;
            }
            else
            {
                suppmentalsFieldsInput = SupplementalsHelper.FillDataToAdaptorModel(supplementalsDataFieldsIn);
            }

            suppmentalsFieldsInput.FieldType = GetFieldTypes();
            suppmentalsFieldsInput.LineOfBusinessSuppGrid = supplementalsDataFieldsIn.LineOfBusinessSuppGrid;
            suppmentalsFieldsInput.CodeFileId = supplementalsDataFieldsIn.CodeFileId;
            return suppmentalsFieldsInput;
        }

        /// <summary>
        /// GetCodesId.
        /// </summary>
        /// <param name="multiCodeLookup">multiCodeLookup.</param>
        /// <returns>string.</returns>
        internal static string GetCodesId(List<ListItem> multiCodeLookup)
        {
            string codesId = string.Empty;
            foreach (var item in multiCodeLookup)
            {
                if (string.IsNullOrEmpty(codesId))
                {
                    codesId = item.Value;
                }
                else
                {
                    codesId = codesId + " " + item.Value;
                }
            }

            return codesId;
        }

        /// <summary>
        /// GetFieldTypes.
        /// </summary>
        /// <returns>ListItem.</returns>
        internal static List<ListItem> GetFieldTypes()
        {
            List<ListItem> listItems = new List<ListItem>()
            {
                new ListItem() { Text = "Admin Tracking Lookup", Value = "41" },
                new ListItem() { Text = "Checkbox", Value = "31" },
                new ListItem() { Text = "Claim Number Lookup", Value = "10" },
                new ListItem() { Text = "Code", Value = "6" },
                new ListItem() { Text = "Currency", Value = "2" },
                new ListItem() { Text = "Date", Value = "3" },
                new ListItem() { Text = "Email", Value = "42" },
                new ListItem() { Text = "Entity", Value = "8" },
                new ListItem() { Text = "Event Number Lookup", Value = "12" },
                new ListItem() { Text = "Free Text", Value = "11" },
                new ListItem() { Text = "Grid", Value = "17" },
                new ListItem() { Text = "Supplemental History Grid", Value = "26" },
                new ListItem() { Text = "HTML Text", Value = "25" },
                new ListItem() { Text = "Hyperlink", Value = "23" },
                new ListItem() { Text = "Multi Text/Codes", Value = "5" },
                new ListItem() { Text = "Multi-Code", Value = "14" },
                new ListItem() { Text = "Multi-Entity", Value = "16" },
                new ListItem() { Text = "Multi-State", Value = "15" },
                new ListItem() { Text = "Number", Value = "1" },
                new ListItem() { Text = "Policy Management Lookup", Value = "19" },
                new ListItem() { Text = "Policy Tracking Lookup", Value = "18" },
                new ListItem() { Text = "State", Value = "9" },
                new ListItem() { Text = "String", Value = "0" },
                new ListItem() { Text = "Time", Value = "4" },
                new ListItem() { Text = "User Lookup", Value = "22" },
                new ListItem() { Text = "Vehicle Lookup", Value = "13" },
            };
            return listItems;
        }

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
        /// InputAdminTraking.
        /// </summary>
        /// <param name="isSystemTable">isSystemTable.</param>
        /// <param name="pageSize">PageSize.</param>
        /// <param name="start">start.</param>
        /// <param name="viewType">View type.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputAdminTraking(string isSystemTable, int pageSize, int start, string viewType)
        {
            XElement templateObject = XElement.Parse($@"
                   <AdminTrackingList>
                   <listhead>
                   <UserTableName>Table Name</UserTableName>
                   <SysTableName>System Table Name</SysTableName>
                   <RowId>RowId</RowId>
                    <PageSize>{pageSize}</PageSize>
                    <PageNo>{start}</PageNo>
                    <ViewType>{viewType}</ViewType>
                   </listhead>
                    <IsSystemTable>{isSystemTable}</IsSystemTable>
                   </AdminTrackingList>");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForAccommodationSupplemental.
        /// </summary>
        /// <param name="tablename">tablename.</param>
        /// <param name="tableType">tableType.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocForAccommodationSupplemental(string tablename, string tableType)
        {
            XElement templateObject = XElement.Parse(@"
              <PassToWebService>
                  <SysTableName>" + tablename + @"</SysTableName>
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
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForAdminTrackingSupplemental.
        /// </summary>
        /// <param name="systemTableName">systemTableName.</param>
        /// <param name="userTableName">userTableName.</param>
        /// <returns>XmlNode.</returns>
        internal static XmlDocument InputDocForAdminTrackingSupplemental(string systemTableName, string userTableName)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement templateObject = XElement.Parse(@"
              <PassToWebService>
                  <SysTableName></SysTableName>
                  <UserTableName></UserTableName>
                  <TableType></TableType>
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

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            XmlNode xmlNode = xmlNodeDoc.SelectSingleNode("PassToWebService/SysTableName");
            xmlNode.InnerText = systemTableName;
            xmlNode = xmlNodeDoc.SelectSingleNode("PassToWebService/UserTableName");
            xmlNode.InnerText = userTableName;
            xmlNode = xmlNodeDoc.SelectSingleNode("PassToWebService/TableType");
            xmlNode.InnerText = "8";
            return xmlNodeDoc;
        }

        /// <summary>
        /// InputDocForSupplementalField.
        /// </summary>
        /// <param name="pageSize">PageSize.</param>
        /// <param name="start">Start No.</param>
        /// <param name="viewType">View Type</param>
        /// <returns>XML input.</returns>
        internal static XmlDocument InputDocForSupplementalField(int pageSize, int start, string viewType)
        {
            XElement templateObject = XElement.Parse($@"
          <SupplementalList>
             <listhead>
                <UserTableName>Table Name</UserTableName>
                <SysTableName>System Table Name</SysTableName>
                <RowId>RowId</RowId>
                <PageSize>{pageSize}</PageSize>
                <PageNo>{start}</PageNo>
                <ViewType>{viewType}</ViewType>
             </listhead>
          </SupplementalList>
                ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }

        /// <summary>
        /// InputDocForTableField.
        /// </summary>
        /// <param name="suppmentalsFieldsInput">suppmentalsFieldsInput.</param>
        /// <param name="isEditMode">isEditMode.</param>
        /// <param name="supplementalsDataFieldsIn">supplementalsDataFieldsIn.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputDocForTableField(SuppmentalsFieldsInput suppmentalsFieldsInput, bool isEditMode, SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XmlElement objNewElement = null;
            XmlNode objectXmlNode = null;
            string associationField = string.Empty;
            XElement templateObject = XElement.Parse(@"
                <form name='TableField' supp='' title=''>
                <group name='TableField' selected='1' title='Add Field'>
                <displaycolumn>
                 <control name='RowId' type='id' />
                 <control name='FieldType' required='yes' value='' type='combobox'>
                 <option value='' label='Please Select'>Please Select</option>    </control>
                 <control name='DeleteFlag' title='Deleted' >" + suppmentalsFieldsInput.DeleteFlag.ToString() + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='UserPrompt' required='yes' title='User Prompt' type='text' >" + HttpUtility.HtmlEncode(suppmentalsFieldsInput.UserPrompt) + @"</control>
                 <control name='SysFieldName' required='yes' title='System Field Name' type='text' >" + suppmentalsFieldsInput.SysFieldName + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='LineOfBusinessSuppGrid' value='' type='combobox'>
                 <option value='' label='Please Select'>Please Select</option>    </control>
                 <control name='DisplayLOB' value=''></control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='CodeFileId' type='combobox' title='Code File' value='' >
                  <option value='' label='Please Select'>Please Select</option>    </control>
                 <control name='chkBoxSearchable' type='checkbox' title='Is Searchable' >" + suppmentalsFieldsInput.ChkBoxSearchable.ToString() + @"</control>
                 <control name='MultiSelect' type='checkbox' title='MultiSelect' >" + supplementalsDataFieldsIn.MultiSelect.ToString() + @"</control>
                  <control name='ddUsersGroups' type='combobox' title='' value='" + suppmentalsFieldsInput.UsersGroups + @"'>
                 <option value='' label='Please Select'>Please Select</option>
                 <option value='0' label='Users'>Users</option>
                 <option value='1'  label='Groups'>Groups</option>
                 </control>

                <control name='chkhtmltextconfig' type='checkbox' title='chkhtmltextconfig' >" + suppmentalsFieldsInput.ChkHtmlTextConfig.ToString() + @"</control>
                 <control name='ModifyGrid' type='button'  title='Modify Grid' />
				 <control name='AdminTrackTableName' type='combobox' title='Admin Table' value='' >
                 <option value='' label='Please Select'>Please Select</option>    </control>
                 <control name='AdminTrackDisplayFld' type='combobox' title='Display Field' value='' >
                  <option value='' label='Please Select'>Please Select</option>    </control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='RequiredFlag' type='checkbox' title='Required Field' >" + suppmentalsFieldsInput.Required.ToString() + @"</control>
                 <control name='FASReportableflag' type='checkbox' title='FAS Reportable Field' >" + suppmentalsFieldsInput.FASReportableflag.ToString() + @"</control>
                 <control name='LookupFlag' type='checkbox' title='Lookup Field' >" + supplementalsDataFieldsIn.LookupFlag.ToString() + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='ddInputformat' type='combobox' title='Input Format' value=''>
                 <option value='' label='Please Select'>Please Select</option>
                 <option value='FreeForm'  label='Free-Form'>Free-Form</option>
                 <option  label='Patterned' value='Patterned'>Patterned</option>
                 </control>
                 <control name='lblInput' title='Input Format'  />
                 <control id='free-form' type='radio' label='Free-Form' name='IsPatternRad' value='" + suppmentalsFieldsInput.FreeForm + @"' />
                 <control name='IsPattern' >0</control>
                 <control type='controlgroup'>
                 <control id='patterned' type='radio' label=' Patterned' name='IsPatternRad'  value='" + suppmentalsFieldsInput.PatternedValue + @"' />
                 <control name='Pattern' type='combobox' title='' value='" + suppmentalsFieldsInput.PatternValue + @"'>
                 <option value='' label='Please Select'>Please Select</option>
                 <option value='(###) ###-####   Ext. #####' label='(###) ###-####   Ext. #####'>(###) ###-####   Ext. #####</option>
                 <option label='(###) ###-####' value='(###) ###-####'>(###) ###-####</option>
                 <option label='###-##-####' value='###-##-####'>###-##-####</option>
                 <option label='#####-####' value='#####-####'>#####-####</option>
                 </control>
                 </control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='FieldSize' type='numeric' title='Field Size'>" + suppmentalsFieldsInput.FieldSize.ToString() + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control id='GrpAssocia' name='lblGroup' sectiontitle='Group Association' />
                 <control name='SourceField' type='combobox' title='Source Field' value=''>
                 <option value='' label='Please Select'>Please Select</option>
                 </control>
                 <control codeid='' type='codelist' codetable='' name='GAList' title='Codes/Entities' value='' />
                 <control name='GAListHidden' title='' value='" + supplementalsDataFieldsIn.GAListHidden + "'>" + supplementalsDataFieldsIn.GAListHidden + @"</control>
                 <control name='ListType' title=''  />
                 <control name='JuridictionHidden' title='' value='' />
                 <control name='Patternedtext' title='' value='' >" + suppmentalsFieldsInput.PatternedText + @"</control>
                 </displaycolumn>
                 <displaycolumn>
                 <control name='AssoField' title='' />
                 <control name='GrpAssoFlag' title='' value='" + supplementalsDataFieldsIn.GrpAssoFlag + @"'>" + supplementalsDataFieldsIn.GrpAssoFlag + @"</control>
                 <control name='SeqNo' title=''/>
                 <control name='SuppTblName' title='' />
                 <control name='HelpContext' title='' >" + suppmentalsFieldsInput.HelpContext + @"</control>
                 <control name='hdnCodeFile' title='' >" + suppmentalsFieldsInput.CodeFile + @"</control>
                 <control name='GroupAssoList' title=''/>
                 <control name='ControlChanged' title='' >" + suppmentalsFieldsInput.ControlChanged + @"</control>
                 <control name='Columns' title='' >" + supplementalsDataFieldsIn.HdnColName + @"</control>
                 <control name='ColCount' title='' >" + supplementalsDataFieldsIn.HdnColCnt + @"</control>
                 <control name='GridXML' title='' >" + supplementalsDataFieldsIn.HdnGridXml + @"</control>
                 <control name='GridProperty' title='' />
                 </displaycolumn>
                 <displaycolumn>
                 <control name='FormMode' title=''  />
                 <control name='hdnFieldType' title=''>" + suppmentalsFieldsInput.FieldTypeValue + @"</control>
                 </displaycolumn>
                 </group>
                 <control name='TableType' >" + suppmentalsFieldsInput.TableId + @"</control>
                 <control name='SysTableName' >" + suppmentalsFieldsInput.TableName + @"</control>
                 <control name='XmlFormToUpgrade' >" + suppmentalsFieldsInput.FormName + @"</control>
                 <control name='hdnHistoryTracking' >" + supplementalsDataFieldsIn.HdnHistTrack + @"</control>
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

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            if (suppmentalsFieldsInput.SourceField != null)
            {
                for (int count = 0; count < suppmentalsFieldsInput.SourceField.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']");

                    objNewElement = xmlNodeDoc.CreateElement("option");
                    string[] splitString = suppmentalsFieldsInput.SourceField[count].Value.Split(new char[] { ',' });
                    objNewElement.SetAttribute("value", splitString[0].Trim());
                    objNewElement.SetAttribute("label", suppmentalsFieldsInput.SourceField[count].Text);
                    objNewElement.SetAttribute("fieldname", splitString[1].Trim());
                    objNewElement.InnerText = suppmentalsFieldsInput.SourceField[count].Text;
                    objXmlNode.AppendChild(objNewElement);
                }
            }

            XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='SourceField']");
            AppendSourceField(suppmentalsFieldsInput, ref objXmlSourceElement, ref xmlNodeDoc, ref associationField, ref objectXmlNode);

            if (string.Equals(suppmentalsFieldsInput.TableName, "EVENT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "CLAIM_SUPP")
                || string.Equals(suppmentalsFieldsInput.TableName, "PROPERTY_UNIT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "VEHICLE_SUPP")
                || string.Equals(suppmentalsFieldsInput.TableType, "8"))
            {
                ListItem item = new ListItem
                {
                    Text = "Attachment (for Data Collection)",
                    Value = "35",
                };
                if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "35"))
                {
                    suppmentalsFieldsInput.FieldType.Add(item);
                }

                EventClaimSupp(ref suppmentalsFieldsInput);
            }

            for (int count = 0; count < suppmentalsFieldsInput.FieldType.Count; count++)
            {
                XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");

                objNewElement = xmlNodeDoc.CreateElement("option");
                objNewElement.SetAttribute("value", suppmentalsFieldsInput.FieldType[count].Value);
                objNewElement.SetAttribute("label", suppmentalsFieldsInput.FieldType[count].Text);
                objNewElement.InnerText = suppmentalsFieldsInput.FieldType[count].Text;
                objXmlNode.AppendChild(objNewElement);
            }

            AppendFieldType(suppmentalsFieldsInput, ref objXmlSourceElement, ref xmlNodeDoc);

            if (suppmentalsFieldsInput.CodeFileId != null)
            {
                for (int count = 0; count < suppmentalsFieldsInput.CodeFileId.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");

                    objNewElement = xmlNodeDoc.CreateElement("option");
                    objNewElement.SetAttribute("value", suppmentalsFieldsInput.CodeFileId[count].Value);
                    objNewElement.SetAttribute("label", suppmentalsFieldsInput.CodeFileId[count].Text);
                    objNewElement.InnerText = suppmentalsFieldsInput.CodeFileId[count].Text;
                    objXmlNode.AppendChild(objNewElement);
                }
            }

            ApppendFieldCodeId(suppmentalsFieldsInput, ref objXmlSourceElement, ref xmlNodeDoc);

            if (suppmentalsFieldsInput.LineOfBusinessSuppGrid != null)
            {
                for (int count = 0; count < suppmentalsFieldsInput.LineOfBusinessSuppGrid.Count; count++)
                {
                    XmlNode objXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");

                    objNewElement = xmlNodeDoc.CreateElement("option");
                    objNewElement.SetAttribute("value", suppmentalsFieldsInput.LineOfBusinessSuppGrid[count].Value);
                    objNewElement.SetAttribute("label", suppmentalsFieldsInput.LineOfBusinessSuppGrid[count].Text);
                    objNewElement.InnerText = suppmentalsFieldsInput.LineOfBusinessSuppGrid[count].Text;

                    objXmlNode.AppendChild(objNewElement);
                }
            }

            AppendXmlNodeControl(associationField, isEditMode, suppmentalsFieldsInput, ref objXmlSourceElement, ref xmlNodeDoc, ref objectXmlNode);

            return xmlNodeDoc;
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
        internal static XmlDocument InputForAddEditSupplemental(int controlId, string tablename, string tableId, SuppmentalsFieldsInput suppmentalsFieldsInput, string filePath, SupplementalsDataFieldsResponse supplementalsDataFieldsIn)
        {
            suppmentalsFieldsInput.TableName = tablename;
            suppmentalsFieldsInput.TableType = tableId;
            suppmentalsFieldsInput.TableId = tableId;
            bool isEditMode = false;
            switch (tableId)
            {
                case "6":
                    XmlDocument xmlNodeDoc = new XmlDocument();
                    xmlNodeDoc.Load(filePath);
                    XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SystemTableNameMapping/SystemTable[@name ='" + tablename.ToUpper() + "']");
                    suppmentalsFieldsInput.FormName = objXmlSourceElement.InnerXml;
                    break;

                case "8":
                    suppmentalsFieldsInput.FormName = "admintracking.xml";
                    break;

                case "9":
                    suppmentalsFieldsInput.FormName = string.Empty;
                    break;
            }

            if (controlId > 0)
            {
                suppmentalsFieldsInput.RowId = controlId;
                isEditMode = true;
            }

            XmlDocument xmlDocument = InputDocForTableField(suppmentalsFieldsInput, isEditMode, supplementalsDataFieldsIn);

            return xmlDocument;
        }

        internal static XmlDocument InputForFasreportableFields(string sysTableName, string tableType, bool chkAllFASReportable)
        {
            try
            {
                string fasFlag = chkAllFASReportable ? "true" : "false";
                XElement templateObject = XElement.Parse(@"
                            <PassToWebService>
                                  <control name='TableType' >" + tableType + @"</control>
                                  <control name='chkAllFASReportable' >" + fasFlag + @"</control>
                                  <control name='SysTableName' >" + sysTableName + @"</control>
                            </PassToWebService>
                    ");
                XmlDocument xmlInputDoc = new XmlDocument();
                using (XmlReader reader = templateObject.CreateReader())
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
        /// InputForJurisdictional.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="start">start.</param>
        /// <param name="viewType">View Type.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForJurisdictional(int pageSize, int start, string viewType)
        {
            XElement templateObject = XElement.Parse($@"
                   <JurisdictionalList>
                   <listhead>
                   <UserTableName>Table Name</UserTableName>
                   <SysTableName>System Table Name</SysTableName>
                   <RowId>RowId</RowId>
                   <PageSize>{pageSize}</PageSize>
                   <PageNo>{start}</PageNo>
                    <ViewType>{viewType}</ViewType>
                   </listhead>
                   </JurisdictionalList>
            ");
            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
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
            XElement templateObject = XElement.Parse(@"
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

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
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
            string xmlFormName = string.Empty;
            bool isPowerviewable = true;
            try
            {
                switch (tableType)
                {
                    case "6":
                        XmlDocument xmlNodeDoc = new XmlDocument();
                        xmlNodeDoc.Load(filePath);
                        XmlElement objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("SystemTableNameMapping/SystemTable[@name ='" + sysTableName.ToUpper() + "']");
                        xmlFormName = objXmlSourceElement.InnerXml;
                        bool isSuccess;
                        if (objXmlSourceElement.Attributes["NonPowerviewable"] != null && Conversion.CastToType<bool>(objXmlSourceElement.Attributes["NonPowerviewable"].Value, out isSuccess) == true)
                        {
                            isPowerviewable = false;
                        }

                        break;

                    case "8":
                        xmlFormName = "admintracking.xml";
                        break;

                    case "9":
                        xmlFormName = string.Empty;
                        break;
                }

                XElement templateObject = XElement.Parse(@"
                            <PassToWebService>
                                  <control name='XmlFormToUpgrade' >" + xmlFormName + @"</control>
                                  <control name='TableType' >" + tableType + @"</control>
                                  <control name='SysTableName' >" + sysTableName + @"</control>
                                  <control name='Powerviewable' >" + isPowerviewable + @"</control>
                            </PassToWebService>
                    ");
                XmlDocument xmlInputDoc = new XmlDocument();
                using (XmlReader reader = templateObject.CreateReader())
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
        /// InputForRemoveTable.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="systableName">systableName.</param>
        /// <returns>XmlDocument.</returns>
        internal static XmlDocument InputForRemoveTable(string tableName, string systableName)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement templateObject = XElement.Parse(@"<form name='NewTable'>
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

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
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
            XElement templateObject = XElement.Parse(@"<form>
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
            using (var xmlReader = templateObject.CreateReader())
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
            string formString = "<form name='FieldList'><group name='FieldList'>";
            string field1 = "<control name='Field1'>" + supplementalsSwap.Field1.ToString() + "</control>";
            string field2 = "<control name='Field2'>" + supplementalsSwap.Field2.ToString() + "</control>";
            string seqNo1 = "<control name='SeqNo1'>" + supplementalsSwap.SeqNo1.ToString() + "</control>";
            string seqNo2 = "<control name='SeqNo2'>" + supplementalsSwap.SeqNo1.ToString() + "</control>";
            formString = formString + field1 + field2 + seqNo1 + seqNo2 + "</group></form>";
            XElement templateObject = XElement.Parse(formString);

            var xmlDocument = new XmlDocument();
            using (var xmlReader = templateObject.CreateReader())
            {
                xmlDocument.Load(xmlReader);
            }

            return xmlDocument;
        }
        internal static XmlDocument InputXmlforGrid(string tableType, int rowId, string sysFieldName, string sysTableName, string userPrompt, string lob, string fieldType)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            XElement templateObject = XElement.Parse(@"
                                                    <XMLCol>
                                                      <SupplementalFieldList />
                                                      <GridXML />
                                                      <ColName />
                                                      <ColCount />
                                                      <ColToBeRemoved />
                                                      <Columns />
                                                      <FieldType></FieldType>
                                                      <UserPrompt></UserPrompt>
                                                      <SysFieldName></SysFieldName>
                                                      <TableType></TableType>
                                                      <SysTableName></SysTableName>
                                                      <RowId />
                                                      <MinCols />
                                                      <MaxCols />
                                                      <DuplicateField />
                                                      <ExistingColumns />
                                                      <GridProperty />
                                                      <LOB />
                                                     </XMLCol>
                                                   ");

            using (XmlReader reader = templateObject.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            XmlElement objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/TableType");
            objElement.InnerXml = tableType;

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/RowId");
            objElement.InnerXml = rowId.ToString();

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/SysFieldName");
            objElement.InnerXml = sysFieldName;

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/SysTableName");
            objElement.InnerXml = sysTableName;

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/UserPrompt");
            objElement.InnerXml = userPrompt;

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/FieldType");
            objElement.InnerXml = fieldType;

            objElement = (XmlElement)xmlNodeDoc.SelectSingleNode("XMLCol/LOB");
            objElement.InnerXml = lob;

            return xmlNodeDoc;
        }

        /// <summary>
        /// Process Query Data.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="recordPerPage">recordPerPage.</param>
        /// <param name="format">format.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="start">start.</param>
        internal static void ProcessQueryData(HttpRequest request, int recordPerPage, out string format, out int pageSize, out int start)
        {
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(request);
            format = request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
            pageSize = requestParams.ContainsKey("_num") ? Convert.ToInt32(requestParams["_num"]) : recordPerPage;
            string startNumber = CommonFunctions.GetQueryString(request, "_start");
            if (startNumber == string.Empty)
            {
                start = (startNumber != string.Empty ? Convert.ToInt32(startNumber) : 0) + 1;
            }
            else
            {
                if (pageSize == 1)
                {
                    int startPage = Convert.ToInt32(startNumber);
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(startNumber) / pageSize == 0 ? 1 : (Convert.ToInt32(startNumber) / pageSize) + 1;
                }
            }
        }

        /// <summary>
        /// Gets The Record Per page.
        /// </summary>
        /// <param name="userLogin">User Login object.</param>
        /// <param name="configKeys">Config Keys.</param>
        /// <param name="connectionStringKeys">Connection Strings.</param>
        /// <returns>Return Record per page.</returns>
        internal static int GetPageSize(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, userLogin.ClientId);
            pageSize = pageSize > 0 ? pageSize : 50;
            return pageSize;
        }


        /// <summary>
        /// Serialize object to string.
        /// </summary>
        /// <typeparam name="T">T.</typeparam>
        /// <param name="objToSerialize">objToSerialize.</param>
        /// <returns>string.</returns>
        internal static string Serialize<T>(T objToSerialize)
        {
            try
            {
                var stringwriter = new System.IO.StringWriter();
                var serializer = new XmlSerializer(typeof(T));
                serializer.Serialize(stringwriter, objToSerialize);
                return stringwriter.ToString();
            }
            catch
            {
                throw;
            }
        }
        private static void AppendFieldType(SuppmentalsFieldsInput suppmentalsFieldsInput, ref XmlElement objXmlSourceElement, ref XmlDocument xmlNodeDoc)
        {
            objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='FieldType']");
            if (suppmentalsFieldsInput.FieldTypeValue != string.Empty)
            {
                objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.FieldTypeValue);
            }
            else
            {
                objXmlSourceElement.SetAttribute("value", string.Empty);
            }
        }

        private static void AppendRecordId(bool isEditMode, ref XmlNode objectXmlNode, ref XmlDocument xmlNodeDoc, string rowId)
        {
            if (isEditMode)
            {
                objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='RowId']");
                objectXmlNode.InnerXml = rowId;
            }
        }

        private static void AppendSourceField(SuppmentalsFieldsInput suppmentalsFieldsInput, ref XmlElement objXmlSourceElement, ref XmlDocument xmlNodeDoc, ref string associationField, ref XmlNode objectXmlNode)
        {
            string listType = string.Empty;
            if (!string.IsNullOrEmpty(suppmentalsFieldsInput.SourceFieldValue) && suppmentalsFieldsInput.SourceFieldValue.Length > 1)
            {
                string[] splitString = suppmentalsFieldsInput.SourceFieldValue.Split(new char[] { ',' });
                objXmlSourceElement.SetAttribute("value", splitString[0].Trim());
                if (splitString[0].Trim() != "0")
                {
                    listType = splitString[0].Trim();
                }
                else
                {
                    listType = string.Empty;
                }

                associationField = splitString[1].Trim();
            }
            else
            {
                objXmlSourceElement.SetAttribute("value", string.Empty);
                associationField = string.Empty;
            }

            objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='ListType']");
            objectXmlNode.InnerXml = listType;
        }

        private static void AppendXmlNodeControl(string associationField, bool isEditMode, SuppmentalsFieldsInput suppmentalsFieldsInput, ref XmlElement objXmlSourceElement, ref XmlDocument xmlNodeDoc, ref XmlNode objectXmlNode)
        {
            objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='LineOfBusinessSuppGrid']");
            if (suppmentalsFieldsInput.LineOfBusinessSuppGridValue != string.Empty)
            {
                objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.LineOfBusinessSuppGridValue);
            }
            else
            {
                objXmlSourceElement.SetAttribute("value", string.Empty);
            }

            objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='IsPattern']");
            if (suppmentalsFieldsInput.FreeForm == -1)
            {
                objXmlSourceElement.InnerXml = "0";
            }
            else
            {
                if (IsPattrened(suppmentalsFieldsInput.Patterned))
                {
                    objXmlSourceElement.InnerXml = "-1";
                }
                else
                {
                    objXmlSourceElement.InnerXml = string.Empty;
                }
            }

            objectXmlNode = xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='AssoField']");
            objectXmlNode.InnerXml = associationField;
            objectXmlNode = xmlNodeDoc.SelectSingleNode("//control[@name='AdminTrackTableName']");
            if (objectXmlNode != null)
            {
                if (!string.IsNullOrEmpty(suppmentalsFieldsInput.AdminTablesValue))
                {
                    objectXmlNode.InnerText = suppmentalsFieldsInput.AdminTablesValue.Split('~')[0];
                }
                else
                {
                    objectXmlNode.InnerText = string.Empty;
                }
            }

            objectXmlNode = xmlNodeDoc.SelectSingleNode("//control[@name='AdminTrackDisplayFld']");
            if (objectXmlNode != null)
            {
                if (!string.IsNullOrEmpty(suppmentalsFieldsInput.AdminTablesDisplayValue))
                {
                    objectXmlNode.InnerText = suppmentalsFieldsInput.AdminTablesDisplayValue;
                }
                else
                {
                    objectXmlNode.InnerText = string.Empty;
                }
            }

            AppendRecordId(isEditMode, ref objectXmlNode, ref xmlNodeDoc, suppmentalsFieldsInput.RowId.ToString());
        }
        private static void ApppendFieldCodeId(SuppmentalsFieldsInput suppmentalsFieldsInput, ref XmlElement objXmlSourceElement, ref XmlDocument xmlNodeDoc)
        {
            objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn/control[@name ='CodeFileId']");
            if (suppmentalsFieldsInput.CodeFile != string.Empty)
            {
                objXmlSourceElement.SetAttribute("value", suppmentalsFieldsInput.CodeFile);
            }
            else
            {
                objXmlSourceElement.SetAttribute("value", string.Empty);
            }

            if (suppmentalsFieldsInput.RowId > 0)
            {
                objXmlSourceElement = (XmlElement)xmlNodeDoc.SelectSingleNode("form/group/displaycolumn//control[@name ='RowId']");
                objXmlSourceElement.InnerXml = suppmentalsFieldsInput.RowId.ToString();
            }
        }

        private static void EventClaimSupp(ref SuppmentalsFieldsInput suppmentalsFieldsInput)
        {
            if (string.Equals(suppmentalsFieldsInput.TableName, "EVENT_SUPP") || string.Equals(suppmentalsFieldsInput.TableName, "CLAIM_SUPP"))
            {
                ListItem item = null;
                item = new ListItem
                {
                    Text = "Mulit-Entity (for Data Collection)",
                    Value = "36",
                };
                if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "36"))
                {
                    suppmentalsFieldsInput.FieldType.Add(item);
                }

                item = new ListItem
                {
                    Text = "Enhance Note (for Data Collection)",
                    Value = "40",
                };
                if (!suppmentalsFieldsInput.FieldType.Any(x => x.Value == "40"))
                {
                    suppmentalsFieldsInput.FieldType.Add(item);
                }
            }
        }

        private static bool IsPattrened(string patterned)
        {
            return !string.IsNullOrEmpty(patterned) && patterned == "-1";
        }
    }
}