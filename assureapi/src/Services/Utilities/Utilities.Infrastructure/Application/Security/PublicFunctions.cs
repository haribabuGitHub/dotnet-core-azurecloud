using Claims.Common;
using Claims.Models;
using System.Xml;
using Utilities.Infrastructure.Security;

namespace Utilities.Infrastructure.Application.Security
{
	public class PublicFunctions
    {
		
		private readonly ConnectionStrings connectionStrings;
		private readonly int clientId = 0;
		public PublicFunctions(int p_iClientId, ConnectionStrings connectionStringKeys)
		{
			clientId = p_iClientId;			
			connectionStrings = connectionStringKeys;	

		}		

		public  void ConstructAllParametersXmlForExistingDsn(ref XmlDocument p_objDoc, int p_iClientId)
		{
			int iDsnId;
			string sServer = "";
			string sDB = "";
			string sDriver = "";
			XmlElement objTemp1;
			XmlElement objTemp2;
			string sAddParams = "";

			RMWinSecurity m_Security = new RMWinSecurity(this.clientId,connectionStrings);
			iDsnId = Conversion.ConvertObjToInt(p_objDoc.SelectSingleNode("//control[@name='hdEditDsnId']").InnerText.Trim(), p_iClientId);
			m_Security.SetupData(iDsnId, ref sServer, ref sDB, ref sDriver, ref sAddParams, out DataSources objDs);
			objTemp1 = (XmlElement)p_objDoc.SelectSingleNode("//control[@name='optservers']");
			objTemp2 = (XmlElement)p_objDoc.SelectSingleNode("//optionDB[@name='" + sDriver + "']");
			if (objTemp2 != null && objTemp1 != null) // MITS 10603: Adding this if statement to take care of RM world DSN-based data sources (in case of DSN-based records, objTemp is null); so we prevent exceptions to be thrown.
			{
				objTemp1.Attributes["value"].Value = objTemp2.Attributes["value"].Value;
			}
			p_objDoc.SelectSingleNode("//control[@name='inputServerName']").InnerText = sServer;
			p_objDoc.SelectSingleNode("//control[@name='inputDatabaseName']").InnerText = sDB;
			if (sAddParams.Trim() != "")
			{
				p_objDoc.SelectSingleNode("//control[@name='chkAddParams']").InnerText = "True";
				p_objDoc.SelectSingleNode("//control[@name='txtAreaAddParams']").Attributes["value"].Value = sAddParams;
			}
			p_objDoc.SelectSingleNode("//control[@name='inputLogin']").InnerText = objDs.RMUserId;
			p_objDoc.SelectSingleNode("//control[@name='inputPassword']").InnerText = objDs.RMPassword;
			p_objDoc.SelectSingleNode("//control[@name='inputPassword']").InnerText = objDs.RMPassword;
			XmlElement objoptionDb = p_objDoc.CreateElement("optionDB");
			objoptionDb.InnerText = objDs.DataSourceName;
			p_objDoc.SelectSingleNode("//control[@name='inputDatasourcename']").AppendChild(objoptionDb);

		}

	}
}
