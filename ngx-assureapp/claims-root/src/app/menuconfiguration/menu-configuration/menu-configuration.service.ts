import { EMethod, IRequest, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class MenuConfigurationService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityMenu(menuUrl?) {
    const _request: IRequest = {
      url: menuUrl || 'utilities/menu',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

}
