using System;
using System.Xml;
using Utilities.Infrastructure.Common;
using Utilities.Infrastructure.UtilitiesAdaptor;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.BusinessAdaptor.RMUtilities.Intefaces;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Claims.Models;

namespace Utilities.Infrastructure
{

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Administrative Tracking.
    /// </summary>
    public class TableManagerAdaptor : BusinessAdaptorBase, ITableManagerAdaptor
    {
        /// <summary>
        /// Default Constructor
        /// </summary>
        public TableManagerAdaptor() { }

        #region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableManager.CreateTable() method.
        ///		Creates table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool CreateTable(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            TableManager objTblMgr = null;
            string sysTableName = string.Empty;
            string userTableName = string.Empty;
            XmlElement objElement = null;
            string tableType = string.Empty;
            bool allowSoftDelete = false;
            try
            {
                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='SysTableName']");
                sysTableName = objElement.InnerText;

                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='UserTableName']");
                userTableName = objElement.InnerText;

                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='TableType']");
                tableType = objElement.InnerText;
                //gagnihotri MITS 11995 Changes made for Audit table
                //objTblMgr = new TableManager(connectionString);

                //start: added by nitin goel
                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='AllowSoftDelete']");
                if (objElement != null)
                    allowSoftDelete = Convert.ToBoolean(objElement.InnerText);
                //end:added by nitin goel

                objTblMgr = new TableManager(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.LoginName, clientId, configJson, ConnectionStringKeys);



                objTblMgr.CreateTable(sysTableName, userTableName, tableType, allowSoftDelete);

                return true;
            }
            catch (RMAppException objException)
            {
                //Geeta 07-Oct-06 - Modified for MITS no 8020 for duplicate tables
                objErrOut.Add(objException, BusinessAdaptorErrorType.SystemError);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.CreateTable.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTblMgr = null;
                objElement = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableManager.DeleteTable() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool DeleteTable(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            TableManager objTblMgr = null;
            string sysTableName = string.Empty;         //System Table Name passed in the input XML document
            string userTableName = string.Empty;            //User Table Name passed in the input XML document
            XmlElement objElement = null;

            try
            {
                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='SysTableName']");
                sysTableName = objElement.InnerText.ToUpper().Trim();

                objElement = (XmlElement)objXmlIn.SelectSingleNode("//control[@name='UserTableName']");
                userTableName = objElement.InnerText.Trim();

                objTblMgr = new TableManager(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);

                objTblMgr.DeleteTable(sysTableName, userTableName);

                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.DeleteTable.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTblMgr = null;
                objElement = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.Get() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetFieldList(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            FieldList objFieldList = null;
            IndexList objIndexList = null;
            try
            {
                objFieldList = new FieldList(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
                objXmlOut = objFieldList.Get(objXmlIn);

                objIndexList = new IndexList(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                objXmlOut = objIndexList.GetIndexList(objXmlOut);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.GetFieldList.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objFieldList = null;
                objIndexList = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Get() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            TableField objTableField = null;
            try
            {
                //Mgaba2:R7:Need Login name in case Hist Tracking is ON
                //objTableField = new TableField(connectionString);
                objTableField = new TableField(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.LoginName, clientId, configJson, ConnectionStringKeys);
                objXmlOut = objTableField.Get(objXmlIn, userLogin);
                //objXmlOut=objTableField.Get(objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.GetField.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTableField = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Save() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool SaveField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            TableField objTableField = null;
            try
            {
                objTableField = new TableField(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, userLogin.objRiskmasterDatabase.DataSourceId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);

                objXmlOut = objTableField.Save(objXmlIn);

                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.SaveField.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTableField = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objXmlIn"></param>
        /// <param name="objXmlOut"></param>
        /// <param name="objErrOut"></param>
        /// <returns></returns>
        public bool SaveFieldPowerview(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, string authToken)
        {
            TableField objTableField = null;
            string[] xmlFormName;
            //RMA-4691 - start - Supplementals not getting update in Riskmaster views case of Non-Powerviewable FDM pages
            XmlNode objPowerviewableNode = null;
            bool isPowerviewable = true;
            bool isSuccess = false;
            //RMA-4691 - end
            try
            {
                objTableField = new TableField(userLogin.LoginName, userLogin.Password, userLogin.objRiskmasterDatabase.DataSourceName, userLogin.objRiskmasterDatabase.DataSourceId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);

                //Abhishek: To upgrade Supplemental fields in aspx
                XmlNode objNod = objXmlIn.SelectSingleNode("//control[@name='XmlFormToUpgrade']");
                if (objNod != null && objNod.InnerXml != string.Empty)
                {
                    xmlFormName = objNod.InnerXml.Split(new Char[] { ',' });

                    for (int i = 0; i < xmlFormName.Length; i++)
                    {
                        //RMA-4691 - start - Supplementals not getting update in Riskmaster views case of Non-Powerviewable FDM pages
                        objPowerviewableNode = objXmlIn.SelectSingleNode("//control[@name='Powerviewable']");
                        if (objPowerviewableNode != null && !string.IsNullOrWhiteSpace(objPowerviewableNode.InnerText))
                            isPowerviewable = Conversion.CastToType<bool>(objPowerviewableNode.InnerText, out isSuccess);
                        objTableField.UpgradeXmlToAspx(xmlFormName[i], isPowerviewable, authToken);
                        //objTableField.UpgradeXmlToAspx(xmlFormName[i]);
                        //RMA-4691 - end
                    }
                }

                // Naresh : To upgrade Juris fields in aspx
                objNod = objXmlIn.SelectSingleNode("//control[@name='TableType']");
                if (objNod != null && objNod.InnerText == "9")
                {
                    objNod = objXmlIn.SelectSingleNode("//control[@name='SysTableName']");

                    if (objNod != null && objNod.InnerText != null)
                    {
                        objTableField.UpgradeXmlToAspxJuris(objNod.InnerText, authToken);
                    }
                }

                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, "TableManagerAdaptor.SaveField_PVUpgrade.Error", BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objTableField = null;
                objPowerviewableNode = null;
            }
        }


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.GetAddIndex() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetAddIndex(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            IndexList objIndexList = null;
            try
            {
                objIndexList = new IndexList(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                objXmlOut = objIndexList.GetAddIndex(objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.GetAddIndex.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objIndexList = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.FieldList.CreateIndex() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool CreateIndex(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            IndexList objIndexList = null;
            try
            {
                objIndexList = new IndexList(userLogin.objRiskmasterDatabase.ConnectionString, clientId);
                objXmlOut = objIndexList.CreateIndex(objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.CreateIndex.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objIndexList = null;
            }
        }


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.TableField.Get() method.
        ///		deletes table in the Database
        /// </summary>
        /// <param name="objXmlIn">XML containing the input parameters needed
        ///		The structure of input XML document would be:
        /// </param>
        /// <param name="objXmlOut">Null</param>
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool SwapField(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            FieldList objTableField = null;
            try
            {
                //gagnihotri MITS 11995 Changes made for Audit table
                //objTableField = new FieldList(connectionString);
                objTableField = new FieldList(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.LoginName, clientId, userLogin, configJson, ConnectionStringKeys);
                objXmlOut = objTableField.SwapField(objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.SwapField.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTableField = null;
            }
        }
        /// <summary>
        /// Added by Shivendu for Supplemental Grid.
        /// Gets Max Min Rows,Grid Columns in edit mode
        /// </summary>
        /// <param name="objXmlIn">Input XML</param>
        /// <param name="objXmlOut">Output XML</param>
        /// <param name="objErrOut">true/false for success/failure</param>
        /// <returns></returns>
        public bool GetGridInformation(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            TableField objTableField = null;
            try
            {
                objTableField = new TableField(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                objXmlOut = objTableField.GetGridInformation(objXmlIn);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("TableManagerAdaptor.SaveField.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTableField = null;
            }
        }
        //Asharma326 MITS 32386 Starts
        public bool UpdateAllFASFields(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            string tableName = string.Empty;
            string checkUncheckFields = string.Empty;
            TableField objTableField = null;
            try
            {
                XmlNode objNod = objXmlIn.SelectSingleNode("//control[@name='SysTableName']");
                if (objNod != null && objNod.InnerXml != string.Empty)
                {
                    tableName = objNod.InnerText;
                }
                objNod = objXmlIn.SelectSingleNode("//control[@name='chkAllFASReportable']");
                if (objNod != null && objNod.InnerXml != string.Empty)
                {
                    checkUncheckFields = objNod.InnerText;
                }
                //call applciation
                objTableField = new TableField(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
                objTableField.UpdateAllFASFields(tableName, checkUncheckFields);
                return true;
            }
            catch (RMAppException objException)
            {
                objErrOut.Add(objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception objException)
            {
                objErrOut.Add(objException, Globalization.GetString("UpdateAllFASFields.SaveField.Error", clientId), BusinessAdaptorErrorType.Error);//psharma206 jira 57
                return false;
            }
            finally
            {
                objTableField = null;
            }
        }
        //Asharma326 MITS 32386 Ends
        #endregion
    }
}