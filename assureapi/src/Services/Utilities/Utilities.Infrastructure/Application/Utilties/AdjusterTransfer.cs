using System;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Collections;
using System.Xml;
using System.Text;
using Claims.Common;
using Claims.Settings;
using Claims.Db;
using Claims.Security;
using Claims.ExceptionTypes;
using Claims.Models;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Purpose :   This class Creates, Edits, Fetches adjuster transfer information.
	/// </summary>
	public class AdjusterTransfer
	{
		#region Input/Output Xml
		/*
		<Adjuster>
			<control name="AvailClaims" type="combobox" title="Available Claims:">
				<option value="295">DI2003000295</option>
			</control>
			<control name="FromAdjuster" type="combobox" title="From Adjuster" value="168">
				<option value="">
				</option>
				<option value="168">Adjuster, Anna</option>
			 
			</control>

			<control name="ToAdjuster" type="combobox" title="To Adjuster" value="218">
				<option value="">
				</option>
				<option value="168">Adjuster, Anna</option>

			</control>
			<control name="SelectedClaims" type="combobox" title="Selected Claims" value="295">
			</control>
			<control name="OnlyOpenClaims" type="checkbox" title="Only Open Claims" value="1" />
		</Adjuster>
		*/
		#endregion

		#region private variables
		/// <summary>
		/// Connection string
		/// </summary>
		private string m_sDSN="";
        private int m_iClientId = 0;
        public string m_sLoginName = string.Empty;

		/// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

		/// <summary>
		/// Connection String List property
		/// </summary>
		private ConnectionStrings connectionStrings;
		#endregion

		#region Properties
		/// <summary>
		/// Connection string
		/// </summary>
		public string DSN
		{
			set
			{
				m_sDSN=value;
			}	

		}
		#endregion

		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public AdjusterTransfer(IConfiguration configJson, ConnectionStrings ConnectionStringKeys) { 
			localConfig = configJson;
			connectionStrings = ConnectionStringKeys;
		}
		/// <summary>
		/// Constuctor
		/// </summary>
		/// <param name="p_sDSN">Connection string</param>
        public AdjusterTransfer(string p_sDSN, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			localConfig = configJson;
			m_sDSN =p_sDSN;
            m_iClientId = p_iClientId;
			connectionStrings = ConnectionStringKeys;
		}
		#endregion

		#region Public Functions
		
		/// <summary>
		/// Retrieves data to load on to the screen
		/// </summary>
		/// <returns>XmlDocument containing data to be shown on screen</returns>
		public XmlDocument Get()
		{
			XmlElement objElement=null;
			XmlNode objNode=null;
			XmlNode objToNode=null;
			DataSet objDS=null;
			XmlDocument objXmlDocument=null;
			StringBuilder sbSql=null;
            SysSettings objSettings = null;
			try
			{
                objSettings = new SysSettings(m_sDSN,m_iClientId, localConfig, connectionStrings);
				objXmlDocument=new XmlDocument();
				sbSql=new StringBuilder();
				sbSql.Append("<Adjuster>");
                sbSql.Append("<control name='AvailClaims' type='combobox'> </control>");
				sbSql.Append("<control name='FromAdjuster' type='combobox' title='From Adjuster'> </control>");
				sbSql.Append("<control name='ToAdjuster' type='combobox' title='To Adjuster'> </control>");
				sbSql.Append("<control name='SelectedClaims' type='combobox' title='Selected Claims'> </control>");
				sbSql.Append("<control name='OnlyOpenClaims' type='checkbox' title='Only Open Claims' value='1'/>");
				sbSql.Append("</Adjuster>");
				objXmlDocument.LoadXml(sbSql.ToString());
				objNode=objXmlDocument.SelectSingleNode("//control[@name='FromAdjuster']"); 
				objElement=objXmlDocument.CreateElement("option");
				objElement.SetAttribute("value","");
				objElement.InnerText="";
				objNode.AppendChild(objElement);
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT LAST_NAME,FIRST_NAME,ENTITY_ID  ");
                if (objSettings.UseEntityRole)
                {
                    sbSql.Append(" FROM ENTITY WHERE ENTITY_ID IN (SELECT DISTINCT ADJUSTER_EID FROM CLAIM_ADJUSTER) AND");
                }
                else
                {
                    sbSql.Append(" FROM ENTITY WHERE ENTITY_TABLE_ID=1047 AND ");
                }
				sbSql.Append("  DELETED_FLAG=0");
                sbSql.Append(" ORDER BY UPPER(LAST_NAME)");
				objDS=DbFactory.GetDataSet(m_sDSN,sbSql.ToString(), m_iClientId);
				foreach(DataRow dr in objDS.Tables[0].Rows)
				{
					objElement=objXmlDocument.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(dr["ENTITY_ID"]));
					objElement.InnerText=Conversion.ConvertObjToStr(dr["LAST_NAME"])+", "+Conversion.ConvertObjToStr(dr["FIRST_NAME"]);
					objNode.AppendChild(objElement);
				}
				objToNode=objXmlDocument.SelectSingleNode("//control[@name='ToAdjuster']"); 
				objElement=objXmlDocument.CreateElement("option");
				objElement.SetAttribute("value","");
				objElement.InnerText="";
				objToNode.AppendChild(objElement);
				foreach(DataRow dr in objDS.Tables[0].Rows)
				{
					objElement=objXmlDocument.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(dr["ENTITY_ID"]));
					objElement.InnerText=Conversion.ConvertObjToStr(dr["LAST_NAME"])+", "+Conversion.ConvertObjToStr(dr["FIRST_NAME"]);
					objToNode.AppendChild(objElement);
				}
				return objXmlDocument;
				
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.Get.Error", m_iClientId), p_objEx);	
			}
			finally
			{
				objXmlDocument=null;
				objElement=null;
				objNode=null;
				objToNode=null;
				sbSql=null;
				objDS.Dispose();
			}
			
		}
		
		/// <summary>
		/// Retrieves Claims data to load on to the screen
		/// </summary>
		/// <returns>XmlDocument containing data to be shown on screen</returns>
		public XmlDocument GetAvailableClaims(XmlDocument p_objDoc)
		{
			XmlElement objElement=null;
			XmlNode objNode=null;
			DataSet objDS=null;
			string sAdjusterId="";
			StringBuilder sbSql=null;
			string sOnlyOpenClaims="";
			XmlDocument objXmlDocument=null;
			try
			{
				objXmlDocument=new XmlDocument();
				sbSql=new StringBuilder();
				sbSql.Append("<Adjuster>");
                
				sbSql.Append("<control name='AvailClaims' type='combobox' title='Available Claims:'> </control>");
                sbSql.Append("<control name='FromAdjuster' type='combobox' title='From Adjuster'> </control>");
                sbSql.Append("<control name='ToAdjuster' type='combobox' title='To Adjuster'> </control>");
                sbSql.Append("<control name='SelectedClaims' type='combobox' title='Selected Claims'> </control>");
                sbSql.Append("<control name='OnlyOpenClaims' type='checkbox' title='Only Open Claims' value='1'/>");
				sbSql.Append("</Adjuster>");
				objXmlDocument.LoadXml(sbSql.ToString());
				objNode=p_objDoc.SelectSingleNode("//control[@name='OnlyOpenClaims']"); 
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					sOnlyOpenClaims=objNode.InnerText;
				}
				objNode=p_objDoc.SelectSingleNode("//control[@name='FromAdjuster']"); 
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					sAdjusterId=objNode.InnerText;
				}
				if (sAdjusterId!="")
				{
					objNode=objXmlDocument.SelectSingleNode("//control[@name='AvailClaims']"); 
					sbSql=new StringBuilder();
					sbSql.Append(" SELECT CLAIM_NUMBER,CLAIM.CLAIM_ID   ");
					sbSql.Append(" FROM CLAIM, CLAIM_ADJUSTER, CODES ");
					sbSql.Append(" WHERE CLAIM.CLAIM_ID=CLAIM_ADJUSTER.CLAIM_ID  ");
					sbSql.Append(" AND CLAIM.CLAIM_STATUS_CODE = CODES.CODE_ID  ");
					sbSql.Append(" AND CLAIM.CLAIM_STATUS_CODE = CODES.CODE_ID  ");
					sbSql.Append(" AND ADJUSTER_EID ="+sAdjusterId);
					sbSql.Append(" AND CURRENT_ADJ_FLAG <> 0 ");
					if (sOnlyOpenClaims.Trim().ToLower().Equals("true"))
					{
						sbSql.Append(" AND CODES.RELATED_CODE_ID = 9");
					}
					sbSql.Append(" ORDER BY CLAIM_NUMBER");
                    objDS = DbFactory.GetDataSet(m_sDSN, sbSql.ToString(), m_iClientId);
					foreach(DataRow dr in objDS.Tables[0].Rows)
					{
						objElement=objXmlDocument.CreateElement("option");
						objElement.SetAttribute("value",Conversion.ConvertObjToStr(dr["CLAIM_ID"]));
						objElement.InnerText=Conversion.ConvertObjToStr(dr["CLAIM_NUMBER"]);
						objNode.AppendChild(objElement);
					}
				}
				return objXmlDocument;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.GetAvailableClaims.Error", m_iClientId), p_objEx);	
			}
			finally
			{
				objXmlDocument=null;
				objElement=null;
				objNode=null;
				sbSql=null;
				if (objDS!=null)
				objDS.Dispose();
			}
			
		}
		
		/// <summary>
		/// Transfers Adjsusters
		/// </summary>
		/// <param name="p_objXmlDocument">XmlDocument containing data</param>
		/// <returns>True/False</returns>
		public bool Save(XmlDocument p_objXmlDocument)
		{
			XmlNode objNode=null;
			string sCurrentAdjId="";
			string sFutureAdjId="";
			string[] arrSelectedClaims=null;
			ArrayList arrlstSql=null;
			bool bReturnVal=false;
			string sSQL="";
			string sUser = string.Empty;
			SysSettings objSettings = null;
			try
			{
				arrlstSql=new ArrayList();
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='FromAdjuster']"); 
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					sCurrentAdjId=objNode.InnerText;
				}
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='ToAdjuster']"); 
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					sFutureAdjId=objNode.InnerText;
				}
				objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SelectedClaims']");  
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					arrSelectedClaims=objNode.InnerText.Split(' ');
				}
				for(int i=0;i<arrSelectedClaims.Length;i++)
				{
					if (IsAdjusterExists(sFutureAdjId,arrSelectedClaims[i]))
					{
						
						sSQL = "UPDATE CLAIM_ADJUSTER SET CURRENT_ADJ_FLAG=-1 WHERE CLAIM_ID IN (" + arrSelectedClaims[i]
								+ ") AND ADJUSTER_EID=" + sFutureAdjId;
						arrlstSql.Add(sSQL);
					}
					else
					{
						arrlstSql.Add(InsertNewAdjuster(sFutureAdjId,arrSelectedClaims[i]));
					}
					
						sSQL = "UPDATE CLAIM_ADJUSTER SET CURRENT_ADJ_FLAG=0 WHERE CLAIM_ID IN (" + arrSelectedClaims[i]
                        
                           + ") AND CURRENT_ADJ_FLAG <> 0 AND ADJUSTER_EID <> " + sFutureAdjId;
                        arrlstSql.Add(sSQL);
                    objSettings = new SysSettings(m_sDSN, m_iClientId, localConfig, connectionStrings);
                    sUser = DbFactory.ExecuteScalar(m_sDSN, "SELECT RMX_LSS_USER FROM SYS_PARMS").ToString();
                    if(objSettings.RMXLSSEnable==true)
                    {
                        if (sUser != m_sLoginName)
                        {
                          string  sDTTM=System.DateTime.Now.ToString("yyyyMMddHHmmss");
                          string sTableName = "ADJUSTER";
                          sSQL = "INSERT INTO RM_LSS_ADMIN_EXP (ENTITY_ID, DTTM_CHANGED, TYPE_TEXT, SENT_FLAG) VALUES(" + sFutureAdjId + ",'" + sDTTM + "', '"+sTableName+"' , 0)";
                          arrlstSql.Add(sSQL);
                        }
                    }
                   
				}

                UTILITY.Save(arrlstSql, m_sDSN, m_iClientId);
				bReturnVal=true;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.Save.Error", m_iClientId), p_objEx);	
			}
			finally
			{
				objNode=null;
				arrSelectedClaims=null;
				arrlstSql=null;
                objSettings = null;
			}
			return bReturnVal;
		}
		#endregion

		#region Private Functions
		private string InsertNewAdjuster(string p_sFutureAdjId,string p_sClaimId)
		{
			//insert row with new adjuster for given claim ID
			int iNextId=0;
			string sInsertQuery="";
			try
			{
                iNextId = Claims.Common.Utilities.GetNextUID(m_sDSN, "CLAIM_ADJUSTER", m_iClientId);
				sInsertQuery="INSERT INTO CLAIM_ADJUSTER (ADJ_ROW_ID,ADJUSTER_EID,CLAIM_ID,CURRENT_ADJ_FLAG) VALUES ("+iNextId.ToString()
					+ ","+p_sFutureAdjId+","+p_sClaimId+",-1)";
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.InsertNewAdjuster.Error", m_iClientId), p_objEx);	
			}
			return sInsertQuery;
		}
		private bool IsAdjusterExists(string p_sFutureAdjusterId,string p_sClaimId)
		{
			StringBuilder sbSQL=null;
			string sAdjusterId="";
			bool bReturn=false;
			DbReader objReader=null;
			try
			{
				sbSQL=new StringBuilder();
				sbSQL.Append("SELECT ADJUSTER_EID");
				sbSQL.Append(" FROM CLAIM_ADJUSTER");
				sbSQL.Append(" WHERE CLAIM_ID="+p_sClaimId);
				objReader = DbFactory.GetDbReader(m_sDSN,sbSQL.ToString());
				while  (objReader.Read())
				{
					sAdjusterId= Conversion.ConvertObjToStr(objReader.GetValue("ADJUSTER_EID"));
					if (sAdjusterId.Equals(p_sFutureAdjusterId))
					{
						bReturn= true;
						break;
					}
				}
				if (!objReader.IsClosed)
				{
					objReader.Close();
				}
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("AdjusterTransfer.IsAdjusterExists.Error", m_iClientId), p_objEx);	
			}
			finally
			{
				sbSQL=null;
				if (!objReader.IsClosed)
				{
					objReader.Close();
				}
                if (objReader != null)
                    objReader.Dispose();
			}
			return bReturn;
		}
		#endregion

	}
}
