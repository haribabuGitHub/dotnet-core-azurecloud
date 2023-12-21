// <copyright file="FeeScheduleHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.TempFileStorage;
    using Microsoft.AspNetCore.Http;
    using Utilities.Application.Models.FeeSchedule;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// FeeScheduleHelper.
    /// </summary>
    public static class FeeScheduleHelper
    {
        /// <summary>
        /// GetMessageTemplate.
        /// </summary>
        /// <returns>Message Template.</returns>
        public static XElement GetMessageTemplate()
        {
            XElement oTemplate = XElement.Parse(@"
            <Message>
                <Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>
                <Call>
                    <Function></Function>
                </Call>
                <Document>
                </Document>
            </Message>
            ");

            return oTemplate;
        }

        /// <summary>
        /// InputXMLDocForModifierValues.
        /// </summary>
        /// <param name="tableId">tableId.</param>
        /// <returns>Message Template.</returns>
        public static XElement InputXMLDocForModifierValues(int tableId)
        {
            XElement element;
            string strXml = @"
                <Message>
                <Authorization></Authorization> 
                <Call>
                <Function>BrsModifierValuesAdaptor.Get</Function> 
                </Call>
                <Document>
                    <PassToWebService>
                        <UserTableName></UserTableName> 
                        <tableid>" + tableId + @"</tableid> 
                        <BRSModifierValuesList>
                        <listhead> 
                        <ModifierCode>Modifier Code</ModifierCode> 
                        <StartCPT>Start CPT</StartCPT> 
                        <EndCPT>End CPT</EndCPT> 
                        <ModValue>Modifier Value(%)</ModValue> 
                        <MaxRLV>Maximum RLV</MaxRLV> 
                        <RowId>Row Id</RowId>                     
                        </listhead>
                        </BRSModifierValuesList>
                    </PassToWebService>
                </Document>
                </Message>
            ";

            element = XElement.Parse(strXml.ToString());
            return element;
        }

        /// <summary>
        /// InputXMLDocForFactor.
        /// </summary>
        /// <param name="tableId">tableId.</param>
        /// <returns>Message Template.</returns>
        public static XElement InputXMLDocForFactor(int tableId)
        {
            XElement element;
            string strXml = @"
                <Message>
                <Authorization></Authorization> 
                <Call>
                <Function></Function> 
                </Call>
                <Document>
                    <PassToWebService>
                    <TableId>" + tableId + @"</TableId> 
                    <UserTableName></UserTableName> 
                    <BRSFactorsList>
                    <listhead>
                    <ClinicalCatCode>Code</ClinicalCatCode> 
                    <ClinicalCategory>Clinical Category</ClinicalCategory> 
                    <ConversionFact>Conversion Factor</ConversionFact>
                    <TableId></TableId> 
                    <StartCpt></StartCpt> 
                    <EndCpt></EndCpt> 
                    <RowId>Row Id</RowId> 
                    </listhead>
                    </BRSFactorsList>
                    </PassToWebService>
                </Document>
                </Message>
            ";

            element = XElement.Parse(strXml.ToString());
            return element;
        }

        /// <summary>
        /// InputXMLDocForBasicCptCode.
        /// </summary>
        /// <param name="tableId">tableId.</param>
        /// <returns>Message Template.</returns>
        public static XElement InputXMLDocForCptCodes(int tableId)
        {
            XElement element;
            string strXml = @"
                <Message>
                <Authorization></Authorization> 
                <Call>
                <Function></Function> 
                </Call>
                <Document>
                    <PassToWebService>
                        <UserTableName></UserTableName> 
                        <tableid>" + tableId + @"</tableid> 
                        <CalcTypeCode></CalcTypeCode>
                        <RecordCount /> 
                        <BRSCPTCodesListingList>
                        <listhead>
                        <SpecialityCodeId></SpecialityCodeId>
                        <Cpt>Cpt</Cpt> 
                        <Desc>Description</Desc> 
                        <Amount>Amount</Amount> 
                        <ProfComp>ProfComp</ProfComp> 
                        <FollowUp>FollowUp</FollowUp> 
                        <Strrd>-Strrd</Strrd> 
                        <AsstAtSurgery>AsstAtSurgery</AsstAtSurgery> 
                        <AnsthValUnit>AnsthValUnit</AnsthValUnit> 
                        <AnsthByRep>AnsthByRep</AnsthByRep> 
                        <ByRep>ByRep</ByRep> 
                        <AnsthNotAppl>AnsthNotAppl</AnsthNotAppl>
                        <RowId>Row Id</RowId> 
                        </listhead>
                        </BRSCPTCodesListingList>
                        </PassToWebService>
                </Document>
                </Message>
            ";

            element = XElement.Parse(strXml.ToString());
            return element;
        }

        /// <summary>
        /// InputXMLDocForDeleteFactor.
        /// </summary>
        /// <param name="brsFactor">brsFactor.</param>
        /// <returns>Message Template.</returns>
        public static XElement InputXMLDocForDeleteFactor(Application.Models.FeeSchedule.BrsFactor brsFactor)
        {
            XElement element;
            string strXml = @"
                <Message>
                        <Authorization></Authorization> 
                        <Call>
                        <Function>BrsFactorAdaptor.Delete</Function> 
                        </Call>
                        <Document>
                        <form name='Factor' supp='' title='Factor' topbuttons='1'>
                            <group name='Factor' selected='1' title='Factor'>
                            <TableId>" + brsFactor.TableId + @"</TableId> 
                            <displaycolumn>
                            <control name='RowId' type='id'>" + brsFactor.RowId + @"</control> 
                            <control codetable='CLINICAL_CATEGORY' name='ClinicalCat' required='yes' title='-Clinical Category:' type='code'>" + brsFactor.RowId + @"</control> 
                            </displaycolumn>
                            </group>
                        </form>
                        </Document>
                        </Message>
            ";

            element = XElement.Parse(strXml.ToString());
            return element;
        }

        /// <summary>
        /// InputXMLDocForDeleteBasicCpt.
        /// </summary>
        /// <param name="basicCptCode">basicCptCode.</param>
        /// <returns>Message Template.</returns>
        public static XElement InputXMLDocForDeleteBasicCpt(BasicCptCode basicCptCode)
        {
            XElement element;
            string strXml = @"
                <Message>
                <Authorization></Authorization> 
                <Call>
                <Function>BrscptCodesListingAdaptor.Delete</Function> 
                </Call>
                <Document>
                <form>
                <group name='BRSCPTCodesListing'>
                <displaycolumn>
                <control name='CPTCode'>" + basicCptCode.RowId + @"</control> 
                <control name='TableId'>" + basicCptCode.TableId + @"</control> 
                </displaycolumn>
                </group>
                </form>
                </Document>
                </Message>
            ";

            element = XElement.Parse(strXml.ToString());
            return element;
        }

        /// <summary>
        /// Return an Xmldocument instance.
        /// </summary>
        /// <param name="data">XML string.</param>
        /// <returns>XmlDocument instance.</returns>
        public static XmlDocument ReturnXmlDocument(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            XmlDocument document = new ();
            document.LoadXml(data);
            return document;
        }

        /// <summary>
        /// BrsModifierValuesXmlDoc.
        /// </summary>
        /// <param name="brsModifierValue">brsModifierValue.</param>
        /// <returns>XElement.</returns>
        public static XElement BrsModifierValuesXmlDoc(BrsModifierValueListRow brsModifierValue)
        {
            XElement element;
            StringBuilder sXml = new ("<Message>");
            sXml.Append("<Authorization> 27551b50 - b2f4 - 4381 - a669 - d514e21ce3cf </Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document><displaycolumn>");
            sXml.Append("<control name = 'RowId'>" + brsModifierValue.RowId + "</control>");
            sXml.Append("<control name = 'ModifierCode' codeid ='" + brsModifierValue.Modifier?.Id + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'StartCPT'>" + brsModifierValue.StartCPT + "</control>");
            sXml.Append("<control name = 'EndCPT'>" + brsModifierValue.EndCPT + "</control>");
            sXml.Append("<control name = 'ModValue'>" + brsModifierValue.ModValue + "</control>");
            sXml.Append("<control name = 'MaxRLV'>" + brsModifierValue.MaxRLV + "</control>");
            sXml.Append("<control name = 'TableId'>" + brsModifierValue.TableId + "</control>");
            sXml.Append("</displaycolumn>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");

            element = XElement.Parse(sXml.ToString());
            return element;
        }

        /// <summary>
        /// BrsFactorXmlDoc.
        /// </summary>
        /// <param name="brsFactor">The brsFactor. </param>
        /// <returns>The XMl.</returns>
        public static XElement BrsFactorXmlDoc(Application.Models.FeeSchedule.BrsFactor brsFactor)
        {
            XElement element;
            StringBuilder sXml = new ("<Message>");
            sXml.Append("<Authorization> 27551b50 - b2f4 - 4381 - a669 - d514e21ce3cf </Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document><displaycolumn>");
            sXml.Append("<control type='id' name = 'RowId'>" + brsFactor.RowId + "</control>");

            if (brsFactor.ClinicalCat != null)
            {
                sXml.Append("<control name = 'ClinicalCat' codeid ='" + brsFactor.ClinicalCat.Id + @"' type = 'code' ></control>");
            }

            sXml.Append("<control name = 'StartCpt'>" + brsFactor.StartCpt + "</control>");
            sXml.Append("<control name = 'EndCpt'>" + brsFactor.EndCpt + "</control>");
            sXml.Append("<control name = 'ConvFact'>" + brsFactor.ConversionFact + "</control>");
            sXml.Append("<control name = 'TableId'>" + brsFactor.TableId + "</control>");
            sXml.Append("</displaycolumn>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");

            element = XElement.Parse(sXml.ToString());
            return element;
        }

        /// <summary>
        /// BrsBasicCptCodeXmlDoc.
        /// </summary>
        /// <param name="basicCptCode">basicCptCode.</param>
        /// <returns>XElement.</returns>
        public static XElement BrsBasicCptCodeXmlDoc(BasicCptCode basicCptCode)
        {
            int codeId = 0;

            if (basicCptCode.SpecialityCode != null)
            {
                codeId = basicCptCode.SpecialityCode.Id;
            }

            XElement element;
            StringBuilder sXml = new ("<Message>");
            sXml.Append("<Authorization> 27551b50 - b2f4 - 4381 - a669 - d514e21ce3cf </Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document><displaycolumn>");
            sXml.Append("<control type='id' name = 'RowId'>" + basicCptCode.RowId + "</control>");
            sXml.Append("<control name = 'SpecialityCode' codeid ='" + codeId + @"' type = 'code' ></control>");
            sXml.Append("<control name = 'CPTCode'>" + basicCptCode.Cpt + "</control>");
            sXml.Append("<control name = 'CPTCodeSupp'></control>");
            sXml.Append("<control name = 'CodeDesc'>" + basicCptCode.Desc + "</control>");
            sXml.Append("<control name = 'Amount'>" + basicCptCode.Amount + "</control>");
            sXml.Append("<control name = 'TableId'>" + basicCptCode.TableId + "</control>");
            sXml.Append("<control name = 'CptCodeComp'>" + basicCptCode.CptCodeComp + "</control>");
            sXml.Append("</displaycolumn>");
            sXml.Append("</Document>");
            sXml.Append("</Message>");

            element = XElement.Parse(sXml.ToString());
            return element;
        }

        /// <summary>
        /// Get Fee Schedule List.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <param name="lookupSearchFilter">The lookupSearchFilter.</param>
        /// <returns>Fee Schedule List.</returns>
        internal static FeeScheduleList GetFeeScheduleList(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor, string lookupSearchFilter)
        {
            FeeScheduleList feeScheduleList = new ();
            XmlDocument xmlTemplate;
            xmlTemplate = InputXMLDoc();
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            brsFeeTableAdaptor.Get(xmlTemplate, ref feeScheduleList, ref businessAdaptorErrors, objUserLogin, lookupSearchFilter);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return feeScheduleList;
        }

        /// <summary>
        /// Get Mdb file List.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <param name="lookupSearchFilter">The lookupSearchFilter.</param>
        /// <returns>Fee Schedule List.</returns>
        internal static MdbFilesList GetMdbFileList(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor, string lookupSearchFilter)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            MdbFilesList mdbFilesList = brsFeeTableAdaptor.GetMdbList(ref businessAdaptorErrors, objUserLogin, lookupSearchFilter);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return mdbFilesList;
        }

        /// <summary>
        /// ScheduleTask.
        /// </summary>
        /// <param name="objUserLogin">The userLogin.</param>
        /// <param name="importFeeScheduleModel">The importFeeScheduleModel.</param>
        /// <param name="isValidToken">The isValidToken.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool ScheduleTask(UserLogin objUserLogin, ImportFeeScheduleModel importFeeScheduleModel, bool isValidToken, IBrsFeeTableAdaptor brsFeeTableAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            UploadFileInTempTable(importFeeScheduleModel, objUserLogin);
            bool result = brsFeeTableAdaptor.ScheduleTask(objUserLogin, importFeeScheduleModel, ref businessAdaptorErrors, isValidToken);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return result;
        }

        /// <summary>
        /// GetModifierValueList.
        /// </summary>
        /// <param name="objUserLogin"> objUserLogin.</param>
        /// <param name="brsModifierValuesListResponse"> brsModifierValuesListResponse.</param>
        /// <returns>BrsModifierValuesList.</returns>
        internal static BrsModifierValuesList GetModifierValueList(UserLogin objUserLogin, BrsModifierValuesList brsModifierValuesListResponse)
        {
            using LocalCache objCache = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);

            if (brsModifierValuesListResponse != null)
            {
                for (int i = 0; i < brsModifierValuesListResponse.BrsModifierListRow.Count; i++)
                {
                    Codes codes = new ()
                    {
                        Id = Conversion.ConvertStrToInteger(brsModifierValuesListResponse.BrsModifierListRow[i].ModifierCode),
                        Desc = objCache.GetCodeDesc(Conversion.ConvertStrToInteger(brsModifierValuesListResponse.BrsModifierListRow[i].ModifierCode)),
                        ShortCode = objCache.GetShortCode(Conversion.ConvertStrToInteger(brsModifierValuesListResponse.BrsModifierListRow[i].ModifierCode)),
                    };
                    brsModifierValuesListResponse.BrsModifierListRow[i].Modifier = codes;
                    brsModifierValuesListResponse.BrsModifierListRow[i].ModifierCode = codes.Desc;
                }
            }

            return brsModifierValuesListResponse;
        }

        /// <summary>
        /// GeFactorList.
        /// </summary>
        /// <param name="factorListResponse">factorListResponse.</param>
        /// <returns>BrsFactorList.</returns>
        internal static BrsFactorList GeFactorList(BrsFactorList factorListResponse)
        {
            if (factorListResponse != null)
            {
                for (int i = 0; i < factorListResponse.FactorList.Count; i++)
                {
                    Codes codes = new ()
                    {
                        Id = Conversion.ConvertStrToInteger(factorListResponse.FactorList[i].RowId),
                        Desc = factorListResponse.FactorList[i].ClinicalCategory,
                        ShortCode = factorListResponse.FactorList[i].ClinicalCatCode,
                    };
                    factorListResponse.FactorList[i].ClinicalCat = codes;
                }
            }

            return factorListResponse;
        }

        /// <summary>
        /// GetBasicCptList.
        /// </summary>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <param name="basicCptCodeListResponse">basicCptCodeListResponse.</param>
        /// <returns>BasicCptCodeList.</returns>
        internal static BasicCptCodeList GetBasicCptList(UserLogin objUserLogin, BasicCptCodeList basicCptCodeListResponse)
        {
            using LocalCache objCache = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);

            if (basicCptCodeListResponse != null)
            {
                for (int i = 0; i < basicCptCodeListResponse.BrsBasicCptCodeList.Count; i++)
                {
                    Codes codes = new ()
                    {
                        Id = Conversion.ConvertStrToInteger(basicCptCodeListResponse.BrsBasicCptCodeList[i].SpecialityCodeId),
                        Desc = objCache.GetCodeDesc(Conversion.ConvertStrToInteger(basicCptCodeListResponse.BrsBasicCptCodeList[i].SpecialityCodeId)),
                        ShortCode = objCache.GetShortCode(Conversion.ConvertStrToInteger(basicCptCodeListResponse.BrsBasicCptCodeList[i].SpecialityCodeId)),
                    };
                    basicCptCodeListResponse.BrsBasicCptCodeList[i].SpecialityCode = codes;
                }
            }

            return basicCptCodeListResponse;
        }

        /// <summary>
        /// Delete Fee Schedule .
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <param name="rowId">The rowId.</param>
        /// <returns>Fee Schedule List.</returns>
        internal static bool DeleteFeeSchedule(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor, string rowId)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new ();
            xmlTemplate = InputXMLDocForDelete(rowId);
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            brsFeeTableAdaptor.Delete(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// Delete Brs Modifier Value .
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsModifierValueAdaptor">The brsFeeTableAdaptor.</param>
        /// <param name="rowId">The rowId.</param>]
        /// <returns>Fee Schedule List.</returns>
        internal static bool DeleteBrsModifierValue(UserLogin objUserLogin, IBrsModifierValueAdaptor brsModifierValueAdaptor, int rowId)
        {
            XmlDocument xmlTemplate;
            XmlDocument p_objXmlOut = new ();
            xmlTemplate = InputXMLDocForModifierValueDelete(rowId);
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            brsModifierValueAdaptor.Delete(xmlTemplate, ref p_objXmlOut, ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return true;
        }

        /// <summary>
        /// Validate Token .
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="token">The token.</param>
        /// <returns>boolean.</returns>
        internal static bool ValidateToken(UserLogin objUserLogin, string token)
        {
            bool result = false;

            SysSettings sysSettings = new (objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);

            if (!string.IsNullOrEmpty(token))
            {
                string decryptedToken;
                try
                {
                    decryptedToken = RMCryptography.DecryptString(token);
                }
                catch
                {
                    throw new RMAppException(Globalization.GetString("FeeSchedule.License.Error", objUserLogin.ClientId));
                }

                string[] arrStringToken = decryptedToken.Split(":");

                if (arrStringToken != null && arrStringToken[0] == "MDBEXPTOKEN" && DateTime.ParseExact(arrStringToken[1], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).CompareTo(DateTime.Now.Date) >= 0 && arrStringToken[2] == sysSettings.ClientName && arrStringToken[3] == objUserLogin.objRiskmasterDatabase.DataSourceName)
                {
                    result = true;
                }
            }

            return result;
        }

        /// <summary>
        /// CheckAllFeeScheduleStatusCompleted.
        /// </summary>
        /// <param name="objUserLogin">The objUserLogin.</param>
        /// <param name="brsFeeTableAdaptor">The brsFeeTableAdaptor.</param>
        /// <returns>bool.</returns>
        internal static bool CheckAllFeeScheduleStatusCompleted(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new (objUserLogin.ClientId);
            bool isAlltaskComleted = brsFeeTableAdaptor.CheckAllFeeScheduleStatusCompleted(ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return isAlltaskComleted;
        }

        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>string filterExpression.</returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, UserLogin userLogin)
        {
            string filterString = "userTableName,calcType,startDate";
            List<string> filterColumns;
            filterColumns = filterString.Split(",").ToList();
            int count = 0;
            string filterExpression = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                ProcessFilter(requestParams, userLogin, ref count, ref filterExpression, filterPair);
            }

            return filterExpression;
        }

        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>string filterExpression.</returns>
        internal static string GetLookupFilterForFSConversion(Dictionary<string, string> requestParams, UserLogin userLogin)
        {
            string filterString = "fileName,feeScheduleName";
            List<string> filterColumns;
            filterColumns = filterString.Split(",").ToList();
            int count = 0;
            string filterExpression = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                ProcessFilterForFeeScheduleConversion(requestParams, userLogin, ref count, ref filterExpression, filterPair);
            }

            return filterExpression;
        }

        /// <summary>
        /// GetFeeScheduleTypeName .
        /// </summary>
        /// <param name="feeScheduleTypeId">The feeScheduleTypeId.</param>
        /// <returns>FeeSchedule Type Name.</returns>
        internal static string GetFeeScheduleTypeName(string feeScheduleTypeId)
        {
            string result = string.Empty;

            switch (feeScheduleTypeId)
            {
                case "13":
                    result = "WC2000";
                    break;
                case "2":
                    result = "WC1999";
                    break;
                case "0":
                    result = "UCR1994";
                    break;
                case "1":
                    result = "UCR1995";
                    break;
                case "7":
                    result = "Anesthesia";
                    break;
                case "8":
                    result = "DentalUCR1995";
                    break;
                case "3":
                    result = "OutPatient ";
                    break;
                case "4":
                    result = "HCPCS ";
                    break;
            }

            return result;
        }

        private static XmlDocument InputXMLDoc()
        {
            XmlDocument xmlNodeDoc;
            string strXml = @"
                <Message>
                <Authorization></Authorization> 
                <Call>
                <Function>BrsFeeTableAdaptor.Get</Function> 
                </Call>
                <Document>
                    <PassToWebService>
                        <BRSFeeTableList>
                        <listhead>
                        <RowId>Row Id</RowId>
                        <UserTableName>Table</UserTableName>
                        <CalcType>Type</CalcType>
                        <StartDt type='date'>Effective Date</StartDt> 
                        <EndDt type='date'></EndDt> 
                        <Priority/>
                        <EobFormName/>
                        <EobCode/>
                        <UcrPerc/>
                        <DefPerc/>
                        <State/>
                        <DbType/>
                        <BrsModCount /> 
                        <CalcTypeCode /> 
                        <TableType /> 
                        <UploadStatus />
                        <JobId />
                        <OdbcName /> 
                        <HiddenUserTableName /> 
                        </listhead>
                        </BRSFeeTableList>
                    </PassToWebService>
                </Document>
                </Message>
            ";

            xmlNodeDoc = ReturnXmlDocument(strXml);

            return xmlNodeDoc;
        }

        private static XmlDocument InputXMLDocForDelete(string rowId)
        {
            XmlDocument xmlNodeDoc;
            string strXml = @"
                        <Message>
                        <Authorization></Authorization>
                        <Call>
                        <Function>BrsFeeTableAdaptor.Delete</Function>
                        </Call>
                        <Document>
                        <form name = 'BRSFeeTableDetail' supp = '' title = 'Fee Table Details'>
                        <group name = 'BRSFeeTableDetail' title = 'Fee Table Details'>
                        <displaycolumn>
                        <control name = 'RowId' type = 'id'> " + rowId + @" </control>
                        <control name = 'UserTableName' type = 'text'> </control>
                        </displaycolumn>
                        </group>
                        </form>
                        </Document>
                        </Message>";

            xmlNodeDoc = ReturnXmlDocument(strXml);
            return xmlNodeDoc;
        }

        private static XmlDocument InputXMLDocForModifierValueDelete(int rowId)
        {
            XmlDocument xmlNodeDoc;
            string strXml = @"
                        <Message>
                                <Authorization></Authorization> 
                                <Call>
                                <Function>BrsModifierValueAdaptor.Delete</Function> 
                                </Call>
                                <Document>
                                <form name='ModifierValue' supp='' title='Modifier Value'>
                                <group name='ModifierValue' title='Modifier Value'>
                                <displaycolumn>
                                <control name='RowId' type='id'>" + rowId + @"</control> 
                                </displaycolumn>
                                </group>
                                </form>
                                </Document>
                        </Message>";

            xmlNodeDoc = ReturnXmlDocument(strXml);
            return xmlNodeDoc;
        }

        /// <summary>
        /// ProcessFilter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="count">count.</param>
        /// <param name="filterExpression">filterExpression.</param>
        /// <param name="filterPair">filterPair.</param>
        private static void ProcessFilter(Dictionary<string, string> requestParams, UserLogin userLogin, ref int count, ref string filterExpression, string filterPair)
        {
            if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
            {
                string key = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Key;
                string value = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Value;
                if (count > 0 && !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    filterExpression = filterExpression.ToUpper() + " AND ";
                }

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    switch (key.ToLower())
                    {
                        case "usertablename":
                            key = "USER_TABLE_NAME";
                            break;
                        case "calctype":
                            key = "CALC_TYPE";
                            value = GetFeeScheduleTypeIdByName(value);
                            break;
                        case "startdate":
                            key = "START_DATE";
                            break;
                    }

                    if (key.Equals("START_DATE", StringComparison.InvariantCultureIgnoreCase))
                    {
                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), Conversion.GetDate(Conversion.GetDateInServerFormat(value, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings)).ToUpper());
                    }
                    else if (key.Equals("CALC_TYPE", StringComparison.InvariantCultureIgnoreCase))
                    {
                        key = SetKeyForOracle(userLogin, key);
                        filterExpression = string.Format("{0} {1} IN ({2})", filterExpression.ToUpper(), key.ToUpper(), value.ToUpper());
                    }
                    else
                    {
                        key = SetKeyForOracle(userLogin, key);
                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), value.ToUpper());
                    }
                }

                count++;
            }
        }

        /// <summary>
        /// ProcessFilter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="count">count.</param>
        /// <param name="filterExpression">filterExpression.</param>
        /// <param name="filterPair">filterPair.</param>
        private static void ProcessFilterForFeeScheduleConversion(Dictionary<string, string> requestParams, UserLogin userLogin, ref int count, ref string filterExpression, string filterPair)
        {
            if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
            {
                string key = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Key;
                string value = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Value;
                if (count > 0 && !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    filterExpression = filterExpression.ToUpper() + " AND ";
                }

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    switch (key.ToLower())
                    {
                        case "feeschedulename":
                            key = "FEESCHD_NAME";
                            break;
                        case "filename":
                            key = "DB_PATH";
                            break;
                    }

                    key = SetKeyForOracle(userLogin, key);
                    filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), value.ToUpper());
                }

                count++;
            }
        }

        private static string SetKeyForOracle(UserLogin userLogin, string key)
        {
            if (DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString))
            {
                key = $"UPPER({key})";
            }

            return key;
        }

        private static string GetFeeScheduleTypeIdByName(string name)
        {
            Dictionary<string, int> dicBRSDatabaseType = new (StringComparer.OrdinalIgnoreCase)
                    {
                        { "UCR 1994 (old)", 0 },
                        { "UCR 1995 to Present", 1 },
                        { "Workers' Compensation 1999 (old)", 2 },
                        { "Outpatient Style", 3 },
                        { "HCPCS Style", 4 },
                        { "Anesthesia", 7 },
                        { "Dental UCR-1995 Style", 8 },
                        { "Ohio Workers' Comp 1996 (old)", 9 },
                        { "Ohio Wrks' Comp 1997", 10 },
                        { "St. Anthony for Nevada", 11 },
                        { "Basic User Entered Schedule", 12 },
                        { "Workers' Compensation 2000", 13 },
                        { "Extended BRS Schedule", 14 },
                        { "Free Entry Pharmacy *", 15 },
                        { "Free Entry Hospital *", 16 },
                        { "Generic Free Entry *", 17 },
                        { "Free Entry Dental *", 18 },
                        { "OWCP Fee Schedule", 19 },
                        { "Florida Only Hospital", 20 },
                    };

            return string.Join(',', dicBRSDatabaseType.Where(x => x.Key.ToLower().Contains(name.ToLower())).Select(x => x.Value));
        }

        private static void UploadFileInTempTable(ImportFeeScheduleModel importFeeScheduleModel, UserLogin userLogin)
        {
            List<ChunkToUpload> chunkToUploadList = SplitFile(importFeeScheduleModel, userLogin);

            Parallel.ForEach(chunkToUploadList, file =>
            {
                UploadFile(file, userLogin);
            });
        }

        private static List<ChunkToUpload> SplitFile(ImportFeeScheduleModel importFeeScheduleModel, UserLogin userLogin)
        {
            int maxFileSizeMB = 1;
            string fileName = importFeeScheduleModel.FeeScheduleName;
            string uploadId = Guid.NewGuid().ToString();

            List<ChunkToUpload> chunkToUploadList = new ();

            importFeeScheduleModel.UploadId = uploadId;
            RMConfigurator objRMConfig = new (userLogin.Configuration);

            string targetBrsPath = Path.Combine(objRMConfig.BasePath, "userdata", "BRSTargetFolder");

            string targetMdbFilePath = Path.Combine(targetBrsPath, Path.GetFileName(importFeeScheduleModel.TargetDir));

            // set the size of file chunk we are going to split into
            int bufferChunkSize = maxFileSizeMB * (1024 * 1024);

            // set a buffer size and an array to store the buffer data as we read it
            const int READBUFFER_SIZE = 1024;
            byte[] fsBuffer = new byte[READBUFFER_SIZE];

            // open the file to read it into chunks
            using (FileStream fs = new (targetMdbFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                int chunkNumber = 0;

                // scan through the file, and each time we get enough data to fill a chunk, write out that file
                while (fs.Position < fs.Length)
                {
                    ChunkToUpload chunk = new ()
                    {
                        ChunkSize = bufferChunkSize,
                        ChunkNumber = chunkNumber,
                        UploadId = uploadId,
                    };

                    string chunkName = $"{Path.GetFileNameWithoutExtension(fileName)}$^${chunkNumber}$^${uploadId}.mdb";
                    string filePartName = Path.Combine(targetBrsPath, chunkName);
                    chunk.FileName = chunkName;
                    chunk.ChunkName = filePartName;
                    using (FileStream filePart = new (filePartName, FileMode.Create))
                    {
                        int bytesRemaining = bufferChunkSize;
                        int bytesRead = 0;
                        while (bytesRemaining > 0 && (bytesRead = fs.Read(fsBuffer, 0, Math.Min(bytesRemaining, READBUFFER_SIZE))) > 0)
                        {
                            filePart.Write(fsBuffer, 0, bytesRead);
                            bytesRemaining -= bytesRead;
                        }
                    }

                    chunkToUploadList.Add(chunk);
                    chunkNumber++;
                }
            }

            return chunkToUploadList;
        }

        private static void UploadFile(ChunkToUpload chunk, UserLogin userLogin)
        {
            byte[] fileByteArray = File.ReadAllBytes(chunk.ChunkName);
            MemoryStream ms = new (fileByteArray);
            FormFile formFile = new (ms, 0, fileByteArray.Length, chunk.FileName, chunk.FileName);
            chunk.File = formFile;

            TempFileUploadConfig tempFileUploadConfig = new ()
            {
                ConnectionString = userLogin.objRiskmasterDatabase.ConnectionString,
                ClientId = userLogin.ClientId,
            };

            TempDatabaseStorage tempDatabaseStorage = new ();
            tempDatabaseStorage.AddChunk(chunk, tempFileUploadConfig);
        }
    }
}
