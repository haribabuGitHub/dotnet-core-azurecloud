
namespace Utilities.Infrastructure
{
    using System;
    using System.IO;
    using System.Security;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Settings;

   
    /// <summary>	
    ///	This class is used to call the application layer component for CustomizeUserList class  
    /// </summary>
    public class CustomizeUserListAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        public CustomizeUserListAdaptor() { }
        #endregion

        #region Public Function
        /// <summary>
        /// This function returns xml containing user list to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	Input Xml format is
        ///	<WorkersCompTransMapping><WCJurisdictions></WCJurisdictions></WorkersCompTransMapping>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>	

        public bool GetUserList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            CustomizeUserList objCustomizeUserList = null;
            SysSettings oSettings = null;
            XmlNode callerNode; 
            string sSQL = string.Empty;
            bool bRestrictDiariesFlag = false;
            string sRestrictDiaries = string.Empty;
            try
            {
                objCustomizeUserList = new CustomizeUserList(connectionString, userLogin.objRiskmasterDatabase.DataSourceId.ToString(),
                    securityConnectionString, userLogin.UserId, base.ClientId, configKeys, connectionStringKeys);
               
                callerNode = p_objXmlIn.SelectSingleNode("//caller");                
                if (callerNode == null)
                {
                  
                    oSettings = new SysSettings(m_userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, configKeys, connectionStringKeys);
                    
                    sSQL = "SELECT OS.GROUP_ID, OS.GROUP_NAME, OS.RESTRICTDIARIES_FLAG FROM ORG_SECURITY OS  WHERE OS.GROUP_ID IN (SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = (SELECT SUPER_GROUP_ID FROM GROUP_MAP WHERE DELETED_FLAG != -1 AND GROUP_ID = " + m_userLogin.BESGroupId + "))";
                    using (DbReader objReader = DbFactory.GetDbReader(m_userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            sRestrictDiaries = Conversion.ConvertObjToStr(objReader.GetValue("RESTRICTDIARIES_FLAG"));
                            if (!string.IsNullOrEmpty(sRestrictDiaries) && sRestrictDiaries.Equals("1"))
                            {
                                bRestrictDiariesFlag = true;
                            }
                        }
                    }

                    if (m_userLogin.objRiskmasterDatabase.OrgSecFlag && bRestrictDiariesFlag)
                    {
                        p_objXmlOut = objCustomizeUserList.GetUserListByBESGroup(p_objXmlIn, m_userLogin.BESGroupId);
                    }
                    else
                    {
                        p_objXmlOut = objCustomizeUserList.GetUserList(p_objXmlIn);
                    }
                     
                }
                else if (callerNode != null && (callerNode.InnerText == "MobileAdjuster" || callerNode.InnerText == "MobilityAdjuster"))
                {
                    p_objXmlOut = objCustomizeUserList.GetUserListForMobileAdjuster(p_objXmlIn);
                }

                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("CustomizeUserListAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objCustomizeUserList = null;
                oSettings = null;
            }
        }

        /// <summary>
        /// This function returns xml containing customized user list to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///	Output structure is as follows-:
        ///	Input Xml format is
        ///	<CustomizeUserList><CustomUserId></CustomUserId></CustomizeUserList>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool SaveCustomizedUserList(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            CustomizeUserList objCustomizeUserList = null;
            XmlNode ChkChangeFlagnode = null; 
            try
            {
                objCustomizeUserList = new CustomizeUserList(connectionString, userLogin.objRiskmasterDatabase.DataSourceId.ToString(),
                    securityConnectionString, userLogin.UserId, base.ClientId, configKeys, connectionStringKeys);

                if (p_objXmlIn != null)
                {
                    ChkChangeFlagnode = p_objXmlIn.SelectSingleNode("//ChkChangeFlag");
                    if (ChkChangeFlagnode.InnerText == "Save")
                    {
                        p_objXmlOut = objCustomizeUserList.SaveCustomizedUserList(p_objXmlIn, userLogin.UserId);
                    }
                    else if (ChkChangeFlagnode.InnerText == "Delete")
                    {
                        p_objXmlOut = objCustomizeUserList.DeleteCustomizedUserList(p_objXmlIn, userLogin.UserId);
                    }
                    else
                        p_objXmlOut = objCustomizeUserList.GetCustomizedUserList(p_objXmlIn, userLogin.UserId);
                }
                return true;
            }            
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("CustomizeUserListAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objCustomizeUserList = null;                
            }
        }
        #endregion
    }
}
