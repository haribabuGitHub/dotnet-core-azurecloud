import { Component, OnInit, Input, forwardRef, Output, EventEmitter } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';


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
export class DatepickerComponent implements
  OnInit, ControlValueAccessor {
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
  @Output() defaultDateChange = new EventEmitter<string>();
  @Input()
  get Date() {
    return this.userDate;
  }
  set Date(val: string) {
    this.userDate = (!val ? '' : val);
    // this.value = this.convertDateToControlFormat(val);
    this.defaultDateChange.emit(this.Date);
  }

  @Input()
  get format() {
    return this._format;
  }
  set format(val) {
    this._format = val;
  }

  _format = 'DD/MM/YYYY';
  userDate: string = moment(new Date('09092020')).format('DD/MM/YYYY');
  value: Date;


  public onTouched: () => void = () => { };
  onChangeRegister = (val) => {

  }

  constructor() {
    const currentYear = new Date().getFullYear();
    this.min = new Date(currentYear - 100, 0, 1);
    this.max = new Date(currentYear + 100, 11, 31)
  }

  ngOnInit() {
  }

  onChange(event: any) {
    this.Date = event.stringValue;
    // this.checkDate(event.dateValue);
  }

  writeValue(val: any): void {
    this.Date = val;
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


  private convertDateToControlFormat(date: string): Date {
    let returnDate = new Date();
    if (date && date !== '') {
      const day = (date.substr(0, 2) === '' ? '00' : date.substr(0, 2));
      const month = (date.substr(2, 2) === '' ? '00' : date.substr(2, 2));
      const year = (date.substr(4, 4) === '' ? '0000' : date.substr(4, 4));
      returnDate = new Date(parseInt(year), parseInt(month), parseInt(day), 0, 0, 0, 0);
    }

    return returnDate;
  }

  private convertDateToUserFormat(dateValue: Date): string {
    let returnDate = '';
    if (dateValue && dateValue != null) {
      const month = dateValue.getMonth() < 10 ? '0' + dateValue.getMonth() : dateValue.getMonth();
      const day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
      const year = dateValue.getFullYear();
      returnDate = `${day}${month}${year}`;
    }
    return returnDate;
  }
}
