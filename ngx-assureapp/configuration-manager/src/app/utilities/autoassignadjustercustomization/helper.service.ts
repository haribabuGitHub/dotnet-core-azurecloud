import { Injectable } from '@angular/core';
import { IRequest, EMethod, baseResourcePath, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const autoassignadjustercustomizationResourcePageId = 297;

@Injectable({
  providedIn: 'root'
})
export class AutoAssignAdjusterCustomizationService {

  constructor(private _reqResource: ResourceRequestService) { }

  autoAssignAdjCustom(): Observable<any> {
    const _request: IRequest = {
        url: 'autoassignadjustercustomization',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  save(objAutoAssignAdjCustom): Observable<any> {
    const _request: IRequest = {
        url: 'autoassignadjustercustomization',
        methodtype: EMethod.POST,
        body: objAutoAssignAdjCustom
    };
    return this._reqResource.utilityResource(_request);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', autoassignadjustercustomizationResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }
}
