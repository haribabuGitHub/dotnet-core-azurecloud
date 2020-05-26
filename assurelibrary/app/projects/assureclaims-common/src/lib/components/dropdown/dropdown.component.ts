import { BehaviorSubject } from 'rxjs';
import { Component, OnInit, Input, Output, EventEmitter, ViewChild, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';

@Component({
  selector: 'assureclaims-common-dropdown',
  templateUrl: './dropdown.component.html',
  styleUrls: ['./dropdown.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => DropdownComponent),
    multi: true
  }]
})
export class DropdownComponent implements OnInit, ControlValueAccessor {
  @Input() public theme = 'light';
  @Input() public options: { label?: string; value: any; iconSrc?: string }[];
  @Input() public disableRipple = false;
  @Input() public name: string;
  @Input() public iconPosition = 'before';
  @Input() public optionsIconPosition = 'before';
  @Input() public mode = 'basic';
  @Input() public margin: any = 'small';
  @Input() public size: any = 'fitContent';
  @Input() public value: any;
  @Input() public showCaret = true;
  @Input() public disabled = false;
  @Input() public iconSrc: string;
  @Input() public label = '';
  @Output() public selectOption: EventEmitter<any> = new EventEmitter<any>();

  @ViewChild('dropdownButton', { static: true }) dropdownButton;

  defaultInputs = new BehaviorSubject<any>({
    theme: 'light',
    options: null,
    disableRipple: false,
    name: null,
    iconPosition: 'before',
    optionsIconPosition: 'before',
    mode: 'basic',
    showCaret: true,
    iconSrc: null,
    label: null,
    margin: null,
    padding: null,
    size: 'fitContent'
  });

  onSelect = (value) => { };
  onTouched = () => { };

  constructor() { }

  ngOnInit() {
  }


  selectedOption = (value) => {
    this.selectOption.emit(value);
  }

  writeValue(val: any): void {
    this.value = val;
  }

  registerOnChange(fn: any): void {
    this.onSelect = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState(boolV): void {
    this.disabled = boolV;
  }
}
