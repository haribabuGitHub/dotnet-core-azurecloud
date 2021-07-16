import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const autofroiResourcePageId = 294;
@Injectable()
export class AutoFroiAccordDataService {

    constructor(private _reqResource: ResourceRequestService) { }

    AutoFroiAccordSetup(): Observable<any> {
        const _request: IRequest = {
            url: 'autofroiacord',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    SaveAutoFroiAccordSetup(objAutoFroi): Observable<any> {
        const _request: IRequest = {
            url: 'autofroiacord',
            methodtype: EMethod.POST,
            body: objAutoFroi
        };
        return this._reqResource.utilityResource(_request);
    }

    getResource(): Observable<any> {
        const _request: IRequest = {
          url: baseResourcePath.replace('{pageid}', autofroiResourcePageId.toString()),
          methodtype: EMethod.GET
        };
        return this._reqResource.multiLingualResource(_request);
      }
}