import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';



@Injectable({
  providedIn: 'root'
})
export class OshareportsService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(oshareportPageId): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', oshareportPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  GetOshaReportsqueuePermission(): Observable<any> {
    const _request: IRequest = {
        url: 'oshareportsqueue/permission',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  DwnloadReportsqueue(jobId,outputFileName): Observable<any> {
    const _request: IRequest = {
        url: 'oshareportsqueue/'+ jobId +"/download?fileName="+ outputFileName,
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
   DownloadAvailableReport(reportId): Observable<any> {
    const _request: IRequest = {
        url: 'oshaavailablereports/'+ reportId + "/download",
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
}