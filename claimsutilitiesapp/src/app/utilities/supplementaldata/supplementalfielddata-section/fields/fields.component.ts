import { Router, ActivatedRoute } from '@angular/router';
import { fieldListUrl, fieldCreateUrl, MessageService, IRequest, EMethod, IFieldsBaseProperties, EFieldsType, ICheckboxProperties, ITextAreaInputProperties, ICodeLookupProperties, EAction, IOrghLookupProperties, IDropdownProperties, ITextInputProperties, ELookupType, Mode, GridMode, baseCodesPath } from 'dxc-claims-lib';
import { SupplementalDataService } from './../../helper.service';
import { FormBuilder, FormGroup, FormControl, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ChangeDetectorRef, AfterViewInit, ViewChild } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { AssureCrudTableComponent } from 'dxc-claims-lib/lib/components/crud-table/crud-table.component';

const CodeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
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
  public fieldListform: FormGroup;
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
  fasReportableList: any;
  @ViewChild('crudgridcomponent', {static: false}) crudGridComponent: AssureCrudTableComponent;

  
  constructor(private cdr: ChangeDetectorRef, private helper: SupplementalDataService, private messageService: MessageService, private route: ActivatedRoute, private router: Router,
    private fb: FormBuilder) {
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
	this.isFasEnabledFlag = false;
    this.isFasEnabled = false;
    this.dataloaded = false;
    this.addRequired = false;
    this.fieldListform = this.createFormBuilder();

    this.route.queryParamMap.subscribe((params) => {
      this.usertablename = params.get('usertablename');
      this.sysTableName = params.get('sysTableName');
      this.tablename = this.usertablename + '|' + this.sysTableName;
	  this.isUpdatePermission = params.get('isUpdatePermission')=="true" ? true : false;
	  this.isFasEnabled = params.get('isFasEnabled')=="true" ? true : false;
    });


    let url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.codeRequest.url = url;

  }

  createFormBuilder() {
    this.fieldListform = this.fb.group({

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
      enableFasFlag: false


    });
    return this.fieldListform;
  }

  setFormBuilder(value) {
    this.fieldListform.patchValue(value);
  }


  ngOnInit() {

    this.tabletype = this.route.snapshot.routeConfig.data.tabletype;
    this.pagetitle = this.route.snapshot.routeConfig.data.pagetitle;
  
    if(this.isUpdatePermission){
		this.addRequired = true;
  }
  
	this.fasReportableList = ['EVENT_SUPP','CLAIM_SUPP','CLAIMANT_SUPP','POLICY_SUPP','UNIT_X_CLAIM_SUPP','CLAIM_X_PROPERTYLOSS_SUPP','CLAIM_X_LIABILITYLOSS_SUPP','CLAIM_ADJ_SUPP',
  'LITIGATION_SUPP','DEFENDANT_SUPP','EXPERT_SUPP','EMP_SUPP','PI_X_INJURY_SUPP','ENTITY_SUPP'];

	if (this.isFasEnabled && (this.fasReportableList.includes(this.sysTableName)))
                {
                    this.isFasEnabledFlag = true;
                }
	
    this.resourceSubscription = this.helper.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.dataloaded = true;
      this.message = {
        deleteSuccess: this.resources.deleteSuccessMsg.description,
        saveSuccess: this.resources.saveSuccessMsg.description,
        displaySeq: this.resources.displaySeqMsg.description,
        sysFieldName: this.resources.systemFieldNameMsg.description,
        userPrompt: this.resources.userPromptMsg.description,

        fieldType: this.resources.fieldTypeMsg.description,
        selectedfieldType: this.resources.fieldTypeMsg.description,
        size: this.resources.sizeMsg.description,
        required: this.resources.requiredMsg.description,
        chkBoxSearchable: this.resources.lblisSearchable.description,
        delete: this.resources.deleteMsg.description,
        pattern: this.resources.patternMsg.description,
        groupAssocs: this.resources.groupAssocsMsg.description,

        Actions: this.resources.actionsMsg.description,
        useorghTypeColumn: this.resources.codeLookupField1Msg.description,
        codeLookupField1: this.resources.codeLookupField1Msg.description,
        gridLookupField1: this.resources.lblgridfields.description,
        sourceField: this.resources.sourceFieldMsg.description,
        ddUsersGroups: this.resources.sourceFieldMsg.description,
        ddInputformat: this.resources.lblInputFormat.description,
        adminTrackTableName: this.resources.lbladmintrack.description,
        displayField: this.resources.lbldisplayfield.description,
        lobField: this.resources.lbllob.description,
        codeFileId: this.resources.lblcodefile.description,
        chkhtmltextconfig: this.resources.lblhtmltext.description,
        multiSelect: this.resources.lblmultiselect.description,
        fasReportable: this.resources.lblfasfield.description


      };
    });

    if (this.pagetitle === 'juristables') {
      this.addRequired = false;
    }
    this.columns = ['displaySeq', 'sysFieldName', 'userPrompt', 'selectedfieldType', 'size', 'required', 'delete', 'pattern', 'groupAssocs', 'action'];

    this.getSupplementalFieldsSubscription = this.helper.getFieldData(this.sysTableName, 0).subscribe((response) => {

      this.fieldsdata = response;
      if (this.isFasEnabledFlag) {

        this.columns.push("fasReportable");

      }

      this.fieldListform.get('fieldType').setValue(response.group.displaycolumn[0].control[1].option);
      this.selectedfieldType.options = [...this.fieldListform.value.fieldType];

      this.fieldListform.get('sourceField').setValue(response.group.displaycolumn[7].control[1].option);
      this.sourceField.options = [...this.fieldListform.value.sourceField];

      this.fieldListform.get('adminTrackTableName').setValue(response.adminTables);
      this.adminTrackTableName.options = [...this.fieldListform.value.adminTrackTableName];

      this.fieldListform.get('codeFileId').setValue(response.codeFileId);
      this.codeFileId.options = [...this.fieldListform.value.codeFileId];


      this.fieldListform.get('ddUsersGroups').setValue(response.group.displaycolumn[3].control[3].option);
      this.ddUsersGroups.options = [...this.fieldListform.value.ddUsersGroups];

      this.fieldListform.get('ddInputformat').setValue(response.group.displaycolumn[5].control[0].option);
      this.ddInputformat.options = [...this.fieldListform.value.ddInputformat];

      this.fieldListform.get('pattern').setValue(response.group.displaycolumn[5].control[4].controls[1].option);
      this.pattern.options = [...this.fieldListform.value.pattern];


    })
    if (this.fieldsdata != undefined && this.isFasEnabledFlag) {

      this.columns.push("fasReportable");
      this.upsertFields = this.upsertFields.push(this.fasReportable);
    }


    this.kCreateRequest.url = this.helper.getUtilityPath(fieldCreateUrl.replace('{formname}', 'supplementaltables').replace('{tablename}', this.sysTableName));
    this.kCreateRequest.url = this.kCreateRequest.url.replace('{type}', this.tabletype);
    this.kCreateRequest.body = this.fieldsdata;
    this.kSourceRquest.url = this.helper.getUtilityPath(fieldListUrl.replace('{formname}', 'supplementaltables').replace('{tablename}', this.sysTableName));

    if (this.pagetitle != 'supplementaldata') {
      this.editableColumnsArray.section.splice(1, 1);
    }

    this.enableFasSubscription = this.fieldListform.get('enableFasFlag').valueChanges.subscribe((val) => {

      this.helper.markFasFields(this.sysTableName, this.tabletype, val).subscribe((response) => {
        this.crudGridComponent.bindOptions(); 
        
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
    lookupType: ELookupType.SINGLE,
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
    style: '',
    visible: true,
    required: false,
    name: 'useorghTypeColumn',
    valueProperty: 'useorghType',
    removeiconarialabel: '',
    fieldType: EFieldsType.orghLookup
  }

  codeLookupField1: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
    codeRequest: this.codeRequest,
    disabled: false,
    readonly: false,
    label: 'codeLookupField1',
    style: '',
    visible: true,
    required: false,
    name: 'codeLookupField1',
    valueProperty: 'useCodeType',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }
  gridLookupField1: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "test",
    disabled: true,
    readonly: false,
    label: 'gridLookupField1',
    style: '',
    visible: true,
    required: false,
    addrequired: true,
    autosearchrequired: false,
    codeRequest: null,
    name: 'gridLookupField1',
    valueProperty: 'usegridType',
    fieldType: EFieldsType.crudLookup,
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
    assistiveText: 'selecteddisplaySeq'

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
    assistiveText: 'selectedsysFieldName'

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
    maxLength: 4000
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
    disabled: true,
    readonly: false,
    multiline: false,
    label: 'size',
    style: '',
    visible: true,
    required: false,
    name: 'size',
    fieldType: EFieldsType.textInput,
    assistiveText: 'size'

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
    visible: true,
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
    disabled: false,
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
    disabled: true,
    readonly: false,
    label: 'pattern',
    style: '',
    visible: true,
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
    disabled: true,
    readonly: false,
    label: 'ddInputformat',
    style: '',
    visible: true,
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
    valueProperty: 'selectedsourceField',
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
    valueProperty: 'selectedadminTrackTableName',
    viewValue: 'adminTrackTableName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: true,
    readonly: false,
    label: 'adminTrackTableName',
    style: '',
    visible: true,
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
    disabled: true,
    readonly: false,
    label: 'displayField',
    style: '',
    visible: true,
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
    disabled: true,
    readonly: false,
    label: 'lobField',
    style: '',
    visible: true,
    required: false,
    name: 'lobField',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  codeFileId: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'selectedcodeFileId',
    viewValue: 'codeFileId',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: true,
    readonly: false,
    label: 'codeFileId',
    style: '',
    visible: true,
    required: false,
    name: 'codeFileId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  chkBoxSearchable: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'selectedchkBoxSearchable',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: true,
    readonly: false,
    label: 'chkBoxSearchable',
    style: '',
    visible: true,
    required: false,
    name: 'chkBoxSearchable',
    fieldType: EFieldsType.checkbox,
    value: 'chkBoxSearchable',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  chkhtmltextconfig: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'selectedchkhtmltextconfig',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: true,
    readonly: false,
    label: 'chkhtmltextconfig',
    style: '',
    visible: true,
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
    valueProperty: 'selectedmultiSelect',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: true,
    readonly: false,
    label: 'multiSelect',
    style: '',
    visible: true,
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
    valueProperty: 'selectedddUsersGroups',
    viewValue: 'ddUsersGroups',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: true,
    readonly: false,
    label: 'ddUsersGroups',
    style: '',
    visible: true,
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
    this.adminTrackTableName,
    this.displayField,
    this.lobField,
    this.codeFileId,
    this.chkBoxSearchable,
    this.chkhtmltextconfig,
    this.multiSelect,
    this.ddUsersGroups,
    this.required,
    this.fasReportable,
    this.pattern,
    this.ddInputformat,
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
        "title": "Add Field",
        "id": "title1",
        "class": "col-md-3"
      },
      {
        "fields": this.upsertFields2,
        "title": "Group Association",
        "id": "title2",
        "class": "col-md-2"
      }
    ]
    };

  customColumnRenderer = (data) => {

    data.required = data.required ? 'True' : 'False';
    data.delete = data.delete ? 'True' : 'False';
    data.fasReportable = data.fasReportable ? 'Yes' : 'No';
  }

  saveSupp = () => {

    this.helper.saveSupplementals(this.sysTableName, this.tabletype).subscribe((response) => {
      if (response !== undefined && response !== null &&
        response.msgStatus !== undefined) {
        this.fieldListform.markAsPristine(); 
        this.fieldListform.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
      }
    })

  }

  backScreen = () => {
    this.router.navigate(['utilities/' + this.pagetitle]);
  }


  showhidefields = (editableColumns, obj) => {

    let fieldsize = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'size');
    let gridfield = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'gridLookupField1');
    let orghType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'useorghTypeColumn');
    let codelookupType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'codeLookupField1');
    let patternType = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'pattern');
    let inputFormat = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'ddInputformat');
    let sourceFieldValue = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'sourceField');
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


    if (obj.data != '') {

      switch (obj.data) {
        case '41':
          fieldsize.get(0).disabled = true; //admintracking lookup
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = false;
          displayFieldName.get(0).disabled = false;
          lobFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '31':
          fieldsize.get(0).disabled = true; //checkbox
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = false;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '10':
          fieldsize.get(0).disabled = true; //claimnumber lookup
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '6':
          fieldsize.get(0).disabled = true; //code
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '2':
          fieldsize.get(0).disabled = true; //currency
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '3':
          fieldsize.get(0).disabled = true; //date
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '8':
          fieldsize.get(0).disabled = true; //entity
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '12':
          fieldsize.get(0).disabled = true; //event number lookup
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '11':
          fieldsize.get(0).disabled = true; //free text
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = true;
          break;

        case '17':
          fieldsize.get(0).disabled = true; //grid
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '26':
          fieldsize.get(0).disabled = true; //Supplemental History Grid
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = false;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = true;
          break;

        case '25':
          fieldsize.get(0).disabled = true; //html text
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = false;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '23':
          fieldsize.get(0).disabled = true; //hyper link
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '5':
          fieldsize.get(0).disabled = true; //multitext/codes
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '14':
          fieldsize.get(0).disabled = true; //multicode
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = false;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '16':
          fieldsize.get(0).disabled = true; //multientity
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = false;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '15':
          fieldsize.get(0).disabled = true; //multi state
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '1':
          fieldsize.get(0).disabled = true; //number
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '9':
          fieldsize.get(0).disabled = true; //state
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '0':
          fieldsize.get(0).disabled = false; //string
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = false;
          inputFormat.get(0).disabled = false;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '4':
          fieldsize.get(0).disabled = true; //time
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '22':
          fieldsize.get(0).disabled = true;  //user lookup
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = false;
          usergroup.get(0).disabled = false;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '13':
          fieldsize.get(0).disabled = true; //vehicle lookup
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '35':
          fieldsize.get(0).disabled = true; //attachment data collection
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '40':
          fieldsize.get(0).disabled = true; //notes data collection
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;

        case '36':
          fieldsize.get(0).disabled = true; //multi entity data collection
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = true;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = true;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;


        default:
          fieldsize.get(0).disabled = true;
          gridfield.get(0).disabled = true;
          patternType.get(0).disabled = true;
          inputFormat.get(0).disabled = true;
          if (this.pagetitle === 'supplementaldata') {
            sourceFieldValue.get(0).disabled = false;
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }
          codeId.get(0).disabled = true;
          chksearchable.get(0).disabled = true;
          htmlconfig.get(0).disabled = true;
          multiselectvalue.get(0).disabled = true;
          usergroup.get(0).disabled = true;
          adminName.get(0).disabled = true;
          lobFieldName.get(0).disabled = true;
          displayFieldName.get(0).disabled = true;
          requiredFlag.get(0).disabled = false;
          break;
      }

    }

  }

  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
    this.getSupplementalFieldsSubscription.unsubscribe();
    this.enableFasSubscription.unsubscribe();
    
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.CHANGE:
        if (obj.control && obj.control.name === this.selectedfieldType.name) {

          this.fieldsdata.group.displaycolumn[0].control[0].text = '0';
          this.fieldsdata.group.displaycolumn[9].control[1].text = obj.data;
          this.fieldsdata.group.displaycolumn[8].control[7].text = "FIELDTYPE";
          this.fieldsdata.group.displaycolumn[0].control[1].text = obj.data;
          this.fieldsdata.group.displaycolumn[0].control[1].value = obj.data;
          this.fieldsdata.group.displaycolumn[1].control[0].text = form.value.userPrompt;
          this.fieldsdata.group.displaycolumn[1].control[1].text = form.value.sysFieldName;

          if (obj.data === '8' || obj.data === '16') {
            this.message.codeFileId = 'Entity File';

          }
          else if (obj.data === '23') {
            this.message.codeFileId = 'Hyperlink';
          }

          else {
            this.message.codeFileId = 'Code File';

          }

          this.helper.fieldsDataChanged(this.fieldsdata).subscribe((response) => {

            this.fieldListform.get('adminTrackTableName').setValue(response.adminTables);
            this.adminTrackTableName.options = [...response.adminTables];

            this.fieldListform.get('codeFileId').setValue(response.adminTables);
            this.codeFileId.options = [...response.codeFileId];

            this.fieldListform.get('lobField').setValue(response.adminTables);
            this.lobField.options = [...response.lineOfBusinessSuppGrid];


          });
          this.showhidefields(editableColumns, obj);
        }

        if (obj.control && obj.control.name === this.adminTrackTableName.name) {
          let usertable = this.adminTrackTableName.options.filter(({ value }) => value === obj.data)[0].label;
          let systemtable = obj.data;

          this.helper.getAdminTablesData(usertable, systemtable).subscribe((response) => {
            this.displayField.options = response;

          });
        }

        if (obj.control && obj.control.name === this.sourceField.name) {
          let orghType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'useorghTypeColumn');
          let codelookupType = this.editableColumnsArray.section[1].fields.filter(({ name }) => name === 'codeLookupField1');
          if (obj.data != '') {
            if (obj.data === 'DEPARTMENT*Department') {
              orghType.get(0).disabled = false;
              codelookupType.get(0).disabled = true;
            }
            else {
              orghType.get(0).disabled = true;
              codelookupType.get(0).disabled = false;
            }
          }
          else {
            orghType.get(0).disabled = true;
            codelookupType.get(0).disabled = false;
          }

        }

        break;

      case EAction.BEFORESAVE:
        this.kCreateRequest.body = this.fieldsdata;
        break;

      case EAction.EDIT:


        obj.data.selectedfieldType = obj.data.fieldType.text;
        let fieldtype = this.editableColumnsArray.section[0].fields.filter(({ name }) => name === 'selectedfieldType');
        fieldtype.get(0).disabled = true;
        obj.data.required = obj.data.required ? 'True' : 'False';
        obj.data.delete = obj.data.delete ? 'True' : 'False';
        obj.data.fasReportable = obj.data.fasReportable ? 'Yes' : 'No';
        if (this.pagetitle != 'supplementaldata') {
          this.editableColumnsArray.section.splice(1, 1);
        }

        break;

      case EAction.ADD:
        this.fieldListform.markAsPristine();
        break;
    }

  }


}
