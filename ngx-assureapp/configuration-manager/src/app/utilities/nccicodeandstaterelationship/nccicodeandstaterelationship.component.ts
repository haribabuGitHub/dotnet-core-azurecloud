import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import { NcciAndStateRelationshipService } from './helper.service';
import { MessageService, ConfigurationsetupService, IRequest, EMethod, ICodeLookupProperties, ELookupType, Mode, GridMode, baseCodesPath, EFieldsType, IDateProperties, IFieldsBaseProperties, EAction, ICheckboxProperties, Button} from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';

const NcciCodeMappingCreateRequest: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body: [],
};
const NcciCodeMappingEditRequest: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};
const NcciCodeMappingGetRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const NcciCodeMappingDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const NcciClassCodesRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const StateCodesRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-nccicodeandstaterelationship',
  templateUrl: './nccicodeandstaterelationship.component.html',
  styleUrls: ['./nccicodeandstaterelationship.component.scss']
})
export class NccicodeandstaterelationshipComponent implements OnInit {
  resources: any;
  getsettingsSubscription: Subscription;
  getResourcesSubscription: Subscription;
  public claimsForm: FormGroup;
  relationTypeList: List<any>;
  relationTypeId: number;
  relationTypeSubId: number;
  initialRelationTypeSubId: number;
  selectedRelationTypeSubId: number;
  relationSubTypeList: List<any>;
  ncciCodeMappingCreateRequest = NcciCodeMappingCreateRequest;
  ncciCodeMappingEditRequest = NcciCodeMappingEditRequest;
  ncciCodeMappingDeleteRequest = NcciCodeMappingDeleteRequest;
  ncciCodeMappingGetRequest = NcciCodeMappingGetRequest;
  ncciClassCodesRequest = NcciClassCodesRequest;
  stateCodesRequest = StateCodesRequest;
  upsertFields: List<IFieldsBaseProperties> = List([
  ]);
  message: { [key: string]: string };
  gridToolbarList: List<Button>;
  columns: Array<string>;
  getRelationsipTypesSubscription: Subscription;
  formatColumns = {
    "effectiveDate": {
      "type": "date",
      "format": "MM/dd/yyyy"
    },
    "expirationDate": {
      "type": "date",
      "format": "MM/dd/yyyy"
    }
  }
  constructor(private fb: FormBuilder,
    private helper: NcciAndStateRelationshipService,
    private messageService: MessageService,
    private config: ConfigurationsetupService) { 

    this.ncciCodeMappingCreateRequest.url = this.helper.getUtilityPath('nccistatemappings');
    this.ncciCodeMappingEditRequest.url = this.helper.getUtilityPath('nccistatemappings');
    this.ncciCodeMappingDeleteRequest.url = this.helper.getUtilityPath('nccistatemappings/{rowId}');

    let url = '';
      url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'NCCI_CLASS_CODE'))
      this.ncciClassCodesRequest.url = url; 
      url = '';
      url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'STATES'))
      this.stateCodesRequest.url = url;
    }


  ngOnInit() {
    this.columns = ['primaryCodeDesc', 'secondaryCodeDesc','effectiveDate','expirationDate'];
    this.claimsForm = this.helper.createFormBuilder();
    this.getResourcesSubscription = this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.deleteSuccess.description,
        primaryCodeDesc: this.resources.lblprimaryCodeDesc.description,
        secondaryCodeDesc: this.resources.lblsecondaryCodeDesc.description,
        allState: this.resources.lblallState.description,
        effectiveDate: this.resources.lbleffectiveDate.description,
        expirationDate: this.resources.lblexpirationDate.description,
        validateprimaryCodeDesc: this.resources.lblprimaryCodeDescReq.description,
        validatesecondaryCodeDesc: this.resources.lblsecondaryCodeDescReq.description,
        validateeffectiveDate: this.resources.lbleffectiveDateReq.description,
        validateexpirationDate: this.resources.lblexpirationDateReq.description,
      }
    });
    this.getRelationsipTypesSubscription = this.helper.getRelationTypes().subscribe((response) =>{
    this.bindControl(response);
    });

    if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal) {
      this.formatColumns.effectiveDate.format = this.config.configservice.Settings.userlocal["dateFormat"];
      this.formatColumns.expirationDate.format = this.config.configservice.Settings.userlocal["dateFormat"];
    }

    this.effectiveDateField.format = this.formatColumns.effectiveDate.format;
    this.expirationDateField.format = this.formatColumns.expirationDate.format;

    this.upsertFields= List([
      this.primaryCodeDescMultiField,  
      this.primaryCodeDescSingleField,  
      this.primaryAllStateField,
      this.secondaryCodeDescSingleField,   
      this.secondaryCodeDescMultiField, 
      this.effectiveDateField,
      this.expirationDateField,
    ]);
  }

  bindControl(response) {
    this.relationTypeList = response.relationshipType;
    this.claimsForm.get('relationTypeId').setValue(response.relationshipType[0].value);
    this.claimsForm.get('relationshipTypeId').setValue(response.relationshipType[0].value);
    this.relationSubTypeList= response.relationshipSubType;
    this.initialRelationTypeSubId = response.relationshipSubType[0].value;
    this.claimsForm.get('relationTypeSubId').setValue(this.initialRelationTypeSubId);

    this.ncciCodeMappingGetRequest.params = new HttpParams()
    .set('RelationTypeCode','NCCTOST')
    .set('RelationTypeid', response.relationshipType[0].value)

    this.ncciCodeMappingCreateRequest.params = new HttpParams()
    .set('RelationTypeid', response.relationshipType[0].value)
    this.ncciCodeMappingGetRequest.url = 'nccistatemappings';

    this.getsettingsSubscription = this.helper.getNcciStateMappings(this.ncciCodeMappingGetRequest).subscribe((response) => {
      this.helper.setFormBuilder(response);
      if (response._embedded._options && response._embedded._options.links) {
        response._embedded._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.setGridToolbar();
          }
        });
      }
    });
  }

  onSelectedRelationSubTypeChange(id){
    if(id != this.initialRelationTypeSubId)
    {
      this.primaryCodeDescSingleField.visible = false;
      this.primaryAllStateField.visible = false;  
      this.secondaryCodeDescMultiField.visible = false;
      this.primaryCodeDescMultiField.visible = true;
      this.secondaryCodeDescSingleField.visible = true;
      this.secondaryCodeDescSingleField.disabled = false;
    }
    else
    {
      this.primaryCodeDescMultiField.visible = false;
      this.secondaryCodeDescSingleField.visible = false;
      this.primaryCodeDescSingleField.visible = true;
      this.primaryAllStateField.disabled = false;
      this.primaryAllStateField.visible = true;  
      this.secondaryCodeDescMultiField.visible = true;
      this.secondaryCodeDescMultiField.required = true;
      this.secondaryCodeDescMultiField.disabled  = false;
    }
    this.upsertFields= List([
      this.primaryCodeDescMultiField,  
      this.primaryCodeDescSingleField,  
      this.primaryAllStateField,
      this.secondaryCodeDescSingleField,   
      this.secondaryCodeDescMultiField, 
      this.effectiveDateField,
      this.expirationDateField,
    ]);
    this.claimsForm.get('relationTypeSubId').setValue(id);
  };

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        this.getRelationsipTypesSubscription = this.helper.getRelationTypes().subscribe((response) =>{
        this.bindControl(response);});
        this.claimsForm.get('relationTypeSubId').setValue(this.initialRelationTypeSubId);
        this.onSelectedRelationSubTypeChange(this.initialRelationTypeSubId);
          break;
        case EAction.EDIT:
          this.primaryCodeDescMultiField.visible = false;
          this.secondaryCodeDescMultiField.visible =false;
          this.primaryCodeDescSingleField.visible =true; 
          this.secondaryCodeDescSingleField.visible = true; 
          if(obj.data.allState == true)
          {
            this.primaryAllStateField.visible = true;
            this.primaryAllStateField.disabled = true;
            this.secondaryCodeDescSingleField.disabled = true;
          }
          else
          {
            this.primaryAllStateField.visible = false;
          }
          this.upsertFields= List([
            this.primaryCodeDescMultiField,  
            this.primaryCodeDescSingleField,  
            this.primaryAllStateField,
            this.secondaryCodeDescSingleField,   
            this.secondaryCodeDescMultiField, 
            this.effectiveDateField,
            this.expirationDateField,
          ]);
          break;
        case EAction.CHANGE:
          if (form.controls && form.controls.allState.value == true) {
            this.secondaryCodeDescMultiField.disabled = true;
            this.secondaryCodeDescMultiField.required = false;
          }
          else{
            this.secondaryCodeDescMultiField.disabled = false;
            this.secondaryCodeDescMultiField.required = true;
          }
          this.upsertFields= List([
            this.primaryCodeDescMultiField,  
            this.primaryCodeDescSingleField,  
            this.primaryAllStateField,
            this.secondaryCodeDescSingleField,   
            this.secondaryCodeDescMultiField, 
            this.effectiveDateField,
            this.expirationDateField,
          ]);
          break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
      break;   
      case EAction.ONPANELCLOSE:
        this.claimsForm.get('relationTypeSubId').setValue(this.initialRelationTypeSubId);
        this.onSelectedRelationSubTypeChange(this.initialRelationTypeSubId);
        break;
    }
  };

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (Object.keys(form.value[this.primaryCodeDescMultiField.name])?.length == 0 && this.primaryCodeDescMultiField.visible == true) {
      error.isError = true;
      error.msg = this.resources.lblprimaryCodeDescReq.description;
    }
    else if (Object.keys(form.value[this.secondaryCodeDescSingleField.name])?.length == 0 && this.secondaryCodeDescSingleField.visible == true) {
      error.isError = true;
      error.msg = this.resources.lblsecondaryCodeDescReq.description;
    }
    else if (Object.keys(form.value[this.primaryCodeDescSingleField.name])?.length == 0 && this.primaryCodeDescSingleField.visible == true) {
      error.isError = true;
      error.msg = this.resources.lblprimaryCodeDescReq.description;
    }
    else if (Object.keys(form.value[this.secondaryCodeDescMultiField.name])?.length == 0 && form.value.allState == false && this.secondaryCodeDescMultiField.visible == true) {
      error.isError = true;
      error.msg = this.resources.lblsecondaryCodeDescReq.description;
    }
  }

  primaryCodeDescMultiField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "primaryCodeId",
    codeRequest: this.ncciClassCodesRequest,
    disabled: false,
    readonly: false,
    label: 'primaryCodeDesc',
    style: '',
    visible: false,
    required: true,
    name: 'primaryCodeIds',
    valueProperty: 'primaryCodeIds',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  secondaryCodeDescSingleField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "secondaryCodeId",
    codeRequest: this.stateCodesRequest,
    disabled: false,
    readonly: false,
    label: 'secondaryCodeDesc',
    style: '',
    visible: false,
    required: true,
    name: 'secondaryCodeId',
    valueProperty: 'secondaryCodeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  primaryCodeDescSingleField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "primaryCodeId",
    codeRequest: this.ncciClassCodesRequest,
    disabled: false,
    readonly: false,
    label: 'primaryCodeDesc',
    style: '',
    visible: true,
    required: true,
    name: 'primaryCodeId',
    valueProperty: 'primaryCodeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  primaryAllStateField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'allState',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'allState',
    style: '',
    visible: true,
    required: false,
    name: 'allState',
    fieldType: EFieldsType.checkbox,
    value: 'allState',
    checked: false,
    arialabelledby: '',
    labelPosition: '',
  };

  secondaryToPrimaryField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'secondaryToPrimary',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'secondaryToPrimary',
    style: '',
    visible: false,
    required: false,
    name: 'secondaryToPrimary',
    fieldType: EFieldsType.checkbox,
    value: 'secondaryToPrimary',
    checked: false,
    arialabelledby: '',
    labelPosition: '',
  };

  secondaryCodeDescMultiField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "secondaryCodeId",
    codeRequest: this.stateCodesRequest,
    disabled: false,
    readonly: false,
    label: 'secondaryCodeDesc',
    style: '',
    visible: true,
    required: true,
    name: 'secondaryCodeIds',
    valueProperty: 'secondaryCodeIds',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  };

  effectiveDateField: IDateProperties = {
    theme: 'light',
    valueProperty: 'effectiveDate',
    disableRipple: false,
    margin: '',
    disabled: false,
    readonly: false,
    label: 'effectiveDate',
    style: '',
    visible: true,
    required: true,
    name: 'effectiveDate',
    fieldType: EFieldsType.dxcDate,
    invalid: false,
    format:'MM/dd/yyyy',
    iconSrc:'assets/calendar.svg'
  };

  expirationDateField: IDateProperties = {
    theme: 'light',
    valueProperty: 'expirationDate',
    disableRipple: false,
    margin: '',
    disabled: false,
    readonly: false,
    label: 'expirationDate',
    style: '',
    visible: true,
    required: true,
    name: 'expirationDate',
    fieldType: EFieldsType.dxcDate,
    invalid: false,
    format:'MM/dd/yyyy',
    iconSrc:'assets/calendar.svg'
  };

  private setGridToolbar() {
    let globalResources = this.config.configservice.Resources;
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.ncciCodeMappingCreateRequest,
      order: 0,
      accessKey: "c"
    },
    {
      rel: 'edit',
      title: this.config.configservice.Resources?.gridRowEdit?.description,
      iconName: 'mode_edit',
      label: this.config.configservice.Resources?.gridRowEdit?.description,
      request: this.ncciCodeMappingEditRequest,
      order: 2,
      accessKey: "e"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.ncciCodeMappingDeleteRequest,
      order: 3,
      accessKey: "d"
    },
    {   
      rel: 'reload',
      title: this.config.configservice.Resources?.tltrefresh?.description,
      iconName: 'restore',
      label: this.config.configservice.Resources?.tltrefresh?.description,
      order: 4,
      accessKey: "r"
    }]);
  }
}

