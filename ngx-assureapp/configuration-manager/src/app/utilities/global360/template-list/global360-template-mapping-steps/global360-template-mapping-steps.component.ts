import { Component, OnInit, Input, ChangeDetectorRef, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { Global360DataService } from './../../helper.service';
import { MessageService } from './../../../../message.service';
import { IFieldsBaseProperties, EFieldsType, EAction, IDropdownOption, ICodes, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { HttpClient } from '@angular/common/http';
import { GridMapping, TemplateMapping } from '../../models/template-mapping.model';
import { MappingStep } from '../../models/step.model';
import { DxcField } from '../../models/dxc-field.model';
import { Subscription } from 'rxjs';
import { Router, ActivatedRoute } from '@angular/router';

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
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  templatesStepsResponse: any;
  templateId: number;
  isViewMode: boolean = false;
  resources: any
  gridData: any[] = [];
  gridColumns: string[] = ['dxcfieldsColumn', 'useDefaultColumn', 'selectedValueColumn'];
  fixedControls: string[] = ['dxcfields', 'useDefault', 'rowId']
  gridResource: { [key: string]: string } = {};
  gridEditableColumns: List<IFieldsBaseProperties> = List([]);
  useDefaultValue: boolean = false;
  gridToolbarList: List<Button>;
  dxcFieldsOptions: IDropdownOption[] = [optPleaseSelect];
  stepsOptions: IDropdownOption[] = [optPleaseSelect];
  previousDxcFieldValue: any;
  previousUseDefaultValue: boolean = false;
  gridMappingData: GridMapping[] = [];
  isEdit: boolean;
  templateMappingForm: FormGroup = new FormGroup({
    crudGridList: new FormControl('')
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
    private config: ConfigurationsetupService) {
    this.routeSubscription = this.route.queryParams.subscribe(
      x => {
        this.templateId = x['templateId'];
      })

    if (this.templateId) {
      this.isViewMode = true;
      this.gridColumns.splice(0, 1);
    }else {
      this.setGridToolbar();
    }
  }

  ngOnInit() {
    this.getResourceSubscription = this.global360DataService.getResource().subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
      optPleaseSelect.label = this.resources.pleaseSelectOption.description;
      this.gridResource = {
        dxcfieldsColumn: this.resources.gridFieldsColumn.description,
        useDefaultColumn: this.resources.gridUseDefaultColumn.description,
        selectedValueColumn: this.resources.gridMappedValueColumn.description,
        stepsColumn: this.resources.gridStepsColumn.description
      }
    });


    this.getInitFields();
  }

  backScreen() {
    this.router.navigate(["/utilities/global360"]);
  }

  getInitFields() {
    let promises: Promise<any>[] = [
      this.global360DataService.getRmaFieldList('CLAIM')
    ]

    if (this.isViewMode) {
      promises.push(this.global360DataService.getExistingTemplateMapping(this.templateId));
    }

    Promise.all(promises).then(response => {
      this.processResponse(response);
    });
  }

  processResponse(response: any) {
    let gridData: GridMapping[] = [];
    this.dxcFields = response[0] as DxcField[];
    this.dxcFields.forEach(x => {
      this.dxcFieldsOptions.push({ value: x, label: x.displayName })
    });
    if (!this.isViewMode) {
      let stepsFilter: string[] = ['message', 'image', 'document', 'video'];
      this.steps = (this.data.stepsResponse as MappingStep[]).filter(x => !stepsFilter.includes(x.type));
      this.steps.forEach(x => {
        this.stepsOptions.push({ value: x, label: x.title })
      });
    }
    if (this.isViewMode) {
      if (response[1] && response[1].mapping) {
        gridData = response[1].mapping as GridMapping[];
      }
    }
    this.initGrid(gridData);
  }

  initGrid(gridData: GridMapping[]) {
    let editableColumnsArray: IFieldsBaseProperties[] = [];
    editableColumnsArray.push(this.global360DataService.createDropdownField('dxcfields', this.dxcFieldsOptions, false));
    editableColumnsArray.push(this.global360DataService.createCheckboxField('useDefault', false, this.useDefaultValue));
    this.gridEditableColumns = this.gridEditableColumns.push(...editableColumnsArray);

    gridData.forEach((data, index) => {
      let selectedDxcField = this.dxcFields.find(x => data.isSupplemental == x.isSupplemental && data.fieldId == x.fieldId);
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
    if (!data.useDefault) {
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

      case EAction.ONLOAD: {
        this.previousDxcFieldValue = null;
        this.previousUseDefaultValue = false;
        break;
      }

      case EAction.EDIT: {
        this.isEdit = true;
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

  addControl(event: any, addData: boolean = false) {
    if (event.data['dxcfields']) {
      this.removeOptionalControls(event.form, event.data);
      if (event.data['useDefault']) {
        if (addData) {
          this.addOptionalControl(event.data['dxcfields'], event.form, event.data);
        }
        else {
          this.addOptionalControl(event.data['dxcfields'], event.form);
        }
      }
      else {
        let stepsControl = this.global360DataService.createDropdownField('steps', this.stepsOptions, false);
        this.addGridControl(stepsControl);
        if (addData) {
          let selectedStep = this.stepsOptions.find(x => x.label == event.data.selectedValueColumn);
          (event.form as FormGroup).get('steps').setValue(selectedStep.value);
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
          if (field.name == 'dxcfields') {
            if (!fieldValue) {
              error.isError = true;
              error.msg = this.resources.pleaseSelectOption.description.replace('Select', 'select') + ' ' + this.resources.gridFieldsColumn.description;
            }
            else {
              if (this.gridMappingData.findIndex(x => x.isSupplemental == (fieldValue as GridMapping).isSupplemental && x.fieldId == (fieldValue as GridMapping).fieldId) > -1 && !this.isEdit) {
                error.isError = true;
                error.msg = this.resources.mappingExists.description + ' ' + this.resources.gridFieldsColumn.description;
              }
            }
          }
          else {
            if (!fieldValue) {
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
    if (optionalColumn) {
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

    let gridMapping: GridMapping = {
      fieldId: event.data.dxcfields.fieldId,
      useDefault: event.data.useDefault,
      rowId: event.data.rowId,
      isSupplemental: event.data.dxcfields.isSupplemental,
      selectedValue: selectedValue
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
    if (field) {
      let resourcekey: string = field.displayName.replace(' ', '');
      let gridResource: {} = {};
      gridResource[resourcekey + "Column"] = field.displayName;
      let basefield: IFieldsBaseProperties;
      switch ((field.controlType as string).toLowerCase()) {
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
      }

      if (basefield) {
        this.addGridControl(basefield, gridResource);
        if (data) {
          if (data.rowId) {
            let existingData = this.gridMappingData.find(x => x.rowId == data.rowId);
            if (existingData) {
              form.get(resourcekey).setValue(existingData.selectedValue);
            }
          }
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
      externalId: this.data.externalId,
      templateId: 0,
      title: this.data.title
    }
    this.global360DataService.saveTemplate(requestObj).subscribe((response: any) => {
      if (response !== undefined && response !== null) {
        this.templateMappingForm.markAsPristine();
        this.templateMappingForm.markAsUntouched();
        this.router.navigate(['utilities/global360']);
      }
    });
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
    }, {   
      rel: 'edit',
      title: this.config.configservice.Resource?.gridRowEdit,
      iconName: 'mode_edit',
      label: this.config.configservice.Resource?.gridRowEdit,
      order: 2,
      accessKey: "e"
    }, {   
      rel: 'delete',
      title: this.config.configservice.Resource?.gridRowDelete,
      iconName: 'delete',
      label: this.config.configservice.Resource?.gridRowDelete,
      order: 3,
      accessKey: "d"
    }, {   
      rel: 'reload',
      title: this.config.configservice.Resource?.tltrefresh,
      iconName: 'restore',
      label: this.config.configservice.Resource?.tltrefresh,
      order: 4,
      accessKey: "r"
    }]);
  }

  ngOnDestroy() {
    this.getResourceSubscription.unsubscribe();
    this.routeSubscription.unsubscribe();
  }
}
