import { Injectable } from '@angular/core';
import { List } from 'immutable';
import { IRequest, EMethod, baseResourcePath, baseGridStatePath, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup } from '@angular/forms';

const LocalizationPageId = "258";

@Injectable()
export class LocalizationService {
  claimsForm: FormGroup;
  private languageList: List<any> = List<any>();
  private pageCategoryList: List<any> = List<any>();
  private searchGroupList: List<any> = List<any>();
  private messageList: List<any> = List<any>();
  private resourceTypeList: List<any> = List<any>();
  private localResourceTypeList: List<any> = List<any>();
  private menuResourceTypeList: List<any> = List<any>();
  private adminTrackingList: List<any> = List<any>();
  private schedulerTaskList: List<any> = List<any>();
  private schedulerResourceList: List<any> = List<any>();

  private resourceItem: number = 0;
  private resourceType: number = 1;
  private languageCode: number = 1033;
  private pageId: number = 0;
  private searchNode: string;
  taskId: number = 1;

  constructor(private _reqResource: ResourceRequestService, private fb: FormBuilder) { }

  get languageOptions() {
    return this.languageList;
  }
  set languageOptions(val: List<any>) {
    this.languageList = val
  }

  get scheduleTaskOptions() {
    return this.schedulerTaskList;
  }
  set scheduleTaskOptions(val: List<any>) {
    this.schedulerTaskList = val
  }

  get pageCategoryOptions() {
    return this.pageCategoryList;
  }
  set pageCategoryOptions(val: List<any>) {
    this.pageCategoryList = val
  }
  get searchGroupOptions() {
    return this.searchGroupList;
  }
  set searchGroupOptions(val: List<any>) {
    this.searchGroupList = val
  }
  get adminTrackingTableOptions(){
    return this.adminTrackingList;
  }
  set adminTrackingTableOptions(val: List<any>){
    this.adminTrackingList = val;
  }
  get messageOptions() {
    return this.messageList;
  }
  set messageOptions(val: List<any>) {
    this.messageList = val
  }
  get resourceListOptions(){
    return this.resourceTypeList;
  }
  set resourceListOptions(val: List<any>) {
    this.resourceTypeList = val
  }
  get localResourceListOptions(){
    return this.localResourceTypeList;
  }
  set localResourceListOptions(val: List<any>) {
    this.localResourceTypeList = val
  }

  get schedulerResourceListOptions(){
    return this.schedulerResourceList;
  }
  set schedulerResourceListOptions(val: List<any>) {
    this.schedulerResourceList = val
  }

  get menuTypeListOptions(){
    return this.menuResourceTypeList;
  }
  set menuTypeListOptions(val: List<any>) {
    this.menuResourceTypeList = val
  }
  get languageCodeOptions() {
    return this.languageCode;
  }
  set languageCodeOptions(val: number) {
    this.languageCode = val
  }
  get resourceItemOptions() {
    return this.resourceItem;
  }
  set resourceItemOptions(val: number) {
    this.resourceItem = val
  }
  get resourceTypeOptions() {
    return this.resourceType;
  }
  set resourceTypeOptions(val: number) {
    this.resourceType = val
  }
  get pageIdOptions() {
    return this.pageId;
  }
  set pageIdOptions(val: number) {
    this.pageId = val
  }
  get searchNodeOptions() {
    return this.searchNode;
  }
  set searchNodeOptions(val: string) {
    this.searchNode = val
  }
 

  createFormBuilder() {
    this.claimsForm = this.fb.group({
      selectedLanguage: [0],
      languageList: [[{ value: 0, label: '' }]],
      _options: [[]],
      errors: [[]],
      messageList: [[]],
      pageCategoryList: [[]],
      searchGroupList: [[]],
      menuResource: [''],
      resourceTypeList:[[]],
      uxMdiMenuList:[[]],
      uxMdiChildMenuList:[[]],
      selectedResourceType: [1],
      useMultipleCurrency: [false],
      selectedLocalResourceTypeList:[0],
      localResourceTypeList:[[]],
      selectedPageCategoryList:[0],
      groupOptionsList :[[]],
      menuResourceTypeList:[[]],
      selectedMenuResourceType:[[9]],
      adminTrackingTableList:[[]],
      selectedAdminTrackType:[[]],
      selectedSearchType:[1],
      searchAdmTrackField:[''],
      searchCatName:[''],
      schedulerTaskList:[[]],
      schedulerResourceList:[[]],
      baseCurrency: [{ id: 0, shortCode: "", desc: "", codeTable: "", relatedShortCode: "" }],
      showField: [false]
    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    value.showField = false;
    this.claimsForm.patchValue(value);
  }

  getLocalizationSetupList(resource) {
    const globalResourceList = List<any>([
      { name: 'globalizationSetting', title: resource.lblGlobalSetting?.description},
      { name: 'globalResources', title: resource.lblGlobal?.description },
      { name: 'menuResources', title: resource.lblMenu?.description},
      { name: 'pageSpecificResources', title: resource.lblPage?.description},
      { name: 'regionalSetting', title: resource.lblRegionalSetting?.description},
      { name: 'searchResources', title: resource.lblSearch?.description},
      { name: 'schedulerResources', title: resource.lblScheduler?.description},
    ]);
    return globalResourceList;
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  get ResourceRequestURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get BaseGridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', LocalizationPageId),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getLocalizationSettings(): Observable<any> {
    const _request: IRequest = {
      url: 'localization',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getGlobalResource(langId: string, resourceType: number): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/globalresource/' + resourceType,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getMLPages(langId: string): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/pages',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getLocalResources(langId: string, resourceType: number, pageId: number): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/localresource/' + resourceType + '/pagemessage/' + pageId,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getUxMDIMenu(langId: string): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/menuresource',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getMenuResource(langId: string, resourceType: number): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/menuresource/' + resourceType,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getUXMdiChildResource(langId: string, resourceType: number, searchNode: string): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/globalresource/' + resourceType + '?menunode=' + searchNode,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getSearchTable(langId: string): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/searchcategory',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getSearchResources(langId: string, resourceType: number, categoryId: number, displayCategory): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/searchresource/' + resourceType + '/categorymessage/' + categoryId + '?groupname=' + displayCategory,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getAdminTrackingTable(langId: string): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/admtable',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getAdminResources(langId: string, resourceType: number, admTableId: number): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/admtrackingresource/' + resourceType + '/admtrackingtable/' + admTableId,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getGlobalizationSettings(): Observable<any> {
    const _request: IRequest = {
      url: 'localization/regionalconfigurations',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getRegionalGrid(): Observable<any> {
    const _request: IRequest = {
      url: 'localization/regionalconfigurationsgrid',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getTasks(): Observable<any> {
    const _request: IRequest = {
      url: 'localization/tasks',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getTaskResources(langId: string, taskId: number, resourceType: number): Observable<any> {
    const _request: IRequest = {
      url: 'localization/languageCodes/' + langId + '/tasks/' + taskId + '/resourcetypes/' + resourceType + '/resources',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  saveLocalaizationResource(langId: string, resourceItem: number, resourceType: number, resourceInstance): Observable<any> {
    const _request: IRequest = {
      url: 'localization/' + langId + '/resourceitem/' + resourceItem + '/resourcetype/' + resourceType,
      methodtype: EMethod.PUT,
      body: resourceInstance
    };
    return this._reqResource.utilityResource(_request);
  }

  saveLocalaizationSetting(resourceItem): Observable<any> {
    const _request: IRequest = {
      url: 'localization/globalconfigurations',
      methodtype: EMethod.PUT,
      body: resourceItem
    };
    return this._reqResource.utilityResource(_request);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
}