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
  selector: 'assureclaims-common-dropdown',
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
  @Input() public value: string | string[];
  @Input() public options: { label?: string; value: any; iconSrc?: string }[];
  @Input() public disableRipple: boolean = false;
  @Input() public disabled: boolean = false;
  @Input() public required: boolean = false;
  @Input() public name: string;
  @Input() public iconPosition: string = "before";
  @Input() public label: string;
  @Input() public margin: any;
  @Input() public size: string = "fillParent";

  @Output() public onChange: EventEmitter<any> = new EventEmitter<any>();

  renderedValue: string | string[];
  onSelect = (val) => {this.value = val; };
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

  public ngOnInit(): void {

    this.renderedValue = this.value || '';


    if (this.renderedValue) {
      this.getIconAndLabelByValue(this.renderedValue);
    }
  }

  public ngOnChanges(changes: SimpleChanges): void {
    if (this.theme === "dark") {
      this.isLight = false;
      this.isDark = true;
    } else {
      this.isLight = true;
      this.isDark = false;
    }
    this.hasOptionsOnlyIcons();

    this.renderedValue = this.value || '';
    if (this._dxcSelect) this._dxcSelect.writeValue(this.renderedValue);
    this.getIconAndLabelByValue(this.renderedValue);

    const inputs = Object.keys(changes).reduce((result, item) => {
      result[item] = changes[item].currentValue;
      return result;
    }, {});
    this.defaultInputs.next({ ...this.defaultInputs.getValue(), ...inputs });
  }

  public valueChanged($event: any): void {
    this.value = $event.value;
    this.onChange.emit($event.value);
    // if (this.value === undefined || this.value === null) {
    //   this.renderedValue = $event.value;
    //   this.getIconAndLabelByValue(this.renderedValue);
    //   this.onSelect($event.value);
    // } else {
    //   $event.source._selectionModel.clear();
    //   $event.source.writeValue(this.renderedValue);
    //   this.renderedValue = $event.value;
    //   this.onSelect($event.value);
    // }

    this.onSelect($event.value);
  }

  public hasOptionsOnlyIcons() {
    if (this.options) {
      this.onlyHasIcons = this.options.every(
        option => option.iconSrc && !option.label
      );
    }
  }

  public getIconAndLabelByValue(value: any) {
    this.iconsToShow = [];
    this.labeltoShow = [];
    const multipleValue = isArray(value) ? value : [value];
    multipleValue.map(value => {
      if (this.options[value - 1]) {
        this.iconsToShow.push(this.options[value - 1].iconSrc);
        this.labeltoShow.push(this.options[value - 1].label);
      }
    });
  }

  writeValue(val: any): void {
    this.value = val;
    this.renderedValue = this.value || '';
    if (this.renderedValue) {
      this.getIconAndLabelByValue(this.renderedValue);
    }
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
