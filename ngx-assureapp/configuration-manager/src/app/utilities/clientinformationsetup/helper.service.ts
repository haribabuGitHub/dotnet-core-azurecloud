import { List } from 'immutable';
import { FormGroup, FormBuilder } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { MatTabGroup } from '@angular/material/tabs';
import { baseCodesPath, ResourceRequestService, baseResourcePath, baseGridStatePath, IRequest, EMethod, MessageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { zipValidator } from '../../shared/validator/zip-validator';
import { phoneValidator } from '../../shared/validator/phone-validator';
import { taxValidator } from '../../shared/validator/tax-validator';
const utilitiesResourcePageId = 555;

@Injectable()
export class ClientInformationSetupService {
  claimsForm: FormGroup;

  constructor(private _reqResource: ResourceRequestService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private fb: FormBuilder) { }

  createFormBuilder() {
    this.claimsForm = this.fb.group({
      accountingContact: [''],
      accountingTitle: [''],
      address1: [''],
      address2: [''],
      city: [''],
      clientName: [''],
      clientStatus: [''],
      dataEntryContact: [''],
      dataEntryTitle: [''],
      deptMgrContact: [''],
      deptMgrTitle: [''],
      distributionMedia: [[]],
      doingBusinessAs: [''],
      errors: [],
      essp: [0],
      fax: ['', { validators: phoneValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      hardware: [''],
      installationDate: [''],
      legalName: [''],
      phone: ['', { validators: phoneValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      primaryContact: [''],
      primaryTitle: [''],
      printer: [''],
      product: [''],
      reportingContact: [''],
      reportingTitle: [''],
      rowId: [0],
      secondaryContact: [''],
      secondaryTitle: [''],
      state: [''],
      support: ['', { validators: phoneValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      taxId: [0, { validators: taxValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      version: [''],
      zip: ['', { validators: zipValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      mmseaMedicareList: [[]],
      lineOfBusinessOptionsList: [[]],
      secondLobOptionsList: [[]],
    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }

  getResource(): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', utilitiesResourcePageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

  get CodeGridRequestURL() {
    const CodeGridRequestURL = baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE');
    return CodeGridRequestURL;
  }

  get ResourceRequestURL() {
    const ResourceRequestURL = baseResourcePath;
    return ResourceRequestURL;
  }

  get BaseGridStateURL() {
    const BaseGridStatePath = baseGridStatePath;
    return BaseGridStatePath;
  }

  saveInformation(setting): Observable<any> {
    const request: IRequest = {
      url: 'clientinformationsetup',
      methodtype: EMethod.PUT,
      body: setting
    };
    return this._reqResource.utilityResource(request);
  }

  getInformation(): Observable<any> {
    const _request: IRequest = {
      url: 'clientinformationsetup',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  validateform(formgroup: FormGroup, resources: any, tabGroup?: MatTabGroup): Object {
    let isValidFormObj = { isValidForm: true, currentSelection: {} };
    return isValidFormObj;
  }

  tabSectionFocus = (key: string) => {
    let selectedSectionNameObj;
    switch (key) {
    }
    return selectedSectionNameObj;
  }

  getClientInformationList(resource) {
    const clientInformationList = List<any>([
      { name: 'clientInformation', title: resource.lblSectionClientInformation.description },
      { name: 'contactInformation', title: resource.lblSectionContactInformation.description },
      { name: 'mmseaMedicare', title: resource.lblSectionMmseaMedicare.description },
    ]);
    return clientInformationList;
  }
}
