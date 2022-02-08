import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IRequest, EMethod,  ResourceRequestService, baseResourcePath, baseGridStatePath, ELookupType } from '@dxc-technology/halstack-angular';
import { FormBuilder, FormControl } from '@angular/forms';


const actLogPageId = 670;
@Injectable({
  providedIn: 'root'
})
export class HelperService {

  get gridStateURL() {
    return baseGridStatePath;
  }

  get resourceURL() {
    return baseResourcePath;
  }

  constructor(public _reqResource: ResourceRequestService,private fb: FormBuilder) { }

  getGridRequest(searchModel: any) {    
    let retrunValue = {
      stateRequest: {
        methodtype: EMethod.GET,
        url: this.getResourcePath(this.gridStateURL.replace('{gridid}', ('hippaActivityLogGrid')))
      },
      resourceRequest: {
        methodtype: EMethod.GET,
        url: this.getResourcePath(this.resourceURL.replace('{pageid}', actLogPageId.toString()))
      },
      dataRequest: {
        methodtype: EMethod.GET,
        url: this._reqResource.createUtiltyPath('activitylogs/search') + this.getQueryString(searchModel)
      },
      serverFilter: false,
      serverSort: false,
      node: "row",
      type: ELookupType.SINGLE
    }
    return retrunValue;
  }

  initiateForm(){
    return this.fb.group({
      patientFirstName:[''],
      patientLastName:[''],
      fromDate:[''],
      toDate:[''],
      operation:[0],
      accessType:[0],
      userLogin:[0],
      firstTime:'',
      pageNumber:'',
      operations:[[]],
      accesstypes:[[]],
      userLogins:[[]],
      errors:[[]],
      _options:[[]],
    });
  }
  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }
  
  getResource(): Observable<any> {
  const _request: IRequest = {
    url: baseResourcePath.replace('{pageid}', actLogPageId.toString()),
    methodtype: EMethod.GET
  };
  return this._reqResource.multiLingualResource(_request);
  }

  ActLivityLogsParameters(): Observable<any> {
    const _request: IRequest = {
        url: 'activitylogs/parameters',
        methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  private getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  private getQueryString(searhModel:any){
    return '?patientfirstname='+searhModel.patientFirstName+'&patientlastname='+searhModel.patientLastName+'&operation='+searhModel.operation
          +'&accesstype='+searhModel.accessType+'&alpha='+searhModel.userLogin+'&fromdate='+searhModel.fromDate
          +'&todate='+searhModel.toDate;
  }
}
