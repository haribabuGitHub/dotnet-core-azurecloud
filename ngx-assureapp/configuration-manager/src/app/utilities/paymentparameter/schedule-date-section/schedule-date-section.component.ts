import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription } from 'rxjs'
import {
  IRequest, EMethod, IDateProperties, ITextAreaInputProperties, IFieldsBaseProperties, EFieldsType, ConfigurationsetupService,
  scheduledateURL, scheduledatedeleteURL, EAction, MessageService, DefaultColumnSize, Button
} from '@dxc-technology/halstack-angular';
import { PaymentParameterService } from './../helper.service';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';

const sdSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const sdCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const sdDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-schedule-date-section',
  templateUrl: './schedule-date-section.component.html',
  styleUrls: ['./schedule-date-section.component.scss']
})
export class ScheduleDateSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  message: { [key: string]: string };
  sdSourceRquest: IRequest = sdSourceReq;
  sdCreateRequest: IRequest = sdCreateReq;
  sdDeleteRequest: IRequest = sdDeleteReq;
  schedulecheckList: List<any>;
  isformValid = true;
  savePaymentDataSubscription: Subscription;
  isFromSaveScheduleGrid = false;
  gridToolbarList: List<Button>;
  columns: string[] = ['date', 'description'];
  formatColumns = {
    "date": {
      "type": "date",
      "format": "mm/dd/yyyy"
    }
  }

  constructor(private helper: PaymentParameterService, private config: ConfigurationsetupService, private messageService: MessageService) {
    this.sdSourceRquest.url = this.helper.getUtilityPath(scheduledateURL);
    this.sdCreateRequest.url = this.helper.getUtilityPath(scheduledateURL);
    this.sdDeleteRequest.url = this.helper.getUtilityPath(scheduledatedeleteURL);
    this.upsertFields.filter(item => (item as IDateProperties).format).size > 0 ? (this.upsertFields.filter(item => (item as IDateProperties).format).get(0) as IDateProperties).format = this.config.configservice.Settings.userlocal["dateFormat"] : '';
    this.schedulecheckList = this.helper.scheduleCheckOptions;
    this.setGridToolbar();
  }

  ngOnInit() {
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      date: this.resources.lblSchdleDate.description,
      description: this.resources.lblSchdleDescription.description,
      action: this.resources.ActionsHeaderTxt.description
    }
    if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal) {
      this.formatColumns.date.format = this.config.configservice.Settings.userlocal["dateFormat"];
    }
  }

  onChange = () => { };

  scheduleDateField: IDateProperties = {
    theme: 'light',
    valueProperty: 'date',
    disableRipple: false,
    margin: '',
    disabled: false,
    readonly: false,
    label: 'date',
    style: '',
    visible: true,
    required: true,
    name: 'date',
    fieldType: EFieldsType.dxcDate,
    invalid: false,
    format: 'MM/dd/yyyy',
    iconSrc: 'assets/calendar.svg'
  };

  descriptionField: ITextAreaInputProperties = {
    id: '',
    autosizeMaxRows: 5,
    autosizeMinRows: 2,
    textareaAutosize: true,
    value: '',
    valueProperty: 'description',
    disabled: false,
    readonly: false,
    label: 'description',
    style: '',
    visible: true,
    required: true,
    name: 'description',
    fieldType: EFieldsType.textArea,
    maxLength: 100,
    columnSize: DefaultColumnSize,
    size: 'fillParent'
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.scheduleDateField,
    this.descriptionField,
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        if (!this.isFromSaveScheduleGrid) {
          this.submit();
        } else {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
          this.isFromSaveScheduleGrid = false;
        }
        break;
      case EAction.DELETEANDSAVE:
        this.submit();
        break;
    }
  }

  submit = () => {
    if (this.parentFormGroup.dirty) {
      if (this.parentFormGroup.invalid) {
        Object.keys(this.parentFormGroup.controls).forEach((key) => {
          if (this.parentFormGroup.controls[key].status !== 'VALID' && this.parentFormGroup.controls[key].errors != null) {
            if (this.parentFormGroup.controls[key].errors.required) {
              this.isformValid = false;
            }
          }
        });

        if (!this.isformValid) {
          this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description);
          return false;
        }
      }

      const setting = this.parentFormGroup.getRawValue();
      this.savePaymentDataSubscription = this.helper.save(setting).subscribe((response) => {
        if (response !== undefined && response !== null && response.errors !== undefined && (response.errors === null || response.errors.length === 0)) {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
        }
      });
    }
  }

  saveScheduleDateGrid() {
    if (Object.keys(this.crudGridComponent.claimsForm.controls).length && (this.crudGridComponent.claimsForm as FormGroup).dirty) {
      this.isFromSaveScheduleGrid = true;
      this.crudGridComponent.rowsave({});
    }
    else if (this.parentFormGroup.dirty) {
      this.parentFormGroup.markAsPristine();
      this.parentFormGroup.markAsUntouched();
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.sdCreateRequest,
        order: 1,
        accessKey: "c"
      }, {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.sdCreateRequest,
        order: 2,
        accessKey: "e"
      }, {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.sdDeleteRequest,
        order: 3,
        accessKey: "d"
      }, {
        rel: 'reload',
        title: this.config.configservice.Resources?.tltrefresh?.description,
        iconName: 'restore',
        label: this.config.configservice.Resources?.tltrefresh?.description,
        order: 4,
        accessKey: "r"
      }]);
  }

  ngOnDestroy() {
    if (this.savePaymentDataSubscription)
      this.savePaymentDataSubscription.unsubscribe();
  }
}
