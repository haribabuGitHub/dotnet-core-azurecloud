import { Component, OnInit, Input, Output, EventEmitter, forwardRef, SimpleChanges } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'assureclaims-common-radio',
  templateUrl: './radio.component.html',
  styleUrls: ['./radio.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => RadioComponent),
    multi: true
  }]
})
export class RadioComponent implements OnInit, ControlValueAccessor {
  @Input() checked: boolean;
  @Input() theme: string;
  @Input() disableRipple: boolean;
  @Input() disabled: boolean | string;
  @Input() label: string;
  @Input() name: string;
  @Input() required: boolean | string;
  @Input() labelPosition: string;
  @Input() margin: string;
  @Input() size: string;
  @Input() value: string;

  @Output() onChange: EventEmitter<any>;
  renderedChecked: boolean;

  constructor() {
    this.onChange = new EventEmitter();
  }
  registerOnChangeFn = (val) => { };
  registerOnTouchFn = () => { };

  ngOnInit() {
    this.renderedChecked = this.checked;
  }

  onCheckedChange = (value) => {
    this.registerOnChangeFn(value);
    this.onChange.emit(value);
  }

  onValueChange($event: any) {
    this.onChange.emit($event.source.checked);

    if (this.checked === undefined || this.checked === null) {
      this.renderedChecked = $event.source.checked;
    } else {
      $event.source.checked = this.renderedChecked;
      $event.source._inputElement.nativeElement.checked = this.renderedChecked;
    }
    this.onCheckedChange(this.renderedChecked);
  }

  public ngOnChanges(changes: SimpleChanges): void {
    this.renderedChecked = this.checked;
  }


  writeValue(val: any): void {
    this.checked = val;
  }

  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }

  setDisabledState(boolV): void {
    this.disabled = boolV;
  }
}
