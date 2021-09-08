import { FormGroup, FormBuilder } from '@angular/forms';
import { List, } from 'immutable';
import { Observable } from 'rxjs';
import {
  ResourceRequestService, EMethod,
  IRequest,
  baseResourcePath
} from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';

@Injectable()
export class DiaryUtilitiesHelper {
  parentFormGroup: FormGroup;
  DiaryUtilitiesResources: { [key: string]: { description: string, type: string } } = {};
  private ownersOption = List<any>();

  constructor(private resource: ResourceRequestService, private fb: FormBuilder) {
  }
  
  get owners() {
    return this.ownersOption;
  }
  set owners(val) {
    this.ownersOption = val;
  }

  setResource = (resources: { [key: string]: { description: string, type: string } }) => {
    this.DiaryUtilitiesResources = resources;
  }

  getPageResource = (pageId: number):
    Observable<{
      _embedded: {
        pageResources:
        { [key: string]: { description: string, type: string } }
      }
    }> => {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', pageId.toString()),
      methodtype: EMethod.GET
    }
    return this.resource.multiLingualResource(_request)
  }

  getDiaryUtilities(): Observable<any> {
    const _request: IRequest = {
      url: 'DiaryUtilities/',
      methodtype: EMethod.GET
    };
    return this.resource.utilityResource(_request);
  }

  saveTransferDiary(transferdiarydata): Observable<any> {
    const _request: IRequest = {
      url: 'DiaryUtilities/transferdiary/',
      methodtype: EMethod.POST,
      body: transferdiarydata
    };
    return this.resource.utilityResource(_request);
  }

  savePurgeDiary(purgediarydata): Observable<any> {
    const _request: IRequest = {
      url: 'DiaryUtilities/purgediary/',
      methodtype: EMethod.POST,
      body: purgediarydata
    };
    return this.resource.utilityResource(_request);
  }
}