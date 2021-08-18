import { Injectable } from '@angular/core';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath, baseGridStatePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { List } from 'immutable';

@Injectable()
export class QueryDesignerService {
  editorForm: FormGroup;
private messageList: List<any> = List<any>();  
private displayFieldList: List<any> = List<any>();  
  
  constructor(private _reqResource: ResourceRequestService, private fb: FormBuilder) { }



  createFormBuilder = (): FormGroup => {
    return this.editorForm = this.fb.group({
      searchName: [''],
      searchType: [0],
      availableSearchId: [0],
      displaySearchId: [0],
      selectedType: [0],
      selectedFieldOption: [0],
      searchText: [''],
      includeAllSearch: [false],
      searchDescription: [''],
      searchFlag: [false],
      finishWF: [false],
      userGroup: [0],
      tmUsersList: [[{}]],
    messageList: [[]],
    displayFieldList: [[]],
    includeDisplaySearch: [false],
    dynamicSearch: [false],
	selectedAvailableField: [],
      selectedSearchField: [],
	  selectedDisplayField: [],
	  selectedDisplayCategoryField: [],
	  adminTableType: [0]
     
    });
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  get BaseGridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  get ResourceRequestURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get messageOptions() {
    return this.messageList;
  }
  set messageOptions(val: List<any>) { 
    this.messageList = val;
  }

  get fieldOptions() {
    return this.displayFieldList;
  }
  set fieldOptions(val: List<any>) {
    this.displayFieldList = val;
  }

  getResource(pageId): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', pageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }




  deleteSearch = (searchId): Observable<any> => {
    const request: IRequest = {
      url: 'searchviews/' + searchId,
      methodtype: EMethod.DELETE
    };
    return this._reqResource.utilityResource(request);
  }

  SearchList(): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  searchStep1(searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId + '/step1',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
   searchStep4(searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId + '/step4',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
   searchStepDetails(searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId + '/stepDetails',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }


  searchDetails(searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  SaveSearch(searchObject): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews',
      methodtype: EMethod.POST,
      body: searchObject
    };
    return this._reqResource.utilityResource(_request);
  }


  Step2Details(step2Data, searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId + '/step2',
      methodtype: EMethod.POST,
      body: step2Data
    };
    return this._reqResource.utilityResource(_request);
  }

    AdmintableStepDetails(step2Data, searchId): Observable<any> {
    const _request: IRequest = {
      url: 'searchviews/' + searchId + '/adminTrackingStep',
      methodtype: EMethod.POST,
      body: step2Data
    };
    return this._reqResource.utilityResource(_request);
  }

}