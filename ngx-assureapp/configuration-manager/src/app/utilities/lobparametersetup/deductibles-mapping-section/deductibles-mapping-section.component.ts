import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, MessageService, EMethod, baseCodesPath, ELookupType, Mode, GridMode, ICodeLookupProperties, EFieldsType, IFieldsBaseProperties, EAction, IDropdownProperties, deductibleMappingURL, deductibleMappingDeleteURL, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { LobparametersetupService } from '../helper.service';


const DeductibleMappingCreateRequest: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const DeductibleMappingGetRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const DeductibleMappingDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const DeductibleReserveTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const ReserveSubTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const DeductibleTransactionTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-deductibles-mapping-section',
  templateUrl: './deductibles-mapping-section.component.html',
  styleUrls: ['./deductibles-mapping-section.component.scss']
})

export class DeductiblesMappingSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue: string;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  deductibleReserveTypeRequest = DeductibleReserveTypeRequest;
  reserveSubTypeRequest = ReserveSubTypeRequest;
  deductibleTransactionTypeRequest = DeductibleTransactionTypeRequest;
  selectedReserveTypeCode: any;
  deductibleMappingCreateRequest = DeductibleMappingCreateRequest;
  deductibleMappingDeleteRequest = DeductibleMappingDeleteRequest;
  deductibleMappingGetRequest = DeductibleMappingGetRequest;
  isFromSaveDeductibleGrid = false;
  isformValid = true;
  saveSettingSubscription: Subscription;
  message: { [key: string]: string };
  gridToolbarList: List<Button>;
  columns: string[] = ['reserveType', 'deductibleReserveType', 'reserveSubType', 'transactionType'];

  constructor(private helper: LobparametersetupService, private messageService: MessageService, private config: ConfigurationsetupService) {

    this.deductibleMappingCreateRequest.url = this.helper.getUtilityPath(deductibleMappingURL);
    this.deductibleMappingDeleteRequest.url = this.helper.getUtilityPath(deductibleMappingDeleteURL);
    this.deductibleMappingGetRequest.url = this.helper.getUtilityPath(deductibleMappingURL);

    let url = '';

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'))
    this.deductibleReserveTypeRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_SUB_TYPE'))
    this.reserveSubTypeRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'))
    this.deductibleTransactionTypeRequest.url = url;
  }
  ngOnInit() {
    this.deductibleReserveTypeRequest.params = new HttpParams()
      .set('RelatedCodeId', this.parentFormGroup.get('toStoreMasterRecoveryCodeMapping').value)
      .set('LOB', this.lobCodeValue)


    this.deductibleTransactionTypeRequest.params = new HttpParams()
      .set('RelatedCodeId', '0')
      .set('LOB', this.lobCodeValue)
      .set('SkipLobCheck', "true")

    this.reserveSubTypeRequest.params = new HttpParams()
      .set('RelatedCodeId', '0')
      .set('LOB', this.lobCodeValue)
      .set('SkipLobCheck', "true")

    this.deductibleMappingGetRequest.url = this.deductibleMappingGetRequest.url.replace("{lobCode}", this.lobCodeValue);
    this.deductibleMappingCreateRequest.url = this.deductibleMappingCreateRequest.url.replace("{lobCode}", this.lobCodeValue);
    this.deductibleMappingDeleteRequest.url = this.deductibleMappingDeleteRequest.url.replace("{lobCode}", this.lobCodeValue);

    this.message = {
      deleteSuccess: this.resources.lblMsgDeletedSuccessfully.description,
      saveSuccess: this.resources.lblMsgSavedSuccessfully.description,
      reserveType: this.resources.lblDedResrvType.description,
      deductibleReserveType: this.resources.lblDedRecReserveType.description,
      reserveSubType: this.resources.lblReserveSubTypeMapping.description,
      transactionType: this.resources.lblDedRecTransactionType.description,
    }

    this.reserveTypeField.options = [...this.parentFormGroup.value.deductibleReservesTypeList];
    this.setGridToolbar();
  }

  reserveTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'reserveTypeId',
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
    name: 'reserveTypeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  deductibleReserveTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "deductibleReserveTypeId",
    codeRequest: this.deductibleReserveTypeRequest,
    disabled: false,
    readonly: false,
    label: 'deductibleReserveType',
    style: '',
    visible: true,
    required: true,
    name: 'deductibleReserveType',
    valueProperty: 'deductibleReserveTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  reserveSubTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "reserveSubTypeId",
    codeRequest: this.reserveSubTypeRequest,
    disabled: false,
    readonly: false,
    label: 'reserveSubType',
    style: '',
    visible: true,
    required: false,
    name: 'reserveSubType',
    valueProperty: 'reserveSubTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }

  transactionTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "transactionTypeId",
    codeRequest: this.deductibleTransactionTypeRequest,
    disabled: false,
    readonly: false,
    label: 'transactionType',
    style: '',
    visible: true,
    required: true,
    name: 'transactionType',
    valueProperty: 'transactionTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }

  upsertFields: List<IFieldsBaseProperties> = List([
    this.reserveTypeField,
    this.deductibleReserveTypeField,
    this.reserveSubTypeField,
    this.transactionTypeField
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        if (!this.isFromSaveDeductibleGrid) {
          this.submit();
        } else {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
          this.isFromSaveDeductibleGrid = false;
        }
        break;
      case EAction.BEFORESAVE:
        if (Object.keys(form.value[this.deductibleReserveTypeField.name]).length == 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lblDedRecReserveTypeRequired.description;
          return false;
        }
        else if (Object.keys(form.value[this.transactionTypeField.name]).length == 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lblDedTransactionTypeRequired.description;
          return false;
        }
        break;
      case EAction.CHANGE:
        this.selectedReserveTypeCode = obj.data.id;
        if (this.selectedReserveTypeCode == undefined) {
          this.selectedReserveTypeCode = 0;
        }
        this.deductibleTransactionTypeRequest.params = new HttpParams()
          .set('RelatedCodeId', this.selectedReserveTypeCode)
          .set('LOB', this.lobCodeValue)
          .set('SkipLobCheck', "true")

        this.reserveSubTypeRequest.params = new HttpParams()
          .set('RelatedCodeId', this.selectedReserveTypeCode)
          .set('LOB', this.lobCodeValue)
          .set('SkipLobCheck', "true")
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

      const isValidForm = this.helper.validateform(this.parentFormGroup, this.resources);
      if (!isValidForm) {
        return false;
      }
      const setting = this.parentFormGroup.getRawValue();
      this.saveSettingSubscription = this.helper.saveSettings(this.helper.getLobNameById(this.lobCodeValue), setting).subscribe((response) => {
        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.lblMsgSavedSuccessfully.description);
        }
      });
    }
  }

  saveDeductibleGrid() {
    if (Object.keys(this.crudGridComponent.claimsForm.controls).length && (this.crudGridComponent.claimsForm as FormGroup).dirty) {
      this.isFromSaveDeductibleGrid = true;
      this.crudGridComponent.rowsave({});
    }
  }


  private setGridToolbar() {
    if (this.helper.allowEdit) {
      this.gridToolbarList = List<Button>([
        {
          rel: 'add',
          title: this.config.configservice.Resources?.add?.description,
          iconName: 'add',
          label: this.config.configservice.Resources?.add?.description,
          request: this.deductibleMappingCreateRequest,
          order: 1,
          accessKey: "c"
        },
        {
          rel: 'delete',
          title: this.config.configservice.Resources?.gridRowDelete?.description,
          iconName: 'delete',
          label: this.config.configservice.Resources?.gridRowDelete?.description,
          request: this.deductibleMappingDeleteRequest,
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

  ngOnDestroy() {
    if (this.saveSettingSubscription != null) {
      this.saveSettingSubscription.unsubscribe();
    }
  }

}
