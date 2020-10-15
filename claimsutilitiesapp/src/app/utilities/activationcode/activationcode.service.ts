import { Observable } from 'rxjs';
import {
  IRequest, EMethod,
  ResourceRequestService
} from 'dxc-claims-lib';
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
