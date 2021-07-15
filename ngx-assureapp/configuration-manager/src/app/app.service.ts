
import { IRequest, EMethod, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AppService {

  constructor(private _reqResource: ResourceRequestService) { }
  getSettings() {
    const _request: IRequest = {
      url: 'resource/formats',
      methodtype: EMethod.GET
    };
    return this._reqResource.claimAPIResource(_request);
  }
  getGlobalResource() {
    const _request: IRequest = {
      url: 'resources?format=all',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }
}
