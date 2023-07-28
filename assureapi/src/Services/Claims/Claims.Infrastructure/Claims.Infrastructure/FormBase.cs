using Claims.Application;
using Claims.Cache;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Tls.Crypto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;

namespace Claims.Infrastructure
{
    public class FormBase
    {
        protected EnumFormActionType m_CurrentAction;
        protected bool m_DataChanged;
        public const int RMO_GC_CLAIMANT_MMSEA = 1900000;
        public const int RMO_HC_CLAIMANT_MMSEA = 4701820;
        public const int RMO_LC_CLAIMANT_MMSEA = 4801820;
        public const int RMO_VA_CLAIMANT_MMSEA = 1900008;
        public const int RMO_WC_EMP_MMSEA = 1900004;
        public const int RMO_GC = 150;
        public const int RMO_ENTITY_SUPER_FUNDS = 15580;
        public const int RMO_UPDATEGSTRATE = 9501;
        public const int RMO_UPDATEITCRATE = 9502;
        public const int RMO_HC = 4700000;
        public const int RMO_LC = 4800000;
        public const int RMO_HC_INSUREDUNIT = 4702700;
        public const int RMO_LC_INSUREDUNIT = 4802700;
        public const int RMO_HC_BKDATE_CLAIM_STATUS_HISTORY = 4702270;
        public const int RMO_LC_BKDATE_CLAIM_STATUS_HISTORY = 46702270;
        public const int RMO_DRIVER = 25200;
        public const int RMO_FUNDS = 9650;
        public const int RM0_FUNDS_AUTOCHK = 10400;
        public const int RMO_POLICY = 9000;
        public const int RMO_POLICYCOVERAGE = 9150;
        public const int RMO_WC = 3000;
        public const int RMO_DI = 60000;
        public const int RMO_VA = 6000;
        public const int RMO_EV = 11000;
        public const int RMO_PC = 40000;
        public const int DED_PROC_SHOW = 9698;
        public const int RMO_GC_CLAIMANT_RESERVE = 1950;
        public const int RMO_GC_RESERVE = 2250;
        public const int RMO_HC_CLAIMANT_RESERVE = 4701800; //RMA-26643
        public const int RMB_FUNDS_COMBINEDPAYMENT = 10350;
        public const int RMO_WC_RESERVE = 5400;
        public const int RMO_DI_RESERVE = 62400;
        public const int RMO_HC_RESERVE = 4706000;
        public const int RMO_PROPERTY_LOOKUP = 7000012;
        public const int RMO_GC_CLAIMANT = 1800;
        public const int RMO_VA_CLAIMANT = 7650;
        public const int RMO_GC_DEFENDANT = 1650;
        public const int RMO_VA_DEFENDANT = 7500;
        public const int RMO_WC_DEFENDANT = 4500;
        public const int RMO_DI_DEFENDANT = 61500;
        public const int RMO_GC_LITIGATION = 1350;
        public const int RMO_VA_LITIGATION = 7200;
        public const int RMO_WC_LITIGATION = 4200;
        public const int RMO_DI_LITIGATION = 61200;
        public const int RMO_GC_SUBROGATION = 44000;
        public const int RMA_PROPERTY_UNIT = 24500;
        public const int RMO_VA_SUBROGATION = 44100;
        public const int RMO_WC_SUBROGATION = 44200;
        public const int RMO_DI_SUBROGATION = 44300;
        public const int RMO_PC_SUBROGATION = 44400;
        public const int RMO_HC_SUBROGATION = 4702400;
        public const int RMO_GC_ARBITRATION = 47000;
        public const int RMO_VA_ARBITRATION = 47100;
        public const int RMO_WC_ARBITRATION = 47200;
        public const int RMO_DI_ARBITRATION = 47300;
        public const int RMO_PC_ARBITRATION = 47400;
        public const int RMO_GC_MEDIATION = 77000;
        public const int RMO_VA_MEDIATION = 77100;
        public const int RMO_WC_MEDIATION = 77200;
        public const int RMO_DI_MEDIATION = 77300;
        public const int RMO_PC_MEDIATION = 77400;
        public const int RMO_HC_MEDIATION = 77500;
        public const int GC_RESERVE = 2250;
        public const int WC_RESERVE = 5400;
        public const int HC_RESERVE = 4706000;
        public const int DI_RESERVE = 62400;
        public const int PC_RESERVE = 43000;
        public const int VA_RESERVE = 8550;
        public const int LC_RESERVE = 4806000;
        public const int GC_CLMNTS_RESERVE = 1950;
        public const int PC_CLMNTS_RESERVE = 41950;
        public const int VA_CLMNTS_RESERVE = 7800;
        public const int HC_CLMNTS_RESERVE = 4701800;
        public const int RMO_GC_PROPERTYLOSS = 46000;
        public const int RMO_GC_PROPERTYLOSS_SALVAGE = 49000;
        public const int RMO_GC_VEHICLELOSS_SALVAGE = 57000;
        public const int RMO_GC_VEHICLELOSS_DEMANDOFFER = 58000;
        public const int RMO_GC_PROPERTYLOSS_DEMANDOFFER = 50600;
        public const int RMO_GC_VEHILCELOSS = 56000;
        public const int RMO_GC_LIABILITYLOSS = 54000;
        public const int RMO_WC_LIABILITYLOSS = 55000;
        public const int RMO_GC_SUBROGATION_DEMAND_OFFER = 44500;
        public const int RMO_VA_SUBROGATION_DEMAND_OFFER = 44600;
        public const int RMO_WC_SUBROGATION_DEMAND_OFFER = 44700;
        public const int RMO_DI_SUBROGATION_DEMAND_OFFER = 44800;
        public const int RMO_PC_SUBROGATION_DEMAND_OFFER = 44900;
        public const int RMO_GC_LITIGATION_DEMAND_OFFER = 45000;
        public const int RMO_VA_LITIGATION_DEMAND_OFFER = 45100;
        public const int RMO_WC_LITIGATION_DEMAND_OFFER = 45200;
        public const int RMO_DI_LITIGATION_DEMAND_OFFER = 45300;
        public const int RMO_PC_LITIGATION_DEMAND_OFFER = 45400;
        public const int RMO_GC_CLAIMANT_DEMAND_OFFER = 1860;
        public const int RMO_VA_CLAIMANT_DEMAND_OFFER = 7680;
        public const int RMO_PC_CLAIMANT_DEMAND_OFFER = 41860;
        public const int RMO_PERSONS_INVOLVED = 11150;
        public const int RMO_EVENT_DATED_TEXT = 12650;
        public const int RMO_EVENT_FallInfo = 11900;
        public const int RMO_EVENT_MEDWATCH = 12050;
        public const int RMO_EVENT_MEDWATCH_TEST = 12200;
        public const int RMO_EVENT_MEDWATCH_CONCOMITANT = 12350;
        public const int RMO_EVENT_PERSONINVOLVED_Procedure = 11750;
        public const int RMB_FUNDS_DEPOSIT = 10650;
        public const int RMB_FUNDS_BNKACCT = 9800;
        public const int RMO_GC_POLICYCOVERAGE = 23150;
        public const int RMO_WC_POLICYCOVERAGE = 25150;
        public const int RMO_VA_POLICYCOVERAGE = 26150;
        public const int RMO_PC_POLICYCOVERAGE = 42150;
        public const int RMO_CONFIGURATION_POLICYCOVERAGE = 358530;
        public const int RMO_UPDATE_SSN = 454;
        public const int RMO_MAINT_UPDATE_SSN = 15;
        public const int RMO_CLMNT_UPDATE_SSN = 20;
        public const int RMO_PI_DRIVER_UPDATE_SSN = 75;
        public const int RMO_PI_EMP_UPDATE_SSN = 76;
        public const int RMO_PI_MEDSTF_UPDATE_SSN = 77;
        public const int RMO_PI_OTHERS_UPDATE_SSN = 78;
        public const int RMO_PI_PATIENT_UPDATE_SSN = 79;
        public const int RMO_PI_PHYSICIAN_UPDATE_SSN = 80;
        public const int RMO_PI_WITNESS_UPDATE_SSN = 81;
        public const int ENT_MNT_BANKINGINFO_MASK = 1500000208;
        public const int ENT_MNT_BANKINGINFO_UPDATE = 1500000205;
        public const int ORG_BANKINGINFO_MASK = 17016;
        public const int ORG_BANKINGINFO_UPDATE = 17013;
        public const int PEPL_MNT_BANKINGINFO_MASK = 18518;
        public const int PEPL_MNT_BANKINGINFO_UPDATE = 18515;
        public const int EMP_MNT_BANKINGINFO_MASK = 17518;
        public const int EMP_MNT_BANKINGINFO_UPDATE = 17515;
        public const int PATNT_TRACK_BANKINGINFO_MASK = 21518;
        public const int PATNT_TRACK_BANKINGINFO_UPDATE = 21518;
        public const int PHYSN_MNT_BANKINGINFO_MASK = 21585;
        public const int PHYSN_MNT_BANKINGINFO_UPDATE = 21582;
        public const int MED_STF_MNT_BANKINGINFO_MASK = 22365;
        public const int MED_STF_MNT_BANKINGINFO_UPDATE = 22362;
        public const int DRVR_MNT_BANKINGINFO_MASK = 25585;
        public const int DRVR_MNT_BANKINGINFO_UPDATE = 25582;
        public const int RMO_ATTACHMENT = 6;
        public const int RMO_ATTACHMENT_ANNOTATE = 6;
        public const int RMO_ATTACHMENT_ADD = 1;

        /// <summary>
        /// RMB Claim Notes GC
        /// </summary>
        public const int RMBClaimNotesGC = 170;

        /// <summary>
        /// RMB Claim Notes WC
        /// </summary>
        public const int RMBClaimNotesWC = 3020;

        /// <summary>
        /// RMB Claim Notes VA
        /// </summary>
        public const int RMBClaimNotesVA = 6020;

        /// <summary>
        /// RMB Claim Notes DI
        /// </summary>
        public const int RMBClaimNotesDI = 60020;

        /// <summary>
        /// RMB Claim Notes PC
        /// </summary>
        public const int RMBClaimNotesPC = 40020;

        /// <summary>
        /// RMB Event Notes Event
        /// </summary>
        public const int RMBEventNotesEvent = 11020;

        /// <summary>
        /// RMB Health claim Notes.
        /// </summary>
        public const int RMBClaimNotesHC = 4700020;
        public const int RMO_ACCESS = 0;
        public const int RMO_VIEW = 1;
        public const int RMO_VIEW_BLANK_NO_CREATE = 6;
        public const int RMO_UPDATE = 2;
        public const int RMO_CREATE = 3;
        public const int RMO_DELETE = 4;
        public const int RMO_SUPP = 50;
        public const int RMO_SEARCH = 8000000;
        public const int RMO_LOOKUP = 7000000;
        public const int RMO_CLAIM_SEARCH = 1;
        public const int RMO_EVENT_SEARCH = 2;
        public const int RMO_EMPLOYEE_SEARCH = 3;
        public const int RMO_ENTITY_SEARCH = 4;
        public const int RMO_VEHICLE_SEARCH = 5;
        public const int RMO_POLICY_SEARCH = 6;
        public const int RMO_PAYMENT_SEARCH = 7;
        public const int RMO_PATIENT_SEARCH = 8;
        public const int RMO_PHYSICIAN_SEARCH = 9;
        public const int RMO_MEDICAL_STAFF_SEARCH = 10;
        public const int RMO_DISABILITY_PLAN_SEARCH = 11;
        public const int RMO_PROPERTY_SEARCH = 12;
        public const int RMO_ADDRESS_MAINTENANCE_SEARCH = 32;
        public const int RMO_ADMIN_TRACKING_LOOKUP = 20;
        public const int RMO_BANK_ACCOUNT_LOOKUP = 30;
        public const int RMO_BANK_ACCOUNT_DEPOSIT_LOOKUP = 31;
        public const int RMO_PEOPLE = 14000;
        public const int RMO_ENTITYMAINTENANCE = 16500;
        public const int RMO_ORGHIERARCHYMAINTENANCE = 17000;
        public const int RMO_PATIENT = 21000;
        public const int RMO_PHYSICIAN = 21200;
        public const int RMO_MED_STAFF = 21300;
        public const int RMO_EMPLOYEE = 14500;
        public const int RMO_EVENT_CHANGE_DEPARTMENT = 31;
        public const int RMO_CLAIM_CHANGE_DEPARTMENT = 33;
        public const int RMO_POLICY_MCO_CHANGE = 34;
        public const int RMO_CLAIM_ALLOW_CLOSE = 30;
        public const int RMO_CLAIM_ALLOW_REOPEN = 31;
        public const int RMO_CLAIM_UPDATE_CLOSED = 32;
        public const int RMO_CLAIM_NUMBER_ALLOW_EDIT = 35;
        public const int RMO_ALLOW_EDIT_EVENT_NUM = 36;
        public const int RMO_CLAIM_NUMBER_ALLOW_ENTRY = 37;
        public const int RMO_ALLOW_ENTRY_EVENT_NUM = 38;
        public const int RMO_SHOW_QUALITY_MANAGEMENT_TAB = 39;
        public const int RMO_LAUNCH_CLAIM_FROM_EVENT_SCREEN = 30;
        public const int RMO_VIEW_SSN = 5;
        public const int RMO_MAINT_VIEW_SSN = 11;
        public const int RMO_PI_EMP_VIEW_SSN = 11;
        public const int RMO_PI_MED_VIEW_SSN = 12;
        public const int RMO_PI_OTHERS_VIEW_SSN = 13;
        public const int RMO_PI_PATIENT_VIEW_SSN = 14;
        public const int RMO_PI_PHYSICIAN_VIEW_SSN = 15;
        public const int RMO_PI_WITNESS_VIEW_SSN = 16;
        public const int RMO_PI_DRIVER_VIEW_SSN = 17; //Aman Driver Enh
        public const int RMO_ENABLE_SALARY = 30;
        public const int RMO_VIEW_HOSPITAL_INFO = 35;
        public const int RMO_VIEW_PHYSICIAN_INFO = 36;
        public const int RMO_VIEW_DIAGNOSIS_INFO = 37;
        public const int RMO_VIEW_TREATMENT_INFO = 38;
        public const int RMO_WC_EMPLOYEE = 4800;
        public const int RMO_DI_EMPLOYEE = 61800;
        public const int RMO_PRINT_JURISDICTIONAL_FORMS = 30;
        public const int JUR_OFFSET = 100;
        public const int RMO_PI_EMPLOYEE = 31;
        public const int RMB_WC_PI = 3150;
        public const int RMB_DI_PI = 60150;
        public const int RMO_GC_ENTITY_EDIT = 1080;
        public const int RMO_WC_ENTITY_EDIT = 3930;
        public const int RMO_VC_ENTITY_EDIT = 6930;
        public const int RMO_NON_OC_ENTITY_EDIT = 60930;
        public const int RMO_HC_ENTITY_EDIT = 4700930;
        public const int RMO_LC_ENTITY_EDIT = 4800930;
        public const int RMO_HC_ARBITRATION = 4703500;
        public const int RMO_VA_ENTITY_SEARCH = 6021;
        public const int RMO_VA_ENTITY_CREATE = 6023;
        public const int RMO_VA_ENTITY_UPDATE = 6022;
        public const int RMO_GC_UNITQUOT_VENDOR_SEARCH = 59101;
        public const int RMO_GC_UNITQUOT_VENDOR_CREATE = 59102;
        public const int RMO_VA_UNITQUOT_VENDOR_SEARCH = 9311;
        public const int RMO_VA_UNITQUOT_VENDOR_CREATE = 9312;
        public const int RMO_GC_PROPQUOT_VENDOR_SEARCH = 48101;
        public const int RMO_GC_PROPQUOT_VENDOR_CREATE = 48102;
        public const int RMO_PC_PROPQUOT_VENDOR_SEARCH = 78011;
        public const int RMO_PC_PROPQUOT_VENDOR_CREATE = 78012;
        public const int RMO_POLICY_CLONE = 250;
        public const int RMO_GC_BKDATE_CLAIM_STATUS_HISTORY = 1220399914;
        public const int RMO_WC_BKDATE_CLAIM_STATUS_HISTORY = 1220397065;
        public const int RMO_VA_BKDATE_CLAIM_STATUS_HISTORY = 1220394066;
        public const int RMO_DI_BKDATE_CLAIM_STATUS_HISTORY = 1220340067;
        public const int RMO_PC_BKDATE_CLAIM_STATUS_HISTORY = 1220360068;
        public const int RMO_GC_ADJUSTER = 1050;
        public const int RMO_VA_ADJUSTER = 6900;
        public const int RMO_WC_ADJUSTER = 3900;
        public const int RMO_DI_ADJUSTER = 60900;
        public const int RMO_PC_ADJUSTER = 41050;
        public const int RMO_HC_ADJUSTER = 4700900;
        public const int RMO_LC_ADJUSTER = 4800900;
        public const int RMO_GC_ADJ_DATED_TEXT = 1200;
        public const int RMO_VA_ADJ_DATED_TEXT = 7050;
        public const int RMO_WC_ADJ_DATED_TEXT = 4050;
        public const int RMO_DI_ADJ_DATED_TEXT = 61050;
        public const int RMO_HC_ADJ_DATED_TEXT = 4701050;
        public const int RMO_PC_ADJ_DATED_TEXT = 41200;
        public const int RMO_VA_QUOTATION = 9300;
        public const int RMO_GC_QUOTATION = 59000;
        public const int RMO_GC_PROPERTYLOSS_QUOTATION = 48000;
        public const int RMO_PC_PROPERTY_QUOTATION = 78000;
        public const int RMO_VA_VENDOR = 4200020;
        public const int RMO_GC_VENDOR = 48100;
        public const int RMO_PC_VENDOR = 78010;
        public const int RMO_HC_DEFENDANT = 4701500;
        public const int RMO_PC_DEFENDANT = 41650;
        public const int RMO_WC_SITELOSS = 90000;
        public const int RMO_GC_OTHERUNITLOSS = 91000;
        public const int RMO_WC_OTHERUNITLOSS = 92000;
        public const int RMO_HC_SUBROGATION_DEMAND_OFFER = 4702460;
        public const int RMO_HC_LITIGATION_DEMAND_OFFER = 4701900;
        public const int RMO_HC_LITIGATION = 4701200;
        public const int RMO_HC_CLAIMANT_DEMAND_OFFER = 4701710;
        public const int RMO_GC_LITIGATION_EXPERT = 1500;
        public const int RMO_VA_LITIGATION_EXPERT = 7350;
        public const int RMO_WC_LITIGATION_EXPERT = 4350;
        public const int RMO_DI_LITIGATION_EXPERT = 61350;
        public const int RMO_PC_CLAIMANT = 41800;
        public const int RMO_HC_CLAIMANT = 4701650;
        public const int RMO_PC_LITIGATION = 41350;
        public const int RMO_PC_LITIGATION_EXPERT = 41500;
        public const int RMO_ALLOW_WC_PDF_FORMS = 4860;
        public const int RMB_POLMGTPC_ENH = 42000;
        public const int RMO_ENTITYMAINT_BACKUPWITHHOLDING = 16540;
        public const int RMO_ORGHIERARCHYMAINT_BACKUPWITHHOLDING = 17040;
        public const int RMO_EMPMAINT_WITHHOLDING = 15570;
        public const int RMO_PEOPLEMAINT_WITHHOLDING = 18512;
        public const int RMO_PHYSICIANMAINT_WITHHOLDING = 21370;
        public const int RMO_PATIENTMAINT_WITHHOLDING = 21512;
        public const int RMO_STAFFMAINT_WITHHOLDING = 21380;
        public const int RMO_DRIVERMAINT_WITHHOLDING = 25370;
        public const int RMO_EMPMAINT_BACKUPWITHHOLDING = 15670;
        public const int RMO_PEOPLEMAINT_BACKUPWITHHOLDING = 18540;
        public const int RMO_PHYSICIANMAINT_BACKUPWITHHOLDING = 21470;
        public const int RMO_PATIENTMAINT_BACKUPWITHHOLDING = 21540;
        public const int RMO_STAFFMAINT_BACKUPWITHHOLDING = 21480;
        public const int RMO_DRIVERMAINT_BACKUPWITHHOLDING = 25380;
        public const int RMO_EMPLOYEEMAINT_EFT = 17513;
        public const int RMO_PEOPLEMAINT_EFT = 18513;
        public const int RMO_PHYSICIANMAINT_EFT = 21580;
        public const int RMO_PATIENTMAINT_EFT = 21513;
        public const int RMO_STAFFMAINT_EFT = 22360;
        public const int RMO_DRIVERMAINT_EFT = 25580;
        public const int RMO_ENTITYMAINT_EFT = 1500000203; 
        public const int RMO_ENTITYMAINT_WITHHOLDING = 16512;
        public const int RMO_ORGHIERARCHYMAINT_EFT = 17011;
        public const int RMO_ORGHIERARCHYMAINT_WITHHOLDING = 17010;
        public const int RMO_WC_ACCOMMODATION = 23400;
        public const int RMO_WC_VOCREHAB = 23500;
        public const int RMO_DI_ACCOMMODATION = 623400;
        public const int RMO_DI_VOCREHAB = 623500;
        public const int RMO_WC_TREATMENT_PLAN = 23200;
        public const int RMO_DI_TREATMENT_PLAN = 623200;
        public const int RMO_WC_MEDMGTSAVINGS = 23300;
        public const int RMO_DI_MEDMGTSAVINGS = 623300;
        public const int RMO_WC_MEDICALCERTIFICATE = 45500;
        public const int RMO_DI_MEDICALCERTIFICATE = 623700;
        public const int RMO_WC_CASE_MANAGEMENT = 23100;
        public const int RMO_DI_CASE_MANAGEMENT = 623100;
        public const int RMO_WC_MANAGER_NOTES = 231000;
        public const int RMO_DI_MANAGER_NOTES = 633100;
        public const int RMO_ALLOW_EDIT_MDA_DURATIONS = 40;
        public const int RMO_CATASTROPHEMAINT = 80000;
        public const int RMO_ENT_IDTYPE_VIEW = 1220400251;
        public const int RMO_ENT_IDTYPE_EDIT = 1220400252;
        public const int RMO_ENT_IDTYPE_DELETE = 1220400254;
        public const int RMO_ENT_IDTYPE_NEW = 1220400253;
        public const int RMO_ENT_VENDORTYPE_VIEW = 1220400256;
        public const int RMO_ENT_VENDORTYPE_NEW = 1220400258;
        public const int RMO_ENT_VENDORTYPE_UPDATE = 1220400257;
        public const int RMO_ENT_VENDORTYPE_DELETE = 1220400259;
        public const int RMB_POLICY_SYSTEM_DOWNLOAD = 19200;
        public const int RMO_GC_PERSONINVOLVED = 27100;
        public const int RMO_DI_PERSONINVOLVED = 31100;
        public const int RMO_PC_PERSONINVOLVED = 29100;
        public const int RMO_WC_PERSONINVOLVED = 28100;
        public const int RMO_VA_PERSONINVOLVED = 30100;
        public const int RMO_POLICY_PERSONINVOLVED = 32100;
        public const int RMO_HC_PERSONINVOLVED = 4702900;
        public const int RMO_LC_PERSONINVOLVED = 4802900;
        public const int RMO_LC_ADJUDICATE = 4800059;
        public const int RMO_LC_DESIGNATION = 4800055;
        public const int RMO_GC_LIT_PERSONINVOLVED = 33100;
        public const int RMO_WC_LIT_PERSONINVOLVED = 34100;
        public const int RMO_VA_LIT_PERSONINVOLVED = 35100;
        public const int RMO_DI_LIT_PERSONINVOLVED = 36100;
        public const int RMO_PC_LIT_PERSONINVOLVED = 37100;
        public const int RMO_HC_LIT_PERSONINVOLVED = 4704000;
        public const int RMO_LC_LIT_PERSONINVOLVED = 4804000;
        public const int RMO_GC_LIT_PI_pATIENTPROCEDURE = 33700;
        public const int RMO_GC_PERSONINVOLVED_Dependents = 27250;
        public const int RMO_DI_PERSONINVOLVED_Dependents = 31250;
        public const int RMO_PC_PERSONINVOLVED_Dependents = 29250;
        public const int RMO_WC_PERSONINVOLVED_Dependents = 28250;
        public const int RMO_VA_PERSONINVOLVED_Dependents = 30250;
        public const int RMO_POLICY_PERSONINVOLVED_Dependents = 32250;
        public const int RMO_POLICY_PERSONINVOLVED_Procedure = 32700;
        public const int RMO_HC_PERSONINVOLVED_Dependents = 4703050;
        public const int RMO_LC_PERSONINVOLVED_Dependents = 46703050;
        public const int RMO_GC_PERSONINVOLVED_Procedure = 27700;
        public const int RMO_DI_PERSONINVOLVED_Procedure = 31700;
        public const int RMO_PC_PERSONINVOLVED_Procedure = 29700;
        public const int RMO_WC_PERSONINVOLVED_Procedure = 28700;
        public const int RMO_VA_PERSONINVOLVED_Procedure = 30700;
        public const int RMO_HC_PERSONINVOLVED_Procedure = 4703400;
        public const int RMO_LC_PERSONINVOLVED_Procedure = 46703400;
        public const int RMO_EV_PERSONINVOLVED_WorkLoss = 11600;
        public const int RMO_GC_PERSONINVOLVED_WorkLoss = 27550;
        public const int RMO_DI_PERSONINVOLVED_WorkLoss = 31550;
        public const int RMO_PC_PERSONINVOLVED_WorkLoss = 29550;
        public const int RMO_WC_PERSONINVOLVED_WorkLoss = 28550;
        public const int RMO_VA_PERSONINVOLVED_WorkLoss = 30550;
        public const int RMO_POLICY_PERSONINVOLVED_WorkLoss = 32550;
        public const int RMO_HC_PERSONINVOLVED_WorkLoss = 4703250;
        public const int RMO_LC_PERSONINVOLVED_WorkLoss = 46703250;
        public const int RMA_EV_PI_RESTRICTIONS = 11450;
        public const int RMO_GC_PERSONINVOLVED_Restrictions = 27400;
        public const int RMO_DI_PERSONINVOLVED_Restrictions = 31400;
        public const int RMO_PC_PERSONINVOLVED_Restrictions = 29400;
        public const int RMO_WC_PERSONINVOLVED_Restrictions = 28400;
        public const int RMO_VA_PERSONINVOLVED_Restrictions = 30400;
        public const int RMO_POLICY_PERSONINVOLVED_Restrictions = 32400;
        public const int RMO_HC_PERSONINVOLVED_Restrictions = 4703200;
        public const int RMO_LC_PERSONINVOLVED_Restrictions = 46703200;
        public const int RMO_GC_LIT_PI_RESTRICTION = 33400;
        public const int RMO_WC_LIT_PI_RESTRICTION = 34400;
        public const int RMO_VA_LIT_PI_RESTRICTION = 35400;
        public const int RMO_DI_LIT_PI_RESTRICTION = 36400;
        public const int RMO_PC_LIT_PI_RESTRICTION = 35400;
        public const int RMO_HC_LIT_PI_RESTRICTION = 4704300;
        public const int RMO_LC_LIT_PI_RESTRICTION = 4804300;
        public const int RMO_VEHICLE = 13500;
        public const int RMO_GC_LIT_PI_dependants = 33250;
        public const int RMO_WC_LIT_PI_dependants = 34250;
        public const int RMO_VA_LIT_PI_dependants = 35250;
        public const int RMO_DI_LIT_PI_dependants = 36250;
        public const int RMO_PC_LIT_PI_dependants = 37250;
        public const int RMO_HC_LIT_PI_dependants = 4704150;
        public const int RMO_LC_LIT_PI_dependants = 4804150;
        public const int RMO_GC_LIT_PI_WORKLOSS = 33550;
        public const int RMO_WC_LIT_PI_WORKLOSS = 34550;
        public const int RMO_VA_LIT_PI_WORKLOSS = 35550;
        public const int RMO_DI_LIT_PI_WORKLOSS = 36550;
        public const int RMO_PC_LIT_PI_WORKLOSS = 37550;
        public const int RMO_HC_LIT_PI_WORKLOSS = 4704450;
        public const int RMO_LC_LIT_PI_WORKLOSS = 4804450;
        public const int RMO_WC_EMPLOYEE_WORKLOSS = 5250;
        public const int RMO_WC_EMPLOYEE_RESTRICTIONS = 5100;
        public const int RMO_DI_EMPLOYEE_WORKLOSS = 62250;
        public const int RMO_DI_EMPLOYEE_RESTRICTIONS = 62100;
        public const int RMO_WC_LIT_PI_pATIENTPROCEDURE = 34700;
        public const int RMO_VA_LIT_PI_pATIENTPROCEDURE = 35700;
        public const int RMO_DI_LIT_PI_pATIENTPROCEDURE = 36700;
        public const int RMO_PC_LIT_PI_pATIENTPROCEDURE = 37700;
        public const int RMO_HC_LIT_PI_pATIENTPROCEDURE = 4704600;
        public const int RMO_LC_LIT_PI_pATIENTPROCEDURE = 4804600;
        public const int RMO_FINAL_PAYMENT = 10254;
        public const int RMO_FULLMASK = 1220400601;
        public const int RMO_PARTIALMASK = 1220400602;
        public const int RMO_ISMASKON = 1220400600;
        public const int RMO_AUTOCHECKS_EDITPAYEE = 31;
        public const int RMO_AUTOCHECKS_EDIT_ENTER_CONTROL_NUMBER = 32;
        public const int RMO_ADM_EMAIL_NOTIFICATION = 33200;
        public const int RMO_EVT_WITNESS = 11150;
        public const int RMO_GC_WITNESS = 300;
        public const int RMO_VA_WITNESS = 6150;
        public const int RMO_WC_WITNESS = 3150;
        public const int RMO_DI_WITNESS = 60150;
        public const int RMO_ALLOW_DI_PDF_FORMS = 61850;
        public const int RMO_PRINT_JURISDICTIONAL_FORMS_DI = 30;
        public const int RMO_Restrict_Add_New = 12;
        public const int RMO_HC_LITIGATION_EXPERT = 4701350;//ExpertForm
        public const int RMO_LC_LITIGATION_EXPERT = 4801350;
        private readonly string[] m_stringSeparator = new string[] { "|||" };
        public const int RMO_DELETE_ALL_DIARIES = 19600;
        public const int RMB_STAFF = 21300;
        public const int RMB_PEOPLE = 14000;
        public const int RMB_ORGHIERARCHY = 17000;
        public const int RMB_ENTITY = 16500;
        public const int RMB_PATIENT = 21006;
        public const int RMB_PHYSICIAN = 21200;
        public const int RMB_EMPLOYEE = 14500;
        public const int RMB_LEAVE_ADMINISTRATION = 24000;
        public const int RMO_EMP_APPOINTMENTS = 2000900; //Entity Appointments permissions
        #region medical management permissions
        public const int RMO_PI_WC_MEDICALMANAGEMENT = 28800;
        public const int RMO_PI_DI_MEDICALMANAGEMENT = 31800;
        public const int RMO_PI_HC_MEDICALMANAGEMENT = 4703800;
        public const int RMO_PI_LC_MEDICALMANAGEMENT = 4803800;
        public const int RMO_PI_GC_MEDICALMANAGEMENT = 27800;
        public const int RMO_PI_PC_MEDICALMANAGEMENT = 29800;
        public const int RMO_PI_VA_MEDICALMANAGEMENT = 30800;
        public const int RMO_PI_EVENT_MEDICALMANAGEMENT = 112000;
        public const int RMO_PI_POLICY_MEDICALMANAGEMENT = 32800;
        public const int RMO_PI_GC_LI_MEDICALMANAGEMENT = 133500;
        public const int RMO_PI_WC_LI_MEDICALMANAGEMENT = 34800;
        public const int RMO_PI_DI_LI_MEDICALMANAGEMENT = 36800;
        public const int RMO_PI_HC_LI_MEDICALMANAGEMENT = 4704800;
        public const int RMO_PI_LC_LI_MEDICALMANAGEMENT = 4804800;
        public const int RMO_PI_PC_LI_MEDICALMANAGEMENT = 37800;
        public const int RMO_PI_VA_LI_MEDICALMANAGEMENT = 35800;
        public const int RMO_EMP_MEDICALMANAGEMENT = 2000200;
        public const int RMO_MED_ALCHOHOL = 7;
        public const int RMO_MED_DRUG_TESTING = 8;
        public const int RMO_MED_HEARING = 9;
        public const int RMO_MED_PULMONY = 10;
        public const int RMO_MED_VACCINATION = 11;
        public const int RMO_MED_ENCOUNTER = 12;
        public const int RMO_MED_ENCOUNTER_FORM_ALCO = 20;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_ALCO = 25;
        public const int RMO_MED_ENCOUNTER_FORM_DRUG = 30;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_DRUG = 35;
        public const int RMO_MED_ENCOUNTER_FORM_HEARING = 40;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_HEARING = 45;
        public const int RMO_MED_ENCOUNTER_FORM_PFT = 60;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_PFT = 65;
        public const int RMO_MED_ENCOUNTER_FORM_VACCINATION = 70;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_VACCINATION = 75;
        public const int RMO_MED_ENCOUNTER_FORM_ENCOUNTER = 80;
        public const int RMO_MED_ENCOUNTER_FORM_WDS_ENCOUNTER = 85;
        public const int RMO_VIEW_WC_ONLY = 6;
        public const int RMO_VIEW_NON_WC_ONLY = 5;
        #endregion

        #region Deductible
        public const int GC_DED = 190;
        public const int GC_DED_EDIT_AFTER_PAY = 20;
        public const int GC_DED_EDIT_DED_SIR_AMT_AFTER_PAY = 35;
        public const int GC_DED_TYP_EDIT = 30;
        public const int GC_DED_AMT_EDIT = 31;
        public const int GC_DIM_TYP_EDIT = 32;
        public const int GC_DIM_PER_EDIT = 33;
        public const int GC_DED_SUPP = 190;
        public const int WC_DED = 3040;
        public const int WC_DED_EDIT_AFTER_PAY = 20;
        public const int WC_DED_EDIT_DED_SIR_AMT_AFTER_PAY = 35;
        public const int WC_DED_TYP_EDIT = 30;
        public const int WC_DED_AMT_EDIT = 31;
        public const int WC_DIM_TYP_EDIT = 32;
        public const int WC_DIM_PER_EDIT = 33;
        public const int WC_DED_SUPP = 3040;
        #endregion Deductible

        #region EnhanceNote
        public const int GC_PROGNOTES_VIEW = 1220400070;

        /// <summary>
        /// The di Progress Notes Permission - view
        /// </summary>
        public const int DI_PROGNOTES_VIEW = 1220400090;

        /// <summary>
        /// The VA Progress Notes Permission - view
        /// </summary>
        public const int VA_PROGNOTES_VIEW = 1220400110;

        /// <summary>
        /// The WC Progress Notes Permission - view
        /// </summary>
        public const int WC_PROGNOTES_VIEW = 1220400130;

        /// <summary>
        /// The PC Progress Notes Permission - view
        /// </summary>
        public const int PC_PROGNOTES_VIEW = 1220400150;

        /// <summary>
        /// The HC Progress Notes Permission - view
        /// </summary>
        public const int HC_PROGNOTES_VIEW = 4702260;

        /// <summary>
        /// The lc prognotes view
        /// </summary>
        public const int LC_PROGNOTES_VIEW = 4802260;
        #endregion

        public const int RMO_OSHA = 12500;

        public const int RMO_CLIENTPROG = 172000;

        public DateTime SystemDate => Conversion.GetOverRideDate(this.ClientId, this.m_fda.Configuration, this.m_fda.ConnectionStrings);


        public int ClientId
        {
            get;
            set;
        }

        protected RequestData RequestData
        {
            get
            {
                return this.m_fda.requestData;
            }
        }
        public FormBase(FormDataAdaptor fda)
        {
            m_fda = fda;
            this.connectionStrings = fda.UserLogin.ConnectionStrings;
            this.configuration = fda.UserLogin.Configuration;
            this.hostEnvironment = fda.UserLogin.HostEnvironment;    
            m_Extender = new FormExtender(this);
            ModifiedControls = new List<ArrayList>();
            ClientId = fda.ClientId;
        }

        protected DateTime OverRideDate => Conversion.GetOverRideDate(this.ClientId, this.Configuration, this.ConnectionStrings);

        private readonly ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        private readonly IWebHostEnvironment hostEnvironment;
        protected FormDataAdaptor m_fda = null;
        public FormDataAdaptor Adaptor { get { return m_fda; } }

        protected FormExtender m_Extender = null;
        public FormExtender Extender
        {
            get { return m_Extender; }
        }

        protected int m_SecurityId;
        public int SecurityId
        {
            get { return m_SecurityId; }
            set
            {
                if (m_SecurityId != value)
                {
                    m_SecurityId = value;
                    OnSecurityIdChanged();
                }
            }
        }

        protected EnumFormActionType CurrentAction { get; set; }
        protected bool Cancelled { get; set; }
        public virtual void Init() { }
        public bool ModuleSecurityEnabled { get { return m_fda.UserLogin.objRiskmasterDatabase.Status; } }
        public virtual void OnValidate(ref bool Cancel) { }
        public virtual void OnUpdateForm()
        {
            using LocalCache objLocalCache = new LocalCache(m_fda.ConnectionString, ClientId, this.configuration, this.connectionStrings);
            if (objLocalCache.IsScriptEditorEnabled())
            {
                string sRenderScriptPrefix = "AfterRender";
                m_fda.Factory.Context.ScriptEngine.RunScriptMethod(sRenderScriptPrefix + this.GetType().Name, this.Extender);
            }
        }

        public string GetClaimLobShortCode(int m_iParentRowId)
        {
            string lobShortCode = m_fda.Factory.Context.DbConnLookup.ExecuteString("SELECT CO.SHORT_CODE FROM CLAIM_X_LITIGATION CXC INNER JOIN CLAIM C ON C.CLAIM_ID  = CXC.CLAIM_ID INNER JOIN CODES CO ON CO.CODE_ID = C.LINE_OF_BUS_CODE WHERE LITIGATION_ROW_ID =" + m_iParentRowId);
            return lobShortCode;
        }

        public virtual void OnSecurityIdChanged() { }
        public virtual void BeforeAction(EnumFormActionType eActionType, ref bool Cancel) { }
        public virtual void AfterAction(EnumFormActionType eActionType) { }
        public BusinessAdaptorErrors Errors { get { return Adaptor.m_err; } }

        public Dictionary<string, List<ModifycontrolProperty>> ModifyControlProperty { get; } = new Dictionary<string, List<ModifycontrolProperty>>();
        public List<string> KillNodes { get; private set; } = new List<string>();

        public List<string> KillChildNodes { get; } = new List<string>();
        private List<string> m_ReadOnlyNodeNames = new List<string>();

        public List<string> ReadWriteNodes { get; private set; } = new List<string>();
        public List<string> ReadOnlyNodes { get { return m_ReadOnlyNodeNames; } }

        public List<string> DisplayNodes { get; private set; } = new List<string>();
        public List<string> ReadOnlyFieldMarkNode { get; private set; } = new List<string>();
        private List<string> m_KillFieldMark = new List<string>();
        public List<string> KillFieldMarkNodes { get { return m_KillFieldMark; } }

        public List<string> SysRequiredFields { get; } = new List<string>();
        public List<string> LookUpButtonReadOnlyNodes { get; } = new List<string>();
        public List<string> LookUpInputFieldReadOnlyNodes { get; } = new List<string>();

        /// <summary>
        /// List of controls required for Navigation.
        /// </summary>
        public List<string> RequiredForNavigation { get; } = new List<string>();

        /// <summary>
        /// Adds the kill node.
        /// </summary>
        /// <param name="sNodeName">Name of the s node.</param>
        /// <returns></returns>
        public bool AddKillNode(string sNodeName)
        {
            try
            {
                if (!KillNodes.Contains(sNodeName))
                {
                    KillNodes.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        public bool ModifyControlProperties(string scontrolName, string propertyname, string propertyvalue)
        {
            try
            {
                ModifycontrolProperty modifyControlProperty = new ModifycontrolProperty
                {
                    PropertyName = propertyname,
                    PropertyValue = propertyvalue,
                };
                List<ModifycontrolProperty> modifycontrolProperties = null;
                if (ModifyControlProperty.ContainsKey(scontrolName))
                {
                    modifycontrolProperties = ModifyControlProperty[scontrolName];
                    modifycontrolProperties.Add(modifyControlProperty);
                    ModifyControlProperty[scontrolName] = modifycontrolProperties;
                }
                else
                {
                    modifycontrolProperties = new List<ModifycontrolProperty>
                    {
                        modifyControlProperty,
                    };
                    ModifyControlProperty.Add(scontrolName, modifycontrolProperties);
                }
            }
            catch { return false; }
            return true;
        }

        /// <summary>
        /// Adds the kill node.
        /// </summary>
        /// <param name="sNodeName">Name of the s node.</param>
        /// <returns></returns>
        public bool AddKillChildNode(string sNodeName)
        {
            try
            {
                if (!KillChildNodes.Contains(sNodeName))
                    KillChildNodes.Add(sNodeName);
            }
            catch { return false; }
            return true;
        }

        /// <summary>
        /// Adds the read only node.
        /// </summary>
        /// <param name="sNodeName">Name of the s node.</param>
        /// <returns></returns>
        public bool AddReadOnlyNode(string sNodeName)
        {
            try
            {
                if (!ReadOnlyNodes.Contains(sNodeName))
                    ReadOnlyNodes.Add(sNodeName);

            }
            catch { return false; }
            return true;
        }
        public bool AddReadWriteNode(string sNodeName)
        {
            try
            {
                if (!ReadWriteNodes.Contains(sNodeName))
                    ReadWriteNodes.Add(sNodeName);
            }
            catch { return false; }
            return true;
        }

        public bool RemoveReadWriteNode(string sNodeName)
        {
            try
            {
                if (ReadWriteNodes.Contains(sNodeName))
                {
                    ReadWriteNodes.Remove(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        public bool AddSysRequiredFields(string sNodeName)
        {
            try
            {
                if (!SysRequiredFields.Contains(sNodeName))
                {
                    SysRequiredFields.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        public bool AddReadOnlyFieldMarkNode(string sNodeName)
        {
            try
            {
                if (!ReadOnlyFieldMarkNode.Contains(sNodeName))
                {
                    ReadOnlyFieldMarkNode.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        public bool AddKillFieldMarkNode(string sNodeName)
        {
            try
            {
                if (!KillFieldMarkNodes.Contains(sNodeName))
                {
                    KillFieldMarkNodes.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        public bool AddLookUpFieldsReadOnlyNode(string sNodeName, bool lookupButtonReadOnly, bool lookupInputFieldReadOnly)
        {
            try
            {
                if (!LookUpButtonReadOnlyNodes.Contains(sNodeName) && lookupButtonReadOnly)
                {
                    LookUpButtonReadOnlyNodes.Add(sNodeName);
                }

                if (!LookUpInputFieldReadOnlyNodes.Contains(sNodeName) && lookupInputFieldReadOnly)
                {
                    LookUpInputFieldReadOnlyNodes.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }
        public bool AddDisplayNode(string sNodeName)
        {
            try
            {
                if (!DisplayNodes.Contains(sNodeName))
                {
                    DisplayNodes.Add(sNodeName);
                }
            }
            catch { return false; }
            return true;
        }

        /// <summary>
        /// Add control in required for navigation collection.
        /// </summary>
        /// <param name="controlName"></param>
        internal void AddRequiredForNavigation(string controlName)
        {
            this.RequiredForNavigation.Add(controlName);
        }

        internal void ClearViewNodeChanges()
        {
            KillNodes = new List<string>();
            m_ReadOnlyNodeNames = new List<string>();
            DisplayNodes = new List<string>();
            ReadWriteNodes = new List<string>();
            ReadOnlyFieldMarkNode = new List<string>();
            m_KillFieldMark = new List<string>();
        }

        internal void AddElementToList(ref ArrayList p_arrayList, string p_sAttribute, string p_sValue)
        {
            if (p_arrayList != null)
            {
                p_arrayList.Add(string.Concat(p_sAttribute, m_stringSeparator[0], p_sValue));
            }
        }

        /// <summary>
        /// This function would iterate through the modified controls collection for R5 and store all the information in SysEx for handling at page level
        /// </summary>
        internal void StoreModifiedControls()
        {
            if (object.ReferenceEquals(this.RequestData.ModifiedControlsList, null))
            {
                this.RequestData.ModifiedControlsList = new List<Dictionary<string, string>>();
            }

            foreach (ArrayList singleRow in ModifiedControls)
            {
                Dictionary<string, string> control = new Dictionary<string, string>();
                foreach (string singleRowContent in singleRow)
                {
                    string[] singleRowContentSplit = singleRowContent.Split(m_stringSeparator, StringSplitOptions.RemoveEmptyEntries);
                    control.Add(singleRowContentSplit[0].ToString(), singleRowContentSplit.Length < 2 ? string.Empty : singleRowContentSplit[1].ToString());
                }

                this.RequestData.ModifiedControlsList.Add(control);
            }
        }

        public virtual bool MoveTo(params int[] paramValue) { return false; }
        virtual public void UpdateObject() { }

        virtual public void UpdateForm() { }
        virtual public bool Validate() { return false; }

        /// <summary>
        /// Gets the system ex data node int.
        /// </summary>
        /// <param name="sNode">The s node.</param>
        /// <returns></returns>
        protected int GetSysExDataNodeInt(string sNode) { return GetSysExDataNodeInt(sNode, false); }

        /// <summary>
        /// Gets the system ex data node int.
        /// </summary>
        /// <param name="sNode">The s node.</param>
        /// <param name="bRequired">if set to <c>true</c> [b required].</param>
        /// <returns></returns>
        protected int GetSysExDataNodeInt(string sNode, bool bRequired)
        {
            return Conversion.ConvertStrToInteger(GetSysExDataNodeText(sNode, bRequired));
        }

        /// <summary>
        /// Gets the system ex data node text.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <param name="isRequired">if set to <c>true</c> [is required].</param>
        /// <returns></returns>
        /// <exception cref="Riskmaster.ExceptionTypes.SysExDataNotFoundException"></exception>
        
        /// <summary>
        /// Resets the system ex data.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <param name="value">The value.</param>
        protected void ResetSysExData(string property, object value)
        {
            this.RequestData.SysExData.TrySetMember(property, value);
        }

        /// <summary>
        /// Creates the system ex data.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <param name="value">The value.</param>
        protected void CreateSysExData(string property, object value)
        {
            if (!this.RequestData.SysExData.HasProperty(property))
            {
                this.RequestData.SysExData.TrySetMember(property, value);
            }
        }

        /// <summary>
        /// Creates the system ex data.
        /// </summary>
        /// <param name="property">The property.</param>
        protected void CreateSysExData(string property)
        {
            this.CreateSysExData(property, null);
        }

        protected string GetSysExDataNodeText(string property)
        {
            this.RequestData.SysExData.TryGetMember(property, out object result);
            return Convert.ToString(result);
        }
        protected string GetSysExDataNodeText(string property, bool isRequired)
        {
            string textValue = string.Empty;
            try
            {
                //Deb : Performance Changes
                textValue = this.GetSysExDataNodeText(property);

                if (isRequired && string.IsNullOrEmpty(textValue))
                {
                    throw new SysExDataNotFoundException(String.Format(Globalization.GetString("FormBase.GetSysExDataNodeText", ClientId), property));
                }
            }
            catch (SysExDataNotFoundException)
            {
                if (isRequired)
                {
                    throw;
                }
            }
            catch
            {
                if (isRequired && string.IsNullOrEmpty(textValue))
                {
                    throw new SysExDataNotFoundException(String.Format(Globalization.GetString("FormBase.GetSysExDataNodeText", ClientId), property));
                }
            }
            return textValue;
        }

        public bool IsImportTool
        {
            get
            {
                return Conversion.ConvertStrToBool(GetSysExDataNodeText("IsImportTool"));
            }
        }

        public ConnectionStrings ConnectionStrings => connectionStrings;
        public IWebHostEnvironment HostEnvironment => hostEnvironment;

        public IConfiguration Configuration => configuration;

        public List<ArrayList> ModifiedControls { get; set; } = null;
        public dynamic SysEx { get; set; } = new ExpandoObject();

        public object GetOptionSetForImportTool(string property)
        {
            if (this.IsImportTool)
            {
                this.RequestData.SysExData.TryGetMember("optionset", out object result);
                BetterExpando betterExpando = new BetterExpando(Newtonsoft.Json.JsonConvert.DeserializeObject<IDictionary<string, object>>(result.ToString()));
                if (betterExpando.TryGetMember(property, out object optionset))
                {
                    return optionset;
                }
                return null;

            }
            return null;
        }
    }
}