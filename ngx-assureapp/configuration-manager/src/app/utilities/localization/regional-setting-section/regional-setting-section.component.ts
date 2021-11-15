import { Component, OnInit, Input, ViewChild, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LocalizationService } from './../helper.service';
import {
  IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode, ConfigurationsetupService,
  ITextInputProperties, IDropdownProperties, ICheckboxProperties, ICodeLookupProperties, IFieldsBaseProperties,
  EFieldsType, EAction, MessageService, Button
} from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { HttpParams } from '@angular/common/http';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const RegionalFormatGetRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const SSNTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-regional-setting-section',
  templateUrl: './regional-setting-section.component.html',
  styleUrls: ['./regional-setting-section.component.scss']
})
export class RegionalSettingSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;

  message: { [key: string]: string };
  resourceEditRequest: IRequest = resEditReq;
  ssnTypeRequest = SSNTypeRequest;
  regionalFormatGet = RegionalFormatGetRequest;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  formatColumns: {} = {};

  constructor(private helper: LocalizationService, private messageService: MessageService, private config: ConfigurationsetupService) {
    this.resourceEditRequest.url = this.helper.getUtilityPath("localization/regionalconfigurations");
    this.regionalFormatGet.url = this.helper.getUtilityPath("localization/regionalconfigurationsgrid");

    let url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'SSN_FORMAT_LIST'))
    this.ssnTypeRequest.url = url;
    if (this.updatePermission == true) {
      this.setGridToolbar();
    }
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 4;
    this.message = {
      countryName: this.resources.hdrCountryName.description,
      zipCodeFormat: this.resources.hrdZipFormat.description,
      phoneFormat: this.resources.hdrPhoneFormat.description,
      ssnFormat: this.resources.hdrSSNFormat.description,
      isNumericColumn: this.resources.hdrIsNumeric.description,
      maskDirection: this.resources.hdrMaskDir.description,
      maskLengthColumn: this.resources.hdrMaskLen.description,
      useGSTColumn: this.resources.hdrUseGst.description,
      gstRate: this.resources.hdrUseRate.description,
      autoCalcDescAdjColumn: this.resources.hdrAutoCal.description,
      gstnLengthColumn: this.resources.hdrGstLen.description,
      defaultCountryColumn: this.resources.hdrDefaultCountry.description
    }
    this.parentFormGroup.get('selectedLanguage').disable();
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.helper.getGlobalizationSettings().subscribe((response) => {
      this.zipCodeFormatField.options = [...response.zipCodeList];
      this.phoneFormatField.options = [...response.phoneFormatList];
      this.maskDirectionField.options = [...response.maskDirection];
    });

    this.columns = ['countryName', 'zipCodeFormat', 'phoneFormat', 'ssnFormat', 'maskDirection', 'maskLengthColumn', 'useGSTColumn', 'gstRate', 'autoCalcDescAdjColumn', 'gstnLengthColumn', 'defaultCountryColumn', 'action'];
    this.formatColumns = {
      'zipCodeFormat': {
        'type': 'fixlength',
        'format': {
          'start': 0,
          'lenght': 22
        }
      },
      'phoneFormat': {
        'type': 'fixlength',
        'format': {
          'start': 0,
          'lenght': 22
        }
      },
      'ssnFormat': {
        'type': 'fixlength',
        'format': {
          'start': 0,
          'lenght': 22
        }
      }
    };
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.updatePermission && changes.updatePermission.currentValue !== changes.updatePermission.previousValue && changes.updatePermission.currentValue == true) {
      this.setGridToolbar();
    }
  }


  countryNameField: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: '',
    columnSize: 3,  //Default value is 3
    valueProperty: 'countryName',
    disabled: true,
    readonly: true,
    label: 'countryName',
    style: '',
    visible: true,
    required: true,
    name: 'countryName',
    fieldType: EFieldsType.textInput
  };

  zipCodeFormatField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'zipCodeFormatId',
    viewValue: 'zipCodeFormat',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'zipCodeFormat',
    style: '',
    visible: true,
    required: false,
    name: 'zipCodeFormatId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true
  };

  phoneFormatField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'phoneFormatId',
    viewValue: 'phoneFormat',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'phoneFormat',
    style: '',
    visible: true,
    required: false,
    name: 'phoneFormatId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true
  };

  ssnFormat: ICodeLookupProperties = {
    lookupType: ELookupType.MULTI,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "ssnFormatId",
    codeRequest: this.ssnTypeRequest,
    disabled: false,
    readonly: false,
    label: 'ssnFormat',
    style: '',
    visible: true,
    required: false,
    name: 'ssnFormatCodes',
    valueProperty: 'ssnFormatId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }

  isNumericField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'isNumeric',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'isNumericColumn',
    style: '',
    visible: true,
    required: false,
    name: 'isNumeric',
    fieldType: EFieldsType.checkbox,
    value: 'isNumeric',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  maskDirectionField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'maskDirectionId',
    viewValue: 'maskDirection',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'maskDirection',
    style: '',
    visible: true,
    required: false,
    name: 'maskDirectionId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: true
  };

  maskLengthField: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: 'number',
    columnSize: 3,  //Default value is 3
    valueProperty: 'maskLength',
    disabled: false,
    readonly: false,
    label: 'maskLengthColumn',
    style: '',
    maxLength: 1,
    visible: true,
    required: true,
    name: 'maskLength',
    fieldType: EFieldsType.textInput
  };

  useGSTField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'useGST',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'useGSTColumn',
    style: '',
    visible: false,
    required: false,
    name: 'useGST',
    fieldType: EFieldsType.checkbox,
    value: 'useGST',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  gstRateField: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: '',
    columnSize: 3,  //Default value is 3
    valueProperty: 'gstRate',
    disabled: false,
    readonly: false,
    label: 'gstRate',
    style: '',
    visible: false,
    required: false,
    name: 'gstRate',
    fieldType: EFieldsType.textInput
  };

  autoCalcDescAdjField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'autoCalcDescAdj',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'autoCalcDescAdjColumn',
    style: '',
    visible: false,
    required: false,
    name: 'autoCalcDescAdj',
    fieldType: EFieldsType.checkbox,
    value: 'autoCalcDescAdj',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  gstnLengthField: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: 'number',
    columnSize: 3,  //Default value is 3
    valueProperty: 'gstnLength',
    disabled: false,
    readonly: false,
    label: 'gstnLengthColumn',
    maxLength: 2,
    style: '',
    visible: false,
    required: false,
    name: 'gstnLength',
    fieldType: EFieldsType.textInput
  };

  defaultCountryField: ICheckboxProperties = {
    theme: 'light',
    valueProperty: 'defaultCountry',
    disableRipple: false,
    margin: '',
    size: '',
    id: '',
    disabled: false,
    readonly: false,
    label: 'defaultCountryColumn',
    style: '',
    visible: true,
    required: false,
    name: 'defaultCountry',
    fieldType: EFieldsType.checkbox,
    value: 'defaultCountry',
    checked: false,
    arialabelledby: '',
    labelPosition: ''
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.countryNameField,
    this.zipCodeFormatField,
    this.phoneFormatField,
    this.ssnFormat,
    this.isNumericField,
    this.maskDirectionField,
    this.maskLengthField,
    this.useGSTField,
    this.gstRateField,
    this.autoCalcDescAdjField,
    this.gstnLengthField,
    this.defaultCountryField,
  ]);

  editableColumnsArray = {
    "viewmode": "TAB",
    "section": [
      {
        "fields": this.upsertFields,
        "title": this.resources != null ? this.resources.lbladdFieldDetails.description : 'Regional Configuration',
        "id": "title1",
        "class": "col-md-3"
      }
    ]
  };

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
        this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        break;
      case EAction.BEFORESAVE:
        if (form.value[this.gstRateField.name] > 100) {
          obj.error.isError = true;
          obj.error.msg = this.resources.msgGstRateValidation.description;
          return false;
        }
        break;
      case EAction.EDIT:
        if (form.value.countryName == 'AUS Australia') {
          this.useGSTField.visible = true;
          this.gstRateField.visible = true;
          this.autoCalcDescAdjField.visible = true;
          this.gstnLengthField.visible = true;
        }
        else {
          this.useGSTField.visible = false;
          this.gstRateField.visible = false;
          this.autoCalcDescAdjField.visible = false;
          this.gstnLengthField.visible = false;
        }
        break;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.resourceEditRequest,
        order: 1,
        accessKey: "e"
      }]);
  }
}