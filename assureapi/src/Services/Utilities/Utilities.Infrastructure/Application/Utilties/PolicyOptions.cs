
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Xml;
using Claims.Common;
using Claims.Db;
using Claims.Security;
using Claims.ExceptionTypes;
using System.Globalization;
using System.Threading;
using Claims.Models;
using Claims.Cache;
using Utilities = Claims.Common.Utilities;
using Conversion = Claims.Common.Conversion;
using System.Text;
using System.Collections.Generic;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Fetches PolicyOptions Data.
    /// </summary>
    public class PolicyOptions
    {
        /// <summary>
        /// Root tag
        /// </summary>
        private const string ROOT_TAG = "<Document></Document>";

        /// <summary>
        /// Private constant variable to store TableName
        /// </summary>
        private const string TABLENAME = "SYS_POL_OPTIONS";

        /// <summary>
        /// Connection String
        /// </summary>
        private readonly string m_sConnectString ;

        /// <summary>
        /// Name of the Code Table for finding the code id 
        /// </summary>
        private const string CODE_TABLENAME = "RATE_MAINTENANCE_TYPE";

        /// <summary>
        /// Private variable to store user name
        /// </summary>
        private readonly string m_sUserName ;

        /// <summary>
        /// userLogin
        /// </summary>
        readonly UserLogin m_oUserLogin = null;

        private readonly int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnectString"></param>
        public PolicyOptions(string p_sLoginName, string p_sConnectString, int p_iClientId, UserLogin p_UserLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sUserName = p_sLoginName;
            m_sConnectString = p_sConnectString;
            m_iClientId = p_iClientId;
            m_oUserLogin = p_UserLogin;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }

        #region "LoadData"
        #region "Output XML"
        ///	<Document>
        ///		<DiscountsList>
        ///			<ListHeader>
        ///				<discountname>Discount Name</discountname>
        ///				<lob>GL</lob>
        ///				<state>AC</state>
        ///				<discounttype>F</discounttype>
        ///				<amount>$34.00</amount>
        ///				<effectivedate>3/5/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>3/8/2005 12:00:00 AM</expirationdate>
        ///				<discountrowid>1</discountrowid>
        ///				<tag>AnuragTest,5188,73,34,5237,3/5/2005 12:00:00 AM,3/8/2005 12:00:00 AM,1</tag>
        ///			</ListHeader>
        ///			<option>
        ///				<discountname>asa</discountname>
        ///				<lob>GL</lob>
        ///				<state>AC</state>
        ///				<discounttype>F</discounttype>
        ///				<amount>$0.00</amount>
        ///				<effectivedate>3/16/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>1/1/0001 12:00:00 AM</expirationdate>
        ///				<discountrowid>2</discountrowid>
        ///				<tag>asa,5188,73,0,5237,3/16/2005 12:00:00 AM,1/1/0001 12:00:00 AM,2</tag>
        ///			</option>
        ///		</DiscountsList>
        ///		<PolOptRowId></PolOptRowId>
        ///		<RoundAmounts>0</RoundAmounts>
        ///		<UseYear>1</UseYear>
        ///		<Placement enabled="1">5239</Placement>
        ///		<ExpConstList>
        ///			<option>
        ///				<use>Y</use>
        ///				<lob>GL</lob>
        ///				<state>AC</state>
        ///				<expcontype>F</expcontype>
        ///				<amount>$23.00</amount>
        ///				<effectivedate>4/6/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>4/18/2005 12:00:00 AM</expirationdate>
        ///				<expconrowid>1</expconrowid>
        ///				<tag>True,5188,73,23,5237,4/6/2005 12:00:00 AM,4/18/2005 12:00:00 AM,1</tag>
        ///			</option>
        ///		</ExpConstList>
        ///		<TierList>
        ///			<option>
        ///				<use>Y</use>
        ///				<tiername>Modified Premium</tiername>
        ///				<lob>\" \"</lob>
        ///				<state></state>
        ///				<effectivedate>1/1/0001 12:00:00 AM</effectivedate>
        ///				<expirationdate>1/1/0001 12:00:00 AM</expirationdate>
        ///				<applicablelevel></applicablelevel>
        ///				<disctierrowid>1</disctierrowid>
        ///				<tag>True,0,0,1/1/0001 12:00:00 AM,1/1/0001 12:00:00 AM,,1</tag>
        ///			</option>
        ///			<option>
        ///				<use>Y</use>
        ///				<tiername>ffsd</tiername>
        ///				<lob>WC</lob>
        ///				<state>AR</state>
        ///				<effectivedate>3/16/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>4/20/2005 12:00:00 AM</expirationdate>
        ///				<applicablelevel>Modified Premium</applicablelevel>
        ///				<disctierrowid>5</disctierrowid>
        ///				<tag>True,5187,5,3/16/2005 12:00:00 AM,4/20/2005 12:00:00 AM,Modified Premium,5</tag>
        ///			</option>
        ///			<option>
        ///				<use>N</use>
        ///				<tiername>zxc</tiername>
        ///				<lob>GL</lob>
        ///				<state>AZ</state>
        ///				<effectivedate>4/22/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>4/28/2005 12:00:00 AM</expirationdate>
        ///				<applicablelevel>Modified Premium</applicablelevel>
        ///				<disctierrowid>6</disctierrowid>
        ///				<tag>False,5188,4,4/22/2005 12:00:00 AM,4/28/2005 12:00:00 AM,Modified Premium,6</tag>
        ///			</option>
        ///		</TierList>
        ///		<ThresholdsList>
        ///			<option>
        ///				<use>Y</use>
        ///				<lob>WC</lob>
        ///				<state>AL</state>
        ///				<amount>$23.00</amount>
        ///				<effectivedate>3/2/2005 12:00:00 AM</effectivedate>
        ///				<expirationdate>3/3/2005 12:00:00 AM</expirationdate>
        ///				<thresholdrowid>1</thresholdrowid>
        ///				<tag>True,5187,1,23,3/2/2005 12:00:00 AM,3/3/2005 12:00:00 AM,1</tag>
        ///			</option>
        ///		</ThresholdsList>
        ///		<RenewalInfoList>
        ///			<option>
        ///				<lob>GL</lob>
        ///				<state>AK</state>
        ///				<termlength>$1.00</termlength>
        ///				<termcode>D</termcode>
        ///				<renewalinforowid>1</renewalinforowid>
        ///				<tag>5188,2,1,5220,1</tag>
        ///			</option>
        ///		</RenewalInfoList>
        ///		<DiscountsSetUpList>
        ///			<option>
        ///				<use></use>
        ///				<discountname></discountname>
        ///				<lob></lob>
        ///				<state></state>
        ///				<applicablelevel></applicablelevel>
        ///				<useredit></useredit>
        ///				<seldiscrowid></seldiscrowid>
        ///				<tag></tag>
        ///			</option>
        ///		</DiscountsSetUpList>
        ///		<ExpRatesList>
        ///			<option>
        ///				<exposurecode></exposurecode>
        ///				<exposuredescription></exposuredescription>
        ///				<state></state>
        ///				<flatorpercent></flatorpercent>
        ///				<amount></amount>
        ///				<fixedorprorate></fixedorprorate>
        ///				<baserate></baserate>
        ///				<effectivedate></effectivedate>
        ///				<expirationdate></expirationdate>
        ///				<expraterowid></expraterowid>
        ///				<tag></tag>
        ///			</option>
        ///		</ExpRatesList>
        ///	</Document>
        #endregion
        /// <summary>
        /// Loads data for Polcyoptions
        /// </summary>
        /// <returns>XML Doc with data</returns>
        public XmlDocument LoadData()
        {
            XmlDocument objXMLDocument = null;
            LocalCache objLocalCache = null;

            try
            {
                string culture = CommonFunctions.GetCulture(0, CommonFunctions.NavFormType.None, m_sConnectString);
                Thread.CurrentThread.CurrentCulture = new CultureInfo(culture, false);
                objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                objXMLDocument = new XmlDocument();
                objXMLDocument.LoadXml(ROOT_TAG);

                //load Discount List
                DiscountList(objXMLDocument);

                //load pol options info
                PolOptionsInfo(objXMLDocument);

                //initialize expense constant list view
                ExpenseConstantList(objXMLDocument);

                //initialize discount tier list view
                DiscountTierList(objXMLDocument);

                //initialize threshold list view
                ThresholdList(objXMLDocument);

                //Initialise  Tax list 
                TaxList(objXMLDocument);

                //initialize renewal info list view
                RenewalInfoList(objXMLDocument);

                //initialize Rate Set Up List view
                RateSetupList(objXMLDocument);

                //initialize Discounts Set Up List view
                DicountSetUpList(objXMLDocument);

                //initialize exp rates list view
                ExpRatesList(objXMLDocument);

                //initialize Coverage list view
                CoverageList(objXMLDocument);

                //initialize UAR list view
                UARList(objXMLDocument);
                //End
                return objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyOptions.LoadData.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objXMLDocument = null;
                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
        }
        #endregion

        #region "Save"

        /// <summary>
        /// Saves Policy Options Record
        /// </summary>
        /// <param name="p_objInputXMLDoc">
        ///		The sample input XML will be
        ///		<Document>
        ///			<PolOptRowId></PolOptRowId>
        ///			<RoundAmounts>0</RoundAmounts>
        ///			<UseYear>1</UseYear>
        ///			<Placement>5239</Placement>
        ///		</Document>
        /// </param>
        /// <returns>True for sucess and false for failure</returns>
        public bool Save(XmlDocument p_objInputXMLDoc)
        {
            string sPolOptRowId = "";
            PolOptions objPolOptions = null;
            bool bIsNew = false;
            XmlElement objPolOptXMLEle = null;
            StringBuilder sbSQL = new StringBuilder();
            Dictionary<string, object> dictParams = null;

            try
            {
                dictParams = new Dictionary<string, object>();
                objPolOptions = new PolOptions();
                objPolOptXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document");
                sPolOptRowId = objPolOptXMLEle.GetElementsByTagName("PolOptRowId").Item(0).InnerText;

                if (sPolOptRowId == "0")
                {
                    bIsNew = true;
                    objPolOptions.PolOptRowId = Claims.Common.Utilities.GetNextUID(m_sConnectString, TABLENAME, m_iClientId);
                }
                else
                    objPolOptions.PolOptRowId = Conversion.ConvertStrToInteger(sPolOptRowId);

                objPolOptions.UpdatedByUser = m_sUserName;
                objPolOptions.DttmRcdLastUpd = Conversion.GetDateTime(DateTime.Now.ToString("yyyyMMddHHmmss"));
                if (objPolOptXMLEle.GetElementsByTagName("RoundAmounts").Item(0).InnerText == "True")
                {
                    objPolOptions.RoundAmounts = true;
                }
                else
                {
                    objPolOptions.RoundAmounts=false;
                }
                if (objPolOptXMLEle.GetElementsByTagName("UseYear").Item(0).InnerText == "True")
                {
                    objPolOptions.UseYear = true;
                }
                else
                {
                    objPolOptions.UseYear = false;
                }
                if(objPolOptXMLEle.GetElementsByTagName("AuditPolicy").Item(0).InnerText == "True")
                {
                    objPolOptions.AuditCancelledPolicy = true;
                }
                else
                {
                    objPolOptions.AuditCancelledPolicy = false;
                }
                objPolOptions.Placement = Conversion.ConvertStrToInteger(objPolOptXMLEle.GetElementsByTagName("Placement").Item(0).Attributes["codeid"].Value);

                dictParams.Add("TABLENAME", TABLENAME);
                dictParams.Add("POL_OPT_ROWID", objPolOptions.PolOptRowId);
                dictParams.Add("ADDED_BY_USER", objPolOptions.AddedByUser);
                dictParams.Add("DTTM_RCD_ADDED", objPolOptions.DttmRcdAdded);
                dictParams.Add("DTTM_RCD_LAST_UPD", objPolOptions.DttmRcdLastUpd);
                dictParams.Add("UPDATED_BY_USER", objPolOptions.UpdatedByUser);
                dictParams.Add("ROUND_AMTS_FLAG", objPolOptions.RoundAmounts);
                dictParams.Add("USE_YEAR_FLAG", objPolOptions.UseYear);
                dictParams.Add("PLACEMENT", objPolOptions.Placement);
                dictParams.Add("AUDIT_CANCELLED_POLICY", objPolOptions.AuditCancelledPolicy);

                if (bIsNew)
                {
                    sbSQL.Append("INSERT INTO ~TABLENAME~ VALUES(~POL_OPT_ROWID~,~ADDED_BY_USER~,~DTTM_RCD_ADDED~,~DTTM_RCD_LAST_UPD~,~UPDATED_BY_USER~,~ROUND_AMTS_FLAG~,~USE_YEAR_FLAG,PLACEMENT~,~AUDIT_CANCELLED_POLICY~");
                }
                else
                {
                    sbSQL.Append("UPDATE ~TABLENAME~ SET DTTM_RCD_LAST_UPD = ~DTTM_RCD_LAST_UPD~ ,                        UPDATED_BY_USER = ~UPDATED_BY_USER~ , ROUND_AMTS_FLAG = ~ROUND_AMTS_FLAG~ , USE_YEAR_FLAG = ~USE_YEAR_FLAG~ , PLACEMENT = ~PLACEMENT~ , AUDIT_CANCELLED_POLICY = ~AUDIT_CANCELLED_POLICY~ WHERE POL_OPT_ROWID = ~POL_OPT_ROWID~");
                }
                using (DbConnection objCon = DbFactory.GetDbConnection(m_sConnectString))
                {
                    objCon.Open();
                    objCon.ExecuteNonQuery(sbSQL.ToString());
                }
                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("PolicyOptions.Save.Error", m_iClientId), p_objExp);
            }

        }

        /// <summary>
        /// Deletes the Lists records
        /// </summary>
        /// <param name="p_objInputXMLDoc">
        ///		The sample input XML will be
        ///		<Document>
        ///			<DeletionListName></DeletionListName>
        ///			<DeletionId></DeletionId>
        ///		</Document>
        /// </param>
        /// <returns>True for sucess and false for failure</returns>
        public bool Delete(XmlDocument p_objInputXMLDoc)
        {
            string sListName = "";
            int iListRowId = 0;
            XmlElement objPolOptXMLEle = null;

            DiscountList objDiscountList = null;
            ExpConParms objExpConParms = null;
            TaxParms objTaxParms = null;
            DiscTier objDiscTier = null;
            MinBillThreshold objMinBillThreshold = null;
            RenewalInfo objRenewalInfo = null;
            SelectedDisc objSelectedDisc = null;
            ExpRateParms objExpRateParms = null;
            int iISRateSetup = 0;

            try
            {
                objPolOptXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//Document");

                sListName = objPolOptXMLEle.GetElementsByTagName("DeletionListName").Item(0).InnerText;
                iListRowId = Conversion.ConvertStrToInteger(objPolOptXMLEle.GetElementsByTagName("DeletionId").Item(0).InnerText);
                iISRateSetup = Conversion.ConvertStrToInteger(objPolOptXMLEle.GetElementsByTagName("ISRateSetUp").Item(0).InnerText);

                switch (sListName.ToLower())
                {
                    case "discountslist":
                        objDiscountList = new DiscountList(m_sConnectString, m_iClientId, m_oUserLogin, configKeys, connectionStrings);
                        objDiscountList.Delete(iListRowId);
                        break;
                    case "expconstlist":
                        objExpConParms = new ExpConParms(m_sUserName, m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objExpConParms.Delete(iListRowId);
                        break;
                    case "tierlist":
                        objDiscTier = new DiscTier(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objDiscTier.Delete(iListRowId);
                        break;
                    case "thresholdslist":
                        objMinBillThreshold = new MinBillThreshold(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objMinBillThreshold.Delete(iListRowId);
                        break;
                    case "renewalinfolist":
                        objRenewalInfo = new RenewalInfo(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objRenewalInfo.Delete(iListRowId);
                        break;
                    case "discountssetuplist":
                    case "ratesetuplist":
                        objSelectedDisc = new SelectedDisc(m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objSelectedDisc.Delete(iListRowId, iISRateSetup);
                        break;
                    case "covrateslist":
                    case "exprateslist":
                        objExpRateParms = new ExpRateParms(m_sUserName, m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objExpRateParms.Delete(iListRowId);
                        break;

                    case "policytaxlist":
                        objTaxParms = new TaxParms(m_sUserName, m_sConnectString, m_iClientId, configKeys, connectionStrings);
                        objTaxParms.Delete(iListRowId);
                        break;
                }

                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("PolicyOptions.Delete.Error", m_iClientId), p_objExp);
            }
            finally
            {
                if (objPolOptXMLEle != null)
                    objPolOptXMLEle = null;
                if (objDiscountList != null)
                    objDiscountList = null;
                if (objExpConParms != null)
                    objExpConParms = null;
                if (objDiscTier != null)
                    objDiscTier = null;
                if (objMinBillThreshold != null)
                    objMinBillThreshold = null;
                if (objRenewalInfo != null)
                    objRenewalInfo = null;
                if (objSelectedDisc != null)
                    objSelectedDisc = null;
                if (objExpRateParms != null)
                    objExpRateParms = null;
            }
        }

        #endregion
        #region Added pagination on the Policy setup grid
        /// <summary>
        /// Stores the PageSize of the Term Info Grid
        /// </summary>
        private int m_iTermPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Term Info Grid
        /// </summary>
        private int m_iTermCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Expense Constant Grid
        /// </summary>
        private int m_iExpConstPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Min Bill Threshold Grid
        /// </summary>
        private int m_iExpConstCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Min Bill Threshold Grid
        /// </summary>
        private int m_iMinBillPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Expense Constant Grid
        /// </summary>
        private int m_iMinBillCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Policy Tax Grid
        /// </summary>
        private int m_iPolTaxPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Policy Tax Info Grid
        /// </summary>
        private int m_iPolTaxCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Discount Surcharge Grid
        /// </summary>
        private int m_iDiscountPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Discount Surcharge  Grid
        /// </summary>
        private int m_iDiscountCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Exposure Rate Grid
        /// </summary>
        private int m_iExpRatesPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Exposure Rate Grid
        /// </summary>
        private int m_iExpRatesCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Coverages Grid
        /// </summary>
        private int m_iCoveragePageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Coverages Grid
        /// </summary>
        private int m_iCoverageCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Unit at Risk Grid
        /// </summary>
        private int m_iUARPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Unit at Risk Grid
        /// </summary>
        private int m_iUARCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Tier Grid
        /// </summary>
        private int m_iTierPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Tier Grid
        /// </summary>
        private int m_iTierCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Discount Tier mapping Grid
        /// </summary>
        private int m_iDisTierPageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Discount Tier mapping Grid
        /// </summary>
        private int m_iDisTierCurrentPage = 0;

        /// <summary>
        /// Stores the PageSize of the Rate Grid
        /// </summary>
        private int m_iRatePageSize = 0;

        /// <summary>
        /// Stores the Current Page of the Rate Grid
        /// </summary>
        private int m_iRateCurrentPage = 0;


        //term Info setup

        public int TermPageSize
        {
            get { return m_iTermPageSize; }
            set { m_iTermPageSize = value; }
        }

        public int TermCurrentPage
        {
            get { return m_iTermCurrentPage; }
            set { m_iTermCurrentPage = value; }
        }

        //expense Constant Setup
        public int ExpConstPageSize
        {
            get { return m_iExpConstPageSize; }
            set { m_iExpConstPageSize = value; }
        }

        public int ExpConstCurrentPage
        {
            get { return m_iExpConstCurrentPage; }
            set { m_iExpConstCurrentPage = value; }
        }

        //Minimum Bill Threshhold setup
        public int MinBillPageSize
        {
            get { return m_iMinBillPageSize; }
            set { m_iMinBillPageSize = value; }
        }

        public int MinBillCurrentPage
        {
            get { return m_iMinBillCurrentPage; }
            set { m_iMinBillCurrentPage = value; }
        }

        //Policy Tax Setup
        public int PolTaxPageSize
        {
            get { return m_iPolTaxPageSize; }
            set { m_iPolTaxPageSize = value; }
        }

        public int PolTaxCurrentPage
        {
            get { return m_iPolTaxCurrentPage; }
            set { m_iPolTaxCurrentPage = value; }
        }


        //Discount setup
        public int DiscountPageSize
        {
            get { return m_iDiscountPageSize; }
            set { m_iDiscountPageSize = value; }
        }

        public int DiscountCurrentPage
        {
            get { return m_iDiscountCurrentPage; }
            set { m_iDiscountCurrentPage = value; }
        }

        //Coverage Setup
        public int CoveragePageSize
        {
            get { return m_iCoveragePageSize; }
            set { m_iCoveragePageSize = value; }
        }

        public int CoverageCurrentPage
        {
            get { return m_iCoverageCurrentPage; }
            set { m_iCoverageCurrentPage = value; }
        }

        //Unit At risk setup
        public int UARPageSize
        {
            get { return m_iUARPageSize; }
            set { m_iUARPageSize = value; }
        }

        public int UARCurrentPage
        {
            get { return m_iUARCurrentPage; }
            set { m_iUARCurrentPage = value; }
        }

        //Tier setup
        public int TierPageSize
        {
            get { return m_iTierPageSize; }
            set { m_iTierPageSize = value; }
        }

        public int TierCurrentPage
        {
            get { return m_iTierCurrentPage; }
            set { m_iTierCurrentPage = value; }
        }

        //Exposure Rate setup
        public int ExpRatesPageSize
        {
            get { return m_iExpRatesPageSize; }
            set { m_iExpRatesPageSize = value; }
        }

        public int ExpRatesCurrentPage
        {
            get { return m_iExpRatesCurrentPage; }
            set { m_iExpRatesCurrentPage = value; }
        }

        //Discount Tier Setup
        public int DisTierPageSize
        {
            get { return m_iDisTierPageSize; }
            set { m_iDisTierPageSize = value; }
        }

        public int DisTierCurrentPage
        {
            get { return m_iDisTierCurrentPage; }
            set { m_iDisTierCurrentPage = value; }
        }

        //Rate Setup
        public int RatePageSize
        {
            get { return m_iRatePageSize; }
            set { m_iRatePageSize = value; }
        }

        public int RateCurrentPage
        {
            get { return m_iRateCurrentPage; }
            set { m_iRateCurrentPage = value; }
        }

        #endregion

        private void DiscountList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            Discount objDiscount = null;
            ArrayList objArrayList = null;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            string sSQL = "SELECT * FROM SYS_POL_DISCOUNTS ORDER BY DISCOUNT_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (DiscountCurrentPage - 1) * DiscountPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= DiscountCurrentPage * DiscountPageSize)
                            break;

                        objDiscount = new Discount(m_iClientId);

                        objDiscount.DiscountName = objDbReader["DISCOUNT_NAME"].ToString();
                        objDiscount.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objDiscount.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objDiscount.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objDiscount.DiscountType = Conversion.ConvertStrToInteger(objDbReader["FLAT_OR_PERCENT"].ToString());
                        objDiscount.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objDiscount.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objDiscount.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objDiscount.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objDiscount.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objDiscount.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();

                        objDiscount.DiscountRowId = Conversion.ConvertStrToInteger(objDbReader["DISCOUNT_ROWID"].ToString());

                        objArrayList.Add(objDiscount);
                    }
                }
            }
            //load DiscountsSetUp list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("DiscountsList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("DiscountsList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountname", "Discount/Surcharge Name"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discounttype", "Flat or Percent"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount/Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountrowid", "Discount Row Id"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objDiscount = (Discount)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/DiscountsList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountname", objDiscount.DiscountName), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objDiscount.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objDiscount.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discounttype", objLocalCache.GetShortCode(objDiscount.DiscountType)), true));
                if (objXMLChildElement.GetElementsByTagName("discounttype").Item(0).InnerText == "F")
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objDiscount.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objDiscount.Amount.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objDiscount.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objDiscount.ExpirationDate, false)), true));
                string sTag = objDiscount.DiscountName + "," + objDiscount.LOB + "," + objDiscount.State +
                    "," + objDiscount.Amount + "," + objDiscount.DiscountType + "," + UTILITY.FormatDate(objDiscount.EffectiveDate, false) +
                    "," + UTILITY.FormatDate(objDiscount.ExpirationDate, false) + "," + objDiscount.DiscountRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountrowid", objDiscount.DiscountRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);

            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/DiscountsList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("discountname"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("discounttype"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("discountrowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            InnerDiscountList(objXMLDocument);

        }
        private void InnerDiscountList(XmlDocument objXMLDocument)
        {
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;

            string sSQL = "SELECT count(*) Count FROM SYS_POL_DISCOUNTS";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                int totalRows = 0;
                int totalPages = 0;
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / DiscountPageSize;
                    if ((totalRows % DiscountPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("Document"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("DiscountsList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/DiscountsList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }
        private void PolOptionsInfo(XmlDocument objXMLDocument)
        {
            XmlElement objXMLElement = null;
            PolOptions objPolOptions = null;
            LocalCache objLocalCache = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);

            string sSQL = "SELECT * FROM SYS_POL_OPTIONS";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objPolOptions = new PolOptions();

                if (objDbReader != null && objDbReader.Read())
                {
                    objPolOptions.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                    objPolOptions.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                    objPolOptions.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                    objPolOptions.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                    objPolOptions.PolOptRowId = Conversion.ConvertStrToInteger(objDbReader["POL_OPT_ROWID"].ToString());
                    objPolOptions.RoundAmounts = Conversion.ConvertObjToBool(objDbReader["ROUND_AMTS_FLAG"].ToString(), m_iClientId);
                    objPolOptions.UseYear = Conversion.ConvertObjToBool(objDbReader["USE_YEAR_FLAG"], m_iClientId);
                    objPolOptions.Placement = Conversion.ConvertStrToInteger(objDbReader["PLACEMENT"].ToString());
                    objPolOptions.AuditCancelledPolicy = Conversion.ConvertObjToBool(objDbReader["AUDIT_CANCELLED_POLICY"], m_iClientId);
                }
            }

            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("RoundAmounts", (objPolOptions.RoundAmounts == true ? "True" : "").ToString()), true));
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("UseYear", (objPolOptions.UseYear == true ? "True" : "").ToString()), true));
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("AuditPolicy", (objPolOptions.AuditCancelledPolicy == true ? "True" : "").ToString()), true));
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("Placement", objPolOptions.Placement.ToString()), true));
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("PolOptRowId", objPolOptions.PolOptRowId.ToString()), true));

            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("Placement");
            objXMLElement.SetAttribute("enabled", "1");
            objXMLElement.SetAttribute("codeid", objXMLElement.InnerText);
            objLocalCache.GetCodeInfo(Conversion.ConvertStrToInteger(objXMLElement.InnerText), ref sShortCode, ref sDesc);
            objXMLElement.InnerText = sShortCode + " " + sDesc;
        }
        private void ExpenseConstantList(XmlDocument objXMLDocument)
        {
            int iNoOfRecords = 0;
            string sSQL = string.Empty;
            XmlElement objXMLElement = null;
            XmlElement objXMLChildElement = null;
            ArrayList objArrayList = null;
            ExpenseConstant objExpenseConstant = null;

            sSQL = "SELECT * FROM SYS_POL_EXP_CONST ORDER BY EXP_CON_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (ExpConstCurrentPage - 1) * ExpConstPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= ExpConstCurrentPage * ExpConstPageSize)
                            break;

                        objExpenseConstant = new ExpenseConstant();

                        objExpenseConstant.Use = Conversion.ConvertObjToInt(objDbReader["IN_USE_FLAG"], m_iClientId);
                        objExpenseConstant.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objExpenseConstant.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objExpenseConstant.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objExpenseConstant.ExpConType = Conversion.ConvertStrToInteger(objDbReader["FLAT_OR_PERCENT"].ToString());
                        objExpenseConstant.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objExpenseConstant.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objExpenseConstant.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objExpenseConstant.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objExpenseConstant.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objExpenseConstant.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objExpenseConstant.ExpConRowId = Conversion.ConvertStrToInteger(objDbReader["EXP_CON_ROWID"].ToString());//akashyap3

                        objArrayList.Add(objExpenseConstant);
                    }
                }
            }

            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ExpConstList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("ExpConstList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expcontype", "Flat or Percent"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount/Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expconrowid", "Exp Con Row Id"), true));
            objXMLElement.AppendChild(objXMLChildElement);
            InnerExpenseConstantList(objXMLDocument, objArrayList, objXMLElement);
        }
        private void InnerExpenseConstantList(XmlDocument objXMLDocument, ArrayList objArrayList, XmlElement objXMLElement)
        {
            int iCounter = 0;
            string sSQL = string.Empty;
            LocalCache objLocalCache = null;
            XmlElement objXMLChildElement = null;
            int totalRows = 0;
            int totalPages = 0;
            ExpenseConstant objExpenseConstant = null;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objExpenseConstant = (ExpenseConstant)objArrayList[i];
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpConstList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objExpenseConstant.Use != 0 ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objExpenseConstant.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objExpenseConstant.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expcontype", objLocalCache.GetShortCode(objExpenseConstant.ExpConType)), true));
                if (objXMLChildElement.GetElementsByTagName("expcontype").Item(0).InnerText == "F")
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objExpenseConstant.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objExpenseConstant.Amount.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objExpenseConstant.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objExpenseConstant.ExpirationDate, false)), true));
                string sTag = objExpenseConstant.Use + "," + objExpenseConstant.LOB + "," + objExpenseConstant.State + "," +
                    objExpenseConstant.Amount + "," + objExpenseConstant.ExpConType + "," + UTILITY.FormatDate(objExpenseConstant.EffectiveDate, false) +
                    "," + UTILITY.FormatDate(objExpenseConstant.ExpirationDate, false) + "," + objExpenseConstant.ExpConRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expconrowid", objExpenseConstant.ExpConRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpConstList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expcontype"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expconrowid"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            sSQL = "SELECT count(*) Count FROM SYS_POL_EXP_CONST";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / ExpConstPageSize;
                    if ((totalRows % ExpConstPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ExpConstList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/ExpConstList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);

            }
        }
        private void DiscountTierList(XmlDocument objXMLDocument)
        {
            DiscountTier objDiscountTier = null;
            int iNoOfRecords = 0;
            string sSQL = string.Empty;
            ArrayList objArrayList = null;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;

            sSQL = "SELECT * FROM SYS_POL_DISC_TIER ORDER BY DISC_TIER_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (TierCurrentPage - 1) * TierPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= TierCurrentPage * TierPageSize)
                            break;

                        objDiscountTier = new DiscountTier();

                        objDiscountTier.Use = Conversion.ConvertObjToBool(objDbReader["IN_USE_FLAG"], m_iClientId);
                        objDiscountTier.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objDiscountTier.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objDiscountTier.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objDiscountTier.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objDiscountTier.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objDiscountTier.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objDiscountTier.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objDiscountTier.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objDiscountTier.DiscTierRowId = Conversion.ConvertStrToInteger(objDbReader["DISC_TIER_ROWID"].ToString());
                        objDiscountTier.TierName = objDbReader["TIER_NAME"].ToString();
                        objDiscountTier.ParentLevel = objDbReader["PARENT_LEVEL"].ToString();

                        objArrayList.Add(objDiscountTier);
                    }
                }
            }
            //load list view
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("TierList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("TierList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tiername", "Tier Name"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", "Applicable Level"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            InnerDiscountTier(objXMLDocument, objArrayList, objXMLElement);
        }
        private void InnerDiscountTier(XmlDocument objXMLDocument, ArrayList objArrayList, XmlElement objXMLElement)
        {
            string sApplicableLevel = string.Empty;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            int iCounter = 0;
            int totalRows = 0;
            int totalPages = 0;
            LocalCache objLocalCache = null;
            DiscountTier objDiscountTier = null;
            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objDiscountTier = (DiscountTier)objArrayList[i];
                if (objDiscountTier.ParentLevel != "")
                {
                    sSQL = "SELECT TIER_NAME FROM SYS_POL_DISC_TIER WHERE DISC_TIER_ROWID = " + objDiscountTier.ParentLevel;
                    using (DbReader objTempDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                    {
                        if (objTempDbReader != null && objTempDbReader.Read())
                            sApplicableLevel = objTempDbReader["TIER_NAME"].ToString();
                        else
                            sApplicableLevel = string.Empty;
                    }
                }

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/TierList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objDiscountTier.Use == true ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tiername", objDiscountTier.TierName), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objDiscountTier.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objDiscountTier.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objDiscountTier.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objDiscountTier.ExpirationDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", sApplicableLevel), true));

                string sTag = objDiscountTier.Use + "," + objDiscountTier.LOB + "," + objDiscountTier.State + "," +
                    UTILITY.FormatDate(objDiscountTier.EffectiveDate, false) + "," + UTILITY.FormatDate(objDiscountTier.ExpirationDate, false) +
                    "," + sApplicableLevel + "," + objDiscountTier.DiscTierRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("disctierrowid", objDiscountTier.DiscTierRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/TierList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tiername"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("applicablelevel"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("disctierrowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            sSQL = "SELECT count(*) Count FROM SYS_POL_DISC_TIER ";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / TierPageSize;
                    if ((totalRows % TierPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("TierList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/TierList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);

            }
        }
        private void ThresholdList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;
            Threshold objThreshold = null;
            int totalRows = 0;
            int totalPages = 0;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            sSQL = "SELECT * FROM SYS_POL_BILL_THRSH ORDER BY THRESHOLD_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();

                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (MinBillCurrentPage - 1) * MinBillPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= MinBillCurrentPage * MinBillPageSize)
                            break;

                        objThreshold = new Threshold();

                        objThreshold.Use = Conversion.ConvertObjToBool(objDbReader["IN_USE_FLAG"], m_iClientId);
                        objThreshold.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objThreshold.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objThreshold.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objThreshold.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objThreshold.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objThreshold.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objThreshold.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objThreshold.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objThreshold.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objThreshold.ThresholdRowId = Conversion.ConvertStrToInteger(objDbReader["THRESHOLD_ROWID"].ToString());

                        objArrayList.Add(objThreshold);
                    }
                }
            }

            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ThresholdsList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("ThresholdsList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount/Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objThreshold = (Threshold)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/ThresholdsList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objThreshold.Use == true ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objThreshold.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objThreshold.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objThreshold.Amount)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objThreshold.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objThreshold.ExpirationDate, false)), true));
                string sTag = objThreshold.Use + "," + objThreshold.LOB + "," + objThreshold.State + "," +
                    objThreshold.Amount + "," + UTILITY.FormatDate(objThreshold.EffectiveDate, false) +
                    "," + UTILITY.FormatDate(objThreshold.ExpirationDate, false) + "," + objThreshold.ThresholdRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("thresholdrowid", objThreshold.ThresholdRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/ThresholdsList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("thresholdrowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            sSQL = "SELECT count(*) Count FROM SYS_POL_BILL_THRSH";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / MinBillPageSize;
                    if ((totalRows % MinBillPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ThresholdsList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/ThresholdsList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }
        private void TaxList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;
            Taxes objTaxes = null;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);

            sSQL = "SELECT * FROM SYS_POL_TAX ORDER BY TAX_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (PolTaxCurrentPage - 1) * PolTaxPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= PolTaxCurrentPage * PolTaxPageSize)
                            break;

                        objTaxes = new Taxes();
                        objTaxes.Use = Conversion.ConvertObjToInt(objDbReader["IN_USE_FLAG"], m_iClientId);
                        objTaxes.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objTaxes.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objTaxes.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objTaxes.TaxType = Conversion.ConvertStrToInteger(objDbReader["FLAT_OR_PERCENT"].ToString());
                        objTaxes.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objTaxes.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objTaxes.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objTaxes.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objTaxes.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objTaxes.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objTaxes.TaxRowId = Conversion.ConvertStrToInteger(objDbReader["TAX_ROWID"].ToString());

                        objArrayList.Add(objTaxes);
                    }
                }

                //load list
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("PolicyTaxList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("PolicyTaxList");

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("taxtype", "Flat or Percent"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount/Rate"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("PolicyTaxrowid", "Tax Row Id"), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objTaxes = (Taxes)objArrayList[i];
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpConstList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objTaxes.Use != 0 ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objTaxes.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objTaxes.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("taxtype", objLocalCache.GetShortCode(objTaxes.TaxType)), true));
                if (objXMLChildElement.GetElementsByTagName("taxtype").Item(0).InnerText == "F")
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objTaxes.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objTaxes.Amount.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objTaxes.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objTaxes.ExpirationDate, false)), true));
                string sTag = objTaxes.Use + "," + objTaxes.LOB + "," + objTaxes.State + "," +
                    objTaxes.Amount + "," + objTaxes.TaxType + "," + UTILITY.FormatDate(objTaxes.EffectiveDate, false) +
                    "," + UTILITY.FormatDate(objTaxes.ExpirationDate, false) + "," + objTaxes.TaxRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("PolicyTaxrowid", objTaxes.TaxRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/PolicyTaxList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("taxtype"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("PolicyTaxrowid"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            InnerTaxList(objXMLDocument);
        }

        private void InnerTaxList(XmlDocument objXMLDocument)
        {
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            int totalRows = 0;
            int totalPages = 0;
            sSQL = "SELECT count(*) Count FROM SYS_POL_TAX ";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / PolTaxPageSize;
                    if ((totalRows % PolTaxPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("PolicyTaxList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/PolicyTaxList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }

        private void RenewalInfoList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            ArrayList objArrayList = null;
            int iNoOfRecords = 0;
            int totalRows = 0;
            int totalPages = 0;
            LocalCache objLocalCache = null;
            RenewalInformation objRenewalInformation = null;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            sSQL = "SELECT * FROM SYS_POL_RNWL_INFO ORDER BY RENEWAL_INFO_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {

                        if (iNoOfRecords < (TermCurrentPage - 1) * TermPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= TermCurrentPage * TermPageSize)
                            break;
                        objRenewalInformation = new RenewalInformation();

                        objRenewalInformation.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objRenewalInformation.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objRenewalInformation.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objRenewalInformation.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objRenewalInformation.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objRenewalInformation.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objRenewalInformation.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objRenewalInformation.RenewalInfoRowId = Conversion.ConvertStrToInteger(objDbReader["RENEWAL_INFO_ROWID"].ToString());
                        objRenewalInformation.TermCode = Conversion.ConvertStrToInteger(objDbReader["TERM_CODE"].ToString());

                        objArrayList.Add(objRenewalInformation);
                        iNoOfRecords++;
                    }
                }
            }

            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("RenewalInfoList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("RenewalInfoList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("termlength", "Term Length"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("termcode", "Term Code"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objRenewalInformation = (RenewalInformation)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/RenewalInfoList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objRenewalInformation.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objRenewalInformation.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("termlength", objRenewalInformation.Amount.ToString()), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("termcode", objLocalCache.GetShortCode(objRenewalInformation.TermCode)), true));
                string sTag = objRenewalInformation.LOB + "," + objRenewalInformation.State + "," + objRenewalInformation.Amount
                    + "," + objRenewalInformation.TermCode + "," + objRenewalInformation.RenewalInfoRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("renewalinforowid", objRenewalInformation.RenewalInfoRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/RenewalInfoList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("termlength"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("termcode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("renewalinforowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            sSQL = "SELECT count(*) Count FROM SYS_POL_RNWL_INFO";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / TermPageSize;
                    if ((totalRows % TermPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("RenewalInfoList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/RenewalInfoList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }

        }

        private void RateSetupList(XmlDocument objXMLDocument)
        {
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            ArrayList objArrayList = null;
            int iNoOfRecords = 0;
            SelectedDiscount objSelectedDiscount = null;

            sSQL = "SELECT * FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP=1  ORDER BY SEL_DISC_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (RateCurrentPage - 1) * RatePageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= RateCurrentPage * RatePageSize)
                            break;


                        objSelectedDiscount = new SelectedDiscount();

                        objSelectedDiscount.Use = Conversion.ConvertObjToBool(objDbReader["IN_USE_FLAG"], m_iClientId);
                        objSelectedDiscount.LOB = Conversion.ConvertStrToInteger(objDbReader["LINE_OF_BUSINESS"].ToString());
                        objSelectedDiscount.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objSelectedDiscount.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objSelectedDiscount.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objSelectedDiscount.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objSelectedDiscount.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objSelectedDiscount.SelDiscRowId = Conversion.ConvertStrToInteger(objDbReader["SEL_DISC_ROWID"].ToString());
                        objSelectedDiscount.DiscountRowid = Conversion.ConvertStrToInteger(objDbReader["DISCOUNT_ROWID"].ToString());
                        objSelectedDiscount.ParentLevel = objDbReader["PARENT_LEVEL"].ToString();
                        objSelectedDiscount.Override = Conversion.ConvertObjToBool(objDbReader["OVERRIDE_FLAG"], m_iClientId);

                        objArrayList.Add(objSelectedDiscount);
                    }
                }
            }
            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("RateSetUpList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("RateSetUpList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragename", "Coverage Name"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", "Applicable Level"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("useredit", "User Edit"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);
            InnerRateSetUpList(objXMLDocument, objArrayList, objXMLElement);
        }

        private void InnerRateSetUpList(XmlDocument objXMLDocument, ArrayList objArrayList, XmlElement objXMLElement)
        {
            int iCounter = 0;
            XmlElement objXMLChildElement = null;
            LocalCache objLocalCache = null;
            string sApplicableLevel = string.Empty;
            string sDiscountName = string.Empty;
            string sAssocCoverages = string.Empty;
            SelectedDiscount objSelectedDiscount = null;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            for (int i = 0; i < objArrayList.Count; i++)
            {
                objSelectedDiscount = (SelectedDiscount)objArrayList[i];
                sApplicableLevel = GetApplicableLevelValue(objSelectedDiscount);
                sDiscountName = GetDiscountName(objSelectedDiscount);
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/RateSetUpList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objSelectedDiscount.Use == true ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragename", sDiscountName), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objSelectedDiscount.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objSelectedDiscount.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", sApplicableLevel), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("useredit", (objSelectedDiscount.Override == true ? "Y" : "N")), true));
                string sTag = objSelectedDiscount.Use + "," + sDiscountName + "," + objSelectedDiscount.LOB + "," + objSelectedDiscount.State +
                    "," + sApplicableLevel + "," + objSelectedDiscount.Override + "," + objSelectedDiscount.SelDiscRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("selraterowid", objSelectedDiscount.SelDiscRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);

                sAssocCoverages = String.IsNullOrEmpty(sAssocCoverages) ? objSelectedDiscount.DiscountRowid.ToString() :  sAssocCoverages + "|" + objSelectedDiscount.DiscountRowid.ToString();
            }
            RateSetUpListXml(objXMLDocument, objXMLElement, sAssocCoverages);
        }

        private string GetApplicableLevelValue(SelectedDiscount objSelectedDiscount)
        {
            string sSQL = string.Empty;
            string sApplicableLevel = string.Empty;

            if (!string.IsNullOrEmpty(objSelectedDiscount.ParentLevel))
            {
                sSQL = "SELECT TIER_NAME FROM SYS_POL_DISC_TIER WHERE DISC_TIER_ROWID = " + objSelectedDiscount.ParentLevel;
                using (DbReader objTempDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                {
                    if (objTempDbReader != null && objTempDbReader.Read())
                    {
                        sApplicableLevel = objTempDbReader["TIER_NAME"].ToString();
                    }
                }
            }
            return sApplicableLevel;
        }

        private string GetDiscountName(SelectedDiscount objSelectedDiscount)
        {
            string sSQL = string.Empty;
            string sDiscountName = string.Empty;

            if (objSelectedDiscount.DiscountRowid != 0)
            {
                sSQL = "SELECT CODE_DESC AS COVERAGE_NAME FROM SYS_POL_EXP_RATES,CODES_TEXT WHERE SYS_POL_EXP_RATES.EXPOSURE_ID =CODES_TEXT.CODE_ID AND SYS_POL_EXP_RATES.EXP_RATE_ROWID = " + objSelectedDiscount.DiscountRowid;
                using (DbReader objTempDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                {
                    if (objTempDbReader != null && objTempDbReader.Read())
                    {
                        sDiscountName = objTempDbReader["COVERAGE_NAME"].ToString();
                    }
                }
            }
            return sDiscountName;
        }

        private void RateSetUpListXml(XmlDocument objXMLDocument, XmlElement objXMLElement, string sAssocCoverages)
        {
            string sSQL = string.Empty;
            int iCounter = 0;
            int totalRows = 0;
            int totalPages = 0;
            XmlElement objXMLChildElement = null;

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/RateSetUpList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("coveragename"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("applicablelevel"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("useredit"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("selraterowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("AssocCoverages", sAssocCoverages), true));
            sSQL = "SELECT count(*) Count FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP=1 ";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {

                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / RatePageSize;
                    if ((totalRows % RatePageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("RateSetUpList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/RateSetUpList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }

        private void DicountSetUpList(XmlDocument objXMLDocument)
        {
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            int totalRows = 0;
            int totalPages = 0;
            bool blnSuccess = false;
            SelectedDiscount objSelectedDiscount = null;

            sSQL = "SELECT * FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP=0 OR IS_RATE_SETUP IS NULL ORDER BY SEL_DISC_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (DisTierCurrentPage - 1) * DisTierPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= DisTierCurrentPage * DisTierPageSize)
                            break;

                        objSelectedDiscount = new SelectedDiscount();

                        objSelectedDiscount.Use = Conversion.ConvertStrToBool(objDbReader["IN_USE_FLAG"].ToString());
                        objSelectedDiscount.LOB = Conversion.CastToType<int>(objDbReader["LINE_OF_BUSINESS"].ToString(), out blnSuccess);
                        objSelectedDiscount.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objSelectedDiscount.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objSelectedDiscount.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objSelectedDiscount.State = Conversion.CastToType<int>(objDbReader["STATE"].ToString(), out blnSuccess);
                        objSelectedDiscount.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objSelectedDiscount.SelDiscRowId = Conversion.CastToType<int>(objDbReader["SEL_DISC_ROWID"].ToString(), out blnSuccess);
                        objSelectedDiscount.DiscountRowid = Conversion.CastToType<int>(objDbReader["DISCOUNT_ROWID"].ToString(), out blnSuccess);
                        objSelectedDiscount.ParentLevel = objDbReader["PARENT_LEVEL"].ToString();
                        objSelectedDiscount.Override = Conversion.ConvertStrToBool(objDbReader["OVERRIDE_FLAG"].ToString());

                        objArrayList.Add(objSelectedDiscount);
                    }
                }
            }
            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("DiscountsSetUpList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("DiscountsSetUpList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", "In Use"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountname", "Discount/Surcharge Name"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", "LOB"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", "Applicable Level"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("useredit", "User Edit"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);
            InnerDiscountSetUpList(objXMLDocument, objArrayList, objXMLElement);
            sSQL = "SELECT count(*) Count FROM SYS_POL_SEL_DISC WHERE IS_RATE_SETUP=0 OR IS_RATE_SETUP IS NULL ";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / DisTierPageSize;
                    if ((totalRows % DisTierPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("DiscountsSetUpList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/DiscountsSetUpList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);

            }
        }
        private void InnerDiscountSetUpList(XmlDocument objXMLDocument, ArrayList objArrayList, XmlElement objXMLElement)
        {
            SelectedDiscount objSelectedDiscount = null;
            XmlElement objXMLChildElement = null;
            LocalCache objLocalCache = null;
            int iCounter = 0;
            string sAssocDiscounts = string.Empty;
            string sDiscountName = string.Empty;
            string sApplicableLevel = string.Empty;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            for (int i = 0; i < objArrayList.Count; i++)
            {
                objSelectedDiscount = (SelectedDiscount)objArrayList[i];
                sApplicableLevel = GetApplicableLevelValue(objSelectedDiscount);
                sDiscountName = GetDiscountNameSetUp(objSelectedDiscount);

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/DiscountsSetUpList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("use", (objSelectedDiscount.Use == true ? "Y" : "N")), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("discountname", sDiscountName), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lob", objLocalCache.GetShortCode(objSelectedDiscount.LOB)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objSelectedDiscount.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("applicablelevel", sApplicableLevel), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("useredit", (objSelectedDiscount.Override == true ? "Y" : "N")), true));
                string sTag = objSelectedDiscount.Use + "," + sDiscountName + "," + objSelectedDiscount.LOB + "," + objSelectedDiscount.State +
                    "," + sApplicableLevel + "," + objSelectedDiscount.Override + "," + objSelectedDiscount.SelDiscRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("seldiscrowid", objSelectedDiscount.SelDiscRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);

                sAssocDiscounts = String.IsNullOrEmpty(sAssocDiscounts) ? objSelectedDiscount.DiscountRowid.ToString() : sAssocDiscounts + "|" + objSelectedDiscount.DiscountRowid.ToString();
            }

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/DiscountsSetUpList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("use"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("discountname"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lob"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("applicablelevel"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("useredit"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("seldiscrowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);

            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");
            objXMLElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("AssocDiscounts", sAssocDiscounts), true));
        }
        private string GetDiscountNameSetUp(SelectedDiscount objSelectedDiscount)
        {
            string sSQL = string.Empty;
            string sDiscountName = string.Empty;

            if (objSelectedDiscount.DiscountRowid != 0)
            {
                sSQL = "SELECT DISCOUNT_NAME FROM SYS_POL_DISCOUNTS WHERE DISCOUNT_ROWID = " + objSelectedDiscount.DiscountRowid;
                using (DbReader objTempDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
                {
                    if (objTempDbReader != null && objTempDbReader.Read())
                    {
                        sDiscountName = objTempDbReader["DISCOUNT_NAME"].ToString();
                    }
                }
            }
            return sDiscountName;
        }

        private void ExpRatesList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;
            int iRateMaintType = 0;
            ExposureRate objExposureRate = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
            bool blnSuccess = false;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            iRateMaintType = objLocalCache.GetCodeId("E", CODE_TABLENAME);
            sSQL = "SELECT * FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType + "ORDER BY EXP_RATE_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (ExpRatesCurrentPage - 1) * ExpRatesPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }
                        if (iNoOfRecords >= ExpRatesCurrentPage * ExpRatesPageSize)
                            break;

                        objExposureRate = new ExposureRate(m_iClientId, configKeys, connectionStrings);

                        objExposureRate.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objExposureRate.Amount = Conversion.ConvertStrToDouble(objDbReader["AMOUNT"].ToString());
                        objExposureRate.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objExposureRate.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objExposureRate.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objExposureRate.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objExposureRate.State = Conversion.ConvertStrToInteger(objDbReader["STATE"].ToString());
                        objExposureRate.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objExposureRate.ExpRateRowId = Conversion.ConvertStrToInteger(objDbReader["EXP_RATE_ROWID"].ToString());
                        objExposureRate.ExposureId = Conversion.ConvertStrToInteger(objDbReader["EXPOSURE_ID"].ToString());
                        objExposureRate.BaseRate = Conversion.ConvertStrToDouble(objDbReader["BASE_RATE"].ToString());
                        objExposureRate.ExpRateType = Conversion.ConvertStrToInteger(objDbReader["FLAT_OR_PERCENT"].ToString());
                        objExposureRate.FixedOrProRate = Conversion.ConvertStrToInteger(objDbReader["FIXED_OR_PRORATE"].ToString());
                        objExposureRate.OrgHierarchy = Conversion.CastToType<int>(objDbReader["ORG_HIERARCHY"].ToString(), out blnSuccess);
                        objExposureRate.LineOFBusiness = Conversion.CastToType<int>(objDbReader["LINE_OF_BUSINESS"].ToString(), out blnSuccess);

                        objArrayList.Add(objExposureRate);
                    }
                }
            }
            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ExpRatesList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("ExpRatesList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", "Line of Business"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposurecode", "Exposure Code"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposuredescription", "Exposure Description"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", "Flat or Percent"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount/Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", "Fixed or Pro-Rata"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("baserate", "Base Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", "Org. Hierarchy"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objExposureRate = (ExposureRate)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpRatesList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", objLocalCache.GetShortCode(objExposureRate.LineOFBusiness)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposurecode", objLocalCache.GetShortCode(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposuredescription", objLocalCache.GetCodeDesc(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objExposureRate.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", objLocalCache.GetShortCode(objExposureRate.ExpRateType)), true));
                if (objXMLChildElement.GetElementsByTagName("flatorpercent").Item(0).InnerText == "F")

                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objExposureRate.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objExposureRate.Amount.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", objLocalCache.GetShortCode(objExposureRate.FixedOrProRate)), true));


                objLocalCache.GetOrgInfo(objExposureRate.OrgHierarchy, ref sShortCode, ref sDesc);
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", sShortCode + ' ' + sDesc), true));

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("baserate", objExposureRate.BaseRate.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objExposureRate.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objExposureRate.ExpirationDate, false)), true));
                string sTag = objLocalCache.GetShortCode(objExposureRate.LineOFBusiness) + "," + objExposureRate.ExposureId + "," + objExposureRate.State + "," + objExposureRate.Amount +
                    "," + objExposureRate.ExpRateType + "," + objExposureRate.FixedOrProRate + "," + objExposureRate.BaseRate +
                    "," + UTILITY.FormatDate(objExposureRate.EffectiveDate, false) + "," + UTILITY.FormatDate(objExposureRate.ExpirationDate, false) + "," + objExposureRate.ExpRateRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expraterowid", objExposureRate.ExpRateRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpRatesList/option[" + (++iCounter).ToString() + "]");

            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lobcode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("exposurecode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("exposuredescription"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("flatorpercent"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("fixedorprorate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("orghierarchy"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("baserate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expraterowid"), false));
            objXMLElement.AppendChild(objXMLChildElement);
            InnerExpRatesList(objXMLDocument, iRateMaintType);
        }

        private void InnerExpRatesList(XmlDocument objXMLDocument, int iRateMaintType)
        {
            string sSQL = string.Empty;
            int totalRows = 0;
            int totalPages = 0;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            sSQL = "SELECT count(*) Count FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType;
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / ExpRatesPageSize;
                    if ((totalRows % ExpRatesPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("ExpRatesList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/ExpRatesList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }

        private void CoverageList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;
            int iRateMaintType = 0;
            ExposureRate objExposureRate = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;
            bool blnSuccess = false;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            iRateMaintType = objLocalCache.GetCodeId("C", CODE_TABLENAME);
            sSQL = "SELECT * FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType + "ORDER BY EXP_RATE_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (CoverageCurrentPage - 1) * CoveragePageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= CoverageCurrentPage * CoveragePageSize)
                            break;

                        objExposureRate = new ExposureRate(m_iClientId, configKeys, connectionStrings);

                        objExposureRate.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objExposureRate.Amount = Conversion.CastToType<double>(objDbReader["AMOUNT"].ToString(), out blnSuccess);
                        objExposureRate.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objExposureRate.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objExposureRate.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objExposureRate.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objExposureRate.State = Conversion.CastToType<int>(objDbReader["STATE"].ToString(), out blnSuccess);
                        objExposureRate.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objExposureRate.ExpRateRowId = Conversion.CastToType<int>(objDbReader["EXP_RATE_ROWID"].ToString(), out blnSuccess);
                        objExposureRate.ExposureId = Conversion.CastToType<int>(objDbReader["EXPOSURE_ID"].ToString(), out blnSuccess);
                        objExposureRate.BaseRate = Conversion.CastToType<double>(objDbReader["BASE_RATE"].ToString(), out blnSuccess);
                        objExposureRate.ExpRateType = Conversion.CastToType<int>(objDbReader["FLAT_OR_PERCENT"].ToString(), out blnSuccess);
                        objExposureRate.FixedOrProRate = Conversion.CastToType<int>(objDbReader["FIXED_OR_PRORATE"].ToString(), out blnSuccess);
                        objExposureRate.LineOFBusiness = Conversion.CastToType<int>(objDbReader["LINE_OF_BUSINESS"].ToString(), out blnSuccess);
                        objExposureRate.OrgHierarchy = Conversion.CastToType<int>(objDbReader["ORG_HIERARCHY"].ToString(), out blnSuccess);

                        objArrayList.Add(objExposureRate);
                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }
            }
            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("CovRatesList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("CovRatesList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", "Line of Business"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragecode", "Coverage Code"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragedescription", "Coverage Description"), true));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", "Flat or Percent"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", "Fixed or Pro-Rata"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", "Org. Hierarchy"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objExposureRate = (ExposureRate)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/CovRatesList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", objLocalCache.GetShortCode(objExposureRate.LineOFBusiness)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragecode", objLocalCache.GetShortCode(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("coveragedescription", objLocalCache.GetCodeDesc(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objExposureRate.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", objLocalCache.GetShortCode(objExposureRate.ExpRateType)), true));
                if (objXMLChildElement.GetElementsByTagName("flatorpercent").Item(0).InnerText == "F")

                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objExposureRate.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objExposureRate.Amount.ToString() + "%"), true));


                objLocalCache.GetOrgInfo(objExposureRate.OrgHierarchy, ref sShortCode, ref sDesc);
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", sShortCode + ' ' + sDesc), true));
                //End

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", objLocalCache.GetShortCode(objExposureRate.FixedOrProRate)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objExposureRate.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objExposureRate.ExpirationDate, false)), true));
                string sTag = objLocalCache.GetShortCode(objExposureRate.LineOFBusiness) + "," + objExposureRate.ExposureId + "," + objExposureRate.State + "," + objExposureRate.Amount +
                    "," + objExposureRate.ExpRateType + "," + objExposureRate.FixedOrProRate + "," + objExposureRate.LineOFBusiness +
                    "," + UTILITY.FormatDate(objExposureRate.EffectiveDate, false) + "," + UTILITY.FormatDate(objExposureRate.ExpirationDate, false) + "," + objExposureRate.ExpRateRowId;
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expraterowid", objExposureRate.ExpRateRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/CovRatesList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lobcode"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("coveragecode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("coveragedescription"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("flatorpercent"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("fixedorprorate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("orghierarchy"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expraterowid"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("orghierarchy"), false));

            objXMLElement.AppendChild(objXMLChildElement);
            InnerCoverageList(objXMLDocument, iRateMaintType);
        }

        private void InnerCoverageList(XmlDocument objXMLDocument, int iRateMaintType)
        {
            string sSQL = string.Empty;
            int totalRows = 0;
            int totalPages = 0;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;

            sSQL = "SELECT count(*) Count FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType;
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / CoveragePageSize;
                    if ((totalRows % CoveragePageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("CovRatesList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/CovRatesList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }

        private void UARList(XmlDocument objXMLDocument)
        {
            int iCounter = 0;
            int iNoOfRecords = 0;
            ArrayList objArrayList = null;
            string sSQL = string.Empty;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;
            LocalCache objLocalCache = null;
            int iRateMaintType = 0;
            bool blnSuccess = false;
            ExposureRate objExposureRate = null;
            string sShortCode = string.Empty;
            string sDesc = string.Empty;

            objLocalCache = new LocalCache(m_sConnectString, m_iClientId, configKeys, connectionStrings);
            iRateMaintType = objLocalCache.GetCodeId("U", CODE_TABLENAME);
            sSQL = "SELECT * FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType + "ORDER BY EXP_RATE_ROWID DESC";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                objArrayList = new ArrayList();
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        if (iNoOfRecords < (UARCurrentPage - 1) * UARPageSize)
                        {
                            iNoOfRecords++;
                            continue;
                        }

                        if (iNoOfRecords >= UARCurrentPage * UARPageSize)
                            break;

                        objExposureRate = new ExposureRate(m_iClientId, configKeys, connectionStrings);

                        objExposureRate.AddedByUser = objDbReader["ADDED_BY_USER"].ToString();
                        objExposureRate.Amount = Conversion.CastToType<double>(objDbReader["AMOUNT"].ToString(), out blnSuccess);
                        objExposureRate.DttmRcdAdded = objDbReader["DTTM_RCD_ADDED"].ToString();
                        objExposureRate.DttmRcdLastUpd = objDbReader["DTTM_RCD_LAST_UPD"].ToString();
                        objExposureRate.EffectiveDate = objDbReader["EFFECTIVE_DATE"].ToString();
                        objExposureRate.ExpirationDate = objDbReader["EXPIRATION_DATE"].ToString();
                        objExposureRate.State = Conversion.CastToType<int>(objDbReader["STATE"].ToString(), out blnSuccess);
                        objExposureRate.UpdatedByUser = objDbReader["UPDATED_BY_USER"].ToString();
                        objExposureRate.ExpRateRowId = Conversion.CastToType<int>(objDbReader["EXP_RATE_ROWID"].ToString(), out blnSuccess);
                        objExposureRate.ExposureId = Conversion.CastToType<int>(objDbReader["EXPOSURE_ID"].ToString(), out blnSuccess);
                        objExposureRate.BaseRate = Conversion.CastToType<double>(objDbReader["BASE_RATE"].ToString(), out blnSuccess);
                        objExposureRate.ExpRateType = Conversion.CastToType<int>(objDbReader["FLAT_OR_PERCENT"].ToString(), out blnSuccess);
                        objExposureRate.FixedOrProRate = Conversion.CastToType<int>(objDbReader["FIXED_OR_PRORATE"].ToString(), out blnSuccess);
                        objExposureRate.LineOFBusiness = Conversion.CastToType<int>(objDbReader["LINE_OF_BUSINESS"].ToString(), out blnSuccess);
                        objExposureRate.OrgHierarchy = Conversion.CastToType<int>(objDbReader["ORG_HIERARCHY"].ToString(), out blnSuccess);

                        objArrayList.Add(objExposureRate);
                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }
            }

            //load list
            objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("UARRatesList"), false);
            objXMLElement.AppendChild(objXMLChildElement);
            objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("UARRatesList");

            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("listhead"), false);
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", "Line of Business"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposurecode", "Code"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposuredescription", "Description"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", "Amount"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", "State"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", "Flat or Percent"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", "Fixed or Pro-Rata"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("baserate", "Base Rate"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", "Org. Hierarchy"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", "Effective Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", "Expiration Date"), true));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", "Tag"), true));
            objXMLElement.AppendChild(objXMLChildElement);

            for (int i = 0; i < objArrayList.Count; i++)
            {
                objExposureRate = (ExposureRate)objArrayList[i];

                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
                objXMLChildElement.SetAttribute("ref", "/Document/Document/UARRatesList/option[" + (++iCounter).ToString() + "]");
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("lobcode", objLocalCache.GetShortCode(objExposureRate.LineOFBusiness)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposurecode", objLocalCache.GetShortCode(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("exposuredescription", objLocalCache.GetCodeDesc(objExposureRate.ExposureId)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("state", objLocalCache.GetStateCode(objExposureRate.State)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("flatorpercent", objLocalCache.GetShortCode(objExposureRate.ExpRateType)), true));
                if (objXMLChildElement.GetElementsByTagName("flatorpercent").Item(0).InnerText == "F")

                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", string.Format("{0:C}", objExposureRate.Amount)), true));
                else
                    objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("amount", objExposureRate.Amount.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("fixedorprorate", objLocalCache.GetShortCode(objExposureRate.FixedOrProRate)), true));

                objLocalCache.GetOrgInfo(objExposureRate.OrgHierarchy, ref sShortCode, ref sDesc);
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("orghierarchy", sShortCode + ' ' + sDesc), true));

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("baserate", objExposureRate.BaseRate.ToString() + "%"), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("effectivedate", UTILITY.FormatDate(objExposureRate.EffectiveDate, false)), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expirationdate", UTILITY.FormatDate(objExposureRate.ExpirationDate, false)), true));

                string sTag = objLocalCache.GetShortCode(objExposureRate.LineOFBusiness) + "," + objExposureRate.ExposureId + "," + objExposureRate.State + "," + objExposureRate.Amount +
                    "," + objExposureRate.ExpRateType + "," + objExposureRate.FixedOrProRate + "," + objExposureRate.BaseRate +
                    "," + UTILITY.FormatDate(objExposureRate.EffectiveDate, false) + "," + UTILITY.FormatDate(objExposureRate.ExpirationDate, false) + "," + objExposureRate.ExpRateRowId;

                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("tag", sTag), true));
                objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("expraterowid", objExposureRate.ExpRateRowId.ToString()), true));
                objXMLElement.AppendChild(objXMLChildElement);
            }
            objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("option"), false);
            objXMLChildElement.SetAttribute("ref", "/Document/Document/ExpRatesList/option[" + (++iCounter).ToString() + "]");
            objXMLChildElement.SetAttribute("type", "new");
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("lobcode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("exposurecode"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("exposuredescription"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("state"), false));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("amount"), false));

            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("flatorpercent"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("fixedorprorate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("baserate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("effectivedate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expirationdate"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("tag"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("expraterowid"), false));
            objXMLChildElement.AppendChild(objXMLDocument.ImportNode(UTILITY.GetNewElement("orghierarchy"), false));
            objXMLElement.AppendChild(objXMLChildElement);
            InnerUARList(objXMLDocument, iRateMaintType);

        }

        private void InnerUARList(XmlDocument objXMLDocument, int iRateMaintType)
        {
            string sSQL = string.Empty;
            int totalRows = 0;
            int totalPages = 0;
            XmlElement objXMLChildElement = null;
            XmlElement objXMLElement = null;

            sSQL = "SELECT count(*) Count FROM SYS_POL_EXP_RATES WHERE RATE_MAINTENANCE_TYPE= " + iRateMaintType;
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnectString, sSQL))
            {
                if (objDbReader.Read())
                {
                    totalRows = Conversion.ConvertStrToInteger(objDbReader["Count"].ToString());
                    totalPages = totalRows / UARCurrentPage;
                    if ((totalRows % UARPageSize) > 0)
                    {
                        totalPages = totalPages + 1;
                    }
                }
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewElement("UARRatesList"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLDocument.SelectSingleNode("Document/Document/UARRatesList");
                objXMLChildElement = (XmlElement)objXMLDocument.ImportNode(UTILITY.GetNewEleWithValue("hdTotalPages", totalPages.ToString()), true);
                objXMLElement.AppendChild(objXMLChildElement);
            }
        }
    }

    /// <summary>
    /// Summary description for PolicyOptions.
    /// </summary>
    public class PolOptions
    {
        /// <summary>
        /// Default Construtor
        /// </summary>
        public PolOptions()
        {
        }

        /// <summary>
        /// Stores the PolOptRowId value
        /// </summary>
        private int m_iPolOptRowId = 0;

        /// <summary>
        /// Stores the RoundAmounts value
        /// </summary>
        private bool m_bRoundAmounts = false;

        /// <summary>
        /// Stores the UseYear value
        /// </summary>
        private bool m_bUseYear = false;

        /// <summary>
        /// Stores the Placement value
        /// </summary>
        private int m_iPlacement = 0;

        /// <summary>
        /// Stores the AddedByUser value
        /// </summary>
        private string m_sAddedByUser = string.Empty;

        /// <summary>
        /// Stores the DttmRcdAdded value
        /// </summary>
        private string m_sDttmRcdAdded = string.Empty;

        /// <summary>
        /// Stores the UpdatedByUser value
        /// </summary>
        private string m_sUpdatedByUser = string.Empty;

        /// <summary>
        /// Stores the DttmRcdLastUpd value
        /// </summary>
        private string m_sDttmRcdLastUpd = string.Empty;

        /// <summary>
        /// Stores the DataChanged value
        /// </summary>
        private bool m_bDataChanged = false;

        //rsushilaggar MITS 21495
        /// <summary>
        /// Stores the AuditCancelledPolicy value
        /// </summary>
        private bool m_bAuditCancelledPolicy = false;



        /// <summary>
        /// Read/Write property for PolOptRowId
        /// </summary>
        public int PolOptRowId
        {
            get
            {
                return m_iPolOptRowId;
            }
            set
            {
                m_iPolOptRowId = value;
            }
        }

        /// <summary>
        /// Read/Write property for RoundAmounts
        /// </summary>
        internal bool RoundAmounts
        {
            get
            {
                return m_bRoundAmounts;
            }
            set
            {
                m_bRoundAmounts = value;
            }
        }

        /// <summary>
        /// Read/Write property for UseYear
        /// </summary>
        internal bool UseYear
        {
            get
            {
                return m_bUseYear;
            }
            set
            {
                m_bUseYear = value;
            }
        }

        /// <summary>
        /// Read/Write property for Placement
        /// </summary>
        internal int Placement
        {
            get
            {
                return m_iPlacement;
            }
            set
            {
                m_iPlacement = value;
            }
        }

        /// <summary>
        /// Read/Write property for AddedByUser
        /// </summary>
        internal string AddedByUser
        {
            get
            {
                return m_sAddedByUser;
            }
            set
            {
                m_sAddedByUser = value;
            }
        }

        /// <summary>
        /// Read/Write property for DttmRcdAdded
        /// </summary>
        internal string DttmRcdAdded
        {
            get
            {
                return m_sDttmRcdAdded;
            }
            set
            {
                m_sDttmRcdAdded = value;
            }
        }

        /// <summary>
        /// Read/Write property for UpdatedByUser
        /// </summary>
        internal string UpdatedByUser
        {
            get
            {
                return m_sUpdatedByUser;
            }
            set
            {
                m_sUpdatedByUser = value;
            }
        }

        /// <summary>
        /// Read/Write property for DttmRcdLastUpd
        /// </summary>
        internal string DttmRcdLastUpd
        {
            get
            {
                return m_sDttmRcdLastUpd;
            }
            set
            {
                m_sDttmRcdLastUpd = value;
            }
        }

        /// <summary>
        /// Read/Write property for DataChanged
        /// </summary>
        internal bool DataChanged
        {
            get
            {
                return m_bDataChanged;
            }
            set
            {
                m_bDataChanged = value;
            }
        }

        //rsushilaggar MITS 21495
        /// <summary>
        /// Read/Write property for AuditCancelledPolicy
        /// </summary>
        internal bool AuditCancelledPolicy
        {
            get
            {
                return m_bAuditCancelledPolicy;
            }
            set
            {
                m_bAuditCancelledPolicy = value;
            }
        }


    }
}
