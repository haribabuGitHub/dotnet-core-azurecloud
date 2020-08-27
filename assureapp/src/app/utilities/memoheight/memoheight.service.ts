import { Method } from 'ag-grid-community/dist/lib/widgets/componentAnnotations';
import { ResourceRequestService } from './../../core/services/service-request.service';
import { Observable } from 'rxjs';
import { HttpcallService, ConfigurationsetupService, IRequest, EMethod, baseResourcePath } from 'assureclaims-common';
import { Injectable } from '@angular/core';
const utilitiesResourcePageId = 574;

@Injectable()
export class MemoHeightService {

  constructor(private _reqResource: ResourceRequestService) { 
  
  }
  
  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', utilitiesResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }


}
