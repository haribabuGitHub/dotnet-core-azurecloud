import { Observable } from 'rxjs';
import { HttpcallService, ConfigurationsetupService } from 'assureclaims-common';
import { Injectable } from '@angular/core';

@Injectable()
export class ActivationcodeService {

  constructor(private config: ConfigurationsetupService, private serviceRequest: HttpcallService) { }

  activateModuleLicence(activateCode): Observable<any> {
    const reqBody = activateCode;
    const url = this.config.configservice.RMASERVER + '/GeneralSystemParameter/authorization';
    return this.serviceRequest.post(url, reqBody);
  }
}
