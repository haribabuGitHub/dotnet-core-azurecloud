import { Observable } from 'rxjs';
import { HttpcallService } from 'assureclaims-common';
import { Injectable } from '@angular/core';

@Injectable()
export class ActivationcodeService {

  constructor(private serviceRequest: HttpcallService) { }

  activateModuleLicence(activateCode): Observable<any> {
    const reqBody = activateCode;
    //return this.serviceRequest.post('', reqBody);
    return this.serviceRequest.get('https://systemuserlist.getsandbox.com/generalsetting');
  }

}
