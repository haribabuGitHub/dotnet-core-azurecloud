import { Injectable } from '@angular/core';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath, IDropdownOption, IDropdownProperties, EFieldsType, 
  ITextInputProperties, ICodeLookupProperties, ELookupType, Mode, GridMode, baseCodesPath, 
  ICheckboxProperties, IOrghLookupProperties, DefaultColumnSize ,DxcConfirmationDialogService} from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';

const global360ResourcePageId = 1470000;
@Injectable()
export class Global360DataService {
  global360Form: FormGroup;
  constructor(private _reqResource: ResourceRequestService,
    private fb: FormBuilder,
    private confirmationDialogService: DxcConfirmationDialogService) { }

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

  getExistingTemplateMapping(templateId){
    const _request: IRequest = {
      url: 'Global360/templates/'+ templateId,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request).toPromise();
  }

  getExistingTemplate(templateId){
    const _request: IRequest = {
      url: 'Global360/360templates/'+ templateId,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request).toPromise();
  }

  deleteTemplate(templateId: number): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/templates/' + templateId,
      methodtype: EMethod.DELETE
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

  getRmaFieldList(rmaField){
    const _request: IRequest = {
      url: 'Global360/fields/'+ rmaField,
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request).toPromise();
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

  saveTemplate(templateObj): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/templates',
      methodtype: EMethod.POST,
      body: templateObj
    };
    return this._reqResource.utilityResource(_request);
  }

  updateTemplate(templateObj): Observable<any> {
    const _request: IRequest = {
      url: 'Global360/templates/'+templateObj.templateId,
      methodtype: EMethod.PUT,
      body: templateObj
    };
    return this._reqResource.utilityResource(_request);
  }

  
  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  createDropdownField(property: string, options: IDropdownOption[], required: boolean, label: string = ''): IDropdownProperties {
    let field: IDropdownProperties = {
      theme: 'light',
      multiple: false,
      valueProperty: property,
      viewValue: property + "Column",
      disableRipple: false,
      iconPosition: '',
      margin: '',
      disabled: false,
      readonly: false,
      label: property + "Column",
      style: '',
      visible: true,
      required: required,
      name: property,
      options: options,
      fieldType: EFieldsType.dropdown,
      isApplyChangeEvent: true,
    }

    return field;
  }

  createOrgHierarchyLookupField(property: string, required: boolean): IOrghLookupProperties {
    let field: IOrghLookupProperties = {
      lookupType: ELookupType.SINGLE,
      mode: Mode.GRID,
      gridMode: GridMode.MODAl,
      key: property,
      topnode: [],
      disabled: true,
      readonly: false,
      treerequest: this.createOrgHierRequest(),
      orghresourceRequest: this.createOrgHierRequest(),
      orghStateRequest: this.createOrgHierRequest(),
      label: property + "Column",
      style: '',
      visible: true,
      required: required,
      name: property,
      valueProperty: property,
      removeiconarialabel: '',
      fieldType: EFieldsType.orghLookup
    }

    return field;
  }

  createTextInputField(property: string, required: boolean, visible: boolean = true): ITextInputProperties {
    let nameField: ITextInputProperties = {
      theme: 'light',
      valueProperty: property,
      margin: '',
      disabled: false,
      readonly: false,
      label: property + "Column",
      style: '',
      visible: visible,
      required: required,
      name: property,
      fieldType: EFieldsType.textInput,
      invalid: false,
      multiline: false,
      columnSize:DefaultColumnSize
    };

    return nameField;
  }

  createCodeLookupField(property: string, codestable: string, required: boolean, label: string = '') {
    let field: ICodeLookupProperties = {
      lookupType: ELookupType.SINGLE,
      mode: Mode.GRID,
      gridMode: GridMode.MODAl,
      key: property,//"deductibleReserveTypeId",
      codeRequest: this.createCodesRequest(codestable),
      disabled: false,
      readonly: false,
      label: property + "Column",
      style: '',
      visible: true,
      required: required,
      name: property,
      valueProperty: property,
      fieldType: EFieldsType.codeLookup,
      isApplyChangeEvent: true
    }

    return field;
  }

  createCheckboxField(property: string, required: boolean = false, checked: boolean = false): ICheckboxProperties {
    let field: ICheckboxProperties = {
      theme: 'light',
      valueProperty: property,
      disableRipple: false,
      margin: '',
      size: '',
      id: '',
      disabled: false,
      readonly: false,
      label: property + "Column",
      style: '',
      visible: true,
      required: required,
      name: property,
      fieldType: EFieldsType.checkbox,
      value: property,
      checked: checked,
      arialabelledby: '',
      labelPosition: ''
    }

    return field;
  }

  createCodesRequest(codestable: string): IRequest {
    let request: IRequest = {
      methodtype: EMethod.GET,
      url: this.getCodesPath(baseCodesPath.replace('{codetable}', codestable))
    }

    return request;
  }

  createOrgHierRequest(): IRequest {
    let request: IRequest = {
      methodtype: EMethod.GET,
      url: ''
    }

    return request;
  }

  getGlobalNetTemplates() {
    const _request: IRequest = {
      url: 'Global360/360Templates',
      methodtype: EMethod.GET
    }
    return this._reqResource.claimResource(_request).toPromise();
  }

  confirmationDialog(options: any) {
    this.confirmationDialogService.confirm(options);
    return this.confirmationDialogService.confirmed();
  }

}