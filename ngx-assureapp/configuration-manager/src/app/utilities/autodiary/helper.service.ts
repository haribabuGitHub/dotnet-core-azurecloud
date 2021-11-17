import { Injectable } from '@angular/core';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath, baseGridStatePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { List } from 'immutable';

@Injectable()
export class AutoDiaryService {
  claimsForm: FormGroup;
  private messageList: List<any> = List<any>();
  private displayFieldList: List<any> = List<any>();

  constructor(private _reqResource: ResourceRequestService, private fb: FormBuilder) { }



  createFormBuilder = (): FormGroup => {
    return this.claimsForm = this.fb.group({
      searchName: [''],
      searchType: [0],
      availablediaryId: [0],
      displaydiaryId: [0],
      selectedType: [0],
      selectedFieldOption: [0],
      searchText: [''],
      includeAllSearch: [false],
      searchDescription: [''],
      searchFlag: [false],
      finishWF: [false],
      userGroup: [0],
      messageList: [[]],
      displayFieldList: [[]],
      includeDisplaySearch: [false],
      dynamicSearch: [false],
      selectedAvailableField: [],
      selectedSearchField: [],
      selectedDisplayField: [],
      selectedDisplayCategoryField: [],
      adminTableType: [0],



      diaryTemplate: [0],
      autoDiaryName: ['', Validators.required],
      priorityLevel: [0],
      dueDays: [0],
      diaryDate: [''],
      sendDiaryFlag: [false],
      eventSuppUser: [false],
      suppEventFields: [0],
      sendlastDiaryFlag: [false],
      sendAdjusterDiaryFlag: [false],
      sendSupervisorDiaryFlag: [false],
      tmUsersList: [[]],
      totalTasktime: [0],
      selectedInterval: [0],
      billableDiaryTime: [0],
      emailDiary: [0],
      escalationLevel: [0],
      notificationDays: [0],
      notifyUser: [0],
      selectedUser: [[]],
      rerouteUser: [[]],
      rerouteDays: [0],
      autoDiaryInstruction: [''],
      availableFilters: [],
      selectedFilters: [],
      availableActivities: [],
      selectedActivities: [],
      customActivityName: [''],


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


  getResource(pageId): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', pageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }




  deleteDiary = (diaryId): Observable<any> => {
    const request: IRequest = {
      url: 'autodiary/' + diaryId,
      methodtype: EMethod.DELETE
    };
    return this._reqResource.utilityResource(request);
  }

  DiaryList(): Observable<any> {
    const _request: IRequest = {
      url: 'autodiary',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }



  diaryStepDetails(diaryId): Observable<any> {
    const _request: IRequest = {
      url: 'autodiary/' + diaryId + '/steps',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }



  SaveDiary(diaryObject): Observable<any> {
    const _request: IRequest = {
      url: 'autodiary',
      methodtype: EMethod.POST,
      body: diaryObject
    };
    return this._reqResource.utilityResource(_request);
  }



}