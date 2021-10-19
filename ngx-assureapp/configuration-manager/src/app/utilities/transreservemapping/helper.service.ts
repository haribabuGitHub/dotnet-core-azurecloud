import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const transreservePageId = 604;

@Injectable({
  providedIn: 'root'
})
export class TransreservemappingService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', transreservePageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetTransReserveMapping(): Observable<any> {
    const _request: IRequest = {
        url: 'transreservemappings',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}
