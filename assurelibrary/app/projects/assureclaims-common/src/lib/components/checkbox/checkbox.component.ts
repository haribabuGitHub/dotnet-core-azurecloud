import { Component, OnInit, Input, Output, EventEmitter, forwardRef, OnChanges } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'assureclaims-common-checkbox',
  templateUrl: './checkbox.component.html',
  styleUrls: ['./checkbox.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CheckboxComponent),
      multi: true
    }
  ]
})
export class CheckboxComponent implements OnInit, ControlValueAccessor {
  @Input() id: string;
  @Input() value: string;
  @Input() theme: string;
  @Input() checked: boolean;
  @Input() arialabelledby: string;
  @Input() disableRipple: boolean;
  @Input() disabled: boolean | string;
  @Input() required: boolean | string;
  @Input() label: string;
  @Input() name: string;
  @Input() labelPosition: string;
  @Input() margin: any;
  @Input() size: any;
  @Output() checkedChange: EventEmitter<any> = new EventEmitter<any>();
  @Output() OnChange: EventEmitter<boolean> = new EventEmitter<boolean>();
  constructor() { }

  ngOnInit() {
  }

  onCheckedclk = (value) => {
    this.checked = value;
    this.onChecked(this.checked);
    this.checkedChange.emit(this.checked);
    this.OnChange.emit(this.checked);
  }

  onTouched = () => { };
  onChecked = (value) => { this.checked = value; };


  writeValue(val: any): void {
    this.checked = val;
  }

  registerOnChange(fn: any): void {
    this.onChecked = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(boolV): void {
    this.disabled = boolV;
  }

}
