import { Router, ActivatedRoute } from '@angular/router';
import {
  fieldListUrl, fieldCreateUrl, MessageService, IRequest, EMethod, IFieldsBaseProperties,
  EFieldsType, ICheckboxProperties, ITextAreaInputProperties, ICodeLookupProperties, EAction, IOrghLookupProperties,
  IDropdownProperties, ITextInputProperties, ELookupType, Mode, GridMode, baseCodesPath, supplementalfieldsURL,
  baseGridStatePath, DefaultColumnSize, ConfigurationsetupService, Button
} from '@dxc-technology/halstack-angular';
import { SupplementalDataService } from './../../helper.service';
import { FormBuilder, FormGroup, FormControl, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ChangeDetectorRef, AfterViewInit, ViewChild } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';

const CodeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const SupplementalStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const SupplementalGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body: []
};

const ResRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const kCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body: {}
};

const TreeReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const OrghresourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const OrghStateReq: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const kSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-fields',
  templateUrl: './fields.component.html',
  styleUrls: ['./fields.component.scss'],
  providers: [SupplementalDataService]
})
export class FieldsComponent implements OnInit, OnChanges {
  public claimsForm: FormGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  tablename: any;
  fieldslist: any;
  sysTableName: any;
  usertablename: any;
  indexList: any;
  indexrow: any;
  dataloaded: boolean;
  addRequired: boolean;
  treeRequest: IRequest = TreeReq;
  orghresourceRequest: IRequest = OrghresourceReq;
  orghStateRequest: IRequest = OrghStateReq;
  codeRequest: IRequest = CodeRequest;
  resourceRequest: IRequest = ResRequest;
  gridStateRequest: IRequest = GridStateRequest;
  supplementalStateRequest: IRequest = SupplementalStateRequest;
  supplementalGridRequest: IRequest = SupplementalGridRequest;
  kCreateRequest: IRequest = kCreateReq;
  kSourceRquest: IRequest = kSourceReq;
  columns: Array<string>;
  message: { [key: string]: string };
  tabletype: any;
  pagetitle: any;
  fieldsdata: any;
  resourceSubscription: Subscription;
  getSupplementalFieldsSubscription: Subscription;
  enableFasSubscription: Subscription;
  isUpdatePermission: boolean;
  isFasEnabled: boolean;
  isFasEnabledFlag: boolean;
  isSuppDateUpdated: boolean;
  pageId: number;
  allowedLevel: string;
  gridToolbarList: List<Button>;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  constructor(private cdr: ChangeDetectorRef,
    private helper: SupplementalDataService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private config: ConfigurationsetupService) {
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
    this.isFasEnabledFlag = false;
    this.isFasEnabled = false;
    this.dataloaded = false;
    this.addRequired = false;
    this.isSuppDateUpdated = false;
    this.allowedLevel = "DT";
    this.claimsForm = this.createFormBuilder();

    this.route.queryParamMap.subscribe((params) => {
      this.usertablename = params.get('usertablename');
      this.sysTableName = params.get('sysTableName');
      this.tablename = this.usertablename + '|' + this.sysTableName;
      this.isUpdatePermission = params.get('isUpdatePermission') == "true" ? true : false;
      this.isFasEnabled = params.get('isFasEnabled') == "true" ? true : false;
    });

    let url = '';
    url = this.helper.getCodesPath(baseCodesPath);
    this.codeRequest.url = url;

    let supplementalgridstateurl = '';
    supplementalgridstateurl = this.helper.getResourcePath(baseGridStatePath.replace('{gridid}', 'supplementalgrid'));
    this.supplementalStateRequest.url = supplementalgridstateurl;

    let supplementalurl = '';
    supplementalurl = this.helper.getUtilityPath(supplementalfieldsURL.replace('{gridId}', '0'));
    this.supplementalGridRequest.url = supplementalurl;
    this.supplementalGridRequest.body = { "TableType": "6", "SysFieldName": "", "SysTableName": this.sysTableName, "UserPrompt": "", "FieldType": "26", "Lob": "", "RowId": 0 };
  }

  createFormBuilder() {
    this.claimsForm = this.fb.group({

      indexList: [[]],
      fieldList: [[]],
      listRow: [[]],
      fieldType: [[]],
      sourceField: [[]],
      adminTrackTableName: [[]],
      displayField: [[]],
      lobField: [[]],
      codeFileId: [[]],
      ddUsersGroups: [[]],
      size: '',
      ddInputformat: [[]],
      pattern: [[]],
      enableFasFlag: false,
      codeLookupField1: [[]],
      useorghTypeColumn: [[]]



    });
    return this.claimsForm;
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }


  ngOnInit() {

    this.tabletype = this.route.snapshot.routeConfig.data.tabletype;
    this.pagetitle = this.route.snapshot.routeConfig.data.pagetitle;

    if (this.isUpdatePermission) {
      this.addRequired = true;
      this.setGridToolbar();
    }

    if (this.isFasEnabled && (this.helper.getFasReportableList.toString().includes(this.sysTableName))) {
      this.isFasEnabledFlag = true;
    }
    this.pageId = this.helper.getPageId(this.pagetitle);

    this.resourceSubscription = this.helper.getResource(this.pageId).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.dataloaded = true;
      this.message = {
        deleteSuccess: this.resources.deleteSuccessMsg.description,
        saveSuccess: this.resources.saveSuccessMsg.description,
        displaySeq: this.resources.displaySeqMsg.description,
        sysFieldName: this.resources.systemFieldNameMsg.description,
        userPrompt: this.resources.userPromptMsg.description,
        saveButton: this.resources.btnSaveSuppDataFeild.description,
        fieldType: this.resources.fieldTypeMsg.description,
        selectedfieldType: this.resources.fieldTypeMsg.description,
        size: this.resources.sizeMsg.description,
        required: this.resources.requiredMsg.description,
        chkBoxSearchable: this.resources.lblisSearchable.description,
        lookupFlag: this.resources.lookupField.description,
        delete: this.resources.deleteMsg.description,
        pattern: this.resources.patternMsg.description,
        groupAssocs: this.resources.groupAssocsMsg.description,

        Actions: this.resources.actionsMsg.description,
        useorghTypeColumn: this.resources.codeLookupField1Msg.description,
        codeLookupField1: this.resources.codeLookupField1Msg.description,
        gridLookupField1: this.resources.lblgridfields.description,
        sourceField: this.resources.sourceFieldMsg.description,
        ddUsersGroups: this.resources.lblUsersGroups.description,
        ddInputformat: this.resources.lblInputFormat.description,
        adminTrackTableName: this.resources.lbladmintrack.description,
        displayField: this.resources.lbldisplayfield.description,
        lobField: this.resources.lbllob.description,
        codeFileId: this.resources.lblcodefile.description,
        chkhtmltextconfig: this.resources.lblhtmltext.description,
        multiSelect: this.resources.lblmultiselect.description,
        fasReportable: this.resources.lblfasfield.description,
        supplementalGridName: this.resources.lblHistoryGrid.description


      };
    });

    if (this.pagetitle === 'juristables') {
      this.addRequired = false;
      this.setGridToolbar();
    }
    this.columns = ['displaySeq', 'sysFieldName', 'userPrompt', 'selectedfieldType', 'size', 'required', 'delete', 'pattern', 'groupAssocs', 'fasReportable'];

    this.getSupplementalFieldsSubscription = this.helper.getFieldData(this.sysTableName, 0, this.pagetitle).subscribe((response) => {

      this.fieldsdata = response;

      this.claimsForm.get('fieldType').setValue(response.group.displaycolumn[0].control[1].option);
      this.selectedfieldType.options = [...this.claimsForm.value.fieldType];

      this.claimsForm.get('sourceField').setValue(response.group.displaycolumn[7].control[1].option);
      this.sourceField.options = [...this.claimsForm.value.sourceField];

      this.claimsForm.get('adminTrackTableName').setValue(response.adminTables);
      this.adminTrackTableName.options = [...this.claimsForm.value.adminTrackTableName];

      this.claimsForm.get('codeFileId').setValue(response.codeFileId);
      this.codeFileId.options = [...this.claimsForm.value.codeFileId];


      this.claimsForm.get('ddUsersGroups').setValue(response.group.displaycolumn[3].control[3].option);
      this.ddUsersGroups.options = [...this.claimsForm.value.ddUsersGroups];

      this.claimsForm.get('ddInputformat').setValue(response.group.displaycolumn[5].control[0].option);
      this.ddInputformat.options = [...this.claimsForm.value.ddInputformat];

      this.claimsForm.get('pattern').setValue(response.group.displaycolumn[5].control[4].controls[1].option);
      this.pattern.options = [...this.claimsForm.value.pattern];

      this.claimsForm.get('lobField').setValue(response.group.displaycolumn[2].control[0].option);
      this.lobField.options = [...this.claimsForm.value.lobField];
      this.claimsForm.get('codeLookupField1').setValue(response.multiCodeLookupValues);

      this.claimsForm.get('useorghTypeColumn').setValue(response.multiCodeLookupValues);

      let enhPolFlag = this.fieldsdata.internal.filter((x) => (x.name === "EnhPolFlag"))[0];
      let trackPolFlag = this.fieldsdata.internal.filter((x) => (x.name === "TrackPolFlag"))[0];
      let dataCollectionFlag = this.fieldsdata.internal.filter((x) => (x.name === "UseIncidentCollection"))[0];

      if (enhPolFlag.text === "0") {
        this.selectedfieldType.options = this.selectedfieldType.options.filter(item => item.value !== '19');
      }

      if (trackPolFlag.text === "0") {
        this.selectedfieldType.options = this.selectedfieldType.options.filter(item => item.value !== '18');
      }

      if (dataCollectionFlag.text === "0") {
        this.selectedfieldType.options = this.selectedfieldType.options.filter(item => (item.value !== '35' && item.value !== '36' && item.value !== '40'));
      }
    })
    if (this.fieldsdata != undefined && this.isFasEnabledFlag) {
      this.upsertFields = this.upsertFields.push(this.fasReportable);
    }
    this.kCreateRequest.url = this.helper.getUtilityPath(fieldCreateUrl.replace('{formname}', this.pagetitle).replace('{tablename}', this.sysTableName));
    this.kCreateRequest.url = this.kCreateRequest.url.replace('{type}', this.tabletype);
    this.kCreateRequest.body = this.fieldsdata;
    this.kSourceRquest.url = this.helper.getUtilityPath(fieldListUrl.replace('{formname}', this.pagetitle).replace('{tablename}', this.sysTableName));

    if (this.pagetitle != 'supplementaltables' && this.pagetitle != 'admintables') {
      this.editableColumnsArray.section.splice(1, 1);
    }
    this.enableFas();
  }

  enableFas() {
    this.enableFasSubscription = this.claimsForm.get('enableFasFlag').valueChanges.subscribe((val) => {
      this.helper.markFasFields(this.sysTableName, this.tabletype, val).subscribe((response) => {
        this.crudGridComponent.bindOptions();
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
        this.router.navigateByUrl(this.router.url);

      });
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
    }
  }

  ngAfterViewInit() {
    this.cdr.detectChanges();
  }

  useorghTypeColumn: IOrghLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
    topnode: [],
    disabled: true,
    readonly: false,
    treerequest: this.treeRequest,
    orghresourceRequest: this.orghresourceRequest,
    orghStateRequest: this.orghStateRequest,
    label: 'useorghTypeColumn',
    level: this.allowedLevel,
    style: '',
    visible: false,
    required: false,
    name: 'useorghTypeColumn',
    valueProperty: 'useorghTypeColumn',
    removeiconarialabel: '',
    fieldType: EFieldsType.orghLookup,
    isApplyChangeEvent: true
  }

  codeLookupField1: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
    codeRequest: this.codeRequest,
    disabled: true,
    readonly: false,
    label: 'codeLookupField1',
    style: '',
    visible: true,
    required: false,
    name: 'codeLookupField1',
    valueProperty: 'codeLookupField1',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  gridLookupField1: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
    disabled: false,
    readonly: false,
    label: 'gridLookupField1',
    style: '',
    visible: false,
    required: false,
    addrequired: true,
    autosearchrequired: false,
    codeRequest: null,
    name: 'gridLookupField1',
    valueProperty: 'gridLookupField1',
    fieldType: EFieldsType.crudLookup,
    minimumColumns: 1,
    maximumColumns: 1,
    isApplyChangeEvent: true
  }

  supplementalGridLookupField: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "id",
    codeRequest: this.supplementalGridRequest,
    supplementalgridstateRequest: this.supplementalStateRequest,
    disabled: false,
    readonly: false,
    label: 'supplementalGridName',
    style: '',
    visible: false,
    required: false,
    name: 'supplementalgrid',
    allowServerFilter: false,
    valueProperty: 'supplementalgrid',
    fieldType: EFieldsType.supplementalGrid,
    isApplyChangeEvent: true
  }

  displaySeq: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'selecteddisplaySeq',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'displaySeq',
    style: '',
    visible: false,
    required: false,
    name: 'displaySeq',
    fieldType: EFieldsType.textInput,
    assistiveText: 'selecteddisplaySeq',
    columnSize: DefaultColumnSize

  };

  sysFieldName: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'selectedsysFieldName',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'sysFieldName',
    style: '',
    visible: true,
    required: true,
    name: 'sysFieldName',
    fieldType: EFieldsType.textInput,
    assistiveText: 'selectedsysFieldName',
    columnSize: DefaultColumnSize

  };

  userPrompt: ITextAreaInputProperties = {
    id: '',
    autosizeMaxRows: 5,
    autosizeMinRows: 2,
    textareaAutosize: true,
    value: '',
    valueProperty: 'userPrompt',
    disabled: false,
    readonly: false,
    label: 'userPrompt',
    style: '',
    visible: true,
    required: true,
    name: 'userPrompt',
    fieldType: EFieldsType.textArea,
    maxLength: 4000,
    columnSize: DefaultColumnSize,
    size: 'fillParent'
  };

  selectedfieldType: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'fieldType',
    viewValue: 'selectedfieldType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'selectedfieldType',
    style: '',
    visible: true,
    required: true,
    name: 'selectedfieldType',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  size: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'size',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'size',
    style: '',
    visible: false,
    required: false,
    name: 'size',
    fieldType: EFieldsType.textInput,
    assistiveText: 'size',
    columnSize: DefaultColumnSize
  };

  required: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'required',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'required',
    style: '',
    visible: true,
    required: false,
    name: 'required',
    fieldType: EFieldsType.checkbox,
    value: 'required',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  fasReportable: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'fasReportable',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'fasReportable',
    style: '',
    visible: false,
    required: false,
    name: 'fasReportable',
    fieldType: EFieldsType.checkbox,
    value: 'fasReportable',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  delete: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'delete',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: true,
    readonly: false,
    label: 'delete',
    style: '',
    visible: true,
    required: false,
    name: 'delete',
    fieldType: EFieldsType.checkbox,
    value: 'delete',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  pattern: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'pattern',
    viewValue: 'pattern',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'pattern',
    style: '',
    visible: false,
    required: false,
    name: 'pattern',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  ddInputformat: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'selectedddInputformat',
    viewValue: 'ddInputformat',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'ddInputformat',
    style: '',
    visible: false,
    required: false,
    name: 'ddInputformat',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  groupAssocs: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'selectedgroupAssocs',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'groupAssocs',
    style: '',
    visible: false,
    required: false,
    name: 'groupAssocs',
    fieldType: EFieldsType.checkbox,
    value: 'selectedgroupAssocs',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  sourceField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'sourceField',
    viewValue: 'sourceField',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'sourceField',
    style: '',
    visible: true,
    required: false,
    name: 'sourceField',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  adminTrackTableName: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'adminTrackTableName',
    viewValue: 'adminTrackTableName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'adminTrackTableName',
    style: '',
    visible: false,
    required: false,
    name: 'adminTrackTableName',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  displayField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'displayField',
    viewValue: 'displayField',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'displayField',
    style: '',
    visible: false,
    required: false,
    name: 'displayField',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  lobField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'lobField',
    viewValue: 'lobField',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'lobField',
    style: '',
    visible: false,
    required: false,
    name: 'lobField',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  codeFileId: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'codeFileId',
    viewValue: 'codeFileId',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'codeFileId',
    style: '',
    visible: false,
    required: false,
    name: 'codeFileId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  chkBoxSearchable: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'chkBoxSearchable',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'chkBoxSearchable',
    style: '',
    visible: false,
    required: false,
    name: 'chkBoxSearchable',
    fieldType: EFieldsType.checkbox,
    value: 'chkBoxSearchable',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  lookupFlag: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'lookupFlag',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'lookupFlag',
    style: '',
    visible: false,
    required: false,
    name: 'lookupFlag',
    fieldType: EFieldsType.checkbox,
    value: 'lookupFlag',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  chkhtmltextconfig: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'chkhtmltextconfig',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'chkhtmltextconfig',
    style: '',
    visible: false,
    required: false,
    name: 'chkhtmltextconfig',
    fieldType: EFieldsType.checkbox,
    value: 'chkhtmltextconfig',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  multiSelect: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'multiSelect',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'multiSelect',
    style: '',
    visible: false,
    required: false,
    name: 'multiSelect',
    fieldType: EFieldsType.checkbox,
    value: 'multiSelect',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  ddUsersGroups: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'ddUsersGroups',
    viewValue: 'ddUsersGroups',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'ddUsersGroups',
    style: '',
    visible: false,
    required: false,
    name: 'ddUsersGroups',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.displaySeq,
    this.selectedfieldType,
    this.delete,
    this.userPrompt,
    this.sysFieldName,
    this.gridLookupField1,
    this.supplementalGridLookupField,
    this.adminTrackTableName,
    this.displayField,
    this.lobField,
    this.codeFileId,
    this.chkBoxSearchable,
    this.chkhtmltextconfig,
    this.multiSelect,
    this.ddUsersGroups,
    this.required,
    this.lookupFlag,
    this.fasReportable,
    this.ddInputformat,
    this.pattern,
    this.size
  ]);

  upsertFields2: List<IFieldsBaseProperties> = List([

    this.sourceField,
    this.codeLookupField1,
    this.useorghTypeColumn


  ]);

  editableColumnsArray = {
    "viewmode": "TAB",
    "section": [
      {
        "fields": this.upsertFields,
        "title": this.resources != null ? this.resources.lbladdFieldDetails.description : 'Field Details',
        "id": "title1",
        "class": "col-md-3"
      },
      {
        "fields": this.upsertFields2,
        "title": this.resources != null ? this.resources.lbladdFieldAssociation.description : 'Group Association',
        "id": "title2",
        "class": "col-md-2"
      }
    ]
  };

  customColumnRenderer = (data) => {

    data.required = data.required ? 'True' : 'False';
    data.delete = data.delete ? 'True' : 'False';
    data.fasReportable = data.fasReportable ? 'True' : 'False';
  }

  saveSupp = () => {

    this.helper.saveSupplementals(this.sysTableName, this.tabletype, this.pagetitle).subscribe((response) => {
      if (response !== undefined && response !== null &&
        response.msgStatus !== undefined) {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
      }
    })

  }

  backScreen = () => {
    if (this.pagetitle === 'supplementaltables') {

      this.router.navigate(['utilities/supplementaldata']);
    }

    else {
      this.router.navigate(['utilities/' + this.pagetitle]);
    }

  }

  savefields = (fieldcontrols, obj) => {

    var fieldTypeVaue = fieldcontrols.group.displaycolumn[0].control.filter((x) => (x.name === "FieldType"))[0];
    fieldTypeVaue.text = obj.data.selectedfieldType;

    if (obj.data.sourceField != null && obj.data.sourceField != "" && obj.data.sourceField != "0") {
      var sourcefieldname = this.sourceField.options.filter((x) => (x.value === obj.data.sourceField))[0];
      var sourceFieldValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "SourceField"))[0];
      var listValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "GAList"))[0];
      var listtypeValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "ListType"))[0];
      var galistValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "GAListHidden"))[0];

      if (obj.data.useorghTypeColumn.length > 0) {
        var codeIds = obj.data.useorghTypeColumn.map(function (a) { return a.id }).join(" ");

        if (obj.data.useorghTypeColumn != null) {
          galistValue.value = codeIds;
          galistValue.text = codeIds;
        }
        listtypeValue.text = obj.data.sourceField;
        listtypeValue.value = obj.data.sourceField;

        fieldcontrols.GAListHidden = codeIds;
        sourceFieldValue.text = obj.data.sourceField + ',' + sourcefieldname.fieldname;
        sourceFieldValue.value = obj.data.sourceField + ',' + sourcefieldname.fieldname;
        fieldcontrols.assoField = sourcefieldname.fieldname;
        listValue.codetable = obj.data.sourceField.split('*')[0];
        listValue.codeid = galistValue.value;
        listValue.text = codeIds;
        listValue.value = codeIds;
        fieldcontrols.multiCodeLookup = obj.data.useorghTypeColumn;
      }
      else {
        if (obj.data.codeLookupField1.length > 0) {
          var codeIds = obj.data.codeLookupField1.map(function (a) { return a.id }).join(" ");

          if (obj.data.codeLookupField1 != null) {
            galistValue.value = codeIds;
            galistValue.text = codeIds;
          }
          listtypeValue.text = obj.data.sourceField;
          listtypeValue.value = obj.data.sourceField;

          fieldcontrols.GAListHidden = codeIds;
          sourceFieldValue.text = obj.data.sourceField + ',' + sourcefieldname.fieldname;
          sourceFieldValue.value = obj.data.sourceField + ',' + sourcefieldname.fieldname;
          fieldcontrols.assoField = sourcefieldname.fieldname;
          listValue.codetable = obj.data.sourceField.split('*')[0];
          listValue.codeid = galistValue.value;
          listValue.text = codeIds;
          listValue.value = codeIds;
          fieldcontrols.multiCodeLookup = obj.data.codeLookupField1;
        }

      }
      fieldcontrols.gaListbtn = false;
    }
    else {
      var sourcefieldname = this.sourceField.options.filter((x) => (x.value === obj.data.sourceField))[0];
      var sourceFieldValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "SourceField"))[0];
      var listValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "GAList"))[0];
      var listtypeValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "ListType"))[0];
      var galistValue = fieldcontrols.group.displaycolumn[7].control.filter((x) => (x.name === "GAListHidden"))[0];

      var codeId = "";

      galistValue.value = codeId;
      galistValue.text = codeId;

      listtypeValue.text = obj.data.sourceField;
      listtypeValue.value = obj.data.sourceField;

      fieldcontrols.GAListHidden = codeId;
      sourceFieldValue.text = "";
      sourceFieldValue.value = "";
      fieldcontrols.assoField = "";
      listValue.codetable = "";
      listValue.codeid = galistValue.value;
      listValue.text = codeId;
      listValue.value = codeId;
      fieldcontrols.multiCodeLookup = [];

    }

    var userpromptValue = fieldcontrols.group.displaycolumn[1].control.filter((x) => (x.name === "UserPrompt"))[0];
    obj.data.userPrompt = obj.data.userPrompt.replace(/\,/g, "").replace("_", "");
    userpromptValue.text = obj.data.userPrompt;
    fieldcontrols.userPrompt = obj.data.userPrompt;

    var sysfieldValue = fieldcontrols.group.displaycolumn[1].control.filter((x) => (x.name === "SysFieldName"))[0];
    sysfieldValue.text = obj.data.sysFieldName;
    fieldcontrols.sysFieldName = obj.data.sysFieldName;

    var deleteflagValue = fieldcontrols.group.displaycolumn[0].control.filter((x) => (x.name === "DeleteFlag"))[0];
    deleteflagValue.text = obj.data.delete ? '-1' : '0';
    fieldcontrols.deleteFlag = obj.data.delete;

    if (obj.data.selectedfieldType != '31') {
      var requiredflagValue = fieldcontrols.group.displaycolumn[4].control.filter((x) => (x.name === "RequiredFlag"))[0];
      requiredflagValue.text = obj.data.required ? 'true' : 'false';
      fieldcontrols.requiredFlag = obj.data.required;
    }
    if (obj.data.selectedfieldType == '25') {

      if (obj.data.chkhtmltextconfig === null) {
        obj.data.chkhtmltextconfig = false;
      }
      var htmltextValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "chkhtmltextconfig"))[0];
      htmltextValue.text = obj.data.chkhtmltextconfig ? 'true' : 'false';
      fieldcontrols.chkHtmlTextConfig = obj.data.chkhtmltextconfig;
    }

    if (obj.data.selectedfieldType == '17' && Array.isArray(obj.data.gridLookupField1)) {
      if (obj.data.gridLookupField1.length < this.gridLookupField1.minimumColumns) {
        this.resources.alertminimumColumn.description = this.resources.alertminimumColumn.description.replaceAll("1", this.gridLookupField1.minimumColumns);
        this.messageService.Error(this.resources.alertminimumColumn.description);
        obj.form.setErrors({ 'invalid': true });
        return false;

      }
      var columns = obj.data.gridLookupField1.map(function (a) { return a.desc }).join(",");

      var gridColumns = fieldcontrols.group.displaycolumn[8].control.filter((x) => (x.name === "Columns"))[0];
      gridColumns.text = columns;
      gridColumns.value = columns;
      fieldcontrols.columns = columns;
      fieldcontrols.hdnColName = columns;
      fieldcontrols.hdnColCnt = obj.data.gridLookupField1.length;
    }

    if (obj.data.selectedfieldType == '26' && Array.isArray(obj.data.supplementalgrid)) {
      var columns = obj.data.supplementalgrid.map(function (a) { return a.desc }).join(",");


      var gridColumns = fieldcontrols.group.displaycolumn[8].control.filter((x) => (x.name === "Columns"))[0];
      gridColumns.text = columns;
      gridColumns.value = columns;
      fieldcontrols.columns = columns;
      fieldcontrols.hdnColName = columns;
      fieldcontrols.hdnColCnt = obj.data.supplementalgrid.length;
      if (this.sysTableName.toUpperCase() === "CLAIM_SUPP") {
        var lobFieldValues = fieldcontrols.group.displaycolumn[2].control.filter((x) => (x.name === "LineOfBusinessSuppGrid"))[0];

        lobFieldValues.text = obj.data.lobField;
        lobFieldValues.value = obj.data.lobField;



      }

    }
    if (obj.data.selectedfieldType == '8' || obj.data.selectedfieldType == '16' || obj.data.selectedfieldType == '23' || obj.data.selectedfieldType == '2') {
      var codefileValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "CodeFileId"))[0];
      codefileValue.text = obj.data.codeFileId;
      codefileValue.value = obj.data.codeFileId;
    }

    if (obj.data.selectedfieldType == '22') {
      if (obj.data.multiSelect === null) {
        obj.data.multiSelect = false;
      }
      var multiselectValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "MultiSelect"))[0];
      multiselectValue.text = obj.data.multiSelect ? 'true' : 'false';
      fieldcontrols.multiSelect = obj.data.multiSelect;

      var userValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "ddUsersGroups"))[0];
      userValue.text = obj.data.ddUsersGroups;
      userValue.value = obj.data.ddUsersGroups;
      fieldcontrols.ddUsersGroupsSelectedValue = obj.data.ddUsersGroups;

    }

    if (obj.data.selectedfieldType == '0') {
      var isPatternValue = fieldcontrols.group.displaycolumn[5].control.filter((x) => (x.name === "IsPattern"))[0];
      var fieldsizeValue = fieldcontrols.group.displaycolumn[6].control.filter((x) => (x.name === "FieldSize"))[0];
      if (obj.data.ddInputformat != "Patterned") {
        fieldsizeValue.text = obj.data.size;
        fieldcontrols.fieldSize = obj.data.size;
        fieldcontrols.isPattern = "0";
        isPatternValue.text = "0";
        isPatternValue.value = "0";
      }

      else {

        if (obj.data.pattern == "(###) ###-####   Ext. #####") {

          fieldsizeValue.text = '30';
        }
        else if (obj.data.pattern == "(###) ###-####") {
          fieldsizeValue.text = '14';
        }
        else if (obj.data.pattern == "###-##-####") {
          fieldsizeValue.text = '11';
        }
        else if (obj.data.pattern == "#####-####") {
          fieldsizeValue.text = '10';
        }
        fieldcontrols.fieldSize = fieldsizeValue.text;
        var Ispattern = fieldcontrols.group.displaycolumn[5].control[4].controls.filter((x) => (x.name === "IsPatternRad"))[0];
        Ispattern.text = "1";
        Ispattern.value = "1";
        var patternValue = fieldcontrols.group.displaycolumn[5].control[4].controls.filter((x) => (x.name === "Pattern"))[0];
        isPatternValue.text = "1";
        isPatternValue.value = "1";
        fieldcontrols.isPattern = "1";
        patternValue.text = obj.data.pattern;
        patternValue.value = obj.data.pattern;
        fieldcontrols.patterned = obj.data.pattern;



      }


    }

    if (obj.data.selectedfieldType == '41') {
      var admintableValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "AdminTrackTableName"))[0];
      admintableValue.text = obj.data.adminTrackTableName;
      admintableValue.value = obj.data.adminTrackTableName;

      var displayValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "AdminTrackDisplayFld"))[0];
      displayValue.text = obj.data.displayField;
      displayValue.value = obj.data.displayField;
    }

    if (obj.data.selectedfieldType == '5' || obj.data.selectedfieldType == '14' || obj.data.selectedfieldType == '6') {
      var codefileValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "CodeFileId"))[0];
      codefileValue.text = obj.data.codeFileId;
      codefileValue.value = obj.data.codeFileId;

      if (obj.data.chkBoxSearchable === null) {
        obj.data.chkBoxSearchable = false;
      }
      var chksearchValue = fieldcontrols.group.displaycolumn[3].control.filter((x) => (x.name === "chkBoxSearchable"))[0];
      chksearchValue.text = obj.data.chkBoxSearchable ? 'true' : 'false';
      fieldcontrols.chkBoxSearchable = obj.data.chkBoxSearchable;

    }

    if ((this.pagetitle === 'systemadmintables' || this.pagetitle === 'admintables') && obj.data.selectedfieldType != "41") {
      if (obj.data.lookupFlag === null) {
        obj.data.lookupFlag = false;
      }
      var lookupValue = fieldcontrols.group.displaycolumn[4].control.filter((x) => (x.name === "LookupFlag"))[0];
      lookupValue.text = obj.data.lookupFlag ? 'true' : 'false';
      fieldcontrols.lookupFlag = obj.data.lookupFlag;

    }


    var fasReportableValue = fieldcontrols.group.displaycolumn[4].control.filter((x) => (x.name === "FASReportableflag"))[0];
    fasReportableValue.text = obj.data.fasReportable ? 'true' : 'false';
    fieldcontrols.fasReportableflag = obj.data.fasReportable;

  }

  disableGroupAssociationFields = (fieldType, form) => {

    if (fieldType != '') {

      switch (fieldType) {
        case '41':
        case '26':
        case '35':
        case '40':
          if (this.pagetitle === 'supplementaltables') {
            this.sourceField.disabled = true;
          }
          else {
            this.sourceField.disabled = false;
          }



          break;

        default:
          this.sourceField.disabled = false;
          break;
      }
    }
  }

  markRequiredFields = (fieldType, form) => {
    if (fieldType != '') {

      switch (fieldType) {
        case '41':
          this.adminTrackTableName.required = true;
          break;
        case '17':
          this.gridLookupField1.required = true;
          break;
        case '26':
          this.supplementalGridLookupField.required = true;
          break;
        case '22':
          this.ddUsersGroups.required = true;
          break;
        case '0':
          this.ddInputformat.required = true;
          this.pattern.required = true;
          this.size.required = true;
          break;
        case '6':
        case '8':
        case '5':
        case '14':
        case '23':
        case '16':
        case '36':
          this.codeFileId.required = true;

          break;
        default:
          this.adminTrackTableName.required = false;
          this.codeFileId.required = false;
          this.ddUsersGroups.required = false;
          this.ddInputformat.required = false;
          this.pattern.required = false;
          this.size.required = false;
          this.gridLookupField1.required = false;
          this.supplementalGridLookupField.required = false;
          break;
      }
    }
  }

  showhidefields = (editableColumns, obj) => {

    let fieldsize = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'size');
    let gridfield = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'gridLookupField1');
    let orghType: any;
    let codelookupType: any;
    let sourceFieldValue: any;
    if (this.editableColumnsArray.section[1] != undefined && this.editableColumnsArray.section[1] != null) {
      orghType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'useorghTypeColumn');
      codelookupType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'codeLookupField1');
      sourceFieldValue = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'sourceField');

    }

    let patternType = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'pattern');
    let inputFormat = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'ddInputformat');
    let adminName = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'adminTrackTableName');
    let displayFieldName = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'displayField');
    let lobFieldName = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'lobField');

    let codeId = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'codeFileId');
    let chksearchable = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'chkBoxSearchable');
    let htmlconfig = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'chkhtmltextconfig');
    let multiselectvalue = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'multiSelect');
    let usergroup = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'ddUsersGroups');
    let requiredFlag = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'required');
    let deleteFlag = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'delete');
    let supplementalgridfield = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'supplementalgrid');


    if (obj != '') {

      switch (obj) {
        case '41':
          fieldsize.get(0).visible = false; //admintracking lookup
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = true;
          displayFieldName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '31':
          fieldsize.get(0).visible = false; //checkbox
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = false;
          supplementalgridfield.get(0).visible = false;
          break;

        case '10':
          fieldsize.get(0).visible = false; //claimnumber lookup
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '6':
          fieldsize.get(0).visible = false; //code
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = true;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '2':
          fieldsize.get(0).visible = false; //currency
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          if (this.fieldsdata.useMultiCurrency) {
            codeId.get(0).visible = true;
            this.message.codeFileId = 'Currency Type';
          }
          else {
            codeId.get(0).visible = false;
          }

          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '3':
          fieldsize.get(0).visible = false; //date
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '42':
          fieldsize.get(0).visible = false; //email
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '8':
          fieldsize.get(0).visible = false; //entity
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '12':
          fieldsize.get(0).visible = false; //event number lookup
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '11':
          fieldsize.get(0).visible = false; //free text
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '17':
          fieldsize.get(0).visible = false; //grid
          gridfield.get(0).visible = true;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '26':
          fieldsize.get(0).visible = false; //Supplemental History Grid
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          if (this.sysTableName.toUpperCase() === "CLAIM_SUPP") {
            lobFieldName.get(0).visible = true;
          }

          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = false;
          supplementalgridfield.get(0).visible = true;
          break;

        case '25':
          fieldsize.get(0).visible = false; //html text
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = true;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '23':
          fieldsize.get(0).visible = false; //hyper link
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '5':
          fieldsize.get(0).visible = false; //multitext/codes
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = true;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '14':
          fieldsize.get(0).visible = false; //multicode
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = true;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '16':
          fieldsize.get(0).visible = false; //multientity
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;
        case '15':
          fieldsize.get(0).visible = false; //multi state
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '1':
          fieldsize.get(0).visible = false; //number
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '9':
          fieldsize.get(0).visible = false; //state
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '0':
          fieldsize.get(0).visible = false; //string
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = true;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '4':
          fieldsize.get(0).visible = false; //time
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '22':
          fieldsize.get(0).visible = false;  //user lookup
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = true;
          usergroup.get(0).visible = true;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '13':
          fieldsize.get(0).visible = false; //vehicle lookup
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '35':
          fieldsize.get(0).visible = false; //attachment data collection
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '40':
          fieldsize.get(0).visible = false; //notes data collection
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;

        case '36':
          fieldsize.get(0).visible = false; //multi entity data collection
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).visible = true;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;


        default:
          fieldsize.get(0).visible = false;
          gridfield.get(0).visible = false;
          patternType.get(0).visible = false;
          inputFormat.get(0).visible = false;
          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            sourceFieldValue.get(0).visible = true;
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }
          codeId.get(0).visible = false;
          chksearchable.get(0).visible = false;
          htmlconfig.get(0).visible = false;
          multiselectvalue.get(0).visible = false;
          usergroup.get(0).visible = false;
          adminName.get(0).visible = false;
          lobFieldName.get(0).visible = false;
          displayFieldName.get(0).visible = false;
          requiredFlag.get(0).visible = true;
          supplementalgridfield.get(0).visible = false;
          break;
      }

      if (obj == '41') {
        this.adminTrackTableName.required = true;

      }
      else {
        this.adminTrackTableName.required = false;
      }
    }

  }

  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
    this.getSupplementalFieldsSubscription.unsubscribe();
    this.enableFasSubscription.unsubscribe();

  }

  disableFields = (fieldsName, shouldDisable) => {
    let field = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === fieldsName);
    field.get(0).disabled = shouldDisable;
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.ONCLOSEPOPUP:
        this.router.navigateByUrl(this.router.url);
        this.claimsForm.markAsPristine();
        break;
      case EAction.CHANGE:
        var updatedDate = this.resources.lblupdatedDate.description;
        var updatedUser = this.resources.lblupdatedUser.description;
        if (obj.control && obj.control.name === this.supplementalGridLookupField.name) {
          if (obj.data.length > 0) {
            var filterValue = obj.data.filter(function (node) {
              return node.desc == updatedDate && node.desc == updatedUser;
            });
            if (filterValue.length == 0 && !this.isSuppDateUpdated) {
              obj.data.splice(0, 0, { shortCode: "", desc: updatedUser }, { shortCode: "", desc: updatedDate });
              this.isSuppDateUpdated = true;
            }
          }
        }
        if (obj.control && obj.control.name === this.selectedfieldType.name) {
          this.fieldsdata.group.displaycolumn[0].control[0].text = '0';
          this.fieldsdata.group.displaycolumn[9].control[1].text = obj.data;
          this.fieldsdata.group.displaycolumn[8].control[7].text = "FIELDTYPE";
          this.fieldsdata.group.displaycolumn[0].control[1].text = obj.data;
          this.fieldsdata.group.displaycolumn[0].control[1].value = obj.data;
          this.fieldsdata.group.displaycolumn[1].control[0].text = form.value.userPrompt;
          this.fieldsdata.group.displaycolumn[1].control[1].text = form.value.sysFieldName;

          if (obj.data === '8' || obj.data === '16') {
            this.message.codeFileId = this.resources.lblentityfile.description;

          }
          else if (obj.data === '23') {
            this.message.codeFileId = this.resources.lblhyperlink.description;
          }
          else {
            this.message.codeFileId = this.resources.lblcodefile.description;

          }
          this.helper.fieldsDataChanged(this.fieldsdata).subscribe((response) => {

            this.claimsForm.get('adminTrackTableName').setValue(response.adminTables);
            this.adminTrackTableName.options = [...response.adminTables];

            this.claimsForm.get('codeFileId').setValue(response.codeFileId);
            this.codeFileId.options = [...response.codeFileId];


          });
          this.showhidefields(editableColumns, obj.data);
          if ((this.pagetitle === 'systemadmintables' || this.pagetitle === 'admintables') && obj.data != "41") {
            this.lookupFlag.visible = true;

          }
          else {
            this.lookupFlag.visible = false;
          }
          this.markRequiredFields(obj.data, obj.form);

          if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
            this.disableGroupAssociationFields(obj.data, obj.form);

          }
          if (obj.data === "17") {
            this.helper.gridDetails(this.supplementalGridRequest.body).subscribe((response) => {
              this.gridLookupField1.minimumColumns = response.minimumColumns;
              this.gridLookupField1.maximumColumns = response.maximumColumns;
            });
          }
        }

        if (obj.control && obj.control.name === this.adminTrackTableName.name) {
          if (obj.form.value.rowId == undefined && this.crudGridComponent != null && !this.crudGridComponent.isEditForm) {
            let usertable = this.adminTrackTableName.options.filter(({ value }) => value === obj.data)[0].label;
            let systemtable = obj.data;


            this.helper.getAdminTablesData(usertable, systemtable).subscribe((response) => {
              this.displayField.options = response;

            });
          }


        }

        if (obj.control && obj.control.name === this.sourceField.name) {
          let orghType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'useorghTypeColumn');
          let codelookupType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'codeLookupField1');

          this.codeRequest.url = this.helper.getCodesPath(baseCodesPath);
          let codetablename = obj.data.split('*')[0];
          if (obj.data != '') {

            if (codetablename === 'DEPARTMENT' || codetablename === 'LOCATION' || codetablename === 'REGION' || codetablename === 'CLIENT' || codetablename === 'COMPANY' || codetablename === 'DIVISION'
              || codetablename === 'OPERATION' || codetablename === 'FACILITY') {
              orghType.get(0).visible = true;
              codelookupType.get(0).visible = false;
              this.allowedLevel = this.helper.getAllowedLevel(codetablename);


              this.useorghTypeColumn.level = this.allowedLevel;

            }
            else {
              orghType.get(0).visible = false;
              codelookupType.get(0).visible = true;
            }
          }
          else {
            orghType.get(0).visible = false;
            codelookupType.get(0).visible = true;
          }

          this.codeRequest.url = this.codeRequest.url.replace('{codetable}', codetablename);

          if (obj.data != '') {
            this.codeLookupField1.disabled = false;
            this.useorghTypeColumn.disabled = false;
          }
          else {

            this.codeLookupField1.disabled = true;

            this.useorghTypeColumn.disabled = true;
          }
          this.crudGridComponent.claimsForm.get('codeLookupField1').setValue([]);
          this.crudGridComponent.claimsForm.get('useorghTypeColumn').setValue([]);

        }

        if (obj.control && obj.control.name === this.ddInputformat.name) {
          let patternType = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'pattern');
          let inputFormat = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'ddInputformat');
          let fieldsize = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'size');

          if (obj.data != '') {
            if (obj.data === 'FreeForm') {
              fieldsize.get(0).visible = true;
              patternType.get(0).visible = false;
            }
            else {
              fieldsize.get(0).visible = false;
              patternType.get(0).visible = true;
            }
          }

        }

        if (obj.control && obj.control.name === this.adminTrackTableName.name) {
          let displayFieldName = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'displayField');

          if (obj.data != '') {
            displayFieldName.get(0).visible = true;


          }
          else {
            displayFieldName.get(0).visible = false;
          }

        }
        break;
      case EAction.ONRENDER:
        if (this.enableFasSubscription != null) {
          this.enableFasSubscription.unsubscribe();
        }
        let fasColumns = obj.data.filter((x) => (x.fasReportable == "True"));
        if (fasColumns.length > 0 && obj.data.length === fasColumns.length) {
          this.claimsForm.get('enableFasFlag').setValue(true);
        }
        this.enableFas();
        let fasReportable = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'fasReportable');
        if (this.isFasEnabledFlag) {
          fasReportable.get(0).visible = true;
          this.upsertFields = this.upsertFields.push(this.fasReportable);
        }
        else {
          fasReportable.get(0).visible = false;
        }

        if (this.crudGridComponent != null && !this.isFasEnabledFlag) {
          this.crudGridComponent.displayedColumns = this.crudGridComponent.displayedColumns.filter(item => item !== 'fasReportable');
        }
        break;
      case EAction.BEFORESAVE:
        if (obj.data.rowId > 0) {
          this.kCreateRequest.methodtype = EMethod.PUT;
          this.kCreateRequest.url = this.helper.getUtilityPath(fieldCreateUrl.replace('{formname}', this.pagetitle).replace('{tablename}', this.sysTableName).replace('{controlId}', obj.data.rowId));
        }
        else {
          this.kCreateRequest.methodtype = EMethod.POST;
          this.kCreateRequest.url = this.kSourceRquest.url;
        }
        const isValidForm = this.helper.validateFieldsForm(this.claimsForm, this.resources, obj);
        if (!isValidForm) {
          obj.form.setErrors({ 'invalid': true });
          return false;
        }
        this.savefields(this.fieldsdata, obj);
        this.kCreateRequest.body = this.fieldsdata;
        break;
      case EAction.EDIT:
        obj.data.selectedfieldType = obj.data.fieldType.text;
        let fieldtype = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'selectedfieldType');
        fieldtype.get(0).disabled = true;
        obj.data.required = obj.data.required ? 'True' : 'False';
        obj.data.delete = obj.data.delete ? 'True' : 'False';
        obj.data.fasReportable = obj.data.fasReportable ? 'True' : 'False';
        if (this.pagetitle != 'supplementaltables' && this.pagetitle != 'admintables') {
          this.editableColumnsArray.section.splice(1, 1);
        }
        if (obj.data.rowId > 0) {
          this.getSupplementalFieldsSubscription = this.helper.getFieldData(this.sysTableName, obj.data.rowId, this.pagetitle).subscribe((response) => {
            this.fieldsdata = response;
            this.claimsForm.get('adminTrackTableName').setValue(response.codeFileId);
            this.adminTrackTableName.options = [...response.codeFileId];
            this.claimsForm.get('useorghTypeColumn').setValue(response.multiCodeLookupValues);
            this.claimsForm.get('codeFileId').setValue(response.codeFileId);
            this.codeFileId.options = [...response.codeFileId];
            if (obj.data.SelectedfieldId == "17" && this.crudGridComponent != null) {
              var gridValues = [];
              var Id = 0;
              obj.data.gridLookupField1 = [];
              gridValues = response.columns.split(',');
              for (let value of gridValues) {
                obj.data.gridLookupField1.push({ id: Id, shortCode: '', desc: value });
                Id++;
              }
              this.crudGridComponent.claimsForm.get('gridLookupField1').setValue(obj.data.gridLookupField1);
              this.helper.gridDetails(this.supplementalGridRequest.body).subscribe((response) => {
                this.gridLookupField1.minimumColumns = response.minimumColumns;
                this.gridLookupField1.maximumColumns = response.maximumColumns;
              });
            }
            if (obj.data.SelectedfieldId == "26" && this.crudGridComponent != null) {
              var supplementalValues = [];
              var indexId = 0;
              obj.data.supplementalgrid = [];
              supplementalValues = response.columns.split(',');
              for (let value of supplementalValues) {
                obj.data.supplementalgrid.push({ id: indexId, shortCode: '', desc: value });
                indexId++;
              }
              this.crudGridComponent.claimsForm.get('supplementalgrid').setValue(obj.data.supplementalgrid);
              if (this.sysTableName.toUpperCase() === "CLAIM_SUPP" && response.multiCodeLookup.length > 0) {
                this.crudGridComponent.claimsForm.get('lobField').setValue(response.multiCodeLookup[0].value);
              }
            }
            this.claimsForm.get('lobField').setValue(response.group.displaycolumn[2].control[0].option);
            this.lobField.options = [...this.claimsForm.value.lobField];
            this.claimsForm.get('codeLookupField1').setValue(response.multiCodeLookupValues);
            if (this.fieldsdata.chkBoxSearchable != null && this.crudGridComponent != null) {
              this.crudGridComponent.claimsForm.get('chkBoxSearchable').setValue(this.fieldsdata.chkBoxSearchable);
            }
            if (this.fieldsdata.multiSelect != null && this.crudGridComponent != null) {
              this.crudGridComponent.claimsForm.get('multiSelect').setValue(this.fieldsdata.multiSelect);
            }
            if (this.fieldsdata.chkHtmlTextConfig != null && this.crudGridComponent != null) {
              this.crudGridComponent.claimsForm.get('chkhtmltextconfig').setValue(this.fieldsdata.chkHtmlTextConfig);
            }
            if (obj.data.codeFileId == "0" && this.crudGridComponent != null) {
              obj.data.codeFileId = this.fieldsdata.selectedCodeFileId;
              this.crudGridComponent.claimsForm.get('codeFileId').setValue(obj.data.codeFileId);
            }
            this.crudGridComponent.claimsForm.get('lookupFlag').setValue(this.fieldsdata.lookupFlag);
            if (obj.data.SelectedfieldId == "22" && this.crudGridComponent != null) {
              obj.data.ddUsersGroups = this.fieldsdata.ddUsersGroupsSelectedValue;
              this.crudGridComponent.claimsForm.get('ddUsersGroups').setValue(obj.data.ddUsersGroups);
            }
            let sourceFieldValue = this.fieldsdata.group.displaycolumn[7].control.filter((x) => (x.name === "SourceField"))[0];
            if (this.crudGridComponent != null) {
              this.crudGridComponent.claimsForm.get('sourceField').setValue("");
              if (obj.data.assoField != null && obj.data.assoField != "") {
                this.crudGridComponent.claimsForm.get('sourceField').setValue(sourceFieldValue.value);
                obj.data.codeLookupField1 = this.fieldsdata.multiCodeLookupValues;
                this.crudGridComponent.claimsForm.get('codeLookupField1').setValue(obj.data.codeLookupField1);
                if (this.pagetitle === 'supplementaltables' && this.fieldsdata.orgControls) {
                  obj.data.useorghTypeColumn = this.fieldsdata.multiCodeLookupValues;
                  this.crudGridComponent.claimsForm.get('useorghTypeColumn').setValue(obj.data.useorghTypeColumn);
                }
              }
            }
            this.claimsForm.get('sourceField').setValue(sourceFieldValue.option);
            this.sourceField.options = [...this.claimsForm.value.sourceField];

            if (obj.data.SelectedfieldId == "41" && this.crudGridComponent != null) {
              var admintableValue = this.fieldsdata.group.displaycolumn[3].control.filter((x) => (x.name === "AdminTrackTableName"))[0];
              var displayValue = this.fieldsdata.group.displaycolumn[3].control.filter((x) => (x.name === "AdminTrackDisplayFld"))[0];
              this.crudGridComponent.claimsForm.get('adminTrackTableName').setValue(admintableValue.value);
              this.crudGridComponent.claimsForm.get('displayField').setValue(displayValue.value);
              let tablename = this.adminTrackTableName.options.filter(({ value }) => value === admintableValue.value)[0].label;
              let usertable = tablename.split('~')[1]
              let systemtable = admintableValue.value + '~' + tablename.split('~')[0];
              this.helper.getAdminTablesData(usertable, systemtable).subscribe((response) => {
                this.displayField.options = response;
                this.displayField.visible = true;
              });
            }
            if (obj.data.SelectedfieldId == "0" && this.crudGridComponent != null) {
              this.size.visible = true;
              this.ddInputformat.visible = true;
              if (obj.data.pattern != "") {
                this.pattern.visible = true;
                this.crudGridComponent.claimsForm.get('ddInputformat').setValue("Patterned");
              }
              else {
                this.pattern.visible = false;
                this.crudGridComponent.claimsForm.get('ddInputformat').setValue("FreeForm");
              }
            }
          });
        }

        this.disableFields('delete', false);
        this.disableFields('sysFieldName', true);
        this.disableFields('pattern', true);
        this.disableFields('ddInputformat', true);
        this.disableFields('size', true);
        this.disableFields('multiSelect', true);
        this.disableFields('ddUsersGroups', true);
        this.disableFields('adminTrackTableName', true);

        this.showhidefields(editableColumns, obj.data.SelectedfieldId);
        if ((this.pagetitle === 'systemadmintables' || this.pagetitle === 'admintables') && obj.data.SelectedfieldId != "41") {
          this.lookupFlag.visible = true;
        }
        else {
          this.lookupFlag.visible = false;
        }
        this.markRequiredFields(obj.data.SelectedfieldId, obj.form);
        if (this.pagetitle === 'supplementaltables' || this.pagetitle === 'admintables') {
          this.disableGroupAssociationFields(obj.data.SelectedfieldId, obj.form);
        }
        break;
      case EAction.ADD:
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
        this.router.navigateByUrl(this.router.url);
        break;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'edit',
        title: this.config.configservice.Resource?.gridRowEdit,
        iconName: 'mode_edit',
        label: this.config.configservice.Resource?.gridRowEdit,
        request: this.kCreateRequest,
        order: 2
      }]);
    if (this.addRequired) {
      this.gridToolbarList = this.gridToolbarList.push({   
        rel: 'add',
        title: this.config.configservice.Resource?.add,
        iconName: 'add',
        label: this.config.configservice.Resource?.add,
        request: this.kCreateRequest,
        order: 1
      });

      this.gridToolbarList = this.gridToolbarList.push({   
        rel: 'reload',
        title: this.config.configservice.Resource?.tltrefresh,
        iconName: 'restore',
        label: this.config.configservice.Resource?.tltrefresh,
        order: 3
      });
    }
  }
}
