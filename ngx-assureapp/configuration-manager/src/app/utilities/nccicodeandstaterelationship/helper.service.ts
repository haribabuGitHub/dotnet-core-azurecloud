import { FormGroup, FormBuilder, FormControl } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import {
  ResourceRequestService, baseResourcePath,
  IRequest, EMethod
} from '@dxc-technology/halstack-angular';

const utilitiesResourcePageId = 645;


@Injectable()
export class NcciAndStateRelationshipService {
  claimsForm: FormGroup;

  constructor(private _reqResource: ResourceRequestService,
    private fb: FormBuilder) { }
  createFormBuilder() {
    this.claimsForm = this.fb.group({
      ncciMapping:'',
      allState:false,
      primaryCodeIds:[[]],
      secondaryCodeId:[[]],
      primaryCodeDesc:'',
      secondaryCodeDesc:'', 
      secondaryToPrimary: false,
      relationshipTypeId:[],
      relationshipSubType:[],
      relationTypeId : [],
      relationTypeSubId : [],
      mappingList:[[]],
      effectiveDate:'',
      expirationDate:'',
      ncci:new FormControl(''),
    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
    this.claimsForm.controls.ncci.patchValue(value._embedded.ncci);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', utilitiesResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getNcciStateMappings(ncciCodeMappingGetRequest: IRequest): Observable<any> {
    return this._reqResource.utilityResource(ncciCodeMappingGetRequest);
  }

  getRelationTypes(): Observable<any> {
    const _request: IRequest = {
      url: 'nccistatemappings/relationshiptypes',
      methodtype: EMethod.GET,
    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
}
