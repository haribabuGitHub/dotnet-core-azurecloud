// <copyright file="ExchangeRateSetupHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// ExchangeRateSetupHelper.
    /// </summary>
    public class ExchangeRateSetupHelper : IExchangeRateSetup
    {
        /// <summary>
        /// GetMultiCurrency.
        /// </summary>
        /// <param name="userLogin"> UserLogin.</param>
        /// <param name="objCache"> LocalCache.</param>
        /// <returns>The MultiCurrency.</returns>
        public List<ExchangeRateSetup> GetMultiCurrency(UserLogin userLogin, LocalCache objCache)
        {
            List<ExchangeRateSetup> multicurrency = new List<ExchangeRateSetup>();
            string shortCode = string.Empty;
            string description = string.Empty;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.Append("SELECT CURR_ROW_ID, SOURCE_CURRENCY_CODE, DESTINATION_CURRENCY_CODE, EXCHANGE_RATE FROM CURRENCY_RATE ORDER BY CURR_ROW_ID ASC");
                using (DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString()))
                {
                    while (rd.Read())
                    {
                        ExchangeRateSetup multiCurrency = new ExchangeRateSetup
                        {
                            RowId = rd.GetInt32("CURR_ROW_ID"),
                            SourceCurrencyId = rd.GetInt32("SOURCE_CURRENCY_CODE"),
                        };
                        objCache.GetCodeInfo(rd.GetInt32("SOURCE_CURRENCY_CODE"), ref shortCode, ref description);
                        multiCurrency.SourceCurrency = shortCode + " " + description;

                        multiCurrency.DestinationCurrencyId = rd.GetInt32("DESTINATION_CURRENCY_CODE");
                        objCache.GetCodeInfo(rd.GetInt32("DESTINATION_CURRENCY_CODE"), ref shortCode, ref description);
                        multiCurrency.DestinationCurrency = shortCode + " " + description;

                        multiCurrency.ExchangeRate = Conversion.ConvertObjToStr(rd.GetDouble("EXCHANGE_RATE"));

                        multicurrency.Add(multiCurrency);
                    }
                }

                return multicurrency;
            }
            catch (RMAppException rma_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.GetMultiCurrency.GeneralError", userLogin.ClientId), rma_objEx);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.GetMultiCurrency.GeneralError", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// CreateExchangeRate.
        /// </summary>
        /// <param name="multicurrency"> MultiCurrency.</param>
        /// <param name="userlogin"> UserLogin.</param>
        /// <returns>The MultiCurrency.</returns>
        public ExchangeRateSetup CreateExchangeRate(ExchangeRateSetup multicurrency, UserLogin userlogin)
        {
            this.DuplicateEntryCheck(multicurrency, userlogin);
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                string sQl = "SELECT COUNT(*) FROM CURRENCY_RATE WHERE SOURCE_CURRENCY_CODE = ~sourcecode~ AND DESTINATION_CURRENCY_CODE = ~destinationcode~";
                dictParams.Add("sourcecode", multicurrency.SourceCurrencyId);
                dictParams.Add("destinationcode", multicurrency.DestinationCurrencyId);
                int rowCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(userlogin.objRiskmasterDatabase.ConnectionString, sQl, dictParams), userlogin.ClientId);

                if (rowCount > 0)
                {
                    ApiMessage objApiMessage = new ApiMessage
                    {
                        Message = Globalization.GetString("ExchangeRateAlreadyExist", userlogin.ClientId, userlogin.objUser.NlsCode.ToString()),
                        Type = MessageType.ERROR,
                    };
                    multicurrency.Errors.Add(objApiMessage);
                }
                else
                {
                    dictParams.Clear();
                    sql.Append("INSERT INTO CURRENCY_RATE(CURR_ROW_ID, SOURCE_CURRENCY_CODE, DESTINATION_CURRENCY_CODE, EXCHANGE_RATE, DTTM_RCD_ADDED, ADDED_BY_USER, UPDATED_BY_USER) VALUES (~rowid~,~sourcecode~,~destinationcode~,~exchangerate~,~dttmrcdadded~,~addedbyuser~,~updatedbyuser~)");
                    string username = userlogin.LoginName;
                    string dttmrc = Conversion.ToDbDateTime(DateTime.Now);
                    double displayexchange = Conversion.ConvertObjToDouble(multicurrency.ExchangeRate, userlogin.ClientId);
                    dictParams.Add("rowid", multicurrency.RowId);
                    dictParams.Add("sourcecode", multicurrency.SourceCurrencyId);
                    dictParams.Add("destinationcode", multicurrency.DestinationCurrencyId);
                    dictParams.Add("addedbyuser", username);
                    dictParams.Add("dttmrcdadded", dttmrc);
                    dictParams.Add("updatedbyuser", username);
                    dictParams.Add("exchangerate", displayexchange);
                    DbFactory.ExecuteNonQuery(userlogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                    if (multicurrency.SourceCurrencyId == multicurrency.DestinationCurrencyId)
                    {
                        if (displayexchange == 1)
                        {
                            return multicurrency;
                        }
                        else
                        {
                            ApiMessage objApiMessage = new ApiMessage
                            {
                                Message = Globalization.GetString("ExchangeRateShouldBe'1'ForSameCurrencies", userlogin.ClientId, userlogin.objUser.NlsCode.ToString()),
                                Type = MessageType.ERROR,
                            };
                            multicurrency.Errors.Add(objApiMessage);
                        }
                    }
                }
            }
            catch (RMAppException rma_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.GetMultiCurrency.GeneralError", userlogin.ClientId), rma_objEx);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Save.Err", userlogin.ClientId), p_objEx);
            }

            return multicurrency;
        }

        /// <summary>
        /// UpdateExchangeRate.
        /// </summary>
        /// <param name="rowId">Row Id.</param>
        /// <param name="multicurrency"> MultiCurrency.</param>
        /// <param name="userlogin"> UserLogin.</param>
        /// <returns>The MultiCurrency.</returns>
        public ExchangeRateSetup UpdateExchangeRate(int rowId, ExchangeRateSetup multicurrency, UserLogin userlogin)
        {
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                this.DuplicateExchangeRateEntryCheck(multicurrency, userlogin);
                sql.Append("UPDATE CURRENCY_RATE SET SOURCE_CURRENCY_CODE = ~sourcecode~, DESTINATION_CURRENCY_CODE = ~destinationcode~ ,EXCHANGE_RATE = ~exchangerate~ WHERE CURR_ROW_ID = ~rowid~");

                string username = userlogin.LoginName;
                string dttmrc = Conversion.ToDbDateTime(DateTime.Now);
                double displayexchange = Conversion.ConvertObjToDouble(multicurrency.ExchangeRate, userlogin.ClientId);
                dictParams.Add("rowid", multicurrency.RowId);
                dictParams.Add("sourcecode", multicurrency.SourceCurrencyId);
                dictParams.Add("destinationcode", multicurrency.DestinationCurrencyId);
                dictParams.Add("addedbyuser", username);
                dictParams.Add("dttmrcdadded", dttmrc);
                dictParams.Add("updatedbyuser", username);
                dictParams.Add("exchangerate", displayexchange);
                DbFactory.ExecuteNonQuery(userlogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Save.Err", userlogin.ClientId), p_objEx);
            }

            return multicurrency;
        }

        /// <summary>
        /// DeleteExchangeRate.
        /// </summary>
        /// <param name="rowId"> Row Id.</param>
        /// <param name="userlogin"> UserLogin.</param>
        public void DeleteExchangeRate(int rowId, UserLogin userlogin)
        {
            StringBuilder deleteSqlQuery = new StringBuilder();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                deleteSqlQuery = deleteSqlQuery.Append("DELETE FROM CURRENCY_RATE WHERE CURR_ROW_ID = ~rowid~");
                dictParams.Add("rowid", rowId);
                DbFactory.ExecuteNonQuery(userlogin.objRiskmasterDatabase.ConnectionString, deleteSqlQuery.ToString(), dictParams);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Delete.Err", userlogin.ClientId), p_objEx);
            }
        }

        /// <summary>
        /// DuplicateEntryCheckforUpdation.
        /// </summary>
        /// <param name="multicurrency"> MultiCurrency.</param>
        /// <param name="userLogin"> UserLogin.</param>
        public void DuplicateExchangeRateEntryCheck(ExchangeRateSetup multicurrency, UserLogin userLogin)
        {
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sql.Append("SELECT CURR_ROW_ID, SOURCE_CURRENCY_CODE, DESTINATION_CURRENCY_CODE, EXCHANGE_RATE FROM CURRENCY_RATE WHERE CURR_ROW_ID = ~rowId~ AND SOURCE_CURRENCY_CODE = ~sourcecode~ AND DESTINATION_CURRENCY_CODE = ~destinationcode~ AND EXCHANGE_RATE = ~exchangerate~");
                dictParams.Add("rowId", multicurrency.RowId);
                dictParams.Add("sourcecode", multicurrency.SourceCurrencyId);
                dictParams.Add("destinationcode", multicurrency.DestinationCurrencyId);
                dictParams.Add("exchangerate", multicurrency.ExchangeRate);

                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                if (rd.Read() && (multicurrency.RowId == Conversion.ConvertObjToInt(rd.GetValue("CURR_ROW_ID"), userLogin.ClientId)) && (multicurrency.SourceCurrencyId == Conversion.ConvertObjToInt(rd.GetValue("SOURCE_CURRENCY_CODE"), userLogin.ClientId)) && (multicurrency.DestinationCurrencyId == Conversion.ConvertObjToInt(rd.GetValue("DESTINATION_CURRENCY_CODE"), userLogin.ClientId)))
                {
                    throw new RMAppException(Globalization.GetString("MultiCurrency.Duplicate.Error", userLogin.ClientId));
                }
            }
            catch (RMAppException rma_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Duplicate.Error", userLogin.ClientId), rma_objEx);
            }
        }

        /// <summary>
        /// DuplicateEntryCheckforCreation.
        /// </summary>
        /// <param name="multicurrency"> MultiCurrency.</param>
        /// <param name="userLogin"> UserLogin.</param>
        public void DuplicateEntryCheck(ExchangeRateSetup multicurrency, UserLogin userLogin)
        {
            StringBuilder sql = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sql.Append("SELECT CURR_ROW_ID, SOURCE_CURRENCY_CODE, DESTINATION_CURRENCY_CODE, EXCHANGE_RATE FROM CURRENCY_RATE WHERE CURR_ROW_ID = ~rowId~");
                dictParams.Add("rowId", multicurrency.RowId);
                dictParams.Add("sourcecode", multicurrency.SourceCurrencyId);
                dictParams.Add("destinationcode", multicurrency.DestinationCurrencyId);
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                if (rd.Read() && (multicurrency.RowId != Conversion.ConvertObjToInt(rd.GetValue("CURR_ROW_ID"), userLogin.ClientId)))
                {
                    throw new RMAppException(Globalization.GetString("MultiCurrency.Duplicate.Error", userLogin.ClientId));
                }
            }
            catch (RMAppException rma_objEx)
            {
                throw new RMAppException(Globalization.GetString("MultiCurrency.Duplicate.Error", userLogin.ClientId), rma_objEx);
            }
        }
    }
}