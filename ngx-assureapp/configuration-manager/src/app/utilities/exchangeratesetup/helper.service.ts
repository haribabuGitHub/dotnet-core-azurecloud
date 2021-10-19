import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const exchangeratePageId = 207;

@Injectable({
  providedIn: 'root'
})
export class ExchangeRateSetupService {

  constructor(private _reqResource: ResourceRequestService) { } 

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', exchangeratePageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetExchangeRate(): Observable<any> {
    const _request: IRequest = {
        url: 'exchangeratesetup',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}