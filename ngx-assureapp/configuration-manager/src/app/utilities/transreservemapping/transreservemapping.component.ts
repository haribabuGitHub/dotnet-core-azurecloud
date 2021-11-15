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
  TransreservemappingService}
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
  Subject,
  Subscription
} from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';

const TransreservemappingReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TransreservemappingUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


const TransreservemappingCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const TransreservemappingDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-transreservemapping',
  templateUrl: './transreservemapping.component.html',
  styleUrls: ['./transreservemapping.component.scss']
})
export class TransreservemappingComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  transreservemappingForm: FormGroup;
  transreservemappingReq: IRequest = TransreservemappingReq;
  message: { [key: string]: string };
  transreservemappingCreateReq: IRequest = TransreservemappingCreateReq;
  transreservemappingDeleteRequest: IRequest = TransreservemappingDeleteRequest;
  resources: any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  getDropdownOptionsSubscription: Subscription;
  allowUpdate: boolean = false;
  columns: Array<string>;
  gridToolbarList: List<Button>;

  constructor(private helper: TransreservemappingService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.transreservemappingReq.url = this.helper.getUtilityPath('transreservemappings');
    this.transreservemappingDeleteRequest.url = this.helper.getUtilityPath('transreservemappings/{mapRowId}');
    this.transreservemappingCreateReq.url = this.helper.getUtilityPath('transreservemappings');
  }

  ngOnInit(): void {
    this.columns = ['transType', 'reserveType'];
    this.transreservemappingForm = this.fb.group({
      transReserveMapping:new FormControl(''),
      transType:[[]],
      reserveType:[[]],
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        transType: this.resources.lblTransactionType.description,
        reserveType: this.resources.lblReserveType.description,
      }
    });
    
    this.dataSubscription = this.helper.GetTransReserveMapping().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.allowUpdate = true;
            this.setGridToolbar();
          }
        });
      }
      this.transreservemappingForm.get('transType').setValue(response.transactionType);
	    this.transreservemappingForm.get('reserveType').setValue(response.reserveType);
      this.transactionTypeField.options=[...this.transreservemappingForm.value.transType];
	    this.reserveTypeField.options=[...this.transreservemappingForm.value.reserveType];
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
    this.getDropdownOptionsSubscription?.unsubscribe();
  }

  transactionTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'transCodeId',
    viewValue: 'transType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'transType',
    style: '',
    visible: true,
    required: true,
    name: 'transCodeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  reserveTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'reserveCodeid',
    viewValue: 'reserveType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'reserveType',
    style: '',
    visible: true,
    required: true,
    name: 'reserveCodeid',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };


  upsertFields: List<IFieldsBaseProperties> = List([
    this.transactionTypeField,
    this.reserveTypeField,
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.transreservemappingForm.markAsPristine();
        this.transreservemappingForm.markAsUntouched();
        this.initializeDropdown(editableColumns, form);
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.ONLOAD:
        this.initializeDropdown(editableColumns, form);
    }
  }

  initializeDropdown(editableColumns: any, form: any) {
    this.getDropdownOptionsSubscription = this.helper.GetTransReserveMapping().pipe(take(1)).subscribe((response: any) => {
      this.transreservemappingForm.get('transType').setValue(response.transactionType);
	    this.transreservemappingForm.get('reserveType').setValue(response.reserveType);
      this.transactionTypeField.options=[...this.transreservemappingForm.value.transType];
	    this.reserveTypeField.options=[...this.transreservemappingForm.value.reserveType];
    });

    let transactionTypeField = editableColumns.filter(({ name }) => name === this.transactionTypeField.name);
    if (transactionTypeField.count() > 0) {
      transactionTypeField.get(0).visible = true;
      transactionTypeField.get(0).options = [...this.transreservemappingForm.value.transType];
      if (transactionTypeField.get(0).options.length > 0 && form) {
        form.get(this.transactionTypeField.name).setValue(transactionTypeField.get(0).options[0].value);
      }
    }
    let reserveTypeField = editableColumns.filter(({ name }) => name === this.reserveTypeField.name);
    if (reserveTypeField.count() > 0) {
      reserveTypeField.get(0).visible = true;
      reserveTypeField.get(0).options = [...this.transreservemappingForm.value.reserveType];
      if (reserveTypeField.get(0).options.length > 0 && form) {
        form.get(this.reserveTypeField.name).setValue(reserveTypeField.get(0).options[0].value);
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
      request: this.transreservemappingCreateReq,
      order: 0,
      accessKey: "c"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.transreservemappingDeleteRequest,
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
