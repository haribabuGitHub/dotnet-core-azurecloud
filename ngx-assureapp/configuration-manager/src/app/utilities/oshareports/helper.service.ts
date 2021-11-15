import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const oshareportPageId = 1006;

@Injectable({
  providedIn: 'root'
})
export class OshareportsService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', oshareportPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetOshaReportsqueue(): Observable<any> {
    const _request: IRequest = {
        url: 'oshareportsqueue',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}