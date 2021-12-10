import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const checkStubTextPageId = 640;

@Injectable({
  providedIn: 'root'
})
export class CheckstubtextService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', checkStubTextPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetCheckStubTextsPermissions(): Observable<any> {
    const _request: IRequest = {
        url: 'checkstubtexts/permissions',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }
}
