import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
@Component({
  selector: 'dxc-claims-textarea',
  templateUrl: './textarea.component.html',
  styleUrls: ['./textarea.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => TextareaComponent),
    multi: true
  }]
})
export class TextareaComponent implements ControlValueAccessor {
  @Input() public id: string;
  @Input() public autosizeMaxRows = 5;
  @Input() public autosizeMinRows = 2;
  @Input() public textareaAutosize = true;
  @Input() public value = '';
  @Output() public valueChange: EventEmitter<string> = new EventEmitter<string>();
  @Input() arialabelledby: string;
  @Input() public label: String;
  @Input() disabled = false;
  @Input() public maxLength: number;
  
  public onTouched: () => void = () => { };
  public onChangeRegister = (val) => { };

  constructor() { }

  public onChanged($event: any): void {
    this.value = $event.target.value;
    this.valueChange.emit(this.value);
    this.onChangeRegister(this.value);
  }


  onChanges = (value) => {
    this.value = value;
    this.valueChange.emit(value);
    this.onChangeRegister(value);
  }


  writeValue(val: any): void {
    this.value = val;
  }

  registerOnChange(fn: any): void {
    this.onChangeRegister = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(boolv: boolean): void {
    this.disabled = boolv;
  }
}
