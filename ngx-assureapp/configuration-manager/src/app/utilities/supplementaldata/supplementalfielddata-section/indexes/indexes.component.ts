import { Router, ActivatedRoute } from '@angular/router';
import { indexListUrl, indexCreateUrl, MessageService, IRequest, EMethod, IFieldsBaseProperties, EFieldsType, EAction, IDropdownProperties, ITextInputProperties, DefaultColumnSize, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { SupplementalDataService } from './../../helper.service';
import { FormGroup, FormBuilder } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ChangeDetectorRef, ViewChild } from '@angular/core';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';

let reqdata = {
  IndexName: '',
  SelectedFieldList: '',
  SysTableName: ''
};

const fkCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body: reqdata

};

const fkSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-indexes',
  templateUrl: './indexes.component.html',
  styleUrls: ['./indexes.component.scss'],
  providers: [SupplementalDataService]
})
export class IndexesComponent implements OnInit, OnChanges {
  public claimsForm: FormGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  tablelist: any;
  tablename: any;
  isUpdatePermission: boolean;
  fieldslist: any;
  sysTableName: any;
  usertablename: any;
  indexList: any;
  indexrow: any;
  dataloaded: boolean;
  fkCreateRequest: IRequest = fkCreateReq;
  fkSourceRquest: IRequest = fkSourceReq;
  columns: Array<string> = ['indexName', 'indexField', 'unique'];
  message: { [key: string]: string };
  tabletype: any;
  pagetitle: any;
  resourceSubscription: Subscription;
  getIndexesSubscription: Subscription;
  addRequired: boolean;
  pageId: number;
  gridToolbarList: List<Button>;

  constructor(private cdr: ChangeDetectorRef, private helper: SupplementalDataService, private config: ConfigurationsetupService, private messageService: MessageService, private route: ActivatedRoute, private router: Router,
    private fb: FormBuilder) {
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
    this.claimsForm = this.createFormBuilder();

    this.dataloaded = false;
    this.addRequired = false;

    this.route.queryParamMap.subscribe((params) => {
      this.usertablename = params.get('usertablename');
      this.sysTableName = params.get('sysTableName');
      this.tablename = this.usertablename + '|' + this.sysTableName;
      this.isUpdatePermission = params.get('isUpdatePermission') == "true" ? true : false;
    });

  }

  createFormBuilder() {
    this.claimsForm = this.fb.group({

      indexList: [[]],
      fieldList: [[]],
      listrow: [[]],
      indexField: [[]],
      indexName: ''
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
    this.pageId = this.helper.getPageId(this.pagetitle);

    this.resourceSubscription = this.helper.getResource(this.pageId).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.dataloaded = true;
      this.message = {
        deleteSuccess: this.resources.deleteSuccessMsg.description,
        saveSuccess: this.resources.saveSuccessMsg.description,
        indexName: this.resources.indexNameMsg.description,
        indexField: this.resources.indexFieldMsg.description,
        unique: this.resources.rowIdMsg.description,
        Actions: this.resources.actionsMsg.description
      };
    });

    this.getIndexesSubscription = this.helper.getIndexList(this.sysTableName).subscribe((response) => {
      this.claimsForm.get('indexField').setValue(response.group.displaycolumn.control[2].option);
      this.indexField.options = [...this.claimsForm.value.indexField];

    })

    this.fkCreateRequest.url = this.helper.getUtilityPath(indexCreateUrl.replace('{formname}', this.pagetitle).replace('{tablename}', this.sysTableName));
    this.fkSourceRquest.url = this.helper.getUtilityPath(indexListUrl.replace('{formname}', this.pagetitle).replace('{tablename}', this.sysTableName));

  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {

    }
  }

  ngAfterViewInit() {
    this.cdr.detectChanges();
  }

  indexField: IDropdownProperties = {
    theme: 'light1',
    multiple: true,
    valueProperty: 'selectIndexField',
    viewValue: 'indexField',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'indexField',
    style: '',
    visible: true,
    required: true,
    name: 'selectIndexField',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  indexName: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'indexName',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'indexName',
    style: '',
    visible: true,
    required: true,
    name: 'indexName',
    fieldType: EFieldsType.textInput,
    invalid: false,
    multiline: false,
    columnSize: DefaultColumnSize

  };

  unique: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'unique',
    multiline: true,
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    label: 'unique',
    style: '',
    visible: false,
    required: false,
    name: 'unique',
    fieldType: EFieldsType.textInput,
    assistiveText: 'unique',
    columnSize: DefaultColumnSize
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.indexName,
    this.indexField,
    this.unique

  ]);

  backScreen = () => {

    if (this.pagetitle === 'supplementaltables') {

      this.router.navigate(['utilities/supplementaldata']);
    }

    else {
      this.router.navigate(['utilities/' + this.pagetitle]);
    }

  }

  customColumnRenderer = (data, scope) => {
    data.indexName = scope.fkCreateRequest.body.IndexName;
    data.indexField = data.indexName;
    data.SelectedFieldList = data.selectIndexField.map(function (a) { return a.text }).join(',');


  }

  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
    this.getIndexesSubscription.unsubscribe();

  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    const rowData = obj.data;
    switch (action) {
      case EAction.CHANGE:

        break;
      case EAction.ONLOAD:
        let indexfields = editableColumns.filter(({ name }) => name === 'selectIndexField').toArray()[0];
        if (indexfields.options.length == 0) {
          indexfields.options = this.indexField.options;
        }

        break;

      case EAction.BEFORESAVE:
        if (obj.form.value.indexName === 0 || obj.form.value.indexName === '') {
          this.messageService.Error(this.resources.indexNameErrorMsg.description);
          obj.form.setErrors({ 'invalid': true });
          return false;
        }

        if (!isNaN(obj.form.value.indexName) || !isNaN(obj.form.value.indexName.charAt(0))) {
          this.messageService.Error(this.resources.indexNameInvalidError.description);
          obj.form.setErrors({ 'invalid': true });
          return false;
        }

        if (obj.form.value.selectIndexField != null && obj.form.value.selectIndexField != "" && !Array.isArray(obj.form.value.selectIndexField)) {
          this.messageService.Error(this.resources.alertIndexFields.description);
          obj.form.setErrors({ 'invalid': true });
          return false;
        }

        this.fkCreateRequest.body.IndexName = obj.form.value.indexName;
        this.fkCreateRequest.body.SysTableName = this.sysTableName;
        break;

      case EAction.EDIT:

        break;

      case EAction.ADD:
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
        break;
    }

  }

  private setGridToolbar() {
    this.gridToolbarList = List<any>([
      {  
    rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.fkCreateRequest,
      order: 1,
      accessKey: "c"
    }, {   
      rel: 'reload',
      title: this.config.configservice.Resources?.tltrefresh?.description,
      iconName: 'restore',
      label: this.config.configservice.Resources?.tltrefresh?.description,
      order: 2,
      accessKey: "r"
    }]);
  }

}
