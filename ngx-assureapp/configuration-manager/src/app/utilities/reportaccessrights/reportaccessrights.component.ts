import {  MessageService,  IRequest,  EMethod,  IFieldsBaseProperties,  EFieldsType,  EAction,
  DxcCrudTableComponent,  ConfigurationsetupService,
  Button,  INumberProperties, IUserLookupProperties, IDropdownProperties, EUserLookupOptions, GridMode, Mode, ELookupType} from '@dxc-technology/halstack-angular';
import {  ReportAccessRightsService} from './helper.service'
import {  FormGroup,  FormBuilder,  FormControl} from '@angular/forms';
import {  Component,  OnDestroy,  OnInit,  ViewChild} from '@angular/core';
import {  List} from 'immutable';
import {  Subscription } from 'rxjs';
import { take } from 'rxjs/operators';

const ReportAccessRightsReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ReportAccessRightsCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const ReportAccessRightsDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-reportaccessrights',
  templateUrl: './reportaccessrights.component.html',
  styleUrls: ['./reportaccessrights.component.scss']
})
export class ReportaccessrightsComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  reportAccessRightsForm: FormGroup;
  reportAccessRightsReq: IRequest = ReportAccessRightsReq;
  message: { [key: string]: string };
  reportAccessRightsCreateReq: IRequest = ReportAccessRightsCreateReq;
  reportAccessRightsDeleteRequest: IRequest = ReportAccessRightsDeleteRequest;
  resources: any;
  listdata: any;
  resourceSubscription: Subscription;
  getReportAccessRightsSubscription: Subscription;
  dataSubscription: Subscription;
  columns: Array<string>;
  gridToolbarList: List<Button>;

  constructor(private helper: ReportAccessRightsService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.reportAccessRightsReq.url = this.helper.getUtilityPath('reportaccessrights/remove')
    this.reportAccessRightsDeleteRequest.url = this.helper.getUtilityPath('reportaccessrights/{userId}/{reportId}');
    this.reportAccessRightsCreateReq.url = this.helper.getUtilityPath('reportaccessrights');

    this.dataSubscription = this.helper.GetReportAccessRights().pipe(take(1)).subscribe((response: any) => {
      
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {            
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnInit(): void {
    this.columns = ['userName','reportName','reportDesc'];
    this.reportAccessRightsForm = this.fb.group({
      removeReportAccessRights: new FormControl(''), reportNames: [[]]   
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        userListLabel: this.resources.lblUser.description,
        reportNamesLabel: this.resources.lblReport.description,
        userList: this.resources.lblUser.description, 
        userName: this.resources.lblUser.description,
        reportName: this.resources.lblReport.description,
        reportDesc: this.resources.lblReportDesc.description,
      }
    });

    this.getReportAccessRightsSubscription = this.helper.getListData().subscribe((response) => {

      this.listdata = response;
      this.reportAccessRightsForm.get('reportNames').setValue(response.reportsTM);
      this.reportNames.options = [...this.reportAccessRightsForm.value.reportNames]; 
      
    })

  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  userList: IUserLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "id",
    disabled: false,
    readonly: false,
    label: 'userListLabel',
    style: '',
    visible: true,
    required: true,
    name: 'userList',
    valueProperty: 'userListValue',
    fieldType: EFieldsType.userLookup,
    userLookupOptions: [EUserLookupOptions.Users]
  }

  reportNames: IDropdownProperties = {
    theme: 'light1',
    multiple: true,
    valueProperty: 'reportNamesValue',
    viewValue: 'reportNames',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'reportNamesLabel',
    style: '',
    visible: true,
    required: true,
    name: 'reportList',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };  

  userName: INumberProperties = {
    disabled: false,
    readonly: false,
    label: 'userName',
    style: '',
    visible: true,
    required: true,
    name: 'userName',
    valueProperty: 'userName',
    fieldType: EFieldsType.number,
    allowDecimal: false,
    maxValue: 9999,
    minValue: 1000,
  };

  reportName: INumberProperties = {
    disabled: false,
    readonly: false,
    label: 'reportName',
    style: '',
    visible: true,
    required: true,
    name: 'reportName',
    valueProperty: 'reportName',
    fieldType: EFieldsType.number,
    decimalPlace: 4,
    allowDecimal: true,
    maxValue: -1,
    minValue: 0,
};

reportDesc: INumberProperties = {
  disabled: false,
  readonly: false,
  label: 'reportDesc',
  style: '',
  visible: true,
  required: true,
  name: 'reportDesc',
  valueProperty: 'reportDesc',
  fieldType: EFieldsType.number,
  decimalPlace: 4,
  allowDecimal: true,
  maxValue: -1,
  minValue: 0,
};

  upsertFields: List<IFieldsBaseProperties> = List([
    this.userList,
    this.reportNames,    
  ]);

  customColumnRenderer = (data, scope) => {    
    data.reportsTM = data.reportList.map(function (a) { return a }).join(',');;
    data.users = data.userList.map(function (a) { return a.id }).join(',');
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.reportAccessRightsForm.markAsPristine();
        this.reportAccessRightsForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.BEFORESAVE:
        if (obj.form.value.userList.length === 0 || obj.form.value.userList === '') {
          this.messageService.Error(this.resources.indexNameErrorMsg?.description);
          obj.form.setErrors({ 'invalid': true });
          return false;
        }
        if (obj.form.value.reportNames.length === 0 || obj.form.value.reportNames === '') {
          this.messageService.Error(this.resources.indexNameErrorMsg?.description);
          obj.form.setErrors({ 'invalid': true });
          return false;
        }
        break;        
        case EAction.ONLOAD:      
		  
		  let reportfields = editableColumns.filter(({ name }) => name === 'reportList').toArray()[0];
        if (reportfields.options.length == 0) {
          reportfields.options = this.reportNames.options;
        }	
		
	     break;    
    }
  }  

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resource?.add,
      iconName: 'add',
      label: this.config.configservice.Resource?.add,
      request: this.reportAccessRightsCreateReq,
      order: 0,
      accessKey: "c"
    },    
    {   
      rel: 'delete',
      title: this.config.configservice.Resource?.gridRowDelete,
      iconName: 'delete',
      label: this.config.configservice.Resource?.gridRowDelete,
      request: this.reportAccessRightsDeleteRequest,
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

