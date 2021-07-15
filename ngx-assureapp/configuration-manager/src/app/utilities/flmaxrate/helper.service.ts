import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const flMaxRatePageId = 641;

@Injectable({
  providedIn: 'root'
})
export class FLMaxRateService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', flMaxRatePageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetFLMaxRates(): Observable<any> {
    const _request: IRequest = {
        url: 'flmaxrates',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}