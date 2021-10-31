import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const reportAccessRightsPageId = 668;

@Injectable({
  providedIn: 'root'
})
export class ReportAccessRightsService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', reportAccessRightsPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetReportAccessRights(): Observable<any> {
    const _request: IRequest = {
        url: 'reportaccessrights/remove',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getListData(): Observable<any> {
    const _request: IRequest = {
      url: 'reportaccessrights/grant',
      methodtype: EMethod.GET

    };
    return this._reqResource.utilityResource(_request);
  }
}