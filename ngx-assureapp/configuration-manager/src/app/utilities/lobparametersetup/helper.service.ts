import { List } from 'immutable';
import { FormGroup, FormBuilder } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { MatTabGroup } from '@angular/material/tabs';
import {
  baseCodesPath, ResourceRequestService, baseResourcePath,
  baseGridStatePath, IRequest, EMethod, MessageService
} from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';

const utilitiesResourcePageId = 575;

export enum LOBCode {
  /// <summary>
  /// General Claim.
  /// </summary>
  GC = 241,

  /// <summary>
  /// Health Claim.
  /// </summary>
  HC = 847,

  /// <summary>
  /// Life Claim
  /// </summary>
  LC = 846,

  /// <summary>
  /// Non-Occ claim.
  /// </summary>
  DI = 844,

  /// <summary>
  /// Property Claim.
  /// </summary>
  PC = 845,

  /// <summary>
  /// Vechile Accident Claim.
  /// </summary>
  VA = 242,

  /// <summary>
  /// Worker's Compenstation Cliam
  /// </summary>
  WC = 243,
}

@Injectable()
export class LobparametersetupService {
  claimsForm: FormGroup;
  LOBcode : any;
  private oncloseReserveOptionsList = List<any>();
  private onduplicateClaimCriteriaList = List<any>();
  private onclaimOrEventYearList = List<any>();
  private onorgLevelList = List<any>();
  private onprinterList = List<any>();
  private onpaperBinList = List<any>();
  private onpolicyDuplicateCriteriaList = List<any>();
  private onautoAdjustReserveOptionsList = List<any>();
  private onlstClaimType = List<any>();
  private onclaimDurationList = List<any>();
  private onorgForClaimCaptionLevelList = List<any>();
  private editPermisison:boolean = false;

  constructor(private _reqResource: ResourceRequestService,
    private messageService: MessageService,
    private fb: FormBuilder) { }
  createFormBuilder() {
    this.claimsForm = this.fb.group({
      closedClaimListOptions: [''],
      reservesByClaimType: [''],
      autoAdjustReserves: [false],
      autoAdjustPerReserve: [false],
      autoAdjustReserveOptions: [0],
      autoAdjustReservePercent: [''],
      checkInsufficientReserve: [false],
      enableDiaryForReserve: [false],
      enableDiaryForAutoChecks: [false],
      noNegativeReserve: [false],
      preventCollectionsForReserve: [false],
      preventCollectionsForPerReserve: [false],
      checkInsufficientReserveAutoCheck: [false],
      displayReserveAllocation: [false],
      allocateAutoChecks: [false],
      useReserveWorksheet: [false],
      attachReserveWorksheet: [false],
      reasonCommentsRequiredRSW: [false],
      includeClaimType: [false],
      includeYear: [false],
      claimOrEventYear: [0],
      includeLobCode: [false],
      includeOrg: [false],
      orgLevel: [0],
      directToPrinter: [false],
      printerId: [0],
      paperBinForLetters: [0],
      useAWD: [false],
      includeScheduledChecks: [false],
      useEnhPol: [false],
      useEnhPolActivationCode:[''],
      policyClaimDuplicate: [false],
      policyDuplicateCriteria: [0],
      checkDuplicateClaim: [false],
      duplicateClaimCriteria: [0],
      useAdjusterText: [false],
      useEnhancedNotes: [false],
      useClaimComments: [false],
      useMultipleClasses: [false],
      claimDuration: [0],
      orgForClaimCaptionLevel: [0],
      addRecoveryReservetoTotalBalanceAmount: [false],
      calculateCollectionInResBal: [false],
      calculateCollectionReserveBalancePerRes: [false],
      addRecoveryReservetoTotalIncurredAmount: [false],
      calculateCollectionInIncurredBal: [false],
      calculateCollectionIncurredBalancePerRes: [false],
      calculateDeductiblePayments: [false],
      preventPrintZeroCheck: [0],
      dedRecoveryIdentifierChar: [''],
      manualDedRecoveryIdentifierChar: [''],
      showRecoveryReserveRowWhenDeductibleIsOn: [false],
      disablePaymentDateValidation: [false],
      autoAdjustTransTypeCodeList: [[]],
      autoCloseTransTypeCodeList: [[]],
      usePolicyLimitTracking: [false],
      useISOClaimSubmission: [false],
      reserveTypeCodeList: [[]],
      rsvCollRsvTypeCodeList: [[]],
      rswcLaimTypeCodeList: [[]],
      rswcLaimStatusCodeList: [[]],
      perReserveTypesBalance: [[]],
      perReserveTypesIncurred: [[]],
      orgForClaimCaptionLevelList: [],
      duplicateClaimCriteriaList: [],
      polClaimDupNoOfDays: [0],
      medicalReserveTypeCodeList: [[]],
      useReserveAnalytics: [false],
      claimType: [0],
      errors: [],
      _options: [],
      deceasedPartyValidation: [false],
      annuityCurrentValue: [false],
      duplicateNoOfDays: [0],
      isPolicyFilter: [false],
      lstClaimType: [],
      paperBinList: [],
      printerName: [''],
      reserveSubTypeMapping: [''],
      toStoreMasterRecoveryCodeMapping: [0],
      weeksPerMonth: [0],
      usePolicyInterface: false,
      deductibleReserveMappingList:[[]],
      deductibleReservesTypeList:[[]],
      allowCollectionsForAssociateReserve:[false]
    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }

  get allowEdit(){
    return this.editPermisison;
  }
  set allowEdit(value){
    this.editPermisison = value;
  }


  get claimClosedOptions() {
    return this.oncloseReserveOptionsList;
  }

  set claimClosedOptions(val) {
    this.oncloseReserveOptionsList = val;
  }

  get duplicateClaimCriteriaList() {
    return this.onduplicateClaimCriteriaList
  }

  set duplicateClaimCriteriaList(val) {
    this.onduplicateClaimCriteriaList = val;
  }

  get claimOrEventYearList() {
    return this.onclaimOrEventYearList;
  }

  set claimOrEventYearList(val) {
    this.onclaimOrEventYearList = val;
  }

  get orgLevelList() {
    return this.onorgLevelList;
  }

  set orgLevelList(val) {
    this.onorgLevelList = val;
  }

  get printerList() {
    return this.onprinterList;
  }

  set printerList(val) {
    this.onprinterList = val;
  }

  get paperBinList() {
    return this.onpaperBinList;
  }

  set paperBinList(val) {
    this.onpaperBinList = val;
  }

  get policyDuplicateCriteriaList() {
    return this.onpolicyDuplicateCriteriaList
  }

  set policyDuplicateCriteriaList(val) {
    this.onpolicyDuplicateCriteriaList = val;
  }

  get autoAdjustReserveOptionsList() {
    return this.onautoAdjustReserveOptionsList
  }

  set autoAdjustReserveOptionsList(val) {
    this.onautoAdjustReserveOptionsList = val;
  }

  get lstClaimType() {
    return this.onlstClaimType;
  }

  set lstClaimType(val) {
    this.onlstClaimType = val;
  }

  get claimDurationList() {
    return this.onclaimDurationList;
  }

  set claimDurationList(val) {
    this.onclaimDurationList = val;
  }

  get orgForClaimCaptionLevelList() {
    return this.onorgForClaimCaptionLevelList;
  }

  set orgForClaimCaptionLevelList(val) {
    this.onorgForClaimCaptionLevelList = val;
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', utilitiesResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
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

  saveSettings(lob, setting): Observable<any> {
    const request: IRequest = {
      url: 'lineofbusinesses/' + lob,
      methodtype: EMethod.PUT,
      body: setting
    };
    return this._reqResource.utilityResource(request);
  }

  getSettings(lob: string): Observable<any> {
    const _request: IRequest = {
      url: 'lineofbusinesses/' + lob,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getPaperbinList(printerName: string): Observable<any> {
    const _request: IRequest = {
      url: 'lineofbusinesses/paperbins?printerName=' + printerName,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getReserveTypes(lobCode:number,claimType:string,reserveType:boolean): Observable<any> {
    const _request: IRequest = {
      url: 'lineofbusinesses/' + lobCode + '/claimTypes/' + claimType + '/Reserves',
      methodtype: EMethod.GET,
      params: new HttpParams().set('specifyReserveByClaimType', reserveType.toString())
    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  validateform(formgroup: FormGroup, resources: any, tabGroup?: MatTabGroup): Object {
    let isValidFormObj = { isValidForm: true, currentSelection: {} };
    if (formgroup.controls.calculateCollectionReserveBalancePerRes.value && formgroup.controls.perReserveTypesBalance.value.length == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('perReserveTypesBalance', tabGroup, resources);
      this.messageService.Error(resources.msgPleaseSpecifyResTypeReserve.description,'','perReserveTypesBalance');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.calculateCollectionIncurredBalancePerRes.value && formgroup.controls.perReserveTypesIncurred.value.length == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('perReserveTypesIncurred', tabGroup, resources);
      this.messageService.Error(resources.msgPleaseSpecifyResTypeIncurred.description,'','perReserveTypesIncurred');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.calculateDeductiblePayments.value && formgroup.controls.manualDedRecoveryIdentifierChar.value.length == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('manualDedRecoveryIdentifierChar', tabGroup, resources);
      this.messageService.Error(resources.msgmanualIdentifier.description,'','manualDedRecoveryIdentifierChar');
      isValidFormObj.isValidForm = false;
    }

    if (formgroup.controls.calculateDeductiblePayments.value && formgroup.controls.dedRecoveryIdentifierChar.value.length == 0) {
      isValidFormObj.currentSelection = this.tabSectionFocus('dedRecoveryIdentifierChar', tabGroup, resources);
      this.messageService.Error(resources.msgdedIdentifier.description,'','dedRecoveryIdentifierChar');
      isValidFormObj.isValidForm = false;
    }

    return isValidFormObj;
  }

  tabSectionFocus = (key: string, tabGroup: MatTabGroup, resources: any) => {
    let selectedSectionName = '';
    let selectedSectionNameObj;
    switch (key) {
      case 'perReserveTypesBalance':
        tabGroup.selectedIndex = 0;
        selectedSectionName = 'reserveCollection';
        selectedSectionNameObj = this.getReserveOptionsList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'perReserveTypesIncurred':
        tabGroup.selectedIndex = 0;
        selectedSectionName = 'reserveCollection';
        selectedSectionNameObj = this.getReserveOptionsList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'manualDedRecoveryIdentifierChar':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'deductibleSettings';
        selectedSectionNameObj = this.getDeductiblesList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;
      case 'dedRecoveryIdentifierChar':
        tabGroup.selectedIndex = 4;
        selectedSectionName = 'deductibleSettings';
        selectedSectionNameObj = this.getDeductiblesList(resources).find(function (obj) { return obj.name === selectedSectionName; });
        break;

    }
    return selectedSectionNameObj;
  }

  getReserveOptionsList(resource) {
    const reserveOptionsList = List<any>([
      { name: 'autoAdjustReserve', title: resource.lblTABSAutoAdjustOptions.description },
      { name: 'onclosedClaim', title: resource.lblOnClaimClosed.description },
      { name: 'reserveSettings', title: resource.lblReserveSection.description },
      { name: 'reserveCollection', title: resource.lblTABSCollOptions.description }
    ]);
    return reserveOptionsList;
  }

  getClaimOptionsList(resource) {
    const claimOptionList = List<any>([
      { name: 'autoMailMergePrinting', title: resource.lblAutoMailMrgeOp.description },
      { name: 'claimOptions', title: resource.lblClaimSection.description },
      { name: 'includeInClaimId', title: resource.lblInclClmId.description },
      { name: 'automaticClaimClosed', title: resource.lblTABSAutoCloseOptions.description },
      { name: 'duplicateClaimCriteria', title: resource.lblDuplicateCriteriaSection.description },
    ]);
    return claimOptionList;
  }

  getautoCloseOptionsList(resource) {
    const healthClaimList = List<any>([
      { name: 'paymentOptions', title: resource.lblTABSPaymentDetailOptions.description }
    ]);
    return healthClaimList;
  }

  getpolicyOptionsList(resource) {
    const policyOptionsList = List<any>([
      { name: 'policyManagement', title: resource.lblPolDuplicateCrt.description }
    ]);
    return policyOptionsList;
  }

  getDeductiblesList(resource) {
    const deductiblesList = List<any>([
      { name: 'deductiblesMapping', title: resource.lblTABSDeductibleReserveOptions.description },
      { name: 'deductibleSettings', title: resource.sectionDeductibleOptions.description }
    ]);
    return deductiblesList;
  }

  getThirdPartyModuleList(resource){
    var thirdPartyModuleList = List<any>([
      { name: 'automatedWorkDist', title: resource.lblAWD.description },
      {name: 'usepolicyManagement', title: resource.sectionPolicyManagement.description},
      {name: 'policyTracking', title: resource.sectionPolicyTracking.description}
    ]);

    if(this.LOBcode != 846)
    {
      thirdPartyModuleList = thirdPartyModuleList.splice(0,1);
    }

    if(this.LOBcode != 241 && this.LOBcode != 243 && this.LOBcode != 846)
    {
      thirdPartyModuleList = thirdPartyModuleList.splice(1, 1);
    }

    if(this.LOBcode == 846)
    {
      thirdPartyModuleList = thirdPartyModuleList.splice(2, 1);
    }

    return thirdPartyModuleList;
  }

  getLobCodeValue(lob: string) {
    switch (lob) {
      case "gc":
        this.LOBcode = LOBCode.GC;
        break;
      case "hc":
        this.LOBcode = LOBCode.HC;
        break;
      case "pc":
        this.LOBcode = LOBCode.PC;
        break;
      case "lc":
        this.LOBcode = LOBCode.LC;
        break;
      case "wc":
        this.LOBcode = LOBCode.WC;
        break;
      case "di":
        this.LOBcode = LOBCode.DI;
        break;
      case "va":
        this.LOBcode = LOBCode.VA;
        break;
    }
    return this.LOBcode
  }

  getLobNameById = (lobId) => {
    let lobName = LOBCode[lobId] ? LOBCode[lobId].toLowerCase() : "";
    return lobName
  }
}
