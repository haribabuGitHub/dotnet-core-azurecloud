import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';

const claimActLogPageId = 649;
@Injectable({
  providedIn: 'root'
})
export class HelperService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }


  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', claimActLogPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetClaimActLogs(): Observable<any> {
    const _request: IRequest = {
        url: 'claimsactivitylogs',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}
