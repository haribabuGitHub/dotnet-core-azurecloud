using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using System;
using System.Collections;
using System.Text;
using System.Xml;
namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Users Report Access Permissions information.
    /// </summary>
    public class GrantReportAccess
	{
		#region Input/Output Xml
		/*
			<ReportsAccess>
				<Reports>
					<option value="315">07072004 - </option>
				</Reports>
				<Users>
					<option value="2">p (parag sarin)</option>
					<option value="3">t (test test)</option>
					<option value="4">m (manager manager)</option>
				</Users>
			</ReportsAccess>
		*/
		#endregion

		#region Private variables
		/// <summary>
		/// Connection string
		/// </summary>
		private string m_sDSN="";

        /// <summary>
        /// The m s TMDSN
        /// </summary>
        private readonly string m_sTMDSN = "";

		/// <summary>
		/// Secure DB connection string
		/// </summary>
		private string m_sSecDSN="";

        private readonly int m_iClientId = 0;

		#endregion

		#region Properties
		/// <summary>
		/// Connection string
		/// </summary>
		public void SetDSN(string value)
		{
			m_sDSN = value;
		}
		/// <summary>
		/// Secure DB connection string
		/// </summary>
		public void SetSecDSN(string value)
		{
			m_sSecDSN = value;
		}
		#endregion

		#region Constructor
		public GrantReportAccess()
		{
		}
        public GrantReportAccess(string p_sDSN, string p_sSecureDSN, string p_sTMDSN, int p_iClientId)
		{
			m_sDSN=p_sDSN;
			m_sSecDSN=p_sSecureDSN;
            m_sTMDSN = p_sTMDSN;
            m_iClientId = p_iClientId;
		}
		#endregion

		#region Public Functions
		/// <summary>
		/// Function Saves Users Report Access Permissions information
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public bool Save(XmlDocument p_objXmlDocument)
		{
			ArrayList objQuery = null;
			bool bReturnValue = false;
			XmlNode objTempNode = null;
			string[] arrUsers = null;
			string[] arrReports = null;
			string sUseDSN = string.Empty;
			string stblReports_perm = string.Empty;
			try
			{
				objQuery=new ArrayList();

                //For OSHA reports
                objTempNode = p_objXmlDocument.SelectSingleNode("/ReportsAccess/ReportChoosen");
                if (objTempNode != null)
                {
                    if (objTempNode.InnerText != null && objTempNode.InnerText.ToLower().Equals("osha"))
                    {
                        sUseDSN = m_sTMDSN;
                        stblReports_perm = "TM_REPORTS_PERM";
                    }
                    else
                    {
                        sUseDSN = m_sDSN;
                        stblReports_perm = "SM_REPORTS_PERM";
                    }
                }

				objTempNode=p_objXmlDocument.SelectSingleNode("/ReportsAccess/Reports");
				if (objTempNode != null && objTempNode.InnerText != null)
				{
					arrReports = objTempNode.InnerText.Split(" ".ToCharArray());
				}                

				objTempNode=p_objXmlDocument.SelectSingleNode("/ReportsAccess/Users");
				if (objTempNode != null && objTempNode.InnerText != null)
				{
					arrUsers = objTempNode.InnerText.Split(" ".ToCharArray());
				}
				SaveGrantReports(objQuery, arrUsers, arrReports, sUseDSN, stblReports_perm);

				UTILITY.Save(objQuery, sUseDSN, m_iClientId);
				bReturnValue=true;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("GrantReportAccess.Save.Error", m_iClientId), p_objEx);
			}
			finally
			{
				objQuery = null;
				objTempNode = null;
				arrUsers = null;
				arrReports = null;
			}
			return bReturnValue;
		}

		private void SaveGrantReports(ArrayList objQuery, string[] arrUsers, string[] arrReports, string sUseDSN, string stblReports_perm)
		{
			DbReader objReader = null;
			string sSql = "";
			string sQuery = "";
			try
			{
				if (arrReports != null && arrUsers != null)
				{
					for (int i = 0; i < arrUsers.Length; i++)
					{
						for (int j = 0; j < arrReports.Length; j++)
						{
							sSql = string.Format("SELECT USER_ID FROM {0} WHERE USER_ID={1} AND REPORT_ID={2}", stblReports_perm, arrUsers[i], arrReports[j]);
							objReader = DbFactory.GetDbReader(sUseDSN, sSql);
							sQuery = (!(objReader.Read())) ? string.Format("INSERT INTO {0} (USER_ID, REPORT_ID) VALUES( {1},{2})", stblReports_perm, arrUsers[i], arrReports[j]) : string.Format("UPDATE {0} SET USER_ID={1},REPORT_ID={2} WHERE USER_ID={1} AND REPORT_ID={2}", stblReports_perm, arrUsers[i], arrReports[j]);
							objQuery.Add(sQuery);
						}
					}
				}
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("GrantReportAccess.Save.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader != null)
					objReader.Dispose();
			}
		}

		/// <summary>
		/// Retrieves data to load on to the screen
		/// </summary>
		/// <returns>XmlDocument containing data to be shown on screen</returns>
		public XmlDocument Get()
		{
			DbReader objReader=null;
			string sReportName="";
			string sReportDesc="";
			XmlDocument objDOM=null;
			StringBuilder sbSql=null;
			XmlElement objElemParent=null;
			XmlElement objElemChild=null;
			XmlElement objElemTemp=null;
			string sLName="";
			string sName="";
			string sFName="";
			try
			{
				sbSql=new StringBuilder();
				sbSql.Append("SELECT SM_REPORTS.REPORT_ID, REPORT_NAME, REPORT_DESC FROM SM_REPORTS ORDER BY REPORT_NAME");
				objDOM=new XmlDocument();
				
				objElemParent = objDOM.CreateElement("ReportsAccess");
				objDOM.AppendChild(objElemParent);
				objElemChild=objDOM.CreateElement("Reports");
                if (m_sDSN != "")
                {
                    objDOM.FirstChild.AppendChild(objElemChild);
                    objReader = DbFactory.GetDbReader(m_sDSN, sbSql.ToString());
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("REPORT_ID")));
                        sReportName = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_NAME"));
                        sReportDesc = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_DESC"));
                        objElemTemp.InnerText = sReportName + " - " + sReportDesc;
                        objElemChild.AppendChild(objElemTemp);
                    }
                    if (!objReader.IsClosed)
                    {
                        objReader.Close();
                    }

                }

                sbSql = new StringBuilder();
                sbSql.Append("SELECT TM_REPORTS.REPORT_ID, REPORT_NAME, REPORT_DESC FROM TM_REPORTS ORDER BY REPORT_NAME");
                objElemChild = objDOM.CreateElement("ReportsTM");
                objDOM.FirstChild.AppendChild(objElemChild);
                objReader = DbFactory.GetDbReader(m_sTMDSN, sbSql.ToString());
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("option");
                    objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("REPORT_ID")));
                    sReportName = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_NAME"));
                    sReportDesc = Conversion.ConvertObjToStr(objReader.GetValue("REPORT_DESC"));
                    objElemTemp.InnerText = sReportName + " - " + sReportDesc;
                    objElemChild.AppendChild(objElemTemp);
                }
                if (!objReader.IsClosed)
                {
                    objReader.Close();
                }
                
                objElemChild = objDOM.CreateElement("Users");
                objDOM.FirstChild.AppendChild(objElemChild);
				sbSql=new StringBuilder();

				sbSql.Append("SELECT DISTINCT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME");
				sbSql.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID");
				sbSql.Append(" ORDER BY USER_DETAILS_TABLE.LOGIN_NAME");
				objReader = DbFactory.GetDbReader(m_sSecDSN,sbSql.ToString());
				while (objReader.Read())
				{	
					try
					{
						sLName=Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME"));
						sFName=Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME"));
						sLName=sFName+" "+sLName;
						sName=Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME"));
						sName=sName+" ("+sLName+")";
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("USER_ID")));
                        objElemTemp.InnerText = sName;
                        objElemChild.AppendChild(objElemTemp);
					}
					catch (Exception p_objEx)
					{
						throw new RMAppException(Globalization.GetString("GrantReportAccess.Get.Error", m_iClientId), p_objEx);
					}
				}
				if (!objReader.IsClosed)
				{
					objReader.Close();
				}
                
				return objDOM;
			}
			catch (Exception p_objEx)
			{
                throw new RMAppException(Globalization.GetString("GrantReportAccess.Get.Error", m_iClientId), p_objEx);
			}
			finally
			{
				if (objReader!=null)
				{
					objReader.Dispose();
				}
				objDOM=null;
				sbSql=null;
				objElemParent=null;
				objElemChild=null;
				objElemTemp=null;
			}
		}
		#endregion
	}
}
