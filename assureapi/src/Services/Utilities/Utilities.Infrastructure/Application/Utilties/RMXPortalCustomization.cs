

using System;
using System.IO;
using System.Data;
using System.Collections;
using System.Xml;
using System.Text;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class deals with adding users via the Customized User list
    /// </summary>
    public class RMXPortalCustomization 
    {
        #region Private variables
        /// <summary>
        /// Connection string
        /// </summary>
        private readonly string m_sDSN = "";
        /// <summary>
        /// Secure DB Connection string
        /// </summary>
        private readonly string m_sSecDSN = "";
        /// <summary>
        /// DSN id
        /// </summary>
        private readonly string m_sDsnId = "";

        private readonly int m_ClientId = 0;

        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public RMXPortalCustomization() { }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnString">Connection string</param>

        public RMXPortalCustomization(string p_sDSN, string p_sDsnId, string p_sSecureDSN, int p_iClientId)
        {
            m_sDSN = p_sDSN;
            m_sDsnId = p_sDsnId;
            m_sSecDSN = p_sSecureDSN;
            m_ClientId = p_iClientId;
        }
        #endregion


        #region Public Functions

        public DataSet GetUserList()
        {
            
            StringBuilder sbSql = null;
            string sSQL = "";
            Hashtable hstModuleGroups = new Hashtable();
            int iGrpId = 0;
            string sGrpName = string.Empty;
            IDictionaryEnumerator ideModuleGroup ;
            DataSet objDsUsers = null;

            try
            {

                sbSql = new StringBuilder();
                sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_DETAILS_TABLE.LOGIN_NAME FROM USER_DETAILS_TABLE, USER_TABLE WHERE DSNID=");                
                sbSql.Append(m_sDsnId);
                sbSql.Append(" AND USER_TABLE.USER_ID <> 0 AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ORDER BY USER_DETAILS_TABLE.LOGIN_NAME");

                objDsUsers = Claims.Db.DbFactory.GetDataSet(m_sSecDSN, sbSql.ToString(), m_ClientId);
                objDsUsers.Tables[0].TableName = "Users";
                int iUserCount =  objDsUsers.Tables[0].Rows.Count ;
               
                objDsUsers.Tables[0].Columns.Add("GROUP_NAME");
               

                    sSQL = "SELECT GROUP_ID, GROUP_NAME FROM USER_GROUPS ORDER BY GROUP_NAME";
                    using (DbReader objReader = Claims.Db.DbFactory.GetDbReader(m_sDSN,sSQL))
                    {
                        while (objReader.Read())
                        {
                            iGrpId = objReader.GetInt("GROUP_ID");
                            sGrpName = objReader.GetString("GROUP_NAME");
                            if (iGrpId != 0 && sGrpName.Length > 0)
                            {
                                hstModuleGroups.Add(iGrpId, sGrpName);
                            }
                        }
                    }

                    ideModuleGroup = hstModuleGroups.GetEnumerator();
                    while (ideModuleGroup.MoveNext())
                    {
                      objDsUsers = GetUsersData( ideModuleGroup, iUserCount, objDsUsers);
                    }

                return objDsUsers;
            }
            catch (RMAppException )
            {
                throw ;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CustomizeUserList.Get.Error",m_ClientId), p_objEx);
            }
            finally
            {
                objDsUsers = null;
                sbSql = null;
                ideModuleGroup = null; ;
                hstModuleGroups = null;

            }
        }



 
        #endregion

        private DataSet GetUsersData(IDictionaryEnumerator ideModuleGroup, int iUserCount, DataSet objDsUsers)
        {
            try
            {
                string sSQL = "SELECT USER_ID FROM USER_MEMBERSHIP WHERE GROUP_ID=" + ideModuleGroup.Key.ToString();
                int iUserId = 0, i = 0, j = 0;
                string sGroupName = ideModuleGroup.Value.ToString();

                using (DataSet objDsGroups = Claims.Db.DbFactory.GetDataSet(m_sDSN, sSQL.ToString(), m_ClientId))
                {

                    int iGroupsCount = objDsGroups.Tables[0].Rows.Count;

                    for (i = 0; i < iGroupsCount; i++)
                    {
                        iUserId = Convert.ToInt32(objDsGroups.Tables[0].Rows[i]["USER_ID"]);
                        for (j = 0; j < iUserCount; j++)
                        {
                            objDsUsers.Tables[0].Rows[j]["GROUP_NAME"] = Convert.ToInt32(objDsUsers.Tables[0].Rows[j]["USER_ID"]) == iUserId ? sGroupName : objDsUsers.Tables[0].Rows[j]["GROUP_NAME"];
                        }
                    }

                }
            }
            catch (RMAppException)
            {
                throw;
            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CustomizeUserList.Get.Error", m_ClientId), p_objEx);
            }
            return objDsUsers;
        }



    }
}
