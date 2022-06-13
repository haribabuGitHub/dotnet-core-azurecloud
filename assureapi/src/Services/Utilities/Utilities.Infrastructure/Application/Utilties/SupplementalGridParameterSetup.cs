namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Xml;
    using System.Text;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;

    /// <summary>
    ///Purpose :   This class is responsible for Getting and Setting the Grid Parameters
    /// </summary>
    public class SupplementalGridParameterSetup : UtilitiesUIBase
    {
        #region Private variables
        private readonly string m_sConnString;
        private readonly int m_iClientId = 0;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="p_sUserId">User Id</param>
        /// <param name="p_sPassword">Password</param>
        /// <param name="p_sDSNName">DSN Name</param>
        /// <param name="p_sConnString">Connection String</param>
        public SupplementalGridParameterSetup(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            m_sConnString = p_sConnString;
            m_iClientId = p_iClientId;
        }

        #endregion
        #region Public Functions
        /// <summary>
        /// Retrieves data to load on to the screen
        /// </summary>
        /// <param name="p_objXMLDocument">Blank XML structure for the View UI</param>
        /// <returns>XmlDocument containing data to be shown on screen</returns>
        public XmlDocument Get(XmlDocument p_objXMLDocument)
        {
            DbConnection objDbConnection;
            bool isSetDefault = false;
            try
            {
                StringBuilder sbSql = new StringBuilder();
                sbSql.Append("SELECT * FROM GRID_SYS_PARMS");
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnString, sbSql.ToString()))
                {
                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText = objReader["MIN_ROWS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText = objReader["MAX_ROWS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText = objReader["MIN_COLS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText = objReader["MAX_COLS"].ToString();
                            isSetDefault = false;
                        }
                        else
                        {
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText = "1";
                            isSetDefault = true;
                        }

                    }
                }
                if (isSetDefault) {
                    sbSql.Clear();
                    sbSql.Append("INSERT INTO GRID_SYS_PARMS VALUES ('1','1','1','1')");
                    using (objDbConnection = DbFactory.GetDbConnection(m_sConnString))
                    {
                        if (objDbConnection != null)
                        {
                            objDbConnection.Open();
                            objDbConnection.ExecuteNonQuery(sbSql.ToString());
                            objDbConnection.Close();
                        }
                    }
                }

                return p_objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Get.Error", m_iClientId), p_objEx);
            }

        }
        /// <summary>
        /// Saves the selected View information into the database
        /// </summary>
        /// <param name="p_objXMLDocument">XmlDocument containing Updated or new view info</param>
        /// <returns>boolean for success/failure</returns>
        public bool Save(XmlDocument p_objXMLDocument)
        {
            DbWriter writer;
            try
            {
               StringBuilder sbSql = new StringBuilder();
               int minrows = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText);
               int maxrows = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText);
               int mincols = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText);
               int maxcols = Conversion.ConvertStrToInteger(p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText);

                ValidateValue(minrows, maxrows, mincols, maxcols);
                writer = DbFactory.GetDbWriter(m_sConnString);
                writer.Tables.Add("GRID_SYS_PARMS");
                writer.Fields.Add("MIN_ROWS", p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText);
                writer.Fields.Add("MAX_ROWS", p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText);
                writer.Fields.Add("MIN_COLS", p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText);
                writer.Fields.Add("MAX_COLS", p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText);

                sbSql.Append("SELECT * FROM GRID_SYS_PARMS");
                using (DbReader objReader = DbFactory.GetDbReader(m_sConnString, sbSql.ToString()))
                {
                    if (objReader != null && objReader.Read())
                    {
                        string sRowToUpdate = objReader["MIN_ROWS"].ToString();
                        writer.Where.Add(string.Format(" MIN_ROWS = {0}", sRowToUpdate));
                    }
                }
                if (writer.Fields.Count > 0)
                {
                    writer.Execute();
                }
                return true;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Get.Error", m_iClientId), p_objEx);
            }
           
        }
        #endregion

        #region Private Functions

        private void ValidateValue(int minrows, int maxrows, int mincols, int maxcols)
        {
                if (minrows < 0 || minrows > 100 || maxrows < 0 || maxrows > 100 || mincols < 0 || mincols > 100 || maxcols < 0 || maxcols > 100)
                {
                    throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Invalid.Error", m_iClientId));
                }
                if (minrows > maxrows)
                {
                    throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Msgvalidationrows.Error", m_iClientId));
                }
                if (mincols > maxcols)
                {
                    throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Msgvalidationcolumns.Error", m_iClientId));
                }
        }
        #endregion
    }
}