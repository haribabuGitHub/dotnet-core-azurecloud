import { OnInit, EventEmitter } from '@angular/core';
import { ControlValueAccessor } from '@angular/forms';
export declare class CheckboxComponent implements OnInit, ControlValueAccessor {
    id: string;
    value: string;
    theme: string;
    checked: boolean;
    arialabelledby: string;
    disableRipple: boolean;
    disabled: boolean | string;
    required: boolean | string;
    label: string;
    name: string;
    labelPosition: string;
    margin: any;
    size: any;
    checkedChange: EventEmitter<any>;
    OnChange: EventEmitter<boolean>;
    constructor();
    ngOnInit(): void;
    onCheckedclk: (value: any) => void;
    onTouched: () => void;
    onChecked: (value: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolV: any): void;
}
