import { Injectable } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MessageService } from './../../message.service';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath, baseCodesPath, baseGridStatePath } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';

const maintenancemodeResourcePageId = 666;
@Injectable()
export class MaintenanceModeService {


  constructor(private _reqResource: ResourceRequestService, private messageService: MessageService) { }

  GetMaintenance(): Observable<any> {
    const _request: IRequest = {
      url: 'maintenancemode',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  SaveMaintenanceStatus(objCodeRel): Observable<any> {
    const _request: IRequest = {
      url: 'maintenancemode',
      methodtype: EMethod.POST,
      body: objCodeRel
    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  get ResourceRequestURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get BaseGridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', maintenancemodeResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  validateform(formgroup: FormGroup, resources: any
  ): Object {
    let isValidFormObj = { isValidForm: true, currentSelection: {} };
    if (formgroup.controls.maintenanceModeSetting.value) {
      if (formgroup.controls.unAuthMsg.value == "") {
        this.messageService.Error(resources.msgvalidationunauthmsg.description, '', 'maintenanceModeSetting');
        isValidFormObj.isValidForm = false;
      }
      if (formgroup.controls.authUsersList.value.length <= 0) {
        this.messageService.Error(resources.msgvalidationauthoriseduser.description, '', 'maintenanceModeSetting');
        isValidFormObj.isValidForm = false;
      }
    }
    return isValidFormObj;
  }
}