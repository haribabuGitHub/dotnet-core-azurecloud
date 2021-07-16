import { ResourceRequestService } from './../../services/service-request.service';
import { IRequest, EMethod } from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class MainService {

  constructor(private _reqResource: ResourceRequestService) { }
  getSettings() {
    const _request: IRequest = {
      url: 'resource/formats',
      methodtype: EMethod.GET
    };
    return this._reqResource.claimAPIResource(_request);
  }
}
