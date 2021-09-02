// <copyright file="FLMaxRateHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models;

    /// <summary>
    /// FLMaxRateSetupHelper.
    /// </summary>
    public class FLMaxRateHelper : IFLMaxRate
    {
        /// <summary>Creates the maximum rate.</summary>
        /// <param name="fLMaxRate">The  maximum rate object.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>
        ///   Newly created MaxRate object.
        /// </returns>
        public FLMaxRate CreateMaxRate(FLMaxRate fLMaxRate, UserLogin userLogin)
        {
            this.SameYearCheck(fLMaxRate, userLogin);
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                fLMaxRate.Id = Claims.Common.Utilities.GetNextUID(userLogin.objRiskmasterDatabase.ConnectionString, "WC_MAX_RATE_CALC", userLogin.ClientId);
                sqlQuery.Append("INSERT INTO WC_MAX_RATE_CALC(MAX_WC_RATE_ID, MAX_YEAR_TEXT, MAX_RATE_AMT) VALUES" +
                    "(~rate_id~,~year~, ~rate~)");

                double maxRate = Conversion.ConvertObjToDouble(fLMaxRate.MaxRateText, userLogin.ClientId);

                dictParams.Add("rate_id", fLMaxRate.Id);
                dictParams.Add("year", fLMaxRate.Year);
                dictParams.Add("rate", maxRate);

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRateAdaptor.Save.Error", userLogin.ClientId), p_objEx);
            }

            return fLMaxRate;
        }

        /// <summary>Deletes the maximum rate.</summary>
        /// <param name="MaxRateId">The maximum rate identifier.</param>
        /// <param name="userLogin">The user login.</param>
        public void DeleteMaxRate(int MaxRateId, UserLogin userLogin)
        {
            StringBuilder deleteSqlQuery = new StringBuilder();
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            try
            {
                deleteSqlQuery = deleteSqlQuery.Append("DELETE FROM WC_MAX_RATE_CALC WHERE MAX_WC_RATE_ID = ~rate_id~");
                dictParams.Add("rate_id", MaxRateId);
                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, deleteSqlQuery.ToString(), dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRateAdaptor.Delete.Error", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>Gets the maximum rate.</summary>
        /// <param name="userLogin">The user login.</param>
        /// <returns>MaxRate List.</returns>
        public List<FLMaxRate> GetMaxRates(UserLogin userLogin)
        {
            List<FLMaxRate> maxRateList = null;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.Append("SELECT MAX_WC_RATE_ID, MAX_YEAR_TEXT, MAX_RATE_AMT FROM WC_MAX_RATE_CALC");
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString());
                maxRateList = new List<FLMaxRate>();
                while (rd.Read())
                {
                    FLMaxRate fLMaxRateSetup = new FLMaxRate
                    {
                        Id = rd.GetInt("MAX_WC_RATE_ID"),
                        Year = rd.GetString("MAX_YEAR_TEXT"),
                        MaxRateText = Conversion.ConvertObjToStr(Math.Round(rd.GetDouble("MAX_RATE_AMT"), 4)),
                    };
                    maxRateList.Add(fLMaxRateSetup);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRateSetupAdaptor.Get.Error", userLogin.ClientId), p_objEx);
            }

            return maxRateList;
        }

        /// <summary>
        /// Gets the maximum rate.
        /// </summary>
        /// <param name="MaxRateId">The maximum rate identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns>Max Rate object.</returns>
        /// <exception cref="RMAppException">FLMaxRate.Save.Error.
        /// </exception>
        public FLMaxRate GetMaxRate(int MaxRateId, UserLogin userLogin)
        {
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            FLMaxRate fLMaxRateSetup = new FLMaxRate();

            try
            {
                sqlQuery.Append("SELECT MAX_WC_RATE_ID, MAX_YEAR_TEXT, MAX_RATE_AMT FROM WC_MAX_RATE_CALC WHERE MAX_WC_RATE_ID = ~rateid~");
                dictParams.Add("rateid", MaxRateId);
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
                if (rd.Read())
                {
                    fLMaxRateSetup.Id = rd.GetInt("MAX_WC_RATE_ID");
                    fLMaxRateSetup.Year = rd.GetString("MAX_YEAR_TEXT");
                    fLMaxRateSetup.MaxRateText = Conversion.ConvertObjToStr(Math.Round(rd.GetDouble("MAX_RATE_AMT"), 4));
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRate.Save.Error", userLogin.ClientId), p_objEx);
            }

            return fLMaxRateSetup;
        }

        /// <summary>Checks foe same year.</summary>
        /// <param name="fLMaxRate">The maximum rate object.</param>
        /// <param name="userLogin">The user login.</param>
        /// <exception cref="RMAppException">FLMaxRate.Same.Year.Error.</exception>
        public void SameYearCheck(FLMaxRate fLMaxRate, UserLogin userLogin)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                sql.Append("SELECT MAX_WC_RATE_ID, MAX_YEAR_TEXT, MAX_RATE_AMT FROM WC_MAX_RATE_CALC WHERE MAX_YEAR_TEXT = ~year~");
                dictParams.Add("year", fLMaxRate.Year);
                using DbReader rd = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams);
                if (rd.Read() && fLMaxRate.Id != Conversion.ConvertObjToInt(rd.GetValue("MAX_WC_RATE_ID"), userLogin.ClientId))
                {
                    throw new RMAppException(Globalization.GetString("FLMaxRate.Same.Year.Error", userLogin.ClientId));
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRateAdaptor.Save.Error", userLogin.ClientId), p_objEx);
            }
        }

        /// <summary>Updates the maximum rate.</summary>
        /// <param name="MaxRateId">The maximum rate.</param>
        /// <param name="fLMaxRate">The maximum rate object.</param>
        /// <param name="userLogin">The user login.</param>
        /// <returns> Updated  maximum rate object.</returns>
        public FLMaxRate UpdateMaxRate(int MaxRateId, FLMaxRate fLMaxRate, UserLogin userLogin)
        {
            fLMaxRate.Id = MaxRateId;
            this.SameYearCheck(fLMaxRate, userLogin);
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sqlQuery.Append("UPDATE WC_MAX_RATE_CALC SET MAX_WC_RATE_ID = ~rate_id~, MAX_YEAR_TEXT = ~year~, MAX_RATE_AMT = ~rate~ " +
                "WHERE MAX_WC_RATE_ID = ~rate_id~");

                double maxRate = Conversion.ConvertObjToDouble(fLMaxRate.MaxRateText, userLogin.ClientId);

                dictParams.Add("rate_id", MaxRateId);
                dictParams.Add("year", fLMaxRate.Year);
                dictParams.Add("rate", maxRate);

                DbFactory.ExecuteNonQuery(userLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("FLMaxRateAdaptor.Save.Error", userLogin.ClientId), p_objEx);
            }

            return fLMaxRate;
        }
    }
}