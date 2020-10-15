import {
  Component,
  Input,
  Output,
  EventEmitter,
  HostBinding,
  OnChanges,
  SimpleChanges,
  ViewChild,
  forwardRef
} from "@angular/core";
import { isArray } from "util";
import { BehaviorSubject } from "rxjs";
import { MatSelect } from '@angular/material/select';
import { NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';

@Component({
  selector: 'dxc-claims-dropdown',
  templateUrl: './dropdown.component.html',
  styleUrls: [
    './dropdown.component.scss'
  ],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => DropdownComponent),
    multi: true
  }]
})
export class DropdownComponent implements OnChanges, ControlValueAccessor {

  @HostBinding("class") className;
  @HostBinding("class.dxc-light") isLight: boolean = true;
  @HostBinding("class.dxc-dark") isDark: boolean = false;
  @HostBinding("class.select-icons") onlyHasIcons: boolean = false;

  @Input() public theme: string = "light";
  @Input() public multiple: boolean;
  @Input() public value: any;
  @Input() public options: { label?: string; value: any; iconSrc?: string }[];
  @Input() public disableRipple: boolean = false;
  @Input() public disabled: boolean = false;
  @Input() public required: boolean = false;
  @Input() public disableOptionCentering: boolean = true;
  @Input() public name: string;
  @Input() public iconPosition: string = "before";
  @Input() public label: string;
  @Input() public margin: any;
  @Input() public size: string = "fillParent";
  @Input() public arialabelledby = '';
  @Output() public onChange: EventEmitter<any> = new EventEmitter<any>();
  @Output() public onBlur: EventEmitter<any> = new EventEmitter<any>();
  @Output() public valueChange: EventEmitter<string> = new EventEmitter<string>();

  renderedValue: any;
  onSelect = (val) => { this.value = val; };
  onTouched = () => { };


  public iconsToShow: string[] = []; //Auxiliar property used to get iconSRC for several values
  public labeltoShow: string[] = [] //The value is not the correct valur to display. Use label instead

  @ViewChild('dxcSelect', { static: false }) _dxcSelect: MatSelect;

  defaultInputs = new BehaviorSubject<any>({
    theme: "light",
    multiple: false,
    disableRipple: true,
    disabled: false,
    required: false,
	disableOptionCentering: true,
    iconPosition: "before",
    label: "",
    size: "medium"
  });

  sizes = {
    small: "60px",
    medium: "240px",
    large: "480px",
    fillParent: "100%"
  };
  constructor() { }

  public onChangeRegister = (val) => { };
  
  public ngOnInit(): void {
    if (this.multiple) {
      this.renderedValue = this.value || [];
    } else {
      this.renderedValue = this.value || '';
    }

  }

  public ngOnChanges(changes: SimpleChanges): void {
  }

  public valueChanged($event: any): void {
       if(this.multiple)
       {
        $event = $event.value;
        this.value = $event;
        this.onChange.emit($event);
        this.onSelect($event);
       }
       else
       {
        this.value = $event;
        this.onChange.emit($event);
        this.onSelect($event);
       }
  }

  writeValue(val: any): void {
    this.value = val;
    this.renderedValue = this.value;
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

  compareWithFn(item1, item2) {
    return item1 && item2 ? (item1.value === item2.value && item1.type === item2.type) : item1 === item2;
  }
  
  onBlurs = (value) => {
    this.value = value;
    this.valueChange.emit(value);
    this.onChangeRegister(value);
    this.onBlur.emit(value);
  }

}
