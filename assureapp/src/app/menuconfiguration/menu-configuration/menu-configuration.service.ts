import { EMethod, IRequest, ResourceRequestService } from 'dxc-claims-lib';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class MenuConfigurationService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityMenu() {
    const _request: IRequest = {
      url: 'utilities/menu',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

}
