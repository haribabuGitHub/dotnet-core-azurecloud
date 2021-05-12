import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LocalizationService } from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode, ITextInputProperties, IDropdownProperties, ICheckboxProperties, ICodeLookupProperties, IFieldsBaseProperties, EFieldsType } from 'dxc-claims-lib';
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
  resourceWidth: { [key: string]: string };
  resourceEditRequest: IRequest = resEditReq;
  ssnTypeRequest = SSNTypeRequest;
  regionalFormatGet = RegionalFormatGetRequest;
  columns: Array<string>;

  constructor(private helper: LocalizationService) {
    this.resourceEditRequest.url = this.helper.getUtilityPath("localization/regionalconfigurations");
    this.regionalFormatGet.url = this.helper.getUtilityPath("localization/regionalconfigurationsgrid");

    let url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'SSN_FORMAT_LIST'))
    this.ssnTypeRequest.url = url;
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

      this.resourceWidth = this.helper.resourceWidth;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getGlobalizationSettings().subscribe((response) => {
        this.zipCodeFormatField.options = [...response.zipCodeList];
        this.phoneFormatField.options = [...response.phoneFormatList];
        this.maskDirectionField.options = [...response.maskDirection];
      });

     this.columns = ['countryName','zipCodeFormat','phoneFormat','ssnFormat', 'isNumericColumn', 'maskDirection', 'maskLengthColumn', 'useGSTColumn', 'gstRate', 'autoCalcDescAdjColumn', 'gstnLengthColumn', 'defaultCountryColumn','action'];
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
    name: 'zipCodeFormat',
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
    name: 'phoneFormat',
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
    valueProperty: 'ssnFormat',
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
    name: 'maskDirection',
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
    type: '',
    columnSize: 3,  //Default value is 3
    valueProperty: 'maskLength',
    disabled: false,
    readonly: false,
    label: 'maskLengthColumn',
    style: '',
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
    visible: true,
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
    visible: true,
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
    visible: true,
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
    type: '',
    columnSize: 3,  //Default value is 3
    valueProperty: 'gstnLength',
    disabled: false,
    readonly: false,
    label: 'gstnLengthColumn',
    style: '',
    visible: true,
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
    label: 'defaultCountry',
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
}