import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { IRequest, EMethod as MethodType } from '../../models/startup/configuration.model';

@Injectable({
  providedIn: 'root'
})
export class LookupService {

  constructor(private callService: HttpcallService, private configuration: ConfigurationsetupService) { }

  getData(request: IRequest): Observable<any> {
    const url = this.configuration.configservice.RMASERVER + request.url;
    switch (request.methodtype) {
      case MethodType.POST:
        return this.callService.post(url, request.body, request.params);
        break;
      default:
        return this.callService.get(url, request.params);
        break;
    }
  }
}
