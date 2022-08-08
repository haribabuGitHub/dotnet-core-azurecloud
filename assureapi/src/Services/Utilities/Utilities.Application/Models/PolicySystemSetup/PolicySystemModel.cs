// <copyright file="PolicySystemModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
	using System.Xml.Serialization;
	using Claims.Models;
	/// <summary>
	/// PolicySystemSetup
	/// </summary>
	public class PolicySystemModel
	{
		[XmlElement(ElementName = "PolicySysName")]
		public string PolicySysName { get; set; }

		[XmlElement(ElementName = "MappingTablePrefix")]
		public string MappingTablePrefix { get; set; }

		[XmlElement(ElementName = "Domain")]
		public string Domain { get; set; }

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
		public bool FinancialUpdate { get; set; }

		[XmlElement(ElementName = "UsePointAPI")]
		public bool UsePointAPI { get; set; }

		[XmlElement(ElementName = "DefaultPolicy")]
		public bool DefaultPolicy { get; set; }

		[XmlElement(ElementName = "SetResBalToZero")]
		public bool SetResBalToZero { get; set; }

		[XmlElement(ElementName = "DefaultUploadFlag")]
		public bool DefaultUploadFlag { get; set; }

		[XmlElement(ElementName = "DefaultAdd")]
		public string DefaultAdd { get; set; }

		[XmlElement(ElementName = "DefaultState")]
		public string DefaultState { get; set; }

		[XmlElement(ElementName = "DownloadCovgDefault")]
		public bool DownloadCovgDefault { get; set; }

		[XmlElement(ElementName = "policysystemid")]
		public string PolicySystemId { get; set; }

		[XmlElement(ElementName = "PolicySystemType")]
		public string PolicySystemType { get; set; }

		[XmlElement(ElementName = "TargetDatabase")]
		public string TargetDatabase { get; set; }

		[XmlElement(ElementName = "ClientFileFlag")]
		public string ClientFileFlag { get; set; }

		[XmlElement(ElementName = "Version")]
		public string Version { get; set; }

		[XmlElement(ElementName = "Versions")]
		public VersionMappingModel Versions { get; set; }		

		[XmlElement(ElementName = "UseRMAUserForCFW")]
		public bool UseRMAUserForCFW { get; set; }

		[XmlElement(ElementName = "CFWUserName")]
		public string CFWUserName { get; set; }

		[XmlElement(ElementName = "CFWUserPassword")]
		public string CFWUserPassword { get; set; }

		[XmlElement(ElementName = "UsePointAPIURL")]
		public string PointURL { get; set; }

		[XmlElement(ElementName = "LocCompny")]
		public string LocCompny { get; set; }

		[XmlElement(ElementName = "MasterCompany")]
		public string MasterCompany { get; set; }

		[XmlElement(ElementName = "DataDSNConnStr")]
		public string DataDSNConnStr { get; set; }

		[XmlElement(ElementName = "ClientDSNConnStr")]
		public string ClientDSNConnStr { get; set; }

		[XmlElement(ElementName = "StagingConn")]
		public string StagingConn { get; set; }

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

		[XmlElement(ElementName = "WSSearchURL")]
		public string WSSearchURL { get; set; }

		[XmlElement(ElementName = "WSInquiryURL")]
		public string WSInquiryURL { get; set; }

		[XmlElement(ElementName = "CASServerURL")]
		public string CASServerURL { get; set; }

		[XmlElement(ElementName = "CASServiceURL")]
		public string CASServiceURL { get; set; }

		[XmlElement(ElementName = "CyberRegion")]
		public string CyberRegion { get; set; }

		[XmlElement(ElementName = "CyberMasterCompany")]
		public string CyberMasterCompany { get; set; }

		[XmlElement(ElementName = "SearchUserName")]
		public string SearchUserName { get; set; }

		[XmlElement(ElementName = "SearchPassword")]
		public string SearchPassword { get; set; }

		[XmlElement(ElementName = "SearchUserDomain")]
		public string SearchUserDomain { get; set; }

		[XmlElement(ElementName = "SearchInstance")]
		public string SearchInstance { get; set; }

		[XmlElement(ElementName = "InquiryUserName")]
		public string InquiryUserName { get; set; }

		[XmlElement(ElementName = "InquiryPassword")]
		public string InquiryPassword { get; set; }

		[XmlElement(ElementName = "CSAValueType")]
		public Codes CSAValueType { get; set; }

		[XmlElement(ElementName = "UpdatePolicyEntities")]
		public string UpdatePolicyEntities { get; set; }

		[XmlElement(ElementName = "DefaultClmOffice")]
		public string DefaultClmOffice { get; set; }

		[XmlElement(ElementName = "DefaultExaminer")]
		public string DefaultExaminer { get; set; }

		[XmlElement(ElementName = "DefaultExaminerCD")]
		public string DefaultExaminerCD { get; set; }

		[XmlElement(ElementName = "DefaultAdjustor")]
		public string DefaultAdjustor { get; set; }

		[XmlElement(ElementName = "EntryInPMSP0000For")]
		public string EntryInPMSP0000For { get; set; }

		[XmlElement(ElementName = "Adjustor")]
		public string Adjustor { get; set; }

		[XmlElement(ElementName = "ClmOffice")]
		public string ClmOffice { get; set; }

		[XmlElement(ElementName = "Examiner")]
		public string Examiner { get; set; }

		[XmlElement(ElementName = "ExaminerCD")]
		public string ExaminerCD { get; set; }

		[XmlElement(ElementName = "ExemptClaimId")]
		public string ExemptClaimId { get; set; }

		[XmlElement(ElementName = "UploadVoucher")]
		public string UploadVoucher { get; set; }

		[XmlElement(ElementName = "Payee2inPMSPAP00")]
		public string Payee2inPMSPAP00 { get; set; }

		[XmlElement(ElementName = "RealTimeUpload")]
		public string RealTimeUpload { get; set; }

		[XmlElement(ElementName = "UploadServiceUrl")]
		public string UploadServiceUrl { get; set; }

		[XmlElement(ElementName = "AddConfig")]
		public string AddConfig { get; set; }

		[XmlElement(ElementName = "SelectedRowID")]
		public string SelectedRowID { get; set; }

		[XmlElement(ElementName = "BatchFinancial")]
		public string BatchFinancial { get; set; }

		[XmlElement(ElementName = "PolicySysId")]
		public string PolicySysId { get; set; }

		[XmlElement(ElementName = "PolicyName")]
		public string PolicyName { get; set; }

		[XmlElement(ElementName = "DownloadAllCoveragesByDefault")]
		public string DownloadAllCoveragesByDefault { get; set; }

		[XmlElement(ElementName = "PolicySystemTypeCode")]
		public Codes PolicySystemTypeCode { get; set; }

		[XmlElement(ElementName = "BusinessEntities")]
		public string BusinessEntity { get; set; }

		[XmlElement(ElementName = "MajorPerils")]
		public string MajorPeril { get; set; }

		[XmlElement(ElementName = "IntertestList")]
		public string InterestList { get; set; }

		[XmlElement(ElementName = "DatatDSNConnStr")]
		public string DatatDSNConnStr { get; set; }

		[XmlElement(ElementName = "CFWPassword")]
		public string CFWPassword { get; set; }

		[XmlElement(ElementName = "PointAPIURL")]
		public string PointAPIURL { get; set; }

		[XmlElement(ElementName = "ReleaseVersion")]
		public string ReleaseVersion { get; set; }

		[XmlElement(ElementName = "UploadPayee2PMSPAP00")]
		public string UploadPayee2PMSPAP00 { get; set; }

		[XmlElement(ElementName = "Region")]
		public string Region { get; set; }

		[XmlElement(ElementName = "ConfirmPassword")]
		public string ConfirmPassword { get; set; }

		[XmlElement(ElementName = "CopyDataDSNToClientDSN")]
		public string CopyDataDSNToClientDSN { get; set; }
		public string NewPassword { get; set; }

		public bool CentAuthService { get; set; }

		public string DriverName { get; set; }

		public string DsnType { get; set; }

		public string UseSearchUserForInquiry { get; set; }

	}
}
