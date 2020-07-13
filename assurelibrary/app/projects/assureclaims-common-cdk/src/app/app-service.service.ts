import { Observable } from 'rxjs';
import { EMethod, IRequest } from './../../../assureclaims-common/src/lib/models/startup/configuration.model';
import { HttpcallService } from './../../../assureclaims-common/src/lib/services/httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core'


@Injectable({
  providedIn: 'root'
})
export class AppService {
  constructor(private uxapicall: HttpcallService) { }

  getOrghTree(): Observable<any> {
    const request: IRequest = { url: '', methodtype: EMethod.GET };
    return this.uxapicall.get(request.url);
  }
}
