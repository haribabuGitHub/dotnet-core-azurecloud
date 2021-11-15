import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';

import {
  IDropdownProperties, IFieldsBaseProperties, EFieldsType, IUserLookupProperties,
  ELookupType, Mode, GridMode, EUserLookupOptions, EAction, ConfigurationsetupService, Button
} from '@dxc-technology/halstack-angular';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';


@Component({
  selector: 'app-payment-notification-section',
  templateUrl: './payment-notification-section.component.html',
  styleUrls: ['./payment-notification-section.component.scss']
})
export class PaymentNotificationSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  message: { [key: string]: string };
  columns: string[] = ['userName', 'lineOfBusiness', 'notifyPeriod', 'criteriaDate'];
  gridToolbarList: List<Button>;
  constructor(private config: ConfigurationsetupService) {
    this.setGridToolbar();
  }

  ngOnInit() {
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      userName: this.resources.userNameHeaderTxt.description,
      lineOfBusiness: this.resources.lineOfBusinessHeaderTxt.description,
      notifyPeriod: this.resources.notifyPeriodHeaderTxt.description,
      criteriaDate: this.resources.criteriaDateHeaderTxt.description,
      action: this.resources.ActionsHeaderTxt.description
    }

    //this.userField.options = [...this.parentFormGroup.value.userNotifyList];
    this.lobField.options = [...this.parentFormGroup.value.lobList];
    this.notifyField.options = [...this.parentFormGroup.value.notifyPeriodList];
    this.dateField.options = [...this.parentFormGroup.value.dateCriteriaList];
  }

  userField: IUserLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "id",
    disabled: false,
    readonly: false,
    label: 'userName',
    style: '',
    visible: true,
    required: true,
    name: 'user',
    valueProperty: 'userId',
    fieldType: EFieldsType.userLookup,
    userLookupOptions: [EUserLookupOptions.Users]
  }

  /* userField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'userId',
    viewValue: 'userName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'userName',
    style: '',
    visible: true,
    required: true,
    name: 'userId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  }; */

  lobField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'lobCode',
    viewValue: 'lineOfBusiness',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'lineOfBusiness',
    style: '',
    visible: true,
    required: true,
    name: 'lobCode',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  notifyField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'notifyPeriodId',
    viewValue: 'notifyPeriod',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'notifyPeriod',
    style: '',
    visible: true,
    required: true,
    name: 'notifyPeriodId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  dateField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'criteriaDateId',
    viewValue: 'criteriaDate',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'criteriaDate',
    style: '',
    visible: true,
    required: true,
    name: 'criteriaDateId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.userField,
    this.lobField,
    this.notifyField,
    this.dateField
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.BEFORESAVE:
        if (Object.keys(form.value[this.userField.name]).length == 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.userFieldRequired.description;
          return false;
        }

        let duplicateData = obj.data.filter((item) => item.lobCode == form.value.lobCode && item.criteriaDateId == form.value.criteriaDateId
          && item.notifyPeriodId == form.value.notifyPeriodId && item.userId && item.userId == form.value.user.id);
        if (duplicateData.length > 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.duplicateSetting.description;
          return false;
        }
        break;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        order: 1,
        accessKey: "c"
      }, {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        order: 2,
        accessKey: "d"
      }, {
        rel: 'reload',
        title: this.config.configservice.Resources?.tltrefresh?.description,
        iconName: 'restore',
        label: this.config.configservice.Resources?.tltrefresh?.description,
        order: 3,
        accessKey: "r"
      }]);
  }

}
