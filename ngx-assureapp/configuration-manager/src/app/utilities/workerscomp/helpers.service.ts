import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const pageId = 996;

@Injectable({
  providedIn: 'root'
})
export class WorkersCompTransMappingService {

  constructor(private _reqResource: ResourceRequestService) { }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', pageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  getWorkersCompDetails(): Observable<any> {
    const _request: IRequest = {
        url: 'workerscomptransmapping',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
  getJurisdictionDetails(selectedJurisdiction): Observable<any> {
    const _request: IRequest = {
        url: 'workerscomptransmapping?selectedJurisdiction='+ selectedJurisdiction,
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  saveWorkersCompTransMapping(benefitTypeId, transactionTypeId, jurisdictionId): Observable<any>{
    const _request: IRequest ={
      url: 'workerscomptransmapping',
      methodtype: EMethod.POST,
      body: {
        'WCBenefitTypeId' : benefitTypeId,
        'WCTransactionTypeId' :transactionTypeId,
        'WCJurisdictionId' :jurisdictionId
      }
    }
    return this._reqResource.utilityResource(_request);
  }
}
