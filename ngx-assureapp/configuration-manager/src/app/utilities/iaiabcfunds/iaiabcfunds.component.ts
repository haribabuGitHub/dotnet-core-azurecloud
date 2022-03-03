import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { Button, ConfigurationsetupService, DxcCrudTableComponent, EAction, EFieldsType, EMethod, IDropdownProperties, IFieldsBaseProperties, IRequest, MessageService } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { IaIabcFundsService } from './helper.service';

const IaiabcFundsReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const IaiabcFundsCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const IaiabcFundsDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const IaiabcFundstransReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const IaiabcFundstransCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const IaiabcFundstransDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-iaiabcfunds',
  templateUrl: './iaiabcfunds.component.html',
  styleUrls: ['./iaiabcfunds.component.scss']
})

export class IaiabcfundsComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  iaiabcfundsmappingForm: FormGroup;
  iaiabcptdmappingForm: FormGroup;
  iaiabcFundsReq: IRequest = IaiabcFundsReq;
  iaiabcFundstransReq: IRequest = IaiabcFundstransReq;
  message: { [key: string]: string };
  iaiabcFundstransCreateReq: IRequest = IaiabcFundstransCreateReq;
  iaiabcFundstransDeleteReq: IRequest = IaiabcFundstransDeleteReq;
  iaiabcFundsCreateReq: IRequest = IaiabcFundsCreateReq;
  iaiabcFundsDeleteReq: IRequest = IaiabcFundsDeleteReq;
  resources: any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  getDropdownOptionsSubscription: Subscription;
  allowUpdate: boolean = false;
  columns: Array<string>;
  crudcolumns: Array<string>;
  gridToolbarListBenefits: List<Button>;
  gridToolbarListTransaction: List<Button>;
  dataIaiabcFunds: any[] = [];
  dataPaidToDate: any[] = [];

  constructor(private helper: IaIabcFundsService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.iaiabcFundsReq.url = this.helper.getUtilityPath("iaiabcfunds");
    this.iaiabcFundsCreateReq.url = this.helper.getUtilityPath("iaiabcfunds");
    this.iaiabcFundsDeleteReq.url = this.helper.getUtilityPath("iaiabcfunds/fundsbenifits/{benefitsRowId}");
    this.iaiabcFundstransReq.url = this.helper.getUtilityPath("iaiabcfunds");
    this.iaiabcFundstransCreateReq.url = this.helper.getUtilityPath("iaiabcfunds/fundstransaction");
    this.iaiabcFundstransDeleteReq.url = this.helper.getUtilityPath("iaiabcfunds/fundstransaction/{paidToDatRowId}");
  }


  ngOnInit(): void {
    this.columns = ['iaiabcBenefitType', 'iaiabcTransactionType'];
    this.iaiabcfundsmappingForm = this.fb.group({
      iaiabcBenifits: new FormControl(''),
      iaiabcBenefitType: [[]],
      iaiabcTransactionType: [[]],
    });
    this.crudcolumns = ['iaiabcptdType', 'iaiabcPaidToDatTransactionType'];
    this.iaiabcptdmappingForm = this.fb.group({
      iaiabcptd: new FormControl(''),
      iaiabcptdType: [[]],
      iaiabcPaidToDatTransactionType: [[]],
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.lbldeleteSuccess.description,
        saveSuccess: this.resources.lblsaveSuccess.description,
        iaiabcBenefitType: this.resources.lblBenifits.description,
        iaiabcTransactionType: this.resources.lblTransactionType.description,
        iaiabcptdType: this.resources.lblPtdType.description,
        iaiabcPaidToDatTransactionType: this.resources.lblTransactionType.description,
      }
    });

    this.dataSubscription = this.helper.GetPermissions().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      if (response && response.links) {
        response.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save'
            && element.method == 'POST') {
            this.allowUpdate = true;
            this.setGridToolbarBenefits();
            this.setGridToolbarTransaction();
          }
        });
      }
    });
    this.populateGrid();
  }
    populateGrid(): void{
    this.getDropdownOptionsSubscription = this.helper.GetIAIABC().pipe(take(1)).subscribe((response: any) => {
      this.iaiabcfundsmappingForm.get('iaiabcBenefitType').setValue(response.benefitsType);
      this.iaiabcfundsmappingForm.get('iaiabcTransactionType').setValue(response.transactionType);
      this.iaiabcbenifitsRequest.options = [...this.iaiabcfundsmappingForm.value.iaiabcBenefitType];
      this.transactionRequest.options = [...this.iaiabcfundsmappingForm.value.iaiabcTransactionType];

      this.iaiabcptdmappingForm.get('iaiabcptdType').setValue(response.ptdType);
      this.iaiabcptdmappingForm.get('iaiabcPaidToDatTransactionType').setValue(response.ptdTransactionType);
      this.PtdTypeRequest.options = [...this.iaiabcptdmappingForm.value.iaiabcptdType];
      this.PtdTypeTransRequest.options = [...this.iaiabcptdmappingForm.value.iaiabcPaidToDatTransactionType];

      if (response._embedded.iaiabcBenifits == null) {
        this.dataIaiabcFunds = [];
      }
      else {
        this.dataIaiabcFunds = response._embedded.iaiabcBenifits;
      }
      if (response._embedded.iaiabcptd == null) {
        this.dataPaidToDate = []
      }
      else {
        this.dataPaidToDate = response._embedded.iaiabcptd;
      }
      this.iaiabcfundsmappingForm.get('iaiabcBenifits').setValue(this.dataIaiabcFunds);
      this.iaiabcptdmappingForm.get('iaiabcptd').setValue(this.dataPaidToDate);
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
    this.getDropdownOptionsSubscription?.unsubscribe();
  }

  iaiabcbenifitsRequest: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'iaiabcBenefitTypeId',
    viewValue: 'iaiabcBenefitType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'iaiabcBenefitType',
    style: '',
    visible: true,
    required: true,
    name: 'iaiabcBenefitTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  transactionRequest: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'iaiabcTransactionTypeId',
    viewValue: 'iaiabcTransactionType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'iaiabcTransactionType',
    style: '',
    visible: true,
    required: true,
    name: 'iaiabcTransactionTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFieldsBenefitsType: List<IFieldsBaseProperties> = List([
    this.iaiabcbenifitsRequest,
    this.transactionRequest,
  ]);

  PtdTypeRequest: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'iaiabcptdTypeId',
    viewValue: 'iaiabcptdType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'iaiabcptdType',
    style: '',
    visible: true,
    required: true,
    name: 'iaiabcptdTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  PtdTypeTransRequest: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'iaiabcPaidToDatTransactionTypeId',
    viewValue: 'iaiabcPaidToDatTransactionType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'iaiabcPaidToDatTransactionType',
    style: '',
    visible: true,
    required: true,
    name: 'iaiabcPaidToDatTransactionTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFieldsPtdType: List<IFieldsBaseProperties> = List([
    this.PtdTypeRequest,
    this.PtdTypeTransRequest,
  ]);

  formControlUpdaterBenefitsType = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.populateGrid();                
        this.messageService.Success(this.resources.lblsaveSuccess.description);
      case EAction.ONLOAD:
        this.iaiabcfundsmappingForm.markAsPristine();
        this.iaiabcfundsmappingForm.markAsUntouched();
        form.get(this.iaiabcbenifitsRequest.name).setValue(this.iaiabcbenifitsRequest.options[0].value);
        form.get(this.transactionRequest.name).setValue(this.transactionRequest.options[0].value);
        break;
    }
  }

  formControlUpdaterPtdType = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.populateGrid();        
        this.messageService.Success(this.resources.lblsaveSuccess.description);
      case EAction.ONLOAD:
        this.iaiabcptdmappingForm.markAsPristine();
        this.iaiabcptdmappingForm.markAsUntouched();
        form.get(this.PtdTypeRequest.name).setValue(this.PtdTypeRequest.options[0].value);
        form.get(this.PtdTypeTransRequest.name).setValue(this.PtdTypeTransRequest.options[0].value);
        break;
    }
  }

  private setGridToolbarBenefits() {
    this.gridToolbarListBenefits = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.iaiabcFundsCreateReq,
        order: 0,
        accessKey: "c"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.iaiabcFundsDeleteReq,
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

  private setGridToolbarTransaction() {
    this.gridToolbarListTransaction = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.iaiabcFundstransCreateReq,
        order: 0,
        accessKey: "c"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.iaiabcFundstransDeleteReq,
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

