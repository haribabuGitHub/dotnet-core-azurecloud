import { Injectable } from '@angular/core';
import { IRequest, EMethod, ResourceRequestService, baseResourcePath, IDropdownOption, IDropdownProperties, EFieldsType, 
  ITextInputProperties, ICodeLookupProperties, ELookupType, Mode, GridMode, baseCodesPath, baseGridStatePath, IFieldsBaseProperties,
  ICheckboxProperties, IOrghLookupProperties, DefaultColumnSize ,DxcConfirmationDialogService, ICodes} from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup, FormControl, Validators } from '@angular/forms';
import { GridMapping, MappingStep, DxcField } from '../global360/models/template-mapping.model';

const global360ResourcePageId = 1470000;
@Injectable()
export class Global360DataService {
  global360Form: FormGroup;
  templateMappingForm: FormGroup;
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
  createTemplateMappingFormBuilder() {
    this.templateMappingForm = this.fb.group({
      crudGridList: new FormControl(''),
      template: new FormControl('')
    })
    return this.templateMappingForm;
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
  getEntityPath(href: string): string {
    return this._reqResource.createEnitiyPath(href);
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  get TreeRequestURL() {
    const TreeRequestURL = 'organisationhierarchy';
    return TreeRequestURL;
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
      disabled: false,
      readonly: false,
      treerequest: this.treeSourceRequest(),
      orghresourceRequest: this.createOrgHierResourceRequest(),
      orghStateRequest: this.createOrgHierRequest(),
      label: property + "Column",
      level: "DT",
      style: '',
      visible: true,
      required: required,
      name: property,
      valueProperty: property,
      removeiconarialabel: '',
      fieldType: EFieldsType.orghLookup,
      isApplyChangeEvent: true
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

  treeSourceRequest(): IRequest {
    let request: IRequest = {
      methodtype: EMethod.GET,
      url: this.getEntityPath(this.TreeRequestURL)
    }
    return request;
  }

  createOrgHierResourceRequest():IRequest {
    let _request: IRequest = {
      url: this.getResourcePath(baseResourcePath.replace('{pageid}', '1018')),
      methodtype: EMethod.GET
    };
    return _request;
  }
  
  createOrgHierRequest(): IRequest {
    let request: IRequest = {
      methodtype: EMethod.GET,
      url: this.getResourcePath(
        baseGridStatePath.replace('{gridid}', 'orghierarchyGridNew'))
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

  getSelectedValueColumn(dxcField: DxcField, data: GridMapping, step: MappingStep, resources: any): string {
    let selectedValue: any = '';

    if (!data.useDefault) {
      if (step && step.type && data.label) {
        switch (step.type.toLowerCase()) {
          case 'location': {
            selectedValue = resources[data.label].description;
            break;
          }

          case 'form': {
            selectedValue = data.label;
            break;
          }

          case 'contact': {
            selectedValue = data.label;
            break;
          }
        }
      }
      else {
        selectedValue = data.selectedValue;
      }
    }
    else {
      selectedValue = data.selectedValue;
      switch (dxcField.controlType.toLowerCase()) {
        case 'attachment':
        case 'orghierarchy':
        case 'code': {
          return (selectedValue as ICodes).shortCode + " " + (selectedValue as ICodes).desc
        }
        case 'text': {
          return selectedValue;
        }

        case 'checkbox': {
          return String(selectedValue);
        }

        case 'date':
        case 'time': {
          return resources.lblNotApplicable.description;
        }
        default:
          return selectedValue;
      }
    }

    return selectedValue;

  }

  validate(fields: IFieldsBaseProperties[], form: FormGroup, error: { isError: boolean, msg: string }, resources: any, 
    dxcFields: DxcField[], gridMappingData: GridMapping[], isEdit: boolean) {
    fields.forEach(field => {
      let fieldValue = form.get(field.name).value;
      switch (field.fieldType) {
        case EFieldsType.orghLookup:
        case EFieldsType.codeLookup: {
          if (!Object.keys(fieldValue).includes('id')) {
            error.isError = true;
            error.msg = resources.selectMappingValue.description + ' ' + resources.gridFieldsColumn.description;
          }
          break;
        }

        case EFieldsType.dropdown: {
          let fieldValueObj = fieldValue == '' ? '' : Object.assign({} , ...dxcFields.filter(x => x.fieldId == fieldValue));
          if (field.name == 'dxcfields') {
            if (!fieldValueObj) {
              error.isError = true;
              error.msg = resources.pleaseSelectOption.description.replace('Select', 'select') + ' ' + resources.gridFieldsColumn.description;
            }
            else {
              let stepsValue = form.get('steps').value;
              if (gridMappingData.findIndex(x => x.isSupplemental == (fieldValueObj as GridMapping).isSupplemental && x.fieldId == (fieldValueObj as GridMapping).fieldId) > -1 && !isEdit && (fieldValueObj as DxcField).controlType != 'attachment') {// && (fieldValue as DxcField).childObject) {
                error.isError = true;
                error.msg = resources.mappingExists.description + ' ' + resources.gridFieldsColumn.description;
              }
              else if ((fieldValueObj as DxcField).controlType && (fieldValueObj as DxcField).controlType.toLowerCase() == 'attachment' && stepsValue == 'N/A') {
                error.isError = true;
                error.msg = resources.msgNoUseDefaultWithAttachment.description;
              }
            }
          }
          else {
            if (!fieldValueObj) {
              error.isError = true;
              error.msg = resources.selectMappingValue.description + ' ' + resources.gridFieldsColumn.description;
            }
          }
          break;
        }

        case EFieldsType.textInput: {
          if (field.visible && !fieldValue) {
            error.isError = true;
            error.msg = resources.enterMappingValue.description + ' ' + resources.gridFieldsColumn.description;
          }
          break;
        }
      }
    })
  }

}