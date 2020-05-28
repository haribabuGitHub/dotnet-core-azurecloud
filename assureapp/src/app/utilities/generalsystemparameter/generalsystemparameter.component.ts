import { Component, OnInit } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';

const gridRequest: IRequest = {
  url: '/RiskmasterAPI/codes/list',
  methodtype: EMethod.POST,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
    .set('view', 'user'),
};

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};


@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss']
})
export class GeneralsystemparameterComponent implements OnInit {
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  licenceOptions: List<any>;
  orghLevel: List<any>;
  noteSortOptions: List<any>;
  xybionBankOptions: List<any>;
  bankOptions: List<any>;
  rateOrgLevel: List<any>;
  selectedSectionName = 'claimsetting';
  constructor(private fb: FormBuilder) { }
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  public generalsettingForm: FormGroup = new FormGroup({
    autoSelectPolicy: new FormControl(1),
    defaultDept: new FormControl(1),
    addAdjAsPI: new FormControl(1),
    useClaimantName: new FormControl(1),
    addClaimantPI: new FormControl(1),
    useAutoClaimReported: new FormControl(1),
    rbAutoAssignClaimReported: new FormControl(1),
    autoPopulateDpt: new FormControl(1),
    canvasDocumentType: new FormControl({ shortCode: '', desc: '', id: 0 }),
    defaultTime: new FormControl(1),
    unitStat: new FormControl(1),
    brS2FeeTbl: new FormControl(1),
    useFlWCMaxRate: new FormControl(1),
    autoFROIACORDFlag: new FormControl(1),
    useAutoAdj: new FormControl(1),
    rbAutoAssignAdj: new FormControl(1),
    smtpSvr: new FormControl(''),
    evPrefix: new FormControl(1),
    fileSizeLimitForOutlook: new FormControl(''),
    evCaptionLevel: new FormControl(1011),
    evIncludeYearFlag: new FormControl(1),
    usePSOReportingSys: new FormControl(1),
    psoEventTypes: new FormControl({ shortCode: '', desc: '', id: 0 }),
    searchCodeDescription: new FormControl(1),
    typeaheadLengthEnitity: new FormControl(12),
    typeaheadLengthOthers: new FormControl(12),
    autoNumberVeh: new FormControl(true),
    physicianSearchFlag: new FormControl(true),
    orgTimeZoneLevel: new FormControl(true),
    autoNumPin: new FormControl(true),
    useMultipleAddresses: new FormControl(true),
    addModifyAddress: new FormControl(true),
    mulBodyInjIllMapping: new FormControl(true),
    statusActive: new FormControl(true),
    codeList: new FormControl(10),
    resultEnhNot: new FormControl(12),
    resultLkpUp: new FormControl(11),
    resultQuickLkpUp: new FormControl(12),
    resultPayeeCheckReview: new FormControl(11),
    docList: new FormControl(12),
    adjusterTransfer: new FormControl(12),
    recentNotesConversation: new FormControl(12),
    paymentHistory: new FormControl(11),
    diaryList: new FormControl(11),
    recentEvents: new FormControl(11),
    recentAttachmentsConversation: new FormControl(11),
    masterBankAcc: new FormControl(''),
    autoNumBankEmp: new FormControl(true),
    excludeHolidays: new FormControl(true),
    allowEditWCEmp: new FormControl(true),
    ignoreSSNChecking: new FormControl(true),
    shift1Name: new FormControl(10),
    shift1Start: new FormControl(12),
    shift1End: new FormControl(11),
    shift2Name: new FormControl(12),
    shift2Start: new FormControl(11),
    shift2End: new FormControl(12),
    shift3Name: new FormControl(11),
    shift3Start: new FormControl(11),
    shift3End: new FormControl(11),
    workSun: new FormControl(true),
    workMon: new FormControl(true),
    workTue: new FormControl(true),
    workWed: new FormControl(true),
    workThu: new FormControl(true),
    workFri: new FormControl(true),
    workSat: new FormControl(true),
    attchDiaryVis: new FormControl(true),
    deleteAllClaimDiaries: new FormControl(true),
    allowDiaryPeek: new FormControl(true),
    diaryOrgLvl: new FormControl(1015),
    autoLaunchDiary: new FormControl(true),
    allowTaskDescriptionFilter: new FormControl(true),
    defAssignedTo: new FormControl(true),
    freezeDiaryCompletionDate: new FormControl(true),
    adjAssignmentAutoDiary: new FormControl(true),
    currentDateForDiaries: new FormControl(1015),
    adjAssignAutoDiaryClm: new FormControl(true),
    notifyAssignerOfCompletion: new FormControl(true),
    restrictRequiredDiary: new FormControl(true),
    dateStampText: new FormControl(true),
    freezeFreeText: new FormControl(true),
    allowEditDateStamp: new FormControl(1015),
    freezEventDesc: new FormControl(true),
    dateEventDesc: new FormControl(true),
    freezLocDesc: new FormControl(true),
    useLegacyComments: new FormControl(true),
    freezeSuppFreeText: new FormControl(true),
    freezePayOrderFreeText: new FormControl(1015),
    dateStampHTMLText: new FormControl(true),
    memoHeight: new FormControl(12),
    allowEditDateAdjuster: new FormControl(true),
    freezeExistingNotes: new FormControl(true),
    enhanceNotesPrintOrder1: new FormControl(1),
    enhanceNotesPrintOrder2: new FormControl(2),
    enhanceNotesPrintOrder3: new FormControl(0),
    enhNoteTime: new FormControl(12),
    txtDaysnHours: new FormControl(12),
    enhNoteEditRight: new FormControl(true),
    enhNotePolicyInClaim: new FormControl(1),
    allowNotesAtClaimant: new FormControl(2),
    allowEditingOfEnhNotesPdfReport: new FormControl(0),
    enhNotesPDFReportEditingPassword: new FormControl(12),
    useGeneralClaim: new FormControl(true),
    useNonOccClaim: new FormControl(true),
    usePropertyClaim: new FormControl(true),
    useVehicleClaim: new FormControl(true),
    useWorkerClaim: new FormControl(true),
    useHealthClaim: new FormControl(true),
    useLifeClaim: new FormControl(true),
    useCaseMgt: new FormControl(true),
    useIncidentCollection: new FormControl(true),
    useDocumentSearch: new FormControl(true),
    useOutlook: new FormControl(true),
    billingFlag: new FormControl(true),
    enableVSS: new FormControl(true),
    enableClaimActivityLog: new FormControl(true),
    useScriptEditor: new FormControl(true),
    useRuleEngine: new FormControl(true),
    xybionMBREnable: new FormControl(true),
    xybionMBRBankAccXyb: new FormControl(true),
    xybionMBRURL: new FormControl(''),
    xybionMBRUserName: new FormControl(''),
    xybionMBRPassword: new FormControl(''),
    xybionMBRDownloadStatus: new FormControl(''),
    xybionMBRUploadStatus: new FormControl(''),
    useXybionDocumentInterface: new FormControl(true),
    xybionDocumentBaseUrl: new FormControl(''),
    XybionDocumentUserName: new FormControl(''),
    xybionDocumentPassword: new FormControl(''),
    xybionDocumentQuery: new FormControl(''),
    xybionDocumentRootFolder: new FormControl(''),
    XybionThirdPartIdentifier: new FormControl(''),
    usePolicyInterface: new FormControl(true),
    allowPolicySearch: new FormControl(true),
    noReqFieldsForPolicySearch: new FormControl(true),
    policySearchCount: new FormControl(true),
    policyCvgType: new FormControl(1),
    useCodeMapping: new FormControl(true),
    uploadCheckTotal: new FormControl(true),
    showMediaViewButton: new FormControl(true),
    openPointPolicy: new FormControl(true),
    allowAutoLogin: new FormControl(true),
    enableTPAAccess: new FormControl(true),
    rmxVPEnable: new FormControl(true),
    vpapiurl: new FormControl(''),
    vpAuthToken: new FormControl(''),
    useStrataWare: new FormControl(true),
    useSingleUserStrataWare: new FormControl(true),
    doOfacCheck: new FormControl(true),
    p2Url: new FormControl(''),
    useTPA: new FormControl(''),
    useNMVTISReqFields: new FormControl(true),
    useCDTIntegration: new FormControl(true),
    cdtIntegrationURL: new FormControl(''),
    useQualityMgt: new FormControl(''),
    useProgressNoteOutlook: new FormControl(true),

    odgrtwEnable: new FormControl(true),
    odgrcapiurl: new FormControl(''),
    odgrcauthtoken: new FormControl(''),
    odgmtGuidelinesEnable: new FormControl(true),
    odgrmturl: new FormControl(''),
    odgmtUserName: new FormControl(''),
    odgmtPwd: new FormControl(''),
    useDigital360: new FormControl(true),
    digital360Url: new FormControl(''),
    digital360UserId: new FormControl(''),
    digital360Password: new FormControl(''),
    digital360OrganizationId: new FormControl(''),
    digital360TemplateId: new FormControl(''),
    eventTypeCode360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    eventStatusCode360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    departmentCode360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    policyLobCodeGC360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    claimTypeCodeGC360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    policyLobCodeVA360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    claimTypeCodeVA360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    claimStatusCode360: new FormControl({ shortCode: '', desc: '', id: 0 }),
    useScope: new FormControl(true),
    scopeUrl: new FormControl({ shortCode: '', desc: '', id: 0 }),
    eventTypeCode: new FormControl({ shortCode: '', desc: '', id: 0 }),
    eventStatusCode: new FormControl({ shortCode: '', desc: '', id: 0 }),
    departmentCode: new FormControl({ shortCode: '', desc: '', id: 0 }),
    createClaim: new FormControl(true),
    claimLob: new FormControl({ shortCode: '', desc: '', id: 0 }),
    policyLobCode: new FormControl({ shortCode: '', desc: '', id: 0 }),
    claimTypeCode: new FormControl({ shortCode: '', desc: '', id: 0 }),
    claimStatusCode: new FormControl(true),
    useBrokerBES: new FormControl(true),
    privacySettingsText: new FormControl(true),
    useSSO: new FormControl(true),
    useImgRight: new FormControl(true),
    useImgRightWebService: new FormControl(true),
    multipleInsurer: new FormControl(true),
    multipleReInsurer: new FormControl(true),
    usePolicyLOBFilter: new FormControl(true),
    showJurisdiction: new FormControl(true),
    state: new FormControl(1),
    useTnE: new FormControl(true),
    bankAccount: new FormControl(0),
    rateOrgLvl: new FormControl(0),
    useAllTransTypes: new FormControl(true),
    useCLUEReportingFields: new FormControl(true),
    useBRS: new FormControl(true)
  });
  submit = () => {

  }
  ngOnInit() {
    this.systemSectionList = List<any>([
      { name: 'claimsetting', title: 'Claim' },
      { name: 'emailsetting', title: 'E-Mail' },
      { name: 'eventsetting', title: 'Event' },
      { name: 'generalsetting', title: 'General' },
      { name: 'maintenancesetting', title: 'Maintenance' },
      { name: 'securitysetting', title: 'Security' },
      { name: 'pagelimit', title: 'Page Limit' }
    ]);

    this.employeeSectionList = List<any>([{ name: 'empgeneralsetting', title: 'General Setting' },
    { name: 'empworkshift', title: 'Work Shift' },
    { name: 'empworksdays', title: 'Work Days' }]);

    this.diaryTextSectionList = List<any>([{ name: 'diarySetting', title: 'Diary Settings' },
    { name: 'freetextSetting', title: 'Free Text' },
    { name: 'adjtextsetting', title: 'Adjuster Text' },
    { name: 'noteSetting', title: 'Enhanced Notes' }]);

    this.assureClaimModuleSectionList = List<any>([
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

    this.thirdPartySectionList = List<any>([
      { name: 'digital360module', title: 'Digital 360' },
      { name: 'odgmodule', title: 'ODG' },
      { name: 'scopemodule', title: 'Scope' },
      { name: 'stratawaremodule', title: 'StrataWare' },
      { name: 'viewpostmodule', title: 'View Post' },
      { name: 'xybionsettingmodule', title: 'Xybion' },
    ]);

    this.licenceOptions = List<any>(
      [{ label: 'Off', value: 0 }, { label: 'Evaluation', value: -1 }, { label: 'Licence', value: -2 }]);

    this.orghLevel = List<any>([{ label: 'None', value: 0 }, { label: 'Client', value: 1005 },
    { label: 'Company', value: 1006 },
    { label: 'Operation', value: 1007 }, { label: 'Region', value: 1008 },
    { label: 'Division', value: 1009 }, { label: 'Location', value: 1010 },
    { label: 'Facility', value: 1011 }, { label: 'Department', value: 1012 }]);

    this.xybionBankOptions = List<any>([{ label: 'ew', value: 5 }, { label: 'ICIC', value: 3 },
    { label: 'MKEFTBankAcc', value: 4 },
    { label: 'new bank Dec19', value: 7 },
    { label: 'yer', value: 6 }])

    this.noteSortOptions = List<any>([{ label: '--Select--', value: 0 }, { label: 'Activity Date', value: 1 },
    { label: 'Date Time Created', value: 2 }, { label: 'Note Type', value: 3 }]);
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
  }

  onChange = () => {

  }
}
