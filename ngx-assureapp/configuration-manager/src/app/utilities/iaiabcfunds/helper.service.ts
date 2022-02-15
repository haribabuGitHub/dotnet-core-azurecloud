import { Injectable } from '@angular/core';
import { baseResourcePath, EMethod, IRequest, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const iaiabcfundsPageId = 387;

@Injectable({
  providedIn: 'root'
})
export class IaIabcFundsService {

  constructor(private _reqResource: ResourceRequestService) { } 

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }
  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', iaiabcfundsPageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
    }
    GetIAIABC(): Observable<any> {
    const _request: IRequest = {
        url: 'iaiabcfunds',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }  
  GetPermissions(): Observable<any> {
    const _request: IRequest = {
        url: 'iaiabcfunds/permissions',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }  
}
