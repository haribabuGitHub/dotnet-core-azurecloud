// <copyright file="PaymentParameterHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing.Printing;
    using System.Dynamic;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Model;
    using Claims.ResourceAPI.Helpers;
    using Claims.Security;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Helper class for Payment Parameter Setup.
    /// </summary>
    internal class PaymentParameterHelper
    {
        /// <summary>
        /// Loads Payment Parameter Properties.
        /// </summary>
        /// <param name="objPaymentParameter">Payment Parameter instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">AppSetting Configuration.</param>
        /// <param name="connectionStringKeys">ConnectionString List.</param>
        internal void LoadPaymentParameter(PaymentParameter objPaymentParameter, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            UtilitiesHelper objUtilitiesHelper = new UtilitiesHelper();
            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                objPaymentParameter.TransactionTypeCodesList = objUtilitiesHelper.setCodeListInfo(objPaymentParameter.TransactionTypeCodeIds, objCache);
                objPaymentParameter.DistributionTypeList = objUtilitiesHelper.setCodeListInfo(objPaymentParameter.DistributionTypeId, objCache);
            }

            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem;
            dynamic objItem;
            int index = 1;
            int pageId = 576;

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "orgLevel", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "orgLevel_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option2":
                        objItem.value = 1005;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option3":
                        objItem.value = 1006;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option4":
                        objItem.value = 1007;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option5":
                        objItem.value = 1008;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option6":
                        objItem.value = 1009;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option7":
                        objItem.value = 1010;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option8":
                        objItem.value = 1011;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel_option9":
                        objItem.value = 1012;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objPaymentParameter.OrgLevelList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "printCheck", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "printCheck_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "printCheck_option2":
                        objItem.value = 1;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "printCheck_option3":
                        objItem.value = 2;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "printCheck_option4":
                        objItem.value = 3;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "printCheck_option5":
                        objItem.value = 4;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "printCheck_option6":
                        objItem.value = 5;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objPaymentParameter.PrintCheckToFileList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "timeFrame", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "timeFrame_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "timeFrame_option2":
                        objItem.value = 1;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objPaymentParameter.TimeFrameList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "scheduleDay", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "scheduleDay_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "scheduleDay_option2":
                        objItem.value = 1;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "scheduleDay_option3":
                        objItem.value = 2;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "scheduleDay_option4":
                        objItem.value = 3;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            objPaymentParameter.SchedulecheckList = lstItem;
            lstItem = new List<IDictionary<string, object>>();
            resoureItem.Clear();

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "printerList", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "printerList_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    if (printer == objPaymentParameter.PrinterName)
                    {
                        objPaymentParameter.PrinterId = index;
                    }

                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = index;
                    objItem.label = printer;
                    index++;
                    lstItem.Add(objItem);
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Log PrinterList Load Error
            }

            objPaymentParameter.PrinterList = lstItem;
            objPaymentParameter.PrinterPaperBinList = this.LoadPaperBin(objPaymentParameter.PrinterName);

            objPaymentParameter.DupCriteriaList = this.GetDuplicatePaymentCriteriaList(objPaymentParameter.DupCriteria, objPaymentParameter.DuplicateNoOfDays, objUserLogin, configKeys, connectionStringKeys);

            objPaymentParameter.PaymentNotificationList = this.GetPaymentNotificationList(objUserLogin, configKeys, connectionStringKeys);
            objPaymentParameter.ScheduleDayList = this.GetScheduleDayList(objUserLogin, configKeys, connectionStringKeys);
        }

        /// <summary>
        /// PreSave method for PaymentParameter setup.
        /// </summary>
        /// <param name="objPaymentParameter">Payment Parameter instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        internal void PreSavePaymentParameter(PaymentParameter objPaymentParameter, UserLogin objUserLogin)
        {
            objPaymentParameter.TransactionTypeCodeIds = string.Empty;
            foreach (Codes code in objPaymentParameter.TransactionTypeCodesList)
            {
                objPaymentParameter.TransactionTypeCodeIds += code.Id + " ";
            }

            objPaymentParameter.DistributionTypeId = string.Empty;
            foreach (Codes code in objPaymentParameter.DistributionTypeList)
            {
                objPaymentParameter.DistributionTypeId += code.Id + " ";
            }

            string insertQuery = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string countsql = "SELECT MAX(RECORD_ID) from PAY_NOTIFY_USERS";
            int rowCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, countsql), objUserLogin.ClientId);

            if (!ReferenceEquals(objPaymentParameter.PaymentNotificationList, null) && objPaymentParameter.PaymentNotificationList.Count > 0)
            {
                foreach (PaymentNotification objPaymentNotification in objPaymentParameter.PaymentNotificationList)
                {
                    if (objPaymentNotification.PaymentRowId == 0)
                    {
                        insertQuery = string.Format("INSERT INTO PAY_NOTIFY_USERS(RECORD_ID,USER_ID,LINE_OF_BUS_CODE,NOTIFY_TYPE) VALUES({0},{1},{2},{3})", "~RECORD_ID~", "~USER_ID~", "~LINE_OF_BUS_CODE~", "~NOTIFY_TYPE~");
                        dictParams.Add("RECORD_ID", rowCount++);
                        dictParams.Add("USER_ID", objPaymentNotification.UserId);
                        dictParams.Add("LINE_OF_BUS_CODE", objPaymentNotification.LobCode);
                        dictParams.Add("NOTIFY_TYPE", objPaymentNotification.NotifyPeriodId + objPaymentNotification.CriteriaDateId);
                        DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, insertQuery, dictParams);
                    }
                }
            }
        }

        /// <summary>
        /// Add Schedule Date List.
        /// </summary>
        /// <param name="objScheduleDate">ScheduleDate instance.</param>
        /// <param name="objUserLogin">UserLogin instance.</param>
        /// <param name="configKeys">AppSetting Configuration.</param>
        /// <param name="connectionStringKeys">ConnectionString List.</param>
        /// <returns>Saved ScheduleDate instance.</returns>
        internal ScheduleDate AddScheduleDate(ScheduleDate objScheduleDate, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            try
            {
                int iRecCount = 0;
                string sSql = string.Empty;
                Dictionary<string, object> dictParams = new Dictionary<string, object>();

                string sAddedOn = Conversion.ToDbDateTime(System.DateTime.Now);
                string dateFormat = Conversion.GetDateFormatForLanguageCode(objUserLogin.objUser.NlsCode.ToString(), objUserLogin.ClientId, configKeys, connectionStringKeys);
                string sScheduleDate = Conversion.ToDbDateTime(DateTime.ParseExact(objScheduleDate.Date, dateFormat, null));
                string sUpdatedOn = sAddedOn;
                sScheduleDate = sScheduleDate.Substring(0, 8);

                sSql = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";

                int iNextScheduleId = Convert.ToInt32(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql.ToString()));

                if (objScheduleDate.ScheduleId != 0)
                {
                    sSql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID= ~scheduleId~";
                    dictParams.Add("scheduleId", objScheduleDate.ScheduleId);
                }
                else
                {
                    sSql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_DATE= ~scheduleDate~ AND SCHEDULE_DESCRIPTION= ~description~";
                    dictParams.Add("scheduleDate", sScheduleDate);
                    dictParams.Add("description", objScheduleDate.Description);
                }

                iRecCount = Convert.ToInt32(DbFactory.ExecuteScalar(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql.ToString(), dictParams));

                if (iRecCount > 0)
                {
                    dictParams.Clear();
                    sSql = "UPDATE SCHEDULED_DATES SET SCHEDULE_DESCRIPTION= ~description~, SCHEDULE_DATE= ~scheduleDate~, UPDATED_BY_USER= ~userName~, DTTM_RCD_LAST_UPD= ~updatedDate~";
                    dictParams.Add("description", objScheduleDate.Description);
                    dictParams.Add("scheduleDate", sScheduleDate);
                    dictParams.Add("userName", objUserLogin.LoginName);
                    dictParams.Add("updatedDate", sUpdatedOn);

                    if (objScheduleDate.ScheduleId != 0)
                    {
                        sSql = sSql + " WHERE SCHEDULE_ROW_ID= ~scheduleId~";
                        dictParams.Add("scheduleId", objScheduleDate.ScheduleId);
                    }
                    else
                    {
                        sSql = sSql + " WHERE SCHEDULE_DATE= ~scheduleDate~";
                    }

                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }
                else
                {
                    dictParams.Clear();
                    sSql = "INSERT INTO SCHEDULED_DATES(SCHEDULE_ROW_ID,SCHEDULE_DATE,SCHEDULE_DESCRIPTION,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,ADDED_BY_USER,UPDATED_BY_USER) values (~scheduleId~, ~scheduleDate~, ~description~, ~AddedDate~,' ', ~userName~,' ')";
                    dictParams.Add("scheduleId", iNextScheduleId);
                    dictParams.Add("description", objScheduleDate.Description);
                    dictParams.Add("scheduleDate", sScheduleDate);
                    dictParams.Add("userName", objUserLogin.LoginName);
                    dictParams.Add("AddedDate", sAddedOn);

                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                    objScheduleDate.ScheduleId = iNextScheduleId;

                    dictParams.Clear();
                    sSql = "UPDATE GLOSSARY SET NEXT_UNIQUE_ID= ~scheduleId~ WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";
                    dictParams.Add("scheduleId", iNextScheduleId + 1);
                    DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sSql, dictParams);
                }

                return objScheduleDate;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.SaveSchedule.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// Deletes ScheduleDate.
        /// </summary>
        /// <param name="schedueId">schedue Id.</param>
        /// <param name="objUserLogin">UserLogin Instance.</param>
        /// <returns>True if deleted.</returns>
        internal bool DeleteScheduleDate(int schedueId, UserLogin objUserLogin)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                string sql = "DELETE FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID= ~schedueId~";
                dictParams.Add("schedueId", schedueId);
                DbFactory.ExecuteNonQuery(objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams);
                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.DeleteSchedule.Error", objUserLogin.ClientId), p_objEx);
            }
        }

        private List<ScheduleDate> GetScheduleDayList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            DbReader objRdr;
            ScheduleDate objScheduleDate;
            List<ScheduleDate> lstScheduleDate = new List<ScheduleDate>();
            using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM SCHEDULED_DATES"))
            {
                while (objRdr.Read())
                {
                    objScheduleDate = new ScheduleDate();
                    objScheduleDate.ScheduleId = objRdr.GetInt16("SCHEDULE_ROW_ID");
                    objScheduleDate.Date = Conversion.GetUIDate(objRdr.GetString("Schedule_Date"), objUserLogin.objUser.NlsCode.ToString(), objUserLogin.ClientId, configKeys, connectionStringKeys);
                    objScheduleDate.Description = objRdr.GetString("Schedule_Description");
                    lstScheduleDate.Add(objScheduleDate);
                }
            }

            return lstScheduleDate;
        }

        private List<PaymentNotification> GetPaymentNotificationList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            int notifyType = 0;
            string temp = string.Empty;
            DbReader objRdr;
            PaymentNotification objPaymentNotification;
            List<PaymentNotification> lstPaymentNotification = new List<PaymentNotification>();
            Dictionary<int, string> dictNotifyPeriod = new Dictionary<int, string>();
            Dictionary<int, string> dictDateCriteria = new Dictionary<int, string>();
            this.GetPaymentResourceItems(objUserLogin, configKeys, connectionStringKeys, dictNotifyPeriod, dictDateCriteria);

            using (LocalCache objCache = new LocalCache(objUserLogin.objRiskmasterDatabase.ConnectionString, objUserLogin.ClientId, configKeys, connectionStringKeys))
            {
                using (objRdr = DbFactory.GetDbReader(objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT * FROM PAY_NOTIFY_USERS"))
                {
                    while (objRdr.Read())
                    {
                        objPaymentNotification = new PaymentNotification();
                        objPaymentNotification.PaymentRowId = objRdr.GetInt16("RECORD_ID");
                        objPaymentNotification.UserId = objRdr.GetInt16("USER_ID");
                        objPaymentNotification.UserName = objCache.GetSystemLoginName(objRdr.GetInt16("USER_ID"), objUserLogin.DatabaseId, connectionStringKeys.RMXSecurity);
                        objPaymentNotification.LobCode = objRdr.GetInt16("LINE_OF_BUS_CODE");
                        objPaymentNotification.LineOfBusiness = objCache.GetShortCode(objRdr.GetInt16("LINE_OF_BUS_CODE")) + " - " + objCache.GetCodeDesc(objRdr.GetInt16("LINE_OF_BUS_CODE"));
                        notifyType = objRdr.GetInt16("NOTIFY_TYPE");
                        objPaymentNotification.NotifyPeriodId = notifyType % 10;
                        if (dictNotifyPeriod.TryGetValue(notifyType % 10, out temp))
                        {
                            objPaymentNotification.NotifyPeriod = temp;
                        }

                        objPaymentNotification.CriteriaDateId = notifyType / 10 * 10;
                        if (dictDateCriteria.TryGetValue(notifyType / 10 * 10, out temp))
                        {
                            objPaymentNotification.CriteriaDate = temp;
                        }

                        lstPaymentNotification.Add(objPaymentNotification);
                    }
                }
            }

            return lstPaymentNotification;
        }

        private void GetPaymentResourceItems(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, Dictionary<int, string> dictNotifyPeriod, Dictionary<int, string> dictDateCriteria)
        {
            int pageId = 576;
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "notifyPeriod", pageId);
            foreach (var item in resoureItem)
            {
                switch (item.Key)
                {
                    case "notifyPeriod_option1":
                        dictNotifyPeriod.Add(0, item.Key);
                        break;
                    case "notifyPeriod_option2":
                        dictNotifyPeriod.Add(1, item.Key);
                        break;
                    case "notifyPeriod_option3":
                        dictNotifyPeriod.Add(2, item.Key);
                        break;
                    case "notifyPeriod_option4":
                        dictNotifyPeriod.Add(3, item.Key);
                        break;
                    case "notifyPeriod_option5":
                        dictNotifyPeriod.Add(4, item.Key);
                        break;
                    case "notifyPeriod_option6":
                        dictNotifyPeriod.Add(5, item.Key);
                        break;
                    default:
                        break;
                }
            }

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "dateCriteria", pageId);
            foreach (var item in resoureItem)
            {
                switch (item.Key)
                {
                    case "dateCriteria_option1":
                        dictDateCriteria.Add(10, item.Key);
                        break;
                    case "dateCriteria_option2":
                        dictDateCriteria.Add(20, item.Key);
                        break;
                    case "dateCriteria_option3":
                        dictDateCriteria.Add(30, item.Key);
                        break;
                    default:
                        break;
                }
            }
        }

        private List<IDictionary<string, object>> LoadPaperBin(string printerName)
        {
            List<IDictionary<string, object>> lstPaperBin = new List<IDictionary<string, object>>();
            dynamic objItem;
            PrintDocument oPrintDocument = new PrintDocument();

            if (!string.IsNullOrEmpty(printerName))
            {
                oPrintDocument.PrinterSettings.PrinterName = printerName;
                foreach (PaperSource oPaperSource in oPrintDocument.PrinterSettings.PaperSources)
                {
                    objItem = new ExpandoObject() as IDictionary<string, object>;
                    objItem.value = oPaperSource.RawKind;
                    objItem.label = oPaperSource.SourceName;
                    lstPaperBin.Add(objItem);
                }
            }

            return lstPaperBin;
        }

        private List<IDictionary<string, object>> GetDuplicatePaymentCriteriaList(int selectedDupCriteria, int dupNoOfDays, UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> resoureItem = new Dictionary<string, string>();
            dynamic objItem;
            int pageId = 576;

            resoureItem = SqlHelper.GetResourceValues(objUserLogin, configKeys, connectionStringKeys, "dupPaymentCriteria", pageId);
            foreach (var item in resoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "dupPaymentCriteria_option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option2":
                        objItem.value = 1;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = item.Value;
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option3":
                        objItem.value = 2;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option4":
                        objItem.value = 3;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option5":
                        objItem.value = 4;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option6":
                        objItem.value = 5;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = item.Value;
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option7":
                        objItem.value = 6;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = item.Value;
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option8":
                        objItem.value = 7;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option9":
                        objItem.value = 8;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = item.Value;
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option10":
                        objItem.value = 9;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option11":
                        objItem.value = 10;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option12":
                        objItem.value = 11;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option13":
                        objItem.value = 12;
                        if (objItem.value == selectedDupCriteria)
                        {
                            objItem.label = item.Value.Replace("X", dupNoOfDays.ToString());
                        }
                        else
                        {
                            objItem.label = item.Value;
                        }

                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option14":
                        objItem.value = 13;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option15":
                        objItem.value = 14;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "dupPaymentCriteria_option16":
                        objItem.value = 15;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }
    }
}
