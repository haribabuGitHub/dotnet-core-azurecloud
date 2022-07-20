using Claims.ExceptionTypes;
using Claims.Models;
using System;
using System.Collections.Generic;
using System.Xml;
using Utilities.Infrastructure.Application.Security;

namespace Utilities.Infrastructure.Security
{
	public class Security
    {      
        private readonly ConnectionStrings connectionStrings;
        private readonly int clientId = 0;		
		
		/// <summary>
		/// Contains UserId.
		/// </summary>
		private int m_iID;

		/// <summary>
		/// Contains DSN ID.
		/// </summary>
		private int m_iDSNID;

		/// <summary>
		/// This represents the UserId. 
		/// </summary>
		public int ID
		{
			get
			{
				return m_iID;
			}
			set
			{
				if (value != m_iID)
				{
					m_iID = value;
				}
			}
		}

		/// <summary>
		/// DSNID, Key in database
		/// </summary>
		public int DSNID
		{
			get
			{
				return m_iDSNID;
			}
			set
			{
				if (value != m_iDSNID)
				{
					m_iDSNID = value;
				}
			}
		}

		/// <summary>
		/// Checks to see if Domain Authentication is Enabled
		/// </summary>
		/// <returns>false indicating that "RMWorld-style" domain authentication settings
		/// are not used in RMX R5 and above</returns>
		public bool IsDomainAuthenticationEnabled => false;

		public Security(int p_iClientId, ConnectionStrings ConnectionStringKeys)
        {
            clientId = p_iClientId;           
            connectionStrings = ConnectionStringKeys;           

		}

		public bool GetXmlData(string p_sFormName, ref XmlDocument p_objXMLForm)
		{
			bool bRetVal = false;			
			p_sFormName = p_sFormName.ToLower().Trim();

			switch (p_sFormName)
			{
				case "odbcdrivers":
					{
						if (GetODBCDrivers(ref p_objXMLForm))
						{
							bRetVal = true;
						}
						break;
					}		
				default:
					{
						break;
					}

			}
			//rsolanki2:Domain authentication updates
			XmlNode objTempXml;
			objTempXml = p_objXMLForm.SelectSingleNode("//control[@name='hdIsDomainAuthenticationEnabled']");
			if (objTempXml != null)
			{
				p_objXMLForm.SelectSingleNode("//control[@name='hdIsDomainAuthenticationEnabled']").InnerText = Convert.ToString(IsDomainAuthenticationEnabled);
			}
			return bRetVal;
		}

		public bool GetODBCDrivers(ref XmlDocument p_objXMLForm)
		{
			bool bRetVal;
			RMWinSecurity objRmWin;
			_ = new List<string>();
			XmlElement objTemp;
			XmlElement objDriver;
			_ = new string[4];
			int iCount = 1;
			List<string> arrlstODBCDrivers;			
			try
			{

				objRmWin = new RMWinSecurity(this.clientId, this.connectionStrings);
				objTemp = (XmlElement)p_objXMLForm.SelectSingleNode("//control[@name='optservers']");
				if (objTemp.Attributes["page"] != null && objTemp.Attributes["page"].Value == "PolicySystemAddDSN")
				{
					RMWinSecurity.IsPolicyDrivers = true;
				}
				else
				{
					RMWinSecurity.IsPolicyDrivers = false;
				}

				arrlstODBCDrivers = objRmWin.LoadODBCDrivers();
				foreach (string sDriver in arrlstODBCDrivers)
				{				
					if (sDriver != null)
					{
						objDriver = p_objXMLForm.CreateElement("optionDB");
						objDriver.SetAttribute("name", sDriver);
						objDriver.InnerText = sDriver;
						objDriver.SetAttribute("value", sDriver);						
						objTemp.AppendChild(objDriver);
					}
					iCount++;
				}
				if (p_objXMLForm.SelectSingleNode("//control[@name='hdEditDsnId']").InnerText.Trim() != "")
				{
					PublicFunctions publicFunctions = new PublicFunctions(this.clientId, this.connectionStrings);
					publicFunctions.ConstructAllParametersXmlForExistingDsn(ref p_objXMLForm, this.clientId);   
				}
				bRetVal = true;
			}
			catch (Exception p_objExp)
			{
				throw new RMAppException("Security.GetODBCDrivers.Error", p_objExp);
			}			
			return bRetVal;
		}

	}
}
