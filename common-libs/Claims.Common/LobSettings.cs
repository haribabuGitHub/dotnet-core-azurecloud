using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using System.Collections;
using System.Data;
using System.Text;

namespace Claims.Settings
{
	/// <summary>SYS_PARMS_LOB settings</summary>
	///<remarks>Collection consists of one LobSettings object for each line of business in SYS_PARMS_LOB.</remarks>
	public class ColLobSettings : IEnumerable
	{
		private DataTable m_DataTable = null; 
		protected Hashtable m_col = null;
		/// <summary>The connection string used by the database layer for connection with the database.</summary>
		private readonly string m_sConnectString;
		private readonly int m_iClientId = 0;

		/// <summary>This constructor creates enumerable collection of all LOB settings in SYS_PARMS_LOB</summary>
		/// <value></value>
		/// <remarks>Key for each entry in collection is the LOB.</remarks>
		/// <example>ColLobSettings oCol = new ColLobSettings(connectionString);</example>
		public ColLobSettings(string p_sConnectString, int p_iClientId)
		{
			m_sConnectString = p_sConnectString;
			m_iClientId = p_iClientId;
			if (m_col == null)
				LoadSettings();

		}

		/// <summary>Returns a single LobSettings object.  The object contains the settings for a line of business.</summary>
		/// <value>LobSettings object</value>
		/// <remarks>Key is LOB</remarks>
		/// <example>LobSettings oLob = (LobSettings)oCol[241];</example>
		public LobSettings this[int Lob]
		{
			get { return m_col[Lob] as LobSettings; }
			set
			{
				if (!m_col.ContainsKey(Lob))
					m_col.Add(Lob, value);
				else
					m_col[Lob] = value;
			}
		}
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (m_col != null)
				return ((IEnumerable)m_col.Values).GetEnumerator();
			return null;
		}

		/// <summary>Add a new LobSettings object to the collection of LOB settings</summary>
		/// <value></value>
		/// <remarks></remarks>
		/// <example></example>
		public void Add(LobSettings p_oLob)
		{
			p_oLob.IsNew = true;
			int iKey = 0;
			while (m_col.ContainsKey(iKey))
			{
				iKey++;
			}
			m_col.Add(iKey, p_oLob);
		}

		/// <summary>Save changes in LOB settings to SYS_PARMS_LOB</summary>
		/// <returns>True if saving is successful.</returns>
		public bool SaveSettings()
		{
			DbWriter writer = null;
            DbConnection objConn = null;
            foreach (LobSettings oLob in this)
            {
                if (oLob.DataChanged)
                {
                    if (oLob.LineOfBusCode == 0)
                        throw new DataModelException(Globalization.GetString("ColLobSettings.SaveSettings.LOBMissing", m_iClientId));
                    try
                    {
                        DbTransaction objTrans;
                        if (objConn == null)
                        {
                            objConn = DbFactory.GetDbConnection(this.m_sConnectString);
                            objConn.Open();
                            objTrans = objConn.BeginTransaction();
                            writer = DbFactory.GetDbWriter(objConn);
                        }
                        else
                        {
                            objTrans = objConn.BeginTransaction();
                            writer.Reset(true);   //keep connection open
                        }

                        writer.Tables.Add("SYS_PARMS_LOB");
                        AddWhereClausetoWriter(writer, oLob);

                        writer.Fields.Add("LINE_OF_BUS_CODE", oLob.LineOfBusCode);
                        writer.Fields.Add("CLM_ACC_LMT_FLAG", Convert.ToInt16(oLob.ClmAccLmtFlag));
                        writer.Fields.Add("DUPLICATE_FLAG", Convert.ToInt16(oLob.DuplicateFlag));
                        writer.Fields.Add("INC_YEAR_FLAG", Convert.ToInt16(oLob.IncYearFlag));
                        writer.Fields.Add("INSUF_FUNDS_FLAG", Convert.ToInt16(oLob.InsufFundsFlag));
                        writer.Fields.Add("ENABLE_DIARY_FLAG", Convert.ToInt16(oLob.EnableDiaryFlag));
                        writer.Fields.Add("DIARY_FLAG_FOR_AUTO_CHECKS", Convert.ToInt16(oLob.DiaryFlagForAutoChecks));
                        writer.Fields.Add("USE_AUTOCHK_RESERVE_FLAG", Convert.ToInt16(oLob.InsufFundsAutoFlag));
                        writer.Fields.Add("PAY_DET_LMT_FLAG", Convert.ToInt16(oLob.PayDetLmtFlag));
                        writer.Fields.Add("PAY_LMT_FLAG", Convert.ToInt16(oLob.PayLmtFlag));
                        writer.Fields.Add("PRT_CHK_LMT_FLAG", Convert.ToInt16(oLob.PrtChkLmtFlag));
                        writer.Fields.Add("PRT_CHK_LMT_USR_FLAG", Convert.ToInt16(oLob.PrtChkLmtUsrFlag));
                        writer.Fields.Add("RES_LMT_FLAG", Convert.ToInt16(oLob.ResLmtFlag));
                        writer.Fields.Add("CLM_INC_LMT_FLAG", Convert.ToInt16(oLob.ClaimIncLmtFlag));
                        writer.Fields.Add("RSV_ADJ_TYPE", oLob.RsvAdjType);
                        writer.Fields.Add("ADJ_RSV_PERCENT", oLob.RsvAdjPercent);
                        writer.Fields.Add("ALLOCATION_FUNDSAUTO", oLob.AllocateAutoChecks);
                        writer.Fields.Add("DISPLAY_ALLOCATION", oLob.DisplayAllocation);
                        writer.Fields.Add("USE_LIMIT_TRACKING", oLob.UseLimitTracking);
                        writer.Fields.Add("USE_MULTIPLE_CLASSES", oLob.UseMultipleDisabilityClases);
                        writer.Fields.Add("ADJ_RSV", Convert.ToInt16(oLob.AdjRsv));
                        writer.Fields.Add("COLL_IN_RSV_BAL", Convert.ToInt16(oLob.CollInRsvBal));
                        writer.Fields.Add("PER_RSV_COLL_IN_RSV_BAL", Convert.ToInt16(oLob.PerRsvCollInRsvBal));
                        writer.Fields.Add("PER_RSV_COLL_IN_INCR_BAL", Convert.ToInt16(oLob.PerRsvCollInIncurred));
                        writer.Fields.Add("COLL_IN_INCUR_BAL", Convert.ToInt16(oLob.CollInIncurred));
                        writer.Fields.Add("BAL_TO_ZERO", Convert.ToInt16(oLob.BalToZero));
                        writer.Fields.Add("NEG_BAL_TO_ZERO", Convert.ToInt16(oLob.NegBalToZero));
                        writer.Fields.Add("EVENT_TRIGGER", Convert.ToInt16(oLob.EventTrigger));
                        writer.Fields.Add("INC_CLM_TYPE_FLAG", Convert.ToInt16(oLob.IncClmTypeFlag));
                        writer.Fields.Add("INC_LOB_CODE_FLAG", Convert.ToInt16(oLob.IncLobCodeFlag));
                        writer.Fields.Add("INC_ORG_FLAG", Convert.ToInt16(oLob.IncOrgFlag));
                        writer.Fields.Add("ORG_TABLE_ID", oLob.OrgTableId);
                        writer.Fields.Add("DURATION_CODE", oLob.DurationCode);
                        writer.Fields.Add("EST_NUM_OF_CLAIMS", oLob.EstNumOfClaims);
                        writer.Fields.Add("DUP_PAY_CRITERIA", oLob.DupPayCriteria);
                        writer.Fields.Add("DUP_NUM_DAYS", oLob.DupNumDays);
                        writer.Fields.Add("PER_CL_LMT_FLAG", oLob.PerClaimLmtFlag);
                        AddFieldToWriter(writer, oLob);
                        writer.Fields.Add("ADJUST_FUNDS_FLAG", Convert.ToInt16(oLob.AdjFundsFlag));
                        writer.Fields.Add("CAPTION_LEVEL", oLob.CaptionLevel);
                        writer.Fields.Add("NONEG_RES_ADJ_FLAG", oLob.NoNegResAdjFlag);
                        writer.Fields.Add("RESTRICT_COLL_PER_RSV_TYPE", Convert.ToInt32(oLob.PreventCollectionPerReserve));
                        writer.Fields.Add("RESTRICT_COLL_ALL_RSV_TYPE", Convert.ToInt32(oLob.PreventCollectionAllReserve));
                        writer.Fields.Add("ADD_RCV_RSV_TO_BAL_AMT", Convert.ToInt16(oLob.AddRecoveryReservetoTotalBalanceAmount));
                        writer.Fields.Add("ADD_RCV_RSV_TO_INC_AMT", Convert.ToInt16(oLob.AddRecoveryReservetoTotalIncurredAmount));
                        writer.Fields.Add("RES_BY_CLM_TYPE", Convert.ToInt16(oLob.ResByClmType));
                        AddAdjustResPerClaimsTowriter(writer, oLob);
                        writer.Fields.Add("USE_ADJTEXT", Convert.ToInt16(oLob.UseAdjText));
                        writer.Execute(objTrans);
                        SaveLobReserveSettings(writer, oLob, objTrans);
                        SaveAdjustReservePerClaim(writer, oLob, objTrans);
                        objTrans.Commit();
                        oLob.DataChanged = false;
                    }
                    catch (Exception e)
                    {
                        throw new DataModelException(Globalization.GetString("ColLobSettings.SaveSettings.DataError", m_iClientId), e);
                    }
                }
            }

            return true;
		}

        private static void AddWhereClausetoWriter(DbWriter writer, LobSettings oLob)
        {
            if (!oLob.IsNew)
                writer.Where.Add("LINE_OF_BUS_CODE=" + oLob.LineOfBusCode);
        }

        private void AddAdjustResPerClaimsTowriter(DbWriter writer, LobSettings oLob)
        {
            DataRow[] rows = m_DataTable.Select("ColumnName='ADJ_RSV_CLAIM'");
            if (rows.GetLength(0) == 1)
            {
                writer.Fields.Add("ADJ_RSV_CLAIM", Convert.ToInt16(oLob.AdjRsvPerClaim));
            }
        }

        private void AddFieldToWriter(DbWriter writer, LobSettings oLob)
        {
            DataRow[] rows = m_DataTable.Select("ColumnName='USE_FISCAL_YEAR'");
            if (rows.GetLength(0) == 1)
            {
                writer.Fields.Add("USE_FISCAL_YEAR", Convert.ToInt16(oLob.UseFiscalYear));
            }
        }

        private static void SaveLobReserveSettings(DbWriter writer, LobSettings oLob, DbTransaction objTrans)
        {
            foreach (LobSettings.CReserve oReserve in oLob.Reserves)
            {
                if (oReserve.DataChanged)
                {
                    string sTable = GetReserveTableName(oReserve);
                    writer.Reset(true);
                    writer.Tables.Add(sTable);
                    if (!oReserve.IsNew)
                    {
                        writer.Where.Add("LINE_OF_BUS_CODE=" + oLob.LineOfBusCode);
                        writer.Where.Add("RESERVE_TYPE_CODE=" + oReserve.ReserveTypeCode);
                        if (sTable == "SYS_CLM_TYPE_RES")
                            writer.Where.Add("CLAIM_TYPE_CODE=" + oReserve.ClaimTypeCode);
                    }
                    writer.Fields.Add("LINE_OF_BUS_CODE", Convert.ToInt32(oLob.LineOfBusCode));
                    writer.Fields.Add("RESERVE_TYPE_CODE", Convert.ToInt32(oReserve.ReserveTypeCode));
                    if (sTable == "SYS_CLM_TYPE_RES")
                        writer.Fields.Add("CLAIM_TYPE_CODE", Convert.ToInt32(oReserve.ClaimTypeCode));
                    writer.Execute(objTrans);
                }
            }
        }

        private static void SaveAdjustReservePerClaim(DbWriter writer, LobSettings oLob, DbTransaction objTrans)
        {
            if (oLob.AdjRsvPerClaim)
            {
                foreach (LobSettings.CReserve oReserve in oLob.AdjNegResTypesPerRsv)
                {
                    if (oReserve.DataChanged)
                    {
                        writer.Reset(true);
                        writer.Tables.Add("SYS_RES_AUTOADJ");
                        if (!oReserve.IsNew)
                        {
                            writer.Where.Add("LINE_OF_BUS_CODE=" + oLob.LineOfBusCode);
                            writer.Where.Add("RES_TYPE_CODE=" + oReserve.ReserveTypeCode);
                        }
                        writer.Fields.Add("LINE_OF_BUS_CODE", Convert.ToInt32(oLob.LineOfBusCode));
                        writer.Fields.Add("RES_TYPE_CODE", Convert.ToInt32(oReserve.ReserveTypeCode));
                        writer.Execute(objTrans);
                    }
                }
            }
        }

        private static string GetReserveTableName(LobSettings.CReserve oReserve)
        {
            string sTable;
            if (oReserve.TableName.Length <= 0 && oReserve.ClaimTypeCode == 0)
                sTable = "SYS_LOB_RESERVES";
            else if (oReserve.TableName.Length <= 0 && oReserve.ClaimTypeCode != 0)
                sTable = "SYS_CLM_TYPE_RES";
            else
                sTable = oReserve.TableName;
            return sTable;
        }

        /// <summary>Load LOB settings from SYS_PARMS_LOB</summary>
        /// <returns>True if loading is successful.</returns>
        internal bool LoadSettings()
		{
			m_col = new Hashtable();
            StringBuilder sbLOBs = new StringBuilder();
			StringBuilder sbResByClmTypeLOBs = new StringBuilder();
			StringBuilder sbAdjRsvPerClaimLOBs = new StringBuilder();

			try
			{
				using (DbReader rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT * FROM SYS_PARMS_LOB"))
				{
					m_DataTable = rdr.GetSchemaTable();
					while (rdr.Read())
                    {
                        LobSettings oLob = new LobSettings();
                        string sLOB = rdr.GetInt32("LINE_OF_BUS_CODE").ToString();
                        if (sbLOBs.Length > 0)
                        {
                            sbLOBs.Append(',');
                        }

                        sbLOBs.Append(sLOB);

                        oLob.LineOfBusCode = rdr.GetInt32("LINE_OF_BUS_CODE");
                        oLob.ClmAccLmtFlag = Convert.ToBoolean(rdr.GetInt16("CLM_ACC_LMT_FLAG"));
                        oLob.ClmAccLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("CLM_ACC_LMT_USR_FLAG"));
                        oLob.DuplicateFlag = Convert.ToBoolean(rdr.GetInt16("DUPLICATE_FLAG"));
                        oLob.IncYearFlag = Convert.ToBoolean(rdr.GetInt16("INC_YEAR_FLAG"));
                        oLob.InsufFundsFlag = Convert.ToBoolean(rdr.GetInt16("INSUF_FUNDS_FLAG"));
                        oLob.EnableDiaryFlag = Convert.ToBoolean(rdr.GetInt16("ENABLE_DIARY_FLAG"));
                        oLob.DiaryFlagForAutoChecks = Convert.ToBoolean(rdr.GetInt16("DIARY_FLAG_FOR_AUTO_CHECKS"));
                        oLob.InsufFundsAutoFlag = Convert.ToBoolean(rdr.GetInt16("USE_AUTOCHK_RESERVE_FLAG"));
                        oLob.PayDetLmtFlag = Convert.ToBoolean(rdr.GetInt16("PAY_DET_LMT_FLAG"));
                        oLob.PayLmtFlag = Convert.ToBoolean(rdr.GetInt16("PAY_LMT_FLAG"));
                        oLob.RestrictUnSpecifiedUserForPaymentLimit = Convert.ToBoolean(rdr.GetInt16("PAY_LMT_USR_FLAG"));
                        oLob.RestrictUnSpecifiedUserForPayDetLimit = Convert.ToBoolean(rdr.GetInt16("PAY_DET_LMT_USR_FLAG"));
                        oLob.RestrictUnSpecifiedUserForPerClmPayLimit = Convert.ToBoolean(rdr.GetInt16("PER_CL_LMT_USR_FLAG"));
                        oLob.RestrictUnSpecifiedUserForPerClmPerPolPayLimit = Convert.ToBoolean(rdr.GetInt16("POL_LMT_USR_FLAG"));
                        oLob.RestrictUnSpecifiedUserForPerClmPerCovPayLimit = Convert.ToBoolean(rdr.GetInt16("POL_COV_LMT_USR_FLAG"));
                        oLob.PerClmPerPolPayLimit = Convert.ToBoolean(rdr.GetInt16("POL_LMT_FLAG"));
                        oLob.PerClmPerCovPayLimit = Convert.ToBoolean(rdr.GetInt16("POL_COV_LMT_FLAG"));
                        oLob.RestrictUnSpecifiedUserForResLimit = Convert.ToBoolean(rdr.GetInt16("RES_LMT_USR_FLAG"));
                        oLob.PrtChkLmtFlag = Convert.ToBoolean(rdr.GetInt16("PRT_CHK_LMT_FLAG"));
                        oLob.PrtChkLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("PRT_CHK_LMT_USR_FLAG"));
                        oLob.ResLmtFlag = Convert.ToBoolean(rdr.GetInt16("RES_LMT_FLAG"));
                        oLob.PayDetLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("PAY_DET_LMT_USR_FLAG"));
                        oLob.PayLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("PAY_LMT_USR_FLAG"));
                        oLob.ResLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("RES_LMT_USR_FLAG"));
                        oLob.ClaimIncLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("CLM_INC_LMT_USR_FLAG"));
                        oLob.PerClaimLmtUsrFlag = Convert.ToBoolean(rdr.GetInt16("PER_CL_LMT_USR_FLAG"));
                        oLob.ClaimIncLmtFlag = Convert.ToBoolean(rdr.GetInt16("CLM_INC_LMT_FLAG"));
                        oLob.RsvAdjType = rdr.GetInt32("RSV_ADJ_TYPE");
                        oLob.RsvAdjPercent = rdr.GetDouble("ADJ_RSV_PERCENT");
                        oLob.AllocateAutoChecks = Convert.ToBoolean(rdr.GetInt16("ALLOCATION_FUNDSAUTO"));
                        oLob.DisplayAllocation = Convert.ToBoolean(rdr.GetInt16("DISPLAY_ALLOCATION"));
                        oLob.AdjRsv = Convert.ToBoolean(rdr.GetInt16("ADJ_RSV"));
                        oLob.CollInRsvBal = Convert.ToBoolean(rdr.GetInt16("COLL_IN_RSV_BAL"));
                        oLob.CollInIncurred = Convert.ToBoolean(rdr.GetInt16("COLL_IN_INCUR_BAL"));
                        oLob.PerRsvCollInRsvBal = Convert.ToBoolean(rdr.GetInt16("PER_RSV_COLL_IN_RSV_BAL"));
                        oLob.PerRsvCollInIncurred = Convert.ToBoolean(rdr.GetInt16("PER_RSV_COLL_IN_INCR_BAL"));
                        oLob.UseLimitTracking = Convert.ToBoolean(rdr.GetInt16("USE_LIMIT_TRACKING"));
                        oLob.UseMultipleDisabilityClases = Convert.ToBoolean(rdr.GetInt16("USE_MULTIPLE_CLASSES"));
                        oLob.BalToZero = Convert.ToBoolean(rdr.GetInt16("BAL_TO_ZERO"));
                        oLob.NegBalToZero = Convert.ToBoolean(rdr.GetInt16("NEG_BAL_TO_ZERO"));
                        oLob.EventTrigger = Convert.ToBoolean(rdr.GetInt16("EVENT_TRIGGER"));
                        oLob.IncClmTypeFlag = Convert.ToBoolean(rdr.GetInt16("INC_CLM_TYPE_FLAG"));
                        oLob.IncLobCodeFlag = Convert.ToBoolean(rdr.GetInt16("INC_LOB_CODE_FLAG"));
                        oLob.IncOrgFlag = Convert.ToBoolean(rdr.GetInt16("INC_ORG_FLAG"));
                        oLob.OrgTableId = rdr.GetInt32("ORG_TABLE_ID");
                        oLob.DurationCode = rdr.GetInt32("DURATION_CODE");
                        oLob.EstNumOfClaims = rdr.GetInt32("EST_NUM_OF_CLAIMS");
                        oLob.PerClaimLmtFlag = Convert.ToBoolean(rdr.GetInt16("PER_CL_LMT_FLAG"));
                        oLob.DupPayCriteria = rdr.GetInt32("DUP_PAY_CRITERIA");
                        oLob.DupNumDays = rdr.GetInt32("DUP_NUM_DAYS");
                        GetLobSettings(rdr, oLob);
                        oLob.CaptionLevel = rdr.GetInt32("CAPTION_LEVEL");
                        oLob.NoNegResAdjFlag = rdr.GetInt32("NONEG_RES_ADJ_FLAG");
                        oLob.PreventCollectionPerReserve = rdr.GetInt32("RESTRICT_COLL_PER_RSV_TYPE");
                        oLob.PreventCollectionAllReserve = rdr.GetInt32("RESTRICT_COLL_ALL_RSV_TYPE");
                        oLob.AddRecoveryReservetoTotalBalanceAmount = rdr.GetInt16("ADD_RCV_RSV_TO_BAL_AMT");
                        oLob.AddRecoveryReservetoTotalIncurredAmount = rdr.GetInt16("ADD_RCV_RSV_TO_INC_AMT");
                        oLob.ResByClmType = Convert.ToBoolean(rdr.GetInt16("RES_BY_CLM_TYPE"));
                        AppendReserveByclaimType(sbResByClmTypeLOBs, oLob, sLOB);
                        oLob.UseAdjText = Convert.ToBoolean(rdr.GetInt16("USE_ADJTEXT"));
                        oLob.ClmProgressNotesFlag = rdr.GetInt32("USE_CLAIM_PROGRESS_NOTES");
                        oLob.ClmCommentsFlag = rdr.GetInt32("USE_CLAIM_COMMENTS");
                        oLob.ClmISOSubmissionFlag = rdr.GetInt32("USE_ISO_SUBMISSION");
                        oLob.DeceasedPartyValidation = rdr.GetBoolean("DECEASED_PARTY_VALIDATION");
                        oLob.UseAWD = rdr.GetBoolean("USE_AWD");
                        oLob.ApplyDedToPaymentsFlag = rdr.GetInt32("ALLOW_TO_APPLY_DED");
                        oLob.DedRecTransType = rdr.GetInt32("DED_REC_TRANS_TYPE");
                        oLob.DedRecReserveType = rdr.GetInt32("DED_REC_RESERVE_TYPE");
                        oLob.DimPercentNum = rdr.GetDouble("DIM_PERCENT_PERYR_NUM");
                        oLob.PrvntPrntZeroChecks = rdr.GetBoolean("PREVENT_ZEROCHECK_FLAG");
                        oLob.SharedAggDedFlag = rdr.GetInt32("SHARED_AGG_DED_TP_FLAG");
                        oLob.DimnishingFlag = rdr.GetInt32("DIM_DED_FP_FLAG");
                        oLob.EnableDistributionDedAmtOnVoid = rdr.GetInt32("DIS_DED_AMT_SUB_PMT_TP_FLAG");
                        oLob.DedRecoveryIdentifierChar = rdr.GetString("DED_RECOVERY_IDENTIFIER_CHAR");
                        oLob.ManualDedRecoveryIdentifierChar = rdr.GetString("MAN_DED_RECOVERY_IDENTIFIER");
                        oLob.NoWeeksPerMonth = rdr.GetDouble("NO_WEEKS_PER_MONTH");
                        GetAdjustReservePerClaimType(sbAdjRsvPerClaimLOBs, rdr, oLob, sLOB);

                        oLob.UseEnhPolFlag = rdr.GetInt32("USE_ENH_POL_FLAG");
                        oLob.UseReserveWorkSheet = Convert.ToBoolean(rdr.GetInt32("USE_RSV_WK"));
                        oLob.IsPolicyFilter = Convert.ToBoolean(rdr.GetInt16("IS_POLICY_FILTER"));
                        oLob.DisableFromDateValidation = rdr.GetInt32("DIS_PAY_DATE_VALIDATION");
                        oLob.DataChanged = false;
                        m_col.Add(rdr.GetInt32("LINE_OF_BUS_CODE"), oLob);
                    }
                }

				using (DbReader rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT LINE_OF_BUS_CODE, RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE IN (" + sbLOBs.ToString() + ")"))
				{
					while (rdr.Read())
					{
                        LobSettings.CReserve oReserve = new LobSettings.CReserve
                        {
                            ReserveTypeCode = rdr.GetInt32("RESERVE_TYPE_CODE"),
                            ClaimTypeCode = 0,
                            TableName = "RESERVE_TYPE_CODE",
                            DataChanged = false,
                        };

                        int iLOB = rdr.GetInt32("LINE_OF_BUS_CODE");
						this[iLOB].Reserves.AddExisting(oReserve);
					}
				}

				if (sbResByClmTypeLOBs.Length > 0)
				{

                    using DbReader rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT RESERVE_TYPE_CODE, CLAIM_TYPE_CODE,LINE_OF_BUS_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE IN (" + sbResByClmTypeLOBs.ToString() + ")");
                    while (rdr.Read())
                    {
                        LobSettings.CReserve oReserve = new LobSettings.CReserve
                        {
                            ReserveTypeCode = rdr.GetInt32("RESERVE_TYPE_CODE"),
                            ClaimTypeCode = rdr.GetInt32("CLAIM_TYPE_CODE"),
                            DataChanged = false,
                            TableName = "SYS_CLM_TYPE_RES",
                        };
                        int iLOB = rdr.GetInt32("LINE_OF_BUS_CODE");
                        this[iLOB].Reserves.AddExisting(oReserve);
                    }
                }

				if (sbAdjRsvPerClaimLOBs.Length > 0)
				{

                    using DbReader rdr = DbFactory.GetDbReader(m_sConnectString, "SELECT RES_TYPE_CODE,LINE_OF_BUS_CODE FROM SYS_RES_AUTOADJ WHERE LINE_OF_BUS_CODE IN (" + sbAdjRsvPerClaimLOBs.ToString() + ")");
                    while (rdr.Read())
                    {
                        LobSettings.CReserve oReserve = new LobSettings.CReserve
                        {
                            ReserveTypeCode = rdr.GetInt32("RES_TYPE_CODE"),
                            ClaimTypeCode = 0,
                            DataChanged = false,
                            TableName = "SYS_RES_AUTOADJ",
                        };
                        int iLOB = rdr.GetInt32("LINE_OF_BUS_CODE");
                        this[iLOB].AdjNegResTypesPerRsv.AddExisting(oReserve);
                    }
                }


				foreach (LobSettings oLob in this)
				{
					oLob.DataChanged = false;
				}
			}
			catch (Exception ex)
			{
				throw new DataModelException(Globalization.GetString("ColLobSettings.LoadSettings.DataError", m_iClientId), ex);
			}
			return true;
		}

        private void GetAdjustReservePerClaimType(StringBuilder sbAdjRsvPerClaimLOBs, DbReader rdr, LobSettings oLob, string sLOB)
        {
            DataRow[] rows = m_DataTable.Select("ColumnName='ADJ_RSV_CLAIM'");
            if (rows.GetLength(0) == 1)
            {
                oLob.AdjRsvPerClaim = Convert.ToBoolean(rdr.GetInt16("ADJ_RSV_CLAIM"));
                if (oLob.AdjRsvPerClaim)
                {
                    if (sbAdjRsvPerClaimLOBs.Length > 0)
                        sbAdjRsvPerClaimLOBs.Append(',');
                    sbAdjRsvPerClaimLOBs.Append(sLOB);
                }
            }
        }

        private static void AppendReserveByclaimType(StringBuilder sbResByClmTypeLOBs, LobSettings oLob, string sLOB)
        {
            if (oLob.ResByClmType)
            {
                if (sbResByClmTypeLOBs.Length > 0)
                    sbResByClmTypeLOBs.Append(',');
                sbResByClmTypeLOBs.Append(sLOB);
            }
        }

        private void GetLobSettings(DbReader rdr, LobSettings oLob)
        {
            DataRow[] rows = m_DataTable.Select("ColumnName='USE_FISCAL_YEAR'");
            if (rows.GetLength(0) == 1)
                oLob.UseFiscalYear = Convert.ToBoolean(rdr.GetInt16("USE_FISCAL_YEAR"));
            rows = m_DataTable.Select("ColumnName='ADJUST_FUNDS_FLAG'");
            if (rows.GetLength(0) == 1)
                oLob.AdjFundsFlag = Convert.ToBoolean(rdr.GetInt32("ADJUST_FUNDS_FLAG"));
        }
    }

	/// <summary>Contains Line of Business settings for a single Line of Business</summary>
	public class LobSettings
	{
		public LobSettings()
		{

		}

		/// <summary>Collection of reserve settings for a Line of Business, returns an enumerable hashtable.</summary>
		private CColReserves m_ColReserves = null;

		/// <summary>Collection of reserves for which auto adjust should occur. Only used if AdjRsvPerClaim is true.</summary>
		private CColReserves m_ColAdjNegResTypesPerRsv = null;

		/// <summary>
		///Property to access m_ColReserves.
		/// </summary>
		public CColReserves Reserves
		{
			get
			{
				if (m_ColReserves == null)
					m_ColReserves = new CColReserves();
				return m_ColReserves;
			}
		}
		/// <summary>
		///Collection of reserves for which auto adjust should occur. Only used if AdjRsvPerClaim is true.
		/// </summary>
		public CColReserves AdjNegResTypesPerRsv
		{
			get
			{
				if (m_ColAdjNegResTypesPerRsv == null)
					m_ColAdjNegResTypesPerRsv = new CColReserves();
				return m_ColAdjNegResTypesPerRsv;
			}
		}


		public class CColReserves : IEnumerable
		{
			protected Hashtable col = new Hashtable();

			public bool ContainsKey(string sKey)
			{
				return col.ContainsKey(sKey);
			}

			public object this[string sKey]
			{
				get { return col[sKey]; }
				set
				{
					if (!col.ContainsKey(sKey))
						col.Add(sKey, value);
					else
						col[sKey] = value;
				}
			}
			/// <summary>
			/// This method sets the .IsNew property "true".
			/// </summary>
			public void AddNew(CReserve p_oReserve)
			{
				//mark as new
				p_oReserve.IsNew = true;
				string sKey = p_oReserve.ReserveTypeCode.ToString() + p_oReserve.ClaimTypeCode.ToString();
				col.Add(sKey, p_oReserve);
			}
			/// <summary>Public method marks as new.  this is for filling in LoadSettings()</summary>
			internal void AddExisting(CReserve p_oReserve)
			{
				string sKey = p_oReserve.ReserveTypeCode.ToString() + p_oReserve.ClaimTypeCode.ToString();
				col.Add(sKey, p_oReserve);
			}
			IEnumerator IEnumerable.GetEnumerator()
			{
				if (col != null)
					return ((IEnumerable)col.Values).GetEnumerator();
				return null;
			}
		}

		/// <summary>
		/// Each reserve setting is a line of business + reserve type code + claim type code (claim type code only if Reserve By Claim Type is true).
		/// </summary>
		public class CReserve
		{
			/// <summary>Reserve type code.</summary>
			private int m_iReserveTypeCode;
			/// <summary>Claim type code.</summary>
			private int m_iClaimTypeCode;
			/// <summary>Stores the table name from which the data is extracted.</summary>
			private string m_sTableName = "";
			/// <summary>Stores whether a new row is to be entered or an existing one modified.</summary>
			private bool m_IsNew;

			/// <summary>
			///Property to access m_iReserveTypeCode.
			/// </summary>
			public int ReserveTypeCode
			{
				get { return m_iReserveTypeCode; }
				set
				{
					if (m_iReserveTypeCode != value)
					{
						DataChanged = true;
						m_iReserveTypeCode = value;
					}
				}
			}

			/// <summary>
			///Property to access m_sTableName.
			/// </summary>
			public string TableName
			{
				get { return m_sTableName; }
				set
				{
					if (m_sTableName != value)
					{
						DataChanged = true;
						m_sTableName = value;
					}
				}
			}

			/// <summary>
			///Property to access m_iClaimTypeCode.
			/// </summary>
			public int ClaimTypeCode
			{
				get { return m_iClaimTypeCode; }
				set
				{
					if (m_iClaimTypeCode != value)
					{
						DataChanged = true;
						m_iClaimTypeCode = value;
					}
				}
			}

			/// <summary>
			///Property to access m_bDataChanged.
			/// </summary>
			public bool DataChanged { get; set; }

			/// <summary>
			///Property to access m_IsNew.
			/// </summary>
			internal bool IsNew
			{
				get { return m_IsNew; }
				set
				{
					if (m_IsNew != value)
					{
						DataChanged = true;
						m_IsNew = value;
					}
				}
			}
		}


		private bool m_bClmAccLmtFlag;
		private bool m_bClmAccLmtUsrFlag;
		private bool m_bDuplicateFlag;
		private bool m_bIncYearFlag;
		private bool m_bInsufFundsFlag;
		private bool m_bInsufFundsAutoFlag;
		private bool m_bPayDetLmtFlag;
		private bool m_bPerClaimLmtFlag;
		private bool m_bPayLmtFlag;
		private bool m_bPrtChkLmtFlag;
		private bool m_bResLmtFlag;
		private bool m_bClaimIncLmtFlag;
		private int m_iRsvAdjType;
		private double m_dRsvAdjPercent;
		private bool m_bAllocateAutoChecks;
		private int m_iLineOfBusCode;
		private bool m_bAdjRsv;
		private bool m_bCollInRsvBal;
		private bool m_bCollInIncurred;
		private bool m_bBalToZero;
		private bool m_bNegBalToZero;
		private bool m_bEventTrigger;
		private bool m_bIncClmTypeFlag;
		private bool m_bIncLobCodeFlag;
		private bool m_bIncOrgFlag;
		private int m_iOrgTableId;
		private int m_iDurationCode;
		private int m_iEstNumOfClaims;
		private bool m_bUseFiscalYear;
		private bool m_bAdjFundsFlag;
		private int m_iCaptionLevel;
		private int m_iPreventCollectionPerReserve;
		private int m_iPreventCollectionAllReserve;
		private int m_iAddRecoveryReservetoTotalBalanceAmount;
		private int m_iAddRecoveryReservetoTotalIncurredAmount;
		private int m_iNoNegResAdjFlag;
		private bool m_bResByClmType;
		private bool m_bAdjRsvPerClaim;
		private bool m_bUseAdjText;
		private int m_iDupPayCriteria;
		private int m_iDupNumDays;

		/// <summary>Stores whether a new row is to be entered or an existing one modified.</summary>
		private bool m_IsNew;
		private int m_iClmProgressNotesFlag;
		private int m_iClmCommentsFlag;
		private int m_iClmISOSubmissionFlag;
		private int m_iUseEnhPolFlag;
		private int m_iApplyDedToPayments;
		private int m_iDedRecTransType;
		private int m_iDedRecReserveType;
		private double m_dDimPercentNum;
		private bool m_bPrvntPrntZeroChecks;
		private bool m_bDeceasedPartyValidation;
		private bool m_bUseAWD;
		private int m_iSharedAggDedFlag;
		private int m_iDimnishingFlag;
		private int m_iEnableDistributionDedAmtOnVoid;
		private string m_sDedRecoveryIdentifierChar;
		private string m_sManualDedRecoveryIdentifierChar;
		private double m_NoWeeksPerMonth;
		private bool m_bPayDetLmtUsrFlag;
		private bool m_bPerClaimLmtUsrFlag;
		private bool m_bPayLmtUsrFlag;
		private bool m_bResLmtUsrFlag;
		private bool m_bClaimIncLmtUsrFlag;
		private bool m_bEnableDiaryFlag;
		private bool m_bDiaryFlagForAutoChecks;

		public int UseEnhPolFlag
		{
			get { return m_iUseEnhPolFlag; }
			set
			{
				if (m_iUseEnhPolFlag != value)
				{
					DataChanged = true;
					m_iUseEnhPolFlag = value;
				}
			}
		}
		
		private int m_DisableFromDateValidation;
		public int DisableFromDateValidation
		{
			get { return m_DisableFromDateValidation; }
			set
			{
				if (m_DisableFromDateValidation != value)
				{
					DataChanged = true;
					m_DisableFromDateValidation = value;
				}
			}
		}
		
		private bool m_bIsPolicyFilter;

		/// <summary>
		///Property to access m_bIsPolicyFilter.
		/// </summary>
		public bool IsPolicyFilter
		{
			get { return m_bIsPolicyFilter; }
			set
			{
				if (m_bIsPolicyFilter != value)
				{
					DataChanged = true;
					m_bIsPolicyFilter = value;
				}
			}
		}



		/// <summary>
		/// R8: SuperVisory Approval 
		/// </summary>
		private bool m_bUseReserveWorkSheet;
		/// <summary>
		///Property to check whether Reserve Worksheet is ON for LOB or not
		/// </summary>
		public bool UseReserveWorkSheet
		{
			get { return m_bUseReserveWorkSheet; }
			set
			{
				if (m_bUseReserveWorkSheet != value)
				{
					DataChanged = true;
					m_bUseReserveWorkSheet = value;
				}
			}
		}


		/// <summary>
		///Property to access m_bClmAccLmtFlag.
		/// </summary>
		public bool ClmAccLmtFlag
		{
			get { return m_bClmAccLmtFlag; }
			set
			{
				if (m_bClmAccLmtFlag != value)
				{
					DataChanged = true;
					m_bClmAccLmtFlag = value;
				}
			}
		}
		/// <summary>
		///Property to access m_bClmAccLmtUsrFlag.
		/// </summary>
		public bool ClmAccLmtUsrFlag
		{
			get { return m_bClmAccLmtUsrFlag; }
			set
			{
				if (m_bClmAccLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bClmAccLmtUsrFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bDuplicateFlag.
		/// </summary>
		public bool DuplicateFlag
		{
			get { return m_bDuplicateFlag; }
			set
			{
				if (m_bDuplicateFlag != value)
				{
					DataChanged = true;
					m_bDuplicateFlag = value;
				}
			}
		}
		private bool m_bUseLimitTracking = false;
		public bool UseLimitTracking
		{
			get { return m_bUseLimitTracking; }
			set
			{
				if (m_bUseLimitTracking != value)
				{
					DataChanged = true;
					m_bUseLimitTracking = value;
				}
			}
		}

		private bool m_bUseMultipleDisabilityClases = false;
		public bool UseMultipleDisabilityClases
		{
			get { return m_bUseMultipleDisabilityClases; }
			set
			{
				if (m_bUseMultipleDisabilityClases != value)
				{
					DataChanged = true;
					m_bUseMultipleDisabilityClases = value;
				}
			}
		}

     	/// <summary>
		///Property to access m_bIncYearFlag.
		/// </summary>
		public bool IncYearFlag
		{
			get { return m_bIncYearFlag; }
			set
			{
				if (m_bIncYearFlag != value)
				{
					DataChanged = true;
					m_bIncYearFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bInsufFundsFlag.
		/// </summary>
		public bool InsufFundsFlag
		{
			get { return m_bInsufFundsFlag; }
			set
			{
				if (m_bInsufFundsFlag != value)
				{
					DataChanged = true;
					m_bInsufFundsFlag = value;
				}
			}
		}


		/// <summary>
		///Property to access m_bEnableDiaryFlag.
		/// </summary>
		public bool EnableDiaryFlag
		{
			get { return m_bEnableDiaryFlag; }
			set
			{
				if (m_bEnableDiaryFlag != value)
				{
					DataChanged = true;
					m_bEnableDiaryFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bDiaryFlagForAutoChecks.
		/// </summary>
		public bool DiaryFlagForAutoChecks
		{
			get { return m_bDiaryFlagForAutoChecks; }
			set
			{
				if (m_bDiaryFlagForAutoChecks != value)
				{
					DataChanged = true;
					m_bDiaryFlagForAutoChecks = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bInsufFundsAutoFlag.
		/// </summary>
		public bool InsufFundsAutoFlag
		{
			get { return m_bInsufFundsAutoFlag; }
			set
			{
				if (m_bInsufFundsAutoFlag != value)
				{
					DataChanged = true;
					m_bInsufFundsAutoFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bPayDetLmtFlag.
		/// </summary>
		public bool PayDetLmtFlag
		{
			get { return m_bPayDetLmtFlag; }
			set
			{
				if (m_bPayDetLmtFlag != value)
				{
					DataChanged = true;
					m_bPayDetLmtFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bPayDetLmtFlag.
		/// </summary>
		public bool PerClaimLmtFlag
		{
			get { return m_bPerClaimLmtFlag; }
			set
			{
				if (m_bPerClaimLmtFlag != value)
				{
					DataChanged = true;
					m_bPerClaimLmtFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bPayLmtFlag.
		/// </summary>
		public bool PayLmtFlag
		{
			get { return m_bPayLmtFlag; }
			set
			{
				if (m_bPayLmtFlag != value)
				{
					DataChanged = true;
					m_bPayLmtFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bPrtChkLmtFlag.
		/// </summary>
		public bool RestrictUnSpecifiedUserForPaymentLimit { get; set; }
		public bool RestrictUnSpecifiedUserForPayDetLimit { get; set; }
		public bool RestrictUnSpecifiedUserForPerClmPayLimit { get; set; }

		public bool RestrictUnSpecifiedUserForResLimit { get; set; }

		public bool RestrictUnSpecifiedUserForPerClmPerPolPayLimit { get; set; }

		public bool RestrictUnSpecifiedUserForPerClmPerCovPayLimit { get; set; }

		public bool PerClmPerPolPayLimit { get; set; }

		public bool PerClmPerCovPayLimit { get; set; }

		public bool PrtChkLmtFlag
		{
			get { return m_bPrtChkLmtFlag; }
			set
			{
				if (m_bPrtChkLmtFlag != value)
				{
					DataChanged = true;
					m_bPrtChkLmtFlag = value;
				}
			}
		}


		/// <summary>
		/// Gets or sets a value indicating whether [PRT CHK LMT usr flag].
		/// </summary>
		/// <value>
		///   <c>true</c> if [PRT CHK LMT usr flag]; otherwise, <c>false</c>.
		/// </value>
		public bool PrtChkLmtUsrFlag { get; set; }


		/// <summary>
		///Property to access m_bResLmtFlag.
		/// </summary>
		public bool ResLmtFlag
		{
			get { return m_bResLmtFlag; }
			set
			{
				if (m_bResLmtFlag != value)
				{
					DataChanged = true;
					m_bResLmtFlag = value;
				}
			}
		}

		public bool ClaimIncLmtFlag
		{
			get { return m_bClaimIncLmtFlag; }
			set
			{
				if (m_bClaimIncLmtFlag != value)
				{
					DataChanged = true;
					m_bClaimIncLmtFlag = value;
				}
			}
		}
		public int RsvAdjType
		{
			get { return m_iRsvAdjType; }
			set
			{
				if (m_iRsvAdjType != value)
				{
					DataChanged = true;
					m_iRsvAdjType = value;
				}
			}
		}
		public bool AllocateAutoChecks
		{
			get { return m_bAllocateAutoChecks; }
			set
			{
				if (m_bAllocateAutoChecks != value)
				{
					DataChanged = true;
					m_bAllocateAutoChecks = value;

				}
			}
		}
		private bool m_DisplayAllocation;

		/// <summary>
		/// Display Allocation setting for reserve summary screen
		/// </summary>
		public bool DisplayAllocation
		{
			get { return m_DisplayAllocation; }
			set
			{
				if (m_DisplayAllocation != value)
				{
					DataChanged = true;
					m_DisplayAllocation = value;

				}
			}
		}
		public double RsvAdjPercent
		{
			get { return m_dRsvAdjPercent; }
			set
			{
				if (m_iRsvAdjType != value)
				{
					DataChanged = true;
					m_dRsvAdjPercent = value;
				}
			}
		}

		/// <summary>
		///Property to access m_iLineOfBusCode.
		/// </summary>
		public int LineOfBusCode
		{
			get { return m_iLineOfBusCode; }
			set
			{
				if (m_iLineOfBusCode != value)
				{
					DataChanged = true;
					m_iLineOfBusCode = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bAdjRsv.
		/// </summary>
		public bool AdjRsv
		{
			get { return m_bAdjRsv; }
			set
			{
				if (m_bAdjRsv != value)
				{
					DataChanged = true;
					m_bAdjRsv = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bCollInRsvBal.
		/// </summary>
		public bool CollInRsvBal
		{
			get { return m_bCollInRsvBal; }
			set
			{
				if (m_bCollInRsvBal != value)
				{
					DataChanged = true;
					m_bCollInRsvBal = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bCollInIncurred.
		/// </summary>
		public bool CollInIncurred
		{
			get { return m_bCollInIncurred; }
			set
			{
				if (m_bCollInIncurred != value)
				{
					DataChanged = true;
					m_bCollInIncurred = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bBalToZero.
		/// </summary>
		public bool BalToZero
		{
			get { return m_bBalToZero; }
			set
			{
				if (m_bBalToZero != value)
				{
					DataChanged = true;
					m_bBalToZero = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bNegBalToZero.
		/// </summary>
		public bool NegBalToZero
		{
			get { return m_bNegBalToZero; }
			set
			{
				if (m_bNegBalToZero != value)
				{
					DataChanged = true;
					m_bNegBalToZero = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bSetToZero.
		/// </summary>
		public static bool SetToZero
		{
			get { return false; }
		}

		/// <summary>
		///Property to access m_bEventTrigger.
		/// </summary>
		public bool EventTrigger
		{
			get { return m_bEventTrigger; }
			set
			{
				if (m_bEventTrigger != value)
				{
					DataChanged = true;
					m_bEventTrigger = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bIncClmTypeFlag.
		/// </summary>
		public bool IncClmTypeFlag
		{
			get { return m_bIncClmTypeFlag; }
			set
			{
				if (m_bIncClmTypeFlag != value)
				{
					DataChanged = true;
					m_bIncClmTypeFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bIncLobCodeFlag.
		/// </summary>
		public bool IncLobCodeFlag
		{
			get { return m_bIncLobCodeFlag; }
			set
			{
				if (m_bIncLobCodeFlag != value)
				{
					DataChanged = true;
					m_bIncLobCodeFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bIncOrgFlag.
		/// </summary>
		public bool IncOrgFlag
		{
			get { return m_bIncOrgFlag; }
			set
			{
				if (m_bIncOrgFlag != value)
				{
					DataChanged = true;
					m_bIncOrgFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_iOrgTableId.
		/// </summary>
		public int OrgTableId
		{
			get { return m_iOrgTableId; }
			set
			{
				if (m_iOrgTableId != value)
				{
					DataChanged = true;
					m_iOrgTableId = value;
				}
			}
		}

		/// <summary>
		///Property to access m_iDurationCode.
		/// </summary>
		public int DurationCode
		{
			get { return m_iDurationCode; }
			set
			{
				if (m_iDurationCode != value)
				{
					DataChanged = true;
					m_iDurationCode = value;
				}
			}
		}
		/// <summary>
		///Property to access m_iDupPayCriteria.
		/// </summary>
		public int DupPayCriteria
		{
			get { return m_iDupPayCriteria; }
			set
			{
				if (m_iDupPayCriteria != value)
				{
					DataChanged = true;
					m_iDupPayCriteria = value;
				}
			}
		}
		/// <summary>
		///Property to access m_iDupNumDays.
		/// </summary>
		public int DupNumDays
		{
			get { return m_iDupNumDays; }
			set
			{
				if (m_iDupNumDays != value)
				{
					DataChanged = true;
					m_iDupNumDays = value;
				}
			}
		}
		/// <summary>
		///Property to access m_iEstNumOfClaims.
		/// </summary>
		public int EstNumOfClaims
		{
			get { return m_iEstNumOfClaims; }
			set
			{
				if (m_iEstNumOfClaims != value)
				{
					DataChanged = true;
					m_iEstNumOfClaims = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bUseFiscalYear.
		/// </summary>
		public bool UseFiscalYear
		{
			get { return m_bUseFiscalYear; }
			set
			{
				if (m_bUseFiscalYear != value)
				{
					DataChanged = true;
					m_bUseFiscalYear = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bAdjFundsFlag.
		/// </summary>
		public bool AdjFundsFlag
		{
			get { return m_bAdjFundsFlag; }
			set
			{
				if (m_bAdjFundsFlag != value)
				{
					DataChanged = true;
					m_bAdjFundsFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_iCaptionLevel.
		/// </summary>
		public int CaptionLevel
		{
			get { return m_iCaptionLevel; }
			set
			{
				if (m_iCaptionLevel != value)
				{
					DataChanged = true;
					m_iCaptionLevel = value;
				}
			}
		}
		/// <summary>
		/// Property For AddRecoveryReservetoTotalIncurredAmount.
		/// </summary>
		public int AddRecoveryReservetoTotalIncurredAmount
		{
			get { return m_iAddRecoveryReservetoTotalIncurredAmount; }
			set
			{
				if (m_iAddRecoveryReservetoTotalIncurredAmount != value)
				{
					DataChanged = true;
					m_iAddRecoveryReservetoTotalIncurredAmount = value;
				}
			}
		}
		/// <summary>
		/// Property For AddRecoveryReservetoTotalBalanceAmount.
		/// </summary>
		public int AddRecoveryReservetoTotalBalanceAmount
		{
			get { return m_iAddRecoveryReservetoTotalBalanceAmount; }
			set
			{
				if (m_iAddRecoveryReservetoTotalBalanceAmount != value)
				{
					DataChanged = true;
					m_iAddRecoveryReservetoTotalBalanceAmount = value;
				}
			}
		}
		/// Property For Prevent Collection Per Reserve. JIRA 857
		/// </summary>
		public int PreventCollectionPerReserve
		{
			get { return m_iPreventCollectionPerReserve; }
			set
			{
				if (m_iPreventCollectionPerReserve != value)
				{
					DataChanged = true;
					m_iPreventCollectionPerReserve = value;
				}
			}
		}
		/// </summary>
		public int PreventCollectionAllReserve
		{
			get { return m_iPreventCollectionAllReserve; }
			set
			{
				if (m_iPreventCollectionAllReserve != value)
				{
					DataChanged = true;
					m_iPreventCollectionAllReserve = value;
				}
			}
		}

		/// <summary>
		///Property to access m_iNoNegResAdjFlag.
		/// </summary>
		public int NoNegResAdjFlag
		{
			get { return m_iNoNegResAdjFlag; }
			set
			{
				if (m_iNoNegResAdjFlag != value)
				{
					DataChanged = true;
					m_iNoNegResAdjFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bResByClmType.
		/// </summary>
		public bool ResByClmType
		{
			get { return m_bResByClmType; }
			set
			{
				if (m_bResByClmType != value)
				{
					DataChanged = true;
					m_bResByClmType = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bResByClmType.
		/// </summary>
		public bool AdjRsvPerClaim
		{
			get { return m_bAdjRsvPerClaim; }
			set
			{
				if (m_bAdjRsvPerClaim != value)
				{
					DataChanged = true;
					m_bAdjRsvPerClaim = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bUseAdjText.
		/// </summary>
		public bool UseAdjText
		{
			get { return m_bUseAdjText; }
			set
			{
				if (m_bUseAdjText != value)
				{
					DataChanged = true;
					m_bUseAdjText = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bDataChanged.
		/// </summary>
		public bool DataChanged { get; set; }

		/// <summary>
		///Property to access m_IsNew.
		/// </summary>
		internal bool IsNew
		{
			get { return m_IsNew; }
			set
			{
				if (m_IsNew != value)
				{
					DataChanged = true;
					m_IsNew = value;
				}
			}
		}

		/// <summary>
		/// Property to access m_iClmProgressNotesFlag.
		/// </summary>
		public int ClmProgressNotesFlag
		{
			get { return m_iClmProgressNotesFlag; }
			set
			{
				if (m_iClmProgressNotesFlag != value)
				{
					DataChanged = true;
					m_iClmProgressNotesFlag = value;
				}
			}
		}

		/// <summary>
		/// Property to access m_iClmCommentsFlag.
		/// </summary>
		public int ClmCommentsFlag
		{
			get { return m_iClmCommentsFlag; }
			set
			{
				if (m_iClmCommentsFlag != value)
				{
					DataChanged = true;
					m_iClmCommentsFlag = value;
				}
			}
		}

		/// <summary>
		/// Property to access m_iClmISOSubmissionFlag.
		/// </summary>
		public int ClmISOSubmissionFlag
		{
			get { return m_iClmISOSubmissionFlag; }
			set
			{
				if (m_iClmISOSubmissionFlag != value)
				{
					DataChanged = true;
					m_iClmISOSubmissionFlag = value;
				}
			}
		}
		
		public bool UseAWD
		{
			get { return m_bUseAWD; }
			set
			{
				if (m_bUseAWD != value)
				{
					DataChanged = true;
					m_bUseAWD = value;
				}
			}
		}

		/// <summary>
		/// Deceased Party Validation.
		/// </summary>
		public bool DeceasedPartyValidation
		{
			get { return m_bDeceasedPartyValidation; }
			set
			{
				if (m_bDeceasedPartyValidation != value)
				{
					DataChanged = true;
					m_bDeceasedPartyValidation = value;
				}
			}
		}

		public int DedRecTransType
		{
			get { return m_iDedRecTransType; }
			set
			{
				if (m_iDedRecTransType != value)
				{
					DataChanged = true;
					m_iDedRecTransType = value;
				}
			}
		}
		
		public int DedRecReserveType
		{
			get { return m_iDedRecReserveType; }
			set
			{
				if (m_iDedRecReserveType != value)
				{
					DataChanged = true;
					m_iDedRecReserveType = value;
				}
			}
		}
		
		public int ApplyDedToPaymentsFlag
		{
			get { return m_iApplyDedToPayments; }
			set
			{
				if (m_iApplyDedToPayments != value)
				{
					DataChanged = true;
					m_iApplyDedToPayments = value;
				}
			}
		}
		/// <summary>
		///  Gets/Sets the Diminishing Dedeductible Percentage
		/// </summary>
		public double DimPercentNum
		{
			get { return m_dDimPercentNum; }
			set
			{
				if (m_dDimPercentNum != value)
				{
					DataChanged = true;
					m_dDimPercentNum = value;
				}
			}
		}

		public bool PrvntPrntZeroChecks
		{
			get { return m_bPrvntPrntZeroChecks; }
			set
			{
				if (m_bPrvntPrntZeroChecks != value)
				{
					DataChanged = true;
					m_bPrvntPrntZeroChecks = value;
				}
			}
		}
		
		public int SharedAggDedFlag
		{
			get { return m_iSharedAggDedFlag; }
			set
			{
				if (m_iSharedAggDedFlag != value)
				{
					DataChanged = true;
					m_iSharedAggDedFlag = value;
				}
			}
		}

		public int DimnishingFlag
		{
			get { return m_iDimnishingFlag; }
			set
			{
				if (m_iDimnishingFlag != value)
				{
					DataChanged = true;
					m_iDimnishingFlag = value;
				}
			}
		}

		public int EnableDistributionDedAmtOnVoid
		{
			get { return m_iEnableDistributionDedAmtOnVoid; }
			set
			{
				if (m_iEnableDistributionDedAmtOnVoid != value)
				{
					DataChanged = true;
					m_iEnableDistributionDedAmtOnVoid = value;
				}
			}
		}

		public string DedRecoveryIdentifierChar
		{
			get { return m_sDedRecoveryIdentifierChar; }
			set
			{
				if (m_sDedRecoveryIdentifierChar != value)
				{
					DataChanged = true;
					m_sDedRecoveryIdentifierChar = value;
				}
			}
		}
		public string ManualDedRecoveryIdentifierChar
		{
			get { return m_sManualDedRecoveryIdentifierChar; }
			set
			{
				if (m_sManualDedRecoveryIdentifierChar != value)
				{
					DataChanged = true;
					m_sManualDedRecoveryIdentifierChar = value;
				}
			}
		}

		public double NoWeeksPerMonth
		{
			get { return m_NoWeeksPerMonth; }
			set
			{
				if (m_NoWeeksPerMonth != value)
				{
					DataChanged = true;
					m_NoWeeksPerMonth = value;
				}
			}
		}
		
		public bool PerRsvCollInRsvBal { get; set; }

		public bool PerRsvCollInIncurred { get; set; }

		/// <summary>
		///Property to access m_bPayDetLmtFlag.
		/// </summary>
		public bool PayDetLmtUsrFlag
		{
			get { return m_bPayDetLmtUsrFlag; }
			set
			{
				if (m_bPayDetLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bPayDetLmtUsrFlag = value;
				}
			}
		}
		/// <summary>
		///Property to access m_bPayDetLmtFlag.
		/// </summary>
		public bool PerClaimLmtUsrFlag
		{
			get { return m_bPerClaimLmtUsrFlag; }
			set
			{
				if (m_bPerClaimLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bPerClaimLmtUsrFlag = value;
				}
			}
		}
		///Property to access m_bPayLmtFlag.
		/// </summary>
		public bool PayLmtUsrFlag
		{
			get { return m_bPayLmtUsrFlag; }
			set
			{
				if (m_bPayLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bPayLmtUsrFlag = value;
				}
			}
		}

		/// <summary>
		///Property to access m_bResLmtFlag.
		/// </summary>
		public bool ResLmtUsrFlag
		{
			get { return m_bResLmtUsrFlag; }
			set
			{
				if (m_bResLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bResLmtUsrFlag = value;
				}
			}
		}

		public bool ClaimIncLmtUsrFlag
		{
			get { return m_bClaimIncLmtUsrFlag; }
			set
			{
				if (m_bClaimIncLmtUsrFlag != value)
				{
					DataChanged = true;
					m_bClaimIncLmtUsrFlag = value;
				}
			}
		}

	}
}
