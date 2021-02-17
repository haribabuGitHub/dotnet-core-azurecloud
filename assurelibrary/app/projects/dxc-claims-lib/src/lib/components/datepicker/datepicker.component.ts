import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { Component, OnInit, Input, forwardRef, Output, EventEmitter } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from '../basecomponent';
import { DatePipe } from '@angular/common';
import { MessageService } from './../../services/toaster/message.service';
import { Helper } from './../../helpers/date/helper';
import { LocalStorageService } from 'angular-2-local-storage';
import * as moment_ from 'moment';
const moment = moment_;


@Component({
  selector: 'dxc-claims-datepicker',
  templateUrl: './datepicker.component.html',
  styleUrls: ['./datepicker.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => DatepickerComponent),
    multi: true
  }]
})

export class DatepickerComponent extends BaseComponent implements OnInit, ControlValueAccessor {
  @Input() disabled = false;
  @Input() view = 'month';
  @Input() seletiondisabled = false;
  @Input() startDate = new Date();
  @Input() min: Date;
  @Input() max: Date;
  @Input() label = '';
  @Input() iconSrc = '';
  @Input() required: boolean;
  @Input() size = 'fillParent';
  @Input() name = '';
  @Input() disableRipple = false;
  @Input() arialabelledby: string;
  @Output() defaultDateChange = new EventEmitter<string>();
  @Output() dateOnBlur = new EventEmitter<string>();

  @Input()
  get Date() {
    return this.userDate;
  }
  set Date(val: string) {
    if (val && val != '') {
      this.value = this.helper.dateLostFocus(val, this.userFormat); // "MM/DD/YYYY"
      if (this.value == '') {
        this.userDate = '';
        this.value = null;
      }

      let ustDate = '';
      if (this.value && this.value != null) {
        if (this.userFormat == 'dd/MM/yyyy' || this.userFormat == "dd-MM-yyyy" || this.userFormat == 'dd.MM.yyyy') {
          ustDate = this.helper.convertDateToUserFormatString(this.value);
        }
        else {
          ustDate = this.helper.convertDateToUserFormat(this.formAtDateStrtoObj(this.value, this.userFormat));
        }
      }
      this.userDate = ustDate; // "plain"
      //this.defaultDateChange.emit(ustDate);
      //this.dateOnBlur.emit(ustDate);
    }
    else {
      this.value = null;
      this.userDate = '';
    }
  }

  @Input()
  get format() {
    return this._format;
  }
  set format(val) {
    this._format = val;
  }

  userDate: string = '';
  value: string;
  _format: string;
  userFormat: string;
  systemOverrideDate: Date;
  userCulture: string;
  userIgnoreSsnChecking: boolean;

  public onTouched: () => void = () => { };
  onChangeRegister = (val) => {

  }

  constructor(private config: ConfigurationsetupService, private messageService: MessageService, private datePipe: DatePipe,

    private _localStorageService: LocalStorageService, private helper: Helper) {
    super();
    const currentYear = new Date().getFullYear();
    this.min = new Date(1900, 0, 1);
    this.max = new Date(currentYear + 100, 11, 31)
  }

  ngOnInit() {
    this.userFormat = (this._format && this._format != '') ? this._format : 'MM/dd/yyyy';
    //this.config.configservice.Settings.userlocal['dateFormat'];
    this._format = this.userFormat;
    //this.userIgnoreSsnChecking = this.config.configservice.Settings.userlocal['ignoreSSNChecking'];
    //this.userCulture = this.config.configservice.Settings.userlocal['culture'];

  }
  formAtDateStrtoObj = (dateStr, format) => {
    if (dateStr != undefined && dateStr != "undefined" && dateStr != "") {
      if (dateStr.toString().length == 10) {
        return (moment(dateStr, format.toUpperCase()) as any)._d;
      }
      else {
        return new Date(dateStr);
      }
    }
    else
      return '';
  }
  onKeyPress($event) {
    var keyCode = $event.keyCode || $event.charCode;
    var value = String.fromCharCode(keyCode);
    if (!$event.ctrlKey && !value.match(/^[0-9\/]+$/) && keyCode != 9 && keyCode != 37 &&
      keyCode != 39 && keyCode != 8 && keyCode != 46 && keyCode != 35 && keyCode != 36) {
      $event.preventDefault();
    }
  }
  onBlurHandler(event) {
    if (event != '' && event != null) {
      this.Date = event;
    }
    else {
      this.Date = '';
    }
    this.onChangeRegister(this.Date);
  }
  onChange(event: any) {
    if (event.dateValue instanceof Date) {
      this.Date = this.datePipe.transform(event.dateValue, this.userFormat);
    }

    else if (event.stringValue.length > 10) {
      this.Date = event.stringValue.substring(0, 10);
    }
    else if (event.stringValue.length == 0) {
      this.Date = '';
    }
    else {
      this.value = event.stringValue;
      this.onChangeRegister(this.Date);
      return false;
    }
    this.onChangeRegister(this.Date);
  }

  writeValue(val: any): void {
    if (val && val != '') {
      this.Date = this.helper.convertDateToControlFormat(val, this.userFormat);
    }
    else {
      this.Date = null;
    }
  }

  registerOnChange(fn: any): void {
    this.onChangeRegister = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(value): void {
    this.disabled = value;
  }
}
