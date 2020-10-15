
import { IRequest, EMethod, ResourceRequestService } from 'dxc-claims-lib';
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
}
