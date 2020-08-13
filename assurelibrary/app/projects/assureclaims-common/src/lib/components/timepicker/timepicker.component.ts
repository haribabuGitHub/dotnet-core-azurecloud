import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, OnInit, Input, forwardRef, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'assureclaims-common-timepicker',
  templateUrl: './timepicker.component.html',
  styleUrls: ['./timepicker.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => TimepickerComponent),
    multi: true
  }]
})
export class TimepickerComponent implements OnInit, ControlValueAccessor {
  @Input() timeModel;
  @Input() disabled = false;
  @Input() defaultTime = '00:00';
  @Output() defaultTimeChange = new EventEmitter<string>();
  @Input() format = 24;

  @Input() min = 24;
  @Input() max = 24;

  public onTouched: () => void = () => { };
  onChangeRegister = (val) => {

  }

  constructor() { }

  ngOnInit() {
  }

  timeChanged = (val: string) => {
    this.onChangeRegister(val);
    this.defaultTime = val;
    this.defaultTimeChange.emit(val);
    this.timeModel = val;
  }

  writeValue(val: any): void {
    this.timeModel = val;
    this.defaultTime = val;
  }

  registerOnChange(fn: any): void {
    this.onChangeRegister = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }


}
