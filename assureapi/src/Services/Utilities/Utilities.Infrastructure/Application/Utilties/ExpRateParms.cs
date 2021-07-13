namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    ///Purpose	:   This class is use Add / Modify the Exposure Rates data
    /// </summary>
    public class ExpRateParms
    {
        /// <summary>
        /// Private variable to store Connection String
        /// </summary>
        readonly string m_sConnectString;

        /// <summary>
        /// Private variable to store user name
        /// </summary>
        readonly string m_sUserName;

        /// <summary>
        /// Private constant variable to store TableName
        /// </summary>
        private const string TABLENAME = "SYS_POL_EXP_RATES";

        /// <summary>
        /// The Code Table for the finding the code id.
        /// </summary>
        private const string RATE_TYPE_CODE_TABLENAME = "RATE_MAINTENANCE_TYPE";
        private const string RANGE_CODE_TABLENAME = "RANGE_TYPE";

        /// <summary>
        /// Private constant variable to store Rate Range TableName

        /// </summary>
        private const string RANGE_TABLENAME = "SYS_POL_RANGE";
        private readonly int m_iClientId;
        readonly UserLogin m_UserLogin = null;
        public bool BIsSucess;
        /// <summary>
		/// IConfiguration Service
		/// </summary>
		readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="p_sLoginName">Login Name</param>
        /// <param name="p_sConnectionString">Connection String</param>
        public ExpRateParms(string p_sLoginName, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_sUserName = p_sLoginName;
			m_sConnectString = p_sConnectionString;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        public ExpRateParms(UserLogin oUserLogin , string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_UserLogin= oUserLogin;
            m_sUserName = oUserLogin.LoginName;
            m_sConnectString = p_sConnectionString;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        

        /// <summary>
        /// Loads Exposure Rate record on the basis of Expraterowid passed
        /// </summary>
        /// <param name="p_objInputXMLDoc">The Expraterowid is passed in the XML
        ///		The sample input XML will be
        ///				<Document>
        ///					<ExpRates>
        ///						<amount></amount>
        ///						<exposureid></exposureid>
        ///						<effectivedate></effectivedate>
        ///						<expirationdate></expirationdate>
        ///						<expratetype></expratetype>
        ///						<state></state>
        ///						<fixedorprorate></fixedorprorate>
        ///						<baserate></baserate>
        ///						<expraterowid>4</expraterowid>
        ///					</ExpRates>
        ///				</Document>
        /// </param>
        /// <returns>The XML with data is returned 
        ///		The sample output XML will be 
        ///				<Document>
        ///					<ExpRates>
        ///						<amount>23</amount>
        ///						<exposureid>5266</exposureid>
        ///						<effectivedate>20050428</effectivedate>
        ///						<expirationdate>20050429</expirationdate>
        ///						<expratetype>5238</expratetype>
        ///						<state>5</state>
        ///						<fixedorprorate>5236</fixedorprorate>
        ///						<baserate>12</baserate>
        ///						<expraterowid>4</expraterowid>
        ///					</ExpRates>
        ///				</Document>
        ///</returns>
        public XmlDocument LoadData(XmlDocument p_objInputXMLDoc)
		{
			string sSQL ;
			DbReader objDbReader = null;
			string sExpRateRowId ;
			XmlElement objExpRatesXMLEle;
			LocalCache objLocalCache=null;
            string sRateMaintenanceType = string.Empty;
            ExposureRate objRates ;
            try
            {
                
                objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");
                sExpRateRowId = objExpRatesXMLEle.GetElementsByTagName("expraterowid").Item(0).InnerText;

                if (!string.IsNullOrEmpty(sExpRateRowId))
                {
                    p_objInputXMLDoc = GetExpRate(sExpRateRowId, p_objInputXMLDoc);


                    sSQL = "SELECT * FROM " + TABLENAME + " WHERE EXP_RATE_ROWID= " + sExpRateRowId;
                    objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL);


                    ExposureRate exposureRate = new ExposureRate(m_iClientId, localConfig, connectionStrings);
                    objRates = exposureRate;
                    objRates.ConnectionString = m_sConnectString;
                    objRates.RateRangeList.RateRowid = Conversion.CastToType<int>(sExpRateRowId, out BIsSucess);
                    objRates.RateRangeList.LoadData();

                    p_objInputXMLDoc = GetRangeList(p_objInputXMLDoc, objRates);
                    
                }

                return p_objInputXMLDoc;
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
            catch (Exception p_objExp)
            {
                throw sRateMaintenanceType switch
                {
                    "E" => new RMAppException(Globalization.GetString("ExpRateParms.LoadData.Exposure.Error", m_iClientId), p_objExp),
                    "C" => new RMAppException(Globalization.GetString("ExpRateParms.LoadData.Coverage.Error", m_iClientId), p_objExp),
                    "U" => new RMAppException(Globalization.GetString("ExpRateParms.LoadData.UAR.Error", m_iClientId), p_objExp),
                    _ => new RMAppException(Globalization.GetString("ExpRateParms.LoadData.Error", m_iClientId), p_objExp),
                };
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
                if (objLocalCache != null)
                    objLocalCache.Dispose();

            }

		}

		/// <summary>
		/// Saves Exposure Rate record on the basis of Expraterowid passed
		/// If new record then Expraterowid will be empty string
		/// </summary>
		/// <param name="p_objInputXMLDoc">
		///		The sample input XML will be
		///				<Document>
		///					<ExpRates>
		///						<amount>23</amount>
		///						<exposureid>5266</exposureid>
		///						<effectivedate>20050428</effectivedate>
		///						<expirationdate>20050429</expirationdate>
		///						<expratetype>5238</expratetype>
		///						<state>5</state>
		///						<fixedorprorate>5236</fixedorprorate>
		///						<baserate>12</baserate>
		///						<expraterowid>4</expraterowid> OR <expraterowid></expraterowid>(for new record)
		///					</ExpRates>
		///				</Document>
		/// </param>
		/// <returns>True for sucess and false for failure</returns>
		public bool Save(XmlDocument p_objInputXMLDoc)
		{
            StringBuilder sSQL = new StringBuilder();
			DbConnection objCon = null; 
            string sExpRateRowId;
			ExposureRate objExposureRate;
			bool bIsNew = false;
			XmlElement objExpRatesXMLEle ;
            string sRateMaintenanceType = string.Empty; 
            LocalCache objLocalCache = null; 
            XmlNodeList objRangeNodeList ;
            RateRange objRateRange; 
            string sRateRangeRowId ; 
            string sTempModifier ; 
            string sTempDeductible ;
            int iRangeType;


            try
			{
                objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");
                sRateMaintenanceType = objExpRatesXMLEle.GetElementsByTagName("RateMaintenanceType").Item(0).InnerText;
                
				if(Validate(p_objInputXMLDoc))
                {
                    objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");

                    sExpRateRowId = objExpRatesXMLEle.GetElementsByTagName("expraterowid").Item(0).InnerText;

                    objExposureRate = new ExposureRate(m_iClientId, localConfig, connectionStrings);

                    objExposureRate = GetExposure(sExpRateRowId, objExposureRate, ref bIsNew, objExpRatesXMLEle, sRateMaintenanceType);

                    NewMethod(sSQL, objExposureRate, bIsNew);

                    objLocalCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings);
                    objCon = DbFactory.GetDbConnection(m_sConnectString);
                    objCon.Open();
                    objCon.ExecuteNonQuery(sSQL.ToString());
                    objRangeNodeList = p_objInputXMLDoc.GetElementsByTagName("raterange");
                    objRateRange = new RateRange();
                    foreach (XmlElement objRateRangeXMLEle in objRangeNodeList)
                    {
                        sRateRangeRowId = objRateRangeXMLEle.GetElementsByTagName("raterangerowid").Item(0).InnerText;
                        bIsNew = false;
                        if (string.IsNullOrEmpty(sRateRangeRowId))
                        {
                            bIsNew = true;
                            objRateRange.RangeRowId = Claims.Common.Utilities.GetNextUID(m_sConnectString, RANGE_TABLENAME, m_iClientId);
                            objRateRange.AddedByUser = m_sUserName;
                            objRateRange.DttmRcdAdded = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                        }
                        else
                            objRateRange.RangeRowId = Conversion.CastToType<int>(sRateRangeRowId, out BIsSucess);

                        objRateRange.UpdatedByUser = m_sUserName;
                        objRateRange.DttmRcdLastUpd = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                        objRateRange.RateRowid = objExposureRate.ExpRateRowId;

                        sTempModifier = objRateRangeXMLEle.GetElementsByTagName("modifier").Item(0).InnerText;
                        sTempModifier = Conversion.ConvertStrToDouble(sTempModifier).ToString();
                        sTempDeductible = objRateRangeXMLEle.GetElementsByTagName("Deductible").Item(0).InnerText;
                        sTempDeductible = Conversion.ConvertStrToDouble(sTempDeductible).ToString();
                        objRateRange.RangeType = objRateRangeXMLEle.GetElementsByTagName("rangetype").Item(0).InnerText.Substring(0, 1);
                        iRangeType = objLocalCache.GetCodeId(objRateRange.RangeType, RANGE_CODE_TABLENAME);
                        objRateRange.Modifier = Conversion.CastToType<double>(sTempModifier, out BIsSucess);
                        objRateRange.Deductible = Conversion.CastToType<double>(sTempDeductible, out BIsSucess);
                        objRateRange.BeginningRange = objRateRangeXMLEle.GetElementsByTagName("beginningrange").Item(0).InnerText;
                        objRateRange.EndRange = objRateRangeXMLEle.GetElementsByTagName("endrange").Item(0).InnerText;

                        sSQL = GetQueryforRange(sSQL, bIsNew, objRateRange, iRangeType);

                        objCon.ExecuteNonQuery(sSQL.ToString());


                    }

                    return true;
                }
                else
					return false;
			}
			catch(RMAppException p_objRMExp)
			{
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
			}
			catch(Exception p_objExp)
			{
                throw sRateMaintenanceType switch
                {
                    "E" => new RMAppException(Globalization.GetString("ExpRateParms.Save.Exposure.Error", m_iClientId), p_objExp),
                    "C" => new RMAppException(Globalization.GetString("ExpRateParms.Save.Coverage.Error", m_iClientId), p_objExp),
                    "U" => new RMAppException(Globalization.GetString("ExpRateParms.Save.UAR.Error", m_iClientId), p_objExp),
                    _ => new RMAppException(Globalization.GetString("ExpRateParms.Save.Error", m_iClientId), p_objExp),
                };
            }
            finally
            {
                if (objCon != null)
                    objCon.Dispose();
                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
		}

        private StringBuilder GetQueryforRange(StringBuilder sSQL, bool bIsNew, RateRange objRateRange, int iRangeType)
        {
            if (bIsNew)
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("INSERT INTO {0} (ADDED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,", RANGE_TABLENAME);
                sSQL.Append("UPDATED_BY_USER,RATE_ROWID,RANGE_ROWID,RANGE_TYPE,MODIFIER,DEDUCTIBLE,BEGINNING_RANGE,END_RANGE) VALUES(");
                sSQL.AppendFormat("'{0}','{1}','{2}','{3}',{4},{5}, {6},{7},{8},'{9}','{10}')",
                    objRateRange.AddedByUser, objRateRange.DttmRcdAdded, objRateRange.DttmRcdLastUpd,
                    objRateRange.UpdatedByUser, objRateRange.RateRowid,
                    objRateRange.RangeRowId, iRangeType, objRateRange.Modifier, objRateRange.Deductible,
                    objRateRange.BeginningRange, objRateRange.EndRange);

            }
            else
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("UPDATE {0} SET DTTM_RCD_LAST_UPD = '{1}', ", RANGE_TABLENAME, objRateRange.DttmRcdLastUpd);
                sSQL.AppendFormat("UPDATED_BY_USER = '{0}',RATE_ROWID = {1}, RANGE_TYPE = {2}, MODIFIER = {3}, ",
                    objRateRange.UpdatedByUser, objRateRange.RateRowid, iRangeType, objRateRange.Modifier);
                sSQL.AppendFormat("DEDUCTIBLE = {0},BEGINNING_RANGE = '{1}', END_RANGE = '{2}' WHERE RANGE_ROWID = {3}",
                   objRateRange.Deductible, objRateRange.BeginningRange, objRateRange.EndRange, objRateRange.RangeRowId);

            }
            return sSQL;
        }

        private ExposureRate GetExposure(string sExpRateRowId, ExposureRate objExposureRate, ref bool bIsNew, XmlElement objExpRatesXMLEle, string sRateMaintenanceType)
        {
            LocalCache objLocalCache;
            if (string.IsNullOrEmpty(sExpRateRowId))
            {
                bIsNew = true;
                objExposureRate.ExpRateRowId = Claims.Common.Utilities.GetNextUID(m_sConnectString, TABLENAME, m_iClientId);
                objExposureRate.AddedByUser = m_sUserName;
                objExposureRate.DttmRcdAdded = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
            }
            else
            {
                objExposureRate.ExpRateRowId = Conversion.ConvertStrToInteger(sExpRateRowId);
            }

            objExposureRate.UpdatedByUser = m_sUserName;
            objExposureRate.DttmRcdLastUpd = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
            objExposureRate.ExposureId = Conversion.ConvertStrToInteger(objExpRatesXMLEle.GetElementsByTagName("exposureid").Item(0).Attributes["codeid"].Value);
            objExposureRate.State = Conversion.ConvertStrToInteger(objExpRatesXMLEle.GetElementsByTagName("state").Item(0).Attributes["codeid"].Value);
            objExposureRate.Amount = Conversion.ConvertStrToDouble(objExpRatesXMLEle.GetElementsByTagName("amount").Item(0).InnerText);
            objExposureRate.ExpRateType = Conversion.ConvertStrToInteger(objExpRatesXMLEle.GetElementsByTagName("expratetype").Item(0).Attributes["codeid"].Value);
            objExposureRate.EffectiveDate = objExpRatesXMLEle.GetElementsByTagName("effectivedate").Item(0).InnerText;
            objExposureRate.ExpirationDate = objExpRatesXMLEle.GetElementsByTagName("expirationdate").Item(0).InnerText;
            objExposureRate.FixedOrProRate = Conversion.ConvertStrToInteger(objExpRatesXMLEle.GetElementsByTagName("fixedorprorate").Item(0).Attributes["codeid"].Value);
            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings);

            objExposureRate.RateMaintenanceType = objLocalCache.GetCodeId(sRateMaintenanceType.Trim(), RATE_TYPE_CODE_TABLENAME);

            if (sRateMaintenanceType.ToUpper() != "C")
            {
                objExposureRate.BaseRate = Conversion.CastToType<double>(objExpRatesXMLEle.GetElementsByTagName("baserate").Item(0).InnerText, out BIsSucess);
            }

            objExposureRate.LineOFBusiness = Conversion.CastToType<int>(objExpRatesXMLEle.GetElementsByTagName("LINEOFBUSINESS").Item(0).Attributes["codeid"].Value, out BIsSucess);
            objExposureRate.OrgHierarchy = Conversion.CastToType<int>(objExpRatesXMLEle.GetElementsByTagName("OrgHierarchyCode").Item(0).Attributes["codeid"].Value, out BIsSucess);
            return objExposureRate;
        }

        private static void NewMethod(StringBuilder sSQL, ExposureRate objExposureRate, bool bIsNew)
        {
            if (bIsNew)
            {
                if (objExposureRate.ExpirationDate.Trim() == "" || objExposureRate.ExpirationDate == "0")
                {
                    sSQL.Length = 0;
                    sSQL.AppendFormat("INSERT INTO {0} (EXP_RATE_ROWID,ADDED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,", TABLENAME);
                    sSQL.Append("UPDATED_BY_USER,EXPOSURE_ID,STATE,AMOUNT,FLAT_OR_PERCENT,EFFECTIVE_DATE,FIXED_OR_PRORATE,");
                    sSQL.Append("BASE_RATE,RATE_MAINTENANCE_TYPE,LINE_OF_BUSINESS,ORG_HIERARCHY) VALUES(");
                    sSQL.AppendFormat("{0},'{1}','{2}','{3}','{4}',{5}, {6},{7},{8},{9},{10},{11},{12},{13},{14})",
                        objExposureRate.ExpRateRowId, objExposureRate.AddedByUser, objExposureRate.DttmRcdAdded,
                        objExposureRate.DttmRcdLastUpd, objExposureRate.UpdatedByUser, objExposureRate.ExposureId,
                        objExposureRate.State, objExposureRate.Amount, objExposureRate.ExpRateType,
                        UTILITY.FormatDate(objExposureRate.EffectiveDate, true), objExposureRate.FixedOrProRate, objExposureRate.BaseRate,
                        objExposureRate.RateMaintenanceType, objExposureRate.LineOFBusiness, objExposureRate.OrgHierarchy);
                }
                else
                {
                    sSQL.Length = 0;
                    sSQL.AppendFormat("INSERT INTO {0} (EXP_RATE_ROWID,ADDED_BY_USER,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,", TABLENAME);
                    sSQL.Append("UPDATED_BY_USER,EXPOSURE_ID,STATE,AMOUNT,FLAT_OR_PERCENT,EFFECTIVE_DATE,EXPIRATION_DATE,FIXED_OR_PRORATE,");
                    sSQL.Append("BASE_RATE,RATE_MAINTENANCE_TYPE,LINE_OF_BUSINESS,ORG_HIERARCHY) VALUES(");
                    sSQL.AppendFormat("{0},'{1}','{2}','{3}','{4}',{5}, {6},{7},{8},{9},{10},{11},{12},{13},{14},{15})",
                        objExposureRate.ExpRateRowId, objExposureRate.AddedByUser, objExposureRate.DttmRcdAdded,
                        objExposureRate.DttmRcdLastUpd, objExposureRate.UpdatedByUser, objExposureRate.ExposureId,
                        objExposureRate.State, objExposureRate.Amount, objExposureRate.ExpRateType,
                        UTILITY.FormatDate(objExposureRate.EffectiveDate, true), UTILITY.FormatDate(objExposureRate.ExpirationDate, true),
                        objExposureRate.FixedOrProRate, objExposureRate.BaseRate,
                        objExposureRate.RateMaintenanceType, objExposureRate.LineOFBusiness, objExposureRate.OrgHierarchy);

                }
            }
            else
            {

                if (objExposureRate.ExpirationDate.Trim() == "" || objExposureRate.ExpirationDate == "0")
                {
                    sSQL.Length = 0;
                    sSQL.AppendFormat("UPDATE {0} SET DTTM_RCD_LAST_UPD = '{1}',", TABLENAME, objExposureRate.DttmRcdLastUpd);
                    sSQL.AppendFormat("UPDATED_BY_USER = '{0}',EXPOSURE_ID = {1}, STATE = {2}, AMOUNT = {3},",
                        objExposureRate.UpdatedByUser, objExposureRate.ExposureId, objExposureRate.State, objExposureRate.Amount);
                    sSQL.AppendFormat("FLAT_OR_PERCENT = {0},EFFECTIVE_DATE = {1}, EXPIRATION_DATE = NULL, FIXED_OR_PRORATE = {2}, BASE_RATE = {3},",
                       objExposureRate.ExpRateType, UTILITY.FormatDate(objExposureRate.EffectiveDate, true), objExposureRate.FixedOrProRate, objExposureRate.BaseRate);
                    sSQL.AppendFormat("LINE_OF_BUSINESS = {0},RATE_MAINTENANCE_TYPE = {1}, ORG_HIERARCHY = {2} WHERE EXP_RATE_ROWID = {3}",
                       objExposureRate.LineOFBusiness, objExposureRate.RateMaintenanceType, objExposureRate.OrgHierarchy, objExposureRate.ExpRateRowId);
                }
                else
                {
                    sSQL.Length = 0;
                    sSQL.AppendFormat("UPDATE {0} SET DTTM_RCD_LAST_UPD = '{1}',", TABLENAME, objExposureRate.DttmRcdLastUpd);
                    sSQL.AppendFormat("UPDATED_BY_USER = '{0}',EXPOSURE_ID = {1}, STATE = {2}, AMOUNT = {3},",
                        objExposureRate.UpdatedByUser, objExposureRate.ExposureId, objExposureRate.State, objExposureRate.Amount);
                    sSQL.AppendFormat("FLAT_OR_PERCENT = {0},EFFECTIVE_DATE = {1}, EXPIRATION_DATE = {2}, FIXED_OR_PRORATE = {3}, BASE_RATE = {4},",
                       objExposureRate.ExpRateType, UTILITY.FormatDate(objExposureRate.EffectiveDate, true), UTILITY.FormatDate(objExposureRate.ExpirationDate, true), objExposureRate.FixedOrProRate, objExposureRate.BaseRate);
                    sSQL.AppendFormat("LINE_OF_BUSINESS = {0},RATE_MAINTENANCE_TYPE = {1}, ORG_HIERARCHY = {2} WHERE EXP_RATE_ROWID = {3}",
                       objExposureRate.LineOFBusiness, objExposureRate.RateMaintenanceType, objExposureRate.OrgHierarchy, objExposureRate.ExpRateRowId);
                }
            }
        }

        /// <summary>
        /// Deletes Expense Rate record
        /// </summary>
        /// <param name="p_iExpRateRowId">Expense Rate ID</param>
        /// <returns>True for sucess and false for failure</returns>
        public bool Delete(int p_iRateRowId)
		{
            StringBuilder sSQL = new StringBuilder()  ;
			DbConnection objCon = null; 

			try
			{
                if (p_iRateRowId != 0)
                {
                    sSQL.AppendFormat("DELETE FROM {0} WHERE EXP_RATE_ROWID = {1}", TABLENAME, p_iRateRowId);
                    objCon = DbFactory.GetDbConnection(m_sConnectString);
                    objCon.Open();
                    objCon.ExecuteNonQuery(sSQL.ToString());

                    sSQL.Length = 0;
                    sSQL.AppendFormat("DELETE FROM {0} WHERE RATE_ROWID = {1}",RANGE_TABLENAME  ,p_iRateRowId);
                    objCon.ExecuteNonQuery(sSQL.ToString());
                }

				return true;
			}
			catch(RMAppException p_objRMExp)
			{
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ExpRateParms.Delete.Error", m_iClientId), p_objExp);   
			}
            finally
            {
                if (objCon != null)
                    objCon.Dispose();
            }

		}

        /// <summary>
        /// Deletes Range Rate record
        /// </summary>
        /// <param name="p_iRangeRateRowId">Range Rate ID</param>
        /// <returns>True for sucess and false for failure</returns>
        
        /// 
		public bool DeleteRange(int p_iRangeRateRowId)
		{
			StringBuilder sSQL = new StringBuilder();
			DbConnection objCon = null; 

			try
			{
                if (p_iRangeRateRowId > 0)
				{
                    sSQL.AppendFormat("DELETE FROM {0} WHERE RANGE_ROWID = {1}",RANGE_TABLENAME,  p_iRangeRateRowId);
					objCon = DbFactory.GetDbConnection(m_sConnectString);
					objCon.Open();
					objCon.ExecuteNonQuery(sSQL.ToString());
				}

				return true;
			}
			catch(RMAppException p_objRMExp)
			{
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ExpRateParms.Range.Delete.Error", m_iClientId), p_objExp);   
			}
            finally
            {
                if (objCon != null)
                    objCon.Dispose();
            }

		}


        /// <summary>
        /// Validate Exposure Rate data for the values passed
        /// </summary>
        /// <param name="p_objInputXMLDoc">
        ///		The sample input XML will be
        ///				<Document>
        ///					<ExpRates>
        ///						<amount>23</amount>
        ///						<exposureid>5266</exposureid>
        ///						<effectivedate>20050428</effectivedate>
        ///						<expirationdate>20050429</expirationdate>
        ///						<expratetype>5238</expratetype>
        ///						<state>5</state>
        ///						<fixedorprorate>5236</fixedorprorate>
        ///						<baserate>12</baserate>
        ///						<expraterowid>4</expraterowid> OR <expraterowid></expraterowid>(for new record)
        ///					</ExpRates>
        ///				</Document>
        /// </param>
        /// <returns>True for sucess and false for failure</returns>
        private bool Validate(XmlDocument p_objInputXMLDoc)
        {           
            XmlNodeList objRateRangeXMLNode;
            SortedList slRanges ;
            int iEndRange;
            int iBegRange;
            string sType ;
            int iEndRangePrev ;
            int iBegRangeNext;
            string sTmp ;
            try
            {
                p_objInputXMLDoc =  ValidateFirstStep(p_objInputXMLDoc);
                slRanges = new SortedList();
                objRateRangeXMLNode = p_objInputXMLDoc.SelectNodes("//Document/ExpRates/raterangelist/raterange");
                
                foreach (XmlNode objNode in objRateRangeXMLNode)
                {
                    sType = ((XmlElement)objNode).GetElementsByTagName("rangetype").Item(0).InnerText;
                    sType = sType.Substring(0, 1);
                    if (sType == "R")
                    {

                        sTmp = ((XmlElement)objNode).GetElementsByTagName("beginningrange").Item(0).InnerText;
                        sTmp = Conversion.ConvertStrToDouble(sTmp).ToString();
                        iBegRange = Conversion.CastToType<int>(sTmp, out BIsSucess);


                        sTmp = ((XmlElement)objNode).GetElementsByTagName("endrange").Item(0).InnerText;
                        sTmp = Conversion.ConvertStrToDouble(sTmp).ToString();
                        iEndRange = Conversion.CastToType<int>(sTmp, out BIsSucess);


                        slRanges.Add(iBegRange, iEndRange);
                    }
                }
                for (int iCount = 0; iCount < slRanges.Count - 1; iCount++)
                {
                    iEndRangePrev = Conversion.CastToType<int>(slRanges.GetByIndex(iCount).ToString(), out BIsSucess);
                    iBegRangeNext = Conversion.CastToType<int>(slRanges.GetKey(iCount + 1).ToString(), out BIsSucess);

                    if (iEndRangePrev > iBegRangeNext)
                        throw new RMAppException(Globalization.GetString("ExpRateParms.Validate.RangeExist", m_iClientId));
                }
                return true;
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        public XmlDocument ValidateFirstStep(XmlDocument p_objInputXMLDoc)
        {
            XmlElement objExpRatesXMLEle;
            DbReader objDBReader;
            LocalCache objLocalCache;
            StringBuilder sSQL;
            string sExpRateRowId ;
            string sExposureId ;
            string sState ;
            string sEffectiveDate;
            string sExpirationDate ;
            bool bIsReaderHasRows = false;
            string sRateMaintType;
            int iRateMaintTypeCodeID ;
            string sLOB ;
            Dictionary<string, string> param = new Dictionary<string, string>();

            objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");

            sExpRateRowId = objExpRatesXMLEle.GetElementsByTagName("expraterowid").Item(0).InnerText;
            sExposureId = objExpRatesXMLEle.GetElementsByTagName("exposureid").Item(0).Attributes[0].Value;
            sState = objExpRatesXMLEle.GetElementsByTagName("state").Item(0).Attributes[0].Value;
            sEffectiveDate = objExpRatesXMLEle.GetElementsByTagName("effectivedate").Item(0).InnerText;
            sExpirationDate = objExpRatesXMLEle.GetElementsByTagName("expirationdate").Item(0).InnerText;
            sRateMaintType = objExpRatesXMLEle.GetElementsByTagName("RateMaintenanceType").Item(0).InnerText;
            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings);
            iRateMaintTypeCodeID = objLocalCache.GetCodeId(sRateMaintType.Trim(), RATE_TYPE_CODE_TABLENAME);
            sLOB = objExpRatesXMLEle.GetElementsByTagName("LINEOFBUSINESS").Item(0).Attributes[0].Value;

            sSQL = GetExpRateQuery(sExpirationDate, sExposureId, sState, iRateMaintTypeCodeID, sLOB);

            if (string.IsNullOrEmpty(sExpirationDate))
            {
                objDBReader = DbFactory.GetDbReader(m_sConnectString, sSQL.ToString());
                while (objDBReader.Read())
                {
                    bIsReaderHasRows = true;

                    if (objDBReader["EXP_RATE_ROWID"].ToString() != sExpRateRowId)
                    {
                        ExecuteExpRateQuery(sRateMaintType);
                    }
                    else
                    {
                        sSQL = GetExpRateSubQuery(sExpirationDate, sExposureId, sState, iRateMaintTypeCodeID, sLOB, sEffectiveDate);
                        ExecuteExpRateSubQuery(sExpRateRowId, sSQL, sRateMaintType, true);
                        
                    }
                }
                objDBReader.Close();        
            }
            else
            {      
                objDBReader = DbFactory.GetDbReader(m_sConnectString, sSQL.ToString());
                while (objDBReader.Read())
                {
                    bIsReaderHasRows = true;

                    if (objDBReader["EXP_RATE_ROWID"].ToString() != sExpRateRowId)
                    {
                        param.Add("sExpRateRowId", sExpRateRowId);
                        param.Add("sExposureId", sExposureId);
                        param.Add("sState", sState);
                        param.Add("sEffectiveDate", sEffectiveDate);
                        Validatedates(objDBReader, param, sExpirationDate, sRateMaintType, iRateMaintTypeCodeID, sLOB);
                    }
                    else
                    {
                        CheckCountEXPrate(sExposureId, sState, sEffectiveDate, sExpirationDate, sRateMaintType, iRateMaintTypeCodeID, sLOB);
                    }
                }
                objDBReader.Close();
            }

            if (!bIsReaderHasRows)
            {
                param.Add("sExpirationDate", sExpirationDate);
                param.Add("sExposureId", sExposureId);
                ExecuteReaderHasRows(param, sState, sEffectiveDate, sLOB, iRateMaintTypeCodeID, sExpRateRowId, sRateMaintType);
            }

            return p_objInputXMLDoc;
        }

        private void Validatedates(DbReader objDBReader, Dictionary<string,string> param, string sExpirationDate, string sRateMaintType, int iRateMaintTypeCodeID, string sLOB)
        {
            StringBuilder sSQL;
            if ((Conversion.ToDate(Conversion.GetDate(param["sEffectiveDate"])) >= Conversion.ToDate(objDBReader["EFFECTIVE_DATE"].ToString().Trim())) ||
                                        (Conversion.ToDate(Conversion.GetDate(sExpirationDate)) >= Conversion.ToDate(objDBReader["EFFECTIVE_DATE"].ToString().Trim())))
            {
                ExecuteExpRateQuery(sRateMaintType);
            }
            else
            {
                sSQL = GetExpRateSubQuery(sExpirationDate, param["sExposureId"], param["sState"], iRateMaintTypeCodeID, sLOB, param["sEffectiveDate"]);
                ExecuteExpRateSubQuery(param["sExpRateRowId"], sSQL, sRateMaintType, false);
            }
        }

        private void CheckCountEXPrate(string sExposureId, string sState, string sEffectiveDate, string sExpirationDate, string sRateMaintType, int iRateMaintTypeCodeID, string sLOB)
        {
            DbReader objTempDBReader;
            StringBuilder sSQL =new StringBuilder();

            sSQL.AppendFormat("SELECT COUNT(EXP_RATE_ROWID) FROM {0} WHERE EXPOSURE_ID = {1} AND STATE = {2}", TABLENAME, sExposureId, sState);
            sSQL.AppendFormat(" AND LINE_OF_BUSINESS = {0} AND EXPIRATION_DATE >= '{1}'", sLOB, Conversion.GetDate(sEffectiveDate));
            sSQL.AppendFormat(" AND RATE_MAINTENANCE_TYPE = {0} AND EFFECTIVE_DATE <= {1}", iRateMaintTypeCodeID, Conversion.GetDate(sExpirationDate));

            objTempDBReader = DbFactory.GetDbReader(m_sConnectString, sSQL.ToString());
            while (objTempDBReader.Read())
            {
                if (Conversion.CastToType<int>(objTempDBReader.GetValue(0).ToString(), out BIsSucess) > 0)
                {
                    ExecuteExpRateQuery(sRateMaintType);
                }
            }
            objTempDBReader.Close();
            
        }

        public XmlDocument GetExpRate(string sExpRateRowId, XmlDocument p_objInputXMLDoc)
        {
            LocalCache objLocalCache;
            string sValue;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
            XmlElement objElement;

            XmlElement objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");

            string sSQL = "SELECT * FROM " + TABLENAME + " WHERE EXP_RATE_ROWID= " + sExpRateRowId;
            DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL);

            if (objDbReader != null && objDbReader.Read())
            {
                objExpRatesXMLEle.GetElementsByTagName("amount").Item(0).InnerText = objDbReader["AMOUNT"].ToString();
                objExpRatesXMLEle.GetElementsByTagName("effectivedate").Item(0).InnerText = Claims.Common.Conversion.GetUIDate(objDbReader["EFFECTIVE_DATE"].ToString(), m_UserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);
                objExpRatesXMLEle.GetElementsByTagName("expirationdate").Item(0).InnerText = Claims.Common.Conversion.GetUIDate(objDbReader["EXPIRATION_DATE"].ToString(), m_UserLogin.objUser.NlsCode.ToString(), m_iClientId, localConfig, connectionStrings);

                objLocalCache = new LocalCache(m_sConnectString, m_iClientId, localConfig, connectionStrings);

                int iRateMaintenanceType = Conversion.CastToType<int>(Convert.ToString(objDbReader["RATE_MAINTENANCE_TYPE"]), out BIsSucess);
                string sRateMaintenanceType = objLocalCache.GetShortCode(iRateMaintenanceType);
                if (string.Compare(sRateMaintenanceType, "C") != 0)
                    objExpRatesXMLEle.GetElementsByTagName("baserate").Item(0).InnerText = objDbReader["BASE_RATE"].ToString();

                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("LINEOFBUSINESS").Item(0);
                sValue = objDbReader["LINE_OF_BUSINESS"].ToString();
                objLocalCache.GetCodeInfo(Conversion.CastToType<int>(sValue, out BIsSucess), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);



                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("OrgHierarchyCode").Item(0);
                sValue = objDbReader["ORG_HIERARCHY"].ToString();
                objLocalCache.GetOrgInfo(Conversion.CastToType<int>(sValue, out BIsSucess), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);

                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("expratetype").Item(0);
                sValue = objDbReader["FLAT_OR_PERCENT"].ToString();
                objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(sValue), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);

                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("fixedorprorate").Item(0);
                sValue = objDbReader["FIXED_OR_PRORATE"].ToString();
                objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(sValue), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);

                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("exposureid").Item(0);
                sValue = objDbReader["EXPOSURE_ID"].ToString();
                objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(sValue), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);

                objElement = (XmlElement)objExpRatesXMLEle.GetElementsByTagName("state").Item(0);
                sValue = objDbReader["STATE"].ToString();
                objLocalCache.GetStateInfo(Conversion.ConvertStrToInteger(sValue), ref sShortCode, ref sDesc);
                objElement.InnerText = sShortCode + " " + sDesc;
                objElement.SetAttribute("codeid", sValue);
            }
            if (objDbReader != null)
                objDbReader.Close();

            return p_objInputXMLDoc;
        }

        public StringBuilder GetExpRateQuery(string sExpirationDate,string sExposureId,string sState,int iRateMaintTypeCodeID,string sLOB)
        {
            StringBuilder sSQL = new StringBuilder();
            if (string.IsNullOrEmpty(sExpirationDate))
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("SELECT EXP_RATE_ROWID FROM {0} WHERE EXPOSURE_ID = {1} AND STATE = {2} AND", TABLENAME, sExposureId, sState);
                sSQL.AppendFormat(" RATE_MAINTENANCE_TYPE = {0} AND LINE_OF_BUSINESS = {1} AND EXPIRATION_DATE IS NULL ", iRateMaintTypeCodeID, sLOB);
            }
            else
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("SELECT EXP_RATE_ROWID,EFFECTIVE_DATE FROM {0} WHERE EXPOSURE_ID = {1} AND STATE = {2} AND", TABLENAME, sExposureId, sState);
                sSQL.AppendFormat(" RATE_MAINTENANCE_TYPE = {0} AND LINE_OF_BUSINESS = {1} AND EXPIRATION_DATE IS NULL ", iRateMaintTypeCodeID, sLOB);
            }
            return sSQL;
        }

        public StringBuilder GetExpRateSubQuery(string sExpirationDate, string sExposureId, string sState, int iRateMaintTypeCodeID, string sLOB , string sEffectiveDate)
        {
            StringBuilder sSQL = new StringBuilder();
            if (string.IsNullOrEmpty(sExpirationDate))
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("SELECT COUNT(EXP_RATE_ROWID) FROM {0} WHERE EXPOSURE_ID = {1} AND STATE = {2}", TABLENAME, sExposureId, sState);
                sSQL.AppendFormat(" AND LINE_OF_BUSINESS = {0} AND EXPIRATION_DATE >= '{1}'", sLOB, Conversion.GetDate(sEffectiveDate));
                sSQL.AppendFormat(" AND RATE_MAINTENANCE_TYPE = {0}", iRateMaintTypeCodeID);
            }
            else
            {
                sSQL.Length = 0;
                sSQL.AppendFormat("SELECT EXP_RATE_ROWID FROM {0} WHERE EXPOSURE_ID = {1}", TABLENAME, sExposureId);
                sSQL.AppendFormat(" AND STATE = {0} AND EXPIRATION_DATE >= '{1}' AND LINE_OF_BUSINESS = {2}", sState, Conversion.GetDate(sEffectiveDate), sLOB);
                sSQL.AppendFormat(" AND RATE_MAINTENANCE_TYPE = {0} AND EFFECTIVE_DATE <= {1}", iRateMaintTypeCodeID, Conversion.GetDate(sExpirationDate));
            }
            return sSQL;
        }

        public void ExecuteExpRateQuery( string sRateMaintType)
        {
                switch (sRateMaintType)
                {
                    case "E":
                        throw new RMAppException(Globalization.GetString("ExpRateParms.Exposure.Validate.AlreadyExistsWithNoExpDate", m_iClientId));
                    case "C":
                        throw new RMAppException(Globalization.GetString("ExpRateParms.Coverage.Validate.AlreadyExistsWithNoExpDate", m_iClientId));
                    case "U":
                        throw new RMAppException(Globalization.GetString("ExpRateParms.UAR.Validate.AlreadyExistsWithNoExpDate", m_iClientId));
                }
        }

        public void ExecuteExpRateSubQuery(string sExpRateRowId,StringBuilder sSQL, string sRateMaintType ,bool Isfirst)
        {
            DbReader objTempDBReader = DbFactory.GetDbReader(m_sConnectString, sSQL.ToString());
            while (objTempDBReader.Read())
            {
                if (!Isfirst)
                {
                    if (objTempDBReader["EXP_RATE_ROWID"].ToString() != sExpRateRowId)
                    {
                        ExecuteExpRateQuery(sRateMaintType);
                    }
                }
                else
                {
                    if (Conversion.CastToType<int>(objTempDBReader.GetValue(0).ToString(), out BIsSucess) > 0)
                    {
                        ExecuteExpRateQuery(sRateMaintType);
                    }
                }
            }
            objTempDBReader.Close();
        }

        public void ExecuteReaderHasRows(Dictionary<string,string> param, string  sState , string sEffectiveDate,string sLOB,int iRateMaintTypeCodeID , string sExpRateRowId,string sRateMaintType)
        {
            DbReader objTempDBReader;
            StringBuilder sSQL= new StringBuilder();

            if (string.IsNullOrEmpty(param["sExpirationDate"]))
            {
                sSQL.AppendFormat("SELECT EXP_RATE_ROWID FROM {0} WHERE EXPOSURE_ID = {1}", TABLENAME, param["sExposureId"]);
                sSQL.AppendFormat(" AND STATE = {0} AND EXPIRATION_DATE >= '{1}'", sState, Conversion.GetDate(sEffectiveDate));
            }
            else
            {
                sSQL.AppendFormat("SELECT EXP_RATE_ROWID FROM {0} WHERE EXPOSURE_ID = {1} AND STATE = {2}", TABLENAME, param["sExposureId"], sState);
                sSQL.AppendFormat(" AND EXPIRATION_DATE >= {0} ", Conversion.GetDate(sEffectiveDate));
                sSQL.AppendFormat(" AND LINE_OF_BUSINESS = {0} ", sLOB);
                sSQL.AppendFormat(" AND RATE_MAINTENANCE_TYPE = {0} AND EFFECTIVE_DATE <= {1}", iRateMaintTypeCodeID, Conversion.GetDate(param["sExpirationDate"]));
            }

            objTempDBReader = DbFactory.GetDbReader(m_sConnectString, sSQL.ToString());
            while (objTempDBReader.Read())
            {
                if (objTempDBReader["EXP_RATE_ROWID"].ToString() != sExpRateRowId)
                {
                    ExecuteExpRateQuery(sRateMaintType);
                }
            }
            objTempDBReader.Close();
        }

        public XmlDocument GetRangeList(XmlDocument p_objInputXMLDoc, ExposureRate objRates)
        {
            XmlElement objExpRatesRangeXMLEle;
            XmlElement objExpRatesXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document/ExpRates");
            XmlElement objExpRangeListXMLEle = (XmlElement)objExpRatesXMLEle.SelectSingleNode("//Document/ExpRates/raterangelist");
            foreach (RateRange objRateRange in objRates.RateRangeList)
            {
                objExpRatesRangeXMLEle = (XmlElement)p_objInputXMLDoc.ImportNode(UTILITY.GetNewElement("raterange"), false);

                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("addedbyuser", objRateRange.AddedByUser), true));
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("dttmrcdadded", objRateRange.DttmRcdAdded), true));
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("updatedbyuser", objRateRange.UpdatedByUser), true));
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("dttmrcdlastupd", objRateRange.DttmRcdLastUpd), true));
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("rangetype", string.Format("{0:C}", objRateRange.RangeType)), true));

                string sExpRateType = objExpRatesXMLEle.GetElementsByTagName("expratetype").Item(0).InnerText;
                sExpRateType = sExpRateType.Substring(0, 1);
                CheckExpRateType(p_objInputXMLDoc, objExpRatesRangeXMLEle, objRateRange, sExpRateType);

                if (string.IsNullOrEmpty(objRateRange.BeginningRange))
                {
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("beginningrange", string.Format("{0:C}", "")), true));
                }
                else
                {
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("beginningrange", string.Format("{0:C}", objRateRange.BeginningRange)), true));
                }
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("raterangerowid", objRateRange.RangeRowId.ToString()), true));
                if (string.IsNullOrEmpty(objRateRange.EndRange))
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("endrange", string.Format("{0:C}", "")), true));
                else
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("endrange", string.Format("{0:C}", objRateRange.EndRange)), true));

                objExpRangeListXMLEle.AppendChild(objExpRatesRangeXMLEle);
            }
            return p_objInputXMLDoc;
        }

        private void CheckExpRateType(XmlDocument p_objInputXMLDoc, XmlElement objExpRatesRangeXMLEle, RateRange objRateRange, string sExpRateType)
        {
            if (string.Compare(sExpRateType, "F") == 0)
            {
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("modifier", objRateRange.Modifier.ToString()), true));
                if (string.IsNullOrEmpty(objRateRange.BeginningRange))
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("Deductible", objRateRange.Deductible.ToString()), true));
                else
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("Deductible", ""), true));
            }
            else
            {
                objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("modifier", objRateRange.Modifier.ToString() + "%"), true));
                if (string.IsNullOrEmpty(objRateRange.BeginningRange))
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("Deductible", objRateRange.Deductible.ToString() + "%"), true));
                else
                    objExpRatesRangeXMLEle.AppendChild(p_objInputXMLDoc.ImportNode(UTILITY.GetNewEleWithValue("Deductible", string.Format("{0:C}", "")), true));
            }
        }
    }


	/// <summary>
	///Purpose	:   This class works as a container class for "SYS_POL_EXP_RATES" table
	/// </summary>
	public class ExposureRate
	{
        

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        readonly ConnectionStrings connectionStrings;

        public ExposureRate(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        /// <summary>
        /// Stores the RateRangeList value MITS 18231
        /// </summary>
        private RateRangeList m_objRateRangeList = null;
        readonly int m_iClientId;

        /// <summary>
        /// Read/Write property for ExpRateRowId
        /// </summary>
        internal int ExpRateRowId { get; set; } = 0;

        /// <summary>
        /// Read/Write property for ExposureId
        /// </summary>
        internal int ExposureId { get; set; } = 0;

        /// <summary>
        /// Added By Tushar Agarwal for VACo
        /// Read/Write property for Org-Hierarchy

        /// </summary>
        internal int OrgHierarchy
        {
            get;
            set;
        }
        /// <summary>
        /// Read/Write property for State
        /// </summary>
        internal int State { get; set; } = 0;

        /// <summary>
        /// Read/Write property for Amount
        /// </summary>
        internal double Amount { get; set; } = 0.0;

        /// <summary>
        /// Read/Write property for ExpRateType
        /// </summary>
        internal int ExpRateType { get; set; } = 0;

        /// <summary>
        /// Read/Write property for BaseRate
        /// </summary>
        internal double BaseRate { get; set; } = 0.0;

        /// <summary>
        /// Read/Write property for EffectiveDate
        /// </summary>
        internal string EffectiveDate { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for ExpirationDate
        /// </summary>
        internal string ExpirationDate { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for AddedByUser
        /// </summary>
        internal string AddedByUser { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for DttmRcdAdded
        /// </summary>
        internal string DttmRcdAdded { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for UpdatedByUser
        /// </summary>
        internal string UpdatedByUser { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for DttmRcdLastUpd
        /// </summary>
        internal string DttmRcdLastUpd { get; set; } = string.Empty;

        /// <summary>
        /// Read/Write property for FixedOrProRate
        /// </summary>
        internal int FixedOrProRate { get; set; } = 0;

        /// <summary>
        /// Read/Write property for DataChanged
        /// </summary>
        internal bool DataChanged { get; set; } = false;
        ///<summary>
        ///Added By Tushar to Read/Write Line of Business
        ///MITS 18231
        ///</Summary>
        internal Int32 LineOFBusiness
        {
            get;

            set;
            
        }

        ///<summary>
        ///Added By Tushar to Read/Write Rate Maintenance Type
        ///MITS 18231
        ///</Summary>
        internal Int32 RateMaintenanceType
        {
            get;

            set;

        }

        /// <summary>
        /// Read/Write property for Range

        /// </summary>
        internal double Range { get; set; } = 0.0;
        /// <summary>
        /// Read/Write property for RateRowid

        /// </summary>
        internal int RateRowId { get; set; } = 0;
        /// <summary>
        /// Read/Write property for ConnectionString

        /// </summary>
        internal string ConnectionString { get; set; } = string.Empty;
        /// <summary>
        /// Read property for RateRangeList

        /// </summary>
        internal RateRangeList RateRangeList
        {
            get
            {
                if (m_objRateRangeList == null)
                {
                    m_objRateRangeList = new RateRangeList(ConnectionString, m_iClientId, configKeys, connectionStrings)
                    {
                        Parent = this,
                        RateRowid = RateRowId
                    };
                    if (RateRowId != 0)
                        m_objRateRangeList.LoadData();
                }
                return m_objRateRangeList;
            }
        }
	}
}
