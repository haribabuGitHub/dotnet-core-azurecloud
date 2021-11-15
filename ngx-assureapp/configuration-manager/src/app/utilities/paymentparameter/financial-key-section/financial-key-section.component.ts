import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ChangeDetectorRef, AfterViewInit, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {
  IRequest, EMethod, IDropdownProperties, ICheckboxProperties, ICodeLookupProperties, IFieldsBaseProperties,
  EFieldsType, EAction, ELookupType, Mode, GridMode,
  financialkeydeleteURL, financialkeyURL, financialkeyControlDataURL, financiallistURL, baseCodesPath, financialKeySetingURL,
  MessageService, ConfigurationsetupService, Button
} from '@dxc-technology/halstack-angular';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs'
import { PaymentParameterService } from '../helper.service';

const fkCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const fkDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const fkSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const financialControlDataReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const financialKeyReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const financialKeySettingReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-financial-key-section',
  templateUrl: './financial-key-section.component.html',
  styleUrls: ['./financial-key-section.component.scss']
})
export class FinancialKeySectionComponent implements OnInit, OnChanges, AfterViewInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  financialKeyListData: any;
  fkCreateRequest: IRequest = fkCreateReq;
  fkSourceRquest: IRequest = fkSourceReq;
  fkDeleteRequest: IRequest = fkDeleteReq;
  financialControlDataRequest: IRequest = financialControlDataReq;
  financialKeyRequest: IRequest = financialKeyReq;
  columns: Array<string>;
  message: { [key: string]: string };
  financialKeyFilterList: List<any>;
  financialKeyControlDataSubscription: Subscription;
  showFinancialGrid: boolean = true;
  financialKeySettingRequest: IRequest = financialKeySettingReq;
  isformValid = true;
  savePaymentDataSubscription: Subscription;
  isFromSaveFKGrid = false;
  gridToolbarList: List<Button>;

  constructor(private cdr: ChangeDetectorRef, private helper: PaymentParameterService,
    private messageService: MessageService, private config: ConfigurationsetupService
  ) {
    this.fkDeleteRequest.url = this.helper.getUtilityPath(financialkeydeleteURL);
    this.fkCreateRequest.url = this.helper.getUtilityPath(financiallistURL);
    this.fkSourceRquest.url = this.helper.getUtilityPath(financiallistURL);
    this.financialControlDataRequest.url = this.helper.getUtilityPath(financialkeyControlDataURL);
    this.setGridToolbar();
  }

  ngOnInit() {
    this.financialKeyListData = [...this.parentFormGroup.value.financialKeyList];
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      lobColumn: this.resources.lobHeaderTxt.description,
      financialCriteriaColumn: this.parentFormGroup.value.financialKeyHeadList[0].financialCriteriaColumn,
      useClaimaintColumn: this.resources.useClaimaintHeaderTxt.description,
      useReserveTypeColumn: this.resources.useReserveTypeHeaderTxt.description,
      useSubreserveTypeColumn: this.resources.useSubreserveTypeHeaderTxt.description,
      usePolicyCoverageColumn: this.resources.usePolicyCoverageHeaderTxt.description,
      useLossTypeColumn: this.resources.useLossTypeHeaderTxt.description,
      defaultKey: this.resources.defaultKeyTxt.description,
      claimTypeValidationMsg: this.resources.claimTypeValidationMsg.description,
      policyLobValidationMsg: this.resources.policyLobValidationMsg.description,
      claimaintValidationMsg: this.resources.claimaintValidationMsg.description,
      policyUnitValidationMsg: this.resources.policyUnitValidationMsg.description,
      ClaimType: this.resources.ClaimTypeTxt.description,
      action: this.resources.ActionsHeaderTxt.description,
    }

    this.lobField.options = [...this.parentFormGroup.value.financialLobList];
    //this.message.financialCriteriaColumn = this.parentFormGroup.value.financialKeyHeadList[0].financialCriteriaColumn;
    this.reserveTypeField.checked = true;
    this.reserveTypeField.disabled = true;
    let toremoveColumns = ["hasReserve", "rowId"];
    this.columns = (Object.keys(this.parentFormGroup.value.financialKeyHeadList[0])).filter((item) => (!toremoveColumns.includes(item)));

    //Enable/disable Policy Fields
    if ((this.parentFormGroup.value.usePSI != null && this.parentFormGroup.value.usePSI == false) || (this.parentFormGroup.value.lobList[0].value == 845 || this.parentFormGroup.value.lobList[0].value == 242)) {
      this.policyUnitCoverageField.visible = false;
      this.lossDisabilityTypeField.visible = false;
    } else {
      this.policyUnitCoverageField.visible = true;
      this.lossDisabilityTypeField.visible = true;
    }

    if (this.parentFormGroup.value.lobList[0].value == "844" || this.parentFormGroup.value.lobList[0].value == "243") {
      this.claimantField.disabled = true;
      this.claimantField.checked = true;
    }
    else {
      this.claimantField.disabled = false;
      this.claimantField.checked = false;
    }

    if (this.parentFormGroup.value.lobList[0].value == "846") {
      this.policyUnitCoverageField.checked = true;
      this.policyUnitCoverageField.disabled = true;
    }
    else {
      this.policyUnitCoverageField.checked = false;
      this.policyUnitCoverageField.disabled = false;
    }

    if (this.parentFormGroup.value.usePolicyLOBFilter) {
      this.claimTypeField.visible = false;
      this.policyLobField.options = this.parentFormGroup.value.defaultKeyDefined ? [...this.parentFormGroup.value.policyLobList] : [{ value: -1, label: this.message.defaultKey }];
    } else {
      this.policyLobField.visible = false;
      this.claimTypeField.options = this.parentFormGroup.value.defaultKeyDefined ? [...this.parentFormGroup.value.claimTypesList] : [{ value: -1, label: this.message.defaultKey }];
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.financialKeyFilterList = this.helper.financialKeyFilterOptions;
    }
  }

  ngAfterViewInit() {
    this.cdr.detectChanges();
  }

  lobField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'lob',
    viewValue: 'lobColumn',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'lobColumn',
    style: '',
    visible: true,
    required: true,
    name: 'lob',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true,
  };

  policyLobField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'financialCriteria',
    viewValue: 'financialCriteriaColumn',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'financialCriteriaColumn',
    style: '',
    visible: true,
    required: true,
    name: 'policyLob',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false,
  };

  claimTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'financialCriteria',
    viewValue: 'financialCriteriaColumn',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'financialCriteriaColumn',
    style: '',
    visible: true,
    required: true,
    name: 'claimType',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false,
  };

  claimantField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'useClaimaint',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'useClaimaintColumn',
    style: '',
    visible: true,
    required: false,
    name: 'useClaimaint',
    fieldType: EFieldsType.checkbox,
    value: 'useClaimaint',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  reserveTypeField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'useReserveType',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'useReserveTypeColumn',
    style: '',
    visible: true,
    required: false,
    name: 'useReserveType',
    fieldType: EFieldsType.checkbox,
    value: 'useReserveType',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  reserveSubTypeField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'useSubreserveType',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'useSubreserveTypeColumn',
    style: '',
    visible: true,
    required: false,
    name: 'useSubreserveType',
    fieldType: EFieldsType.checkbox,
    value: 'useSubreserveType',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  policyUnitCoverageField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'usePolicyCoverage',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'usePolicyCoverageColumn',
    style: '',
    visible: true,
    required: false,
    name: 'usePolicyCoverage',
    fieldType: EFieldsType.checkbox,
    value: 'usePolicyCoverage',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  lossDisabilityTypeField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'useLossType',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'useLossTypeColumn',
    style: '',
    visible: true,
    required: false,
    name: 'useLossType',
    fieldType: EFieldsType.checkbox,
    value: 'useLossType',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.lobField,
    this.policyLobField,
    this.claimTypeField,
    this.claimantField,
    this.reserveTypeField,
    this.reserveSubTypeField,
    this.policyUnitCoverageField,
    this.lossDisabilityTypeField,
  ]);

  customColumnRenderer = (data) => {
    data.useLossType = (data.useLossType == undefined || data.useLossType == '') ? false : data.useLossType;
    data.usePolicyCoverage = (data.usePolicyCoverage == undefined || data.usePolicyCoverage == '') ? false : data.usePolicyCoverage;
    data.useReserveType = (data.useReserveType == undefined || data.useReserveType == '') ? false : data.useReserveType;
    data.useSubreserveType = (data.useSubreserveType == undefined || data.useSubreserveType) == '' ? false : data.useSubreserveType;
    data.useClaimaint = (data.useClaimaint == undefined || data.useClaimaint == '') ? false : data.useClaimaint;

    data.usePolicyLOBFilter = this.parentFormGroup.value.usePolicyLOBFilter;
    data.useClaimaintColumn = data.useClaimaint.toString().charAt(0).toUpperCase() + data.useClaimaint.toString().slice(1);
    data.useLossTypeColumn = data.useLossType.toString().charAt(0).toUpperCase() + data.useLossType.toString().slice(1);
    data.usePolicyCoverageColumn = data.usePolicyCoverage.toString().charAt(0).toUpperCase() + data.usePolicyCoverage.toString().slice(1);
    data.useReserveTypeColumn = data.useReserveType.toString().charAt(0).toUpperCase() + data.useReserveType.toString().slice(1);
    data.useSubreserveTypeColumn = data.useSubreserveType.toString().charAt(0).toUpperCase() + data.useSubreserveType.toString().slice(1);
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.CHANGE:
        const lobId = obj.data;
        if (obj.control && obj.control.name === this.lobField.name) {
          this.financialKeyControlDataSubscription = this.helper.getFinancialKeyControlData(this.financialControlDataRequest, lobId).subscribe((response) => {
            this.financialControlDataRequest.url = this.helper.getUtilityPath(financialkeyControlDataURL);
            this.bindLobAndPolicyLob(response, editableColumns, form, false, lobId);
          });
        }
        break;
      case EAction.ONLOAD:
        let currentColumn = editableColumns.filter(({ name }) => name === this.lobField.name);
        if (currentColumn.count() > 0) {
          currentColumn.get(0).options = [...this.parentFormGroup.value.financialLobList];
          if (currentColumn.get(0).options.length > 0) {
            form.get(this.lobField.name).setValue(currentColumn.get(0).options[0].value);
            this.markFormPristine(form);
          }
        }

        this.financialKeyControlDataSubscription = this.helper.getFinancialKeyControlData(this.financialControlDataRequest, form.getRawValue().lob).subscribe((response) => {
          this.financialControlDataRequest.url = this.helper.getUtilityPath(financialkeyControlDataURL);
          this.bindLobAndPolicyLob(response, editableColumns, form, false, form.getRawValue().lob);
          this.markFormPristine(form);
        });
        break;
      case EAction.BEFORESAVE:
        if (this.parentFormGroup.value.usePolicyLOBFilter == false) {
          if (form.value.cmbClaimType == 0 || form.value.cmbClaimType == "") {
            obj.error.isError = true;
            obj.error.msg = this.message.claimTypeValidationMsg;
            this.isFromSaveFKGrid = false;
            return false;
          }
        }
        else {
          if (form.getRawValue().policyLob === "0" || form.getRawValue().policyLob == "") {
            obj.error.isError = true;
            obj.error.msg = this.message.policyLobValidationMsg;
            this.isFromSaveFKGrid = false;
            return false;
          }
        }

        if (!form.getRawValue().useClaimaint && form.getRawValue().usePolicyCoverage) {
          obj.error.isError = true;
          obj.error.msg = this.message.claimaintValidationMsg;
          this.isFromSaveFKGrid = false;
          return false;
        }

        if (!form.getRawValue().usePolicyCoverage && form.getRawValue().useLossType) {
          obj.error.isError = true;
          obj.error.msg = this.message.policyUnitValidationMsg;
          this.isFromSaveFKGrid = false;
          return false;
        }
        break;
      case EAction.EDIT:
        this.financialKeyRequest.url = this.helper.getUtilityPath(financialkeyURL);

        this.financialKeyRequest.url = this.financialKeyRequest.url.replace('{keyId}', obj.data.rowId).replace('{policySystemId}', "0");
        // As of now Policy system is not implmented so we are passing policysystemid as 0.
        //this.financialKeyRequest.params = new HttpParams().set("keyId", obj.data.rowid).set("policySystemId", "0");

        this.helper.getFinancialKey(this.financialKeyRequest).subscribe((response) => {
          //Disable lob fields
          this.bindLobAndPolicyLob(response, editableColumns, form, true, obj.data.lob);
        });
        break;
      case EAction.ADD:
        if (!this.isFromSaveFKGrid) {
          this.submit();
          this.financialKeyListData = [...this.parentFormGroup.value.financialKeyList];
        } else {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
          this.isFromSaveFKGrid = false;
        }
        break;
      case EAction.DELETEANDSAVE:
        this.submit();
        break;
    }
  }

  private bindLobAndPolicyLob(response, editableColumns, form, isEdit, lobId) {
    this.parentFormGroup.controls["usePolicyLOBFilter"].setValue(response.usePolicyLOBFilter);

    // Binding Lobs
    if (isEdit) {
      let currentColumn = editableColumns.filter(({ name }) => name === this.lobField.name);
      if (currentColumn.count() > 0) {
        currentColumn.get(0).visible = true;
        currentColumn.get(0).options = [...response.lobList];
        if (currentColumn.get(0).options.length > 0) {
          form.get(this.lobField.name).setValue(currentColumn.get(0).options[0].value);
        }
      }
    }

    // Binding Policy Lobs
    if (response.usePolicyLOBFilter) {
      let currentColumnClaimTypeField = editableColumns.filter(({ name }) => name === this.claimTypeField.name);
      if (currentColumnClaimTypeField.count() > 0) {
        form.get(this.claimTypeField.name).setValue(0);
      }
      let currentColumn = editableColumns.filter(({ name }) => name === this.policyLobField.name);
      if (currentColumn.count() > 0) {
        currentColumn.get(0).visible = true;
        currentColumn.get(0).options = response.defaultKeyDefined ? [...response.policyLobList] : [{ value: -1, label: this.message.defaultKey }];
        if (currentColumn.get(0).options.length > 0) {
          form.get(this.policyLobField.name).setValue(currentColumn.get(0).options[0].value);
        }
      }
    }
    else {
      let currentColumnPolicyLobField = editableColumns.filter(({ name }) => name === this.policyLobField.name);
      if (currentColumnPolicyLobField.count() > 0) {
        form.get(this.policyLobField.name).setValue(0);
      }
      let currentColumn = editableColumns.filter(({ name }) => name === this.claimTypeField.name);
      if (currentColumn.count() > 0) {
        currentColumn.get(0).visible = true;
        currentColumn.get(0).options = response.defaultKeyDefined ? [...response.claimTypesList] : [{ value: -1, label: this.message.defaultKey }];
        if (currentColumn.get(0).options.length > 0) {
          form.get(this.claimTypeField.name).setValue(currentColumn.get(0).options[0].value);
        }
      }
    }

    if (isEdit) {
      form.get(this.lobField.name).disable();
      response.usePolicyLOBFilter ? form.get(this.policyLobField.name).disable() : form.get(this.claimTypeField.name).disable();
    }

    this.enabledisablePolicyFields(response, lobId, editableColumns, form, isEdit);
  }

  private enabledisablePolicyFields = (data, lobId, columns, form, isEdit) => {
    let currentColumn = columns.filter(({ name }) => name === this.policyUnitCoverageField.name);
    let lossType = columns.filter(({ name }) => name === this.lossDisabilityTypeField.name);
    if (currentColumn.count() > 0 && (data.usePSI != null && data.usePSI == false) || (lobId == "845" || lobId == "242")) {
      currentColumn.get(0).visible = false;
      lossType.get(0).visible = false;
    } else if (currentColumn.count() > 0) {
      currentColumn.get(0).visible = true;
      lossType.count() > 0 ? lossType.get(0).visible = true : '';
    }

    if (!isEdit) {
      if (lobId === "844" || lobId === "243") {
        form.get(this.claimantField.name).setValue(true);
        form.get(this.claimantField.name).disable();
      }
      else {
        form.get(this.claimantField.name).setValue(false);
        form.get(this.claimantField.name).enable();
      }

      if (lobId === "846") {
        form.get(this.policyUnitCoverageField.name).setValue(true);
        form.get(this.policyUnitCoverageField.name).disable();
      } else {
        form.get(this.policyUnitCoverageField.name).setValue(false);
        form.get(this.policyUnitCoverageField.name).enable();
      }
    } else {
      if (lobId === "844" || lobId === "243") {
        form.get(this.claimantField.name).disable();
      } else {
        form.get(this.claimantField.name).enable();
      }

      if (lobId === "846") {
        form.get(this.policyUnitCoverageField.name).disable();
      }
    }
  }

  saveSetting = (value) => {
    this.showFinancialGrid = false;
    this.financialKeySettingRequest.url = this.helper.getUtilityPath(financialKeySetingURL);
    this.financialKeySettingRequest.url = this.financialKeySettingRequest.url.replace('{financialkeytypeId}', this.parentFormGroup.value.filterfinancialkeywithPolicyLOB);
    this.helper.saveFinancialSetting(this.financialKeySettingRequest).subscribe((response) => {
      if (response.length > 0) {
        if (this.parentFormGroup.value.filterfinancialkeywithPolicyLOB === -1) {
          this.claimTypeField.visible = false;
          this.policyLobField.visible = true;
        } else {
          this.policyLobField.visible = false;
          this.claimTypeField.visible = true;
        }
        this.parentFormGroup.get('financialKeyHeadList').setValue(response);
        this.message.financialCriteriaColumn = response[0].financialCriteriaColumn;
        let toremoveColumns = ["hasReserve", "rowId"];
        this.columns = (Object.keys(response[0])).filter((item) => (!toremoveColumns.includes(item)));
      } else {
        this.parentFormGroup.get('filterfinancialkeywithPolicyLOB').setValue(this.parentFormGroup.value.filterfinancialkeywithPolicyLOB === -1 ? 0 : -1);
      }
      this.showFinancialGrid = true;
    });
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

  saveFKGrid() {
    if (Object.keys(this.crudGridComponent.claimsForm.controls).length && (this.crudGridComponent.claimsForm as FormGroup).dirty) {
      this.isFromSaveFKGrid = true;
      this.crudGridComponent.rowsave({});
    }
  }

  ngOnDestroy() {
    if (this.financialKeyControlDataSubscription) {
      this.financialKeyControlDataSubscription.unsubscribe();
    }

    if (this.savePaymentDataSubscription) {
      this.savePaymentDataSubscription.unsubscribe();
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.fkCreateRequest,
        order: 1,
        accessKey: "c"
      }, {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.fkCreateRequest,
        order: 2,
        accessKey: "e"
      }, {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.fkDeleteRequest,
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

  private markFormPristine(form) {
    form.markAsPristine();
    form.markAsUntouched();
    this.parentFormGroup.markAsPristine();
    this.parentFormGroup.markAsUntouched();
  }
}
