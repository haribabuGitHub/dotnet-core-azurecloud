import { MatTabGroup } from '@angular/material';
import { MessageService } from './../../message.service';
import { List } from 'immutable';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import {
  ResourceRequestService,
  IRequest, EMethod, ConfigurationsetupService,
  baseCodesPath, baseResourcePath, baseGridStatePath
} from 'dxc-claims-lib';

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
  claimsForm: FormGroup;

  private autoPoulateOptions: List<any> = List<any>();
  private noteSortOptionsList = List<any>();
  private taskEmailNotificationOptionList = List<any>();
  private policySearchOptionsList = List<any>();
  private assignAdjusterOptionList = List<any>();
  private claimLobListOptionList = List<any>();
  private fasFileLocationOptionList = List<any>();
  private fasSystemOptionList = List<any>();
  private jurisInPolicyTrackingList = List<any>();
  private licenceOptionsList = List<any>();
  private orghLevelOptionsList = List<any>();
  private finHistoryEvalList = List<any>();
  private bankAccountOptionList = List<any>();
  private claimDeletionUsers = List<any>();
  private enhancedNotesThresholdOpt: List<any> = List<any>();
  private docAttachNotificationListOption = List<any>();
  private notifyAdjusterListOption = List<any>();

  constructor(private _reqResource: ResourceRequestService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private fb: FormBuilder) { }
  createFormBuilder() {
    this.claimsForm = this.fb.group({
      rowId: ['0'],
      editLevel: [''],
      hierarchyLevelValues: [''],
      autoSelectPolicy: [false, Validators.required],
      defaultDept: [false],
      addAdjAsPI: [false],
      useClaimantName: [false],
      addClaimantPI: [false],
      // selectedUserss: [''],
      // useAutoClaimReported: [false],
      rbAutoAssignClaimReported: [0],
      autoPopulateDpt: [false],
      canvasDocumentType: [[{ shortCode: '', desc: '', id: 0 }]],
      defaultTime: [false],
      unitStat: [false],
      brS2FeeTbl: [false],
      useFlWCMaxRate: [false],
      autoFROIACORDFlag: [false],
      // useAutoAdj: [false],
      rbAutoAssignAdj: [0],
      smtpSvr: ['fsff'],
      docAttachEmailSubjectFormat: [{ value: '', disabled: true }, Validators.required],
      docAttachEmailBodyFormat: [''],
      evPrefix: [''],
      fileSizeLimitForOutlook: [0],
      evCaptionLevel: [0],
      evIncludeYearFlag: [false],
      usePSOReportingSys: [false],
      usePSOReportingSysActivationCode: [''],
      psoEventTypes: [[{ shortCode: '', desc: '', id: 0 }]],
      searchCodeDescription: [false],
      typeaheadLengthEnitity: [0],
      typeaheadLengthOthers: [0],
      autoNumberVeh: [false],
      physicianSearchFlag: [false],
      orgTimeZoneLevel: [0],
      autoNumPin: [false],
      useMultipleAddresses: [false],
      addModifyAddress: [{ value: false, disabled: false }],
      mulBodyInjIllMapping: [false],
      filterEntityByDate: [false],
      useTnEActivationCode: [''],
      codeList: [{ value: 10, disabled: false }],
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
      wcEmployeeNumPrefix: [''],
      autoNumBankEmp: [false],
      fasFileLocationList: [],
      excludeHolidays: [false],
      allowEditWCEmp: [false],
      ignoreSSNChecking: [false],
      shift1Name: [''],
      shift1Start: [''],
      shift1End: [''],
      shift2Name: [''],
      shift2Start: [''],
      shift2End: [''],
      shift3Name: [''],
      shift3Start: [''],
      shift3End: [''],
      taskManagerDiary: [false],
      // taskManagerEmail: [false],
      taskManagerEmailFlag: [false],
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
      currentDateForDiaries: [false],
      claimantLength: ['0'], //doubt
      denDiaries: [false], //doubt
      adjAssignAutoDiaryClm: [false],
      notifyAssignerOfCompletion: [{ value: false, disabled: true }],
      restrictRequiredDiary: [false],
      dateStampText: [false],
      freezeFreeText: [false],
      allowEditDateStamp: [false],
      freezEventDesc: [false],
      dateEventDesc: [false],
      freezLocDesc: [false],
      useLegacyComments: [false],
      freezeSuppFreeText: [false],
      freezePayOrderFreeText: [false],
      dateStampHTMLText: [false],
      memoHeight: [0],
      allowEditDateAdjuster: [false],
      // hdAction: [''],//doubt
      freezeExistingNotes: [false],
      // includeCollectioninCoverage: [false],
      enhanceNotesPrintOrder1: [0],
      enhanceNotesPrintOrder2: [0],
      enhanceNotesPrintOrder3: [0],
      enhNoteTime: [0],
      odgrtwapiurl: [{ value: '', disabled: true }, Validators.required],
      odgrtwAuthToken: [{ value: '', disabled: true }, Validators.required],
      odgrcenable: [false],
      odgrcenableActivationCode: [''],
      odgInterfaceName: [''],
      txtDaysnHours: [{ value: 0, disabled: true }],
      enhNoteEditRight: [false],
      enhNotePolicyInClaim: [false],
      allowNotesAtClaimant: [false],
      allowEditingOfEnhNotesPdfReport: [false],
      enhNotesPDFReportEditingPassword: [{ value: '', disabled: false }],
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
      useDataCollectionTemplates: [false],
      useDataCollectionTemplatesActivationCode: [''],
      usePaperVisionInterface: [0],
      usePaperVisionInterfaceActivationCode: [''],
      useMediaViewInterface: [0],
      useMediaViewInterfaceActivationCode: [''],
      useDocumentSearch: [false],
      useDocumentSearchActivationCode: [''],
      elasticSearchFileReIndexLimit: [{ value: 0, disabled: true }, Validators.required],
      elasticSearchURL: [{ value: '', disabled: true }, Validators.required],
      elasticSearchUser: [{ value: '', disabled: true }],
      elasticSearchPWD: [{ value: '', disabled: true }],
      elasticIndexName: [{ value: '', disabled: true }, Validators.required],
      elasticSearchLimit: [{ value: 0, disabled: true }, Validators.required],
      elasticSearchAPI: [{ value: '', disabled: true }, Validators.required],
      elasticSearchFileSize: [{ value: 0, disabled: true }, Validators.required],
      elasticSearchAllowOCR: [{ value: false, disabled: true }],
      elasticSearchTikaOCRUrl: [{ value: '', disabled: true }, Validators.required],
      elasticSearchTikaNonOCRUrl: [{ value: '', disabled: true }, Validators.required],
      elasticSearchFileUpdateLimit: [{ value: 0, disabled: true }, Validators.required],
      useOutlook: [false],
      billingFlag: [{ value: false, disabled: true }],
      // billingFlagActivationCode: [''],
      enableVSS: [false],
      enableClaimActivityLog: [false],
      useScriptEditor: [false],
      useScriptEditorActivationCode: [''],
      useClientProgram: [false],
      useClientProgramActivationCode: [''],
      useRuleEngine: [false],
      useRuleEngineActivationCode: [''],
      xybionMBREnable: [false],
      xybionMBREnableActivationCode: [''],
      xybionMBRBankAccXyb: [{ value: 10, disabled: true }, Validators.required],
      xybionMBRURL: [{ value: '', disabled: true }, Validators.required],
      xybionMBRUserName: [{ value: '', disabled: true }, Validators.required],
      xybionMBRPassword: [{ value: '', disabled: true }, Validators.required],
      xybionMBRDownloadStatus: [{ value: '', disabled: true }, Validators.required],
      xybionMBRUploadStatus: [{ value: '', disabled: true }, Validators.required],
      // useXybionDocumentInterface: [false],
      xybionDocumentBaseUrl: [{ value: '', disabled: true }, Validators.required],
      //XybionDocumentUserName: [''],
      xybionDocumentPassword: [{ value: '', disabled: true }, Validators.required],
      xybionDocumentQuery: [{ value: '', disabled: true }, Validators.required],
      xybionDocumentRootFolder: [{ value: '', disabled: true }, Validators.required],
      // XybionThirdPartIdentifier: [''],
      usePolicyInterface: [false],
      useStagingPolicySystem: [false],
      allowPolicySearch: [false],
      noReqFieldsForPolicySearch: [false],
      policySearchCount: [0],
      searchExternalPolicy: [0],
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
      vpapiurl: [{ value: '', disabled: true }, Validators.required],
      vpAuthToken: [{ value: '', disabled: true }, Validators.required],
      strataWare: [false],
      // useSingleUserStrataWare: [false],
      doOfacCheck: [false],
      p2Url: [''],
      changePayeeName: [false],
      selectedClaimLink: [''],
      // psoEventId: [0],
      enhancedNotesThreshold: [0],
      useTPA: [false],
      useNMVTISReqFields: [false],
      useCDTIntegration: [false],
      cdtIntegrationURL: [{ value: '', disabled: true }, Validators.required],
      useQualityMgt: [false],
      // useProgressNoteOutlook: [false],
      // odgInterfaceName:[''],
      odgrtwEnable: [false],
      odgrtwEnableActivationCode: [''],
      odgrcapiurl: [{ value: '', disabled: true }, Validators.required],
      odgrcauthtoken: [{ value: '', disabled: true }, Validators.required],
      odgRiskScoreEnable: [false],
      odgRiskScoreEnableActivationCode: [''],
      odgrmturl: [{ value: '', disabled: true }, Validators.required],
      odgmtUserName: [{ value: '', disabled: true }, Validators.required],
      odgmtPwd: [{ value: '', disabled: true }, Validators.required],
      useDigital360: [false],
      digital360Url: [{ value: '', disabled: true }, Validators.required],
      digital360UserId: [{ value: '', disabled: true }, Validators.required],
      digital360Password: [{ value: '', disabled: true }, Validators.required],
      digital360OrganizationId: [{ value: '', disabled: true }, Validators.required],
      digital360TemplateId: [{ value: '', disabled: true }, Validators.required],
      eventTypeCode360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      eventStatusCode360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      departmentCode360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      policyLobCodeGC360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      claimTypeCodeGC360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      policyLobCodeVA360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      claimTypeCodeVA360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      claimStatusCode360: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      useScope: [false],
      scopeUrl: [{ value: '', disabled: true }, Validators.required],
      eventTypeCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      eventStatusCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      departmentCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      createClaim: [false],
      claimLob: [{ value: 0, disabled: true }, Validators.required],
      policyLobCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      claimTypeCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      claimStatusCode: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      useBrokerBES: [false],
      // baseCurrencyType: [{ id: 0, shortCode: '', desc: '' }],//doubt
      useClaimDelTool: [false],//doubt
      useClaimDelToolActivationCode: [''], //doubt
      // xybionMBRReserveTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      // xybionMBRTransTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      // xybionMBRReserveSubTypeCodeXyb: [{ id: 0, shortCode: '', desc: '' }], //doubt
      enableCustomHierarchy: [false], //doubt
      claimLinkLevel: [0], //doubt
      cpUrl: [{ value: '', disabled: true }],
      cpUserID: [{ value: '', disabled: true }],
      cpPass: [{ value: '', disabled: true }],
      useDCIReportingFields: [false], //doubt
      // usePrgrmType: [false], // doubt
      claimantProcFlag: [false], // doubt
      oracleCaseIns: [false], //doubt
      claimLetterFlag: [false],
      // useEntityApproval: [false],
      maxDiscTier: [0],
      maxDiscounts: [0],
      useTempAccess: [0],
      useTempAccessActivationCode: [''], //doubt
      privacySettingsText: [''], //doubt
      enableSingleuser: [{ value: false, disabled: true }],
      stratawareUserName: [[{}]],
      stratawareUserID: [0],
      docAttachNotficationDefaultUserName: [[{}]],
      docAttachNotficationDefaultUser: [0],
      useEntityRole: [false],
      stratawareConsumerUrl: [''],
      stratwareServiceUrl: [''],

      //execSummaryinOfflineMode: [false],
      //fasLocationFileList: [],
      //execSummaryNotesThreshold: [0],
      //execSummarySplitThreshold: [0],
      // fnolReserve: [false],
      autoFillDpteid: [{ value: { shortCode: '', desc: '', id: 0 } }, Validators.required],
      useToken: [0], // doubt
      useTokenActivationCode: [''], // doubt
      isEmailIdInToken: [false],
      tokenApiHit: [0],
      tokenApiHitCount: [''],
      useMedicalManagement: [false], //doubt
      useMedicalManagementActivationCode: [''],
      // useMediaViewInterface: [false],
      // useMediaViewInterfaceActivationCode: [''],
      finHis: [0],
      documentAttachNotificationOption: [0],
      notifyAdjuterOption: [0],
      isMulticurrency: [0],
      isEnhancedPolicy: [0],
      p2Login: [''],//doubt
      p2Pass: [''], //doubt
      enableFAS: [false],
      fileLocationSelection: [''],
      sharedLocation: [''],// doubt
      fasServer: [''],// doubt
      fasUserId: [''], //doubt
      fasPassword: [''], //doubt
      fasFolder: [''],//do
      incidentEvalDate: [],//doubt
      extendEvaluationMode: [60],//doubt
      extendEvaluationModeActivationCode: [],//doubt
      tempAccessCount: [''],//doubt
      tempAccessEval: [],//doubt
      modeTokenApiHit: [],//doubt
      useProgressNotesUsingOutlook: [false],//doubt
      useProgressNotesUsingOutlookActivationCode: [''],//doubt
      useDraftNotes: [false],
      useEntityCleanUp: [false],//doubt
      useEntityCleanUpActivationCode: [''],//doubt
      fasSystem: [0],
      fasSystemActivationCode: [''],
      fasSystemList: [],//doubt
      xybionTPIName: [{ value: '', disabled: true }, Validators.required], //doubt
      useXybionDocumentSystem: [false],  //doubt
      useXybionDocumentSystemActivationCode: [''],  //doubt
      xybionDocumentUserName: [{ value: '', disabled: true }, Validators.required],

      usePremonition: [false],  //doubt
      useCountyOfOriginforPrem: [false],  //doubt
      premonitionAppURL: [{ value: '', disabled: true }, Validators.required],//doubt
      premonitionTPInd: [{ value: '', disabled: true }, Validators.required],

      xybioncommonUser: [false],  //doubt
      xybionSSORedirect: [false],  //doubt

      amaliEnable: [false],
      amaliClaimUrl: [{ value: '', disabled: true }, Validators.required],
      amaliTokenUrl: [{ value: '', disabled: true }, Validators.required],
      amaliUserName: [{ value: '', disabled: true }, Validators.required],
      amaliPassword: [{ value: '', disabled: true }, Validators.required],
      amaliBankAcc: [{ value: 0, disabled: true }, Validators.required],
      amaliReserveType: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      amaliTransType: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      amaliReserveSubType: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }],
      xybionThirdPartIdentifier: [{ value: '', disabled: true }, Validators.required],
      noteTypeForMail: [{ value: { shortCode: '', desc: '', id: 0 }, disabled: true }, Validators.required],
      useInsuredClaimDept: [false],
      useSSO: [false],
      useSSOActivationCode: [''],
      useImgRight: [false],
      useImgRightWebService: [false],
      multipleInsurer: [false],
      multipleReInsurer: [{ value: false, disabled: false }],
      usePolicyLOBFilter: [false],
      showJurisdiction: [false],
      state: [0],
      useTnE: [false],
      bankAccount: [0],
      rateOrgLvl: [0],
      useAllTransTypes: [false],
      useCLUEReportingFields: [false],
      useBRS: [{ value: false, disabled: true }],
      useBRSActivationCode: [''],
      bankAccountList: [],
      claimLobList: [],
      ehnNotesSortOrderList: [],
      finHistoryEvalList: [],
      incidentCollectionList: [],
      jurisInPolicyTrackingList: [],
      orgLevelList: [],
      // psoEventIdList: [],
      // tmUserIdList: [],
      languageFormatList: [],
      searchExternalPolicyList: [],
      taskManagerEmailList: [],
      tmEmailUsersList: [[{}]],
      // tmUserId: [],
      autoPopulateClaimDateRptList: [],
      autoAssignAdjusterList: [],
      errors: [],
      _options: [],
      isFinancialkeyPolicyType: [false],
      isOracleDataBase: [false],
      enhancedNotesThresholdList: [],
      rbAttachNotesToClaimAndEmail: [0],
      tpaCodeList: [[]],
      docAttachNotificationListOption: [],
      notifyAdjusterListOption: []
    });

    return this.claimsForm;
  }

  get notesOptions() {
    return this.noteSortOptionsList;
  }
  set notesOptions(value) {
    this.noteSortOptionsList = value;
  }

  get policySearchOptions() {
    return this.policySearchOptionsList;
  }


  set policySearchOptions(val) {
    this.policySearchOptionsList = val;
  }

  get assignAdjusterOption() {
    return this.assignAdjusterOptionList;
  }

  set assignAdjusterOption(val) {
    this.assignAdjusterOptionList = val;
  }

  get claimLobListOption() {

    return this.claimLobListOptionList;
  }

  set claimLobListOption(val) {
    this.claimLobListOptionList = val;
  }

  get fasSystemOption() {
    return this.fasSystemOptionList;
  }

  set fasSystemOption(val) {
    this.fasSystemOptionList = val;
  }

  get fasFileLocationOption() {
    return this.fasFileLocationOptionList;
  }

  set fasFileLocationOption(val) {
    this.fasFileLocationOptionList = val;
  }

  get bankAccountOption() {
    return this.bankAccountOptionList;
  }

  set bankAccountOption(val) {
    this.bankAccountOptionList = val;
  }


  get jurisInPolicyTrackingOption() {
    return this.jurisInPolicyTrackingList;
  }

  set jurisInPolicyTrackingOption(val) {
    this.jurisInPolicyTrackingList = val;
  }
  get TreeRequestURL() {
    const TreeRequestURL = 'organisationhierarchy';
    return TreeRequestURL;
  }

  get CodeGridRequestURL() {
    const CodeGridRequestURL = baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE');
    return CodeGridRequestURL;
  }

  get ResourceRequestURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get BaseGridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  get AutoPopulateClaimDateRptOption() {
    return this.autoPoulateOptions;
  }
  set AutoPopulateClaimDateRptOption(val: List<any>) {
    this.autoPoulateOptions = val;
  }

  get ClaimDeletionToolUsers() {
    return this.claimDeletionUsers;
  }
  set ClaimDeletionToolUsers(val: List<any>) {
    this.claimDeletionUsers = val;
  }

  get EnhancedNotesThresholdOption() {
    return this.enhancedNotesThresholdOpt;
  }
  set EnhancedNotesThresholdOption(val: List<any>) {
    this.enhancedNotesThresholdOpt = val;
  }

  getsystemSectionList(resource) {
    const systemSectionList = List<any>([
      { name: 'claimsetting', title: resource.claimsetting.description },
      { name: 'generaldocumentsettingmodule', title: resource.documentsettingmodule.description },
      { name: 'emailsetting', title: resource.emailsetting.description },
      { name: 'eventsetting', title: resource.eventsetting.description },
      { name: 'generalsetting', title: resource.generalsetting.description },
      { name: 'maintenancesetting', title: resource.maintenancesetting.description },
      { name: 'securitysetting', title: resource.securitysetting.description },
      { name: 'policysection', title: resource.policysection.description },
      { name: 'pagelimit', title: resource.pagelimit.description },
      { name: 'taskmanagersetting', title: resource.taskmanagersetting.description },
      { name: 'tpaimportsetting', title: resource.lblTPAImport.description }
    ]);
    return systemSectionList;
  }

  getemployeeSectionList(resource) {
    const employeeSectionList = List<any>([
      { name: 'empgeneralsetting', title: resource.empgeneralsetting.description },
      { name: 'empworkshift', title: resource.empworkshift.description },
      { name: 'empworksdays', title: resource.empworksdays.description }]);
    return employeeSectionList;
  }

  getclaimModuleSectionList(resource) {
    const assureClaimModuleSectionList = List<any>([
      { name: 'brsmodule', title: resource.brsmodule.description },
      { name: 'activitylogmodule', title: resource.activitylogmodule.description },
      { name: 'billingmodule', title: resource.billingmodule.description },
      { name: 'casemgt', title: resource.casemgtsection.description },
      { name: 'papervision', title: resource.papervision.description },
      { name: 'mediainterface', title: resource.mediainterface.description },
      { name: 'claimdeletion', title: resource.claimdeletion.description },
      { name: 'claimdesktop', title: resource.claimdesktop.description },
      { name: 'cluereportingmodule', title: resource.cluereportingmodule.description },
      { name: 'datacollectionsetting', title: resource.datacollectionsetting.description },
      { name: 'documentsettingmodule', title: resource.documentsearchsettingmodule.description },
      { name: 'entitycleanuputility', title: resource.entitycleanuputility.description },
      { name: 'evaluationmode', title: resource.evaluationmode.description },
      { name: 'fraudanalytics', title: resource.fraudanalytics.description },
      { name: 'lobsettingmodule', title: resource.lobsettingmodule.description },
      { name: 'medicalmgtmodule', title: resource.medicalmgtmodule.description },
      { name: 'ofacmodule', title: resource.ofacmodule.description },
      { name: 'polciyinterfcemodule', title: resource.polciyinterfcemodule.description },
      { name: 'ruleenginemodule', title: resource.ruleenginemodule.description },
      { name: 'scripteditormodule', title: resource.scripteditormodule.description },
      { name: 'tempaccessmodule', title: resource.tempaccessmodule.description },
      { name: 'timeexpensemodule', title: resource.lblTnEModule.description },
      { name: 'tokenaccessmodule', title: resource.tokenaccessmodule.description },
      { name: 'vssmodule', title: resource.vssmodule.description },
      { name: 'clientprogrammodule', title: resource.clientprogrammodule.description }
    ]);
    return assureClaimModuleSectionList;
  }

  getdDiaryTextSectionList(resource) {
    const diaryTextSectionList = List<any>([
      { name: 'adjtextsetting', title: resource.adjtextsetting.description },
      { name: 'diarySetting', title: resource.diarySetting.description },
      { name: 'freetextSetting', title: resource.freetextSetting.description },
      { name: 'noteSetting', title: resource.noteSetting.description }]);
    return diaryTextSectionList;
  }


  getThidPartySectionList(resource) {
    const thirdPartySectionList = List<any>([
      { name: 'digital360module', title: resource.digital360module.description },
      { name: 'amalimodule', title: resource.amalimodule.description },
      { name: 'odgmodule', title: resource.odgmodule.description },
      { name: 'scopemodule', title: resource.scopemodule.description },
      { name: 'stratawaremodule', title: resource.stratawaremodule.description },
      { name: 'viewpostmodule', title: resource.viewpostmodule.description },
      { name: 'xybionsettingmodule', title: resource.xybionsettingmodule.description },
      { name: 'premonitionsettingmodule', title: resource.premonitionsettingmodule.description },
    ]);
    return thirdPartySectionList;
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
    return this.orghLevelOptionsList;
  }

  set orghLevelOptions(val) {
    this.orghLevelOptionsList = val;
  }
  get taskEmailNotificationOption() {
    return this.taskEmailNotificationOptionList;
  }
  set taskEmailNotificationOption(val) {
    this.taskEmailNotificationOptionList = val;
  }
  get finHistoryEvalListOption() {
    return this.finHistoryEvalList;
  }
  set finHistoryEvalListOption(val) {
    this.finHistoryEvalList = val;
  }

  get docAttachNotificationOptionList() {
    return this.docAttachNotificationListOption;
  }
  set docAttachNotificationOptionList(val) {
    this.docAttachNotificationListOption = val;
  }

  get notifyAdjusterOptionList() {
    return this.notifyAdjusterListOption;
  }
  set notifyAdjusterOptionList(val) {
    this.notifyAdjusterListOption = val;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }

  getSettings(): Observable<any> {
    const _request: IRequest = {
      url: 'GeneralSystemParameter/',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getClaimDeletionUsers(): Observable<any> {
    const _request: IRequest = {
      url: 'GeneralSystemParameter/claimdeletionusers/',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  saveClaimDeletionUsers(selectedUsers): Observable<any> {
    const _request: IRequest = {
      url: 'GeneralSystemParameter/claimdeletionusers/',
      methodtype: EMethod.POST,
      body: selectedUsers
    };
    return this._reqResource.utilityResource(_request);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', utilitiesResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  save(setting, action): Observable<any> {
    let request: IRequest = {
      url: 'GeneralSystemParameter/',
      methodtype: EMethod.POST,
      body: setting
    };
    if (action && action.href && action.href !== '') {
      request.url = action.href;
      request.methodtype = EMethod[action.method as string];
    }


    return this._reqResource.utilityResource(request, true);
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

  getEntityPath(href: string): string {
    return this._reqResource.createEnitiyPath(href);
  }

  CalculateEnhNotesTime(formgroup: FormGroup) {
    let daysduration = '';
    if (formgroup.get('enhNoteTime').value != null && formgroup.get('txtDaysnHours').value != null) {

      if (formgroup.get('enhNoteTime').value >= 24) {
        let noOfDays = Math.floor(formgroup.get('enhNoteTime').value / 24);
        let noOfHours = Math.floor(formgroup.get('enhNoteTime').value % 24);

        let daysduration = noOfDays + " day" + (noOfDays > 1 ? "s" : " ") + (noOfHours > 0 ? (" " + noOfHours + " hour" + (noOfHours > 1 ? "s" : " ")) : " ");
        formgroup.get('txtDaysnHours').setValue(daysduration);

      } else {
        let daysduration = formgroup.get('enhNoteTime').value + " hour" + (formgroup.get('enhNoteTime').value > 1 ? "s" : " ");
        formgroup.get('txtDaysnHours').setValue(daysduration);
      }
    }
  }

  validateform(formgroup: FormGroup, resources: any,
    tabGroup?: MatTabGroup): Object {
    let isValidFormObj = { isValidForm: true, currentSelection: {} };
    if (formgroup.controls.autoPopulateDpt.value && formgroup.controls.autoFillDpteid.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('autoFillDpteid', tabGroup, resources);
      this.messageService.Error(resources.msgSelectDeptForAutoPopulation.description, '', 'autoFillDpteid');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.tmEmailNotification.value > 0 && formgroup.controls.tmEmailUsersList.value.length == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('tmEmailUsersList', tabGroup, resources);
      this.messageService.Error(resources.msgselectUserFormailNotification.description, '', 'tmEmailUsersList');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useProgressNotesUsingOutlook.value && (formgroup.controls.noteTypeForMail.value.id == undefined || formgroup.controls.noteTypeForMail.value.id <= 0)) {
      isValidFormObj.currentSelection = this.tabSectionFocus('noteTypeForMail', tabGroup, resources);
      this.messageService.Error(resources.msgnoteTypeForMail.description, '', 'noteTypeForMail');
      isValidFormObj.isValidForm = false;
    }

    //digital360
    if (formgroup.controls.useDigital360.value && formgroup.controls.eventTypeCode360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('eventTypeCode360', tabGroup, resources);
      this.messageService.Error(resources.selecteventTypeCode360.description, '', 'eventTypeCode360');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useDigital360.value && formgroup.controls.eventStatusCode360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('eventStatusCode360', tabGroup, resources);
      this.messageService.Error(resources.selecteventStatusCode360.description, 'eventStatusCode360');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.useDigital360.value && formgroup.controls.departmentCode360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('departmentCode360', tabGroup, resources);
      this.messageService.Error(resources.selectdepartmentCode360.description, '', 'departmentCode360');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useDigital360.value && formgroup.controls.policyLobCodeGC360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('policyLobCodeGC360', tabGroup, resources);
      this.messageService.Error(resources.selectpolicyLobCodeGC360.description, '', 'policyLobCodeGC360');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useDigital360.value && formgroup.controls.claimTypeCodeGC360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimTypeCodeGC360', tabGroup, resources);
      this.messageService.Error(resources.selectclaimTypeCodeGC360.description, '', 'claimTypeCodeGC360');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useDigital360.value && formgroup.controls.policyLobCodeVA360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('policyLobCodeVA360', tabGroup, resources);
      this.messageService.Error(resources.selectpolicyLobCodeVA360.description, '', 'policyLobCodeVA360');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.useDigital360.value && formgroup.controls.claimTypeCodeVA360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimTypeCodeVA360', tabGroup, resources);
      this.messageService.Error(resources.selectclaimTypeCodeVA360.description, '', 'claimTypeCodeVA360');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useDigital360.value && formgroup.controls.claimStatusCode360.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimStatusCode360', tabGroup, resources);
      this.messageService.Error(resources.selectclaimStatusCode360.description, '', 'claimStatusCode360');
      isValidFormObj.isValidForm = false;
    }

    if (!formgroup.controls.useDigital360.value) {
      formgroup.controls.digital360Url.setValue('');
      formgroup.controls.digital360UserId.setValue('');
      formgroup.controls.digital360Password.setValue('');
      formgroup.controls.digital360OrganizationId.setValue('');
      formgroup.controls.digital360TemplateId.setValue('');
      formgroup.controls.eventTypeCode360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.eventStatusCode360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.departmentCode360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.policyLobCodeGC360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimTypeCodeGC360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.policyLobCodeVA360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimTypeCodeVA360.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimStatusCode360.setValue({ id: 0, shortCode: '', desc: '' });
    }

    if (!formgroup.controls.odgrtwEnable.value) {
      formgroup.controls.odgrmturl.setValue('');
      formgroup.controls.odgmtUserName.setValue('');
      formgroup.controls.odgmtPwd.setValue('');
    }
    if (!formgroup.controls.odgrtwEnable.value &&
      !formgroup.controls.odgRiskScoreEnable.value) {
      formgroup.controls.odgrtwapiurl.setValue('');
      formgroup.controls.odgrtwAuthToken.setValue('');
    }

    if (!formgroup.controls.odgrcenable.value) {
      formgroup.controls.odgrcapiurl.setValue('');
      formgroup.controls.odgrcauthtoken.setValue('');
    }


    if (formgroup.controls.useScope.value && formgroup.controls.eventTypeCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('eventTypeCode', tabGroup, resources);
      this.messageService.Error(resources.selecteventTypeCode.description, '', 'eventTypeCode');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.useScope.value && formgroup.controls.eventStatusCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('eventStatusCode', tabGroup, resources);
      this.messageService.Error(resources.selecteventStatusCode.description, '', 'eventStatusCode');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.useScope.value && formgroup.controls.departmentCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('departmentCode', tabGroup, resources);
      this.messageService.Error(resources.selectdepartmentCode.description, '', 'departmentCode');
      isValidFormObj.isValidForm = false;
    }

    if (!formgroup.controls.useProgressNotesUsingOutlook.value) {

      formgroup.controls.noteTypeForMail.setValue({ id: 0, shortCode: '', desc: '' });
    }

    if (!formgroup.controls.useScope.value) {
      formgroup.controls.scopeUrl.setValue('');
      formgroup.controls.eventTypeCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.eventStatusCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.departmentCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.createClaim.setValue(false);
      formgroup.controls.claimLob.setValue(0);
      formgroup.controls.policyLobCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimTypeCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimStatusCode.setValue({ id: 0, shortCode: '', desc: '' });
    }

    if (!formgroup.controls.claimLob.value) {
      formgroup.controls.policyLobCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimTypeCode.setValue({ id: 0, shortCode: '', desc: '' });
      formgroup.controls.claimStatusCode.setValue({ id: 0, shortCode: '', desc: '' });
    }

    if (!formgroup.controls.rmxVPEnable.value) {
      formgroup.controls.vpapiurl.setValue('');
      formgroup.controls.vpAuthToken.setValue('');
    }

    if (formgroup.controls.createClaim.value && formgroup.controls.claimLob.value == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimLob', tabGroup, resources);
      this.messageService.Error(resources.selectclaimLob.description, '','claimLob');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.createClaim.value && formgroup.controls.policyLobCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('policyLobCode', tabGroup, resources);
      this.messageService.Error(resources.selectpolicyLobCode.description,'', 'policyLobCode');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.createClaim.value && formgroup.controls.claimTypeCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimTypeCode', tabGroup, resources);
      this.messageService.Error(resources.selectclaimTypeCode.description, '', 'claimTypeCode');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.createClaim.value && formgroup.controls.claimStatusCode.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('claimStatusCode', tabGroup, resources);
      this.messageService.Error(resources.selectclaimStatusCode.description, '', 'claimStatusCode');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliClaimUrl.value === '') {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliClaimUrl', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliClaimUrl');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliTokenUrl.value === '') {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliTokenUrl', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliTokenUrl');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliUserName.value === '') {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliUserName', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliUserName');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliPassword.value === '') {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliPassword', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliPassword');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliBankAcc.value <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliBankAcc', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliBankAcc');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliReserveType.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliReserveType', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliReserveType');
      isValidFormObj.isValidForm = false;
    }
    if (formgroup.controls.amaliEnable.value && formgroup.controls.amaliTransType.value.id <= 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('amaliTransType', tabGroup, resources);
      this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX, '', 'amaliTransType');
      isValidFormObj.isValidForm = false;
    }

    return isValidFormObj;
  }

  tabSectionFocus = (key: string, tabGroup: MatTabGroup, resources: any) => {
    let selectedSectionName = '';
    let selectedSectionNameObj;
    switch (key) {
      case 'docAttachEmailSubjectFormat':
        tabGroup.selectedIndex = 2;
        selectedSectionName = 'adjtextsetting';
        selectedSectionNameObj = this.getdDiaryTextSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'elasticSearchFileReIndexLimit':
      case 'elasticSearchURL':
      case 'elasticSearchUser':
      case 'elasticSearchPWD':
      case 'elasticIndexName':
      case 'elasticSearchLimit':
      case 'elasticSearchAPI':
      case 'elasticSearchFileSize':
      case 'elasticSearchTikaOCRUrl':
      case 'elasticSearchTikaNonOCRUrl':
      case 'elasticSearchFileUpdateLimit':
        tabGroup.selectedIndex = 3;
        selectedSectionName = 'documentsettingmodule';
        selectedSectionNameObj = this.getclaimModuleSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'xybionMBRBankAccXyb':
      case 'xybionMBRURL':
      case 'xybionMBRUserName':
      case 'xybionMBRPassword':
      case 'xybionMBRDownloadStatus':
      case 'xybionMBRUploadStatus':
      case 'xybionDocumentBaseUrl':
      case 'xybionDocumentPassword':
      case 'xybionDocumentQuery':
      case 'xybionDocumentRootFolder':
      case 'xybionTPIName':
      case 'xybionDocumentUserName':
      case 'xybionThirdPartIdentifier':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'xybionsettingmodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'vpapiurl':
      case 'vpAuthToken':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'viewpostmodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'cdtIntegrationURL':
        tabGroup.selectedIndex = 3;
        selectedSectionName = 'claimdesktop';
        selectedSectionNameObj = this.getclaimModuleSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'odgrtwapiurl':
      case 'odgrtwAuthToken':
      case 'odgrcapiurl':
      case 'odgrcauthtoken':
      case 'odgrmturl':
      case 'odgmtUserName':
      case 'odgmtPwd':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'odgmodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'digital360Url':
      case 'digital360UserId':
      case 'digital360Password':
      case 'digital360OrganizationId':
      case 'digital360TemplateId':
      case 'eventTypeCode360':
      case 'eventStatusCode360':
      case 'departmentCode360':
      case 'policyLobCodeGC360':
      case 'claimTypeCodeGC360':
      case 'policyLobCodeVA360':
      case 'claimTypeCodeVA360':
      case 'claimStatusCode360':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'digital360module';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'scopeUrl':
      case 'eventTypeCode':
      case 'eventStatusCode':
      case 'departmentCode':
      case 'claimLob':
      case 'policyLobCode':
      case 'claimTypeCode':
      case 'claimStatusCode':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'scopemodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'autoFillDpteid':
        tabGroup.selectedIndex = 0;
        selectedSectionName = 'claimsetting';
        selectedSectionNameObj = this.getsystemSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'premonitionAppURL':
      case 'premonitionTPInd':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'premonitionsettingmodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) {  return  obj.name === selectedSectionName; });
        break;
      case 'amaliClaimUrl':
      case 'amaliTokenUrl':
      case 'amaliUserName':
      case 'amaliPassword':
      case 'amaliBankAcc':
      case 'amaliReserveType':
      case 'amaliTransType':
      case 'amaliReserveSubType':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'amalimodule';
        selectedSectionNameObj = this.getThidPartySectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'noteTypeForMail':
        tabGroup.selectedIndex = 2;
        selectedSectionName = 'noteSetting';
        selectedSectionNameObj = this.getdDiaryTextSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'tmEmailUsersList':
        tabGroup.selectedIndex = 0;
        selectedSectionName = 'taskmanagersetting';
        selectedSectionNameObj = this.getsystemSectionList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
    }

    return selectedSectionNameObj;
  }

}


function ageRangeValidator(controlName: string): ValidatorFn {
  return (control: AbstractControl): { [key: string]: boolean } | null => {
    if (control.value !== undefined &&
      control.value) {
      return { ageRange: true };
    }
    return null;
  };

}
