// <copyright file="FeeScheduleHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Helpers
{
    using System;
    using System.Text;
    using System.Text.RegularExpressions;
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
    using CronExpressionDescriptor;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models.FeeSchedule;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;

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
        public static XElement InputXMLDocForBasicCptCode(int tableId)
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

            XmlDocument document = new XmlDocument();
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
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization> 27551b50 - b2f4 - 4381 - a669 - d514e21ce3cf </Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document><displaycolumn>");
            sXml.Append("<control name = 'RowId'>" + brsModifierValue.RowId + "</control>");
            sXml.Append("<control name = 'ModifierCode' codeid ='" + brsModifierValue.Modifier.Id + @"' type = 'code' ></control>");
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
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml.Append("<Authorization> 27551b50 - b2f4 - 4381 - a669 - d514e21ce3cf </Authorization>");
            sXml.Append("<Call>");
            sXml.Append("<Function></Function>");
            sXml.Append("</Call>");
            sXml.Append("<Document><displaycolumn>");
            sXml.Append("<control type='id' name = 'RowId'>" + brsFactor.RowId + "</control>");
            sXml.Append("<control name = 'ClinicalCat' codeid ='" + brsFactor.ClinicalCat.Id + @"' type = 'code' ></control>");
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
            StringBuilder sXml = new StringBuilder("<Message>");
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
        /// <returns>Fee Schedule List.</returns>
        internal static FeeScheduleList GetFeeScheduleList(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor)
        {
            FeeScheduleList feeScheduleList = new FeeScheduleList();
            XmlDocument xmlTemplate;
            xmlTemplate = InputXMLDoc();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            brsFeeTableAdaptor.Get(xmlTemplate, ref feeScheduleList, ref businessAdaptorErrors, objUserLogin);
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
        /// <returns>Fee Schedule List.</returns>
        internal static MdbFilesList GetMdbFileList(UserLogin objUserLogin, IBrsFeeTableAdaptor brsFeeTableAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            MdbFilesList mdbFilesList = brsFeeTableAdaptor.GetMdbList(ref businessAdaptorErrors, objUserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return mdbFilesList;
        }

        /// <summary>
        /// ScheduleTask.
        /// </summary>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="importFeeScheduleModel">The importFeeScheduleModel.</param>
        /// <param name="isValidToken">The isValidToken.</param>
        /// <returns>bool.</returns>
        internal static bool ScheduleTask(UserLogin userLogin, ImportFeeScheduleModel importFeeScheduleModel, bool isValidToken)
        {
            Infrastructure.UtilitiesAdaptor.TaskManager objTaskManager;
            string mdbToXlsxUrl = string.Format(userLogin.Configuration.GetValue<string>("ExportFeeSchduleAPIUrl")) + "ExportFeeSchedule";
            string sTMConnectionString;
            int tempFileRowId = 0;
            try
            {
                string sSQL = "SELECT TABLE_ID FROM FEE_TABLES WHERE USER_TABLE_NAME='" + importFeeScheduleModel.FeeScheduleName + "'";
                string feeSchTableId = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sSQL));

                objTaskManager = new Infrastructure.UtilitiesAdaptor.TaskManager(userLogin, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
                ScheduleDetails objSchedule;
                int iTypeId = 0;
                objSchedule = new ScheduleDetails
                {
                    ScheduleState = 1,
                    ScheduleTypeId = 1,
                };

                sTMConnectionString = userLogin.ConnectionStrings.TaskManagerDataSource;
                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE NAME  = 'Import Fee Schedule' ";
                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], userLogin.ClientId);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("LossCodeMapping.NotFound.Task", userLogin.ClientId));
                    }
                }

                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = string.Empty;
                objSchedule.FinalRunDTTM = string.Empty;
                objSchedule.TaskName = "Import Fee Schedule";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;
                objSchedule.Config = "<Task Name=\"ImportFeeSchedule\" cmdline=\"yes\"><Path>ImportFeeSchedule.exe</Path><Args><arg type=\"datasource\" key=\"datasource\">"
                            + userLogin.objRiskmasterDatabase.DataSourceName
                            + "</arg><arg type=\"loginname\" key=\"loginname\">"
                            + userLogin.LoginName
                            + "</arg><arg type=\"tempfilerowid\" key=\"tempfilerowid\">"
                            + Conversion.ConvertObjToStr(tempFileRowId)
                            + "</arg><arg type=\"importfeeSchedule\"  key=\"jobid\">0</arg>"
                            + "<arg type =\"clientid\" key=\"clientid\">"
                            + Conversion.ConvertObjToStr(userLogin.ClientId)
                            + "</arg>"
                            + "<arg type =\"provider\" key=\"provider\">"
                            + importFeeScheduleModel.Provider
                            + "</arg>"
                            + "<arg type =\"feeschedulename\" key=\"feeschedulename\">"
                            + importFeeScheduleModel.FeeScheduleName
                            + "</arg>"
                            + "<arg type =\"feescheduletype\" key=\"feescheduletype\">"
                            + importFeeScheduleModel.FeeScheduleType
                            + "</arg>"
                            + "<arg type =\"uploadstatus\" key=\"uploadstatus\">"
                            + importFeeScheduleModel.UploadStatus
                            + "</arg>"
                            + "<arg type =\"cptrvu\" key=\"cptrvu\">"
                            + importFeeScheduleModel.CptRvu
                            + "</arg>"
                            + "<arg type =\"gpci\" key=\"gpci\">"
                            + importFeeScheduleModel.Gpci
                            + "</arg>"
                            + "<arg type =\"mods\" key=\"mods\">"
                            + importFeeScheduleModel.Mods
                            + "</arg>"
                            + "<arg type =\"isvalidtoken\" key=\"isvalidtoken\">"
                            + Conversion.ConvertObjToStr(isValidToken)
                            + "</arg>"
                            + "<arg type =\"targetdir\" key=\"targetdir\">"
                            + importFeeScheduleModel.TargetDir
                            + "</arg>"
                            + "<arg type =\"mdbtoxlsxurl\" key=\"mdbtoxlsxurl\">"
                            + mdbToXlsxUrl
                            + "</arg>"
                            + "<arg type =\"feeschtableid\" key=\"feeschtableid\">"
                            + feeSchTableId
                            + "</arg>"
                            + "</Args></Task>";

                int iAlreadyScheduledCount = 0;
                Regex regex = new Regex(@"^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$", RegexOptions.IgnoreCase);
                sSql = regex.Match(sTMConnectionString).Success
                    ? $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('{objSchedule.Config}'))"
                    : $"SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('{objSchedule.Config}')";

                iAlreadyScheduledCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(sTMConnectionString, sSql), userLogin.ClientId);

                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return false;
                }

                DateTime date;
                string dateTime = $"{Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).ToShortDateString()} {Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).ToShortTimeString()}";
                date = Convert.ToDateTime(dateTime);
                objSchedule.NextRunDTTM = date.ToString("yyyyMMddHHmmss");
                objSchedule.DayOfMonth = 0;
                string cronExpression = $"0 {date.Minute} {date.Hour} {date.Day} {date.Month} ? {date.Year}";
                objSchedule.CronExpression = cronExpression;
                objSchedule.CronDescription = ExpressionDescriptor.GetDescription(cronExpression);

                objTaskManager.SaveSettings(objSchedule);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("LossCodeMapping.TaskScheduler.Exception", userLogin.ClientId), e);
            }

            return true;
        }

        /// <summary>
        /// GetModifierValueList.
        /// </summary>
        /// <param name="objUserLogin"> objUserLogin.</param>
        /// <param name="brsModifierValuesListResponse"> brsModifierValuesListResponse.</param>
        /// <returns>BrsModifierValuesList.</returns>
        internal static BrsModifierValuesList GetModifierValueList(UserLogin objUserLogin, BrsModifierValuesList brsModifierValuesListResponse)
        {
            for (int i = 0; i < brsModifierValuesListResponse.BrsModifierListRow.Count; i++)
            {
                using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings))
                {
                    Codes codes = new Codes()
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
            for (int i = 0; i < factorListResponse.FactorList.Count; i++)
            {
                Codes codes = new Codes()
                {
                    Id = Conversion.ConvertStrToInteger(factorListResponse.FactorList[i].RowId),
                    Desc = factorListResponse.FactorList[i].ClinicalCategory,
                    ShortCode = factorListResponse.FactorList[i].ClinicalCatCode,
                };
                factorListResponse.FactorList[i].ClinicalCat = codes;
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
            for (int i = 0; i < basicCptCodeListResponse.BrsBasicCptCodeList.Count; i++)
            {
                using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings))
                {
                    Codes codes = new Codes()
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
            XmlDocument p_objXmlOut = new XmlDocument();
            xmlTemplate = InputXMLDocForDelete(rowId);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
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
            XmlDocument p_objXmlOut = new XmlDocument();
            xmlTemplate = InputXMLDocForModifierValueDelete(rowId);
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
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

            SysSettings sysSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, objUserLogin.Configuration, objUserLogin.ConnectionStrings);

            if (!string.IsNullOrEmpty(token))
            {
                string decryptedToken = RMCryptography.DecryptString(token);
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
    }
}
