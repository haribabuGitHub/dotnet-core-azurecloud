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
  IDropdownProperties
} from '@dxc-technology/halstack-angular';
import {
  ClaimtypevsacordformService}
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

const ClaimtypevsacordformReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ClaimtypevsacordformCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const ClaimtypevsacordformDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-claimtypevsacordform',
  templateUrl: './claimtypevsacordform.component.html',
  styleUrls: ['./claimtypevsacordform.component.scss']
})
export class ClaimtypevsacordformComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  claimtypevsacordformForm: FormGroup;
  claimtypevsacordformReq: IRequest = ClaimtypevsacordformReq;
  message: { [key: string]: string };
  claimtypevsacordformCreateReq: IRequest = ClaimtypevsacordformCreateReq;
  claimtypevsacordformDeleteRequest: IRequest = ClaimtypevsacordformDeleteRequest;
  resources: any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  getDropdownOptionsSubscription: Subscription;
  columns: Array<string>;
  gridToolbarList: List<Button>;

  constructor(private helper: ClaimtypevsacordformService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.claimtypevsacordformReq.url = this.helper.getUtilityPath('claimtypevsacordforms');
    this.claimtypevsacordformCreateReq.url = this.helper.getUtilityPath('claimtypevsacordforms');
    this.claimtypevsacordformDeleteRequest.url = this.helper.getUtilityPath('claimtypevsacordforms/acordFormCode/{acordFormCode}/claimTypeCode/{claimTypeCode}');
  }

  ngOnInit(): void {
    this.columns = ['acordForm', 'claimType'];
    this.claimtypevsacordformForm = this.fb.group({
      claimTypeVsAcordForms:new FormControl(''),
      claimType:[[]],
      acordForm:[[]],
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        acordForm: this.resources.lblacordForm.description,
        claimType: this.resources.lblclaimType.description,
      }
    });
    
    this.dataSubscription = this.helper.GetClaimTypeVsAcordForm().pipe(take(1)).subscribe((response: any) => {
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.setGridToolbar();
          }
        });
      }
      this.claimtypevsacordformForm.get('acordForm').setValue(response.acordForm);
	    this.claimtypevsacordformForm.get('claimType').setValue(response.claimType);
      this.acordFormField.options=[...this.claimtypevsacordformForm.value.acordForm];
	    this.claimTypeField.options=[...this.claimtypevsacordformForm.value.claimType];
      this.upsertFields = List([
        this.acordFormField,
        this.claimTypeField,
      ]);
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
  }

  acordFormField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'acordFormCode',
    viewValue: 'acordForm',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'acordForm',
    style: '',
    visible: true,
    required: true,
    name: 'acordFormCode',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  claimTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'claimTypeCode',
    viewValue: 'claimType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'claimType',
    style: '',
    visible: true,
    required: true,
    name: 'claimTypeCode',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };


  upsertFields: List<IFieldsBaseProperties> = List([
    this.acordFormField,
    this.claimTypeField,
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.claimtypevsacordformForm.markAsPristine();
        this.claimtypevsacordformForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.ONLOAD:
        this.initializeDropdown(editableColumns, form);
    }
  }

  initializeDropdown(editableColumns: any, form: any) {
    let acordFormField = editableColumns.filter(({ name }) => name === this.acordFormField.name);
    if (acordFormField.count() > 0) {
      acordFormField.get(0).visible = true;
      if (acordFormField.get(0).options.length > 0 && form) {
        form.get(this.acordFormField.name).setValue(acordFormField.get(0).options[0].value);
      }
    }
    let claimTypeField = editableColumns.filter(({ name }) => name === this.claimTypeField.name);
    if (claimTypeField.count() > 0) {
      claimTypeField.get(0).visible = true;
      if (claimTypeField.get(0).options.length > 0 && form) {
        form.get(this.claimTypeField.name).setValue(claimTypeField.get(0).options[0].value);
      }
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.claimtypevsacordformCreateReq,
      order: 0,
      accessKey: "c"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.claimtypevsacordformDeleteRequest,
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
