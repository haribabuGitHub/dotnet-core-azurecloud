import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const ClaimTypeVsAcordFormPageId = 642;

@Injectable({
  providedIn: 'root'
})
export class ClaimtypevsacordformService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', ClaimTypeVsAcordFormPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetClaimTypeVsAcordForm(): Observable<any> {
    const _request: IRequest = {
        url: 'claimtypevsacordforms',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}
