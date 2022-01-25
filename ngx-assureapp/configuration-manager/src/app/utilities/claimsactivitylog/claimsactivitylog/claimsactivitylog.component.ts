import {
  MessageService, IRequest, EMethod, IFieldsBaseProperties, EFieldsType, EAction, IDropdownProperties, ICodeLookupProperties, ELookupType, Mode, GridMode,
  baseCodesPath, ITextEditorproperties, DxcCrudTableComponent, Button, ConfigurationsetupService
} from '@dxc-technology/halstack-angular';
import { HelperService } from '../helper.service';
import { FormGroup, FormBuilder, FormControl } from '@angular/forms';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { List } from 'immutable';
import { HttpParams } from '@angular/common/http';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';

const ClaimsActivityLogReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ClaimsActivityLogUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const ClaimsActivityLogCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const ClaimsActivityLogDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const ActivityTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const OperationRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-claimsactivitylog',
  templateUrl: './claimsactivitylog.component.html',
  styleUrls: ['./claimsactivitylog.component.scss']
})
export class ClaimsactivitylogComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', {
    static: false
  }) crudGridComponent: DxcCrudTableComponent;
  claimsActivityLogForm: FormGroup;
  claimsActivityLogReq: IRequest = ClaimsActivityLogReq;
  message: {
    [key: string]: string
  };
  claimsActivityLogCreateReq: IRequest = ClaimsActivityLogCreateReq;
  claimsActivityLogUpdateReq: IRequest = ClaimsActivityLogUpdateReq;
  claimsActivityLogDeleteRequest: IRequest = ClaimsActivityLogDeleteRequest;
  resources: any;
  resourceWidth: {
    [key: string]: string
  };
  allowUpdatePermission: boolean = true;
  operationRequest: IRequest = OperationRequest;
  activityTypeRequest: IRequest = ActivityTypeRequest;
  allowUpdate: boolean = false;
  lblheader: string;
  columns: Array<string>;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  gridToolbarList: List<Button>;

  constructor(private helper: HelperService, private messageService: MessageService, private fb: FormBuilder,
    private config: ConfigurationsetupService) {
    this.claimsActivityLogReq.url = this.helper.getUtilityPath('claimsactivitylogs');
    this.claimsActivityLogDeleteRequest.url = this.helper.getUtilityPath('claimsactivitylogs/{logId}');
    this.claimsActivityLogCreateReq.url = this.helper.getUtilityPath('claimsactivitylogs');
    this.claimsActivityLogUpdateReq.url = this.helper.getUtilityPath('claimsactivitylogs/{logId}');

    this.dataSubscription = this.helper.GetClaimActLogs().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      this.claimsActivityLogForm.get('tables').setValue(response.tables.claimsTablelist);
      this.tableNameField.options = [...response.tables.claimsTablelist];;
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.allowUpdate = true;
            this.setGridToolbar();
          }
        });
      }
      this.upsertFields = List([
        this.tableNameField,
        this.operationField,
        this.activityTypeField,
        this.logField
      ]);
    });

    let url = '';

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'OPERATION_TYPE'))
    this.operationRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_ACTIVITY_TYPE'))
    this.activityTypeRequest.url = url;
  }
  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  ngOnInit() {
    this.columns = ['tableName', 'operation', 'activityType', 'logText'];
    this.claimsActivityLogForm = this.fb.group({
      tables: [
        []
      ],
      claimsActivityLogs: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.lblheader = data._embedded.pageResources.lblheader.description;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        tableName: this.resources.lbltableName.description,
        operation: this.resources.lbloperation.description,
        activityType: this.resources.lblactivityType.description,
        logText: this.resources.lbllogText.description,
        validatetableNameField: this.resources.errorTableReq.description,
      }
    });
  }

  tableNameField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'tableId',
    viewValue: 'tableName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'tableName',
    style: '',
    visible: true,
    required: true,
    name: 'tableId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  operationField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "operationCode",
    codeRequest: this.operationRequest,
    disabled: false,
    readonly: false,
    label: 'operation',
    style: '',
    visible: true,
    required: true,
    name: 'operationCode',
    valueProperty: 'operationCode',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  activityTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "activityTypeCode",
    codeRequest: this.activityTypeRequest,
    disabled: false,
    readonly: false,
    label: 'activityType',
    style: '',
    visible: true,
    required: false,
    name: 'activityTypeCode',
    valueProperty: 'activityTypeCode',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  logField: ITextEditorproperties = {
    valueProperty: 'logTextHtmlComments',
    disabled: false,
    readonly: false,
    label: 'logText',
    id: '',
    result: '',
    style: '',
    visible: true,
    required: false,
    name: 'logTextHtmlComments',
    planeText: 'logText',
    fieldType: EFieldsType.textEditor,
    columnSize: 6,
      minHeight: '100',
      maxHeight: '101',
    inlineToolbar: false,
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.tableNameField,
    this.operationField,
    this.activityTypeField,
    this.logField
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.claimsActivityLogForm.markAsPristine();
        this.claimsActivityLogForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        this.claimsActivityLogUpdateReq.url = this.helper.getUtilityPath('claimsactivitylogs/{logId}').replace('{logId}', form.value.logId);
        break;
      case EAction.ONLOAD:
        let tableNameField = editableColumns.filter(({ name }) => name === this.tableNameField.name);
        if (tableNameField.count() > 0) {
          tableNameField.get(0).visible = true;
          if (tableNameField.get(0).options.length > 0) {
            form.get(this.tableNameField.name).setValue(tableNameField.get(0).options[0].value);
          }
        }
        break;  
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (isNaN(form.value.tableId) || form.value.tableId < 0) {
      error.isError = true;
      error.msg = this.resources.errorTableReq.description;
    } else if (Object.keys(form.value[this.operationField.name]).length == 0) {
      error.isError = true;
      error.msg = this.resources.errorOperationReq.description;
    }
  }


  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.claimsActivityLogCreateReq,
        order: 1,
        accessKey: "c"
      },
      {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.claimsActivityLogUpdateReq,
        order: 2,
        accessKey: "e"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.claimsActivityLogDeleteRequest,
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
