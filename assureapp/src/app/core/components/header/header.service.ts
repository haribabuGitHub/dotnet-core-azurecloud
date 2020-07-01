import { ResourceRequestService } from './../../services/service-request.service';
import { IRequest, EMethod } from 'assureclaims-common';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class HeaderService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUserLogo(): Observable<string> {
    const _request: IRequest = {
      url: '/riskmasterapi/image',
      methodtype: EMethod.GET
    };
    return this._reqResource.claimAPIResource(_request);
  }
}
