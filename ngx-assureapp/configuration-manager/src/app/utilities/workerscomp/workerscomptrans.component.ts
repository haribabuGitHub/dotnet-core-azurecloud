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
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { FormGroup, FormBuilder, FormControl } from '@angular/forms';
import { WorkersCompTransMappingService } from './helpers.service';

const WorkersCompTransDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-workerscomptrans',
  templateUrl: './workerscomptrans.component.html',
  styleUrls: ['./workerscomptrans.component.scss']
})
export class WorkersCompTransComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  workersCompTransMappingForm: FormGroup;
  workersCompTransDeleteRequest: IRequest = WorkersCompTransDeleteRequest;
  showGrid: boolean = false;
  message: { [key: string]: string };
  resources: any;
  gridData: any[] = [];
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  gridDataSubscription: Subscription;
  changeJurisdictionSubscription: Subscription;
  getDropdownOptionsSubscription: Subscription;
  allowUpdate: boolean = false;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  jurisdictionList: any;
  selectedJurisdiction: string;

  benefitTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'wcBenefitTypeId',
    viewValue: 'wcBenefitType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'wcBenefitType',
    style: '',
    visible: true,
    required: true,
    name: 'wcBenefitTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  transactionTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'wcTransactionTypeID',
    viewValue: 'wcTransactionType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'wcTransactionType',
    style: '',
    visible: true,
    required: true,
    name: 'wcTransactionTypeID',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };
  constructor(private helper: WorkersCompTransMappingService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private fb: FormBuilder) {
    this.workersCompTransDeleteRequest.url = this.helper.getUtilityPath('workerscomptransmapping/{rowValue}');
  }

  upsertFields: List<IFieldsBaseProperties> = List([
    this.benefitTypeField,
    this.transactionTypeField,
  ]);

  ngOnInit(): void {
    this.columns = ['wcBenefitType', 'wcTransactionType', 'useCalc'];
    this.workersCompTransMappingForm = this.fb.group({
      workersCompTransMapping: new FormControl(''),
      benefitType: [[]],
      transactionType: [[]],
      jurisdictionControl: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        saveSuccess: this.resources.lblsaveSuccess?.description,
        deleteSuccess: this.resources.lbldeleteSuccess?.description,
        wcTransactionType: this.resources.lblTransactionHeading?.description,
        wcBenefitType: this.resources.lblBenefitTypeHeading?.description,
        useCalc: this.resources.lblUseCalcHeading?.description,
        recordExist: this.resources.lblRecordExist.description,
        validatewcTransactionTypeID: this.resources.lbltransactionrequired?.description,
        validatewcBenefitTypeId: this.resources.lblbenefitrequired?.description,
      }
    });

    this.gridDataSubscription = this.helper.getWorkersCompDetails().pipe(take(1)).subscribe((response: any) => {
      this.jurisdictionList = response._embedded.wcJurisdictionList;
      if (this.jurisdictionList != null) {
        let initialJurisdictionValue = response._embedded.wcJurisdictionList[0].value;
        this.workersCompTransMappingForm.get('jurisdictionControl').setValue(initialJurisdictionValue);
      }
    });
  }

  onJurisdictionChange(id: any) {
    this.showGrid = false;
    if (id != -1) {
      this.selectedJurisdiction = id;
      this.showGrid = true;
      this.allowUpdate = false;
      this.dataSubscription = this.helper.getJurisdictionDetails(id).pipe(take(1)).subscribe((response: any) => {
        if (response._options && response._options.links) {
          response._options.links.forEach(element => {
            if (element && element.rel && element.rel.toLowerCase() === 'save' &&
              element.method == 'POST') {
              this.allowUpdate = true;
              this.setGridToolbar();
            }
          });
        }
        if (response._embedded.benefitsList == null) {
          this.gridData = []
        }
        else {
          this.gridData = response._embedded.benefitsList;
        }
        this.workersCompTransMappingForm.get('benefitType').setValue(response._embedded.wcBenefitTypeList);
        this.workersCompTransMappingForm.get('transactionType').setValue(response._embedded.wcTransactionTypeList);
        this.benefitTypeField.options = [...this.workersCompTransMappingForm.value.benefitType]
        this.transactionTypeField.options = [...this.workersCompTransMappingForm.value.transactionType];
        if (response._embedded.wcTransactionTypeList.length === 0) {
          this.messageService.Info(this.resources.lblTransactionType.description)
        }

        if (response._embedded.wcBenefitTypeList.length === 0) {
          this.messageService.Info(this.resources.lblBenefitType.description)
        }
        this.initGrid(this.gridData);
        this.workersCompTransMappingForm.markAsPristine();
        this.workersCompTransMappingForm.markAsUntouched();
      });
    }
  }

  ngOnDestroy(): void {
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
    this.getDropdownOptionsSubscription?.unsubscribe();
    this.changeJurisdictionSubscription?.unsubscribe();
    this.gridDataSubscription?.unsubscribe();
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        order: 0,
        accessKey: "c"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.workersCompTransDeleteRequest,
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

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const data = obj.data;
    switch (action) {
      case EAction.ADD:
        this.workersCompTransMappingForm.markAsPristine();
        this.workersCompTransMappingForm.markAsUntouched();
        this.helper.saveWorkersCompTransMapping(data.wcBenefitTypeId, data.wcTransactionTypeID, this.selectedJurisdiction).pipe(take(1)).subscribe((response: any) => {
          if (response) {
            this.messageService.Success(this.message.saveSuccess);
            this.onJurisdictionChange(this.selectedJurisdiction);
          }
        });

        break;
      case EAction.ONLOAD:
        const form = obj.form;
        this.initializeDropdown(editableColumns, form);
        break;
    }
  }

  initializeDropdown(editableColumns: any, form: any) {
    this.getDropdownOptionsSubscription = this.helper.getJurisdictionDetails(this.selectedJurisdiction).pipe(take(1)).subscribe((response: any) => {
      this.workersCompTransMappingForm.get('benefitType').setValue(response._embedded.wcBenefitTypeList);
      this.workersCompTransMappingForm.get('transactionType').setValue(response._embedded.wcTransactionTypeList);
      this.benefitTypeField.options = [...this.workersCompTransMappingForm.value.benefitType];
      this.transactionTypeField.options = [...this.workersCompTransMappingForm.value.transactionType];
    });

    let benefitField = editableColumns.filter(({ name }) => name === this.benefitTypeField.name);
    if (benefitField.count() > 0) {
      benefitField.get(0).visible = true;
      benefitField.get(0).options = [...this.workersCompTransMappingForm.value.benefitType];

      if (benefitField.get(0).options.length > 0 && form) {
        form.get(this.benefitTypeField.name).setValue(benefitField.get(0).options[0].value);
      }
    }

    let transactionField = editableColumns.filter(({ name }) => name === this.transactionTypeField.name);
    if (transactionField.count() > 0) {
      transactionField.get(0).visible = true;
      transactionField.get(0).options = [...this.workersCompTransMappingForm.value.transactionType];
      if (transactionField.get(0).options.length > 0 && form) {
        form.get(this.transactionTypeField.name).setValue(transactionField.get(0).options[0].value);
      }
    }
  }

  initGrid(gridData: any[]) {
    this.workersCompTransMappingForm.get('workersCompTransMapping').setValue(gridData);
  }
}
