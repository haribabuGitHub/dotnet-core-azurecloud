import { Injectable } from '@angular/core';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath } from './../../../../dxc-claims-lib';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';

const global360ResourcePageId = 1470000;
@Injectable()
export class Global360DataService {
  global360Form: FormGroup;
  constructor(private _reqResource: ResourceRequestService,
    private fb: FormBuilder) { }

  createFormBuilder() {
    this.global360Form = this.fb.group({
      addNew: new FormControl('', Validators.required),
      query: new FormControl('')
    });

    return this.global360Form;
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', global360ResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  getTemplateList(): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/templates',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getBrandList(): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/360brands',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  get360TemplateList(brandObj): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/360templates',
      methodtype: EMethod.POST,
      body: brandObj
    };
    return this._reqResource.utilityResource(_request);
  }

  get360TemplateSteps(templateStepsInputObj): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/RequestForEvidence',
      methodtype: EMethod.POST,
      body: templateStepsInputObj
    };
    return this._reqResource.utilityResource(_request);
  }

  saveGlobal360TemplateMapping(InputObj): Observable<any> {
    const _request: IRequest = {
      url: '',
      methodtype: EMethod.POST
    };
    return this._reqResource.utilityResource(_request);
  }

  getRmaFieldList(rmaField): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/fields/'+ rmaField,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
  
  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getSettings(): Observable<any> {
    const _request: IRequest = {
      url: 'resource/formats',
      methodtype: EMethod.GET
    };
    return this._reqResource.claimAPIResource(_request);
  }

  getMeetingFrom360(parentname,refernceid): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/meetings/' + parentname + '/' + refernceid,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }
 
  getTemplateListforRecord(parentname,refernceid): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/'+ parentname + '/' + refernceid + '/Templates',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  submitRequestForEvidenceforRecord(parentname,refernceid,evidenceInputObj): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/'+ parentname + '/' + refernceid + '/RequestForEvidence',
      methodtype: EMethod.POST,
      body: evidenceInputObj
    };
    return this._reqResource.utilityResource(_request);
  }

  createMeeting(meetingInputObj,parentname,refernceid): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/'+ parentname + '/' + refernceid + '/meetings',
      methodtype: EMethod.POST,
      body: meetingInputObj
    };
    return this._reqResource.utilityResource(_request);
  }

}