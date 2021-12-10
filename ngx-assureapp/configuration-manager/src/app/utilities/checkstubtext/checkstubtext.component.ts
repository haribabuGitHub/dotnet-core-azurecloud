import {
  MessageService,
  IRequest,
  EMethod,
  IFieldsBaseProperties,
  EFieldsType,
  EAction,
  DxcCrudTableComponent,
  ConfigurationsetupService,
  Button,
  baseCodesPath,
  ICodeLookupProperties,
  ELookupType,
  Mode,
  GridMode,
  ITextAreaInputProperties
} from '@dxc-technology/halstack-angular';
import {
  CheckstubtextService}
   from './helper.service'
import {
  FormGroup,
  FormBuilder,
  FormControl
} from '@angular/forms';
import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild
} from '@angular/core';
import {
  List
} from 'immutable';
import {
  Subscription
} from 'rxjs';
import { take } from 'rxjs/operators';
import { HttpParams } from '@angular/common/http';

const CheckStubTextReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const CheckStubTextUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


const CheckStubTextCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const CheckStubTextDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const ListStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const ListTransTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-checkstubtext',
  templateUrl: './checkstubtext.component.html',
  styleUrls: ['./checkstubtext.component.scss']
})
export class CheckstubtextComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  checkStubTextForm: FormGroup;
  checkStubTextReq: IRequest = CheckStubTextReq;
  message: { [key: string]: string };
  checkStubTextCreateReq: IRequest = CheckStubTextCreateReq;
  checkStubTextUpdateReq: IRequest = CheckStubTextUpdateReq;
  checkStubTextDeleteRequest: IRequest = CheckStubTextDeleteRequest;
  resources: any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  listStateRequest: IRequest = ListStateRequest;
  listTransTypeRequest: IRequest = ListTransTypeRequest;
  pagingOptions = [5,10,15];

  constructor(private helper: CheckstubtextService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.checkStubTextReq.url = this.helper.getUtilityPath('checkstubtexts');
    this.checkStubTextDeleteRequest.url = this.helper.getUtilityPath('checkstubtexts/{rowId}');
    this.checkStubTextCreateReq.url = this.helper.getUtilityPath('checkstubtexts');
    this.checkStubTextUpdateReq.url = this.helper.getUtilityPath('checkstubtexts/{rowId}');

    let url = '';
    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'STATES'))
    this.listStateRequest.url = url;
    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'))
    this.listTransTypeRequest.url = url;
  }

  ngOnInit(): void {
    this.columns = ['state','transType','stubText'];
    this.checkStubTextForm = this.fb.group({
      checkStubTexts:new FormControl(''),
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        state: this.resources.lblstate.description,
        transType: this.resources.lbltransType.description,
        stubText: this.resources.lblstubText.description,
        jurisdiction: this.resources.lblstate.description,
        transactionType: this.resources.lbltransType.description,
        validatestubText: this.resources.stubTextReqError.description,
        validatelistStateCode: this.resources.stateReqError.description,
        validatelistTransTypeCode: this.resources.transReqError.description,
      }
    });

    this.listTransTypeRequest.params = new HttpParams()
    .set('SkipLobCheck', "true");
    
    this.dataSubscription = this.helper.GetCheckStubTextsPermissions().pipe(take(1)).subscribe((response: any) => {
      if (response && response.links) {
        response.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
  }

  stateField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "listStateId",
    codeRequest: this.listStateRequest,
    disabled: false,
    readonly: false,
    label: 'state',
    style: '',
    visible: true,
    required: true,
    name: 'listStateCode',
    valueProperty: 'listStateCode',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }


  transTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "listTransTypeId",
    codeRequest: this.listTransTypeRequest,
    disabled: false,
    readonly: false,
    label: 'transType',
    style: '',
    visible: true,
    required: true,
    name: 'listTransTypeCode',
    valueProperty: 'listTransTypeCode',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }

  stubTextField: ITextAreaInputProperties = {
    id: '',
    columnSize: 3, 
    autosizeMaxRows: 5,
    autosizeMinRows: 3,
    textareaAutosize: true,
    value: '',
    valueProperty: 'stubText',
    disabled: false,
    readonly: false,
    label: 'stubText',
    style: '',
    visible: true,
    required: true,
    name: 'stubText',
    fieldType: EFieldsType.textArea,
    maxLength:100
  };



  upsertFields: List<IFieldsBaseProperties> = List([
    this.stateField,
    this.transTypeField,
    this.stubTextField,
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.checkStubTextForm.markAsPristine();
        this.checkStubTextForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        this.checkStubTextUpdateReq.url = this.helper.getUtilityPath('checkstubtexts/{rowId}').replace('{rowId}', form.value.rowId);
        break;
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (Object.keys(form.value[this.stateField.name]).length == 0) {
      error.isError = true;
      error.msg = this.resources.stateReqError.description;
    } else if (Object.keys(form.value[this.transTypeField.name]).length == 0) {
      error.isError = true;
      error.msg = this.resources.transReqError.description;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.checkStubTextCreateReq,
      order: 0,
      accessKey: "c"
    },
    {
      rel: 'edit',
      title: this.config.configservice.Resources?.gridRowEdit?.description,
      iconName: 'mode_edit',
      label: this.config.configservice.Resources?.gridRowEdit?.description,
      request: this.checkStubTextUpdateReq,
      order: 2,
      accessKey: "e"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.checkStubTextDeleteRequest,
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
