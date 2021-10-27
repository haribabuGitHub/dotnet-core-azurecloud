import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const worklossPageId = 295;

@Injectable({
  providedIn: 'root'
})
export class WorklossRestrictionsService {

  constructor(private _reqResource: ResourceRequestService) { } 

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', worklossPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetWorklossRestrictions(): Observable<any> {
    const _request: IRequest = {
        url: 'worklossrestrictions',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
    GetWorklossRestrictionDetails(): Observable<any> {
    const _request: IRequest = {
        url: 'worklossrestrictions/workLossDetails',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}