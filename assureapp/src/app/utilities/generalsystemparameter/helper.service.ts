import { ResourceRequestService } from './../../core/services/service-request.service';
import { List } from 'immutable';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { IRequest, EMethod } from 'assureclaims-common';

import { ValidatePhone } from '../../core/validators/validation';
const utilitiesResourcePageId = 574;

export function phoneNumberValidator(
  control: AbstractControl
): { [key: string]: any } | null {
  const valid = /^\d+$/.test(control.value)
  return valid
    ? null
    : { invalidNumber: { valid: false, value: control.value } }
}

@Injectable()
export class GeneralsystemparameterService {
  generalsettingForm: FormGroup;

  private autoPoulateOptions: List<any> = List<any>();
  private noteSortOptionsList = List<any>();
  private taskEmailNotificationOptionList = List<any>();
  private policySearchOptionsList = List<any>();
  private assignAdjusterOptionList = List<any>();
  private licenceOptionsList = List<any>();
  private orghLevelOptionsList = List<any>();


  constructor(private _reqResource: ResourceRequestService,
    private fb: FormBuilder) { }
  createFormBuilder() {
    this.generalsettingForm = this.fb.group({
      rowId: ['0'],
      editLevel: [''],
      hierarchyLevelValues: [''],
      autoSelectPolicy: [false],
      defaultDept: [false],
      addAdjAsPI: [false],
      useClaimantName: [false],
      addClaimantPI: [false],
      // useAutoClaimReported: [false],
      rbAutoAssignClaimReported: [0],
      autoPopulateDpt: [false],
      canvasDocumentType: [{ shortCode: '', desc: '', id: 0 }],
      defaultTime: [false],
      unitStat: [false],
      brS2FeeTbl: [false],
      useFlWCMaxRate: [false],
      autoFROIACORDFlag: [false],
      // useAutoAdj: [false],
      rbAutoAssignAdj: [0],
      smtpSvr: [''],
      evPrefix: [''],
      fileSizeLimitForOutlook: [0],
      evCaptionLevel: [0],
      evIncludeYearFlag: [false],
      usePSOReportingSys: [false],
      usePSOReportingSysActivationCode: [''],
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
      taskManagerDiary: [false],
      // taskManagerEmail: [false],
      taskManagerEmailFlag: [],
      taskMgrJobFiles: [false],
      tmEmailNotification: [0], //doubt
      // lstEmailUsers: [''],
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
      claimantLength: [0], //doubt
      denDiaries: [0], //doubt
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
      hdAction: [''],//doubt
      freezeExistingNotes: [false],
      enhanceNotesPrintOrder1: [false],
      enhanceNotesPrintOrder2: [0],
      enhanceNotesPrintOrder3: [0],
      enhNoteTime: [0],
      odgrtwapiurl: [''],
      odgrtwAuthToken: [''],
      odgrcenable: [false],
      odgrcenableActivationCode: [''],
      txtDaysnHours: [0],
      enhNoteEditRight: [false],
      enhNotePolicyInClaim: [false],
      allowNotesAtClaimant: [2],
      allowEditingOfEnhNotesPdfReport: [0],
      enhNotesPDFReportEditingPassword: [{ value: false, disabled: true }],
      useGCLOB: [false],
      useGCLobActivationCode: [''],
      useDILOB: [false],
      useDILobActivationCode: [''],
      usePCLOB: [false],
      usePCLobActivationCode: [''],
      useVALOB: [false],
      useVALobActivationCode: [''],
      useWCLOB: [false],
      useWCLobActivationCode: [''],
      useHCLOB: [false],
      useHCLobActivationCode: [''],
      useLCLOB: [false],
      useLCLobActivationCode: [''],
      useCaseMgmt: [false],
      useCaseMgmtActivationCode: [''],
      useIncidentCollection: [0],
      useIncidentCollectionActivationCode: [''],
      useDocumentSearch: [false],
      useDocumentSearchActivationCode: [''],
      useOutlook: [false],
      billingFlag: [false],
      billingFlagActivationCode: [''],
      enableVSS: [false],
      enableClaimActivityLog: [false],
      useScriptEditor: [false],
      useScriptEditorActivationCode: [''],
      useRuleEngine: [false],
      useRuleEngineActivationCode: [''],
      xybionMBREnable: [false],
      xybionMBREnableActivationCode: [false],
      xybionMBRBankAccXyb: [false],
      xybionMBRURL: [''],
      xybionMBRUserName: [''],
      xybionMBRPassword: [''],
      xybionMBRDownloadStatus: [''],
      xybionMBRUploadStatus: [''],
      // useXybionDocumentInterface: [false],
      // xybionDocumentBaseUrl: [''],
      // XybionDocumentUserName: [''],
      // xybionDocumentPassword: [''],
      // xybionDocumentQuery: [''],
      // xybionDocumentRootFolder: [''],
      // XybionThirdPartIdentifier: [''],
      usePolicyInterface: [false],
      useStagingPolicySystem: [false],
      allowPolicySearch: [false],
      noReqFieldsForPolicySearch: [false],
      policySearchCount: [false],
      policyCvgType: [false],
      useCodeMapping: [false],
      // useMultiCurrency: [false], //doubt
      rmxlssEnable: [false], //doubt
      // psoEventTypeCodes: [{ shortId: '', id: 0, desc: '' }], //doubt
      uploadCheckTotal: [false],
      showMediaViewButton: [false],
      openPointPolicy: [false],
      allowAutoLogin: [false],
      enableTPAAccess: [false],
      rmxVPEnable: [false],
      vpapiurl: [''],
      vpAuthToken: [''],
      strataWare: [false],
      // useSingleUserStrataWare: [false],
      doOfacCheck: [false],
      p2Url: [''],
      selectedClaimLink: [''],
      // psoEventId: [0],
      enhancedNotesThreshold: [0],
      useTPA: [''],
      useNMVTISReqFields: [false],
      useCDTIntegration: [false],
      cdtIntegrationURL: [''],
      useQualityMgt: [false],
      // useProgressNoteOutlook: [false],
      odgrtwEnable: [false],
      odgrtwEnableActivationCode: [''],
      odgrcapiurl: [''],
      odgrcauthtoken: [''],
      odgmtGuidelinesEnable: [false],
      odgmtGuidelinesEnableActivationCode: [''],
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
      scopeUrl: [''],
      eventTypeCode: [{ shortCode: '', desc: '', id: 0 }],
      eventStatusCode: [{ shortCode: '', desc: '', id: 0 }],
      departmentCode: [{ shortCode: '', desc: '', id: 0 }],
      createClaim: [false],
      claimLob: [{ shortCode: '', desc: '', id: 0 }],
      policyLobCode: [{ shortCode: '', desc: '', id: 0 }],
      claimTypeCode: [{ shortCode: '', desc: '', id: 0 }],
      claimStatusCode: [false],
      useBrokerBES: [false],
      // baseCurrencyType: [{ id: 0, shortCode: '', desc: '' }],//doubt
      cpUrl: [''], //doubt
      useClaimDelTool: [false],//doubt
      useClaimDelToolActivationCode: [''], //doubt
      // xybionMBRReserveTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      // xybionMBRTransTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      // xybionMBRReserveSubTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      enableCustomHierarchy: [false], //doubt
      claimLinkLevel: [''], //doubt




      cpUserID: [''], //doubt
      cpPass: [''], //doubt
      useDCIReportingFields: [false], //doubt
      usePrgrmType: [false], // doubt
      policyDropDown: [false], //policyDropDown
      claimantProcFlag: [false], // doubt
      oracleCaseIns: [false], //doubt
      claimLetterFlag: [false], //doubt
      useEntityApproval: [false], //doubt
      maxDiscTier: [0],//doubt
      maxDiscounts: [0], // DOUBT
      useTempAccess: [0],//doubt
      useTempAccessActivationCode: [''], //doubt
      privacySettingsText: [false], //doubt
      enableSingleuser: [false], //doubt
      stratawareUserName: [''], //doubt
      stratawareUserID: [0], //doubt
      useEntityRole: [false], //dout
      stratawareConsumerUrl: [''], //doubt
      stratwareServiceUrl: [''], //doubt
      fnolReserve: [false], //doubt
      autoFillDpteid: [{ shortCode: '', desc: '', id: 0 }],
      useToken: [false], // doubt
      useTokenActivationCode: [''], // doubt
      useMedicalManagement: [false], //doubt
      useMedicalManagementActivationCode: [''],
      finHis: [''], //doubt
      p2Login: [''],//doubt
      p2Pass: [''], //doubt
      enableFAS: [false],//doubt
      fileLocationSelection: [''], //doubt
      sharedLocation: [''],// doubt
      fasServer: [''],// doubt
      fasUserId: [0], //doubt
      fasPassword: [0], //doubt
      fasFolder: [''],//do
      incidentEvalDate: [],//doubt
      extendEvaluationMode: [],//doubt
      extendEvaluationModeActivationCode: [],//doubt
      tempAccessCount: [0],//doubt
      tempAccessEval: [],//doubt
      tokenApiHitCount: [0],//doubt
      modeTokenApiHit: [],//doubt
      useProgressNotesUsingOutlook: [false],//doubt
      useProgressNotesUsingOutlookActivationCode: [''],//doubt
      useEntityCleanUp: [false],//doubt
      useEntityCleanUpActivationCode: [''],//doubt
      fasSystem: [false],//doubt
      fasSystemActivationCode: [''], //doubt:[''],
      fasSystemList: [],//doubt
      xybionTPIName: [''], //doubt
      useXybionDocumentSystem: [false],  //doubt
      useXybionDocumentSystemActivationCode: [''],  //doubt
      xybionDocumentUserName: [''],
      xybionDocumentPassword: [''],
      xybionDocumentQuery: [''],
      xybionDocumentBaseUrl: [''],
      xybionDocumentRootFolder: [''],
      xybionThirdPartIdentifier: [''],
      noteTypeForMail: [''],
      useInsuredClaimDept: [false],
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
      useBRS: [false],
      useBRSActivationCode: [''],
      bankAccountList: [],
      claimLobList: [],
      ehnNotesSortOrderList: [],
      finHistoryEvalList: [],
      incidentCollectionList: [],
      jurisInPolicyTrackingList: [],
      orgLevelList: [],
      psoEventIdList: [],
      tmUserIdList: [],
      languageFormatList: [],
      searchExternalPolicyList: [],
      taskManagerEmailList: [],
      tmEmailUsersList: [[{}]],
      // tmUserId: [],
      autoPopulateClaimDateRptList: [],
      autoAssignAdjusterList: [],
      errors: []
    });

    return this.generalsettingForm;
  }

  get notesOptions() {
    return this.noteSortOptionsList;
  }
  set notesOptions(value) {
    this.noteSortOptionsList = value;
  }

  get policySearchOptions() {
    // const policySearchOptions = List<any>([
    //   { label: 'Search External Policies Based on Claim Date', value: 0 },
    //   { label: 'Search External Policies Based on Event Date', value: 1 }]);
    return this.policySearchOptionsList;
  }


  set policySearchOptions(val) {
    // const policySearchOptions = List<any>([
    //   { label: 'Search External Policies Based on Claim Date', value: 0 },
    //   { label: 'Search External Policies Based on Event Date', value: 1 }]);
    this.policySearchOptionsList = val;
  }

  get assignAdjusterOption() {
    // const assignAdjusterOption = List<any>([
    //   { label: 'None', value: 0 },
    //   { label: 'Date/Time Assigned', value: 1 },
    //   { label: 'Work Items', value: 2 }
    // ]);
    return this.assignAdjusterOptionList;
  }

  set assignAdjusterOption(val) {
    // const policySearchOptions = List<any>([
    //   { label: 'Search External Policies Based on Claim Date', value: 0 },
    //   { label: 'Search External Policies Based on Event Date', value: 1 }]);
    this.assignAdjusterOptionList = val;
  }
  get AutoPopulateClaimDateRptOption() {
    //  this.autoPoulateOptions = List<any>([
    //   { label: 'None', value: 0 },
    //   { label: 'Populate Claim Date Reported with Date of Claim', value: 2 },
    //   { label: 'Populate Claim Date Reported with Date of System', value: 3 }
    // ]);
    return this.autoPoulateOptions;
  }
  set AutoPopulateClaimDateRptOption(val: List<any>) {
    this.autoPoulateOptions = val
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
      { name: 'claimdeletion', title: 'Claim Deletion Tool Settings' },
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

  getxybionOptionList() {
    const xybionBankOptions = List<any>([{ label: 'ew', value: 5 }, { label: 'ICIC', value: 3 },
    { label: 'MKEFTBankAcc', value: 4 },
    { label: 'new bank Dec19', value: 7 },
    { label: 'yer', value: 6 }])
    return xybionBankOptions;
  }

  get licenceOptions() {
    // const licenceOptions = List<any>(
    //   [{ label: 'Off', value: 0 }, { label: 'Evaluation', value: -1 }, { label: 'Licence', value: -2 }]);
    return this.licenceOptionsList;
  }
  set licenceOptions(val) {
    // const licenceOptions = List<any>(
    //   [{ label: 'Off', value: 0 }, { label: 'Evaluation', value: -1 }, { label: 'Licence', value: -2 }]);
    this.licenceOptionsList = val;
  }

  get orghLevelOptions() {
    // return [
    //   { label: 'None', value: 0 },
    //   { label: 'Client', value: 1005 },
    //   { label: 'Company', value: 1006 },
    //   { label: 'Operation', value: 1007 }, { label: 'Region', value: 1008 },
    //   { label: 'Division', value: 1009 }, { label: 'Location', value: 1010 },
    //   { label: 'Facility', value: 1011 }, { label: 'Department', value: 1012 }];

    return this.orghLevelOptionsList;
  }

  set orghLevelOptions(val) {
    // return [
    //   { label: 'None', value: 0 },
    //   { label: 'Client', value: 1005 },
    //   { label: 'Company', value: 1006 },
    //   { label: 'Operation', value: 1007 }, { label: 'Region', value: 1008 },
    //   { label: 'Division', value: 1009 }, { label: 'Location', value: 1010 },
    //   { label: 'Facility', value: 1011 }, { label: 'Department', value: 1012 }];

    this.orghLevelOptionsList = val;
  }
  get taskEmailNotificationOption() {
    // return [{ label: 'None', value: -1 }, { label: 'For tasks executed with error', value: 0 },
    // { label: 'For all Task Status', value: 1 }]
    return this.taskEmailNotificationOptionList;
  }
  set taskEmailNotificationOption(val) {
    // return [{ label: 'None', value: -1 }, { label: 'For tasks executed with error', value: 0 },
    // { label: 'For all Task Status', value: 1 }]
    this.taskEmailNotificationOptionList = val;
  }

  setFormBuilder(value) {
    this.generalsettingForm.setValue(value);
  }

  getSettings(): Observable<any> {
    const _request: IRequest = {
      url: '/GeneralSystemParameter/',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: '/resource/pages/' + utilitiesResourcePageId,
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  save(setting): Observable<any> {
    const _request: IRequest = {
      url: '/GeneralSystemParameter/',
      methodtype: EMethod.POST,
      body: setting
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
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
