import { List } from 'immutable';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { HttpcallService, ConfigurationsetupService } from 'assureclaims-common';

@Injectable()
export class GeneralsystemparameterService {
  generalsettingForm: FormGroup;

  constructor(private config: ConfigurationsetupService,
    private serviceRequest: HttpcallService, private fb: FormBuilder) { }
  createFormBuilder() {
    this.generalsettingForm = this.fb.group({
      autoSelectPolicy: [false],
      defaultDept: [false],
      addAdjAsPI: [false],
      useClaimantName: [false],
      addClaimantPI: [false],
      useAutoClaimReported: [false],
      rbAutoAssignClaimReported: [0],
      autoPopulateDpt: [false],
      canvasDocumentType: [{ shortCode: '', desc: '', id: 0 }],
      defaultTime: [false],
      unitStat: [false],
      brS2FeeTbl: [false],
      useFlWCMaxRate: [false],
      autoFROIACORDFlag: [false],
      useAutoAdj: [false],
      rbAutoAssignAdj: ['0'],
      smtpSvr: [''],
      evPrefix: [''],
      fileSizeLimitForOutlook: [''],
      evCaptionLevel: [1011],
      evIncludeYearFlag: [false],
      usePSOReportingSys: [false],
      psoEventTypes: [{ shortCode: '', desc: '', id: 0 }],
      searchCodeDescription: [false],
      typeaheadLengthEnitity: [0],
      typeaheadLengthOthers: [0],
      autoNumberVeh: [false],
      physicianSearchFlag: [false],
      orgTimeZoneLevel: [false],
      autoNumPin: [false],
      useMultipleAddresses: [false],
      addModifyAddress: [{ value: false, disabled: true }],
      mulBodyInjIllMapping: [false],
      statusActive: [false],
      codeList: [10],
      resultEnhNot: [0],
      resultLkpUp: [0],
      resultQuickLkpUp: [0],
      resultPayeeCheckReview: [0],
      docList: [0],
      adjusterTransfer: [0],
      recentNotesConversation: [0],
      paymentHistory: [0],
      diaryList: [0],
      recentEvents: [0],
      recentAttachmentsConversation: [0],
      masterBankAcc: [''],
      autoNumBankEmp: [false],
      excludeHolidays: [false],
      allowEditWCEmp: [false],
      ignoreSSNChecking: [false],
      shift1Name: [10],
      shift1Start: [0],
      shift1End: [0],
      shift2Name: [0],
      shift2Start: [0],
      shift2End: [0],
      shift3Name: [0],
      shift3Start: [0],
      shift3End: [0],
      taskManagerDiary: [-1],
      taskManagerEmail: [false],
      taskMgrJobFiles: [false],
      workSun: [false],
      workMon: [false],
      workTue: [false],
      workWed: [false],
      workThu: [false],
      workFri: [false],
      workSat: [false],
      attchDiaryVis: [false],
      deleteAllClaimDiaries: [false],
      allowDiaryPeek: [false],
      diaryOrgLvl: [1005],
      autoLaunchDiary: [false],
      allowTaskDescriptionFilter: [false],
      defAssignedTo: [false],
      freezeDiaryCompletionDate: [false],
      adjAssignmentAutoDiary: [false],
      currentDateForDiaries: [1005],
      adjAssignAutoDiaryClm: [false],
      notifyAssignerOfCompletion: [false],
      restrictRequiredDiary: [false],
      dateStampText: [false],
      freezeFreeText: [false],
      allowEditDateStamp: [1005],
      freezEventDesc: [false],
      dateEventDesc: [false],
      freezLocDesc: [false],
      useLegacyComments: [false],
      freezeSuppFreeText: [false],
      freezePayOrderFreeText: [1005],
      dateStampHTMLText: [false],
      memoHeight: [0],
      allowEditDateAdjuster: [false],
      freezeExistingNotes: [false],
      enhanceNotesPrintOrder1: [false],
      enhanceNotesPrintOrder2: [0],
      enhanceNotesPrintOrder3: [0],
      enhNoteTime: [0],
      txtDaysnHours: [0],
      enhNoteEditRight: [false],
      enhNotePolicyInClaim: [false],
      allowNotesAtClaimant: [2],
      allowEditingOfEnhNotesPdfReport: [0],
      enhNotesPDFReportEditingPassword: [{ value: false, disabled: true }],
      useGCLOB: [false],
      useGCLOBActivationCode: [''],
      useDILOB: [false],
      useDILOBActivationCode: [''],
      usePCLOB: [false],
      usePCLOBActivationCode: [''],
      useVALOB: [false],
      useVALOBActivationCode: [''],
      useWCLOB: [false],
      useWCLOBActivationCode: [''],
      useHCLOB: [false],
      useHCLOBActivationCode: [''],
      useLCLOB: [false],
      useLCLOBActivationCode: [''],
      useCaseMgmt: [false],
      useCaseMgmtActivationCode: [''],
      useIncidentCollection: [false],
      useIncidentCollectionActivationCode: [''],
      useDocumentSearch: [false],
      useOutlook: [false],
      billingFlag: [false],
      enableVSS: [false],
      enableClaimActivityLog: [false],
      useScriptEditor: [false],
      useRuleEngine: [false],
      xybionMBREnable: [false],
      xybionMBRBankAccXyb: [false],
      xybionMBRURL: [''],
      xybionMBRUserName: [''],
      xybionMBRPassword: [''],
      xybionMBRDownloadStatus: [''],
      xybionMBRUploadStatus: [''],
      useXybionDocumentInterface: [false],
      xybionDocumentBaseUrl: [''],
      XybionDocumentUserName: [''],
      xybionDocumentPassword: [''],
      xybionDocumentQuery: [''],
      xybionDocumentRootFolder: [''],
      XybionThirdPartIdentifier: [''],
      usePolicyInterface: [false],
      allowPolicySearch: [false],
      noReqFieldsForPolicySearch: [false],
      policySearchCount: [false],
      policyCvgType: [false],
      useCodeMapping: [false],
      uploadCheckTotal: [false],
      showMediaViewButton: [false],
      openPointPolicy: [false],
      allowAutoLogin: [false],
      enableTPAAccess: [false],
      rmxVPEnable: [false],
      vpapiurl: [''],
      vpAuthToken: [''],
      useStrataWare: [false],
      useSingleUserStrataWare: [false],
      doOfacCheck: [false],
      p2Url: [''],
      useTPA: [''],
      useNMVTISReqFields: [false],
      useCDTIntegration: [false],
      cdtIntegrationURL: [''],
      useQualityMgt: [''],
      useProgressNoteOutlook: [false],
      odgrtwEnable: [false],
      odgrcapiurl: [''],
      odgrcauthtoken: [''],
      odgmtGuidelinesEnable: [false],
      odgrmturl: [''],
      odgmtUserName: [''],
      odgmtPwd: [''],
      useDigital360: [false],
      digital360Url: [''],
      digital360UserId: [''],
      digital360Password: [''],
      digital360OrganizationId: [''],
      digital360TemplateId: [''],
      eventTypeCode360: [{ shortCode: '', desc: '', id: 0 }],
      eventStatusCode360: [{ shortCode: '', desc: '', id: 0 }],
      departmentCode360: [{ shortCode: '', desc: '', id: 0 }],
      policyLobCodeGC360: [{ shortCode: '', desc: '', id: 0 }],
      claimTypeCodeGC360: [{ shortCode: '', desc: '', id: 0 }],
      policyLobCodeVA360: [{ shortCode: '', desc: '', id: 0 }],
      claimTypeCodeVA360: [{ shortCode: '', desc: '', id: 0 }],
      claimStatusCode360: [{ shortCode: '', desc: '', id: 0 }],
      useScope: [false],
      scopeUrl: [{ shortCode: '', desc: '', id: 0 }],
      eventTypeCode: [{ shortCode: '', desc: '', id: 0 }],
      eventStatusCode: [{ shortCode: '', desc: '', id: 0 }],
      departmentCode: [{ shortCode: '', desc: '', id: 0 }],
      createClaim: [false],
      claimLob: [{ shortCode: '', desc: '', id: 0 }],
      policyLobCode: [{ shortCode: '', desc: '', id: 0 }],
      claimTypeCode: [{ shortCode: '', desc: '', id: 0 }],
      claimStatusCode: [false],
      useBrokerBES: [false],
      privacySettingsText: [false],
      useSSO: [false],
      useSSOActivationCode: [''],
      useImgRight: [false],
      useImgRightWebService: [false],
      multipleInsurer: [false],
      multipleReInsurer: [{ value: false, disabled: true }],
      usePolicyLOBFilter: [false],
      showJurisdiction: [false],
      state: [false],
      useTnE: [false],
      bankAccount: [0],
      rateOrgLvl: [0],
      useAllTransTypes: [false],
      useCLUEReportingFields: [false],
      useBRS: [false]
    });

    return this.generalsettingForm;
  }

  getNotesOptions() {
    const noteSortOptions = List<any>([{ label: '--Select--', value: 0 }, { label: 'Activity Date', value: 1 },
    { label: 'Date Time Created', value: 2 }, { label: 'Note Type', value: 3 }]);
    return noteSortOptions;



  }

  getPolicySearchOptions() {
    const policySearchOptions = List<any>([
      { label: 'Search External Policies Based on Claim Date', value: 0 },
      { label: 'Search External Policies Based on Event Date', value: 1 }]);
    return policySearchOptions;


  }

  getAssignAdjusterOption() {
    const assignAdjusterOption = List<any>([
      { label: 'None', value: 0 },
      { label: 'Date/Time Assigned', value: 1 },
      { label: 'Work Items', value: 2 }
    ]);
    return assignAdjusterOption;
  }

  getAutoPopulateClaimDateRptOption() {
    const autoPoulateOptions = List<any>([
      { label: 'None', value: 0 },
      { label: 'Populate Claim Date Reported with Date of Claim', value: 2 },
      { label: 'Populate Claim Date Reported with Date of System', value: 3 }
    ]);
    return autoPoulateOptions;
  }

  getsystemSectionList() {
    const systemSectionList = List<any>([
      { name: 'claimsetting', title: 'Claim' },
      { name: 'emailsetting', title: 'E-Mail' },
      { name: 'eventsetting', title: 'Event' },
      { name: 'generalsetting', title: 'General' },
      { name: 'maintenancesetting', title: 'Maintenance' },
      { name: 'securitysetting', title: 'Security' },
      { name: 'pagelimit', title: 'Page Limit' },
      { name: 'taskmanagersetting', title: 'Task Manager Settings' }
    ]);
    return systemSectionList;
  }

  getemployeeSectionList() {
    const employeeSectionList = List<any>([{ name: 'empgeneralsetting', title: 'General Setting' },
    { name: 'empworkshift', title: 'Work Shift' },
    { name: 'empworksdays', title: 'Work Days' }]);
    return employeeSectionList;
  }

  getclaimModuleSectionList() {
    const assureClaimModuleSectionList = List<any>([
      { name: 'activitylogmodule', title: 'Activity Log' },
      { name: 'billingmodule', title: 'Billing' },
      { name: 'datacollectionsetting', title: 'Data Collection' },
      { name: 'documentsettingmodule', title: 'Document' },
      { name: 'emailsettingmodule', title: 'E-mail' },
      { name: 'lobsettingmodule', title: 'Line Of Business' },
      { name: 'ofacmodule', title: 'OFAC' },
      { name: 'polciyinterfcemodule', title: 'Policy Interface' },
      { name: 'ruleenginemodule', title: 'Rule Engine' },
      { name: 'scripteditormodule', title: 'Script Editor' },
      { name: 'vssmodule', title: 'VSS' }
    ]);
    return assureClaimModuleSectionList;
  }

  getdDiaryTextSectionList() {
    const diaryTextSectionList = List<any>([{ name: 'diarySetting', title: 'Diary Settings' },
    { name: 'freetextSetting', title: 'Free Text' },
    { name: 'adjtextsetting', title: 'Adjuster Text' },
    { name: 'noteSetting', title: 'Enhanced Notes' }]);
    return diaryTextSectionList;
  }


  getThidPartySectionList() {

    const thirdPartySectionList = List<any>([
      { name: 'digital360module', title: 'Digital 360' },
      { name: 'odgmodule', title: 'ODG' },
      { name: 'scopemodule', title: 'Scope' },
      { name: 'stratawaremodule', title: 'StrataWare' },
      { name: 'viewpostmodule', title: 'View Post' },
      { name: 'xybionsettingmodule', title: 'Xybion' },
    ]);
    return thirdPartySectionList;
  }

  getXybionOptionList() {
    const xybionBankOptions = List<any>([{ label: 'ew', value: 5 }, { label: 'ICIC', value: 3 },
    { label: 'MKEFTBankAcc', value: 4 },
    { label: 'new bank Dec19', value: 7 },
    { label: 'yer', value: 6 }])
    return xybionBankOptions;
  }

  getLicenceOptions() {
    const licenceOptions = List<any>(
      [{ label: 'Off', value: 0 }, { label: 'Evaluation', value: -1 }, { label: 'Licence', value: -2 }]);
    return licenceOptions;
  }

  getOrghLevelOptions() {
    return [
      { label: 'None', value: 0 },
      { label: 'Client', value: 1005 },
      { label: 'Company', value: 1006 },
      { label: 'Operation', value: 1007 }, { label: 'Region', value: 1008 },
      { label: 'Division', value: 1009 }, { label: 'Location', value: 1010 },
      { label: 'Facility', value: 1011 }, { label: 'Department', value: 1012 }];
  }

  getTaskEmailNotificationOption() {
    return [{ label: 'None', value: -1 }, { label: 'For tasks executed with error', value: 0 },
    { label: 'For all Task Status', value: 1 }]
  }

  setFormBuilder(value) {
    this.generalsettingForm.patchValue(value);
  }

  getSettings(): Observable<any> {
    const url = this.config.configservice.RMASERVER + '/GeneralSystemParameter/';
    return this.serviceRequest.get(url);
  }

  save(setting): Observable<any> {
    const url = this.config.configservice.RMASERVER + '/GeneralSystemParameter/';
    return this.serviceRequest.post(url, setting);
  }

}

// function conditionalValidator(predicate?, validator?) {

//   return (formControl => {
//     if (!formControl.parent) {
//       return null;
//     }
//     const a = formControl.parent.get('multipleInsurer').value;
//     if (a) {
//       debugger;
//       ///return Validators.(formControl);
//        formControl.disable();
//       ///formControl.enable(); //Validators.required(formControl);

//     } else {
//        formControl.enable();
//     }
//     return null;
//   })
// }

function ageRangeValidator(controlName: string): ValidatorFn {
  return (control: AbstractControl): { [key: string]: boolean } | null => {
    if (control.value !== undefined &&
      control.value) {
      return { 'ageRange': true };
    }
    return null;
  };
}
