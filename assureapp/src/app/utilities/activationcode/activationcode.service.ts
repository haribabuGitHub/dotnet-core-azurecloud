import { ResourceRequestService } from './../../core/services/service-request.service';
import { Observable } from 'rxjs';
import { HttpcallService, ConfigurationsetupService, IRequest, EMethod } from 'dxc-claims-lib';
import { Injectable } from '@angular/core';

@Injectable()
export class ActivationcodeService {

  constructor(private _reqResource: ResourceRequestService) { }

  activateModuleLicence(activateCode): Observable<any> {
    const reqBody = activateCode;
    const request: IRequest = {
      url: 'GeneralSystemParameter/authorization',
      methodtype: EMethod.POST,
      body: reqBody
    }
    return this._reqResource.utilityResource(request);
  }
}
