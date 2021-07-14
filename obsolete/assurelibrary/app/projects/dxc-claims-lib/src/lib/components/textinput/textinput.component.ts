
import { FormControl, Validators } from '@angular/forms';
import { Component, OnInit, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { FormGroup, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'dxc-claims-textinput',
  templateUrl: './textinput.component.html',
  styleUrls: ['./textinput.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => TextinputComponent),
      multi: true
    }
  ]
})
export class TextinputComponent implements OnInit, ControlValueAccessor {
  // public textboxForm: FormGroup = new FormGroup({
  //   textboxctrl: new FormControl('', [Validators.required])
  // });

  // @Input() parent: FormGroup;

  @Input() public prefix: string;
  @Input() public suffix: string;
  @Input() public prefixIconSrc: string;
  @Input() public suffixIconSrc: string;
  @Input() public allowVisibility = false;
  @Input() public theme = 'light';
  @Input() public disabled = false;
  @Input() public required = false;
  @Input() public multiline = false;
  @Input() public invalid = false;
  @Input() public min: number;
  @Input() public maxLength: number;
  @Input() public minLength: number;
  @Input('tooltip') public toolTip = '';
  @Input('tooltipposition') public toolTipPosition = 'below';
  @Input() public max: number;
  @Input() public label: string;
  @Input() public assistiveText: string;
  @Input() public name: string;
  @Input() public value: string;
  @Input() public margin: any;
  @Input() public size: string;
  @Input() public type = 'text';
  @Input() id: string;
  @Input() arialabelledby: string;
  @Input() allowDecimalValue = false;
  @Output() public onClickSuffix: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onClickPrefix: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onChange: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onBlur: EventEmitter<any> = new EventEmitter<any>();
  @Output() public valueChange: EventEmitter<string> = new EventEmitter<string>();

  constructor() { }

  public onTouched: () => void = () => { };
  public onChangeRegister = (val) => { };
  visibleIconName = 'visibility';


  ngOnInit() {
  }

  onChanges = (value) => {
    this.value = value;
    this.valueChange.emit(value);
    this.onChangeRegister(value);
    this.onChange.emit(value);
  }


  changeVisible = () => {
    if (this.type === 'password') {
      this.type = 'text';
      this.visibleIconName = 'visibility_off';
    } else {
      this.type = 'password';
      this.visibleIconName = 'visibility';
    }
  }

  onClickPrefixs = () => {
    this.onClickPrefix.emit();
  }

  onClickSuffixs = () => {
    this.onClickSuffix.emit();
  }


  public onClickSuffixHandler($event): void {
    this.onClickSuffix.emit($event);
  }

  public onClickPrefixHandler($event): void {
    this.onClickPrefix.emit($event);
  }

  onBlurs = (value) => {
    if (this.type === 'number' && this.allowDecimalValue && value) {
      value = parseFloat(value);
    }
    this.value = value;
    this.valueChange.emit(value);
    this.onChangeRegister(value);
    this.onBlur.emit(value);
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
