
import { IRequest, EMethod, ResourceRequestService, LocalStorageService } from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AppService {

  constructor(private _reqResource: ResourceRequestService,
    private _localStorage: LocalStorageService ) { }
  getSettings() {
    const _request: IRequest = {
      url: 'resource/formats',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }  

  getLastUpdate() {
    const _request: IRequest = {
      url: 'resources/lastupdated',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }  
  
  getGlobalResource() {
    const _request: IRequest = {
      url: 'resources?format=all',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }
}
