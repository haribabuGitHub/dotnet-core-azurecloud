import { Injectable } from '@angular/core';
import { List } from 'immutable';
import { IRequest, EMethod, ResourceRequestService,baseResourcePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup } from '@angular/forms';

const thirdPartySetupResourcePageId = "302";

@Injectable()
export class ThirdPartySetupDataService {

    constructor(private _reqResource: ResourceRequestService) { }

    Thirdpartysetup(): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    SaveThirdpartysetup(objCodeRel): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup',
            methodtype: EMethod.POST,
            body: objCodeRel
        };
        return this._reqResource.utilityResource(_request);
    }

    RemoveThirdpartysetup(id): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/' + id,
            methodtype: EMethod.DELETE,
        };
        return this._reqResource.utilityResource(_request);
    }


    Processcodemapping(processId): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/processcodemapping/processid/' + processId,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    SaveProcesscodemapping(processId, processCode): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/processcodemapping/processid/' + processId,
            methodtype: EMethod.POST,
            body: processCode
        };
        return this._reqResource.utilityResource(_request);
    }

    RemoveProcesscodemapping(processId, processCode): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/processcodemapping/processid/' + processId,
            methodtype: EMethod.DELETE,
            body: processCode
        };
        return this._reqResource.utilityResource(_request);
    }


    GetTPA(): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/tpa',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }


    GetProgessTypesData(processid): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/' + processid,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    GetTpaImportTypeData(processid,  tpavalue): Observable<any> {
        var urlg = 'thirdpartysetup/' + processid + '/tpaimport/'  + tpavalue;
        const _request: IRequest = {
            url: urlg,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }
    GetCodeListTypeData(processid, codelistid, tpavalue): Observable<any> {
        var urlg = tpavalue > 0 || tpavalue != "" ? 'thirdpartysetup/' + processid + '/codelist/' + codelistid + '/' + tpavalue :
            'thirdpartysetup/' + processid + '/codelist/' + codelistid
        const _request: IRequest = {
            url: urlg,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    GetRMCodeTypeData(processid, codelistid, rmcodeid, tpavalue): Observable<any> {
        var urlg = tpavalue > 0 || tpavalue != "" ? 'thirdpartysetup/' + processid + '/codelist/' + codelistid + '/rmcode/' + rmcodeid + '/' + tpavalue :
            'thirdpartysetup/' + processid + '/codelist/' + codelistid + '/rmcode/' + rmcodeid
        const _request: IRequest = {
            url: urlg,
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }


    SaveThirdPartyCodeMapping(mappedCodes): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/tpa',
            methodtype: EMethod.POST,
            body: mappedCodes
        };
        return this._reqResource.utilityResource(_request);
    }

    RemoveTPACodeMapping(tpaMapping): Observable<any> {
        const _request: IRequest = {
            url: 'thirdpartysetup/tpa',
            methodtype: EMethod.DELETE,
            body: tpaMapping
        };
        return this._reqResource.utilityResource(_request);
    }

    getResource(): Observable<any> {
        const _request: IRequest = {
          url: baseResourcePath.replace('{pageid}', thirdPartySetupResourcePageId.toString()),
          methodtype: EMethod.GET
        };
        return this._reqResource.multiLingualResource(_request);
    }


  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
}