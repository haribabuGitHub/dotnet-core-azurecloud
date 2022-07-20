using System.Xml.Serialization;

namespace Utilities.Application.Models
{
	[XmlRoot(ElementName = "PolicySys")]
	public class AddDsnDetailModel
	{
		[XmlElement(ElementName = "PolicySysName")]
		public string PolicySysName { get; set; }

		[XmlElement(ElementName = "MappingTablePrefix")]
		public string MappingTablePrefix { get; set; }

		[XmlElement(ElementName = "Domain")]
		public int Domain { get; set; }

		[XmlElement(ElementName = "License")]
		public string License { get; set; }

		[XmlElement(ElementName = "Proxy")]
		public string Proxy { get; set; }

		[XmlElement(ElementName = "UserName")]
		public string UserName { get; set; }

		[XmlElement(ElementName = "Password")]
		public string Password { get; set; }

		[XmlElement(ElementName = "URLParam")]
		public string URLParam { get; set; }

		[XmlElement(ElementName = "FinancialUpdate")]
		public string FinancialUpdate { get; set; }

		[XmlElement(ElementName = "RealTimeUpload")]
		public string RealTimeUpload { get; set; }

		[XmlElement(ElementName = "DefaultPolicy")]
		public string DefaultPolicy { get; set; }

		[XmlElement(ElementName = "SetResBalToZero")]
		public string SetResBalToZero { get; set; }

		[XmlElement(ElementName = "DefaultUploadFlag")]
		public string DefaultUploadFlag { get; set; }

		[XmlElement(ElementName = "DefaultAdd")]
		public string DefaultAdd { get; set; }

		[XmlElement(ElementName = "DefaultState")]
		public string DefaultState { get; set; }

		[XmlElement(ElementName = "DownloadCovgDefault")]
		public string DownloadCovgDefault { get; set; }

		[XmlElement(ElementName = "policysystemid")]
		public string Policysystemid { get; set; }

		[XmlElement(ElementName = "PolicySystemType")]
		public PolicySystemType PolicySystemType { get; set; }

		[XmlElement(ElementName = "TargetDatabase")]
		public string TargetDatabase { get; set; }

		[XmlElement(ElementName = "ClientFileFlag")]
		public string ClientFileFlag { get; set; }

		[XmlElement(ElementName = "Version")]
		public string Version { get; set; }

		[XmlElement(ElementName = "Versions")]
		public Versions Versions { get; set; }

		[XmlElement(ElementName = "UseRMAUserForCFW")]
		public string UseRMAUserForCFW { get; set; }

		[XmlElement(ElementName = "CFWUserName")]
		public string CFWUserName { get; set; }

		[XmlElement(ElementName = "CFWUserPassword")]
		public string CFWUserPassword { get; set; }

		[XmlElement(ElementName = "PointURL")]
		public string PointURL { get; set; }

		[XmlElement(ElementName = "UsePointAPI")]
		public string UsePointAPI { get; set; }

		[XmlElement(ElementName = "UsePointAPIURL")]
		public string UsePointAPIURL { get; set; }

		[XmlElement(ElementName = "LocCompny")]
		public string LocCompny { get; set; }

		[XmlElement(ElementName = "MasterCompany")]
		public string MasterCompany { get; set; }

		[XmlElement(ElementName = "BusinessEntities")]
		public string BusinessEntities { get; set; }

		[XmlElement(ElementName = "MajorPerils")]
		public string MajorPerils { get; set; }

		[XmlElement(ElementName = "IntertestList")]
		public string IntertestList { get; set; }

		[XmlElement(ElementName = "DataDSNConnStr")]
		public string DataDSNConnStr { get; set; }

		[XmlElement(ElementName = "ClientDSNConnStr")]
		public string ClientDSNConnStr { get; set; }

		[XmlElement(ElementName = "StagingConn")]
		public string StagingConn { get; set; }

		[XmlElement(ElementName = "DSNType")]
		public string DSNType { get; set; }

		[XmlElement(ElementName = "DataDriverNm")]
		public string DataDriverNm { get; set; }

		[XmlElement(ElementName = "DataServerNm")]
		public string DataServerNm { get; set; }

		[XmlElement(ElementName = "DataLibraryList")]
		public string DataLibraryList { get; set; }

		[XmlElement(ElementName = "DataDSN")]
		public string DataDSN { get; set; }

		[XmlElement(ElementName = "DataDSNUser")]
		public string DataDSNUser { get; set; }

		[XmlElement(ElementName = "DataDSNPwd")]
		public string DataDSNPwd { get; set; }
	}


}
