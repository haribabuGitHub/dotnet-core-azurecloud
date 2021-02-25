import { Component, OnInit, Input, ChangeDetectorRef, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { Global360DataService } from './../../helper.service';
import { MessageService } from './../../../../message.service';
import { IFieldsBaseProperties, EFieldsType, EAction, IDropdownOption, ICodes } from 'dxc-claims-lib';
import { AssureCrudTableComponent } from 'dxc-claims-lib/lib/components/crud-table/crud-table.component';
import { List } from 'immutable';
import { HttpClient } from '@angular/common/http';
import { GridMapping, TemplateMapping } from '../../models/template-mapping.model';
import { MappingStep } from '../../models/step.model';
import { DxcField } from '../../models/dxc-field.model';
import { Subscription } from 'rxjs';
import {​​​​​​​​ Router,ActivatedRoute}​​​​​​​​ from'@angular/router';

const optPleaseSelect: IDropdownOption = {
  label: '',
  value: ''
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
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: AssureCrudTableComponent;

  templatesStepsResponse : any;
  resources : any
  gridData: any[] = [];
  gridColumns: string[] = ['dxcfieldsColumn', 'useDefaultColumn', 'selectedValueColumn', 'action'];
  fixedControls: string[] = ['dxcfields', 'useDefault', 'rowId']
  gridResource: { [key: string]: string } = {};
  gridEditableColumns: List<IFieldsBaseProperties> = List([]);
  useDefaultValue: boolean = false;

  dxcFieldsOptions: IDropdownOption[] = [optPleaseSelect];
  stepsOptions: IDropdownOption[] = [optPleaseSelect];

  previousDxcFieldValue: any;
  previousUseDefaultValue: boolean = false;
  gridMappingData: GridMapping[] = [];

  templateMappingForm: FormGroup = new FormGroup({
    crudGridList: new FormControl('')
  })

  dxcFields: DxcField[] = [];
  steps: MappingStep[] = [];
  getResourceSubscription: Subscription;

  constructor(private cdr: ChangeDetectorRef,
    private fb: FormBuilder,
    private global360DataService: Global360DataService,
    private messageService: MessageService,
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute) { 
     
    }


  ngOnInit() {
    this.getResourceSubscription = this.global360DataService.getResource().subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
      optPleaseSelect.label =  this.resources.pleaseSelectOption.description;
      this.gridResource = {
        dxcfieldsColumn: this.resources.gridFieldsColumn.description,
        useDefaultColumn: this.resources.gridUseDefaultColumn.description,
        selectedValueColumn: this.resources.gridMappedValueColumn.description,
        stepsColumn: this.resources.gridStepsColumn.description
      }
    });
    

    this.getInitFields();
  }

  getInitFields() {
    let promises: Promise<any>[] = [
      this.global360DataService.getRmaFieldList('CLAIM')
    ]

    Promise.all(promises).then(response => {
      this.processResponse(response);
    });
  }

  processResponse(response: any) {
    let gridData: GridMapping[] = [];
    let stepsFilter: string[] = ['message', 'image', 'document', 'video'];
    this.dxcFields = response[0] as DxcField[];
    this.steps = (this.data.stepsResponse as MappingStep[]).filter(x => !stepsFilter.includes(x.type));
  

    this.steps.forEach(x => {
      this.stepsOptions.push({ value: x, label: x.title })
    });

    this.dxcFields.forEach(x => {
      this.dxcFieldsOptions.push({ value: x, label: x.displayName })
    });

    this.initGrid(gridData);
  }

  initGrid(gridData: GridMapping[]) {
    let editableColumnsArray: IFieldsBaseProperties[] = [];
    editableColumnsArray.push(this.global360DataService.createDropdownField('dxcfields', this.dxcFieldsOptions, true));
    editableColumnsArray.push(this.global360DataService.createCheckboxField('useDefault', false, this.useDefaultValue));
    this.gridEditableColumns = this.gridEditableColumns.push(...editableColumnsArray);

    gridData.forEach((data, index) => {
      let selectedDxcField = this.dxcFields.find(x => data.isSupplemental == x.isSupplemental && data.fieldId == x.fieldId);
      this.previousDxcFieldValue = selectedDxcField;
      this.previousUseDefaultValue = data.useDefault;
      let gdata: {} = {
        'rowId': data.rowId,
        'dxcfields': selectedDxcField,
        'dxcfieldsColumn': selectedDxcField.displayName,
        'useDefault': data.useDefault,
        'useDefaultColumn': String(data.useDefault),
        'selectedValue': data.selectedValue,
        'selectedValueColumn': this.getSelectedValueColumn(selectedDxcField, data)
      }
      this.gridData.push(gdata);
      this.gridMappingData.push(data);
    });

    this.cdr.detectChanges();
    this.templateMappingForm.get('crudGridList').setValue(this.gridData);
  }

  getSelectedValueColumn(dxcField: DxcField, data: GridMapping): string {
    if (data.useDefault) {
      return data.selectedValue;
    }
    else {
      let selectedValue = data.selectedValue;
      switch (dxcField.controlType.toLowerCase()) {
        case 'orghierarchy':
        case 'code': {
          return (selectedValue as ICodes).shortCode + " " + (selectedValue as ICodes).desc
        }
        case 'text':
        case 'date': {
          return selectedValue;
        }

        case 'checkbox': {
          return String(selectedValue);
        }
        default:
          return selectedValue;
      }
    }

  }

  formControlUpdater(event) {
    switch (event.action) {

      case EAction.EDIT: {
        this.addControl(event, true);
        break;
      }

      case EAction.FORMDIRTY: {
        if (this.dxcFieldModified(event.data.dxcfields) || this.useDefaultModified(event.data.useDefault)) {
          this.addControl(event, false);
        }
        break;
      }

      case EAction.ADD: {
        this.registerGridValue(event);
        break;
      }

      case EAction.DELETE: {
        this.gridMappingData.splice(this.gridMappingData.findIndex(x => x.rowId == event.data.rowId), 1);
        break;
      }
    }
  }

  addControl(event, addData: boolean = false) {
    if (event.data['dxcfields']) {
      let controlsToRemove = Object.keys(event.form.controls).filter(x => !this.fixedControls.includes(x));
      controlsToRemove.forEach(x => this.removeGridControl(x, event.form));
      if (!event.data['useDefault']) {
        if (addData) {
          this.addOptionalControl(event.data['dxcfields'], event.form, event.data);
        }
        else {
          this.addOptionalControl(event.data['dxcfields'], event.form);
        }
      }
      else {
        let stepsControl = this.global360DataService.createDropdownField('steps', this.stepsOptions, true);
        this.addGridControl(stepsControl);
        if (addData) {
          let selectedStep = this.stepsOptions.find(x => x.label == event.data.selectedValue);
          (event.form as FormGroup).get('steps').setValue(selectedStep.value);
        }
      }
    }
  }

  registerGridValue(data) {
    let optionalColumn: IFieldsBaseProperties = (data.columns as List<IFieldsBaseProperties>).find(x => !this.fixedControls.includes(x.name));
    let selectedValue: any = '';
    switch (optionalColumn.fieldType) {
      case EFieldsType.orghLookup:
      case EFieldsType.codeLookup: {
        let codes: ICodes = {
          id: data.data[optionalColumn.name],
          shortCode: '',
          desc: ''
        }
        selectedValue = codes;
        break;
      }

      case EFieldsType.dropdown: {
        selectedValue = optionalColumn.name == 'steps' ? data.data[optionalColumn.name].fieldName : '';
        break;
      }

      default:
        selectedValue = data.data[optionalColumn.name];
        break;
    }

    let gridMapping: GridMapping = {
      fieldId: data.data.dxcfields.fieldId,
      useDefault: data.data.useDefault,
      rowId: data.data.rowId,
      isSupplemental: data.data.dxcfields.isSupplemental,
      selectedValue: selectedValue
    }

    let index = this.gridMappingData.findIndex(x => x.rowId == gridMapping.rowId);
    if (index >= 0) {
      this.gridMappingData[index] = gridMapping;
    }
    else {
      this.gridMappingData.push(gridMapping);
    }
  }

  customColumnRenderer(data) {
    data.useDefaultColumn = data.useDefault.toString();
    let customColumn = this.gridEditableColumns.find(x => !this.fixedControls.includes(x.name));
    if (data[customColumn.name + "Column"]) {
      data.selectedValueColumn = String(data[customColumn.name + "Column"]);
    }
    else {
      data.selectedValueColumn = String(data[customColumn.name]);
    }
  }

  addGridControl(field: IFieldsBaseProperties, gridResource: {} = {}) {
    if (this.gridEditableColumns.findIndex(x => x.name == field.name) < 0) {
      if (gridResource) {
        this.gridResource = { ...this.gridResource, ...gridResource };
      }
      this.gridEditableColumns = this.gridEditableColumns.push(field);
      this.crudGridComponent.editableFields = this.gridEditableColumns;
      this.crudGridComponent.addRowFields(field, []);
      this.cdr.detectChanges();
    }
  }

  removeGridControl(name: string, form: FormGroup) {
    if (this.gridEditableColumns.findIndex(x => x.name == name) >= 0) {
      this.gridEditableColumns = this.gridEditableColumns.remove(this.gridEditableColumns.findIndex(x => x.name == name));
      this.crudGridComponent.editableFields = this.gridEditableColumns;
      form.removeControl(name);
      this.cdr.detectChanges();
    }
  }

  addOptionalControl(field: any, form: FormGroup, data: any = null) {
    if (field) {
      let resourcekey: string = field.displayName.replace(' ', '');
      let gridResource: {} = {};
      gridResource[resourcekey + "Column"] = field.displayName;
      let basefield: IFieldsBaseProperties;
      switch ((field.controlType as string).toLowerCase()) {
        case 'code': {
          basefield = this.global360DataService.createCodeLookupField(resourcekey, field.codeTable, field.required);
          break;
        }

        case 'orghierarchy': {
          basefield = this.global360DataService.createOrgHierarchyLookupField(resourcekey, field.required);
          break;
        }

        case 'checkbox': {
          basefield = this.global360DataService.createCheckboxField(resourcekey, field.required);
          break;
        }

        case 'text': {
          basefield = this.global360DataService.createTextInputField(resourcekey, field.required);
          break;
        }
      }
      this.addGridControl(basefield, gridResource);
      if (data) {
        if (data[resourcekey]) {
          form.get(resourcekey).setValue(data[resourcekey]);
        }
        else {
          form.get(resourcekey).setValue(data.selectedValue);
        }
      }
    }
  }

  dxcFieldModified(currentValue: any): boolean {
    if (this.previousDxcFieldValue && this.previousDxcFieldValue.fieldId) {
      if (currentValue.fieldId == this.previousDxcFieldValue.fieldId && currentValue.isSupplemental == this.previousDxcFieldValue.isSupplemental) {
        return false;
      }
    }
    this.previousDxcFieldValue = currentValue;
    return true;
  }

  useDefaultModified(currentValue: boolean): boolean {
    if (currentValue == this.previousUseDefaultValue) {
      return false;
    }
    this.previousUseDefaultValue = currentValue;
    return true;
  }

  onSaveButtonClick() {
    
    let requestObj: TemplateMapping = {
      mapping: this.gridMappingData,
      parentname: "CLAIM",
      externalId: this.data.externalId,
      templateId:  0,
      title: this.data.title
    }
    console.log(requestObj);
    this.global360DataService.saveTemplate(requestObj).subscribe((response: any) => {
      if (response !== undefined && response !== null) {
        this.templateMappingForm.markAsPristine(); 
        this.templateMappingForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
      }
    });
  }

  ngOnDestroy(){
      this.getResourceSubscription.unsubscribe();
    }
}
