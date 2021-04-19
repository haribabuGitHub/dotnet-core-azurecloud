using System;
using System.Xml;
using System.Text;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class is responsible for Getting and Setting the Grid Parameters
    /// </summary>
    public class SupplementalGridParameterSetup
    {
        #region Private variables
        private string m_sConnString = "";
        private string m_sUserId = "";
        private string m_sPassword = "";
        private string m_sDSNName = "";
        private int m_iClientId=0;
        #endregion

        #region Constructor
		/// <summary>
		/// Constructor, initializes the variables to the default value
		/// </summary>
		/// <param name="p_sUserId">User Id</param>
		/// <param name="p_sPassword">Password</param>
		/// <param name="p_sDSNName">DSN Name</param>
		/// <param name="p_sConnString">Connection String</param>
        public SupplementalGridParameterSetup(string p_sUserId, string p_sPassword, string p_sDSNName, string p_sConnString, int p_iClientId)
		{
			m_sDSNName = p_sDSNName;
			m_sUserId = p_sUserId;
			m_sPassword = p_sPassword;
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
            DbConnection objDbConnection = null;
            StringBuilder sbSql = null;
            DbReader objReader = null;
          
           try
            {
                sbSql = new StringBuilder();

                
                    sbSql.Append("SELECT * FROM GRID_SYS_PARMS");
                    objReader = DbFactory.GetDbReader(m_sConnString, sbSql.ToString());
                    if (objReader != null)
                    {
                        if (objReader.Read())
                        {
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText = objReader["MIN_ROWS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText = objReader["MAX_ROWS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText = objReader["MIN_COLS"].ToString();
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText = objReader["MAX_COLS"].ToString();
                            
                           
                        }
                        else
                        {
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText = "1";
                            p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText = "1";
                            sbSql.Remove(0, sbSql.Length);
                            sbSql.Append("INSERT INTO GRID_SYS_PARMS VALUES ('1','1','1','1')");
                            objDbConnection = DbFactory.GetDbConnection(m_sConnString);
                            if (objDbConnection != null)
                            {
                                objDbConnection.Open();
                                objDbConnection.ExecuteNonQuery(sbSql.ToString());
                                objDbConnection.Close();
                            }
                        }
                        if (objReader != null)
                        {
                            objReader.Dispose();
                        }
                    }
               
                   

                

                return p_objXMLDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                    objReader = null;
                }
                p_objXMLDocument = null;
                if (objDbConnection != null)
                    objDbConnection.Dispose();
                

            }
        }
        /// <summary>
        /// Saves the selected View information into the database
        /// </summary>
        /// <param name="p_objXMLDocument">XmlDocument containing Updated or new view info</param>
        /// <returns>boolean for success/failure</returns>
        public bool Save(XmlDocument p_objXMLDocument)
        {
        
            StringBuilder sbSql = null;
            DbReader objReader = null;
            string sRowToUpdate = null;
            DbWriter writer = null;
            try
            {
                sbSql = new StringBuilder();
                writer = DbFactory.GetDbWriter(m_sConnString);
                writer.Tables.Add("GRID_SYS_PARMS");
                writer.Fields.Add("MIN_ROWS", p_objXMLDocument.SelectSingleNode("/GridParameters/MinRows").InnerText);
                writer.Fields.Add("MAX_ROWS", p_objXMLDocument.SelectSingleNode("/GridParameters/MaxRows").InnerText);
                writer.Fields.Add("MIN_COLS", p_objXMLDocument.SelectSingleNode("/GridParameters/MinCols").InnerText);
                writer.Fields.Add("MAX_COLS", p_objXMLDocument.SelectSingleNode("/GridParameters/MaxCols").InnerText);
                sbSql.Append("SELECT * FROM GRID_SYS_PARMS");
                objReader = DbFactory.GetDbReader(m_sConnString, sbSql.ToString());
                if (objReader != null)
                {
                   if (objReader.Read())
                    {
                        sRowToUpdate = objReader["MIN_ROWS"].ToString();
                        writer.Where.Add(string.Format(" MIN_ROWS = {0}", sRowToUpdate));
                    }
                    
                }
                
                if (writer.Fields.Count > 0)
                {
                    writer.Execute();
                }
                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SupplementalGridParameterSetup.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                if (objReader != null)
                {
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }
                    objReader.Dispose();
                    objReader = null;
                }
                p_objXMLDocument = null;
                writer = null;
            }
        }
       #endregion
    }
}
