using System;
using Microsoft.Extensions.Configuration;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System.Collections;
using System.Xml.Linq;
using Claims.Settings;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>	
	///	Implements the functionality of Navigation Tree Customization.
	/// </summary>
    public class NavigationTreeCustomization
    {
        readonly string m_connectionString = "";
        private readonly Hashtable CustomOptions;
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
        /// Default constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string parameter</param>
        public NavigationTreeCustomization(string p_sConnString, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            CustomOptions = new Hashtable();
            m_connectionString = p_sConnString;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;

            CustomOptions.Add("ADJ_AUTO_EXPANSION", "AdjusterExpansion");
               
            CustomOptions.Add("POL_AUTO_EXPANSION", "PolicyExpansion");
        }
          
        public NavigationTreeCustomization(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_iClientId = p_iClientId;
            CustomOptions = new Hashtable();
            m_connectionString = p_sConnString;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;

            CustomOptions.Add("ADJ_AUTO_EXPANSION", "AdjusterExpansion");

            CustomOptions.Add("POL_AUTO_EXPANSION", "PolicyExpansion");
        }
        
		/// <summary>
        /// Gets the Auto Assign Adjuster Customization data.
		/// </summary>
        public XDocument GetCustomization(XDocument XDoc)
		{
            DbConnection objCon = null;
            XElement XElm = null;
            String sSQL = String.Empty;
            try
            {
                sSQL = "SELECT PARM_NAME, STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME IN ('DUMMY_ITEM'";
                foreach (DictionaryEntry entry in CustomOptions)
                {
                    sSQL += ", '" + entry.Key.ToString() + "'";
                }
                sSQL += ")";
                using (objCon = DbFactory.GetDbConnection(m_connectionString))
                {
                    objCon.Open();
                    using (Claims.Db.DbReader rdr = objCon.ExecuteReader(sSQL))
                    {
                        while (rdr.Read())
                        {
                            XElm = XDoc.Root.Element(CustomOptions[rdr["PARM_NAME"]].ToString());
                            if (!string.IsNullOrEmpty(Convert.ToString(XElm)) && (rdr["STR_PARM_VALUE"].ToString() == (-1).ToString() || rdr["STR_PARM_VALUE"].ToString() == (0).ToString()))
                            {
                                XElm.Value = rdr["STR_PARM_VALUE"].ToString();
                            }
                        }
                    }

                }
              
                return XDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("NavigationTreeCustomization.GetCustomization.Err", m_iClientId), p_objEx);
            }
        }

		/// <summary>
		/// Saves the Auto Assign Adjuster Customization to the database
		/// </summary>
		public void SaveCustomization(XDocument XDoc)
		{
            DbConnection objCon = null;
            XElement XElm = null;
            String sSQL = String.Empty;
            String sInClause = String.Empty;
			try
			{
                using (objCon = DbFactory.GetDbConnection(m_connectionString))
                {
                    objCon.Open();
                    sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = CASE PARM_NAME";
                    foreach (DictionaryEntry entry in CustomOptions)
                    {
                        XElm = XDoc.Root.Element(entry.Value.ToString());

                        if (!string.IsNullOrEmpty(Convert.ToString(XElm)) && (XElm.Value == (-1).ToString() || XElm.Value == (0).ToString()))
                        {
                            sSQL += " WHEN '" + entry.Key.ToString() + "' THEN '" + XElm.Value + "'";
                            if (sInClause == String.Empty)
                            {
                                sInClause = "('" + entry.Key.ToString() + "'";
                            }
                            else
                            {
                                sInClause += ",'" + entry.Key.ToString() + "'";
                            }
                        }
                    }
                    if (sInClause != String.Empty)
                    {
                        sSQL = sSQL + " END WHERE PARM_NAME IN " + sInClause + ")";
                        objCon.ExecuteNonQuery(sSQL); 
                       
                        SysSettings objSys = new SysSettings(m_connectionString, m_iClientId, configKeys, connectionStrings);
                        objSys.SaveSystemSettings();
                       
                    }

                }
			}
			catch(Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("NavigationTreeCustomization.SaveCustomization.Err", m_iClientId), p_objEx); 
			}
		}
	}
}
