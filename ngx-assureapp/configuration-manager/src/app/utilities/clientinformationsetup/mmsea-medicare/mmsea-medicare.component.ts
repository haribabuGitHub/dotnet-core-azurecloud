import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import { ClientInformationSetupService } from './../helper.service';
import { ConfigurationsetupService, IFieldsBaseProperties, ICodeLookupProperties, Button, ELookupType, Mode, GridMode, EFieldsType, IRequest, EMethod, IDropdownProperties, ITextInputProperties, ICheckboxProperties, baseCodesPath, EAction, MessageService, DefaultColumnSize } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
const mmseaMedicareURL = 'clientinformationsetup/mmseamedicares';
const mmseaMedicareUpdateURL = 'clientinformationsetup/mmseamedicares/{entMMSEARowID}';
const mmseaMedicareDeleteURL = 'clientinformationsetup/mmseamedicares/{entMMSEARowID}';
const MMSEAMedicareCreateRequest: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const MMSEAMedicareUpdateRequest: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const MMSEAMedicareGetRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const MMSEAMedicareDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const MMSEAScheduleRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const MMSEAStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-mmsea-medicare',
  templateUrl: './mmsea-medicare.component.html',
  styleUrls: ['./mmsea-medicare.component.scss']
})
export class MmseaMedicareComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  columns: Array<string>;
  mMSEAMedicareCreateRequest = MMSEAMedicareCreateRequest;
  mMSEAMedicareUpdateRequest = MMSEAMedicareUpdateRequest;
  mMSEAMedicareDeleteRequest = MMSEAMedicareDeleteRequest;
  mMSEAMedicareGetRequest = MMSEAMedicareGetRequest;
  mMSEAScheduleRequest = MMSEAScheduleRequest;
  mMSEAStateRequest = MMSEAStateRequest;
  isformValid = true;
  savInformationSubscription: Subscription;
  message: { [key: string]: string };
  gridToolbarList: List<Button>;
  constructor(private helper: ClientInformationSetupService, private messageService: MessageService, private config: ConfigurationsetupService) {
    this.mMSEAMedicareCreateRequest.url = this.helper.getUtilityPath(mmseaMedicareURL);
    this.mMSEAMedicareUpdateRequest.url = this.helper.getUtilityPath(mmseaMedicareUpdateURL);
    this.mMSEAMedicareDeleteRequest.url = this.helper.getUtilityPath(mmseaMedicareDeleteURL);
    this.mMSEAMedicareGetRequest.url = this.helper.getUtilityPath(mmseaMedicareURL);
    let url = '';
    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'REPORT_SCHED_CODE'))
    this.mMSEAScheduleRequest.url = url;
    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'STATES'))
    this.mMSEAStateRequest.url = url;
  }

  ngOnInit() {
    this.message = {
      deleteSuccess: this.resources.deletedSuccessfully.description,
      saveSuccess: this.resources.msgSavedSuccessfully.description,
      lineOfBusCodeValue: this.resources.lblLob.description,
      secondLobCodeValue: this.resources.lblSecondLob.description,
      mmseaReporterID: this.resources.lblMMSEARepId.description,
      mmseaOfficeSiteID: this.resources.LblMMSEAOfficeId.description,
      scheduleCode: this.resources.lblMedicareSchedule.description,
      recoveryAgentName: this.resources.lblRecAgentName.description,
      address1: this.resources.lblRecAgentAddress1.description,
      address2: this.resources.lblRecAgentAddress2.description,
      city: this.resources.lblRecAgentCity.description,
      state: this.resources.lblRecAgentState.description,
      mmseaZip: this.resources.lblRecAgentZip.description,
      mmseaTin: this.resources.lblMMSEATin.description
    }
    this.setGridToolbar();
    this.lineOfBusinessField.options = [...this.parentFormGroup.value.lineOfBusinessOptionsList];
    this.secondLobField.options = [...this.parentFormGroup.value.secondLobOptionsList];
    this.columns = ['lineOfBusCodeValue', 'secondLobCodeValue', 'mmseaReporterID', 'mmseaOfficeSiteID', 'scheduleCode', 'recoveryAgentName', 'address1', 'address2', 'city', 'state', 'mmseaZip'];
  }

  lineOfBusinessField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'lineOfBusCode',
    viewValue: 'lineOfBusCodeValue',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'lineOfBusCodeValue',
    style: '',
    visible: true,
    required: true,
    name: 'lineOfBusCode',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true
  };

  secondLobField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'secondLobCode',
    viewValue: 'secondLobCodeValue',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'secondLobCodeValue',
    style: '',
    visible: true,
    required: false,
    name: 'secondLobCode',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  mmseaReporterIdField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'mmseaReporterID',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'mmseaReporterID',
    style: '',
    visible: true,
    required: true,
    name: 'mmseaReporterID',
    fieldType: EFieldsType.textInput,
    assistiveText: 'mmseaReporterID',
    columnSize: DefaultColumnSize
  };

  mmseaOfficeIdField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'mmseaOfficeSiteID',
    margin: '',
    size: '',
    maxLength: 9,
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'mmseaOfficeSiteID',
    style: '',
    visible: true,
    required: true,
    name: 'mmseaOfficeSiteID',
    fieldType: EFieldsType.textInput,
    assistiveText: 'mmseaOfficeSiteID',
    columnSize: DefaultColumnSize
  };

  mmseaFilingScheduleField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "scheduleCodeId",
    codeRequest: this.mMSEAScheduleRequest,
    disabled: false,
    readonly: false,
    label: 'scheduleCode',
    style: '',
    visible: true,
    required: false,
    name: 'scheduleCodeId',
    valueProperty: 'scheduleCodeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  mmseaRecAgentNameField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'recoveryAgentName',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'recoveryAgentName',
    style: '',
    visible: true,
    required: false,
    name: 'recoveryAgentName',
    fieldType: EFieldsType.textInput,
    assistiveText: 'recoveryAgentName',
    columnSize: DefaultColumnSize
  };

  recoveryAgentAdd1Field: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'address1',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'address1',
    style: '',
    visible: true,
    required: false,
    name: 'address1',
    fieldType: EFieldsType.textInput,
    assistiveText: 'address1',
    columnSize: DefaultColumnSize
  };

  recoveryAgentAdd2Field: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'address2',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'address2',
    style: '',
    visible: true,
    required: false,
    name: 'address2',
    fieldType: EFieldsType.textInput,
    assistiveText: 'address2',
    columnSize: DefaultColumnSize
  };

  recoveryAgentCityField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'city',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'city',
    style: '',
    visible: true,
    required: false,
    name: 'city',
    fieldType: EFieldsType.textInput,
    assistiveText: 'city',
    columnSize: DefaultColumnSize
  };

  recoveryAgentStateField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "stateCodeId",
    codeRequest: this.mMSEAStateRequest,
    disabled: false,
    readonly: false,
    label: 'state',
    style: '',
    visible: true,
    required: false,
    name: 'stateCodeId',
    valueProperty: 'stateCodeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  }

  recoveryAgentZipField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'mmseaZip',
    margin: '',
    size: '',
    disabled: false,
    readonly: false,
    multiline: false,
    label: 'mmseaZip',
    style: '',
    visible: true,
    required: false,
    name: 'mmseaZip',
    fieldType: EFieldsType.textInput,
    assistiveText: 'mmseaZip',
    columnSize: DefaultColumnSize
  };

  mmseaTinField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'mmseatinEditFlag',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'mmseaTin',
    style: '',
    visible: true,
    required: false,
    name: 'mmseatinEditFlag',
    fieldType: EFieldsType.checkbox,
    value: 'mmseatinEditFlag',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };


  upsertFields: List<IFieldsBaseProperties> = List([
    this.lineOfBusinessField,
    this.secondLobField,
    this.mmseaReporterIdField,
    this.mmseaOfficeIdField,
    this.mmseaFilingScheduleField,
    this.mmseaRecAgentNameField,
    this.recoveryAgentAdd1Field,
    this.recoveryAgentAdd2Field,
    this.recoveryAgentCityField,
    this.recoveryAgentStateField,
    this.recoveryAgentZipField,
    this.mmseaTinField
  ]);

  editableColumnsArray = {
    "viewmode": "TAB",
    "section": [
      {
        "fields": this.upsertFields,
        "title": this.resources != null ? this.resources.lblSectionMmseaMedicare.description : 'MMSEA Medicare',
        "id": "titleMMSEA",
        "class": "col-md-3"
      }
    ]
  };

  customColumnRenderer = (data) => {
    data.stateCodeId = isNaN(data.stateCodeId) ? 0 : data.stateCodeId;
    data.scheduleCodeId = isNaN(data.scheduleCodeId) ? 0 : data.scheduleCodeId;
    if (data.lineOfBusCode && data.lineOfBusCode === '1') {
      data.secondLobCode = 0;
    }else{
      data.secondLobCode = data.secondLobCode==''?0:data.secondLobCode;
    }
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
        this.messageService.Success(this.resources.msgSavedSuccessfully.description);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        this.mMSEAMedicareUpdateRequest.url = this.helper.getUtilityPath(mmseaMedicareUpdateURL).replace('{entMMSEARowID}', form.value.entMMSEARowID);
        break;
      case EAction.CHANGE:
        if (form.controls && form.controls.lineOfBusCode.value == '1') {
          this.secondLobField.disabled = true;
        }
        else{
          this.secondLobField.disabled = false;
        }
        break;
      case EAction.DELETEANDSAVE:
        break;
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (form.value.lineOfBusCode && form.value.secondLobCode && form.value.secondLobCode !== '' && form.value.lineOfBusCode === form.value.secondLobCode) {
      error.isError = true;
      error.msg = this.resources.lobValidation.description;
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

      if (!this.helper.validateform(this.parentFormGroup, this.resources)) {
        return false;
      }
      this.savInformationSubscription = this.helper.saveInformation(this.parentFormGroup.getRawValue()).subscribe((response) => {
        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.msgSavedSuccessfully.description);
        }
      });
    }
  }


  private setGridToolbar() {
    if (this.updatePermission) {
      this.gridToolbarList = List<Button>([
        {
          rel: 'add',
          title: this.config.configservice.Resources?.add?.description,
          iconName: 'add',
          label: this.config.configservice.Resources?.add?.description,
          request: this.mMSEAMedicareCreateRequest,
          order: 1,
          accessKey: "c"
        },
        {
          rel: 'edit',
          title: this.config.configservice.Resources?.gridRowEdit?.description,
          iconName: 'mode_edit',
          label: this.config.configservice.Resources?.gridRowEdit?.description,
          request: this.mMSEAMedicareUpdateRequest,
          order: 2,
          accessKey: "e"
        },
        {
          rel: 'delete',
          title: this.config.configservice.Resources?.gridRowDelete?.description,
          iconName: 'delete',
          label: this.config.configservice.Resources?.gridRowDelete?.description,
          request: this.mMSEAMedicareDeleteRequest,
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
    else {
      this.gridToolbarList = List<Button>();
    }
  }
}
