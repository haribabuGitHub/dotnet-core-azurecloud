import { Component, OnInit, Input, ChangeDetectorRef, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { Global360DataService } from './../../helper.service';
import { MessageService } from './../../../../message.service';
import { IFieldsBaseProperties, EFieldsType, EAction, IDropdownOption, ICodes,IRequest, EMethod,
   IDropdownProperties,ConfigurationsetupService, Button, LoaderService} from '@dxc-technology/halstack-angular';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { HttpClient } from '@angular/common/http';
import { GridMapping, TemplateMapping } from '../../models/template-mapping.model';
import {Template} from '../../models/template.model';
import { Contact } from '../../models/contact.model';
import { MappingStep } from '../../models/step.model';
import { DxcField } from '../../models/dxc-field.model';
import { Subscription } from 'rxjs';
import { Router, ActivatedRoute } from '@angular/router';
import { take } from 'rxjs/operators';

const optPleaseSelect: IDropdownOption = {
  label: '',
  value: ''
}

const optUseDefault: IDropdownOption = {
  label: '',
  value: 'N/A'
}

@Component({
  selector: 'app-global360-template-mapping-steps',
  templateUrl: './global360-template-mapping-steps.component.html',
  styleUrls: ['./global360-template-mapping-steps.component.scss'],
  providers: [Global360DataService]
})
export class Global360TemplateMappingStepsComponent implements OnInit {

  @Input() data: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  subscriptions: Subscription = new Subscription();
  templatesStepsResponse: any;
  templateId: number = 0;
  isViewMode: boolean = false;
  resources: any
  gridData: any[] = [];
  gridColumns: string[] = ['action', 'mappingTypeColumn', 'stepsColumn', 'dxcfieldsColumn', 'selectedValueColumn'];
  fixedControls: string[] = ['mappingType', 'steps', 'dxcfields', 'rowId']
  gridResource: { [key: string]: string } = {};
  gridEditableColumns: List<IFieldsBaseProperties> = List([]);
  useDefaultValue: boolean = false;
  lblNotApplicable: string = '';
  gridToolbarList: List<Button>;
  dxcFieldAllOptions: IDropdownOption[] = [];
  stepsAllOptions: IDropdownOption[] = []
  previousDxcFieldValue: any;
  previousUseDefaultValue: boolean = false;
  previousStepValue: any;
  gridMappingData: GridMapping[] = [];
  isEdit: boolean;
  showGrid: boolean = false;

  templates: Template[] = [];
  selectedTemplate: Template;
  templateOptions: IDropdownOption[] = [];
  contacts: Contact[] = [];
  location: string[];
  contactOptions: IDropdownOption[] = [];
  locationOptions: IDropdownOption[] = [];

  templateMappingForm: FormGroup = new FormGroup({
    crudGridList: new FormControl(''),
    template: new FormControl('')
  })
  dxcFields: DxcField[] = [];
  steps: MappingStep[] = [];
  getResourceSubscription: Subscription;
  routeSubscription: Subscription;

  constructor(private cdr: ChangeDetectorRef,
    private fb: FormBuilder,
    private global360DataService: Global360DataService,
    private messageService: MessageService,
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute,
    private config: ConfigurationsetupService,
    private loaderService: LoaderService) {
    this.routeSubscription = this.route.queryParams.subscribe(
      x => {
        this.templateId = x['templateId'] ? Number(x['templateId']) : 0;
      })
      this.setGridToolbar();
  }


  ngOnInit() {
    this.getResourceSubscription = this.global360DataService.getResource().pipe(take(1)).subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
      optPleaseSelect.label = this.resources.pleaseSelectOption.description;
      optUseDefault.label = this.resources.useDefaultOption.description;
      this.templateOptions.push(optPleaseSelect);
      this.contactOptions.push(optPleaseSelect);
      this.locationOptions.push(optPleaseSelect);
      this.lblNotApplicable = this.resources.lblNotApplicable.description;
      this.gridResource = {
        dxcfieldsColumn: this.resources.gridFieldsColumn.description,
        useDefaultColumn: this.resources.gridUseDefaultColumn.description,
        selectedValueColumn: this.resources.gridMappedValueColumn.description,
        stepsColumn: this.resources.gridStepsColumn.description,
        mappingTypeColumn: this.resources.mappingType.description
      }
      
    });
    
    let promises: Promise<any>[] = [
      this.global360DataService.getGlobalNetTemplates(),
      this.global360DataService.getRmaFieldList('CLAIM')
    ];

    if (this.templateId > 0) {
      promises.push(this.global360DataService.getExistingTemplateMapping(this.templateId));
      promises.push(this.global360DataService.getExistingTemplate(this.templateId));
    }

    Promise.all(promises).then((response: any) => {
      this.templates = response[0].templates;
      this.dxcFields = response[1] as DxcField[];

      this.templates.forEach(x => {
        this.templateOptions.push({ value: x.externalId, label: x.name });
      });
      this.loaderService.hide();
      if (this.templateId > 0) {
        let currentTemplateMapping: TemplateMapping = response[2];
        let selectedTemplate: Template = response[3].templates[0];
        this.templateOptions.push({value: selectedTemplate, label: selectedTemplate.name});
        this.templateMappingForm.get('template').setValue(selectedTemplate);
        this.templateMappingForm.get('template').disable();
        this.changeTemplate(selectedTemplate, currentTemplateMapping.mapping);
      }

    });
  }

  onTemplateChange(externalId) {
    let template: Template;
    template = Object.assign({}, ...this.templates.filter(item => item.externalId == externalId));
    
    const options = {
      title: this.resources.lblConfirmationTitle.description,
      message: this.resources.lblConfirmationmessage.description,
      cancelText: this.resources.lblConfirmationcancelText.description,
      confirmText: this.resources.lblConfirmationText.description
    };
    if (this.showGrid) {
      this.subscriptions.add(this.global360DataService.confirmationDialog(options).subscribe(confirmed => {
        if (confirmed) {
          this.changeTemplate(template);
        }
      }));
    }
    else {
      this.changeTemplate(template);
    }
  }

  changeTemplate(template: Template, gridData: GridMapping[] = []) {
    if (this.templateId == 0) {
      this.resetGrid();
    }

    this.showGrid = true;
    this.selectedTemplate = template;
    let stepsFilter: string[] = ['message', 'image', 'document', 'video'];
    this.steps = template.steps.filter(x => !stepsFilter.includes(x.type));
    

    this.contacts = template.contacts;
    this.contactOptions = [optPleaseSelect];
    this.contacts.forEach(x => {
      this.contactOptions.push({ value: x.title, label: x.title });
    });
    let stepsIncludeContactTypes = this.steps.filter(x => x.type == 'contact');
    stepsIncludeContactTypes.forEach(x => {
      this.contactOptions.push({ value: x.fieldName, label: x.fieldName});
    });
    
   

    this.location = template.location;
    this.locationOptions = [optPleaseSelect];
    this.location.forEach(x => {
      this.locationOptions.push({ value: x, label: this.resources[x].description })
    });

    this.initGrid(gridData);
  }

  resetGrid() {
    debugger;
    this.gridData = [];
    this.gridMappingData = [];
    this.templateMappingForm.get('crudGridList').setValue('');
    this.gridEditableColumns.forEach(x => this.removeGridControl(x.name, this.crudGridComponent.claimsForm, {}));
    this.cdr.detectChanges();

    if (this.crudGridComponent) {
      this.crudGridComponent.bindOptions();
      this.cdr.detectChanges();
    }
  }

  backScreen() {
    this.router.navigate(["utilities/global360"]);
  }

  initGrid(gridData: GridMapping[]) {
    let editableColumnsArray: IFieldsBaseProperties[] = [];
    editableColumnsArray.push(this.global360DataService.createCodeLookupField('mappingType', '360GLOBALNET_MAPPING_TYPE', false));
    editableColumnsArray.push(this.global360DataService.createDropdownField('steps', [], false));
    editableColumnsArray.push(this.global360DataService.createDropdownField('dxcfields', [], false));
    this.gridEditableColumns = this.gridEditableColumns.push(...editableColumnsArray);

    gridData.forEach((data, index) => {
      let selectedDxcFieldObj =this.dxcFields.find(x => data.isSupplemental == x.isSupplemental && data.fieldId == x.fieldId);
      let selectedDxcField = selectedDxcFieldObj!= undefined ? this.dxcFields.find(x => data.isSupplemental == x.isSupplemental && data.fieldId == x.fieldId).fieldId : '';
      let selectedStepObj = this.steps.find(x => x.fieldName == data.selectedValue);
      let selectedStep = selectedStepObj != undefined ? this.steps.find(x => x.fieldName == data.selectedValue).fieldName : '';
      
      let gdata: {} = {
        'rowId': data.rowId,
        'mappingType': data.mappingType.id,
        'mappingTypeColumn': data.mappingType.shortCode + ' ' + data.mappingType.desc,
        'dxcfields': selectedDxcField,
        'dxcfieldsColumn': selectedDxcFieldObj.displayName,
        'steps': data.useDefault ? optUseDefault.value : selectedStep,
        'stepsColumn': data.useDefault ? optUseDefault.label : selectedStep,
        'selectedValue': data.selectedValue,
        'selectedValueColumn': (data.useDefault || data.label) ? this.getSelectedValueColumn(selectedDxcFieldObj, data, selectedStepObj) : this.lblNotApplicable
      }
      this.gridData.push(gdata);
      this.gridMappingData.push(data);
    });

   
    this.templateMappingForm.get('crudGridList').setValue(this.gridData);
    this.cdr.detectChanges();
  }

  getSelectedValueColumn(dxcField: DxcField, data: GridMapping, step: MappingStep): string {
    let selectedValue: any = '';

    if (!data.useDefault) {
      if (step && step.type && data.label) {
        switch (step.type.toLowerCase()) {
          case 'location': {
            selectedValue = this.resources[data.label].description;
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
          return this.lblNotApplicable;
        }
        default:
          return selectedValue;
      }
    }

    return selectedValue;

  }

  formControlUpdater(event) {
    switch (event.action) {

      case EAction.CHANGE: {
        if ((event.control as IFieldsBaseProperties).name == 'mappingType') {
           this.removeOptionalControls(event.form, event.data);
          if(event.data && event.data.shortCode){
           this.populateStepsDxcfieldDropdown(event.data.shortCode);
          }
        }
        break;
      }

      case EAction.ONLOAD: {
        debugger;
        let stepsField = this.gridEditableColumns.find(x => x.name == 'steps') as IDropdownProperties;
        let dxcField = this.gridEditableColumns.find(x => x.name == 'dxcfields') as IDropdownProperties;
        stepsField.options = [];
        dxcField.options = [];
        this.removeOptionalControls(event.form, event.data);
        this.previousDxcFieldValue = null;
        this.previousUseDefaultValue = false;
        this.cdr.detectChanges();
        break;
      }

      case EAction.EDIT: {
        this.isEdit = true;
        let shortCode: string = (event.data.mappingType as ICodes).desc.split(' ')[0];
        this.populateStepsDxcfieldDropdown(shortCode);
        this.addControl(event, true);
        this.cdr.detectChanges();
        break;
      }

      case EAction.FORMDIRTY: {
        if (this.dxcFieldModified(event.data.dxcfields) || this.stepModified(event.data.steps)) {
          this.addControl(event, false);
        }
        break;
      }

      case EAction.ADD: {
        this.registerGridValue(event);
        break;
      }

      case EAction.BEFORESAVE: {
        this.validate(event.columns, event.form, event.error);
        break;
      }

      case EAction.DELETE: {
        this.gridMappingData.splice(this.gridMappingData.findIndex(x => x.rowId == event.data.rowId), 1);
        break;
      }
    }
  }

  populateStepsDxcfieldDropdown(shortCode: string) {
    this.stepsAllOptions =[];
    this.dxcFieldAllOptions = [];
    let stepsField = this.gridEditableColumns.find(x => x.name == 'steps') as IDropdownProperties;
    let dxcField = this.gridEditableColumns.find(x => x.name == 'dxcfields') as IDropdownProperties;
    this.stepsAllOptions.push(optPleaseSelect);
    this.stepsAllOptions.push(optUseDefault);
    this.dxcFieldAllOptions.push(optPleaseSelect);
    switch (shortCode.toUpperCase()) {
      case 'CON': {
        this.steps.filter(x => x.type == 'contact').forEach(x => {
          if (x.fieldName) {
            this.stepsAllOptions.push({ value: x.fieldName, label: x.fieldName });
          }
        });
        stepsField.options =  this.stepsAllOptions.filter(x => x.value != 'N/A');
        this.dxcFields.filter(x => x.childObject == true).forEach(x => {
          this.dxcFieldAllOptions.push({ value: x.fieldId, label: x.displayName });
        });
        dxcField.options = this.dxcFieldAllOptions;
        this.cdr.detectChanges();
        break;
      }
      case 'STE': {
        this.steps.filter(x => x.type != 'contact').forEach(x => {
          if (x.fieldName) {
            this.stepsAllOptions.push({ value: x.fieldName, label: x.fieldName });
          }
        });
        stepsField.options =  this.stepsAllOptions;
        this.dxcFields.filter(x => x.childObject == false).forEach(x => {
          this.dxcFieldAllOptions.push({ value: x.fieldId, label: x.displayName });
        });
        dxcField.options = this.dxcFieldAllOptions;
        
        this.cdr.detectChanges();
        break;
      }
    }
  }

  addControl(event: any, addData: boolean = false) {
    debugger;

    if (event.data['dxcfields'] || event.data['steps']) {
      if(!event.data['dxcfields'].controlType){
          event.data['dxcfields'] = event.data['dxcfields'] !== '' ? this.dxcFields.find(x => x.fieldId == event.data['dxcfields']) : '';
      }
      if(event.data['steps'].type){
          event.data['steps'] = event.data['steps'].fieldName;
      }
      this.removeOptionalControls(event.form, event.data);
      if ((event.data['dxcfields'] && (event.data['dxcfields'] as DxcField).controlType.toLowerCase() == 'attachment')) {
        if (addData) {
          this.addOptionalControl(event.data['dxcfields'], event.form, event.data);
        }
        else {
          this.addOptionalControl(event.data['dxcfields'], event.form);
        }
      }
      else {
        let selectedStepsObj = Object.assign({},...this.steps.filter(x => x.fieldName == event.data.steps));
        if (Object.keys(selectedStepsObj).includes('type')) {
          switch (selectedStepsObj.type) {
            case 'form':
            case 'location':
            case 'contact': {
              if (addData) {
                this.addOptionalControl(selectedStepsObj, event.form, event.data);
              }
              else {
                this.addOptionalControl(selectedStepsObj, event.form);
              }
            }
          }
        }
        else if (event.data.steps == optUseDefault.value) {
          if (addData) {
            this.addOptionalControl(event.data['dxcfields'], event.form, event.data);
          }
          else {
            this.addOptionalControl(event.data['dxcfields'], event.form);
          }
        }
      }
    }
  }

  validate(fields: IFieldsBaseProperties[], form: FormGroup, error: { isError: boolean, msg: string }) {
    if (this.templateMappingForm.value.crudGridList.length == 0) {
      this.gridMappingData = [];
    }
    fields.forEach(field => {
      let fieldValue = form.get(field.name).value;
      switch (field.fieldType) {
        case EFieldsType.orghLookup:
        case EFieldsType.codeLookup: {
          if (!Object.keys(fieldValue).includes('id')) {
            error.isError = true;
            error.msg = this.resources.selectMappingValue.description + ' ' + this.resources.gridFieldsColumn.description;
          }
          break;
        }

        case EFieldsType.dropdown: {
          let fieldValueObj = Object.assign({} , ...this.dxcFields.filter(x => x.fieldId == fieldValue)) ;
          if (field.name == 'dxcfields') {
            if (!fieldValueObj) {
              error.isError = true;
              error.msg = this.resources.pleaseSelectOption.description.replace('Select', 'select') + ' ' + this.resources.gridFieldsColumn.description;
            }
            else {
              let stepsValue = form.get('steps').value;
              if (this.gridMappingData.findIndex(x => x.isSupplemental == (fieldValueObj as GridMapping).isSupplemental && x.fieldId == (fieldValueObj as GridMapping).fieldId) > -1 && !this.isEdit && (fieldValueObj as DxcField).controlType != 'attachment') {// && (fieldValue as DxcField).childObject) {
                error.isError = true;
                error.msg = this.resources.mappingExists.description + ' ' + this.resources.gridFieldsColumn.description;
              }
              else if ((fieldValueObj as DxcField).controlType && (fieldValueObj as DxcField).controlType.toLowerCase() == 'attachment' && stepsValue == 'N/A') {
                error.isError = true;
                error.msg = this.resources.msgNoUseDefaultWithAttachment.description;
              }
            }
          }
          else {
            if (!fieldValueObj) {
              error.isError = true;
              error.msg = this.resources.selectMappingValue.description + ' ' + this.resources.gridFieldsColumn.description;
            }
          }
          break;
        }

        case EFieldsType.textInput: {
          if (field.visible && !fieldValue) {
            error.isError = true;
            error.msg = this.resources.enterMappingValue.description + ' ' + this.resources.gridFieldsColumn.description;
          }
          break;
        }
      }
    })
  }

  registerGridValue(event) {
    let optionalColumn: IFieldsBaseProperties = (event.columns as List<IFieldsBaseProperties>).find(x => !this.fixedControls.includes(x.name));
    let selectedValue: any = '';
    if(event.data.steps != 'N/A'){
      event.data.steps = Object.assign({} , ...this.steps.filter(x => x.fieldName == event.data.steps));
    }
    event.data.dxcfields = Object.assign({} , ...this.dxcFields.filter(x => x.fieldId == event.data.dxcfields));

    if (optionalColumn) {

      if (optionalColumn.name == 'label') {
        selectedValue = event.data['steps'].fieldName;
      }
      else {
        switch (optionalColumn.fieldType) {
          case EFieldsType.orghLookup:
          case EFieldsType.codeLookup: {
            let codes: ICodes = {
              id: event.data[optionalColumn.name],
              shortCode: event.data['selectedValueColumn'].split(' ')[0],
              desc: event.data['selectedValueColumn'].replace(event.data['selectedValueColumn'].split(' ')[0] + ' ', '')
            }
            selectedValue = codes;
            break;
          }

          case EFieldsType.dropdown: {
            selectedValue = optionalColumn.name == 'steps' ? event.data[optionalColumn.name].fieldName : '';
            break;
          }

          default:
            selectedValue = event.data[optionalColumn.name];
            break;
        }
      }
    }
    else {
      selectedValue = event.data.steps.fieldName;
    }

    let gridMapping: GridMapping = {
      fieldId: event.data.dxcfields.fieldId,
      useDefault: (optionalColumn && optionalColumn.name != 'label') ? true : false,
      rowId: event.data.rowId,
      isSupplemental: event.data.dxcfields.isSupplemental,
      selectedValue: selectedValue,
      label: (optionalColumn && optionalColumn.name == 'label') ? event.data['label'] : '',
      mappingType: {
        id: event.data.mappingType,
        shortCode: '',
        desc: ''
      }
    }

    let index = this.gridMappingData.findIndex(x => x.rowId == gridMapping.rowId);
    if (index >= 0) {
      this.gridMappingData[index] = gridMapping;
    }
    else {
      this.gridMappingData.push(gridMapping);
    }

    this.isEdit = false;

    if (optionalColumn) {
      this.removeGridControl(optionalColumn.name, this.crudGridComponent.claimsForm, event.data);
    }
  }

  customColumnRenderer(data) {
    // data.useDefaultColumn = data.useDefault.toString();
    let customColumn = this.gridEditableColumns.find(x => !this.fixedControls.includes(x.name));
    if (!customColumn || !customColumn.visible) {
      data.selectedValueColumn = this.lblNotApplicable;
    }
    else {
      if (data[customColumn.name + "Column"]) {
        data.selectedValueColumn = String(data[customColumn.name + "Column"]);
      }
      else {
        data.selectedValueColumn = String(data[customColumn.name]);
      }
    }

  }

  addGridControl(field: IFieldsBaseProperties, gridResource: {} = {}, index: number = -1) {
    if (this.gridEditableColumns.findIndex(x => x.name == field.name) < 0) {
      if (gridResource) {
        this.gridResource = { ...this.gridResource, ...gridResource };
      }
      if (index > -1) {
        this.gridEditableColumns = this.gridEditableColumns.splice(index, 0, field);
      }
      else {
        this.gridEditableColumns = this.gridEditableColumns.push(field);
      }

      this.crudGridComponent.editableFields = this.gridEditableColumns;
      this.crudGridComponent.addRowFields(field, []);
      this.cdr.detectChanges();
    }
  }

  removeGridControl(name: string, form: FormGroup, data: any) {
    if (this.gridEditableColumns.findIndex(x => x.name == name) >= 0) {
      this.gridEditableColumns = this.gridEditableColumns.remove(this.gridEditableColumns.findIndex(x => x.name == name));
      this.crudGridComponent.editableFields = this.gridEditableColumns;
      if (form.get(name)) {
        form.removeControl(name);
      }
      if (Object.keys(data).includes(name)) {
        delete data[name];
      }
      if (Object.keys(data).includes(name + 'Column')) {
        delete data[name + 'Column'];
      }
      this.cdr.detectChanges();
    }
  }

  removeOptionalControls(fg: FormGroup, data: any) {
    this.gridEditableColumns.forEach(col => {
      if (!this.fixedControls.includes(col.name)) {
        this.removeGridControl(col.name, fg, data);
      }
    })
  }

  addOptionalControl(field: any, form: FormGroup, data: any = null) {
    debugger;
    if (field) {
      let basefield: IFieldsBaseProperties;
      let resourcekey: string = '';
      let controlType: string = '';
      let gridResource: {} = {};
      let index = -1;

      if (Object.keys(field).includes('controlType')) {
        resourcekey = field.displayName.replace(' ', '');
        controlType = field.controlType;
        gridResource[resourcekey + "Column"] = field.displayName;
      }
      else {
        resourcekey = 'label';
        controlType = field.type;
        gridResource[resourcekey + "Column"] = 'Label';
      }

      switch (controlType.toLowerCase()) {
        case 'attachment':
        case 'code': {
          basefield = this.global360DataService.createCodeLookupField(resourcekey, field.codeTable, false);
          break;
        }

        case 'orghierarchy': {
          basefield = this.global360DataService.createOrgHierarchyLookupField(resourcekey, false);
          break;
        }

        case 'checkbox': {
          basefield = this.global360DataService.createCheckboxField(resourcekey, false);
          break;
        }

        case 'text': {
          basefield = this.global360DataService.createTextInputField(resourcekey, false);
          break;
        }

        case 'date':
        case 'time': {
          basefield = this.global360DataService.createTextInputField(resourcekey, false, false);
          break;
        }

        case 'contact': {
          basefield = this.global360DataService.createDropdownField(resourcekey, this.contactOptions, false);
          index = 2;
          break;
        }

        case 'form': {
          basefield = this.global360DataService.createTextInputField(resourcekey, false);
          index = 2;
          break;
        }

        case 'location': {
          basefield = this.global360DataService.createDropdownField(resourcekey, this.locationOptions, false);
          index = 2;
          break;
        }

        // case 'address': {
        //   basefield = this.global360DataService.createDropdownField(resourcekey, this.addressOptions, false);
        //   index = 2;
        //   break;
        // }
      }

      if (basefield) {
        this.addGridControl(basefield, gridResource, index);
        if (data) {
          if (data.rowId) {
            let existingData = this.gridMappingData.find(x => x.rowId == data.rowId);
            if (existingData) {
              form.get(resourcekey).setValue(resourcekey == 'label' ? existingData.label : existingData.selectedValue);
            }
          }
        }
      }
    }
  }

  dxcFieldModified(currentValue: any): boolean {
    if(!currentValue.controlType){
      currentValue = currentValue !== '' ? Object.assign({},...this.dxcFields.filter(x => x.fieldId == currentValue)) : '';
    }
    if (!this.previousDxcFieldValue && !currentValue) {
      return false;
    }
    if (this.previousDxcFieldValue && this.previousDxcFieldValue.fieldId) {
      if (currentValue.fieldId == this.previousDxcFieldValue.fieldId && currentValue.isSupplemental == this.previousDxcFieldValue.isSupplemental) {
        return false;
      }
    }
    this.previousDxcFieldValue = currentValue;

    if (this.gridEditableColumns.findIndex(x => x.name == 'label') > -1) {
      return false;
    }
    return true;
  }

  // useDefaultModified(currentValue: boolean): boolean {
  //   if (currentValue == this.previousUseDefaultValue) {
  //     return false;
  //   }
  //   this.previousUseDefaultValue = currentValue;
  //   return true;
  // }

  stepModified(currentValue: any): boolean {
    if(!currentValue.type){
       currentValue = currentValue !== '' ? Object.assign({},...this.steps.filter(x => x.fieldName == currentValue)) : '';
    }
    if (!this.previousStepValue && !currentValue) {
      this.cdr.detectChanges();
      return false;
    }
    if (this.previousStepValue && (this.previousStepValue.fieldName == currentValue.fieldName)) {
      return false;
    }
    this.previousStepValue = currentValue;
    return true;
  }

  onSaveButtonClick() {
    if (this.templateMappingForm.value.crudGridList.length == 0) {
      this.gridMappingData = [];
    }

    if (this.gridMappingData.length == 0) {
      this.messageService.Error(this.resources.msgRequiredMapping.description);
      return;
    }
    
    let requestObj: TemplateMapping = {
      mapping: this.gridMappingData,
      parentname: "CLAIM",
      externalId: this.selectedTemplate.externalId,
      templateId: this.templateId,
      title: this.selectedTemplate.name
    }

    if(this.templateId > 0) {
      this.subscriptions.add(this.global360DataService.updateTemplate(requestObj).subscribe((response: any) => {
        if (response !== undefined && response !== null) {
          this.templateMappingForm.markAsPristine();
          this.templateMappingForm.markAsUntouched();
          this.router.navigate(['utilities/global360']);
        }
      }));
    }
    else {
      this.subscriptions.add(this.global360DataService.saveTemplate(requestObj).subscribe((response: any) => {
        if (response !== undefined && response !== null) {
          this.templateMappingForm.markAsPristine();
          this.templateMappingForm.markAsUntouched();
          this.router.navigate(['utilities/global360']);
        }
      }));
    }
    
  }

  ngOnDestroy() {
    this.getResourceSubscription.unsubscribe();
    this.routeSubscription.unsubscribe();
    this.subscriptions.unsubscribe();
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resource?.add,
        iconName: 'add',
        label: this.config.configservice.Resource?.add,
        order: 1,
        accessKey: "c"
      },
      {
        rel: 'edit',
        title: this.config.configservice.Resource?.gridRowEdit,
        iconName: 'mode_edit',
        label: this.config.configservice.Resource?.gridRowEdit,
        order: 2,
        accessKey: "e"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resource?.gridRowDelete,
        iconName: 'delete',
        label: this.config.configservice.Resource?.gridRowDelete,
        order: 3,
        accessKey: "d"
      },
      {
        rel: 'reload',
        title: this.config.configservice.Resource?.tltrefresh,
        iconName: 'restore',
        label: this.config.configservice.Resource?.tltrefresh,
        order: 4,
        accessKey: "r"
      }]);
  }
}
