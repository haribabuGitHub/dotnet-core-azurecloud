import { Injectable } from '@angular/core';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const coderelationResourcePageId = 287;
@Injectable()
export class CodeRelationDataService {

    constructor(private _reqResource: ResourceRequestService) { }

    CodeRelationships(): Observable<any> {
        const _request: IRequest = {
            url: 'coderelationships',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }


    GetRelationshipType(relatioshiptypeid): Observable<any> {
        const _request: IRequest = {
            url: 'coderelationships/' + relatioshiptypeid,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }


    GetCodeListTypes(relatioshiptypeid, relatioshipsubtypeid): Observable<any> {
        const _request: IRequest = {
            url: 'coderelationships/' + relatioshiptypeid + "/relatioshipsubtype/" + relatioshipsubtypeid,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }



    GetAvailableComponents(relatioshiptypeid, relatioshipsubtypeid, codeid): Observable<any> {
        const _request: IRequest = {
            url: 'coderelationships/' + relatioshiptypeid + '/relatioshipsubtype/' + relatioshipsubtypeid + "/codetype/" + codeid,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    SaveCodeRelationships(objCodeRel): Observable<any> {
        const _request: IRequest = {
            url: 'coderelationships',
            methodtype: EMethod.POST,
            body: objCodeRel
        };
        return this._reqResource.utilityResource(_request);
    }

    getResource(): Observable<any> {
        const _request: IRequest = {
          url: baseResourcePath.replace('{pageid}', coderelationResourcePageId.toString()),
          methodtype: EMethod.GET
        };
        return this._reqResource.multiLingualResource(_request);
      }
}