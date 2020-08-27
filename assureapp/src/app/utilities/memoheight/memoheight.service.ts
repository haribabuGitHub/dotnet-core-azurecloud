import { Method } from 'ag-grid-community/dist/lib/widgets/componentAnnotations';
import { ResourceRequestService } from './../../core/services/service-request.service';
import { Observable } from 'rxjs';
import { HttpcallService, ConfigurationsetupService, IRequest, EMethod } from 'assureclaims-common';
import { Injectable } from '@angular/core';

@Injectable()
export class MemoHeightService {

  constructor(private _reqResource: ResourceRequestService) { }


}
