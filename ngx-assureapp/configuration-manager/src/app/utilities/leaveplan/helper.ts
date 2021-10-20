import { Injectable } from '@angular/core';
import { MessageService } from './../../message.service';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath} from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const leaveplanResourcePageId = 667;
@Injectable()
export class LeavePlanService {


  constructor(private _reqResource: ResourceRequestService, private messageService: MessageService) { }

  LoadLeavePlans(): Observable<any> {
    const _request: IRequest = {
      url: 'leaveplan',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  UpdateLeaveHistory(objCodeRel): Observable<any> {
    const _request: IRequest = {
      url: 'leaveplan/updateleavehistory',
      methodtype: EMethod.POST ,
      body: objCodeRel     
    };
    return this._reqResource.utilityResource(_request);
  }

  UpdateLeaveRecords(objCodeRel): Observable<any> {
    const _request: IRequest = {
      url: 'leaveplan/updateleaverecords',
      methodtype: EMethod.POST,
      body: objCodeRel     
    };
    return this._reqResource.utilityResource(_request);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', leaveplanResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }  
}