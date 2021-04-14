import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, SimpleChanges, ChangeDetectorRef, Inject, LOCALE_ID, ViewChild } from '@angular/core';
import { FormGroup, FormBuilder } from '@angular/forms';
import { formatDate } from '@angular/common';

import { financialkeyURL, financialkeyControlDataURL, baseCodesPath, financiallistURL, financialkeydeleteURL, supplementalfieldsURL, baseGridStatePath } from '../../../../dxc-claims-lib/src/lib/service-resource.constant';
import { Mode, GridMode, ELookupType } from '../../../../dxc-claims-lib/src/lib/models/lookup/lookup';
import { EFieldsType, EAction,IRequest, EMethod, IDateProperties, IDropdownProperties, ICheckboxProperties, ICodeLookupProperties, IFieldsBaseProperties, IOrghLookupProperties } from '../../../../dxc-claims-lib/src/lib/models/startup/configuration.model';
import { List } from 'immutable';
import { ResourceRequestService } from '../../../../dxc-claims-lib/src/lib/services/httpconfiguration/resourcerequest.service';
import { Observable } from 'rxjs';
import { AssureCrudTableComponent } from '../../../../dxc-claims-lib/src/lib/components/crud-table/crud-table.component';


const CodeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const SupplementalGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body:[]
};

const TreeReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,
 
};

const OrghresourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,
 
};

const OrghStateReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,
 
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
  supplementalGridRequest =SupplementalGridRequest;
  treeRequest: IRequest = TreeReq;
  orghresourceRequest: IRequest = OrghresourceReq;
  orghStateRequest: IRequest = OrghStateReq;
  gridStateRequest: IRequest = GridStateRequest;
  claimsForm: FormGroup;
  @ViewChild('crudgridcomponent', {static: false}) crudGridComponent: AssureCrudTableComponent;

  

  constructor(private helper: ResourceRequestService, private fb: FormBuilder, @Inject(LOCALE_ID) private locale: string) {
    let url = '';
    url = this.helper.createCodePath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.codeRequest.url = url;

    let gridstateurl = '';
    gridstateurl = this.helper.createResourcePath(baseGridStatePath.replace('{gridid}', 'supplementalgrid'));
    this.gridStateRequest.url = gridstateurl; 

    let suppurl = '';
    suppurl = this.helper.createUtiltyPath(supplementalfieldsURL.replace('{gridId}', '0'));
    this.supplementalGridRequest.url = suppurl;
    this.supplementalGridRequest.body = {"TableType":"6","SysFieldName":"test","SysTableName":"CLAIM_SUPP","UserPrompt":"test1","FieldType":"26","Lob":"241","RowId":0};


    this.claimsForm = this.fb.group({
      crudDataList: [[{ option: "", value: "" }]]
    });

  }

  ngOnInit() {

    this.message = {
      deleteSuccess: "Deleted Successfully",
      saveSuccess: "Saved Successfully",
      dropdownColumnName: "Multiselect Dropdown",
      checkbox: "Checkbox",
      codelookupColumnName: "Multi code lookup",
      supplementalGridName: "Supplemental History Grid Lookup",
      gridfieldName: "Grid Fields",
      date: "Date",
      useorghTypeColumn: 'Orgh Lookup',
      action: "Actions",
    }


    let data = [{
      id:1,
      dropdown: [{value: 3, label: "To Custom File Only"}],
      dropdownColumnName: "To Custom File Only",
      codelookup: [{ desc: "Express Mail", id: 7036, shortCode: "EML" }],
      codelookupColumnName: "EML Express Mail",
      supplementalgrid: [{ shortCode: "",desc: "Updated by User", id: 0},{ shortCode: "",desc: "Updated Date", id: 1},{shortCode: "", desc: "Reinsurance Code", id: 3008}],
      supplementalGridName: "Updated by User,Updated Date,Reinsurance Code",
      orghlookup: { shortCode: "8-PMC", desc: "Pharmacists Mutual Companies", id: 199, table: "" }, 
      useorghTypeColumn: "8-PMC Pharmacists Mutual Companies"
      
    },
    {
      id:2,
      dropdown: [{value: 4, label: "To Printer and Custom File Only"}],
      dropdownColumnName: "To Printer and Custom File Only",
      codelookup: [{ desc: "Regular Mail", id: 7035, shortCode: "RML" }],
      codelookupColumnName: "RML Regular Mail",
      supplementalgrid: [{ shortCode: "",desc: "Updated by User", id: 0},{ shortCode: "",desc: "Updated Date", id: 1},{shortCode: "", desc: "ImageRight Drawer", id: 2990}],
      supplementalGridName: "Updated by User,Updated Date,ImageRight Drawer",
      orghlookup: { shortCode: "O7", desc: "Oak Department", id: 420617, table: "" },
      useorghTypeColumn: "O7 Oak Department"
      
    },
    {
      id:3,
      dropdown: [{value: 0, label: "To Printer Only"},{value: 1, label: "To File Only"} ],
      dropdownColumnName: "To Printer Only , To File Only",
     codelookup: [{ desc: "FX Wires", id: 7038, shortCode: "FWR" }],
      codelookupColumnName: "FWR FX Wires",
      supplementalgrid: [{ shortCode: "",desc: "Updated by User", id: 0},{ shortCode: "",desc: "Updated Date", id: 1},{ shortCode: "",desc: "ImageRight Drawer", id: 2990},{ shortCode: "",desc: "Cash Take", id: 3041}],
      supplementalGridName: "Updated by User,Updated Date,ImageRight Drawer,Cash Take",
      orghlookup: { shortCode: "8-PMC", desc: "Pharmacists Mutual Companies", id: 199, table: "" },
      useorghTypeColumn: "8-PMC Pharmacists Mutual Companies"
      
    }]
    this.claimsForm.controls["crudDataList"].setValue(data);
  }

  dropdownField: IDropdownProperties = {
    theme: 'light',
    multiple: true,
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
    {value: 0, label: "To Printer Only"},
    {value: 1, label: "To File Only"},
    {value: 2, label: "To Printer and File"},
    {value: 3, label: "To Custom File Only"},
    {value: 4, label: "To Printer and Custom File Only"},
    {value: 5, label: "To ViewPost Only"}],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true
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
    visible: false,
    required: false,
    name: 'checkbox',
    fieldType: EFieldsType.checkbox,
    value: 'checkbox',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  singleCodeLookupField: ICodeLookupProperties = { 
    lookupType: ELookupType.MULTI,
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
    isApplyChangeEvent: true
  }

  supplementalGridLookupField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "id",
    codeRequest: this.supplementalGridRequest,
    supplementalgridstateRequest: this.gridStateRequest,
    disabled: false,
    readonly: false,
    label: 'supplementalGridName',
    style: '',
    visible: true,
    required: false,
    name: 'supplementalgrid',
    valueProperty: 'supplementalgrid',
    fieldType: EFieldsType.supplementalGrid,
    isApplyChangeEvent: true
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
    fieldType: EFieldsType.crudLookup,
    isApplyChangeEvent: true 
  }
  useorghTypeColumn: IOrghLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
	topnode: [],
    disabled: true,
    readonly: false,
	treerequest: this.treeRequest,
	orghresourceRequest:  this.orghresourceRequest,
   orghStateRequest:  this.orghStateRequest,
    label: 'useorghTypeColumn',
    style: '',
    visible: true,
    required: false,
    name: 'orghlookup',
    valueProperty: 'orghlookup',
	removeiconarialabel: '',
    fieldType: EFieldsType.orghLookup,
    isApplyChangeEvent: true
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
    format:'MM/dd/yyyy',
    iconSrc:''
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.dropdownField,
    this.singleCodeLookupField,
    this.useorghTypeColumn,
    this.supplementalGridLookupField

  ]);

  customColumnRenderer(data) {
    data.dropdownColumnName = data.dropdown.map(function(a){return a.label}).join(',');
  }


  formControlUpdater = (obj) => {
    const rowData = obj.data;
    const action = obj.action;
	
     
    if(obj.control.name==='supplementalgrid')
	{
		if(rowData.length>0)
		{
      var filterValue = obj.data.filter(function(node) {
       
        return node.desc=='Updated by User' || node.desc=='Updated Date';
    });

    if(filterValue.length == 0)
    {
      obj.data.push({shortCode: "", desc: "Updated by User", id: 0},{shortCode: "", desc: "Updated Date", id: 1});
    }
 
		
		}
		
	}
		
		
  }

}





