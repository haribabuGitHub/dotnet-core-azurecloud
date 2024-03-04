// <copyright file="HRInterface.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    public class HRInterface : ViewModel
    {
        public HRInterface()
        {
            this.TaskManager = new TaskManagers();
            
        }
        /// <summary>
        /// Gets or sets TaskManager
        /// </summary>
        [XmlIgnore]
        public TaskManagers TaskManager { get; set; }


        /// <summary>
        /// Gets or sets the OptionSetName.
        /// </summary>
        [ImportOptionsetPropertyAttribute]
        public string OptionSetName { get; set; }

        /// <summary>
        /// Gets or sets File Name.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets Import Task Type List.
        /// </summary>
        public List<SubTaskType> ImportTaskTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Mode Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ModeType")]
        public Codes ModeTypeA { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets Import Task Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public string ImportTaskType { get; set; }


        /// <summary>
        /// Gets or sets Import Type List.
        /// </summary>
        public List<SubTaskType> ImportTypeList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets Import Type.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("ImportType")]
        public string ImportTypeA { get; set; }

        /// <summary>
        /// Gets or sets File Format.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public Codes FileFormat { get; set; } = new Codes();

        /// <summary>
        /// Gets or sets File Format List.
        /// </summary>
        public List<SubTaskType> FileFormatList { get; set; } = new List<SubTaskType>();


        #region HRInterface Import Fields

        /// <summary>
        /// Gets or sets EmployeeMatchCriteria.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] 
        public string EmployeeMatchCriteria { get; set; }

        /// <summary>
        /// Gets or sets EmployeeMatchCriteriaList.
        /// </summary>
        public List<SubTaskType> EmployeeMatchCriteriaList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets SupervisorMatchCriteria.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute] 
        public string SupervisorMatchCriteria { get; set; }

        /// <summary>
        /// Gets or sets SupervisorMatchCriteriaList.
        /// </summary>
        public List<SubTaskType> SupervisorMatchCriteriaList { get; set; } = new List<SubTaskType>();

        /// <summary>
        /// Gets or sets DoNotUpdateEmailField.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("DoNotUpdateEmailField")]
        public bool DoNotUpdateEmailField { get; set; }


        /// <summary>
        /// Gets or sets DoNotUpdateHourlyRate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("DoNotUpdateHourlyRate")]
        public bool DoNotUpdateHourlyRate { get; set; }


        /// <summary>
        /// Gets or sets DoNotUpdateWeeklyRate.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("DoNotUpdateWeeklyRate")]
        public bool DoNotUpdateWeeklyRate { get; set; }

        /// <summary>
        /// Gets or sets DoNotImportIfDepartmentIsMissing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("DoNotImportIfDepartmentIsMissing")]
        public bool DoNotImportIfDepartmentIsMissing { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("WorkDaysPerWeek")]
        public string WorkDaysPerWeek { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute("IgnoreDupSSN")]
        public string IgnoreDupSSN { get; set; }
		
        public List<SubTaskType> WorkDaysPerWeekList { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("CostCenterCode")]
        public int CostCenterCode { get;  set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SSN")]
        public int SSN { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("FillerSize")]
        public int FillerSize { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("HireDate")]
        public int HireDate { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("BirthDate")]
        public int BirthDate { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Sex")]
        public int Sex { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("MaritalStatus")]
        public int MaritalStatus { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Phone")]
        public int Phone { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Addr1")]
        public int Addr1 { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Addr2")]
        public int Addr2 { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("City")]
        public int City { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("State")]
        public int State { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("ZipCode")]
        public int ZipCode { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("NcciClassCode")]
        public int NcciClassCode { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("DepartmentAbbrev")]
        public int DepartmentAbbrev { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("County")]
        public int County { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Country")]
        public int Country { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("WorkPhone")]
        public int WorkPhone { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("FaxNumber")]
        public int FaxNumber { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TerminationDate")]
        public int TerminationDate { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("PayTypeCode")]
        public int PayTypeCode { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("ActiveFlag")]
        public int ActiveFlag { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("FullTimeFlag")]
        public int FullTimeFlag { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("ExemptFlag")]
        public int ExemptFlag { get; set; }


        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("EmpNumber")]
        public int EmpNumber { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("PositionCode")]
        public int PositionCode { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("Email")]
        public int Email { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("FirstName")]
        public int FirstName { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("MiddleName")]
        public int MiddleName { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("LastName")]
        public int LastName { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("AKAs")]
        public int AKAs { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("HourlyRate")]
        public int HourlyRate { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("WeeklyRate")]
        public int WeeklyRate { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SupFirstName")]
        public int SupFirstName { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SupLastName")]
        public int SupLastName { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("JobClass")]
        public int JobClass { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("DriverLicNo")]
        public int DriverLicNo { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SupEmpNumber")]
        public int SupEmpNumber { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("SupTaxId")]
        public int SupTaxId { get; set; }



        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("FileLength")]
        public int FileLength { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppA")]
        public int TextSuppA { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppB")]
        public int TextSuppB { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppC")]
        public int TextSuppC { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppD")]
        public int TextSuppD { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppE")]
        public int TextSuppE { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppF")]
        public int TextSuppF { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppG")]
        public int TextSuppG { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppH")]
        public int TextSuppH { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppI")]
        public int TextSuppI { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppJ")]
        public int TextSuppJ { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("TextSuppK")]
        public int TextSuppK { get; set; }

        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("DateSuppL")]
        public int DateSuppL { get; set; }
		
		/// <summary>
        /// Employee Dynamic Supplementals.
        /// </summary>
        public DASupplementals EmployeeImportDynamicSupplementals { get; set; }

        /// <summary>
        /// Payment Dynamic Supplementals for Importfile.
        /// </summary>
        public DASupplementals PaymentImportDynamicSupplementals { get; set; }

        /// <summary>
        /// Gets or sets Import Type Id.
        /// </summary>
        public List<SubTaskType> ImportTypeModulesList { get; set; }

        /// <summary>
        /// Gets or Sets Update Closed Claims
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetProperty("UpdateClosedClaims")]
        public bool UpdateClosedClaims { get; set; }
        #endregion


        /// <summary>
        /// Gets or set AllowParallelProcessing.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public bool AllowParallelProcessing { get; set; }

        /// <summary>
        /// Gets or set ExcludedProcessorCount.
        /// </summary>
        [OptionsetPropertyAttribute]
        [ImportOptionsetPropertyAttribute]
        public int ExcludedProcessorCount { get; set; }

        #region HR Interface Extract Fields
        /// <summary>
        /// Gets or sets Export Type Id.
        /// </summary>
        [OptionsetPropertyAttribute]
        public int ExportType { get; set; }

        public List<SubTaskType> ExportTypeList { get; set; } = new List<SubTaskType>();
        #endregion

        
        /// <summary>
        /// Dynamic Supplementals for payment extract.
        /// </summary>
        public DASupplementals PaymentExtractDynamicSupplementals { get; set; }

        /// <summary>
        /// Dynamic Supplementals for vendor id validation.
        /// </summary>
        public DASupplementals VendorIdValidationDynamicSupplementals { get; set; }

        /// <summary>
        /// Gets or set IsEntityRole.
        /// </summary>
        public bool IsEntityRole { get; set; }
        /// <summary>
        /// Gets or Sets Test Export.
        /// </summary>
        [OptionsetPropertyAttribute]
        public bool TestExport { get; set; }
    }
}