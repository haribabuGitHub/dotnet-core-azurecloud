import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, SimpleChanges, ChangeDetectorRef, Inject, LOCALE_ID } from '@angular/core';
import { FormGroup, FormBuilder } from '@angular/forms';
import { formatDate } from '@angular/common';

import { financialkeyURL, financialkeyControlDataURL, baseCodesPath, financiallistURL, financialkeydeleteURL } from '../../../../dxc-claims-lib/src/lib/service-resource.constant';
import { Mode, GridMode, ELookupType } from '../../../../dxc-claims-lib/src/lib/models/lookup/lookup';
import { EFieldsType, EAction, IRequest, EMethod, IDateProperties, IDropdownProperties, ICheckboxProperties, ICodeLookupProperties, IFieldsBaseProperties } from '../../../../dxc-claims-lib/src/lib/models/startup/configuration.model';
import { List } from 'immutable';
import { ResourceRequestService } from '../../../../dxc-claims-lib/src/lib/services/httpconfiguration/resourcerequest.service';
import { Observable } from 'rxjs';

const CodeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-crud-grid-demo',
  templateUrl: './crud-grid-demo.component.html',
  styleUrls: ['./crud-grid-demo.component.scss']
})
export class CrudGridDemoComponent implements OnInit {
  printOptionsList: any;
  message: { [key: string]: string };
  codeRequest = CodeRequest;
  claimsForm: FormGroup;


  constructor(private helper: ResourceRequestService, private fb: FormBuilder, @Inject(LOCALE_ID) private locale: string) {
    let url = '';
    url = this.helper.createCodePath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.codeRequest.url = url;

    this.claimsForm = this.fb.group({
      crudDataList: [[{ option: "", value: "" }]]
    });

  }

  ngOnInit() {

    this.message = {
      deleteSuccess: "Deleted Successfully",
      saveSuccess: "Saved Successfully",
      dropdownColumnName: "Dropdown",
      checkbox: "Checkbox",
      codelookupColumnName: "Single code lookup",
      gridfieldName: "Grid Fields",
      date: "Date",
      action: "Actions",
    }


    let data = [{
      id: 1,
      dropdown: 3,
      dropdownColumnName: "To Custom File Only",
      checkbox: true,
      //checkboxColumnName: "true",
      codelookup: { desc: "Express Mail", id: 7036, shortCode: "EML" },
      codelookupColumnName: "EML Express Mail",
      gridlookup: { name: "ab" },
      gridfieldName: "ab",
      date: formatDate(new Date(), 'MM/dd/yyyy', this.locale),
      //dateColumnName:formatDate(new Date(), 'dd/MM/yyyy', this.locale)
    },
    {
      id: 2,
      dropdown: 4,
      dropdownColumnName: "To Printer and Custom File Only",
      checkbox: false,
      //checkboxColumnName: "false",
      codelookup: { desc: "Regular Mail", id: 7035, shortCode: "RML" },
      codelookupColumnName: "RML Regular Mail",
      gridlookup: { name: "cd" },
      gridfieldName: "cd",
      date: formatDate(new Date(), 'MM/dd/yyyy', this.locale),
      //dateColumnName:formatDate(new Date(), 'dd/MM/yyyy', this.locale)
    },
    {
      id: 3,
      dropdown: 0,
      dropdownColumnName: "To Printer Only",
      checkbox: true,
      //checkboxColumnName: "true",
      codelookup: { desc: "FX Wires", id: 7038, shortCode: "FWR" },
      codelookupColumnName: "FWR FX Wires",
      gridlookup: { name: "bn" },
      gridfieldName: "bn",
      date: formatDate(new Date(), 'MM/dd/yyyy', this.locale),
      //dateColumnName:formatDate(new Date(), 'dd/MM/yyyy', this.locale)
    }]
    this.claimsForm.controls["crudDataList"].setValue(data);
  }

  dropdownField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'dropdown',
    viewValue: 'dropdownColumnName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'dropdownColumnName',
    style: '',
    visible: true,
    required: false,
    name: 'dropdown',
    options: [
      { value: 0, label: "To Printer Only" },
      { value: 1, label: "To File Only" },
      { value: 2, label: "To Printer and File" },
      { value: 3, label: "To Custom File Only" },
      { value: 4, label: "To Printer and Custom File Only" },
      { value: 5, label: "To ViewPost Only" },],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  checkboxField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'checkbox',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'checkbox',
    style: '',
    visible: true,
    required: false,
    name: 'checkbox',
    fieldType: EFieldsType.checkbox,
    value: 'checkbox',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  singleCodeLookupField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "id",
    codeRequest: this.codeRequest,
    disabled: false,
    readonly: false,
    label: 'codelookupColumnName',
    style: '',
    visible: true,
    required: false,
    name: 'codelookup',
    valueProperty: 'codelookup',
    fieldType: EFieldsType.codeLookup,
  }

  gridLookupField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "name",
    disabled: false,
    readonly: false,
    label: 'gridfieldName',
    style: '',
    visible: true,
    required: false,
    addrequired: true,
    autosearchrequired: false,
    name: 'gridlookup',
    codeRequest: null,
    valueProperty: 'gridlookup',
    fieldType: EFieldsType.crudLookup
  }

  dateField: IDateProperties = {
    theme: 'light',
    valueProperty: 'date',
    disableRipple: false,
    margin: '',
    disabled: false,
    readonly: false,
    label: 'date',
    style: '',
    visible: true,
    required: false,
    name: 'date',
    fieldType: EFieldsType.dxcDate,
    invalid: false,
    format: 'MM/dd/yyyy',
    iconSrc: ''
  };

  upsertFields: List<IFieldsBaseProperties> = List([

    this.dropdownField,
    this.checkboxField,
    this.singleCodeLookupField,

    this.dateField,
    this.gridLookupField

  ]);

  customColumnRenderer(data) {
    data.gridfieldName = data.gridlookup;
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.BEFORESAVE:
        if (Object.keys(obj.data.codelookup).length < 1 || obj.data.codelookup.id < 1) {
          obj.error.isError = true;
          obj.error.msg = "Single code lookup is required";
          return false;
        }
        break;

    }
  }
}





